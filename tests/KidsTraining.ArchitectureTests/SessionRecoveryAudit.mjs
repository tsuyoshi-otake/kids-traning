import assert from 'node:assert/strict';

function learner(Component, grade, count, pass) {
  const app = new Component();
  app.props = {};
  const profile = app.ensureLearningProfile({name:'再開', grade, xp:0, stars:0, mastery:{}});
  const settings = {...app.defaultSettings(), schoolGrade:grade, preferSchoolGrade:true, count, pass};
  app.setState({profiles:[profile], profileIdx:0, settings, screen:'start', muted:true});
  return app;
}

function checkResume(Component, grade, count) {
  const pass = Math.ceil(count * .75);
  const start = learner(Component, grade, count, pass);
  const p = start.curP(), session = start.buildSession(p, 1);
  assert.equal(session.rolePlan.length, count);
  if (count === 50) {
    for (let index = 1; index < count; index++) {
      session.questions.push(start.generateSessionQuestion(p, session, session.rolePlan[index]));
      session.idx = index;
    }
    session.correct = pass - .5;
  }
  start.setState({...start.freshQ(), session, screen:'quiz', combo:3});
  assert.ok(start.pauseLearning(false));
  const resumed = learner(Component, grade, 50, 42);
  assert.ok(resumed.restoreLearningCheckpoint(), 'grade ' + grade + ' after ' + count + '-question pause');
  assert.equal(resumed.state.session.idx, session.idx);
  assert.equal(resumed.cur().prompt, start.cur().prompt);
  assert.equal(resumed.state.combo, 3);
  const view = resumed.renderVals();
  assert.equal(view.total, count);
  assert.equal(view.passLine, pass);
  assert.equal(resumed.scoreShortfall(resumed.state.session), pass - session.correct);
  assert.ok(resumed.sessionPassOutcome(resumed.curP(), {
    ...resumed.state.session, correct:pass, targetAsked:count, targetIndependent:count,
  }).pass);
  assert.equal(resumed.buildSession(resumed.curP(), 2).passLine, 42);
  const checkpoint = resumed.checkpointState();
  const badSession = {...checkpoint.session, rolePlan:new Array(51).fill('mixed')};
  assert.equal(resumed.validLearningCheckpoint({...checkpoint, session:badSession}), false);
  assert.equal(resumed.validLearningCheckpoint({...checkpoint, session:{...session, passLine:count+1}}), false);

  if (count === 50) {
    // Saved feedback must not award a second score or return to the quiz.
    resumed.setIntroLesson(resumed.cur(), false);
    resumed.scheduleAutoAdvance = () => {};
    resumed.submit(resumed.cur().answer);
    assert.equal(resumed.state.screen, 'feedback');
    assert.ok(resumed.pauseLearning(false));
    const feedback = learner(Component, grade, 10, 8);
    feedback.scheduleAutoAdvance = () => {};
    assert.ok(feedback.restoreLearningCheckpoint());
    assert.equal(feedback.state.screen, 'feedback');
    assert.equal(feedback.state.session.idx, 49);
    assert.equal(feedback.state.session.passLine, pass);
    const score = feedback.state.session.correct;
    assert.equal(score, resumed.state.session.correct);
    feedback.submit(feedback.cur().answer);
    assert.equal(feedback.state.session.correct, score);
    return;
  }
  if (count !== 10) return;
  // A previous release saved the question plan but not the original passing score.
  delete checkpoint.session.passLine;
  localStorage.setItem(resumed.learningCheckpointKey(), JSON.stringify(checkpoint));
  const legacy = learner(Component, grade, 50, 42);
  assert.ok(legacy.restoreLearningCheckpoint());
  assert.equal(legacy.renderVals().passLine, 10);
}

function checkTopics(Component, grade) {
  const app = learner(Component, grade, 10, 8);
  const profile = app.curP(), settings = app.state.settings, units = app.curriculumCatalog();
  for (const topic of Object.keys(settings.topics)) {
    const subjectUnits = units.filter(u => u.topicId === topic);
    assert.ok(subjectUnits.length, topic);
    const topics = Object.fromEntries(Object.keys(settings.topics).map(t => [t, t === topic]));
    app.setState({settings:{...settings, topics}});
    const fallback = !subjectUnits.some(u => u.grade >= grade);
    assert.equal(app.curriculumTopology(profile).gradeFallback, fallback);
    const session = app.buildSession(profile, 1);
    const first = app.curriculumUnit(session.questions[0].unitId);
    assert.equal(first.topicId, topic);
    if (!fallback) assert.ok(first.grade >= grade);
    assert.ok(app.allowedTopics(profile).every(id => app.curriculumUnit(id).topicId === topic));
    app.toggleTopic(topic);
    assert.ok(app.state.settings.topics[topic], 'cannot disable last enabled topic');
  }
}

function checkChoiceRetryHint(Component) {
  const start = learner(Component, 2, 10, 8);
  const profile = start.curP(), session = start.buildSession(profile, 1);
  // Select the real question regardless of the generator's shuffled choices.
  start.practiceVariant = (_profile, variants) => {
    for (const make of variants) {
      const q = make();
      if (q.figureKind === 'rightTriangle' && q.answer === '直角三角形') return q;
    }
    assert.fail('the grade 2 right triangle choice is missing');
  };
  const question = start.genFor('math.g2.shape', profile, 2);
  delete start.practiceVariant;
  session.questions[0] = {...question, sessionRole:session.rolePlan[0]};
  start.setState({...start.freshQ(), session, screen:'quiz'});
  start.setIntroLesson(start.cur(), false);
  const wrong = question.choices.indexOf('まる');
  assert.notEqual(wrong, -1);
  start.renderVals().choices[wrong].onClick();
  assert.equal(start.state.choiceMiss, 1);
  const notice = start.renderVals().attemptNotice;
  assert.match(notice, /三角じょうぎの 直角を かさねてみよう/);
  assert.equal(start.readLearningHistory().length, 0);

  assert.ok(start.pauseLearning(false));
  const key = start.learningCheckpointKey();
  const checkpoint = JSON.parse(localStorage.getItem(key));
  assert.equal(checkpoint.retryHint, start.state.retryHint);
  const resumed = learner(Component, 2, 10, 8);
  resumed.scheduleAutoAdvance = () => {};
  assert.ok(resumed.restoreLearningCheckpoint());
  assert.equal(resumed.state.choiceMiss, 1);
  assert.equal(resumed.cur().prompt, question.prompt);
  assert.equal(resumed.renderVals().attemptNotice, notice);
  resumed.renderVals().choices[resumed.cur().choices.indexOf(question.answer)].onClick();
  assert.equal(resumed.state.screen, 'feedback');
  assert.equal(resumed.state.lastResult.points, .5);
  assert.equal(resumed.state.session.correct, .5);
  assert.equal(resumed.readLearningHistory().length, 1);
  assert.equal(resumed.readLearningHistory()[0].userAnswer, question.answer);

  const feedback = resumed.checkpointState();
  assert.equal(feedback.retryHint, '');
  for (const [label, candidate] of [
    ['legacy', {...checkpoint, retryHint:undefined}],
    ['wrong type', {...checkpoint, retryHint:{text:notice}}],
    ['oversized', {...checkpoint, retryHint:'長'.repeat(257)}],
    ['before a miss', {...checkpoint, choiceMiss:0}],
    ['another answer mode', {...checkpoint, session:{...checkpoint.session, questions:[{...question, mode:'num'}]}}],
    ['feedback', {...feedback, retryHint:checkpoint.retryHint}],
  ]) {
    localStorage.setItem(key, JSON.stringify(candidate));
    const restored = learner(Component, 2, 10, 8);
    restored.scheduleAutoAdvance = () => {};
    assert.ok(restored.restoreLearningCheckpoint(), label);
    assert.equal(restored.state.retryHint, '', label);
    assert.equal(restored.state.screen, candidate.screen, label);
    assert.equal(restored.state.choiceMiss, candidate.choiceMiss, label);
  }
}

// Until v1.66.0, grade 3 division such as 57 ÷ 3 was worked out on a long-division
// board. A learner who stopped on the board must get the rest of the session back.
function checkRemovedDivisionBoard(Component) {
  const start = learner(Component, 3, 10, 8), profile = start.curP();
  const session = start.buildSession(profile, 1), made = start.genFor('math.g3.div', profile, 5);
  const {subtype, ...saved} = {...made, mode:'choices', op:'div', prompt:'57 ÷ 3', n:57, d:3, q0:19,
    answer:'19', choices:['19','18','20','17'], explanation:'3×19=57 だから 19。', sessionRole:session.rolePlan[0]};
  session.questions[0] = saved;
  start.setState({...start.freshQ(), session, screen:'quiz', waStep:2, waMistakes:1, waStepChoices:['2','3']});
  start.setIntroLesson(start.cur(), false);
  assert.ok(start.pauseLearning(false));
  const resumed = learner(Component, 3, 10, 8);
  resumed.scheduleAutoAdvance = () => {};
  assert.ok(resumed.restoreLearningCheckpoint(), 'a session saved on the division board');
  assert.equal(resumed.cur().prompt, '57 ÷ 3');
  const view = resumed.renderVals();
  assert.equal(view.modeWrittenSteps, false);
  assert.equal(view.modeChoices, true);
  view.choices[resumed.cur().choices.indexOf('19')].onClick();
  assert.equal(resumed.state.screen, 'feedback');
  assert.equal(resumed.state.session.correct, 1);
}

function checkParentChanges(Component) {
  const app = learner(Component, 6, 10, 8);
  const topics = Object.fromEntries(Object.keys(app.state.settings.topics).map(t => [t, false]));
  localStorage.setItem('kt_settings_v1', JSON.stringify({topics}));
  window.__kidsTrainingHost = {schoolGrade:6, preferSchoolGrade:true, questionCount:10.1, passLine:7.9};
  app.componentDidMount();
  assert.equal(app.total(), 10);
  assert.equal(app.passLine(), 8);
  assert.ok(app.allowedTopics(app.curP()).length, 'empty legacy filter is recoverable');
  const apply = window.__kidsTrainingApplySchoolGrade;
  assert.equal(apply(12, {count:50, pass:44, preferSchoolGrade:false}), true);
  assert.equal(app.curP().grade, 12);
  assert.equal(app.total(), 50);
  assert.equal(app.passLine(), 44);
  assert.equal(app.state.settings.preferSchoolGrade, false);
  const saved = localStorage.getItem('kt_settings_v1');
  assert.equal(JSON.parse(saved).pass, 44);
  assert.equal(apply(13), false);
  assert.equal(apply(7, {count:30, pass:31, preferSchoolGrade:true}), false);
  assert.equal(localStorage.getItem('kt_settings_v1'), saved);
  const write = localStorage.setItem;
  localStorage.setItem = () => {throw new Error('storage full');};
  assert.equal(apply(11), false);
  assert.equal(app.curP().grade, 12);
  localStorage.setItem = write;
}

export function auditSessionRecovery(app) {
  const data = new Map();
  const storage = {
    getItem:key => data.get(key) ?? null,
    setItem:(key, value) => data.set(key, String(value)),
    removeItem:key => data.delete(key),
  };
  const mocks = {window:{addEventListener(){}}, document:{addEventListener(){}, removeEventListener(){}}, localStorage:storage};
  const saved = new Map(Object.keys(mocks).map(name => [name, Object.getOwnPropertyDescriptor(globalThis, name)]));
  try {
    for (const [name, value] of Object.entries(mocks)) {
      Object.defineProperty(globalThis, name, {value, configurable:true, writable:true});
    }
    for (let grade = 1; grade <= 12; grade++) {
      for (const count of [10, 30, 31, 35, 50]) checkResume(app.constructor, grade, count);
      checkTopics(app.constructor, grade);
    }
    data.clear();
    checkParentChanges(app.constructor);
    data.clear();
    checkChoiceRetryHint(app.constructor);
    data.clear();
    checkRemovedDivisionBoard(app.constructor);
  } finally {
    for (const name of Object.keys(mocks)) {
      if (saved.get(name)) Object.defineProperty(globalThis, name, saved.get(name));
      else delete globalThis[name];
    }
  }
}
