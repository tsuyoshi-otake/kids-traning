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

    // A WebView can be closed after reading a muted/failed prompt, before
    // attempting it. Starting audio in the next process cannot undo that.
    for (const action of ['muted', 'failed', 'midway', 'after-miss']) {
      storage.clear();
      const first = fresh();
      first.state.muted = action === 'muted';
      first.startDrill('listen', false, 'three', 0);
      if (action === 'midway') {
        solve(first);
        first.toggleMute();
      } else if (action === 'failed') {
        window.__ktDrillSpeechEnd(calls.at(-1)[2], false);
      } else if (action === 'after-miss') {
        first.drillChoose(first.drillQuestion().choices[0]);
        first.toggleMute();
      }
      const hint = first.state.drill.hint;
      assert.equal(first.renderVals().drillView.prompt, first.drillQuestion().text);
      first.exitDrill();
      const resumed = fresh();
      resumed.state.muted = false;
      resumed.startDrill('listen', false, 'two', 0);
      assert.equal(resumed.state.drill.hint, hint);
      assert.equal(resumed.renderVals().drillView.prompt, '🎧');
      solve(resumed);
      assert.deepEqual(resumed.state.drill.evidence.text, [1, action === 'after-miss' ? 0 : 1]);
      assert.equal(resumed.state.drill.evidence.audio?.[0] ?? 0, action === 'midway' ? 1 : 0);
      assert.ok(!resumed.readDrillProgress().listen.stages[0].sawText);
      resumed.exitDrill();
    }

    // In the phonics course only the last two stages use audio-only prompts.
    // Saving an exposure must be retryable without scoring the question.
    storage.clear();
    const sounds = fresh();
    const record = sounds.drillDefaultRecord(sounds.drillCourse('sounds'));
    record.stages[0].runs = record.stages[1].runs = 1;
    storage.set(progress, JSON.stringify({ sounds: record }));
    sounds.state.muted = false;
    sounds.startDrill('sounds', false, 'three', 2);
    failWrite = progress;
    window.__ktDrillSpeechEnd(calls.at(-1)[2], false);
    assert.equal(sounds.state.screen, 'drill-save');
    failWrite = '';
    sounds.retryDrillSave();
    sounds.retryDrillSave();
    const checkpoint = sounds.readDrillProgress().sounds.stages[2];
    assert.equal(checkpoint.sawText, true);
    assert.equal(checkpoint.idx, 0);
    assert.equal(checkpoint.mistakes, 0);
    assert.equal(sounds.readDrillLog().runs.length, 0);
    sounds.exitDrill();
    sounds.startDrill('sounds', false, 'three', 2);
    assert.equal(sounds.state.drill.sawText, true);
    sounds.exitDrill();
    sounds.startDrill('sounds', true, 'three', 2);
    assert.equal(sounds.state.drill.sawText, false);
    solve(sounds);
    assert.deepEqual(sounds.state.drill.evidence.audio, [1, 1]);
    sounds.exitDrill();

    storage.clear();
    const interrupted = fresh();
    interrupted.state.muted = false;
    interrupted.startDrill('listen', false, 'three', 0);
    assert.equal(interrupted.renderVals().drillView.voice.playing, 'true');
    const oldToken = calls.at(-1)[2];
    failWrite = progress;
    interrupted.drillChoose(interrupted.drillQuestion().choices[0]);
    assert.equal(interrupted.state.screen, 'drill-save');
    failWrite = '';
    interrupted.retryDrillSave();
    assert.equal(interrupted.renderVals().drillView.voice.playing, 'false');
    interrupted.renderVals().drillView.voice.onSlow();
    window.__ktDrillSpeechEnd(oldToken, false);
    assert.equal(interrupted.renderVals().drillView.voice.playing, 'true');
    window.__ktDrillSpeechEnd(calls.at(-1)[2], true);
    assert.equal(interrupted.renderVals().drillView.voice.playing, 'false');
    interrupted.exitDrill();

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
    const c = fresh(), beforeRead = [...storage];
    failRead = progress;
    c.startDrill('listen',false,'two',0);
    assert.equal(c.state.screen,'drill-save');
    assert.deepEqual([...storage],beforeRead);
    failRead = '';
    c.retryDrillSave();
    assert.equal(c.state.drill.run,1);
    const saved = [...storage];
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
