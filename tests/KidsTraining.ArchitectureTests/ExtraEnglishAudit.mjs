import assert from 'node:assert/strict';

export function auditExtraEnglish(app) {
  for (const id of ['sounds', 'sentences']) {
    const course = app.drillCourse(id), bank = app.drillBank(id);
    assert.equal(course.grade, 1);
    assert.equal(course.format, 'english');
    assert.equal(course.total, 100);
    assert.deepEqual(course.cuts.map(cut => cut[0]), [25, 50, 75, 100]);
    assert.equal(bank.length, course.total);
    assert.equal(new Set(bank.map(q => q.text + '|' + q.ans)).size, bank.length);
    for (const [i, q] of bank.entries()) {
      const stage = Math.floor(i / 25);
      const tag = id + ' #' + q.no;
      assert.equal(q.no, i + 1, tag);
      assert.equal(q.sec, course.cuts[stage][1], tag);
      assert.equal(q.kind, 'english', tag);
      assert.ok(q.text && q.ask && q.hint && q.explanation && q.sub, tag);
      assert.equal(q.main, q.ans, tag);
      assert.equal(q.spokenAnswer, q.ans, tag);
      assert.match(q.speech, /^[a-z][a-z ',.?!]+$/i, tag);
      assert.ok(q.text.length <= 60 && q.ans.length <= 60, tag + ' truncated in record');
      assert.equal(new Set([q.ans, ...q.choices]).size, 3, tag);
      for (const mode of ['two', 'three']) {
        const drill = { id, answerMode: mode, choiceSeed: 28, from: stage * 25 };
        const choices = app.drillChoices(drill, q);
        assert.equal(choices.length, mode === 'two' ? 2 : 3, tag);
        assert.equal(choices.filter(a => a === q.ans).length, 1, tag);
        assert.deepEqual(choices, app.drillChoices(drill, q), tag);
      }
      assert.equal(!!q.audioOnly, id === 'sounds' && stage >= 2, tag);
      assert.equal(!!q.wordOrder, id === 'sentences' && (stage === 1 || stage === 3), tag);
      if (q.audioOnly) {
        assert.equal(q.speech, q.ans, tag);
        assert.match(q.sample.toLowerCase(), new RegExp('\\b' + q.ans + '\\b'), tag);
        assert.equal(q.text, q.sub, tag);
        assert.ok(!q.text.includes(q.ans), tag);
        const preview = Object.create(app);
        for (const [muted, drillSound, expected] of [[false, '', '🎧'], [true, '', q.text], [false, 'unavailable', q.text]]) {
          preview.state = { muted, drillSound };
          const voice = preview.drillVoiceView({ id }, q);
          assert.equal(voice.prompt, expected, tag);
          assert.equal(voice.ask, expected === '🎧' ? q.ask : q.fallbackAsk, tag);
        }
      } else if (q.wordOrder) {
        const groups = q.text.split(' / ');
        assert.equal(groups.length, stage === 1 ? 3 : 4, tag);
        assert.equal(q.speech, groups.join(', '), tag);
        const words = phrase => phrase.toLowerCase().match(/[a-z]+/g);
        const prompt = words(q.text);
        for (const option of [q.ans, ...q.choices]) {
          assert.notDeepEqual(words(option), prompt, tag);
          assert.deepEqual(words(option).sort(), [...prompt].sort(), tag);
        }
      } else if (id === 'sounds') {
        assert.equal(q.speech, q.text, tag);
        assert.match(q.speech, /^[a-z]{3,}$/, tag);
        assert.ok(![q.ans, ...q.choices].includes(q.text), tag);
      }
    }
  }

  const sounds = app.drillBank('sounds'), sentences = app.drillBank('sentences');
  assert.equal(sounds.find(q => q.text === 'city').ans, 'sea');
  assert.equal(sounds.find(q => q.text === 'phone').ans, 'fox');
  assert.ok(sounds.find(q => q.audioOnly && q.ans === 'light').choices.includes('right'));
  assert.ok(sounds.find(q => q.audioOnly && q.ans === 'sheep').choices.includes('ship'));
  assert.equal(sentences.find(q => q.text.includes('get up at six')).ans, 'At six.');
  assert.equal(sentences.find(q => q.sub.includes('おとうと')).ans, 'I know where my brother is.');
  assert.equal(sentences.at(-1).ans, 'I wish I could fly like a bird.');
}
