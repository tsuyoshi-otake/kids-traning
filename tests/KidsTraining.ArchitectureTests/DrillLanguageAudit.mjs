import assert from 'node:assert/strict';

export function auditDrillLanguages(Component, storage, observe, violated) {
  const check = (name, run) => {
    const label = 'language drills: ' + name;
    const app = new Component();
    app.props = app.props || {};
    app.state.muted = true;
    storage.clear();
    observe(label);
    try {
      run(app, () => app.renderVals().drillView);
    } catch (error) {
      violated(label, error.message, error.stack);
    } finally {
      app.clearDrillEcho();
      storage.clear();
    }
  };
  const ids = ['alpha', 'picture', 'listen', 'spell', 'talk', 'typing'];
  const answer = (app, value = app.drillQuestion().ans) => {
    if (app.drillLetterQuestion(app.drillQuestion())) {
      for (const letter of value) app.drillEnterLetter(letter);
    } else app.drillChoose(value);
    assert.ok(app.state.drill.echo, app.drillQuestion().text + ' → ' + value);
    if (app.drillQuestion().kind === 'typing' && app.drillQuestion().no > 26) {
      if (app.drillQuestion().text === 'ん') assert.equal(app.state.drill.echo.sub, 'N / NN');
      else assert.equal(app.state.drill.echo.sub, value.toUpperCase());
    }
    app.drillFlushEcho();
  };

  check('six grade-one courses, distinct items, speech, solutions and stable choices', app => {
    assert.deepEqual(app.drillLanguageCourses().map(c => c.id), [...ids, 'kana', 'sounds', 'sentences', 'punct', 'writing']);
    for (const id of ids) {
      const bank = app.drillBank(id), course = app.drillCourse(id);
      assert.equal(course.grade, 1);
      assert.equal(bank.length, 100);
      assert.equal(new Set(bank.map(q => q.text + '|' + q.ans)).size, 100);
      for (const q of bank) {
        assert.ok(q.hint && q.explanation && q.speech, id + ' ' + q.no);
        if (id !== 'typing') {
          assert.match(q.speech, /^[A-Za-z]/);
          assert.match(q.spokenAnswer, /^[A-Za-z]/);
        }
        if (q.kind === 'english') {
          for (const [answerMode, count] of [['two', 2], ['three', 3]]) {
            const d = { id, answerMode, choiceSeed: 27, choiceOrder: app.drillChoiceOrder(100, 27) };
            const choices = app.drillChoices(d, q);
            assert.deepEqual(choices, app.drillChoices(d, q));
            assert.equal(new Set(choices).size, count);
            assert.equal(choices.filter(choice => choice === q.ans).length, 1);
          }
        } else if (id === 'spell') {
          const tiles = app.drillSpellTiles({ choiceSeed: 9305 }, q);
          assert.notEqual(tiles.join(''), q.ans);
          assert.deepEqual(tiles.sort(), q.ans.split('').sort());
        } else {
          assert.ok(q.accepted.includes(q.ans));
          for (const code of q.accepted) assert.match(code, /^[a-z]+$/);
        }
      }
    }
    assert.equal(new Set(app.drillEnglishWords().map(row => row[2])).size, 100);
    for (const [i, [word, ja, icon, sample]] of app.drillEnglishWords().entries()) {
      assert.ok(sample.toLowerCase().includes(word));
      const picture = app.drillBank('picture')[i], listen = app.drillBank('listen')[i];
      assert.equal(picture.text, icon + ' ' + ja);
      assert.equal(picture.ans, word);
      assert.equal(listen.speech, word);
      assert.equal(listen.ans, picture.text);
      assert.equal(app.drillBank('spell')[i].ans, word);
    }
    app.setState({ screen: 'start' });
    const filter = name => app.renderVals().drillFilters.find(f => f.label === name).onClick();
    filter('えいご');
    assert.deepEqual(app.renderVals().drillCards.map(c => c.id), [...ids.slice(0, 5), 'sounds', 'sentences']);
    filter('キー');
    assert.deepEqual(app.renderVals().drillCards.map(c => c.id), ['typing', 'kana']);
    filter('こくご');
    assert.deepEqual(app.renderVals().drillCards.map(c => c.id), ['k1', 'k2', 'punct', 'writing']);
    filter('すべて');
    assert.equal(app.renderVals().drillCards.length, 19);
    const alphabet = 'abcdefghijklmnopqrstuvwxyz';
    const keys = app.drillBank('typing').slice(0, 26).map(q => q.ans);
    assert.equal(keys.slice(0, 2).join(''), 'fj');
    assert.equal(keys.sort().join(''), alphabet);
    assert.equal(app.drillBank('alpha').slice(0, 26).map(q => q.ans).join(''), alphabet);
  });

  check('both modes, locks, short sets and every recorded stage through completion', (app, view) => {
    for (const id of ids) {
      const course = app.drillCourse(id);
      app.startDrill(id, false, 'choice', 1);
      assert.ok(!app.state.drill);
      for (let stage = 0; stage < 4; stage++) {
        const original = [...storage];
        const { from, to } = app.drillStageRange(course, stage);
        for (const button of ['onFirst', 'onSecond']) {
          app.selectDrillCourse(id);
          app.selectDrillStage(stage);
          app.renderVals().drillModeView.onPractice();
          app.renderVals().drillModeView[button]();
          const set = app.state.drill.practice;
          assert.equal(set.length, 5);
          assert.ok(set.every(q => q.no > from && q.no <= to));
          const expected = course.format === 'english' ? ['two', 'three'] : ['guide', 'solo'];
          assert.equal(app.state.drill.answerMode, expected[button === 'onFirst' ? 0 : 1]);
          assert.ok(!view().showPad);
          view().onHelp();
          for (let i = 0; i < 5; i++) answer(app);
          assert.ok(view().finished);
          assert.equal(app.state.drill.perfect, 4);
          assert.deepEqual([...storage], original);
          app.exitDrill();
        }
        app.startDrill(id, false, 'choice', stage);
        for (let i = from; i < to; i++) {
          assert.equal(app.drillQuestion().no, i + 1);
          answer(app);
        }
        assert.ok(view().finished);
        assert.equal(app.readDrillProgress()[id].stages[stage].runs, 1);
        assert.equal(app.readDrillLog().runs.at(-1).perfect, to - from);
        app.exitDrill();
      }
    }
  });

  check('repeated tiles, undo, wrong prefix, resume and spelling alternatives', (app, view) => {
    const keys = () => view().letters.rows.flatMap(row => row.keys);
    const tap = letter => keys().find(k => k.label === letter && k.disabled === 'false').onTap();
    const question = app.drillBank('spell').find(q => q.ans === 'book');
    app.startDrillPractice('spell', 0, 'solo', [question]);
    assert.ok(view().letters.slots.every(s => s.label === '_'));
    tap('b');
    tap('o');
    assert.equal(keys().filter(k => k.label === 'o' && k.disabled === 'true').length, 1);
    tap('k');
    assert.equal(app.state.input, 'bo');
    assert.equal(view().showHint, true);
    view().letters.onErase();
    assert.equal(app.state.input, 'b');
    tap('o');
    tap('o');
    tap('k');
    assert.ok(view().showEcho);
    app.drillFlushEcho();
    assert.equal(app.state.drill.perfect, 0);
    app.exitDrill();

    app.startDrill('typing', false, 'guide', 0);
    assert.equal(keys().find(k => k.state === 'next').label, 'F');
    tap('J');
    app.exitDrill();
    app.startDrill('typing', false, 'solo', 0);
    assert.ok(view().showHint);
    tap('J');
    assert.ok(view().showAnswer);
    let intercepted = false;
    app.drillLetterKeys({key: 'Process', code: 'KeyF', preventDefault() { intercepted = true; }}, app.drillQuestion());
    assert.ok(intercepted && view().showEcho);
    app.drillFlushEcho();
    assert.deepEqual(app.state.drill.again, [0]);
    assert.equal(app.state.drill.perfect, 0);
    app.exitDrill();
    const record = app.drillDefaultRecord(app.drillCourse('typing'));
    for (const stage of record.stages) stage.runs = 1;
    storage.set('kt_drill_v1', JSON.stringify({ typing: record }));
    for (const q of app.drillBank('typing')) {
      for (const code of q.accepted) {
        const stage = app.drillCourse('typing').cuts.findIndex(([end]) => end >= q.no);
        app.startDrillPractice('typing', stage, 'solo', [q]);
        answer(app, code.toUpperCase());
        assert.equal(app.state.drill.perfect, 1, q.text + ' ' + code);
      }
    }
  });

  check('Web and Android voices, cancellation, timeout, failure and text fallback', (app, view) => {
    const restore = Object.fromEntries(['window', 'SpeechSynthesisUtterance', 'KtAndroid', 'setTimeout', 'clearTimeout']
      .map(k => [k, globalThis[k]]));
    const jobs = new Map(), utterances = [], android = [];
    let serial = 0, voices = [{ lang: 'ja-JP' }, { lang: 'en-US', localService: true }];
    try {
      globalThis.setTimeout = (fn, ms) => { jobs.set(++serial, { fn, ms }); return serial; };
      globalThis.clearTimeout = id => jobs.delete(id);
      globalThis.window = { speechSynthesis: {
        getVoices: () => voices, speak: u => utterances.push(u), cancel: () => {},
      } };
      globalThis.SpeechSynthesisUtterance = class { constructor(text) { this.text = text; } };
      app.startDrill('listen', true, 'two', 0);
      const q = app.drillQuestion();
      assert.equal(view().prompt, q.text);
      assert.equal(utterances.length, 0);
      app.state.muted = false;
      app.startDrill('listen', true, 'two', 0);
      assert.equal(view().prompt, '🎧');
      const first = utterances.at(-1);
      assert.equal(first.text, q.speech);
      assert.equal(first.lang, 'en-US');
      view().voice.onSlow();
      assert.ok(utterances.at(-1).rate < first.rate);
      first.onerror();
      assert.equal(view().prompt, '🎧');
      assert.equal(jobs.size, 1);
      utterances.at(-1).onerror();
      assert.equal(view().prompt, q.text);
      view().voice.onPlay();
      assert.equal(view().prompt, '🎧');
      const timeout = [...jobs.values()][0];
      assert.ok(timeout.ms <= 14000);
      timeout.fn();
      assert.equal(view().prompt, q.text);
      voices = [{ lang: 'ja-JP' }];
      app.startDrill('listen', true, 'two', 0);
      assert.equal(view().prompt, q.text);
      assert.ok(view().voice.showNotice);
      globalThis.KtAndroid = {
        speakEnglish: (text, id, slow) => { android.push({ text, id, slow }); return true; },
        speak: () => { throw Error('unexpected Japanese prompt'); }, stopSpeaking: () => {},
      };
      app.startDrill('talk', true, 'three', 0);
      const line = app.drillQuestion();
      assert.equal(android.at(-1).text, line.text);
      view().voice.onSlow();
      assert.equal(android.at(-1).slow, true);
      view().picks[0].onListen();
      assert.equal(android.at(-1).text, view().picks[0].label);
      app.drillChoose(line.ans);
      assert.equal(android.at(-1).text, line.ans);
      const echoId = android.at(-1).id;
      window.__ktDrillSpeechEnd(android[0].id, false);
      assert.ok(view().showEcho);
      window.__ktDrillSpeechEnd(echoId, true);
      app.drillFlushEcho();
      assert.equal(android.at(-1).text, app.drillQuestion().text);
      app.exitDrill();
      window.__ktDrillSpeechEnd(echoId, true);
      assert.equal(app.state.screen, 'start');
      assert.equal(jobs.size, 0);
      globalThis.KtAndroid.speakEnglish = () => false;
      app.startDrill('listen', true, 'two', 0);
      assert.equal(view().prompt, q.text);
    } finally {
      app.clearDrillEcho();
      Object.assign(globalThis, restore);
    }
  });
}
