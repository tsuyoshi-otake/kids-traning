import assert from 'node:assert/strict';

// Run against the same generated component and localStorage as the main drill audit.
// Reload discards the old page without calling exitDrill or its unmount handler.
export function auditDrillInterruptions(Component, storage, observe, violated) {
  let app;
  const reload = () => {
    app?.clearDrillEcho();
    app = new Component();
    app.props = app.props || {};
  };
  const check = (name, run) => {
    const label = 'drill interruption: ' + name;
    storage.clear();
    reload();
    observe(label);
    try {
      run();
    } catch (error) {
      violated(label, error.message, error.stack);
    } finally {
      app.clearDrillEcho();
      storage.clear();
    }
  };
  const view = () => app.renderVals().drillView;
  const question = () => app.drillPresentedQuestion(app.state.drill, app.drillQuestion());
  const right = () => app.drillChoose(question().ans);
  const wrong = () => {
    const q = question();
    app.drillChoose(app.drillChoices(app.state.drill, q).find(choice => choice !== q.ans));
  };

  check('a reload during the answer display keeps the answer exactly once', () => {
    app.startDrill('g2', false, 'choice');
    right();
    assert.equal(view().showEcho, true);
    reload();
    app.startDrill('g2', false, 'choice');
    assert.equal(question().no, 2);
    assert.equal(app.state.drill.perfect, 1);
    assert.deepEqual(app.state.drill.opts, { 1: { c: 3 } });
  });

  for (const [id, mode] of [['g1', 'choice'], ['k1', 'reading'], ['k1', 'writing']]) {
    check(mode + ' keeps the hint, then the revealed answer across reloads', () => {
      app.startDrill(id, false, mode);
      wrong();
      const hint = view().hint;
      assert.ok(hint);
      reload();
      app.selectDrillCourse(id);
      assert.match(app.renderVals().drillStageView.stages[0].status, /^つづき 0 \/ /);
      app.startDrill(id, false, mode);
      assert.equal(view().showHint, true);
      assert.equal(view().hint, hint);
      wrong();
      reload();
      app.startDrill(id, false, mode);
      assert.equal(view().showCopy, true);
      right();
      reload();
      app.startDrill(id, false, mode);
      assert.equal(question().no, 2);
      assert.equal(app.state.drill.perfect, 0);
      assert.deepEqual(app.state.drill.again, [0]);
    });
  }

  check('corrections resume in order without counting the same run twice', () => {
    // Stage 2 has nine facts. One retired earlier, one retires in this run.
    const progress = app.readDrillProgress();
    progress.g2.stages[0].runs = progress.g2.stages[1].runs = 1;
    progress.g2.opts = { 10: { c: 6, t: 3, r: 0 }, 11: { c: 6, t: 2 }, 12: { c: 4 } };
    app.writeDrillProgress(progress);
    const start = () => app.startDrill('g2', false, 'choice', 1);
    start();
    for (let no = 11; no <= 18; no++) {
      assert.equal(question().no, no);
      if (no === 12 || no === 17) { wrong(); wrong(); }
      right();
      app.drillFlushEcho();
    }
    assert.equal(view().countText, 'なおし 1 / 2');
    const log = app.readDrillLog().runs;
    assert.equal(log.length, 1);
    assert.equal(log[0].perfect, 6);
    assert.equal(log[0].total, 8);
    app.exitDrill();
    app.selectDrillCourse('g2');
    assert.equal(app.renderVals().drillStageView.stages[1].status, 'なおし 1 / 2');
    start();
    assert.equal(question().no, 12);
    assert.equal(view().picks.length, 3);
    right();
    app.exitDrill();
    start();
    assert.equal(view().countText, 'なおし 2 / 2');
    assert.equal(question().no, 17);
    wrong();
    wrong();
    reload();
    start();
    assert.equal(view().showCopy, true);
    assert.equal(question().no, 17);
    right();
    app.drillFlushEcho();
    assert.equal(view().finished, true);
    assert.equal(view().clearBody, '6 / 8もんを 1かいめで せいかい');
    app.exitDrill();
    assert.equal(app.readDrillProgress().g2.stages[1].runs, 2);
    assert.deepEqual(app.readDrillLog().runs, log);
    start();
    assert.equal(question().no, 12);
    assert.equal(view().countText, '0 / 7');
  });

  check('closing during the final pair unlocks the next stage and records just one result', () => {
    app.startDrill('g2', false, 'choice');
    for (let no = 1; no <= 9; no++) {
      assert.equal(question().no, no);
      right();
      if (no < 9) app.drillFlushEcho();
    }
    assert.equal(view().showEcho, true);
    reload();
    app.startDrill('g2', false, 'choice', 1);
    assert.equal(question()?.no, 10, 'the first question of stage 2 should be unlocked');
    assert.equal(app.readDrillProgress().g2.stages[0].runs, 1);
    assert.deepEqual(app.readDrillLog().runs.map(run => run.perfect), [9]);
  });

  check('invalid correction positions cannot start an empty or out-of-stage question', () => {
    for (const [again, againAt] of [[[0], 1], [[0], -1], [[9], 0], [[], 0], [[1, 1], 0], [[-1, 1], 0]]) {
      const progress = app.readDrillProgress();
      progress.g2.stages[0] = { idx: 9, runs: 1, mistakes: 2, again, againAt };
      app.writeDrillProgress(progress);
      app.startDrill('g2', false, 'choice');
      assert.equal(question().no, 1);
      assert.equal(view().countText, '0 / 9');
      assert.equal(app.state.drill.miss, 0);
      app.exitDrill();
    }
  });

  check('opening records disarms a pending reset', () => {
    app.startDrill('g2', false, 'choice');
    right();
    app.exitDrill();
    app.startDrill('g1', false, 'choice');
    right();
    app.exitDrill();
    const reset = () => app.renderVals().drillCards.find(card => card.id === 'g1').onReset();
    reset();
    const beforeRecords = { ...app.state };
    app.openDrillLog();
    app.componentDidUpdate(app.props, beforeRecords);
    app.closeDrillLog();
    reset();
    assert.equal(app.readDrillProgress().g1.stages[0].idx, 1);
    reset();
    assert.equal(app.readDrillProgress().g1.stages[0].idx, 0);
    assert.equal(app.readDrillProgress().g2.stages[0].idx, 1);
  });
}
