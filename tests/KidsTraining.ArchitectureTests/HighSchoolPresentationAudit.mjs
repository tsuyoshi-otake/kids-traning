import assert from 'node:assert/strict';

function learner(source, grade) {
  const app = new source.constructor();
  app.props ??= {};
  app.state.settings = { ...app.defaultSettings(), topics: {}, preferSchoolGrade: true, schoolGrade: grade };
  const profile = app.ensureLearningProfile({ name: '例', grade, stars: 2, xp: 20, mastery: {} });
  app.setState({ profiles: [profile], profileIdx: 0, screen: 'start', muted: true });
  return app;
}

function verifyDaily(app) {
  const session = app.buildSession(app.curP(), 1);
  app.setState({ ...app.freshQ(), session, screen: 'quiz' });
  const q = app.cur();
  const before = JSON.stringify([session, app.curP()]);
  assert.ok(q.grade >= 10);
  app.setIntroLesson(q, true);
  const lesson = app.renderVals();
  assert.equal(lesson.studyTone, 'senior');
  assert.equal(lesson.introLesson.open, true);
  assert.equal(lesson.introLesson.notice, '音声はオフです。');
  app.setState({ muted: false, lessonVoiceStatus: 'error' });
  assert.match(app.renderVals().introLesson.notice, /読み上げ/);
  app.setState({ muted: true });
  lesson.introLesson.onStart();
  const quiz = app.renderVals();
  assert.equal(quiz.isQuiz, true);
  assert.equal(quiz.studyTone, 'senior');
  assert.equal(quiz.comboHot, false);
  assert.match(quiz.questionDifficultyLabel, /レベル[1-5]/);
  assert.doesNotMatch(quiz.questionRoleLabel, /れんしゅう|おさらい|めあて/);
  assert.equal(JSON.stringify([session, app.curP()]), before);
  quiz.choices[q.choices.findIndex(c => c !== q.answer)].onClick();
  const retry = app.renderVals();
  assert.match(retry.attemptNotice, /残り2回・次の正解で0\.5点/);
  retry.choices[q.choices.indexOf(q.answer)].onClick();
  const corrected = app.renderVals();
  assert.equal(corrected.studyTone, 'senior');
  assert.equal(corrected.regularCheer, null);
  assert.equal(corrected.assistedLabel, '解き直して正解');
  assert.ok(corrected.fbExplanation && corrected.fbCorrect && corrected.fbHelped);
  assert.equal(corrected.fbScore, '0.5');
  assert.match(corrected.feedbackMeasure, /0\.5点/);
  app.setState({ screen: 'retry' });
  assert.match(app.renderVals().retryGoalText, /合格まであと.*点/);
  app.setState({ session: { ...session, correct: app.passLine(), targetIndependent: 0 } });
  assert.match(app.renderVals().retryGoalText, /初回正解/);
  app.setState({ screen: 'clear' });
  assert.equal(app.renderVals().studyTone, 'senior');
}

function verifyPractice(source) {
  const app = learner(source, 1);
  const initial = JSON.stringify(app.curP());
  app.renderVals().openUnits();
  const picker = () => app.renderVals().unitPicker;
  assert.equal(app.renderVals().studyTone, 'standard');
  picker().grades.find(g => g.label === '高3').onClick();
  assert.equal(app.renderVals().studyTone, 'senior');
  picker().subjects.find(s => s.label === '数学').onClick();
  picker().units[0].onClick();
  assert.match(picker().practiceHelp, /通常学習/);
  picker().stages[0].onClick();
  const quiz = app.renderVals();
  assert.equal(quiz.studyTone, 'senior');
  assert.equal(quiz.questionRoleLabel, '単元別練習');
  quiz.introLesson.onReview();
  assert.equal(app.renderVals().introLesson.open, true);
  app.renderVals().introLesson.onStart();
  const first = app.cur();
  app.submit(first.choices.find(c => c !== first.answer));
  assert.match(app.renderVals().attemptNotice, /残り2回$/);
  app.renderVals().reveal();
  const feedback = app.renderVals();
  assert.equal(feedback.studyTone, 'senior');
  assert.equal(feedback.reviewHeading, '解答の確認');
  assert.equal(feedback.feedbackMeasure, '1 / ' + quiz.qTotal + '問 完了');
  assert.match(feedback.answerCopy.ask, /正しい選択肢/);
  assert.equal(feedback.answerCopy.showNext, false);
  feedback.answerCopy.choices[first.choices.indexOf(first.answer)].onClick();
  assert.equal(app.answerCopyPending(), false);
  app.next();
  for (const question of app.state.session?.questions.slice(1) ?? []) {
    app.submit(question.answer);
    const item = app.renderVals();
    assert.equal(item.feedbackAction, item.qIndex === item.qTotal ? '結果を見る' : '次の問題へ');
    item.next();
  }
  assert.equal(app.state.screen, 'unit-finish');
  assert.equal(app.renderVals().studyTone, 'senior');
  assert.ok(picker().review && picker().retry);
  picker().onRetry();
  app.submit(app.cur().answer);
  assert.equal(app.renderVals().feedbackAction, '結果を見る');
  app.next();
  picker().back();
  picker().grades[0].onClick();
  assert.equal(app.renderVals().studyTone, 'standard');
  picker().back();
  assert.equal(app.renderVals().useChildCopy, true);
  assert.equal(JSON.stringify(app.curP()), initial);
}

function verifyCue(app) {
  let peak = 0, end = 0;
  const gain = {
    setValueAtTime() {}, exponentialRampToValueAtTime() {},
    linearRampToValueAtTime(value) { peak = Math.max(peak, value); },
  };
  app._ac = {
    state: 'running', currentTime: 0, destination: {},
    createGain: () => ({ gain, connect() {}, disconnect() {} }),
    createOscillator: () => ({
      frequency: { setValueAtTime() {} }, start() {}, stop(time) { end = time; }, connect() {}, disconnect() {},
    }),
  };
  app.setState({ muted: false, cuesOff: false });
  app.sfx('clear');
  assert.ok(peak > 0 && end > 0);
  const scheduled = { peak, end };
  app.stopLearningCues();
  return scheduled;
}

export function auditHighSchoolPresentation(source) {
  const storage = Object.getOwnPropertyDescriptor(globalThis, 'localStorage');
  Object.defineProperty(globalThis, 'localStorage', {
    configurable: true, value: { getItem: () => null, setItem() {}, removeItem() {} },
  });
  try {
    for (let grade = 1; grade <= 12; grade++) {
      const app = learner(source, grade);
      const home = app.renderVals();
      assert.equal(home.useSchoolCopy, grade >= 10);
      assert.equal(home.useChildCopy, grade < 10);
      assert.equal(home.drillFilters[1].label, grade >= 10 ? '算数' : 'さんすう');
      assert.ok(home.drillCards.every(card => typeof card.onStart === 'function'));
      if (grade >= 10) verifyDaily(app);
    }
    verifyPractice(source);
    const senior = learner(source, 12);
    senior.openUnitPicker(1, 'math');
    assert.equal(senior.renderVals().studyTone, 'standard');
    const high = verifyCue(learner(source, 12)), low = verifyCue(learner(source, 1));
    assert.ok(high.peak < low.peak && high.end < low.end);
  } finally {
    if (storage) Object.defineProperty(globalThis, 'localStorage', storage);
    else delete globalThis.localStorage;
  }
}
