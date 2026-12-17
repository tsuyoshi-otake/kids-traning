import assert from 'node:assert/strict';

function millilitres(label) {
  const m = /^(?:(\d+)L)?(?:(\d+)dL)?(?:(\d+)mL)?$/.exec(label);
  assert.ok(m && label, label);
  return (Number(m[1]) || 0) * 1000 + (Number(m[2]) || 0) * 100 + (Number(m[3]) || 0);
}

function checkCapacity(app, profile) {
  const seen = new Set();
  for (let i = 0; i < 4000 && seen.size < 9; i++) {
    const q = app.genFor('math.g2.measure', profile, 5);
    if (!['dl-add', 'dl-sub', 'ldl-mixed'].includes(q.subtype)) continue;
    const [, a, op, b] = /^(\S+) ([+-]) (\S+) は？$/.exec(q.prompt);
    const total = millilitres(a) + (op === '+' ? 1 : -1) * millilitres(b);
    assert.equal(millilitres(q.answer), total, q.prompt);
    const choices = q.choices.map(millilitres);
    assert.equal(new Set(choices).size, 4, q.prompt + ' ' + q.choices.join(' / '));
    assert.equal(choices.filter(value => value === total).length, 1, q.prompt);
    if (q.subtype === 'dl-sub') {
      seen.add(b);
      assert.ok(q.explanation.includes(q.answer) && q.explanation.includes(total + 'mL'), q.explanation);
    }
  }
  assert.equal(seen.size, 9);
}

function checkCups(app, profile) {
  const seen = new Set();
  for (let i = 0; i < 250; i++) {
    const q = app.genFor('math.g1.measure', profile, i % 5 + 1);
    if (q.mkind !== 'volume') continue;
    assert.ok(q.prompt.startsWith('1ますは コップ 1ぱいぶん。'), q.prompt);
    if (!q.prompt.includes('いちばん たくさん')) continue;
    const counts = [q.m1,q.m2,q.m3], names = ['あか','あお','きいろ'];
    const distinct = new Set(counts).size;
    assert.ok(distinct === 1 || distinct === 3);
    assert.equal(q.answer, distinct === 1 ? 'どれも おなじ' : names[counts.indexOf(Math.max(...counts))]);
    for (const [index,count] of counts.entries()) {
      const suffix = ({3:'ばい', 4:'はい', 5:'はい', 6:'ぱい', 7:'はい', 8:'ぱい', 9:'はい'})[count];
      assert.ok(q.explanation.includes(names[index]+'は コップ '+count+suffix+'ぶん'), q.explanation);
      seen.add(count);
    }
  }
  assert.equal(seen.size, 7);
}

function checkAmountsAndHands(app, profile) {
  let clocks=0, calculations=0, perimeters=0;
  const id = 'math.g'+profile.grade+'.';
  for (let i=0; i<160; i++) {
    const stage=i%5+1;
    const q=app.genFor(id+'clock',profile,stage);
    if (q.isClock) {
      const hands=app.clockDiagram(q,false).children.filter(n=>n?.props?.['data-hand']);
      const angle=part=>hands.find(n=>n.props['data-hand']===part).props.transform;
      assert.equal(angle('hour'),'rotate('+(q.h%12*30+q.m/2)+')');
      assert.equal(angle('minute'),'rotate('+(q.m*6)+')');
      const minute=q.m+([0,1,3,4,6,8].includes(q.m%10)?'ぷん':'ふん');
      const label=(q.ask==='minute'?'':q.h+'じ')+(q.ask==='hour'?'':minute);
      assert.equal(q.answer,label);
      assert.ok(q.choices.includes(label) && q.explanation.includes(label));
      clocks++;
    }
    const c=app.genFor(id+(i%2?'add':'sub'),profile,stage);
    const pair=/^(\d+) ([+-]) (\d+)$/.exec(c.prompt);
    if (pair) {
      const expected=Number(pair[1])+(pair[2]==='+'?1:-1)*Number(pair[3]);
      assert.equal(c.answer,String(expected),c.prompt);
      assert.ok(c.explanation.includes(c.answer),c.explanation);
      calculations++;
    }
    if (profile.grade===2) {
      const s=app.genFor(id+'shape',profile,4);
      if(s.subtype!=='rect-perimeter')continue;
      const [height,width]=s.sides;
      assert.equal(s.answer,2*(height+width)+'cm');
      const rect=app.shapeActivity(s,0).targets.filter(t=>t.b);
      const size=t=>Math.hypot(t.a[0]-t.b[0],t.a[1]-t.b[1]);
      assert.ok(Math.abs(size(rect[0])/size(rect[1])-width/height)<1e-7,s.prompt);
      perimeters++;
    }
  }
  assert.ok(clocks>0 && calculations>0 && (profile.grade!==2 || perimeters>0));
}

export function auditEarlyMathRegression(app) {
  const random=Math.random;
  const settings=app.state.settings;
  let seed=9031825;
  try {
    // Keep the same real variants across audit runs without changing the caller's random stream.
    Math.random=()=>((seed=(Math.imul(1664525,seed)+1013904223)>>>0)/4294967296);
    app.state.settings={...app.defaultSettings(),preferSchoolGrade:true};
    const profiles=[1,2,3].map(grade=>app.ensureLearningProfile({grade,stars:0,xp:0,mastery:{}}));
    checkCapacity(app,profiles[1]);
    checkCups(app,profiles[0]);
    profiles.forEach(p=>checkAmountsAndHands(app,p));
  } finally {
    app.state.settings=settings;
    Math.random=random;
  }
}
