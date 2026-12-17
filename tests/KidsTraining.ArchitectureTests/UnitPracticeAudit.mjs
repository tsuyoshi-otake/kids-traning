import assert from 'node:assert/strict';

// Run through the same selector callbacks, questions and terminal actions as
// the rendered drill. Practice must never earn ordinary study credit.
export function auditUnitPractice(source) {
  const app = new source.constructor();
  app.props ??= {};
  const settings = { topics: {}, count: 30, pass: 20, preferSchoolGrade: true, schoolGrade: 6 };
  app.state.settings = settings;
  const profile = app.ensureLearningProfile({ name: 'テスト', grade: 6, stars: 17, xp: 85, mastery: {} });
  app.setState({ profiles: [profile], profileIdx: 0, screen: 'start', muted: true });
  const previous = Object.getOwnPropertyDescriptor(globalThis, 'localStorage');
  const writes = [], storage = new Map();
  const store = {
    getItem: key => storage.get(key) ?? null,
    setItem(key, value) { writes.push(key); storage.set(key, String(value)); },
    removeItem(key) { writes.push(key); storage.delete(key); },
  };
  Object.defineProperty(globalThis, 'localStorage', {
    configurable: true,
    value: store,
  });
  try {
    const picker = () => app.renderVals().unitPicker;
    const garden = (completed, total, active = false, image = app.renderVals().unitGarden) => {
      assert.equal(image.type, 'svg');
      const suffix = app.state.unitChoice.grade >= 7 ? '問' : 'もん';
      assert.ok(image.props['aria-label'].startsWith(completed + ' / ' + total + suffix));
      const plants = image.children.map(node => node.props?.['data-plant']).filter(Boolean);
      assert.equal(plants.length, total);
      assert.equal(plants.filter(kind => kind === 'flower').length, completed);
      assert.equal(plants.filter(kind => kind === 'bud').length, Number(active));
    };
    const items = app.curriculumData().units;
    const original = JSON.stringify(profile);
    assert.equal(app.renderVals().unitGarden, null);
    app.renderVals().openUnits();
    const grades = [...new Set(items.map(item => item.grade))].sort((a, b) => a - b);
    assert.ok(grades.every((grade, index) => grade === index + 1));
    assert.equal(grades.at(-1), 12);
    assert.equal(picker().grades.length, grades.length);
    assert.equal(app.state.unitChoice.grade, 6);
    const visited = new Set();
    const peerGrades = new Set();
    const foundationPairs = [];
    const highSubjects = {
      math: '数学', japanese: '国語', science: '理科', english: '英語',
      social: '地理歴史・公民', technology: '情報', integrated: '総合的な探究',
    };
    for (const slot of grades.keys()) {
      const row = picker().grades[slot];
      row.onClick();
      const grade = app.state.unitChoice.grade;
      assert.equal(grade, grades[slot]);
      const inGrade = items.filter(item => item.grade === grade);
      const subjects = picker().subjects;
      assert.equal(subjects.length, new Set(inGrade.map(unit => unit.subjectId)).size);
      if (grade >= 10) {
        assert.equal(row.label, '高' + (grade - 9));
        assert.equal(row.aria, '高校' + (grade - 9) + '年生');
        assert.equal(picker().gradeLabel, '学年　高校' + (grade - 9) + '年');
        assert.equal(picker().title, '単元別練習');
        assert.deepEqual(new Set(subjects.map(item => item.label)), new Set(Object.values(highSubjects)));
      }
      for (const subjectSlot of subjects.keys()) {
        const subject = picker().subjects[subjectSlot];
        subject.onClick();
        if (grade >= 10) assert.equal(subject.label, highSubjects[app.state.unitChoice.subject]);
        const units = picker().units;
        assert.equal(units.length, inGrade.filter(item => item.subjectId === app.state.unitChoice.subject).length);
        for (const cardSlot of units.keys()) {
          const card = picker().units[cardSlot];
          card.onClick();
          const id = app.state.unitChoice.id;
          assert.ok(inGrade.some(unit => unit.id === id), id);
          assert.ok(!visited.has(id), 'unit offered more than once: ' + id);
          visited.add(id);
          const levels = picker().stages;
          assert.deepEqual(levels.map(level => level.label), app.unitStages(id).map(stage => 'レベル ' + stage));
          if (grade >= 10) {
            assert.deepEqual(app.unitStages(id), [1, 2, 3, 4, 5], id);
            const title = app.curriculumUnit(id).label;
            const prefix = '高校' + (grade - 9) + '年';
            assert.ok(title.startsWith(prefix), title);
            assert.deepEqual(card.label, app.gradeText(grade, title.slice(prefix.length).trimStart()));
            assert.deepEqual(picker().unit, app.gradeText(grade, title));
          }
          for (const index of levels.keys()) {
            picker().stages[index].onClick();
            assert.equal(app.state.screen, 'quiz');
            const session = app.state.session;
            assert.ok(session.unitPractice);
            assert.ok(session.questions.length > 0 && session.questions.length <= 5);
            assert.equal(session.questions.length, session.rolePlan.length);
            const missed = session.questions.map((q, index) => ({ q, number: index + 1, label: 'review' }));
            const run = { ...session.unitPractice, missed };
            const alternatives = app.unitPracticePeers(run);
            const skills = new Set(session.questions.map(q => app.practiceSkill(q)).filter(Boolean));
            for (const variant of alternatives) {
              assert.equal(variant.unitId, id);
              assert.equal(variant.difficulty, run.stage);
              assert.ok(skills.delete(app.practiceSkill(variant)), 'unrelated or repeated skill in ' + id);
              assert.ok(!session.questions.some(q => q.prompt === variant.prompt && q.answer === variant.answer));
              peerGrades.add(grade);
            }
            if (grade >= 10) assert.equal(skills.size, 0, 'no unseen skill peer for ' + id + ' level ' + run.stage);
            const unit = app.curriculumUnit(id);
            if (unit.generatorKey === 'curriculum-bank') {
              const pool = app.curriculumBankPool(unit, run.stage).map(item => app.genFor(id, profile, run.stage, item));
              const pairs = new Map();
              for (const q of pool) {
                const skill = app.practiceSkill(q);
                if (!skill) continue;
                if (!pairs.has(skill)) pairs.set(skill, []);
                pairs.get(skill).push(q);
              }
              for (const pair of pairs.values()) {
                if (pair.length !== 2 || pair[0].prompt === pair[1].prompt) continue;
                const q = pair[1], reason = app.practiceDiagnosis(q, 'assisted', { userAnswer: q.answer });
                if (app.foundationCard(q, reason)) foundationPairs.push(pair);
              }
              for (const skill of skills) {
                const distinct = new Set(pool.filter(q => app.practiceSkill(q) === skill).map(q => app.unitPracticeKey(q)));
                assert.ok(distinct.size <= 1, 'used every example of ' + skill + ' in ' + id + ' level ' + run.stage);
              }
            }
            assert.equal(new Set(alternatives.map(q => app.unitPracticeKey(q))).size, alternatives.length);
            const keys = new Set();
            for (const [reviewIndex, q] of session.questions.entries()) {
              assert.equal(q.unitId, id);
              assert.equal(q.grade, grade);
              assert.equal(q.difficulty, app.unitStages(id)[index]);
              assert.ok(q.explanation && q.answer != null, id);
              const key = app.questionIdentity(q);
              assert.ok(!keys.has(key), 'duplicate in ' + id);
              keys.add(key);
              const card = app.unitPracticeReview({ ...run, reviewIndex });
              assert.ok(card.prompt && card.answer && card.explanation, 'missing review detail in ' + id);
              if (q.figure || q.figureKind || q.diagram || q.isClock || q.soroban || q.isCount ||
                q.isOrder || q.isChart || q.isMoney || q.subtype === 'kanji-picture') {
                assert.ok(card.visual, 'missing review figure in ' + id);
              }
            }
            assert.equal(app.checkpointState(), null);
            const view = app.renderVals();
            assert.equal(view.isQuiz, true, id);
            if (grade >= 10) assert.equal(view.questionRoleLabel, '単元別練習');
            assert.equal(view.qTotal, session.questions.length);
            assert.ok(view.unitBack);
            garden(0, session.questions.length, true, view.unitGarden);
            view.quitQuiz();
            assert.equal(app.state.session, null);
            assert.equal(app.state.screen, 'unit-picker');
          }
          picker().back();
        }
      }
    }
    assert.equal(visited.size, items.length);
    assert.deepEqual([...peerGrades], grades);
    picker().back();
    assert.equal(app.state.screen, 'start');

    // Finish one real set per grade, then retry the assisted item alone.
    // Delayed callbacks from the previous picker and result page are harmless.
    let oldGrade, oldLevel, oldRetry;
    for (const grade of grades) {
      const unit = items.find(item => item.grade === grade && item.subjectId === 'math');
      app.openUnitPicker(grade, unit.subjectId);
      const previous = picker();
      previous.units[0].onClick();
      const levels = picker();
      oldGrade?.();
      oldLevel?.();
      oldRetry?.();
      assert.equal(app.state.screen, 'unit-picker');
      assert.equal(app.state.unitChoice.id, unit.id);
      oldGrade = previous.grades[0].onClick;
      oldLevel = levels.stages[0].onClick;
      oldLevel();
      previous.back();
      assert.equal(app.state.screen, 'quiz');
      const set = app.state.session.questions.slice();
      assert.equal(set[0].unitId, unit.id);
      for (const [index, q] of set.entries()) {
        assert.equal(app.cur(), q);
        app.finishScoredQuestion(q, index === 0 ? 1 : 0, {});
        app.finishScoredQuestion(q, 1, {}); // repeated terminal events earn no extra credit
        app.next();
      }
      assert.equal(app.state.screen, 'unit-finish');
      const result = picker();
      assert.equal(result.score, (set.length - 1) + ' / ' + set.length + (grade < 7 ? 'もん' : '問'));
      assert.equal(result.review.pages.length, 1);
      oldRetry = result.onRetry;
      oldRetry();
      assert.deepEqual(app.state.session.questions, [set[0]]);
      app.finishScoredQuestion(app.cur(), 0, {});
      app.next();
      oldRetry();
      assert.equal(app.state.screen, 'unit-finish');
      assert.equal(picker().retry, false);
      picker().back();
      picker().back();
      assert.equal(app.state.session, null);
      assert.equal(app.state.screen, 'start');
    }

    // Follow a high-school review to an unseen example of the same skill, then
    // retry the example. The original registered grade and ordinary evidence stay intact.
    for (const grade of grades.filter(value => value >= 10)) {
      const unit = items.find(item => item.grade === grade && item.generatorKey === 'curriculum-bank');
      const stage = app.unitStages(unit).at(-1);
      const variants = app.curriculumBankPool(unit, stage).map(item => app.genFor(unit.id, profile, stage, item));
      const first = variants.find(q => app.practiceSkill(q) && variants.some(other =>
        app.practiceSkill(other) === app.practiceSkill(q) && app.unitPracticeKey(other) !== app.unitPracticeKey(q)));
      assert.ok(first, unit.id);
      app.openUnitPicker(grade, unit.subjectId, unit.id);
      app.startUnitPractice(unit.id, stage, [first]);
      app.finishScoredQuestion(first, 1, {});
      app.next();
      garden(1, 1);
      assert.equal(picker().score, '0 / 1問');
      assert.equal(picker().review.number, '1問目');
      assert.equal(picker().review.label, '解き直して正解');
      assert.equal(picker().hasPeers, true);
      picker().onPeers();
      const variant = app.cur();
      assert.equal(variant.unitId, unit.id);
      assert.equal(variant.difficulty, stage);
      assert.equal(app.practiceSkill(variant), app.practiceSkill(first));
      assert.notEqual(app.unitPracticeKey(variant), app.unitPracticeKey(first));
      app.finishScoredQuestion(variant, 1, {});
      app.next();
      picker().onRetry();
      assert.equal(app.cur(), variant);
      app.finishScoredQuestion(variant, 0, {});
      app.next();
      assert.equal(picker().score, '1 / 1問');
      assert.equal(picker().retry, false);
      picker().back();
      picker().back();
    }

    // Trigger an assisted answer, a reveal, and a failure. The copy gate must
    // still block Next. Retrying includes only the three affected items.
    const id = 'math.g1.kazu';
    app.openUnitPicker(1, 'math', id);
    picker().stages[0].onClick();
    const questions = app.state.session.questions.slice();
    const sounds = [];
    app.sfx = cue => sounds.push(cue);
    assert.equal(questions.length, 5);
    for (const [i, q] of questions.entries()) {
      garden(i, 5, true);
      assert.equal(q.mode, 'choices');
      const other = q.choices.find(value => String(value) !== String(q.answer));
      if (i === 0) app.submit(other);
      if (i === 1) app.revealAnswer();
      else if (i === 2) for (let attempt = 0; attempt < 3; attempt++) app.submit(other);
      else app.submit(q.answer);
      assert.equal(app.state.screen, 'feedback');
      if (i === 0) assert.equal(sounds.at(-1), 'retrySuccess');
      assert.equal(app.checkpointState(), null);
      assert.equal(app.historySnapshot().activeSession, null);
      assert.equal(app.renderVals().showExplanation, true);
      if (i === 1 || i === 2) {
        garden(i, 5, true);
        app.next();
        assert.equal(app.state.screen, 'feedback');
        app.answerCopyChoose(other);
        garden(i, 5, true);
        app.answerCopyChoose(q.answer);
      }
      garden(i + 1, 5);
      app.next();
    }
    assert.equal(app.state.screen, 'unit-finish');
    garden(5, 5);
    assert.equal(sounds.filter(cue => cue === 'practiceClear').length, 1);
    assert.equal(picker().score, '2 / 5もん');
    assert.equal(picker().review.pages.length, 3);
    assert.equal(picker().review.label, 'やりなおして できた');
    const stale = picker().review.pages[2];
    picker().review.pages[1].onClick();
    assert.equal(picker().review.number, '2もんめ');
    assert.equal(picker().review.label, 'こたえを たしかめた');
    stale.onClick();
    assert.equal(picker().review.number, '2もんめ');
    picker().review.pages[2].onClick();
    assert.equal(picker().review.number, '3もんめ');
    picker().onRetry();
    garden(0, 3, true);
    assert.deepEqual(new Set(app.state.session.questions), new Set(questions.slice(0, 3)));
    for (let i = 0; i < 3; i++) {
      app.submit(app.cur().answer);
      app.next();
    }
    assert.equal(picker().retry, false);
    garden(3, 3);
    assert.equal(picker().review, null);
    assert.equal(picker().hasPeers, false);
    picker().onRestart();
    app.quitQuiz();
    picker().back();

    // An example is useful even on the first attempt. Offer a different,
    // same-skill assessment after it without changing the independent score.
    const bank = items.find(unit => unit.grade <= 6 && unit.generatorKey === 'curriculum-bank');
    const stage = app.unitStages(bank)[0];
    const pool = app.curriculumBankPool(bank, stage).map(item => app.genFor(bank.id, profile, stage, item));
    const anchor = pool.find(q => app.practiceSkill(q) && pool.some(other =>
      app.practiceSkill(other) === app.practiceSkill(q) && app.unitPracticeKey(other) !== app.unitPracticeKey(q)));
    assert.ok(anchor);
    app.openUnitPicker(bank.grade, bank.subjectId, bank.id);
    app.startUnitPractice(bank.id, stage, [anchor]);
    app.setIntroLesson(anchor, true);
    app.setIntroLesson(anchor, false);
    app.finishScoredQuestion(anchor, 0, {});
    assert.equal(sounds.at(-1), 'guided');
    app.next();
    garden(1, 1);
    assert.equal(picker().score, '0 / 1もん');
    assert.equal(picker().review.label, 'れいを みて できた');
    assert.equal(picker().hasPeers, true);
    const next = app.state.unitSummary.peers[0];
    assert.equal(app.practiceSkill(next), app.practiceSkill(anchor));
    assert.notEqual(app.unitPracticeKey(next), app.unitPracticeKey(anchor));
    picker().onPeers();
    assert.equal(app.cur(), next);
    assert.ok(app.state.session.unitPractice.seen.has(app.unitPracticeKey(anchor)));
    app.finishScoredQuestion(next, 0, {});
    app.next();
    assert.equal(picker().score, '1 / 1もん');
    picker().back();

    // Exhaust an actual same-level pool. No "different" button should be
    // shown, while practicing the original item remains possible.
    app.openUnitPicker(bank.grade, bank.subjectId, bank.id);
    app.startUnitPractice(bank.id, stage, [anchor]);
    app.state.session.unitPractice.seen = new Set(pool.map(q => app.unitPracticeKey(q)));
    app.finishScoredQuestion(anchor, 1, {});
    app.next();
    assert.equal(picker().hasPeers, false);
    picker().onRetry();
    assert.equal(app.cur(), anchor);
    app.quitQuiz();
    picker().back();

    const keyboard = items.find(item => item.subjectId === 'keyboard');
    app.openUnitPicker(keyboard.grade, 'keyboard', keyboard.id);
    picker().stages[0].onClick();
    const tapNext = () => {
      const rows = app.renderVals().unitKeys;
      const letter = app.cur().answer.toUpperCase();
      const key = rows.children.flatMap(row => row.children).find(btn => btn.children[0] === letter);
      assert.ok(key);
      key.props.onClick();
    };
    tapNext();
    assert.equal(app.state.screen, 'feedback');
    app.next();
    app.revealAnswer();
    assert.ok(app.answerCopyPending());
    tapNext();
    assert.ok(!app.answerCopyPending());
    app.renderVals().quitQuiz();
    assert.equal(app.state.session, null);
    assert.ok(!app._autoAdvanceTimer);

    const stats = app.unitReviewStats(profile);
    for (const grade of grades) {
      const math = items.find(unit => unit.grade === grade && unit.subjectId === 'math');
      assert.ok(stats[math.id].attempts >= 2 && stats[math.id].independent >= 1, math.id);
    }
    settings.topics = Object.fromEntries(items.map(item => [item.topicId, false]));
    assert.deepEqual(app.unitReviewStats(profile), {});
    assert.equal(app.openUnitReview(id), false);
    app.openUnitPicker(1, 'math', id);
    assert.equal(picker().empty, true);
    app.startUnitPractice(id, 1);
    assert.equal(app.state.screen, 'unit-picker');
    picker().back();
    assert.equal(app.state.screen, 'start');
    assert.equal(JSON.stringify(profile), original, 'unit practice changed mastery or rewards');
    assert.deepEqual([...new Set(writes)], ['kt_unit_review_v1'], 'practice leaked into daily or fixed-course storage');
    assert.ok(foundationPairs.length > 0);
    verifyReviewProgress(source, foundationPairs, storage, store);
  } finally {
    app.clearAutoAdvance();
    if (previous) Object.defineProperty(globalThis, 'localStorage', previous);
    else delete globalThis.localStorage;
  }
}

function verifyReviewProgress(source, pairs, storage, store) {
  const create = (name = '検査プロフィール甲', grade = 1) => {
    const app = new source.constructor();
    app.props ??= {};
    app.state.settings = { ...app.defaultSettings(), topics: {}, preferSchoolGrade: true, schoolGrade: grade };
    const profile = app.ensureLearningProfile({ name, grade, mastery: {}, stars: 2, xp: 5 });
    app.setState({ profiles: [profile], profileIdx: 0, screen: 'start', muted: true });
    return app;
  };
  const key = 'kt_unit_review_v1', day = 86400000;
  const stats = app => app.unitReviewStats(app.curP());
  const begin = (app, q) => {
    const unit = app.curriculumUnit(q.unitId);
    app.openUnitPicker(unit.grade, unit.subjectId, unit.id);
    app.startUnitPractice(unit.id, q.difficulty, [q]);
    assert.equal(app.cur(), q);
  };
  // These banks can supply only one prompt in the set and one on the
  // variant button. A previous miss must travel across that boundary.
  for (const [a, b] of pairs) {
    storage.clear();
    const app = create();
    begin(app, a);
    app.finishScoredQuestion(a, 1, {});
    assert.equal(app.renderVals().foundation, null);
    app.next();
    app.renderVals().unitPicker.onPeers();
    assert.equal(app.cur().prompt, b.prompt);
    app.finishScoredQuestion(app.cur(), 1, {});
    app.finishScoredQuestion(app.cur(), 1, {});
    const check = app.renderVals().foundation;
    assert.equal(check?.type, 'button', b.unitId + ' / ' + app.practiceSkill(b));
    check.props.onClick();
    const options = app.renderVals().foundation.children[2].children;
    assert.equal(options.length, 2);
    options[0].props.onClick();
    assert.equal(stats(app)[b.unitId].attempts, 2);
    app.next();
    assert.equal(app.renderVals().unitPicker.review.pages.length, 1);
    app.renderVals().unitPicker.onRetry();
    app.finishScoredQuestion(app.cur(), 0, {});
    assert.equal(app.renderVals().foundation, null);
  }

  const [first, peer] = pairs[0], id = first.unitId;
  const clock = Date.now;
  const clockStart = clock();
  let now = clockStart;
  Date.now = () => now;
  try {
    storage.clear();
    const app = create();
    assert.deepEqual(app.unitReviewStats(null), {});
    storage.set(key, '{');
    assert.deepEqual(stats(app), {});
    begin(app, first);
    app.finishScoredQuestion(first, 1, {});
    app.quitQuiz(); // Leaving after a terminal answer must keep its review.
    assert.deepEqual(stats(app)[id], { attempts: 1, independent: 0, dueAt: now, stage: first.difficulty });
    const bytes = storage.get(key);
    for (const text of [first.prompt, app.curP().name, '"answer"', '"choices"', '"explanation"']) {
      assert.ok(!bytes.includes(text), 'sensitive detail in practice history: ' + text);
    }
    assert.deepEqual(stats(create('検査プロフィール乙')), {});
    const after = create('検査プロフィール甲', 12);
    after.renderVals().openUnits();
    after.renderVals().unitPicker.progress.plan.onReview();
    assert.equal(after.cur().prompt, peer.prompt);
    after.finishScoredQuestion(after.cur(), 1, {});
    assert.equal(after.renderVals().foundation?.type, 'button', 'restart did not retain the earlier gap');
    after.next();
    after.renderVals().unitPicker.onRetry();
    after.finishScoredQuestion(after.cur(), 0, {});
    after.next();
    assert.equal(stats(after)[id].dueAt, now + day);
    for (const [elapsed, expected] of [[0, 1], [1, 3], [3, 7], [7, null]]) {
      now = clockStart + elapsed * day;
      const restarted = create();
      assert.ok(restarted.openUnitReview(id));
      assert.equal(restarted.practiceCode(restarted.cur()), restarted.practiceCode(first));
      restarted.finishScoredQuestion(restarted.cur(), 0, {});
      restarted.next();
      assert.equal(stats(restarted)[id].dueAt, expected === null ? null : clockStart + expected * day);
    }

    const anonymous = create('');
    begin(anonymous, first);
    anonymous.finishScoredQuestion(first, 1, {});
    assert.equal(stats(create(''))[id].attempts, 1);
    const before = stats(create())[id].attempts;
    assert.ok(anonymous.applyLearningReset('history'));
    assert.deepEqual(stats(create('')), {});
    assert.equal(stats(create())[id].attempts, before);

    // A failed write leaves a visible retry; saving twice cannot double-count.
    const interrupted = create();
    begin(interrupted, first);
    const write = store.setItem;
    store.setItem = () => { throw new Error('full'); };
    interrupted.finishScoredQuestion(first, 1, {});
    interrupted.next();
    store.setItem = write;
    const plan = interrupted.renderVals().unitPicker.progress;
    assert.ok(plan.saveError);
    assert.equal(stats(create())[id].attempts, before);
    plan.onRetrySave();
    plan.onRetrySave();
    assert.equal(stats(create())[id].attempts, before + 1);
    assert.equal(interrupted.renderVals().unitPicker.progress.saveError, '');
    assert.ok(interrupted.applyLearningReset('full'));
    assert.deepEqual(stats(create()), {});

    for (let i = 0; i < 10; i++) {
      const child = create('利用者' + i);
      begin(child, first);
      child.finishScoredQuestion(first, 0, {});
    }
    const saved = JSON.parse(storage.get(key));
    assert.ok(saved.profiles.length <= 8);
    assert.ok(saved.profiles.every(p => p.units.length <= 256 && p.units.every(u => u.checks.length <= 12)));
    assert.deepEqual(stats(create('利用者0')), {});
  } finally {
    Date.now = clock;
  }

  // The fixed-course log should open existing short practice, preserving
  // saved corrections, locks and results until a scored run is started.
  storage.clear();
  const course = create();
  const run = { at: '2026-01-02T03:04:05Z', course: 'g2', stage: 0, missed: [{ q: '1 × 5', a: '5' }] };
  storage.set('kt_drill_log_v1', JSON.stringify({ runs: [run, run] }));
  const original = [...storage];
  course.openUnitPicker();
  course.renderVals().unitPicker.progress.onLog();
  const rows = course.renderVals().drillLogView.rows;
  assert.equal(rows[0].review, true);
  assert.equal(rows[1].review, false);
  rows[0].onReview();
  assert.equal(course.state.screen, 'drill-mode');
  assert.equal(course.renderVals().drillModeView.practicePressed, 'true');
  course.renderVals().drillModeView.onSecond();
  assert.equal(course.state.drill.practice[0].no, 5);
  course.exitDrill();
  assert.deepEqual([...storage], original);
}
