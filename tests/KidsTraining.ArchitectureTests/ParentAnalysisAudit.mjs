import assert from 'node:assert/strict';

export function auditParentAnalysis(app) {
  auditParentUnitMastery(app.constructor);
  auditAnswerTiming(app.constructor);
  const probe = new app.constructor();
  probe.props ||= {};
  auditWeeklyAnalysis(probe);
  const timestamp = '2026-12-01T12:00:00Z';
  const events = [];
  for (let grade = 1; grade <= 12; grade++) {
    const question = { unitGrade: grade, unitId: 'math.' + grade, unitLabel: '計算', grade: 1 };
    for (const outcome of ['independent', 'assisted', 'incorrect', 'revealed']) {
      events.push({ timestamp, outcome, question, diagnosis: outcome === 'independent' ? '' : 'calculation' });
    }
  }
  const result = probe.parentAnalysis(events);
  assert.match(result.headline, /自力正解 25%（12 \/ 48問）/);
  assert.match(result.headline, /見直し後を含む正解 50%（24 \/ 48問）/);
  assert.equal(result.rows.length, 12);
  for (const [i, row] of result.rows.entries()) {
    const grade = i >= 9 ? '高校' + (i - 8) : i >= 6 ? '中学' + (i - 5) : '小学' + (i + 1);
    assert.equal(row.title, grade + '年　自力正解 25%（1 / 4問）');
    assert.match(row.reason, /計算で見直し 3問.+計算の手順.+3問/);
    assert.match(row.action, /途中の式/);
  }
  const old = { timestamp, question: { grade: 2, unitLabel: 'ことば' }, outcome: 'revealed' };
  const first = { ...old, outcome: 'independent' };
  assert.match(probe.parentAnalysis([old]).rows[0].reason, /分類の記録なし/);
  assert.match(probe.parentAnalysis([old, ...Array(499).fill(first)]).headline, /99\.8%（499 \/ 500問）/);
  assert.match(probe.parentAnalysis([old, ...Array(500).fill(first)]).headline, /100%（500 \/ 500問）/);
  assert.equal(probe.parentAnalysis([null, {}, { ...old, timestamp: 'invalid' }]).rows.length, 0);
  const unknown = { ...old, diagnosis: '__proto__' };
  assert.match(probe.parentAnalysis([unknown]).rows[0].reason, /分類の記録なし/);
  assert.match(probe.parentAnalysis([{...old, question: {grade: 13}}]).rows[0].title, /学年未登録/);

  // A real record must survive snapshot serialization. Nothing should appear
  // before the local dashboard's existing PIN gate or after clearing history.
  const descriptor = Object.getOwnPropertyDescriptor(globalThis, 'localStorage');
  const values = new Map([['kt_parent_pin_v1', '8042']]);
  const storage = {
    getItem: key => values.get(key) ?? null,
    setItem: (key, text) => values.set(key, text),
    removeItem: key => values.delete(key),
  };
  try {
    Object.defineProperty(globalThis, 'localStorage', { value: storage, configurable: true });
    auditChoiceTiming(app.constructor);
    values.delete(probe.learningHistoryKey());
    probe.state.settings = probe.defaultSettings();
    probe.state.muted = true;
    const learner = probe.ensureLearningProfile({ name: 'テスト', grade: 12, mastery: {} });
    probe.setState({ profiles: [learner], profileIdx: 0, screen: 'start' });
    const samples = [
      ['keyboard', 'assisted', 'input', '入力・つづり'],
      ['dokkai', 'incorrect', 'conditions', '問いや条件'],
      ['add', 'assisted', 'calculation', '計算の手順'],
      ['other', 'revealed', 'concept', '考え方の確認'],
      ['other', 'assisted', 'support', 'ヒントや見直し'],
    ];
    for (const [i, [topic, outcome, diagnosis, label]] of samples.entries()) {
      probe.recordLearningHistory({ topic, grade: i + 1, unitLabel: '単元', answer: 'x' }, outcome, 0);
      const snapshot = JSON.parse(JSON.stringify(probe.historySnapshot()));
      assert.equal(snapshot.history.at(-1).diagnosis, diagnosis);
      assert.ok(probe.parentAnalysis(snapshot.history).rows[i].reason.includes(label));
    }
    for (const grade of [10, 11, 12]) {
      probe.recordLearningHistory({topic: 'other', unitGrade: grade, unitLabel: '高校の単元'}, 'independent', 1);
      const snapshot = probe.historySnapshot();
      assert.equal(snapshot.progress.grade, 12);
      assert.equal(snapshot.history.at(-1).question.unitGrade, grade);
      assert.ok(probe.parentAnalysis(snapshot.history).rows.at(-1).title.startsWith('高校' + (grade-9) + '年'));
    }
    const timed = { topic: 'add', grade: 1, unitGrade: 1, unitLabel: 'たし算', ans: 2 };
    probe.setState({ screen: 'quiz', session: { idx: 0, rolePlan: ['target'], questions: [timed] } });
    probe.restoreAnswerTiming(timed, 1250);
    assert.equal(probe.saveLearningCheckpoint(true), true);
    probe.restoreAnswerTiming(null);
    assert.equal(probe.restoreLearningCheckpoint(), true);
    probe.recordLearningHistory(probe.state.session.questions[0], 'independent', 1);
    assert.equal(probe.historySnapshot().history.at(-1).answerMs, 1250);
    probe.setState({ screen: 'start', session: null });
    probe.goParent();
    assert.equal(probe.renderVals().parentAnalysis, null);
    for (const digit of values.get('kt_parent_pin_v1')) probe.pinPress(digit);
    assert.deepEqual(probe.renderVals().parentAnalysis, probe.parentAnalysis(probe.historySnapshot().history));
    assert.ok(probe.applyLearningReset('history'));
    assert.equal(probe.renderVals().parentAnalysis.rows.length, 0);
    assert.equal(probe.renderVals().parentAnalysis.weekly.choicePace, '');
  } finally {
    if (descriptor) Object.defineProperty(globalThis, 'localStorage', descriptor);
    else delete globalThis.localStorage;
  }
}

function auditChoiceTiming(Component) {
  const app = new Component();
  app.props = {};
  app.scheduleAutoAdvance = () => {};
  const p = app.ensureLearningProfile({name:'テスト', grade:2, stars:0, xp:0, mastery:{}});
  app.setState({profiles:[p], profileIdx:0, muted:true, screen:'start',
    settings:{...app.defaultSettings(), schoolGrade:2, preferSchoolGrade:true}});
  const prior = Array.from({length:4}, (_, i) => ({
    timestamp:new Date().toISOString(), outcome:i<2?'assisted':'independent',
    firstChoiceMs:1000, answerMs:5000, mistakes:i<2?1:0,
    question:{mode:'choices', prompt:String(i), answer:'a', choices:['a','b','c']},
  }));
  localStorage.setItem(app.learningHistoryKey(), JSON.stringify(prior));
  const session = app.buildSession(p, 1);
  const q = {...app.clockReadingQuestion(9, 30, 'both'), unitId:'math.g2.clock',
    grade:2, difficulty:2, sessionRole:'mixed'};
  session.questions[0] = q;
  app.setState({...app.freshQ(), session, screen:'quiz'});
  app.setIntroLesson(q, false);
  assert.ok(!app.renderVals().choiceReminder, 'four questions cannot trigger a reminder');
  app.restoreAnswerTiming(q, 1100);
  const right = q.choices.indexOf(q.answer);
  assert.ok(right >= 0);
  app.renderVals().choices[(right + 1) % q.choices.length].onClick();
  assert.equal(app.state.choiceMiss, 1);
  assert.equal(app.saveLearningCheckpoint(true), true);
  app.restoreAnswerTiming(null);
  assert.ok(app.restoreLearningCheckpoint());
  app.syncAnswerTiming(true, false, 100);
  app.syncAnswerTiming(false, false, 4100);
  app.renderVals().choices[right].onClick();
  app.submit(q.answer);
  const history = app.historySnapshot().history;
  assert.equal(history.length, 5);
  assert.equal(history[4].firstChoiceMs, 1100);
  assert.equal(history[4].answerMs, 5100);
  assert.equal(history[4].mistakes, 1);
  assert.equal(history[4].points, .5);
  assert.equal(history[4].outcome, 'assisted');
  assert.match(app.parentAnalysis(history).weekly.choicePace, /5問のうち3問/);
  assert.ok(!app.renderVals().choiceReminder);
  assert.ok(app.choiceReminderDue(app.buildSession(p, 2), q), 'carry a final-question signal into the next set');
  assert.ok(app.saveLearningCheckpoint(true));
  assert.ok(app.restoreLearningCheckpoint());
  app.generateSessionQuestion = () => ({...q});
  app.next();
  const active = app.state.session;
  assert.ok(!app.choiceReminderDue({...active, unitPractice:{}}, q));
  assert.ok(!app.choiceReminderDue({...active, choiceReminderUntil:Date.now()}, q));
  assert.ok(!app.choiceReminderDue(active, {...q, mode:'num'}));
  assert.ok(!app.choiceReminderDue(active, {...q, choices:['a','b']}));
  const before = JSON.stringify(active);
  assert.match(app.renderVals().choiceReminder, /かんがえてから えらぼう/);
  assert.equal(JSON.stringify(active), before, 'render must not consume the reminder');
  app.setIntroLesson(app.cur(), true);
  assert.ok(!app.renderVals().choiceReminder);
  app.setIntroLesson(app.cur(), false);
  app.cur().grade = 10;
  assert.match(app.renderVals().choiceReminder, /根拠を考えて/);
  app.cur().grade = 2;
  app.renderVals().choices[(right + 1) % q.choices.length].onClick();
  assert.ok(!app.renderVals().choiceReminder);
  assert.ok(app.renderVals().hasAttemptNotice);
  assert.ok(app.saveLearningCheckpoint(true));
  assert.ok(app.restoreLearningCheckpoint());
  assert.ok(!app.renderVals().choiceReminder);
  app.renderVals().choices[right].onClick();
  assert.equal(app.state.session.correct, 1);
  assert.ok(app.saveLearningCheckpoint(true));
  assert.ok(app.restoreLearningCheckpoint());
  app.next();
  assert.ok(!app.renderVals().choiceReminder, 'do not repeat the reminder in the same set');
  app.clearLearningCheckpoint();
}

function auditAnswerTiming(Component) {
  const app = new Component();
  app.props ||= {};
  const q = {}, next = {};
  app.setState({ screen: 'quiz', session: { idx: 0, questions: [q, next] } });
  app.introLessonOpen = () => true;
  app.syncAnswerTiming(true, false, 0);
  app.introLessonOpen = () => false;
  app.syncAnswerTiming(true, false, 1000);
  app.syncAnswerTiming(false, false, 6000);
  assert.equal(app.answerElapsedMs(q, 99000), 5000, 'example and background time must not count');
  app.syncAnswerTiming(true, false, 100000);
  app.syncAnswerTiming(true, true, 280000);
  assert.equal(app.finishAnswerTiming(q, 281000), 126000, 'stop counting after two idle minutes');
  assert.equal(app.finishAnswerTiming(q, 281001), undefined);
  app.state.session.idx = 1;
  app.syncAnswerTiming(true, false, 290000);
  assert.equal(app.answerElapsedMs(next, 291000), 1000);
  assert.equal(app.firstChoiceTime(next), undefined);
  assert.equal(app.answerElapsedMs(q, 291000), undefined);
  app.state.session.unitPractice = true;
  app.syncAnswerTiming(true, false, 292000);
  assert.equal(app.answerElapsedMs(next, 293000), undefined);
}

function auditWeeklyAnalysis(app) {
  // Use local dates to cover the Monday and year boundaries in any time zone.
  const actualNow = Date.now;
  Date.now = () => new Date(2026, 0, 7, 12).getTime();
  try {
    const entry = (day, outcome, answerMs, label = '計算') => ({
      timestamp: new Date(2026, 0, day).toISOString(),
      question: { unitGrade: 8, unitLabel: label },
      outcome, answerMs, diagnosis: 'calculation',
    });
    const latest = entry(5, 'independent', 60000);
    auditChoicePace(app, latest);
    const prior = entry(4, 'independent', 30000);
    const { weekly } = app.parentAnalysis([
      entry(-3, 'assisted', 60000), entry(-2, 'incorrect', 30000), prior,
      latest, entry(6, 'assisted', 30000), entry(8, 'revealed', 60000),
    ]);
    assert.match(weekly.weeks[0].period, /今週.+1\/5〜1\/7/);
    assert.match(weekly.weeks[1].period, /先週.+12\/29〜1\/4/);
    assert.match(weekly.weeks[0].score, /自力正解 50%.+見直し後を含む正解 100%/);
    assert.match(weekly.weeks[0].time, /1分30秒.+計測 2 \/ 2問/);
    assert.match(weekly.comparison, /自力正解率 0ポイント.+正答率 ＋50ポイント.+解答時間 ＋30秒/);
    const mixed = app.parentAnalysis([prior, latest, entry(6, 'assisted')]).weekly;
    assert.match(mixed.weeks[0].time, /計測 1 \/ 2問/);
    assert.doesNotMatch(mixed.comparison, /解答時間/);
    const legacy = app.parentAnalysis([entry(6, 'incorrect'), entry(6, 'incorrect', -1)]).weekly;
    assert.match(legacy.weeks[0].time, /未計測/);
    assert.match(legacy.activity, /少数/);
    assert.match(app.parentAnalysis([prior, ...Array(499).fill(latest)]).weekly.comparison, /直近500問/);
    assert.match(app.parentAnalysis([]).weekly.activity, /通常学習/);

    // A single miss and frequently practised units should not mask a repeated difficulty.
    const concentration = app.parentAnalysis([
      ...Array(90).fill(latest), ...Array(10).fill(entry(5, 'incorrect')),
      entry(5, 'incorrect', 1000, '初めて'),
      ...Array(4).fill(entry(5, 'incorrect', 1000, '方程式')), entry(6, 'independent', 1000, '方程式'),
    ]);
    assert.match(concentration.weekly.activity, /中学2年「方程式」で見直し 4問 \/ 5問.+週の前半.+途中の式/);
    assert.match(concentration.rows[0].reason, /方程式で見直し 4問 \/ 5問/);
  } finally {
    Date.now = actualNow;
  }
}

function auditChoicePace(app, latest) {
  const answer = (prompt, wrong) => ({
    ...latest, firstChoiceMs:1999, mistakes:wrong ? 1 : 0,
    outcome:wrong ? 'assisted' : 'independent',
    question:{mode:'choices', prompt, choices:['a','b','c'], answer:'a'},
  });
  const sample = Array.from({length:5}, (_, i) => answer(String(i), i < 3));
  const pace = events => app.parentAnalysis(events).weekly.choicePace;
  assert.match(pace(sample), /5問のうち3問.*2秒未満/);
  assert.equal(pace(sample.slice(0, 4)), '');
  assert.equal(pace([...sample, answer('new', false)]), '');
  assert.equal(pace(Array(5).fill(sample[0])), '');
  assert.equal(pace(sample.map(e => answer(e.question.prompt, false))), '');
  for (const change of [
    {firstChoiceMs:2000}, {firstChoiceMs:undefined}, {firstChoiceMs:0}, {answerMs:500},
    {timestamp:new Date(2026, 0, 4).toISOString()}, {timestamp:new Date(2026, 0, 8).toISOString()},
    {question:{...sample[0].question, choices:['a','b']}},
    {question:{...sample[0].question, mode:'num'}}, {outcome:'revealed', mistakes:3},
  ]) {
    const events = [answer('older', false), {...sample[0], ...change}, ...sample.slice(1)];
    assert.equal(pace(events), '', JSON.stringify(change));
  }
  assert.match(pace([{...sample[0], outcome:'incorrect', mistakes:3}, ...sample.slice(1)]), /3問/);
}

function auditParentUnitMastery(Component) {
  const app = new Component();
  app.props ||= {};
  app.state.muted = true;
  app.recordLearningHistory = () => {};
  for (let grade = 1; grade <= 12; grade++) {
    app.state.settings = { ...app.defaultSettings(), schoolGrade: grade, preferSchoolGrade: true };
    const learner = app.ensureLearningProfile({ name: 'テスト', grade, mastery: {} });
    app.setState({ profiles: [learner], profileIdx: 0, screen: 'parent' });
    const rows = app.renderVals().masteryRows;
    const units = app.curriculumCatalog().filter(unit => unit.grade === grade);
    assert.deepEqual(rows.map(row => row.unitId), units.map(unit => unit.id));
    assert.ok(rows.every(row => row.pctStr === '—'), 'an unattempted unit looks measured');
  }

  // Both units have the same topic ID. A result from the second unit must not
  // change the first or continue to appear when selecting a different grade.
  const learner = app.curP();
  const [first, second] = app.curriculumUnitsForTopic('eigo').filter(unit => unit.grade === 12);
  const q = { topic: second.topicId, unitId: second.id, unitGrade: second.grade, difficulty: 1, prompt: 'A', answer: 'B' };
  for (let i = 0; i < 5; i++) app.recordEvidence(learner, q, 'independent', 1);
  const row = id => app.renderVals().masteryRows.find(item => item.unitId === id);
  assert.equal(row(first.id).pctStr, '—');
  const measured = Math.round(learner.unitStats[second.id].confidence * 100) + '%';
  assert.equal(row(second.id).pctStr, measured);
  const settings = app.state.settings;
  app.setState({ settings: { ...settings, topics: { ...settings.topics, eigo: false } } });
  assert.equal(row(second.id).status, '対象外');
  app.setState({ settings: { ...settings, preferSchoolGrade: false } });
  assert.equal(row(second.id), undefined);
  const restored = app.ensureLearningProfile(JSON.parse(JSON.stringify(learner)));
  app.setState({ settings, profiles: [restored] });
  assert.equal(row(first.id).pctStr, '—');
  assert.equal(row(second.id).pctStr, measured);

  const day = 86400000, now = Date.now(), at = now - 2 * day;
  const stat = restored.unitStats[second.id];
  Object.assign(stat, {
    masteredAt: at, retentionStartedAt: at, retentionStep: 3, nextReviewAt: now + day,
    spacedReviews: [{ skill: 'word', item: 'ab', stage: 2, step: 0, at, last: at, reason: 'input' }],
  });
  assert.ok(app.dueTopics(restored).includes(second.id));
  assert.equal(row(second.id).status, '復習 ★', 'skill is due before the next unit review');
  stat.spacedReviews[0].step = 1;
  assert.ok(!app.dueTopics(restored).includes(second.id));
  assert.equal(row(second.id).status, '定着 ★');
  stat.nextReviewAt = now - day;
  assert.equal(row(second.id).status, '復習 ★', 'unit is due before the next skill review');
}
