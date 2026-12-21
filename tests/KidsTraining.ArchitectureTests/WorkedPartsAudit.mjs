import assert from 'node:assert/strict';

// The learner may skip the hands-on tool. The automatic explanation must
// still show the six faces or the result, including in a restored review.
export function auditWorkedParts(Component, observe, violated) {
  const app = new Component();
  const check = (name, run) => {
    const label = 'worked parts: ' + name;
    observe(label);
    try { run(); } catch (error) { violated(label, error.message, error.stack); }
  };
  const draw = q => {
    const quiz = app.problemDiagram(q, false), worked = app.workedDiagram(q);
    assert.equal(worked?.type, 'svg', q.prompt);
    assert.ok(worked.props['aria-label']);
    assert.notDeepEqual(quiz, worked);
    assert.deepEqual(app.unitReviewVisual(JSON.parse(JSON.stringify(q))), worked);
    assert.doesNotMatch(JSON.stringify(worked), /undefined|NaN|Infinity/);
    return worked;
  };
  const labels = svg => svg.children.filter(n => n.type === 'text').map(n => n.children[0]);

  check('unfold the same six panels as the interactive box, with equal opposite faces', () => {
    for (const shape of [{figureKind:'box'}, {figureKind:'cube'}, {figureKind:'box',edgeLengths:[3,5,4]},
            {diagram:{kind:'box',values:[]}}]) {
      const q = {topic:'shape',grade:shape.diagram ? 4 : 2,isShape:true,...shape};
      const quiz = app.problemDiagram(q, false);
      assert.equal(quiz.children.filter(n => n.type === 'polygon').length, 3);
      const net = draw(q);
      assert.deepEqual(net.children, app.solidActivity(q, 4).visual.children);
      assert.deepEqual(labels(net), ['ひだり','まえ','みぎ','うしろ','うえ','した']);
      const panels = net.children.filter(n => n.type === 'rect').map(n => n.props);
      assert.equal(panels.length, 6);
      assert.equal(new Set(panels.map(p => p.fill)).size, 3);
      for (const [a,b] of [[0,2],[1,3],[4,5]]) {
        for (const key of ['width','height','fill']) assert.equal(panels[a][key], panels[b][key]);
      }
      if (q.figureKind==='cube') assert.ok(panels.every(p => p.width === p.height));
      if (q.edgeLengths) assert.ok(Math.abs(panels[4].width/panels[4].height - 5/3) < 1e-9);
    }
    assert.equal(app.workedPartsDiagram({grade:1,figureKind:'box'}), null);
    assert.equal(app.workedPartsDiagram({grade:4,diagram:{kind:'box',values:[1]}}), null);
  });

  check('two addends join on one tape, only removed cells get a stroke', () => {
    const tape = (grade, kind, values, answer) => {
      const q = {topic:grade===3?'frac':'kazu',grade,diagram:{kind,values}};
      const quiz = app.problemDiagram(q, false), result = draw(q);
      assert.ok(!quiz.children.some(n => n.props['data-tape-part']));
      const [a,b,c,d,unit] = values, x=a*unit/b, y=c*unit/d, plus=kind==='sum';
      const cells = result.children.filter(n => n.props['data-tape-part']);
      assert.equal(cells.length, 3*unit);
      assert.equal(new Set(cells.map(n => n.props.width)).size, 1);
      assert.equal(labels(result).at(-1), answer);
      for (const [i,cell] of cells.slice(-unit).entries()) {
        const expected = plus ? (i<x?'first':i<x+y?'second':'empty') :
          (i<x-y?'first':i<x?'removed':'empty');
        assert.equal(cell.props['data-tape-part'], expected);
        const strokes = result.children.filter(n => n.type==='line' &&
          n.props.x1 > cell.props.x && n.props.x2 < cell.props.x+cell.props.width);
        assert.equal(strokes.length, Number(expected==='removed'));
      }
      if (plus) {
        assert.notEqual(cells[0].props.fill, cells[unit].props.fill);
        assert.equal(cells[2*unit].props.fill, cells[0].props.fill);
        assert.equal(cells[2*unit+x].props.fill, cells[unit].props.fill);
      }
    };
    tape(3,'sum',[3,9,2,9,9],'5/9');
    tape(3,'difference',[5,9,2,9,9],'3/9');
    tape(4,'sum',[1,6,4,6,6],'5/6');
    tape(5,'sum',[2,3,1,4,12],'11/12');
    tape(5,'difference',[5,6,1,2,6],'2/6 ＝ 1/3');
    assert.equal(app.workedPartsDiagram({diagram:{kind:'sum',values:[1,2,1,4,3]}}),null);
  });

  check('group quantities, whole paper, area and division reach their final step', () => {
    const groups = draw({grade:2,topic:'frac',subtype:'frac-quantity',groupCount:3,groupSize:4});
    assert.match(groups.props['aria-label'], /はこに 4こ/);
    const paper = draw({grade:2,topic:'frac',difficulty:5,isFracViz:true,fn:1,fd:8});
    assert.ok(labels(paper).includes('1/8 が 8こで 1'));
    for (const [kind,values,expected] of [
      ['product',[2,3,3,5],/6\/15 ＝ 2\/5/],
      ['quotient',[3,4,2,5],/15\/8/],
      ['quotient',[3,4,1,8],/1ますで 1つ分 → 6/],
    ]) {
      const q={grade:6,topic:'frac',diagram:{kind,values}};
      const result=draw(q);
      assert.match(labels(result).at(-1),expected);
      assert.match(result.props['aria-label'],expected);
      assert.doesNotMatch(app.fractionActivity(q,0).visual.props['aria-label'],expected);
    }
  });
}
