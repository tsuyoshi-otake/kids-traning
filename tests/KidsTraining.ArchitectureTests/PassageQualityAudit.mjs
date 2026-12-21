import assert from 'node:assert/strict';

export function auditPassageQuality(Component, observe, violated) {
  const name = 'Early reading: details, sequence, evidence and inference';
  observe(name);
  try {
    const app = new Component();
    const bank = app.readingPassages();
    const compact = text => text.replace(/\s/g, '');
    const medianLength = rows => {
      const lengths = rows.map(row => compact(row.t).length).sort((a,b) => a-b);
      return lengths[Math.floor(lengths.length/2)];
    };
    for (const grade of [1,2,3]) {
      const rows = bank.filter(row => row.g === grade);
      const stage = level => rows.filter(row => row.s === level);
      for (let level = 1; level <= 5; level++) assert.ok(stage(level).length >= 8);
      assert.ok(medianLength(stage(1)) < medianLength(stage(5)), 'passage progression in grade '+grade);
      for (const row of rows) {
        const options = [row.a, ...row.c];
        assert.equal(new Set(options.map(compact)).size, 4, row.t);
        if (grade === 1) assert.doesNotMatch([row.t,row.q,...options,row.e].join(''), /\p{Script=Han}/u, row.t);
        assert.ok(row.scene.quiz.length && row.scene.review.length, row.t);
        assert.ok(row.e && app.readingPunctuation(row.t) && app.readingPunctuation(row.e), row.t);
      }
    }

    // Pin the reasoning and the tempting alternative, not just character counts.
    const examples = [
      [1,2,'えんぴつを しまった', 'ふでばこ', 'つくえの うえ', ['けずり','しまいました'], 'けずった'],
      [1,5,'あけた はこの なか', 'つみき', 'くるま', ['くるま','とじた まま','もう ひとつ'], 'あおい はこ'],
      [2,1,'かなが ひろった', '貝', '石', ['貝を 三つ'], '貝'],
      [2,2,'門で けんを', '駅から 歩いた', '電車に のった', ['電車で','駅からは 歩きました','門で'], '駅に つく 前'],
      [2,3,'夜に もちものを', '朝 早く 出かけるから', '夜の うちに 出かけるから', ['朝 早く','そこで','夜の うちに'], 'そこで'],
      [2,4,'「ほかの 二人」', 'そうたと けん', 'ゆいと そうた', ['ゆいと そうたと けん','ゆいは まど'], 'のぞくと'],
      [2,5,'そうたの 気もちは', 'どきどきから あんしんへ', 'あんしんから どきどきへ', ['ふるえて','はくしゅ','ほっと'], 'ほっと'],
      [3,4,'弟が もらった 紙', '赤い 紙', '青い 紙', ['青い 紙を おり','赤い 紙を 切り','切った ほう'], '切った'],
      [3,5,'店の 人の くふう', 'いけんを 聞いて 味を かえた', 'さとうを へらしてから いけんを 聞いた', ['少し あまいね','次の 日','さとうを へらし'], 'あまいね']
    ];
    for (const [grade,level,question,answer,alternative,clues,reason] of examples) {
      const match = bank.filter(r => r.g === grade && r.s === level && r.q.includes(question));
      assert.equal(match.length, 1, question);
      const [row] = match;
      assert.equal(row.a, answer);
      assert.ok(row.c.includes(alternative), question);
      let pos = -1;
      for (const clue of clues) {
        pos = row.t.indexOf(clue, pos+1);
        assert.ok(pos >= 0, clue);
      }
      assert.ok(row.e.includes(reason), row.e);
    }
  } catch (error) {
    violated(name, error.message, error.stack);
  }
}
