import assert from 'node:assert/strict';

// Test the actual fixed banks. Some given numbers are also the answer,
// for example 5 × 1, 4 ÷ 2 and 5 ＋ □ ＝ 10.
export function auditNumberCoach(app) {
  for (const id of ['g1', 'g2', 'd3', 'p2', 'h2n', 'h2']) {
    const bank = app.drillBank(id);
    assert.equal(bank.length, 100);
    for (const q of bank) {
      const [a, b] = q.text.match(/\d+/g).map(Number);
      const trials = new Set([0, 1, a, b, a + b, Math.abs(a - b), a * b,
        q.ans - 1, q.ans + 1, q.ans - 10, q.ans + 10, q.ans - 100, q.ans + 100]);
      if (id === 'g2') for (let groups = 1; groups <= 9; groups++) trials.add(a * groups);
      if (id === 'd3') for (let factor = 1; factor <= 9; factor++) trials.add(factor);
      for (const value of trials) {
        if (value === q.ans || value < 0) continue;
        for (const answerMode of ['choice', 'input']) {
          const hint = app.drillRetryHint({ id, answerMode }, q, String(value));
          const context = q.text + ' ⇢ ' + value + ' ' + hint;
          assert.ok(hint && hint !== q.explanation, context);
          assert.doesNotMatch(hint, /undefined|NaN|Infinity/, context);
          const digits = (hint.match(/\d+/g) || []).map(Number);
          assert.ok(!digits.includes(q.ans), context);
          assert.ok(digits.length <= 3, context);
          if (id === 'g1') assert.doesNotMatch(hint, /[一-龠]/, context);
        }
      }
    }
  }

  const hint = (id, text, tried, pattern) => {
    const q = app.drillBank(id).find(row => row.text === text);
    assert.ok(q, text);
    const clue = app.drillRetryHint({ id, answerMode: 'input' }, q, String(tried));
    assert.match(clue, pattern, text + ' ⇢ ' + tried + ' ' + clue);
  };
  hint('g1', '4 ＋ □ ＝ 10', 4, /あいた まるだけ/);
  hint('g1', '10 − □ ＝ 8', 8, /けした まるだけ/);
  hint('g1', '9 ＋ 2', 10, /つぎの だん/);
  hint('g1', '9 ＋ 2', 1, /10も あわせ/);
  hint('g1', '11 − 2', 8, /よけて おいた/);
  hint('g2', '6 × 5', 11, /くりかえし たそう/);
  hint('g2', '6 × 5', 24, /あと ひとくみ/);
  hint('g2', '6 × 5', 36, /ひとくみ おおい/);
  hint('d3', '56 ÷ □ ＝ 8', 8, /□は わる 数/);
  hint('d3', '56 ÷ 8', 448, /九九を ぎゃく/);
  hint('d3', '56 ÷ 8', 48, /ひとくみ分を ひいた/);
  hint('d3', '56 ÷ 8', 6, /小さい/);
  hint('d3', '56 ÷ 8', 9, /大きい/);
  hint('p2', '(2 ＋ 1) ＋ 1', 3, /そとの かずも/);
  hint('p2', '15 − (1 ＋ 9)', 10, /そとの かずから/);
  hint('p2', '15 − (1 ＋ 9)', 23, /まとめて ひこう/);
  hint('p2', '15 − (1 ＋ 9)', 25, /まえは −/);
  hint('h2n', '21 ＋ 11', 22, /十の くらい.*2＋1/);
  hint('h2', '24 ＋ 16', '04', /みぎの 一の くらい/);
  hint('h2', '24 ＋ 16', 30, /十の くらい.*くりあがり/);
  hint('h2', '31 − 12', 29, /十の くらい.*かした/);
  hint('h2', '724 − 596', 138, /一の くらいに かした あと、百から/);
  hint('h2', '802 − 467', 345, /十の くらい.*百から 十、十から 一へ/);
}
