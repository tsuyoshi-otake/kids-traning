import assert from 'node:assert/strict';

// Identify each situation by the words the learner sees. A different set of
// numbers alone must not count as a new situation.
const situations = [
  [1, 1, 'join', 'たまいれで こうえんで おべんとうに'],
  [1, 2, 'shortage', 'たまごの スタンプを さかなの'],
  [1, 3, 'join', 'えを いちごを すなばに'],
  [1, 4, 'shortage', 'かざりに ゆきだまを おみせに'],
  [1, 5, 'two-changes', 'かごに トランプを みせに'],
  [2, 1, 'join', 'うんどう場に たまねぎを しゃしんを'],
  [2, 2, 'tens', 'くじが パンが 本だなに'],
  [2, 3, 'shortage', 'お楽しみ会に はがきが ほしい'],
  [2, 4, 'reverse', '工作に ケーキやで 花たばに'],
  [2, 5, 'change-money', 'えん日で 文ぼうぐやで やおやで'],
  [3, 1, 'combine', 'お話会に 学級新聞を ゲームで'],
  [3, 2, 'tens', '家から ボウルに ちょ金ばこに'],
  [3, 2, 'product-left', 'クッキーを リレーは ひと箱に', 'mul'],
  [3, 3, 'shortage', 'マラソンの 水そうに 物語の'],
  [3, 4, 'reverse', '店で リボンを カレーに'],
  [3, 4, 'share-after', '色画用紙 みかんが 花', 'div'],
  [3, 5, 'change-money', 'おみやげの 花屋で 食堂で'],
  [3, 5, 'remainder-round-up', 'ドーナツ お客さん 写真', 'div'],
];

function checkNumbers(q) {
  const [a,b,c] = q.prompt.match(/\d+/g).map(Number);
  let answer;
  switch (q.subtype) {
    case 'story-join':
      if (q.grade === 1) assert.ok(q.difficulty === 1 ? a+b <= 10 : a+b > 10);
      else assert.ok(a%10+b%10 < 10);
      answer = a+b;
      break;
    case 'story-shortage':
      answer = a-b;
      if (q.grade === 1 && q.difficulty === 2) {
        assert.equal(a, 10);
      } else if (q.grade <= 2) {
        assert.ok(a%10 < b%10);
      } else {
        assert.equal(Math.floor(a/10)%10, 0);
      }
      break;
    case 'story-tens':
      assert.equal(b%10, 0);
      answer = q.prompt.includes('のこり') ? a-b : a+b;
      break;
    case 'story-two-changes': answer = a-b+c; break;
    case 'story-combine':
      assert.ok(a%10+b%10 >= 10);
      answer = a+b;
      break;
    case 'story-reverse':
      assert.ok(q.isTape && q.mode === 'choices');
      assert.deepEqual(q.tapeParts.map(Number), [a,b]);
      assert.equal(new Set(q.choices).size, 4);
      assert.ok(q.choices.includes(q.answer));
      answer = a+b;
      break;
    case 'story-change-money': answer = c-a-b; break;
    case 'story-product-left': answer = a*b-c; break;
    case 'story-share-after':
      assert.equal((a-b)%c, 0);
      answer = (a-b)/c;
      break;
    case 'story-remainder-round-up': {
      const limit = q.prompt.startsWith('お客さん') ? c : b;
      assert.ok(a%limit > 0);
      assert.ok(q.explanation.includes('あまり '+a%limit));
      answer = Math.ceil(a/limit);
      break;
    }
    default: assert.fail(q.prompt);
  }
  assert.equal(q.answer, String(answer), q.prompt);
  assert.ok(answer > 0 && answer <= [0,20,100,1000][q.grade], q.prompt);
  const unit = /(?:何|なん)([^ ？]+?)(?: |？)/.exec(q.prompt)?.[1];
  assert.ok(unit && q.explanation.endsWith('= '+answer+unit+'。'), q.prompt+' '+q.explanation);
  for (const [,left,op,right,total,remainder] of q.explanation.matchAll(/(\d+) ([+−×÷]) (\d+) = (\d+)(?: あまり (\d+))?/g)) {
    const x = Number(left), y = Number(right);
    const value = op === '+' ? x+y : op === '−' ? x-y : op === '×' ? x*y : Math.floor(x/y);
    assert.equal(value, Number(total), q.explanation);
    if (op === '÷') assert.equal(x%y, Number(remainder || 0), q.explanation);
  }
}

function checkGradeTwoEntry(q, stage) {
  const kind = q.subtype || q.skill;
  const direct = ['total','remaining','add-expression','subtract-expression'];
  const applied = stage === 1 ? ['story-join'] : ['story-tens','story-combine'];
  assert.ok(direct.includes(kind) || applied.includes(kind), q.prompt);
  const {a,b,c,subtract} = q.visual;
  assert.equal(c, undefined, q.prompt);
  const minus = subtract || kind === 'remaining' || kind === 'subtract-expression';
  const result = minus ? a-b : a+b;
  assert.ok(minus ? a%10 >= b%10 : a%10+b%10 < 10, q.prompt);
  assert.ok([a,b,result].every(n => n > 0 && n <= (stage === 1 ? 20 : 99)), q.prompt);
  const expected = kind.endsWith('-expression') ? a+(minus?'−':'＋')+b : String(result);
  assert.equal(q.answer, expected, q.prompt);
}

function checkStage(app, profile, stage, ready) {
  const grade = profile.grade, id = 'math.g'+grade+'.story';
  const targets = new Map();
  for (const [g,s,skill,words,gate] of situations) {
    if (g !== grade || s !== stage) continue;
    for (const word of words.split(' ')) {
      targets.set(word, { subtype:'story-'+skill, enabled:!gate || ready, answers:new Set() });
    }
  }
  const examples = new Map();
  let original = false;
  function observe(q) {
    const word = q.prompt.split(' ')[0], target = targets.get(word);
    if (!target) {
      original = true;
      return false;
    }
    assert.ok(target.enabled, q.prompt);
    assert.equal(q.subtype, target.subtype, q.prompt);
    assert.equal(q.difficulty, stage);
    checkNumbers(q);
    target.answers.add(q.answer);
    examples.set(q.subtype, q);
    return true;
  }
  for (let i = 0; i < 500; i++) {
    const q = app.genFor(id, profile, stage);
    if (grade === 2 && stage <= 2) checkGradeTwoEntry(q, stage);
    if (grade === 1) {
      const max = stage <= 2 ? 10 : 20;
      assert.ok(q.prompt.match(/\d+/g).every(n => Number(n) <= max), q.prompt);
      if (q.mode === 'num') assert.ok(Number(q.answer) <= max, q.prompt);
      for (const label of q.choices || []) {
        const pair = /^(\d+)([＋−])(\d+)$/.exec(label);
        if (pair) assert.ok(Number(pair[1])+(pair[2]==='＋'?1:-1)*Number(pair[3]) <= max, label);
      }
    }
    observe(q);
  }
  assert.ok(original, id+' stage '+stage+' no previous formats');
  for (const [word,target] of targets) {
    if (target.enabled) assert.ok(target.answers.size >= 3, id+' stage '+stage+' '+word);
  }
  const unit = app.curriculumUnit(id);
  let inPractice = false;
  for (let i = 0; i < 20 && !inPractice; i++) inPractice = app.unitPracticeSet(unit, stage).some(observe);
  assert.ok(inPractice, id+' stage '+stage+' unit practice');
  for (const q of examples.values()) {
    const first = app.earlyMathCoachHint(q, '0', 1), next = app.earlyMathCoachHint(q, '0', 2);
    assert.ok(first && next && first !== next, q.prompt);
    assert.ok(app.lessonStory(q, (...parts) => parts).every(Boolean), q.prompt);
    const seen = new Set([app.unitPracticeKey(q)]);
    const peers = app.unitPracticePeers({ id, stage, seen, missed:[{q}] });
    assert.equal(peers.length, 1, q.prompt);
    assert.equal(app.practiceCode(peers[0]), app.practiceCode(q));
    assert.ok(!seen.has(app.unitPracticeKey(peers[0])));
    checkNumbers(peers[0]);
  }
}

export function auditEarlyMathApplications(host) {
  const random = Math.random;
  let seed = 149;
  try {
    Math.random = () => ((seed = (Math.imul(1664525,seed)+1013904223)>>>0)/4294967296);
    const app = new host.constructor();
    app.props ||= {};
    app.state.settings = {...app.defaultSettings(), preferSchoolGrade:true};
    for (const grade of [1,2,3]) {
      const profile = app.ensureLearningProfile({grade, name:'テスト', mastery:{}});
      app.setState({profiles:[profile], profileIdx:0, screen:'start'});
      for (const ready of grade === 3 ? [false,true] : [false]) {
        if (ready) for (const topic of ['mul','div']) app.topicStat(profile,topic).masteredAt = 1;
        for (let stage = 1; stage <= 5; stage++) checkStage(app, profile, stage, ready);
      }
    }
  } finally {
    Math.random = random;
  }
}
