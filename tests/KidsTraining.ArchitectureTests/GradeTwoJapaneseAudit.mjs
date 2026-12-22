import assert from 'node:assert/strict';

export function auditGradeTwoJapanese(Component, observe, violated) {
  const check = (name, run) => {
    const label = 'Grade 2 Japanese: ' + name;
    observe(label);
    try { run(); } catch (error) { violated(label, error.message, error.stack); }
  };
  const app = new Component();
  app.props ||= {};
  app.state.settings = { ...app.defaultSettings(), preferSchoolGrade: true };
  const child = app.ensureLearningProfile({ grade: 2, name: 'テスト', mastery: {}, xp: 0, stars: 0 });
  const random = Math.random;
  let seed = 149;
  Math.random = () => ((seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0) / 4294967296);
  try {
    check('start with familiar kanji in context, keeping the full bank later', () => {
      for (const stage of [1, 2, 3]) {
        const words = new Set();
        let isolated = false;
        for (let i = 0; i < 120; ++i) {
          const q = app.genFor('japanese.g2.kokugo', child, stage);
          words.add(q.word);
          if (!q.pre && !q.post) isolated = true;
          if (stage > 2) continue;
          assert.equal(q.subtype, 'reading');
          assert.ok(q.pre || q.post, q.prompt);
          assert.equal(q.prompt, q.pre + q.word + q.post);
          if (stage === 1) assert.match(q.word, /^\p{Script=Han}$/u);
        }
        assert.ok(words.size >= 20);
        if (stage === 2) assert.ok([...words].some(word => /[ぁ-ん]/u.test(word)));
        assert.equal(isolated, stage === 3);
      }
    });

    check('only learned counter characters at entry and evidence for each feeling', () => {
      const clues = new Map([
        ['かなしい', 'なみだ'], ['うれしい', 'にっこり'], ['こわい', 'ふるえて'],
        ['おこっている', 'ぷんぷん'], ['たのしみ', 'わくわく'], ['どきどきする', 'どくん、どくん']
      ]);
      const seen = new Set();
      for (const stage of [1, 2, 3]) {
        const counters = new Set();
        for (let i = 0; i < 1000; ++i) {
          const q = app.genFor('japanese.g2.goi', child, stage);
          if (q.subtype === 'counter') {
            assert.equal(new Set(q.choices).size, 4, q.prompt);
            counters.add(q.readingTarget[1]);
          }
          if (q.subtype === 'feeling-reason' && !seen.has(q.answer)) {
            seen.add(q.answer);
            assert.ok(q.prompt.includes(clues.get(q.answer)), q.prompt);
            assert.ok(!q.prompt.includes(q.answer));
            if (q.prompt.includes('はっぴょう')) {
              assert.equal(q.answer, 'どきどきする');
              assert.ok(!q.choices.includes('うれしい') && !q.choices.includes('こわい'));
            }
            assert.ok(app.problemDiagram(q, false));
            assert.ok(app.workedDiagram(q).props['aria-label'].includes(q.answer));
          }
        }
        assert.deepEqual(counters, new Set(stage === 1 ? '本台羽人' : stage === 2 ? '本台羽人足' : '本冊枚匹台杯個羽足着軒人'));
      }
      assert.deepEqual(seen, new Set(clues.keys()));
    });

    check('short early passages, chronological order before weather exceptions', () => {
      const rows = app.readingPassages().filter(row => row.g === 2);
      for (const row of rows.filter(r => r.s <= 2)) {
        assert.ok(row.t.replace(/\s/g, '').length <= (row.s === 1 ? 40 : 52), row.t);
        assert.doesNotMatch(row.t + row.q, /晴れなら|雨の とき|どちらの 学年/);
      }
      const first = rows.find(r => r.s === 1 && r.t.includes('いもほり'));
      assert.ok(first.t.includes('火曜日に いもほり'));
      assert.equal(first.a, '火曜日');
      const sprout = rows.find(r => r.s === 2 && r.t.includes('月曜日に たね'));
      assert.match(sprout.t, /月曜日.*水曜日.*金曜日/);
      const later = rows.find(r => r.s >= 3 && r.t.includes('いもほり'));
      assert.match(later.t, /火曜日は 二年生.*雨の ときは 金曜日.*火曜日は 朝から 雨/s);
      assert.equal(later.a, '金曜日');
      assert.ok(later.c.includes('火曜日'));
    });
  } finally { Math.random = random; }
}
