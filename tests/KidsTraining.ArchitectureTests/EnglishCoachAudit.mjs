import assert from 'node:assert/strict';

// Use the actual distractors. Checking only one choice misses hints which
// repeat a different option, or describe a choice which was shuffled away.
export function auditEnglishCoach(app) {
  const preview = Object.create(app);
  for (const id of ['alpha', 'picture', 'listen', 'spell', 'talk', 'sounds', 'sentences']) {
    const d = { id };
    const bank = app.drillBank(id);
    assert.equal(bank.length, 100);
    for (const q of bank) {
      const tag = id + ' #' + q.no;
      const reason = app.drillEnglishReason(d, q);
      assert.notEqual(reason, q.explanation, tag);
      assert.ok(reason.length >= 12 && reason.length <= 100, tag + ' reason length');
      assert.doesNotMatch(reason, /undefined|null|\[object/i, tag);
      if (['picture', 'listen', 'spell'].includes(id) || (id === 'sounds' && q.audioOnly)) {
        assert.ok(q.sample && reason.includes(q.sample + '（'), tag + ' example');
        assert.match(reason.slice(reason.indexOf(q.sample) + q.sample.length), /^（.*[ぁ-ん].*）$/u, tag + ' example meaning');
      }
      for (const [muted, drillSound] of [[false, ''], [true, ''], [false, 'unavailable']]) {
        preview.state = { muted, drillSound };
        const distractors = id === 'spell' ? ['#'] : q.choices;
        const hints = distractors.map(choice => preview.drillRetryHint(d, q, choice));
        assert.equal(new Set(hints).size, distractors.length, tag + ' compare each choice');
        for (const hint of hints) {
          assert.ok(hint.length >= 10 && hint.length <= 90, tag + ' hint length');
          assert.doesNotMatch(hint, /undefined|null|\[object/i, tag);
          assert.ok(!hint.includes(q.ans), tag + ' leaked ' + q.ans + ' in ' + hint);
        }
      }
    }
  }

  const first = id => app.drillBank(id)[0];
  preview.state = { muted: false };
  const retry = (id, q, raw) => preview.drillRetryHint({ id }, q, raw);
  assert.match(retry('alpha', first('alpha'), 'b'), /ビー/);
  assert.match(app.drillEnglishReason({ id: 'alpha' }, first('alpha')), /apple（りんご）/);
  assert.match(retry('picture', first('picture'), 'bee'), /はち/);
  assert.match(retry('listen', first('listen'), '🦇 こうもり'), /bat/);
  assert.match(retry('spell', first('spell'), 'cx'), /2もじめは「a」/);
  assert.match(retry('talk', first('talk'), 'Three bananas.'), /バナナ 3ぼん.*あさ/);
  const light = app.drillBank('sounds').find(q => q.audioOnly && q.ans === 'light');
  assert.match(retry('sounds', light, 'right'), /はじめ.*したさき/);
  preview.state = { muted: true };
  assert.match(retry('sounds', light, 'right'), /1ばんめが「l」/);
  const order = app.drillBank('sentences').find(q => q.ans === 'I know where my brother is.');
  assert.match(retry('sentences', order, 'I know where is my brother.'), /「is」が 3ばんめ/);
}
