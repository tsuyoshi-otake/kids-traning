import assert from 'node:assert/strict';

// Exercise the rendered 「つぎへ」 and 「わからない・こたえを みる」 callbacks.
// Calling next() and revealAnswer() directly would bypass the learner's buttons.
export function auditQuizNavigation(runtime) {
  const clock = globalThis.performance;
  let now = 0;
  try {
    globalThis.performance = {now: () => now};
    for (const unit of [false, true]) {
      const app = new runtime.constructor();
      app.props = {};
      app.scheduleAutoAdvance = () => {};
      const p = app.ensureLearningProfile({name:'テスト', grade:2, stars:0, xp:0, mastery:{}});
      app.setState({profiles:[p], profileIdx:0, screen:'start', muted:true,
        settings:{...app.defaultSettings(), schoolGrade:2, preferSchoolGrade:true}});
      const item = app.curriculumUnit('math.g2.clock');
      const questions = [11, 8, 2].map(hour => ({
        ...app.clockReadingQuestion(hour, 30, 'both'),
        unitId:item.id, grade:2, difficulty:2, sessionRole:'mixed',
      }));
      if (unit) {
        app.beginUnitSet(item, 2, questions);
      } else {
        const session = app.buildSession(p, 1);
        session.questions[0] = questions[0];
        app.generateSessionQuestion = () => questions[1];
        app.setState({...app.freshQ(), session, screen:'quiz'});
      }
      const first = app.renderVals();
      app.submit(app.cur().answer);
      const feedback = app.renderVals();
      const box = {left:160, right:300, top:560, bottom:610};
      feedback.next({currentTarget:{getBoundingClientRect: () => box}});
      feedback.next();
      assert.equal(app.state.screen, 'quiz');
      assert.equal(app.state.session.idx, 1, 'repeated Next must advance once');
      function tapStopped(clientX, clientY) {
        let stopped = false;
        app.renderVals().guardNextTap({clientX, clientY, preventDefault() {}, stopPropagation() { stopped = true; }});
        return stopped;
      }
      assert.ok(tapStopped(230, 580), 'the old Next area can cover an answer choice');
      assert.ok(!tapStopped(140, 580) && !tapStopped(230, 520), 'other choices must respond immediately');
      const before = JSON.stringify([app.state.session, p]);
      app.renderVals().reveal();
      now += 599;
      app.renderVals().reveal();
      assert.equal(app.state.screen, 'quiz', 'a rapid tap revealed the new answer');
      assert.equal(JSON.stringify([app.state.session, p]), before, 'a blocked tap changed progress');
      now += 1;
      assert.ok(!tapStopped(230, 580), 'the old Next area must become interactive again');
      first.reveal();
      assert.equal(app.state.screen, 'quiz', 'a stale control affected a different question');
      app.renderVals().reveal();
      assert.equal(app.state.screen, 'feedback');
      assert.ok(app.state.lastResult.revealed && app.answerCopyPending());
      assert.equal(app.state.session.idx, 1);
    }
  } finally {
    globalThis.performance = clock;
  }
}
