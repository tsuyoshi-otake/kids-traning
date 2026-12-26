import assert from 'node:assert/strict';

const unitId = 'math.g5.rate-statistics';
const profileKey = 'kt_profiles_v1';
const settingsKey = 'kt_settings_v1';

function reopen(Component) {
  const app = new Component();
  app.props = {};
  app.scheduleAutoAdvance = () => {};
  app.componentDidMount();
  // The practice export does not open daily sessions at startup. Exercise the
  // normal export's recovery decision against the same storage in both audits.
  if (app.state.session === null) app.restoreLearningCheckpoint();
  return app;
}

function seed(Component, values) {
  values.clear();
  values.set('kt_parent_pin_v1', '4826');
  values.set('kt_muted_v1', '1');
  values.set(settingsKey, JSON.stringify({ schoolGrade:5, preferSchoolGrade:true,
    count:10, pass:7, topics:{ soroban:false } }));

  const app = reopen(Component);
  const p = app.curP();
  Object.assign(p, { xp:36, stars:7, streak:2, passBlockedStreak:1 });
  const stage = app.unitStages(unitId)[0];
  assert.equal(app.changeStudyTarget(unitId, { stage, date:'2027-01-10', goal:85 }), true);
  assert.equal(app.recordStudyResult(5, unitId, stage, false), true);
  const q = app.genFor(unitId, p, stage);
  app.recordUnitAttempt({ id:unitId, stage, prior:new Map() }, q, false);

  const session = app.buildSession(p, 1);
  app.setState({ ...app.freshQ(), session, screen:'quiz' });
  app.finishScoredQuestion(app.cur(), 0);
  assert.equal(app.state.screen, 'feedback');
  const evidenceUnit = app.cur().unitId;
  app.next();
  assert.equal(session.idx, 1);
  assert.equal(app.pauseLearning(false), true);

  const planKey = app.studyPlanKey();
  const plan = JSON.parse(values.get(planKey));
  assert.equal(plan.targets[unitId].goal, 85);
  assert.equal(plan.results[unitId].length, 1);
  assert.equal(app.unitReviewStats(p)[unitId].attempts, 1);
  assert.equal(app.readLearningHistory().length, 1);
  assert.equal(p.unitStats[evidenceUnit].attempts, 1);

  const checkpointKey = app.learningCheckpointKey();
  return { planKey, plan, evidenceUnit, checkpointKey, checkpoint:values.get(checkpointKey),
    unitKey:app.unitReviewKey(), historyKey:app.learningHistoryKey(),
    profile:{ name:p.name, grade:p.grade, xp:p.xp, stars:p.stars, streak:p.streak },
    prompt:app.cur().prompt, settings:app.state.settings };
}

function assertOriginal(app, fixture) {
  const p = app.curP();
  assert.equal(p.passBlockedStreak, 1);
  for (const [key, value] of Object.entries(fixture.profile)) assert.equal(p[key], value, key);
  assert.equal(p.unitStats[fixture.evidenceUnit].attempts, 1);
  assert.deepEqual(app.studyPlan().targets, fixture.plan.targets);
  assert.deepEqual(app.studyPlan().results, fixture.plan.results);
  assert.equal(app.unitReviewStats(p)[unitId].attempts, 1);
  assert.equal(app.readLearningHistory().length, 1);
  assert.equal(app.state.screen, 'quiz');
  assert.equal(app.state.session.idx, 1);
  assert.equal(app.cur().prompt, fixture.prompt);
}

function assertReset(app, fixture, mode) {
  const p = app.curP(), full = mode === 'full';
  assert.equal(p.name, fixture.profile.name);
  assert.equal(p.grade, fixture.profile.grade);
  assert.equal(p.xp, full ? 0 : fixture.profile.xp);
  assert.equal(p.stars, full ? 0 : fixture.profile.stars);
  assert.equal(p.streak, 0);
  assert.equal(p.passBlockedStreak, 0);
  const session = { correct:8, passLine:8, targetAsked:4, targetIndependent:2 };
  const afterReset = { ...p };
  assert.equal(app.sessionPassOutcome(afterReset, session).pass, false, 'reset must start a new grace streak');
  assert.equal(app.sessionPassOutcome(afterReset, session).grace, true, 'second consecutive block still qualifies');
  assert.equal(p.unitStats[fixture.evidenceUnit].attempts, 0);
  assert.deepEqual(app.studyPlan().targets, full ? {} : fixture.plan.targets);
  assert.deepEqual(app.studyPlan().results, {});
  assert.deepEqual(app.unitReviewStats(p), {});
  assert.deepEqual(app.readLearningHistory(), []);
  assert.equal(app.state.session, null);
  assert.equal(app.state.screen, 'start');
  assert.deepEqual(app.state.settings, fixture.settings);
  assert.equal(app.state.muted, true);
  assert.equal(app.parentPin(), '4826');
}

function checkCheckpointRevisions(Component, values, fixture) {
  const legacy = JSON.parse(fixture.checkpoint);
  delete legacy.resetAt;
  for (const oldCheckpoint of [fixture.checkpoint, JSON.stringify(legacy)]) {
    values.set(fixture.checkpointKey, oldCheckpoint);
    assertReset(reopen(Component), fixture, 'full');
  }

  const ready = reopen(Component);
  const session = ready.buildSession(ready.curP(), 1);
  ready.setState({ ...ready.freshQ(), session, screen:'quiz' });
  assert.equal(ready.pauseLearning(false), true);
  const resumed = reopen(Component);
  assert.equal(resumed.state.screen, 'quiz');
  assert.equal(resumed.state.session.idx, 0);
  assert.equal(resumed.cur().prompt, session.questions[0].prompt);
}

export function auditLearningReset(app) {
  const Component = app.constructor;
  const values = new Map(), completions = [];
  const realNow = Date.now;
  let now = Date.UTC(2026, 11, 26, 12), fault = null, faultHits = 0;
  function rejectFault(method, key) {
    if (fault?.method !== method || fault.key !== key) return;
    faultHits++;
    throw new Error(`injected ${method} failure for ${key}`);
  }
  const localStorage = {
    getItem(key) { rejectFault('getItem', key); return values.get(key) ?? null; },
    setItem(key, value) { rejectFault('setItem', key); values.set(key, String(value)); },
    removeItem(key) { rejectFault('removeItem', key); values.delete(key); },
  };
  const window = { addEventListener() {}, removeEventListener() {},
    __kidsTrainingHost:{ profileName:'リセット検証' },
    chrome:{ webview:{ postMessage(message) {
      if (message.startsWith('kidsTraining.resetApplied:')) completions.push(message);
    } } },
  };
  const document = { hidden:true, addEventListener() {}, removeEventListener() {} };
  const globals = { window, document, localStorage };
  const descriptors = Object.keys(globals).map(name => [name, Object.getOwnPropertyDescriptor(globalThis, name)]);
  const options = { screen:'start', notifyHost:true };

  try {
    Date.now = () => now;
    for (const [name, value] of Object.entries(globals)) {
      Object.defineProperty(globalThis, name, { value, configurable:true, writable:true });
    }
    for (const { method, key, mode } of [
      { method:'getItem', key:fixture => fixture.planKey, mode:'history' },
      { method:'setItem', key:fixture => fixture.planKey, mode:'history' },
      { method:'removeItem', key:fixture => fixture.unitKey, mode:'history' },
      { method:'removeItem', key:fixture => fixture.checkpointKey, mode:'full' },
      { method:'removeItem', key:fixture => fixture.historyKey, mode:'history' },
      { method:'setItem', key:() => profileKey, mode:'full' },
    ]) {
      const fixture = seed(Component, values);
      const before = reopen(Component);
      assertOriginal(before, fixture);

      // Open a fresh runtime so a cached study plan cannot hide the read failure.
      const active = reopen(Component);
      const snapshot = new Map(values);
      completions.length = 0;
      now += 1000;
      fault = { method, key:key(fixture) };
      faultHits = 0;
      const applied = active.applyLearningReset(mode, options);
      assert.ok(faultHits > 0, `${method} ${fault.key} was never called`);

      assert.equal(applied, false, `${method} ${fault.key} reported success`);
      assert.deepEqual(completions, []);
      assert.deepEqual(values, snapshot, 'failed reset must restore the exact persisted records');
      assert.match(active.state.resetError, /保存できません/);
      fault = null;
      assertOriginal(active, fixture);
      const restarted = reopen(Component);
      assertOriginal(restarted, fixture);
      now += 1000;
      assert.equal(restarted.applyLearningReset(mode, options), true);
      assert.deepEqual(completions, [`kidsTraining.resetApplied:${mode}`]);
      assertReset(restarted, fixture, mode);
      assertReset(reopen(Component), fixture, mode);
      if (mode === 'full' && method === 'removeItem') checkCheckpointRevisions(Component, values, fixture);
    }

    const fixture = seed(Component, values);
    const review = JSON.parse(values.get(fixture.unitKey));
    const other = { ...review.profiles[0], owner:'other', retainedField:'別の学習者' };
    review.profiles.push(other);
    values.set(fixture.unitKey, JSON.stringify(review));
    const active = reopen(Component);
    fault = { method:'setItem', key:fixture.unitKey };
    assert.equal(active.applyLearningReset('history', options), false);
    assert.deepEqual(JSON.parse(values.get(fixture.unitKey)), review);
    fault = null;
    assertOriginal(active, fixture);
    assert.equal(active.applyLearningReset('history', options), true);
    assert.deepEqual(JSON.parse(values.get(fixture.unitKey)).profiles, [other]);
  } finally {
    Date.now = realNow;
    for (const [name, descriptor] of descriptors) {
      if (descriptor) Object.defineProperty(globalThis, name, descriptor);
      else delete globalThis[name];
    }
  }
}
