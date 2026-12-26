import assert from 'node:assert/strict';

const profilesKey = 'kt_profiles_v1';
const checkpointKey = 'kt_session_checkpoint_v1';

function loadLearner(Component) {
  const app = new Component();
  app.props = {};
  app.scheduleAutoAdvance = () => {};
  // runtime.js replaces logic.state and forwards only prevProps to the logic.
  app.setState = function (update, callback) {
    const patch = typeof update === 'function' ? update(this.state) : update;
    this.state = {...this.state, ...patch};
    this.componentDidUpdate(this.props);
    callback?.();
  };
  app.componentDidMount();
  return app;
}

function triangle(sessionRole) {
  return {
    grade:2, unitGrade:2, unitId:'math.g2.shape', topic:'shape', difficulty:2,
    mode:'choices', isShape:true, figureKind:'rightTriangle', sessionRole,
    prompt:'この 形の なまえは？', answer:'直角三角形', choices:['正方形','まる','長方形','直角三角形'],
    explanation:'かどが 1つ 直角の 三角形だよ。',
  };
}

function choose(app, answer) {
  const index = app.cur().choices.indexOf(answer);
  assert.notEqual(index, -1);
  app.renderVals().choices[index].onClick();
}

function showQuestion(app, session) {
  app.setState({...app.freshQ(), session, screen:'quiz'});
  app.setIntroLesson(app.cur(), false);
}

function checkUpdatesAndFlush(Component, { data, writes, blocked, failedWrites, advance, scheduled, pauses }) {
  const app = loadLearner(Component);
  const session = app.buildSession(app.curP(), 1);
  session.questions[0] = triangle(session.rolePlan[0]);
  showQuestion(app, session);
  advance(120);
  const beforeQuietUpdate = writes.length;
  const beforeQuietTimers = scheduled();
  let snapshots = 0;
  const checkpointState = app.checkpointState.bind(app);
  app.checkpointState = () => { snapshots++; return checkpointState(); };
  app.setState({speakingEnglish:'音声ボタンの表示'});
  advance(120);
  app.setState({speakingEnglish:''});
  advance(120);
  assert.equal(scheduled(), beforeQuietTimers, 'display-only updates must not schedule a save');
  assert.equal(writes.length, beforeQuietUpdate, 'display-only updates must not write learning data');
  assert.equal(snapshots, 0);
  for (const field of ['firstReason', 'hsStepMiss', 'sbBoard', 'waHint', 'typed', 'stallHelp']) {
    assert.ok(app.checkpointChangedSince({...app.state, [field]:Symbol()}), field);
  }

  choose(app, 'まる');
  assert.match(app.renderVals().attemptNotice, /三角じょうぎの 直角/);
  assert.equal(snapshots, 0, 'scheduling must not build an intermediate checkpoint');
  advance(120);
  assert.equal(snapshots, 1, 'a save needs only one checkpoint snapshot');
  const oldCheckpoint = data.get(checkpointKey);
  const saved = JSON.parse(oldCheckpoint);
  assert.equal(saved.choiceMiss, 1);
  assert.equal(saved.retryHint, app.state.retryHint);
  assert.deepEqual(writes.slice(beforeQuietUpdate), [checkpointKey]);

  const oldProfile = data.get(profilesKey);
  choose(app, '直角三角形');
  assert.equal(app.state.screen, 'feedback');
  assert.equal(app.state.lastResult.points, .5);
  blocked.add(profilesKey);
  blocked.add(checkpointKey);
  advance(120);
  assert.deepEqual(new Set(failedWrites), new Set([profilesKey, checkpointKey]));
  assert.equal(data.get(profilesKey), oldProfile);
  assert.equal(data.get(checkpointKey), oldCheckpoint);
  assert.equal(app.pauseLearning(true), false);
  assert.equal(pauses.length, 0, 'the host must stay open when saving fails');

  blocked.clear();
  assert.equal(app.flushProfilesSave(false), true);
  assert.equal(app.flushLearningCheckpoint(false), true);
  assert.equal(JSON.parse(data.get(profilesKey))[0].xp, app.curP().xp);
  const feedback = JSON.parse(data.get(checkpointKey));
  assert.equal(feedback.screen, 'feedback');
  assert.equal(feedback.session.correct, .5);
  const beforePause = snapshots;
  assert.equal(app.pauseLearning(true), true);
  assert.equal(snapshots - beforePause, 1, 'pausing must capture the final state exactly once');
  assert.deepEqual(pauses, ['kidsTraining.pause']);
  assert.equal(app.readLearningHistory().length, 1, 'retrying storage must not score again');
}

function showFinalFeedback(app, attempt) {
  const session = app.buildSession(app.curP(), attempt);
  session.questions = session.rolePlan.map(triangle);
  session.idx = session.rolePlan.length - 1;
  // Of the first nine responses, only two target questions were wrong.
  session.correct = 7;
  session.targetAsked = 3;
  session.targetIndependent = 1;
  showQuestion(app, session);
  choose(app, '直角三角形');
  assert.equal(app.state.screen, 'feedback');
  assert.equal(app.scoreShortfall(session), 0);
  assert.equal(app.targetGoalMet(session), false);
}

function checkPassStreak(Component, { data, advance }) {
  const first = loadLearner(Component);
  showFinalFeedback(first, 1);
  advance(120);
  assert.equal(Number(JSON.parse(data.get(profilesKey))[0].passBlockedStreak) || 0, 0);
  assert.equal(JSON.parse(data.get(checkpointKey)).screen, 'feedback');

  first.renderVals().next();
  assert.equal(first.state.screen, 'retry');
  advance(120);
  assert.equal(data.has(checkpointKey), false);
  assert.equal(JSON.parse(data.get(profilesKey))[0].passBlockedStreak, 1);
  const second = loadLearner(Component);
  assert.equal(second.curP().passBlockedStreak, 1);

  showFinalFeedback(second, 2);
  advance(120);
  assert.equal(JSON.parse(data.get(profilesKey))[0].passBlockedStreak, 1);
  second.renderVals().next();
  assert.equal(second.state.screen, 'clear');
  advance(120);
  assert.equal(data.has(checkpointKey), false);
  assert.equal(JSON.parse(data.get(profilesKey))[0].passBlockedStreak, 0);
  assert.equal(loadLearner(Component).curP().passBlockedStreak, 0);
}

export function auditLearningSave(app) {
  const data = new Map(), writes = [], blocked = new Set(), failedWrites = [], pauses = [];
  const timers = new Map();
  let now = Date.UTC(2026, 11, 26), serial = 0;
  const realNow = Date.now;
  const mocks = {
    localStorage:{
      getItem:key => data.get(key) ?? null,
      setItem(key, value) {
        if (blocked.has(key)) {
          failedWrites.push(key);
          throw new Error(`injected write failure for ${key}`);
        }
        data.set(key, String(value));
        if (key === profilesKey || key === checkpointKey) writes.push(key);
      },
      removeItem:key => data.delete(key),
    },
    window:{ addEventListener() {}, removeEventListener() {},
      __kidsTrainingHost:{profileName:'保存検証', schoolGrade:2, preferSchoolGrade:true, questionCount:10, passLine:8},
      chrome:{webview:{postMessage(message) { if (message === 'kidsTraining.pause') pauses.push(message); } }},
    },
    document:{hidden:true, addEventListener() {}, removeEventListener() {}},
    setTimeout(callback, delay) {
      const id = ++serial;
      timers.set(id, {callback, due:now + delay});
      return id;
    },
    clearTimeout:id => timers.delete(id),
  };
  const descriptors = Object.keys(mocks).map(name => [name, Object.getOwnPropertyDescriptor(globalThis, name)]);
  function advance(ms) {
    now += ms;
    for (const [id, timer] of [...timers]) {
      if (timer.due <= now && timers.delete(id)) timer.callback();
    }
  }

  try {
    Date.now = () => now;
    for (const [name, value] of Object.entries(mocks)) {
      Object.defineProperty(globalThis, name, {value, configurable:true, writable:true});
    }
    data.set('kt_muted_v1', '1');
    checkUpdatesAndFlush(app.constructor, {data, writes, blocked, failedWrites, advance, scheduled:() => serial, pauses});
    timers.clear();
    data.clear();
    data.set('kt_muted_v1', '1');
    checkPassStreak(app.constructor, {data, advance});
  } finally {
    Date.now = realNow;
    for (const [name, descriptor] of descriptors) {
      if (descriptor) Object.defineProperty(globalThis, name, descriptor);
      else delete globalThis[name];
    }
  }
}
