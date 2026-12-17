import assert from 'node:assert/strict';

const nodes = node => Array.isArray(node) ? node.flatMap(nodes) :
  node?.type ? [node, ...nodes(node.children)] : [];
const text = node => node?.type === 'rt' || node?.type === 'rp' ? '' : Array.isArray(node) ? node.map(text).join('') :
  node?.type ? text(node.children) : String(node ?? '');

export function auditDiscoveryStudio(runtime) {
  const app = new runtime.constructor();
  app.props ||= {};
  app.state.settings = {...app.defaultSettings(), preferSchoolGrade:true};
  let grade;
  const open = (g, mode = 'main', round = 0) => {
    grade = g;
    app.setState({screen:'studio', studioMode:'discovery', studioGrade:g,
      studioData:{discoveryGrade:g, mode, round}});
  };
  const view = () => app.discoveryStudioView(grade);
  const find = predicate => {
    const node = nodes(view()).find(predicate);
    assert.ok(node, 'grade '+grade+' '+predicate);
    return node;
  };
  const click = button => {
    assert.ok(!button.props.disabled, text(button));
    button.props.onClick();
  };
  const act = key => click(find(n => n.props['data-act'] === key));
  const press = label => click(find(n => n.type === 'button' && text(n) === label && !n.props.disabled));
  const slider = () => find(n => n.type === 'input' && n.props.type === 'range');
  const move = value => slider().props.onChange({currentTarget:{value:String(value)}});
  const result = expected => text(find(n => n.props['data-outcome'] === expected));
  const solve = value => {
    move(value);
    act('check');
    return result('correct');
  };
  const picture = () => {
    const figures = nodes(view()).filter(n => n.type === 'svg');
    assert.ok(figures.length > 0 && figures.every(svg => svg.props['aria-label']));
    const json = JSON.stringify(figures);
    assert.doesNotMatch(json, /NaN|Infinity/);
    return json;
  };

  open(1);
  const untouched = picture();
  act('check');
  assert.match(result('retry'), /あき/);
  act('reveal');
  assert.match(result('example'), /6 ＋ 4 ＝ 10/);
  assert.notEqual(picture(), untouched);
  act('reset');
  assert.equal(slider().props.value, 0);
  assert.match(solve(4), /6 ＋ 4/);
  act('next');
  assert.match(solve(2), /8 ＋ 2/);

  open(2);
  act('forward');
  assert.equal(slider().props.value, 2);
  assert.match(solve(3), /4 × 3 ＝ 12/);
  picture();

  open(3);
  assert.equal(slider().props.value, 8);
  const underOne = picture();
  assert.match(solve(13), /1\.3/);
  assert.notEqual(picture(), underOne);
  act('next');
  assert.match(solve(7), /0\.7/);
  move(21);
  assert.equal(slider().props.value, 7);
  press('チョウの 観察');
  const eggs = picture();
  press('ようちゅう');
  assert.notEqual(picture(), eggs);
  const caterpillar = picture();
  act('zoom');
  assert.notEqual(picture(), caterpillar);
  act('check');
  assert.match(result('correct'), /たまご → ようちゅう → さなぎ → 成虫/);
  act('next');
  press('さなぎ');
  act('check');
  result('correct');

  open(4);
  const rows = app.discoveryPrefectures();
  assert.equal(rows.length, 47);
  assert.equal(new Set(rows.map(r => r.name)).size, 47);
  assert.equal(new Set(rows.map(r => r.x+','+r.y)).size, 47);
  assert.equal(rows.reduce((total, r) => total+r.pop, 0), 126146099);
  assert.equal(rows.find(r => r.name === '東京都').pop, 14047594);
  assert.ok(rows.every(r => r.food && r.kana && r.area && r.x >= 1 && r.x <= 14 && r.y >= 1 && r.y <= 12));
  const select = find(n => n.type === 'select');
  assert.equal(nodes(select).filter(n => n.type === 'option').length, 47);
  select.props.onChange({currentTarget:{value:'46'}});
  assert.match(text(find(n => n.props.className === 'ds-stats')), /沖縄県.*中身汁/);
  const locations = new Set();
  for (let i = 0; i < 47; i++) {
    open(4, 'name', i);
    const marker = find(n => n.type === 'button' && text(n) === '？');
    const {gridColumn:x, gridRow:y} = marker.props.style;
    const target = rows.find(r => r.x === x && r.y === y);
    locations.add(target.name);
    press(target.name);
    act('check');
    assert.ok(result('correct').includes(target.food));
    open(4, 'place', i);
    assert.ok(text(find(n => n.props['data-discovery-question'])).includes(target.name));
    const spot = find(n => n.type === 'button' && n.props.style?.gridColumn === x && n.props.style?.gridRow === y);
    assert.match(text(spot), /^[アイウエ]$/);
    click(spot);
    act('check');
    assert.ok(result('correct').includes(target.kana));
  }
  assert.equal(locations.size, 47);
  open(4, 'people');
  press('東京都');
  act('check');
  assert.match(result('correct'), /東京都の ほうが/);

  open(5);
  const empty = picture();
  assert.match(solve(35), /35% ＝ 0\.35 ＝ 3割5分/);
  assert.notEqual(picture(), empty);
  act('next');
  assert.match(solve(5), /5% ＝ 0\.05 ＝ 5分/);

  open(6);
  const expected = [0,15,50,85,100,85,50,15];
  const shapes = new Set();
  for (const [index, amount] of expected.entries()) {
    move(index);
    const face = find(n => n.type === 'svg' && n.props['aria-label']?.startsWith('北を上に'));
    assert.ok(face.props['aria-label'].includes('約'+amount+'%'));
    const lit = nodes(face).find(n => n.type === 'path');
    if (index === 2) assert.match(lit.props.d, /A 56 56 0 0 1/);
    if (index === 6) assert.match(lit.props.d, /A 56 56 0 0 0/);
    shapes.add(picture());
  }
  assert.equal(shapes.size, 8);
  assert.match(solve(2), /上弦の月/);
  const stale = slider();
  app.setState({screen:'start', studioMode:null, studioData:null});
  stale.props.onChange({currentTarget:{value:'6'}});
  assert.equal(app.state.studioData, null);
}
