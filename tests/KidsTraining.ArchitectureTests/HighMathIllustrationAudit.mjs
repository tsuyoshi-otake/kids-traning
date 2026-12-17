import assert from 'node:assert/strict';

const skills = [
  'vertex-shift', 'complete-square', 'tangent-level', 'closed-interval-max', 'restricted-minimum',
  'sine-lengths', 'tangent-lengths', 'cosine-rule-acute', 'cosine-rule-obtuse',
  'coordinate-distance', 'internal-coordinate', 'circle-completion', 'chord-from-center',
  'polynomial-derivative', 'tangent-intercept', 'cubic-extremum', 'area-polynomial-curves',
  'derivative-composition', 'derivative-product', 'derivative-quotient', 'natural-log-derivative',
  'logarithmic-minimum', 'integral-absolute-value', 'vector-parallel', 'vector-orthogonal',
  'complex-plane-rotation', 'complex-plane-distance', 'ellipse-foci',
];

const points = path => path.props.d.slice(1).replace(/ Z$/, '').split(' L').map(pair=>pair.split(' ').map(Number));
const segment = line => [line.props.x2 - line.props.x1, line.props.y1 - line.props.y2];

export function auditHighMathIllustration(app) {
  const coverage = new Map(skills.map(skill => [skill, 0]));
  for (const unit of app.curriculumCatalog().filter(u=>u.grade>=10 && u.subjectId==='math')) {
    for (const item of unit.questions) {
      const q = {...item, grade:unit.grade, topic:unit.topicId, unitId:unit.id};
      const svg = app.highMathIllustration(q);
      if (!coverage.has(q.skill)) {
        assert.equal(svg, null, q.prompt);
        continue;
      }
      coverage.set(q.skill,coverage.get(q.skill)+1);
      assert.equal(svg?.type,'svg',q.prompt);
      assert.equal(svg.props.role,'img');
      assert.ok(svg.props['aria-label'].includes(q.answer), q.prompt);
      assert.deepEqual(app.workedDiagram(q),svg,q.prompt);
      assert.equal(app.highMathIllustration({...q,answer:'999999'}),null,q.prompt);
      assert.equal(app.highMathIllustration({...q,prompt:'壊れた問題文'}),null,q.prompt);
      assert.doesNotMatch(JSON.stringify(svg),/NaN|undefined|Infinity/);
      for (const node of svg.children.filter(n=>n.type==='text')) {
        const {x,y,fontSize} = node.props;
        const half = [...node.children[0]].reduce((sum,ch)=>sum+(ch.codePointAt(0)>255?1:.56),0)*fontSize/2;
        assert.ok(x-half>=0 && x+half<=320 && y>=fontSize*.75 && y<=182,q.prompt);
      }

      if (q.skill.startsWith('vector-') || q.skill==='complex-plane-rotation') {
        const [a,b] = svg.children.filter(n=>n.type==='line').slice(-2).map(segment);
        if (q.skill==='vector-parallel') {
          assert.ok(Math.hypot(a[0]-3*b[0],a[1]-3*b[1])<1e-6);
        } else {
          assert.ok(Math.abs(a[0]*b[0]+a[1]*b[1])<1e-6);
          if (q.skill==='complex-plane-rotation') assert.ok(Math.hypot(a[0]+b[1],a[1]-b[0])<1e-6);
        }
      }
      if (q.skill==='sine-lengths'||q.skill==='tangent-lengths') {
        const [a,b,c] = points(svg.children.find(n=>n.type==='path'));
        const side = (p,r)=>Math.hypot(p[0]-r[0],p[1]-r[1]);
        const [top,bottom] = q.answer.split('/').map(Number);
        const ratio = side(b,c)/side(a,q.skill==='sine-lengths'?b:c);
        assert.ok(Math.abs(ratio-top/bottom)<1e-8,q.prompt);
      }
      // The marked point lies on the drawn tangent, not just on the curve.
      const strokes = svg.children.filter(n=>n.type==='path' && n.props.fill==='none');
      if (strokes.length===2 && points(strokes[1]).length===2) {
        const [[x1,y1],[x2,y2]]=points(strokes[1]);
        const {cx,cy}=svg.children.find(n=>n.type==='circle').props;
        assert.ok(Math.abs(y1+(cx-x1)*(y2-y1)/(x2-x1)-cy)<1e-6,q.prompt);
        const samples=points(strokes[0]);
        assert.ok(samples.some(([x,y])=>Math.hypot(x-cx,y-cy)<1e-5),q.prompt);
      }
    }
  }
  for (const [skill,n] of coverage) assert.ok(n>=4,skill+' has '+n+' illustrated questions');
}
