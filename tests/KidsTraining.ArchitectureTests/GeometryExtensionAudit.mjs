import assert from 'node:assert/strict';

const nodes = tree => Array.isArray(tree) ? tree.flatMap(nodes) :
  tree?.type ? [tree, ...nodes(tree.children)] : [];
const marks = (tree, name) => nodes(tree).filter(node => node.props[name] !== undefined);
const almost = (a, b) => Math.abs(a - b) < 1e-6;
const distance = (a, b) => Math.hypot(b[0] - a[0], b[1] - a[1]);
const shape = (grade, figureKind, extra = {}) => ({ grade, topic:'shape', figureKind, ...extra });

function checkPolygons(app) {
  for (const [grade, kind, count, corners] of [
    [1, 'quadrilateral', 4, 0], [2, 'square', 4, 4], [2, 'rectangle', 4, 4],
    [2, 'rightTriangle', 3, 1], [2, 'triangle', 3, 0],
    [3, 'equilateral', 3, 0], [3, 'isosceles', 3, 0],
    [4, 'trapezoid', 4, 0], [4, 'parallel', 4, 0], [4, 'rhombus', 4, 0],
  ]) {
    const q = grade === 4 ? shape(grade, null, { diagram:{ kind, values:[] } }) : shape(grade, kind);
    const model = step => app.learningActivity(q, step);
    let start = model(0);
    const rotations = new Set();
    for (let j = 0; j < 4; j++) {
      const degrees = marks(start.visual, 'data-turn-degrees')[0].props['data-turn-degrees'];
      rotations.add(degrees);
      const angle = degrees * Math.PI / 180;
      const rotated = pair => {
        const [x, y] = pair.split(',').map(Number), u=x-220, v=y-120;
        return [220+u*Math.cos(angle)-v*Math.sin(angle),120+u*Math.sin(angle)+v*Math.cos(angle)];
      };
      const outline = nodes(start.visual).find(node => node.type === 'polygon');
      const points = outline.props.points.split(' ').map(rotated);
      assert.equal(start.targets.length, count * 2);
      let right = 0;
      for (let i = 0; i < count; i++) {
        const target = start.targets[i], corner = start.targets[count+i];
        assert.ok(almost(distance(points[i],target.a),0));
        assert.ok(almost(distance(points[(i+1)%count],target.b),0));
        assert.deepEqual(target.a,corner.a);
        const vertex = model(corner.step);
        assert.ok(vertex.targets[count+i].selected);
        if (vertex.guide.includes('直角')) right++;
        if (grade > 1) {
          const paper = nodes(vertex.visual).filter(node => node.type === 'polygon')[1];
          for (const [x,y] of paper.props.points.split(' ').map(rotated)) {
            assert.ok(x>=3 && x<=437 && y>=3 && y<=237, kind+' clipped paper '+degrees+'° at '+x+','+y);
          }
        }
        const selected = model(target.step);
        assert.equal(selected.targets.filter(t=>t.selected).length, 1);
        for (let k = 0; k < count; k++) {
          if (i===k) continue;
          const other = selected.targets[k], pair = model(other.step);
          const same = almost(distance(target.a,target.b),distance(other.a,other.b));
          assert.equal(pair.comparison.props['data-length-match'],String(same));
          assert.equal(pair.targets.filter(t=>t.selected).length, 2);
          const turned = model(pair.actions.find(a=>a.label==='まわす').step);
          assert.ok(turned.targets[i].selected && turned.targets[k].selected);
          if (grade===4) assert.equal(pair.guide.includes('平行だよ'),Math.abs(i-k)===2&&(kind!=='trapezoid'||i%2===0));
        }
      }
      assert.equal(right,corners,kind);
      start=model(start.actions.find(a=>a.label==='まわす').step);
    }
    assert.equal(rotations.size,4);
    assert.deepEqual(start,model(0));
  }
}

function checkBankOverlays(app) {
  const covered = new Set();
  for (const unit of app.curriculumCatalog().filter(u=>u.topicId==='shape' && u.grade>=4)) {
    const p=app.ensureLearningProfile({grade:unit.grade,stars:0,xp:0,mastery:{}});
    for (const item of unit.questions) {
      const kind=item.diagram?.kind||item.skill;
      if (!['turn','congruent','scale','vertical-angles','straight-angle','congruent-sides',
            'congruence-included-angle','similar-side-length'].includes(kind)) continue;
      const q=app.genFor(unit.id,p,item.stage,item), initial=structuredClone(q);
      const model=step=>app.learningActivity(q,step), start=model(0);
      assert.ok(start, q.prompt);
      covered.add(kind);
      if (start.slider) {
        const end=model(start.slider.max);
        const sectors=marks(end.visual,'data-sector-start').map(s=>s.props);
        if (kind==='vertical-angles') {
          assert.equal(sectors[0]['data-sector-start'],sectors[1]['data-sector-start']);
          assert.equal(sectors[0]['data-sector-size'],sectors[1]['data-sector-size']);
        } else {
          const sum=sectors.reduce((v,s)=>v+s['data-sector-size'],0);
          assert.ok(almost(sum,kind==='turn'?item.diagram.values[0]:180));
        }
      } else {
        const first=model(start.targets[0].step);
        assert.equal(marks(first.visual,'data-linked-side').length,2);
        const [green,orange]=first.targets.filter(t=>t.selected);
        const ratio=kind==='scale'?item.diagram.values[1]/item.diagram.values[2]:
          kind==='similar-side-length'?Number(item.answer)/5:1;
        assert.ok(almost(distance(green.a,green.b)*ratio,distance(orange.a,orange.b)),q.prompt);
        const end=model(first.actions.at(-1).step);
        const [left,right]=marks(end.visual,'data-overlay');
        assert.equal(left.props.points,right.props.points);
        assert.ok(end.targets[0].selected);
        const corner=model(start.targets.at(-1).step);
        assert.equal(marks(corner.visual,'data-linked-vertex').length,2);
      }
      assert.deepEqual(q,initial);
    }
  }
  assert.equal(covered.size,8,JSON.stringify([...covered]));
}

function checkInput(app) {
  const previous=app.state;
  const p=app.ensureLearningProfile({grade:2,stars:0,xp:0,mastery:{}});
  const q=shape(2,'rectangle',{unitId:'math.g2.shape',prompt:'直角は いくつ？',answer:'4',mode:'num'});
  const before=structuredClone(p.unitStats);
  try {
    app.state={...previous,profiles:[p],profileIdx:0,screen:'quiz',learningTool:null,input:'4',
      session:{questions:[q],idx:0}};
    const view=()=>nodes(app.learningActivityView(q));
    view().find(node=>node.type==='button').props.onClick();
    const buttons=()=>view().filter(node=>node.props.className==='kt-shape-target');
    assert.equal(buttons().length,8);
    const stale=buttons()[0].props.onClick;
    stale();
    assert.ok(buttons()[0].props['aria-pressed']);
    buttons()[2].props.onKeyDown({key:'Enter',preventDefault(){}});
    assert.equal(buttons().filter(node=>node.props['aria-pressed']).length,2);
    view().find(node=>node.type==='dialog').props.onCancel({currentTarget:{closest:()=>null}});
    stale();
    assert.equal(app.state.learningTool,null);
    assert.equal(app.state.input,'4');
    assert.equal(app.state.session.idx,0);
    assert.deepEqual(p.unitStats,before);
  } finally {
    app.state=previous;
  }
}

export function auditGeometryExtension(app) {
  checkPolygons(app);
  checkBankOverlays(app);
  checkInput(app);
}
