import assert from 'node:assert/strict';

// Drive the same callbacks as the learner. A completed answer is durable
// before reading starts, while replay and navigation have no scoring power.
export function auditDrillReflection(app) {
  const saved = {
    localStorage: globalThis.localStorage, window: globalThis.window, KtAndroid: globalThis.KtAndroid,
    setTimeout: globalThis.setTimeout, clearTimeout: globalThis.clearTimeout,
  };
  const store = new Map(), timers = new Map(), sounds = [], calls = [];
  let seq = 0, fail = false;
  const view = () => app.renderVals().drillView;
  const mode = () => app.renderVals().drillModeView;
  const read = () => view().reflection;
  const answer = () => app.drillAnswerWith(app.drillQuestion().ans);
  const practice = (id, how, q = app.drillBank(id)[0]) => app.startDrillPractice(id, 0, how, [q]);
  const fire = id => {const run = timers.get(id); timers.delete(id); run();};
  const flat = value => Array.isArray(value) ? value.map(flat).join('') :
    value?.children ? flat(value.children) : String(value ?? '');
  globalThis.localStorage = {
    getItem: key => store.get(key) ?? null,
    setItem: (key, value) => { if (fail) throw Error('full'); store.set(key, String(value)); },
    removeItem: key => store.delete(key),
  };
  globalThis.setTimeout = fn => {timers.set(++seq, fn);return seq;};
  globalThis.clearTimeout = id => timers.delete(id);
  app.sfx = name => sounds.push(name);
  app.state.muted = true;
  try {
    let count = 0, translated = 0;
    for (const {id} of app.drillCourses()) {
      for (const q of app.drillBank(id)) {
        const d = {id, idx: 0, to: 1, again: [], skip: [], answerMode: 'input'};
        const echo = app.drillPair(d, q, q.ans);
        const card = app.drillReflectionView({...d, echo}, q);
        const line = flat(card.reason);
        assert.ok(line.trim() && flat(card.answer), id + ' #' + q.no);
        assert.doesNotMatch(line, /undefined|null|\[object/i);
        assert.equal(card.nextLabel, 'けっかを みる');
        if (card.example) assert.equal(card.example.reading, q.ans);
        if (card.sample) {
          assert.ok(!line.includes(card.sample));
          assert.match(card.translation, /^（.*[ぁ-ん].*）$/u);
          translated++;
        }
        count++;
      }
    }
    assert.equal(count, 1900);
    assert.equal(translated, 350);
    app.setState({screen:'drill-mode', drillCourseChoice:'g1', drillStageChoice:0, drillPracticeChoice:false});
    assert.equal(mode().autoPressed, 'true');
    mode().onPractice();
    assert.equal(mode().readPressed, 'true');
    mode().onAuto();
    mode().onFirst();
    answer();
    assert.equal(read(), null);
    assert.ok(timers.has(app._drillEchoTimer));
    fire(app._drillEchoTimer);
    assert.equal(app.state.drill.idx, 1);
    app.drillPaceView(true).onRead();
    assert.equal(app.drillReviewPace(false), false);
    practice('g1', 'choice');
    app.drillAnswerWith('3');
    answer();
    const fixed = read();
    assert.match(fixed.status, /なおせた/);
    assert.equal(view().countText, '1 / 1');
    assert.equal(view().dots.groups[0].dots.length, 2);
    assert.ok(!view().playing && !timers.size);
    assert.equal(fixed.canSpeak, false);
    fixed.onNext();
    assert.equal(app.state.drill.perfect, 0);
    assert.equal(view().finished, true);
    view().challenge.onTry();
    assert.equal(app.state.drill.answerMode, 'input');
    assert.equal(app.drillQuestion().no, 1);
    app.drillPracticeHint();
    answer();
    fixed.onNext();
    assert.match(read().status, /ヒント/);
    read().onNext();
    for (const [id, how, target] of [['kana','guide','solo'], ['spell','guide','solo'], ['punct','two','three']]) {
      practice(id, how);
      answer();
      if (how === 'guide') assert.match(read().status, /おてほん/);
      read().onNext();
      const challenge = view().challenge;
      challenge.onTry();
      const retry = app.state.drill;
      assert.equal(retry.answerMode, target);
      assert.equal(app.drillQuestion().no, 1);
      challenge.onTry();
      assert.equal(app.state.drill, retry);
    }
    practice('k1', 'writing', app.drillBank('k1')[6]);
    app.drillAnswerWith('七');
    assert.equal(read().example.reading, 'しち');
    practice('g2', 'input');
    app.drillAnswerWith(0);
    app.drillAnswerWith(0);
    answer();
    assert.match(read().status, /こたえを みて/);
    assert.equal(read().nextLabel, 'なおしへ');
    read().onNext();
    answer();
    assert.equal(read().nextLabel, 'けっかを みる');
    read().onNext();
    assert.equal(app.state.drill.perfect, 0);
    assert.equal(app.state.drill.review.length, 1);
    assert.equal(store.size, 0);
    app.drillPaceView(false).onRead();
    app.startDrill('g1', true, 'input', 0);
    fail = true;
    answer();
    assert.equal(app.state.screen, 'drill-save');
    fail = false;
    app.retryDrillSave();
    const stage = () => app.readDrillProgress().g1.stages[0];
    assert.equal(stage().idx, 1);
    assert.equal(stage().perfect, 1);
    const durable = [...store];
    const first = read();
    answer();
    app.exitDrill();
    first.onNext();
    assert.equal(app.state.screen, 'start');
    assert.deepEqual([...store], durable);
    app.startDrill('g1', false, 'input', 0);
    assert.equal(app.state.drill.idx, 1);
    assert.equal(app.state.drill.perfect, 1);
    for (const id of ['punct', 'picture']) {
      app.startDrill(id, true, 'three', 0);
      const question = app.drillQuestion();
      app.drillChoose(question.choices[0]);
      const hint = app.state.drill.hint;
      assert.ok(hint && hint !== question.hint);
      app.exitDrill();
      app.startDrill(id, false, 'three', 0);
      assert.equal(app.state.drill.hint, hint);
      assert.equal(app.readDrillProgress()[id].stages[0].retry, '0');
      answer();
      assert.equal(app.readDrillProgress()[id].stages[0].retry, undefined);
    }
    const themes = new Set(), before = [...store];
    for (let i = 0; i < 3; i++) {
      app.startDrillPractice('g1', 0, 'input');
      const first = view().trip;
      themes.add(first.title);
      assert.equal(first.art.type, 'svg');
      assert.match(first.art.props['aria-label'], /5もんの うち 0もん/);
      assert.equal(view().trip, first);
      for (let j = 1; j <= 5; j++) {
        if (j === 1) app.drillPracticeHint();
        if (j === 2) app.drillAnswerWith('999');
        answer();
        assert.equal(sounds.at(-1), j === 1 ? 'guided' : j === 2 ? 'retrySuccess' : 'correct');
        assert.ok(view().trip.art.props['aria-label'].includes(j + 'もん できた'));
        if (j === 5) {
          assert.equal(view().streakHidden, 'false');
          assert.equal(view().streakText, 'れんぞく 3もん！');
        }
        read().onNext();
      }
      assert.equal(sounds.at(-1), 'practiceClear');
      assert.equal(app.state.drill.perfect, 3);
      assert.equal(view().finished, true);
      assert.equal(view().showTrip, false);
    }
    assert.equal(themes.size, 3);
    assert.deepEqual([...store], before);
    app.state.muted = false;
    app.renderVals().toggleCues();
    assert.equal(app.state.muted, false);
    assert.equal(app.readLearningCuesOff(), true);
    assert.equal(app.renderVals().cuesOn, 'false');
    globalThis.window = {};
    globalThis.KtAndroid = {speak: () => true, stopSpeaking() {}, speakEnglish(text, token, slow) {
      calls.push({text, token, slow});
      return true;
    }};
    app.state.muted = false;
    practice('picture', 'three');
    answer();
    const cat = read();
    assert.equal(calls.at(-1).text, 'cat');
    assert.equal(app.state.cuesOff, true);
    app.renderVals().toggleCues();
    assert.equal(app.readLearningCuesOff(), false);
    cat.onAnswer();
    assert.equal(calls.at(-1).slow, true);
    const old = calls.at(-1).token;
    cat.onSample();
    const sample = calls.at(-1);
    assert.equal(sample.text, cat.sample);
    assert.equal(timers.size, 1);
    window.__ktDrillSpeechEnd(old, true);
    assert.equal(read().playing, 'true');
    fire(app._drillPromptTimer);
    assert.match(read().soundNotice, /でない/);
    assert.equal(timers.size, 0);
    cat.onSample();
    app.toggleMute();
    assert.equal(read().canSpeak, false);
    assert.equal(timers.size, 0);
    cat.onNext();
    const n = calls.length;
    cat.onAnswer();
    window.__ktDrillSpeechEnd(sample.token, true);
    assert.equal(calls.length, n);
    assert.equal(view().finished, true);
    assert.equal(stage().perfect, 1);
  } finally {
    app.clearDrillEcho();
    Object.assign(globalThis, saved);
  }
}
