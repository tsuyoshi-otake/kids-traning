import assert from 'node:assert/strict';

const frames = svg => svg.children.filter(n => n.props?.['data-stop']);
const pictures = svg => frames(svg).map(n => n.props['data-stop']);

export function auditIndustryFlow(Component, observe, violated) {
  const check = 'industry flows show goods and direction without resolving the quiz';
  const app = new Component();
  const run = (q, expected, hidden, caption) => {
    observe(check);
    const initial = app.problemDiagram(q, false), solved = app.workedDiagram(q);
    assert.equal(solved?.props['data-diagram'], 'industry-flow', q.prompt);
    assert.deepEqual(pictures(solved), expected, q.prompt);
    assert.match(solved.props['aria-label'], caption);
    for (const frame of frames(solved)) {
      // Ensure each stop has artwork in addition to its sky and ground.
      assert.ok(frame.children[1].children.length > 2, frame.props['data-stop']);
    }
    if (hidden) {
      assert.equal(initial, null, q.prompt);
      assert.equal(app.learningActivity(q, 0), null, q.prompt);
      return;
    }
    assert.deepEqual(pictures(initial), expected);
    assert.deepEqual(app.problemDiagram({...q, answer:'非公開'}, false), initial);
    assert.doesNotMatch(initial.props['aria-label'], caption);
    assert.notEqual(initial.props['aria-label'], solved.props['aria-label']);
    const before = structuredClone(q);
    for (const [i, name] of expected.entries()) {
      const {visual, actions} = app.learningActivity(q, i);
      assert.deepEqual(pictures(visual), expected.slice(0,i+1));
      assert.equal(visual.props['aria-label'].split('？').length-1,expected.length-i-1);
      assert.deepEqual(frames(visual).filter(n=>n.props['data-current']).map(n=>n.props['data-stop']), [name]);
      assert.equal(actions[0].disabled, i === 0);
      assert.equal(actions[1].disabled, i === expected.length-1);
      assert.doesNotMatch(visual.props['aria-label'], caption);
    }
    assert.deepEqual(q, before);
  };
  try {
    run({grade:3, topic:'shakai', skill:'product-delivery', prompt:'工場から 店へ パンを はこぶ 人が います。'},
      ['bakery','breadVan','bakestore','breakfast'], false, /工場と 店を つなぐ/);
    const questions = app.curriculumCatalog().filter(u=>u.subjectId==='social')
      .flatMap(u=>(u.questions||[]).map(item=>({...item,grade:u.grade,topic:'shakai'})));
    const scenarios = [
      ['市場を通って店',['port','market','fishShop','home'],true,/魚を 集めて/],
      ['とれた魚を氷で',['port','ice','coldVan','fishShop'],false,/いたみにくく/],
      ['町の学校の給食',['field','veg','school'],false,/地産地消/],
      ['同じ日にとれた魚',['port','van','meal'],true,/直接届ける/],
      ['小麦を粉にしてパン',['wheat','flour','bakery','bread'],false,/食料品工業/],
      ['物流の役割は',['field','van','shop','home'],true,/生産地と/],
      ['日本が外国から小麦',['dock','wheat','dock'],false,/外国から輸出 → 日本が輸入/],
      ['日本で作った自動車を外国',['dock','car','dock'],false,/日本から輸出 → 外国が輸入/],
      ['A国がB国に果物',['dock','fruit','dock'],false,/A国から輸出 → B国が輸入/],
      ['日本の店が外国の工場からくつ',['dock','shoes','dock'],false,/外国から輸出 → 日本が輸入/],
      ['日本が外国へ品物を売ったり',['dock','ship','dock'],true,/日本 ↔ 品物 ↔ 外国/]
    ];
    for (const [prompt, expected, hidden, caption] of scenarios) {
      const q=questions.find(item=>item.prompt.includes(prompt));
      assert.ok(q,prompt);
      run(q,expected,hidden,caption);
    }
    assert.equal(app.industryFlowDiagram({skill:'choose-transport',prompt:'資料を比べましょう。'},true),null);
  } catch(error) {
    violated(check,error.message,error.stack);
  }
}
