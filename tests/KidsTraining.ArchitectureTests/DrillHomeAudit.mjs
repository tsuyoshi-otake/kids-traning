import assert from 'node:assert/strict';

const cardIds = view => view.drillCards.map(card => card.id);

function selectFilter(app, label) {
  const filter = app.renderVals().drillFilters.find(entry => entry.label === label);
  assert.ok(filter, `missing drill filter: ${label}`);
  filter.onClick();
  const next = app.renderVals();
  assert.deepEqual(next.drillFilters.filter(entry => entry.pressed === 'true').map(entry => entry.label), [label]);
  return next;
}

export function auditDrillHome(app) {
  const descriptor = Object.getOwnPropertyDescriptor(globalThis, 'localStorage');
  const storage = new Map();
  const instances = [];
  const home = grade => {
    const client = new app.constructor();
    instances.push(client);
    client.props = {};
    client.sfx = () => {};
    client.rand = min => min;
    const profile = client.ensureLearningProfile({ name: 'キッズ', grade, stars: 7, xp: 25, mastery: {} });
    client.setState({
      screen: 'start', profiles: [profile], profileIdx: 0, muted: true,
      settings: { ...client.defaultSettings(), schoolGrade: grade },
    });
    return client;
  };

  try {
    Object.defineProperty(globalThis, 'localStorage', { configurable: true, writable: true, value: {
      getItem: key => storage.get(key) ?? null,
      setItem: (key, value) => storage.set(key, String(value)),
      removeItem: key => storage.delete(key),
    } });

    for (const [grade, firstCards] of [[1, ['g1', 'k1']], [2, ['g2', 'k2']], [3, ['d3']]]) {
      const client = home(grade), view = client.renderVals(), ids = cardIds(view);
      assert.equal(view.drillHome.featured, 'yes');
      assert.deepEqual(view.drillFilters.filter(entry => entry.pressed === 'true').map(entry => entry.label), ['おすすめ']);
      assert.equal(new Set(ids).size, 4);
      assert.equal(ids.length, 4);
      assert.deepEqual(ids.slice(0, firstCards.length), firstCards, `grade ${grade} should feature its courses first`);
      assert.ok(ids.every(id => client.drillCourse(id).grade <= grade), `grade ${grade} should not suggest a later grade`);
      assert.equal(view.drillHome.hasRecent, false);
    }

    const client = home(2);
    const progress = client.readDrillProgress();
    progress.g2.stages[0].runs = 1;
    client.writeDrillProgress(progress);
    const saved = [...storage], profile = JSON.stringify(client.curP());
    const recommended = cardIds(client.renderVals());
    const subjects = [
      ['さんすう', ['g1', 'g2', 'h2n', 'h2', 'p2', 'd3']],
      ['こくご', ['k1', 'k2', 'punct', 'writing']],
      ['えいご', ['alpha', 'picture', 'listen', 'spell', 'talk', 'sounds', 'sentences']],
      ['キー', ['typing', 'kana']],
    ];
    const all = selectFilter(client, 'すべて');
    assert.equal(all.drillHome.featured, 'no');
    assert.equal(new Set(cardIds(all)).size, 19);
    assert.deepEqual(cardIds(all).sort(), subjects.flatMap(([, ids]) => ids).sort());
    for (const [label, ids] of subjects) {
      assert.deepEqual(cardIds(selectFilter(client, label)).sort(), [...ids].sort());
      assert.deepEqual(cardIds(selectFilter(client, label)).sort(), [...ids].sort(), `selecting ${label} again should keep it active`);
    }
    assert.deepEqual(cardIds(selectFilter(client, 'おすすめ')), recommended);
    assert.equal(client.state.screen, 'start');
    assert.equal(JSON.stringify(client.curP()), profile);
    assert.deepEqual([...storage], saved);

    const view = () => client.renderVals();
    const stage = 1;
    const course = client.drillCourse('g2');
    const { from, to } = client.drillStageRange(course, stage);
    const recentTitle = `${course.title} ・ ステージ ${stage + 1}`;
    view().drillCards.find(card => card.id === 'g2').onStart();
    assert.equal(client.state.screen, 'drill-stage');
    view().drillStageView.stages[stage].onClick();
    assert.equal(client.state.screen, 'drill-mode');
    view().drillModeView.onSecond();
    assert.equal(client.drillQuestion().no, from + 1);
    assert.equal(view().drillView.showPick, true);
    view().drillView.picks.find(pick => pick.label === String(client.drillQuestion().ans)).onClick();
    client.drillFlushEcho();
    view().drillView.onExit();
    assert.equal(client.state.screen, 'start');
    assert.equal(client.readDrillProgress().g2.stages[stage].idx, 1);
    assert.equal(client.readDrillLog().runs.length, 0);

    const interrupted = [...storage];
    const [resume, ...other] = view().drillHome.recent;
    assert.equal(view().drillHome.hasRecent, true);
    assert.equal(other.length, 0);
    assert.equal(resume.label, 'つづきから');
    assert.equal(resume.title, recentTitle);
    resume.onClick();
    assert.equal(client.state.screen, 'drill-mode');
    assert.equal(client.state.drillCourseChoice, course.id);
    assert.equal(client.state.drillStageChoice, stage);
    assert.equal(view().drillModeView.stagePressed, 'true');
    assert.deepEqual([...storage], interrupted, 'opening a shortcut must not change saved progress');
    view().drillModeView.onFirst();
    assert.equal(client.state.drill.answerMode, 'input');
    assert.equal(client.state.drill.perfect, 1);
    assert.equal(view().drillView.showPad, true);
    for (let no = from + 2; no <= to; no += 1) {
      const question = client.drillQuestion();
      assert.equal(question.no, no, 'resume should continue at the next unanswered question in the same stage');
      const { pad } = view().drillView;
      for (const digit of String(question.ans)) pad.find(key => key.label === digit).onClick();
      pad.find(key => key.label === 'OK').onClick();
      client.drillFlushEcho();
    }
    assert.equal(view().drillView.finished, true);
    assert.equal(client.state.drill.perfect, to - from);
    assert.equal(client.readDrillProgress().g2.stages[stage].runs, 1);
    assert.deepEqual(client.readDrillLog().runs.map(run => [run.course, run.stage, run.perfect]), [[course.id, stage, to - from]]);
    view().drillView.onExit();
    const [finished] = view().drillHome.recent;
    assert.equal(view().drillHome.recent.length, 1);
    assert.equal(finished.label, 'さいきん');
    assert.equal(finished.title, recentTitle);
    finished.onClick();
    assert.equal(client.state.screen, 'drill-mode');
    assert.equal(client.state.drillStageChoice, stage);
    view().drillModeView.onBack();
    view().drillStageView.onBack();

    // Even a previously rendered shortcut must respect a stage that is now locked.
    const changed = client.readDrillProgress();
    changed.g2.stages[0].runs = 0;
    client.writeDrillProgress(changed);
    const locked = [...storage];
    finished.onClick();
    assert.equal(client.state.screen, 'start');
    assert.deepEqual(view().drillHome.recent, []);
    assert.deepEqual([...storage], locked);

    // Old records can still supply recent practice. A removed course, a locked
    // stage and a log entry with no matching completion cannot create shortcuts.
    changed.g2.stages[stage].idx = 1;
    storage.set(client.drillStorageKey(), JSON.stringify({ ...changed, g1: { idx: 24 }, k1: { idx: 25 } }));
    const at = '2026-01-01T00:00:00.000Z';
    const runs = [
      { at, course: 'k1', stage: 0, perfect: 19, total: 25 },
      { at, course: 'g1', stage: 0, perfect: 22, total: 24 },
      { at, course: 'g1', stage: 0, perfect: 23, total: 24 },
      { at, course: 'g2', stage, perfect: 8, total: 9 },
      { at, course: 'd3', stage: 0, perfect: 23, total: 27 },
      { at, course: 'removed-course', stage: 0, perfect: 1, total: 1 },
    ];
    storage.set(client.drillLogKey(), JSON.stringify({ runs }));
    const legacy = [...storage];
    assert.deepEqual(view().drillHome.recent.map(({ label, title }) => [label, title]), [
      ['さいきん', `${client.drillCourse('g1').title} ・ ステージ 1`],
      ['さいきん', `${client.drillCourse('k1').title} ・ ステージ 1`],
    ]);
    assert.deepEqual([...storage], legacy);
  } finally {
    for (const client of instances) client.clearDrillEcho();
    if (descriptor) Object.defineProperty(globalThis, 'localStorage', descriptor);
    else delete globalThis.localStorage;
  }
}
