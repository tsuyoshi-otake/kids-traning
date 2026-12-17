import assert from 'node:assert/strict';

// Validate both the learner's answer and the sentence shown during correction.
// The sign labels used by beginners ("。 まる") must never appear inside that sentence.
function checkQuotationPairs(sentence) {
  const stack = [];
  for (const mark of sentence) {
    if (mark === '「') stack.push('」');
    if (mark === '『') stack.push('』');
    if (mark === '」' || mark === '』') assert.equal(stack.pop(), mark, sentence);
  }
  assert.equal(stack.length, 0, sentence);
}

function withoutRuby(node) {
  if (typeof node === 'string') return node;
  if (Array.isArray(node)) return node.map(withoutRuby).join('');
  return node?.type === 'ruby' ? '' : (node?.children || []).map(withoutRuby).join('');
}

export function auditExtraJapanese(app) {
  for (const id of ['punct', 'writing']) {
    const course = app.drillCourse(id);
    assert.equal(course.format, 'japanese');
    assert.equal(course.grade, 1);
    assert.deepEqual(course.cuts.map(([end]) => end), [25, 50, 75, 100]);

    const bank = app.drillBank(id);
    assert.equal(bank.length, 100);
    assert.equal(new Set(bank.map(q => q.text)).size, 100);
    const fields = new Set([course.title, course.sub]);
    for (const [index, q] of bank.entries()) {
      const context = id + ' #' + (index + 1);
      assert.equal(q.kind, 'japanese');
      assert.equal(q.no, index + 1);
      assert.equal(q.sec, course.cuts[Math.floor(index / 25)][1]);
      assert.equal(q.choices.length, 2);
      assert.equal(new Set([q.ans, ...q.choices]).size, 3, context);
      const retry = q.choices.map(choice => app.drillJapaneseRetry({ id }, q, choice));
      assert.equal(new Set([q.hint, ...retry]).size, 3, 'same advice after different errors in ' + context);
      for (const hint of retry) {
        const answer = q.ans.length === 1 ? '「' + q.ans + '」' : q.ans;
        assert.ok(!hint.includes(answer) && !hint.includes(q.main), 'answer given in ' + context);
        assert.ok(hint.length <= 52, 'retry hint too long for a child in ' + context);
      }
      assert.ok(q.text.length <= 60 && q.ans.length <= 60, 'log would truncate ' + context);
      for (const value of [q.sec, q.text, q.ask, q.ans, ...q.choices, q.hint, ...retry, q.explanation, q.main, q.sub]) {
        assert.ok(typeof value === 'string' && value.trim(), context);
        if (index < 25) assert.doesNotMatch(value, /[一-龯々]/u, context);
        fields.add(value);
      }
      for (const [answerMode, size] of [['two', 2], ['three', 3]]) {
        const d = { id, answerMode, choiceSeed: 16, choiceOrder: app.drillChoiceOrder(100, 16) };
        const choices = app.drillChoices(d, q);
        assert.equal(new Set(choices).size, size, context);
        assert.deepEqual(choices, app.drillChoices(d, q), 'unstable options ' + context);
        assert.deepEqual(choices.filter(option => app.drillMatches(q, option)), [q.ans], context);
        for (const wrong of choices.filter(option => option !== q.ans)) {
          assert.equal(app.drillRetryHint(d, q, wrong), retry[q.choices.indexOf(wrong)], context);
        }
        if (size === 3) assert.deepEqual(new Set(choices), new Set([q.ans, ...q.choices]));
      }
      assert.equal(app.drillPair({}, q).main, q.main);
      assert.ok(!q.main.includes('□'), context);
      checkQuotationPairs(q.main);
    }
    for (const text of fields) {
      const bare = withoutRuby(app.withFurigana(text));
      assert.doesNotMatch(bare, /[一-龯々]/u, 'missing reading in ' + text);
    }
  }

  const punctuation = app.drillBank('punct');
  assert.equal(punctuation[0].main, 'よるです。ほしが ひかります。');
  assert.equal(punctuation[5].main, 'あか、しろ、きいろの はなが さいた。');
  assert.equal(punctuation[10].main, 'あにが 「おはよう」と いった。');
  assert.equal(punctuation[11].main, 'いもうとが 「まって」と いった。');
  assert.deepEqual(punctuation.slice(21, 25).map(q => q.ans), ['は', 'を', 'へ', 'が']);
  assert.equal(punctuation[98].main, '先生は「弟が『明日行く』と言った」と話した。');
  assert.equal(punctuation[99].main, '母は「弟は『帰る』と言った」と話した。');
  const retry = (id, no, wrong) => app.drillRetryHint({ id }, app.drillBank(id)[no - 1], wrong);
  assert.match(retry('punct', 1, '、 てん'), /ぶんが つづく/);
  assert.match(retry('punct', 6, '。 まる'), /あか.*おしまい.*しろ/);
  assert.match(retry('punct', 11, '」 とじる'), /□は せりふの まえ/);
  assert.match(retry('punct', 12, '「 ひらく'), /□は せりふの あと/);
  assert.match(retry('punct', 22, 'わ'), /きこえる.*かきかた/);
  assert.match(retry('punct', 39, 'で'), /うけとる 人/);
  assert.match(retry('punct', 99, '」 とじる'), /弟の発言/);
  const writing = app.drillBank('writing');
  assert.equal(writing[0].ans, 'ねこが ないた。');
  assert.equal(writing[30].ans, '石');
  assert.equal(writing[53].ans, '頭が痛い。');
  assert.equal(writing[77].ans, '回答者の半数以上が徒歩通学だ。');
  assert.match(retry('writing', 31, 'れな'), /ひろった 人/);
  assert.match(retry('writing', 78, '全校生徒の大半が徒歩通学だ。'), /四十人が学校の全員/);
  assert.match(retry('writing', 78, '徒歩通学は毎年増えている。'), /何年分の調査/);
}
