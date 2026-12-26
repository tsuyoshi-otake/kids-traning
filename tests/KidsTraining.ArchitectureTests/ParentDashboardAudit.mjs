import assert from 'node:assert/strict';

export function auditParentDashboard(app) {
  const saved = new Map([['kt_parent_pin_v1', '8042']]);
  const storage = {
    getItem: key => saved.get(key) ?? null,
    setItem: (key, value) => saved.set(key, value),
    removeItem: key => saved.delete(key),
  };
  const panels = { scrollTop: 150 };
  let opened = false;
  let focusedTitle = false;
  let focusedTrigger = false;
  const dialog = {
    open: false,
    showModal() { this.open = opened = true; },
    querySelector: () => ({ focus: () => { focusedTitle = true; } }),
  };
  const elements = new Map([
    ['.kt-parent-panels', panels],
    ['.kt-learning-reset-dialog', dialog],
    ['[data-learning-reset-trigger="history"]', { focus: () => { focusedTrigger = true; } }],
  ]);
  const documentStub = { querySelector: selector => elements.get(selector) ?? null };
  const previous = new Map(['localStorage', 'document'].map(key =>
    [key, Object.getOwnPropertyDescriptor(globalThis, key)]));

  try {
    Object.defineProperty(globalThis, 'localStorage', { value: storage, configurable: true });
    Object.defineProperty(globalThis, 'document', { value: documentStub, configurable: true });
    const learner = app.ensureLearningProfile({ name: 'テスト', grade: 3, mastery: {} });
    app.setState({ profiles: [learner], profileIdx: 0, settings: app.defaultSettings(), screen: 'start' });

    app.goParent();
    app.selectParentSection('data');
    assert.equal(app.state.screen, 'emergency');
    assert.deepEqual(app.renderVals().parentSections, []);
    assert.equal(app.renderVals().parentAnalysis, null);
    for (const digit of saved.get('kt_parent_pin_v1')) app.pinPress(digit);

    let view = assertSection(app, 'results');
    assert.ok(view.parentAnalysis && view.masteryRows.length > 0);
    view.requestFullReset();
    assert.ok(!opened && !app.state.resetConfirming, 'only data management can open a reset dialog');
    view.parentSections[1].onSelect();
    assert.equal(panels.scrollTop, 0);
    view = assertSection(app, 'settings');
    assert.equal(view.parentAnalysis, null);
    assert.ok(view.topicToggles.length > 0);

    view.parentSections[2].onSelect();
    view = assertSection(app, 'data');
    view.requestHistoryReset();
    assert.ok(opened && focusedTitle && app.state.resetConfirming);
    view.parentSections[1].onSelect();
    assertSection(app, 'data');
    app.cancelLearningReset();
    assert.ok(focusedTrigger && !app.state.resetConfirming);
    assertSection(app, 'data');

    app.backStart();
    app.goParent();
    assert.equal(app.state.screen, 'emergency');
    for (const digit of saved.get('kt_parent_pin_v1')) app.pinPress(digit);
    assertSection(app, 'results');
  } finally {
    for (const [key, descriptor] of previous) {
      if (descriptor) Object.defineProperty(globalThis, key, descriptor);
      else delete globalThis[key];
    }
  }
}

function assertSection(app, selected) {
  assert.equal(app.state.screen, 'parent');
  const view = app.renderVals();
  assert.deepEqual(view.parentSections.map(item => item.label), ['成績', '学習設定', 'データ管理']);
  assert.deepEqual(view.parentSections.filter(item => item.selected).map(item => item.id),
    [`kt-parent-switch-${selected}`]);
  assert.deepEqual([view.parentShowsResults, view.parentShowsSettings, view.parentShowsData],
    ['results', 'settings', 'data'].map(section => section === selected));
  return view;
}
