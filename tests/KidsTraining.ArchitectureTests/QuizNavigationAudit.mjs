import assert from 'node:assert/strict';

// Exercise the rendered 「つぎへ」 and 「わからない・こたえを みる」 callbacks.
// Calling next() and revealAnswer() directly would bypass the learner's buttons.
export function auditQuizNavigation(runtime) {
  const clock = globalThis.performance;
  const bridge = Object.getOwnPropertyDescriptor(globalThis, 'KtAndroid');
  const { setTimeout, clearTimeout } = globalThis;
  const timers = new Map();
  let now = 0;
  try {
    globalThis.performance = {now: () => now};
    globalThis.setTimeout = (fn, ms) => { timers.set(fn, ms); return fn; };
    globalThis.clearTimeout = fn => timers.delete(fn);
    for (const mode of ['daily', 'unit', 'android']) for (const automatic of [false, true]) {
      const android = mode === 'android';
      if (android) globalThis.KtAndroid = {};
      else delete globalThis.KtAndroid;
      const app = new runtime.constructor();
      app.props = {};
      const p = app.ensureLearningProfile({name:'テスト', grade:2, stars:0, xp:0, mastery:{}});
      app.setState({profiles:[p], profileIdx:0, screen:'start', muted:true,
        settings:{...app.defaultSettings(), schoolGrade:2, preferSchoolGrade:true}});
      const item = app.curriculumUnit('math.g2.clock');
      const questions = [11, 8, 2].map(hour => ({
        ...app.clockReadingQuestion(hour, 30, 'both'),
        unitId:item.id, grade:2, difficulty:2, sessionRole:'mixed',
      }));
      if (mode !== 'daily') {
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
      const advance = app._autoAdvanceTimer;
      assert.equal(timers.get(advance), 6000, `${mode}: show the correct answer for six seconds`);
      if (automatic) {
        // Restoring a checkpoint can schedule another timer for the same question.
        app.scheduleAutoAdvance();
        assert.ok(!timers.has(advance));
        advance();
        assert.equal(app.state.screen, 'feedback');
        const restored = app._autoAdvanceTimer;
        assert.equal(timers.get(restored), 6000);
        timers.delete(restored);
        restored();
        feedback.next();
        assert.equal(app.state.screen, 'quiz');
        assert.equal(app.state.session.idx, 1, 'timer and manual Next must advance once');
        if (android) {
          app.submit(app.cur().answer);
          const pending = app._autoAdvanceTimer;
          assert.equal(timers.get(pending), 6000);
          app.leaveUnitPractice();
          assert.ok(!timers.has(pending), 'leaving the unit cancels the pending advance');
          pending();
          assert.equal(app.state.screen, 'unit-picker');
        }
        continue;
      }
      const box = {left:160, right:300, top:560, bottom:610};
      verifyNextShortcut(app, feedback, box, android);
      assert.ok(!timers.has(advance), 'manual Next cancels the pending advance');
      advance();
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
      assert.ok(!app._autoAdvanceTimer, 'a revealed answer still requires copying');
      app.activateLearningControl({key:'Enter',preventDefault(){assert.fail('Enter skipped the copy gate');}});
      assert.equal(app.state.session.idx, 1);
    }
  } finally {
    if (bridge) Object.defineProperty(globalThis, 'KtAndroid', bridge);
    else delete globalThis.KtAndroid;
    globalThis.performance = clock;
    globalThis.setTimeout = setTimeout;
    globalThis.clearTimeout = clearTimeout;
  }
}

function verifyNextShortcut(app, feedback, box, android) {
  const previous = Object.getOwnPropertyDescriptor(globalThis, 'document');
  const body = {tagName:'BODY'};
  let dialog = false, clicks = 0;
  const next = {
    getBoundingClientRect: () => box,
    click() { clicks++; feedback.next({currentTarget:next}); },
  };
  globalThis.document = {
    body,
    querySelector(selector) {
      if (selector === '.kt-feedback-next') return next;
      return selector.includes('aria-modal') && dialog ? {} : null;
    },
  };
  const press = options => {
    const event = {key:'Enter', target:body, preventDefault(){this.defaultPrevented=true;}, ...options};
    app.activateLearningControl(event);
    return event.defaultPrevented;
  };
  try {
    for (const options of [{repeat:true}, {isComposing:true}, {keyCode:229}, {defaultPrevented:true},
      {ctrlKey:true}, {shiftKey:true}, {key:' '}, {target:{tagName:'INPUT'}}, {target:{tagName:'BUTTON'}}]) {
      press(options);
    }
    let readerClicks = 0;
    press({target:{getAttribute:()=>'button',click(){readerClicks++;}}});
    assert.equal(readerClicks, 1, 'focused controls retain Enter');
    dialog = true;
    press();
    assert.equal(clicks, 0, 'shortcut must respect focus, modifiers, IME, repeats and dialogs');
    dialog = false;
    if (android) {
      assert.ok(!press(), 'the Enter shortcut is PC-only');
      assert.equal(clicks, 0);
      next.click();
    } else {
      assert.ok(press(), 'a fresh Enter must activate Next');
    }
    press();
    assert.equal(clicks, 1, 'a second Enter on the next quiz must not activate the old control');
  } finally {
    if (previous) Object.defineProperty(globalThis, 'document', previous);
    else delete globalThis.document;
  }
}
