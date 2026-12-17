import assert from 'node:assert/strict';

// Exercise public entry and resume paths with separate component instances.
// No change to the real profile or the storage used by other audit groups.
export function auditDrillEvidence(app) {
  const storage = new Map(), original = globalThis.localStorage;
  const oldWindow = globalThis.window, oldAndroid = globalThis.KtAndroid;
  let failRead = '', failWrite = '';
  const progress = 'kt_drill_v1', log = 'kt_drill_log_v1';
  globalThis.localStorage = {
    getItem(key) {
      if (failRead === key) throw new Error('read denied');
      return storage.get(key) ?? null;
    },
    setItem(key, value) {
      if (failWrite === key) throw Object.assign(new Error('quota'), { name: 'QuotaExceededError' });
      storage.set(key, String(value));
    },
    removeItem(key) { storage.delete(key); }
  };
  const instances = [];
  function fresh() {
    const a = new app.constructor();
    a.props = a.props || {};
    a.state.muted = true;
    instances.push(a);
    return a;
  }
  function solve(a) {
    const q = a.drillQuestion();
    if (a.drillLetterQuestion(q)) for (const key of q.ans) a.drillEnterLetter(key);
    else a.drillChoose(q.ans);
    a.drillFlushEcho();
  }
  const row = a => {
    a.openDrillLog();
    return a.renderVals().drillLogView.rows[0];
  };
  try {
    for (const [id, total] of [['typing', 26], ['spell', 25]]) {
      storage.clear();
      const a = fresh();
      a.startDrill(id, false, 'guide', 0);
      for (let i = 1; i < total; i++) solve(a);
      a.exitDrill();
      const b = fresh();
      b.startDrill(id, false, 'solo', 0);
      solve(b);
      const saved = b.readDrillLog().runs[0];
      assert.equal(saved.mode, 'mixed');
      assert.deepEqual(saved.evidence, { guide: [total-1,total-1], solo: [1,1] });
      const rendered = row(b);
      assert.ok(rendered.sub.includes('おてほん あり '+(total-1)+' / '+(total-1)));
      assert.ok(rendered.sub.includes('じぶんで 1 / 1'));
      assert.equal(rendered.score, 'あわせて '+total+' / '+total);
      const practice = fresh();
      practice.startDrillPractice(id, 0, 'guide');
      for (let n = 0; n < 5; n++) solve(practice);
      assert.match(practice.renderVals().drillView.clearBody, /おてほん/);
      assert.equal(practice.readDrillLog().runs.length, 1);
    }

    storage.clear();
    const calls = [];
    let available = true;
    globalThis.window = {};
    globalThis.KtAndroid = {
      speak() { throw new Error('unexpected legacy bridge'); },
      speakJapanese(...args) { calls.push(['ja', ...args]); return true; },
      speakEnglish(...args) { calls.push(['en', ...args]); return available; },
      stopSpeaking() {}
    };
    const a = fresh();
    a.startDrill('listen', false, 'three', 0);
    assert.equal(a.renderVals().drillView.prompt,'cat');
    solve(a);
    a.toggleMute();
    solve(a); // second question started with printed text
    for (let i = 2; i < 25; i++) {
      if (i === 3) { available = false; a.drillPlayPrompt(false); }
      if (i === 4) { available = true; a.drillPlayPrompt(false); }
      if (i === 10) { a.toggleMute(); a.toggleMute(); }
      solve(a);
    }
    assert.deepEqual(a.readDrillLog().runs[0].evidence, { three: [25,25], audio: [20,20], text: [5,5] });
    assert.match(row(a).sub,/もじで 5 \/ 5/);
    storage.clear();
    a.state.muted = true;
    a.startDrill('listen', true, 'two', 0);
    for (let i=0; i<25; i++) solve(a);
    assert.match(row(a).sub,/もじで 25 \/ 25/);
    assert.doesNotMatch(row(a).score,/💯/);
    assert.doesNotMatch(row(a).sub,/おとで/);
    a.state.muted = false;
    a.startDrill('kana', false, 'guide', 0);
    a.renderVals().drillView.voice.onSlow();
    a.renderVals().drillView.voice.onPlay();
    assert.deepEqual(calls.slice(-3).map(([lang,text,,slow])=>[lang,text,slow]), [
      ['ja','あ',false],['ja','あ',true],['ja','あ',false]
    ]);
    a.exitDrill();

    for (const key of [progress, log]) {
      storage.clear();
      const b = fresh();
      b.startDrill('listen', false, 'two', 0);
      for (let i=0; i<24; i++) solve(b);
      const before = [...storage];
      failWrite = key;
      solve(b);
      assert.equal(b.state.screen,'drill-save');
      assert.ok(b.renderVals().drillSaveError);
      assert.deepEqual([...storage],before);
      b.renderVals().retryDrillSave();
      assert.deepEqual([...storage],before);
      failWrite = '';
      b.renderVals().retryDrillSave();
      b.retryDrillSave();
      b.drillFlushEcho();
      assert.ok(b.renderVals().drillView.finished);
      assert.equal(fresh().readDrillProgress().listen.stages[0].runs,1);
      assert.equal(fresh().readDrillLog().runs.length,1);
      assert.deepEqual(b.readDrillLog().runs[0].evidence.text,[25,25]);
    }
    const c = fresh(), saved = [...storage];
    failRead = progress;
    c.startDrill('listen',false,'two',0);
    assert.equal(c.state.screen,'drill-save');
    failRead = '';
    c.retryDrillSave();
    assert.equal(c.state.drill.run,1);
    failWrite = progress;
    c.drillChoose('wrong');
    assert.equal(c.state.screen,'drill-save');
    assert.deepEqual([...storage],saved);
    failWrite = '';
    c.retryDrillSave();
    assert.equal(c.readDrillProgress().listen.stages[0].miss,1);
    assert.deepEqual(c.readDrillLog().open.listen,[0]);
    failWrite = progress;
    solve(c);
    c.discardDrillSave();
    assert.equal(c.state.screen, 'drill-save');
    c.discardDrillSave();
    assert.equal(c.state.screen, 'start');
    assert.equal(c.readDrillProgress().listen.stages[0].idx,0);
    failWrite = '';
    storage.set(log, JSON.stringify({runs:[{at:'2026-01-01',course:'typing',mode:'guide',total:26,perfect:25}]}));
    assert.equal(row(fresh()).sub,'おてほん あり');
  } finally {
    for (const a of instances) a.clearDrillEcho();
    for (const [key,val] of Object.entries({ localStorage: original, window: oldWindow, KtAndroid: oldAndroid })) {
      if (val === undefined) delete globalThis[key]; else globalThis[key] = val;
    }
  }
}
