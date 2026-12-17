import assert from 'node:assert/strict';

export function auditRegularEncouragement(runtime) {
  const app = new runtime.constructor();
  app.props ||= {};
  const profile = app.ensureLearningProfile({ name: 'テスト', grade: 1, mastery: {}, xp: 0, stars: 0 });
  const unit = 'math.g1.add';
  const question = { ...app.genFor(unit, profile, 1), sessionRole: 'target' };
  const session = {
    idx: 0, attempt: 1, rolePlan: [...Array(9).fill('mixed'), 'exit'], questions: [question],
    activeTargetTopic: unit, supportTopics: {}, targetAsked: 1, targetIndependent: 0
  };
  const result = { q: question, correct: true, combo: 0, points: 1, stars: 1, xp: 12 };
  app.setState({ settings: app.defaultSettings(), muted: true, profiles: [profile], profileIdx: 0,
    screen: 'feedback', session, lastResult: result });
  const before = JSON.stringify([profile, session, result]);
  const first = app.renderVals().regularCheer;
  assert.match(first.text, /1もんめ/);
  assert.deepEqual(app.renderVals().regularCheer, first);
  assert.equal(JSON.stringify([profile, session, result]), before);

  const cheer = (idx, grade, details = {}, fields = {}) => {
    app.setState({
      session: { ...session, idx },
      lastResult: { ...result, ...details, q: { ...question, grade, ...fields } }
    });
    return app.regularEncouragement();
  };
  for (let grade = 1; grade <= 12; grade++) {
    assert.match(cheer(4, grade).text, /はんぶん|おりかえし/);
    assert.match(cheer(8, grade).text, /あと 1もん/);
    assert.match(cheer(9, grade).text, /さいご|やりきった/);
    const helped = cheer(4, grade, { helped: true });
    assert.equal(helped.icon, '🌱');
    assert.match(helped.text, /なお/);
    assert.notEqual(cheer(4, grade, { helped: true, viaSteps: true }).text, helped.text);
    assert.match(cheer(4, grade, { helped: true }, { mode: 'type' }).text, /うちなお|キー/);
    assert.match(cheer(4, grade, {}, { practiceStep: 'similar' }).text, /にた/);
    assert.match(cheer(4, grade, {}, { practiceStep: 'spaced-1-concept' }).text, /おもいだ|ふくしゅう/);
    const miss = { correct: false, revealed: true, points: 0, stars: 0, xp: 0 };
    assert.equal(cheer(3, grade, miss), null);
    assert.equal(cheer(3, grade, { ...miss, copied: true }).icon, '✓');
    assert.equal(app.state.lastResult.points, 0);
  }
  app.setState({ session: { ...session, unitPractice: {} } });
  assert.equal(app.regularEncouragement(), null);
  for (const screen of ['quiz', 'drill', 'unit-finish', 'clear', 'start']) {
    app.setState({ screen, session, lastResult: result });
    assert.equal(app.regularEncouragement(), null, screen);
  }
}
