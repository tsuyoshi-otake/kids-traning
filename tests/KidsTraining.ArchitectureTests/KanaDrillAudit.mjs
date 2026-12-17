import assert from 'node:assert/strict';

// Exercise the new course through its actual input and persistence contracts.
// Its first 26 prompts must not inherit the old course's Latin-key hints or voice.
export function auditKanaDrill(app) {
  const original = globalThis.localStorage;
  const storage = new Map();
  globalThis.localStorage = {
    getItem: key => storage.get(key) ?? null,
    setItem: (key, value) => storage.set(key, String(value)),
    removeItem: key => storage.delete(key),
  };
  let probe;
  try {
    probe = new app.constructor();
    probe.props ??= {};
    probe.state.muted = true;
    const course = probe.drillCourse('kana');
    assert.equal(course.grade, 1);
    assert.equal(course.format, 'typing');
    assert.deepEqual(probe.drillStageEnds(course), [20, 46, 71, 86, 93, 100]);
    const bank = probe.drillBank('kana');
    assert.equal(bank.length, 100);
    assert.equal(new Set(bank.map(q => q.text)).size, 100);
    assert.equal(bank.slice(0, 46).map(q => q.text).join(''),
      'あいうえおかきくけこさしすせそたちつてとなにぬねのはひふへほまみむめもやゆよらりるれろわをん');
    assert.equal(bank.slice(46, 71).map(q => q.text).join(''), 'がぎぐげござじずぜぞだぢづでどばびぶべぼぱぴぷぺぽ');
    for (const q of bank.slice(71, 86)) assert.match(q.text, /^.[ゃゅょ]$/);
    for (const q of bank.slice(86, 93)) assert.match(q.text, /っ/);
    assert.deepEqual(bank.slice(93).map(q => q.ans),
      ['obaasama', 'shiitake', 'kuuki', 'oneesama', 'sensei', 'koori', 'boushi']);
    const answers = text => bank.find(q => q.text === text).accepted;
    for (const [text, inputs] of Object.entries({
      し: ['shi', 'si'], ち: ['chi', 'ti'], つ: ['tsu', 'tu'], ふ: ['fu', 'hu'], ん: ['n', 'nn'],
      じ: ['ji', 'zi'], しゃ: ['sha', 'sya', 'sixya'], ちょ: ['cho', 'tyo', 'cyo'],
      じゃ: ['ja', 'jya', 'zya'], きって: ['kitte', 'kixtute', 'kiltute'],
      ざっし: ['zasshi', 'zassi'], まっちゃ: ['maccha', 'mattya', 'matcha'], せんせい: ['sensei', 'sennsei'],
    })) for (const code of inputs) assert.ok(answers(text).includes(code), text + ' ' + code);
    for (const [text, wrong] of Object.entries({
      を: 'o', ぢ: 'ji', づ: 'zu', ちゃ: 'chiya', きって: 'kite', こおり: 'kouri', ぼうし: 'booshi',
    })) assert.ok(!answers(text).includes(wrong), text + ' ' + wrong);

    const view = () => probe.renderVals().drillView;
    for (let stage = 0; stage < course.cuts.length; stage++) {
      const { from, to } = probe.drillStageRange(course, stage);
      probe.startDrillPractice('kana', stage, 'guide');
      assert.equal(probe.state.drill.practice.length, 5);
      const q = probe.drillQuestion();
      assert.equal(view().letters.slots.map(slot => slot.label).join(''), q.ans.toUpperCase());
      probe.exitDrill();
      const before = [...storage];
      for (const item of bank.slice(from, to)) {
        assert.equal(item.kind, 'typing');
        assert.equal(item.speech, item.text);
        assert.ok(!item.spokenAnswer && item.hint && item.explanation, item.text);
        assert.equal(item.ans, item.accepted[0]);
        assert.equal(new Set(item.accepted).size, item.accepted.length);
        for (const code of item.accepted) {
          assert.match(code, /^[a-z]{1,10}$/);
          probe.startDrillPractice('kana', stage, 'solo', [item]);
          assert.ok(view().letters.slots.every(slot => slot.label === '_'), item.text);
          for (const letter of code) {
            if (item.text !== 'ん') assert.ok(!probe.state.drill.echo, item.text + ' scored prematurely');
            probe.drillEnterLetter(letter.toUpperCase());
          }
          assert.equal(probe.state.drill.echo?.sub, item.text === 'ん' ? 'N / NN' : code.toUpperCase(), item.text);
          probe.drillFlushEcho();
          assert.equal(probe.state.drill.perfect, 1, item.text + ' ' + code);
        }
      }
      assert.deepEqual([...storage], before, 'practice changed saved progress');
      probe.startDrill('kana', false, 'solo', stage);
      for (const item of bank.slice(from, to)) {
        assert.equal(probe.drillQuestion().text, item.text);
        for (const letter of item.ans) probe.drillEnterLetter(letter);
        probe.drillFlushEcho();
      }
      assert.ok(probe.state.drill.done);
      assert.equal(probe.readDrillProgress().kana.stages[stage].runs, 1);
      probe.exitDrill();
    }
    const beforeHints = [...storage];
    const enter = code => { for (const ch of code) probe.drillEnterLetter(ch); };
    const slots = () => view().letters.slots.map(slot => slot.label).join('');
    const begin = (id, stage, text) => {
      const item = probe.drillBank(id).find(row => (id === 'spell' ? row.ans : row.text) === text);
      assert.ok(item, text);
      probe.startDrillPractice(id, stage, 'solo', [item]);
    };
    const checkAssisted = () => {
      assert.ok(probe.state.drill.echo);
      probe.drillFlushEcho();
      assert.equal(probe.state.drill.perfect, 0);
      assert.equal(probe.state.drill.review.length, 1);
      probe.exitDrill();
    };
    begin('typing', 0, 'F');
    enter('j');
    assert.match(probe.state.drill.hint, /ぽっち.*ひだりの ひとさしゆび.*F/);
    enter('f');
    checkAssisted();
    const subway = probe.drillBank('typing').find(q => q.text === 'ちかてつ');
    for (const [raw, position] of [['tix', 3], ['chix', 4]]) {
      const hint = probe.drillLetterRetry({ id: 'typing' }, subway, raw);
      assert.match(hint, new RegExp(position + 'つめ.*「か」.*K.*みぎの なかゆび'));
    }
    const kanaHint = (text, raw) => probe.drillLetterRetry({ id: 'kana' }, bank.find(q => q.text === text), raw);
    assert.match(kanaHint('きゃ', 'kixa'), /「KIX」.*「ゃ」.*Y/);
    assert.match(kanaHint('きって', 'kie'), /「KI」.*「っ」.*Tを 2かい/);
    begin('kana', 4, 'きって');
    enter('kite');
    assert.equal(probe.state.input, 'kit');
    assert.match(probe.state.drill.hint, /「KIT」.*4つめ.*「て」.*T.*もういちど/);
    assert.equal(slots(), 'KITT_');
    enter('t');
    assert.equal(probe.state.drill.tried, '');
    assert.match(probe.state.drill.hint, /「KITT」.*5つめ.*E/);
    enter('e');
    checkAssisted();
    begin('kana', 5, 'せんせい');
    enter('senn');
    view().onHelp();
    assert.match(probe.state.drill.hint, /「SENN」.*5つめ.*「せ」.*S/);
    enter('sei');
    checkAssisted();
    begin('spell', 0, 'book');
    enter('bok');
    assert.equal(probe.state.input, 'bo');
    assert.equal(view().retryText, '');
    assert.match(probe.state.drill.hint, /「bo」.*3もじめ.*「o」.*もうひとつ/);
    assert.equal(slots(), 'boo_');
    enter('o');
    assert.equal(probe.state.drill.tried, '');
    assert.match(probe.state.drill.hint, /「boo」.*4もじめ.*「k」/);
    probe.drillEraseLetter();
    assert.equal(slots(), 'boo_');
    assert.match(probe.state.drill.hint, /「bo」.*3もじめ.*「o」/);
    enter('ok');
    checkAssisted();
    assert.deepEqual([...storage], beforeHints, 'assisted practice should not change the stage');
    assert.equal(probe.readDrillLog().runs.length, course.cuts.length);
    assert.ok(probe.readDrillProgress().typing.stages.every(stage => !stage.runs && !stage.idx));
  } finally {
    probe?.clearDrillEcho();
    if (original === undefined) delete globalThis.localStorage;
    else globalThis.localStorage = original;
  }
}
