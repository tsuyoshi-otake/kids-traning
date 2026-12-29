import assert from 'node:assert/strict';

// Issue #160. Left and right are taught in the easier half of the first number level,
// before any question asks a child to count from one of the two sides.
const nodes = value => Array.isArray(value) ? value.flatMap(nodes)
  : value && typeof value === 'object' ? [value, ...nodes(value.children || [])] : [];
const texts = value => nodes(value).filter(n => n.type === 'text').map(n => n.children.join(''));
const pictures = value => nodes(value).filter(n => n.props?.['data-picture']).map(n => {
  const [, x] = /translate\((-?[\d.]+) /.exec(n.props.transform);
  return { id: n.props['data-picture'], x: Number(x) };
});

export function auditLeftRight(app) {
  const id = 'math.g1.kazu', unit = app.curriculumUnit(id);
  const profile = app.ensureLearningProfile({ name: 'テスト', grade: 1, mastery: {}, xp: 0, stars: 0 });
  app.setState({ profiles: [profile], profileIdx: 0, settings: app.defaultSettings(), muted: true });
  const late = new Set(unit.lateSkills[1]), kinds = new Set(), positions = new Set();
  assert.ok(!late.has('type-left-right'), 'left and right belong to the easier half');
  for (let i = 0; i < 1500; i++) {
    const q = app.genFor(id, profile, 1);
    if (q.isOrder) {
      assert.ok(late.has(app.practiceSkill(q)), 'counting from a side comes later: ' + app.practiceSkill(q));
      assert.ok(q.op >= 1 && q.op <= q.oc && q.oc >= 4 && q.oc <= 8);
      positions.add(q.op);
      const row = app.numberFigureRow(q);
      assert.equal(row.vizKind, 'order', 'both ends of the row are named');
      const guide = texts(app.learningActivity(q, 0).visual);
      assert.ok(guide.includes('ひだり') && guide.includes('みぎ'));
      assert.match(String(app.unitReviewVisual(q).props.className), /kt-row-ends/);
    }
    if (q.subtype !== 'left-right') continue;
    // Read the expected answer from the drawn positions, not from the generator's index.
    const quiz = app.problemDiagram(q, false), drawn = pictures(quiz).sort((a, b) => a.x - b.x);
    const names = drawn.map(p => app.leftRightNames()[p.id]);
    assert.equal(new Set(names).size, 5);
    const [, from, side] = /^(?:いちばん |(.+)の すぐ )(ひだり|みぎ)に あるのは どれ？$/.exec(q.prompt) || assert.fail(q.prompt);
    const expected = from ? names[names.indexOf(from) + (side === 'ひだり' ? -1 : 1)] : names[side === 'ひだり' ? 0 : 4];
    assert.equal(q.answer, expected, q.prompt + ' ' + names);
    assert.equal(new Set(q.choices).size, 4);
    assert.ok(q.choices.includes(expected) && q.choices.every(c => names.includes(c)) && !q.choices.includes(from));
    const opposite = from ? names[names.indexOf(from) + (side === 'ひだり' ? 1 : -1)] : names[side === 'ひだり' ? 4 : 0];
    assert.ok(q.choices.includes(opposite), 'the mirrored mistake is offered');
    kinds.add((from ? 'next' : 'end') + side);

    // Before answering, neither the figure, the hints nor the worked example may give it away.
    assert.ok(!texts(quiz).some(t => /ひだり|みぎ/.test(t)), 'the quiz figure names no side');
    for (const miss of [1, 2]) assert.ok(!app.earlyMathCoachHint(q, opposite, miss).includes(q.answer));
    assert.ok(!app.earlyStallHints(q).join('').includes(q.answer));
    const lesson = app.introLessonExample(unit, q);
    assert.ok(!JSON.stringify([lesson.prompt, lesson.flow, lesson.why, lesson.result, texts(lesson.diagram)]).includes(q.answer));
    for (const figure of [lesson.diagram, app.workedDiagram(q)]) {
      const labels = nodes(figure).filter(n => n.type === 'text');
      const x = word => labels.find(n => n.children.join('') === word).props.x;
      assert.ok(x('ひだり') < x('みぎ'), 'the worked figure names both sides in place');
    }
  }
  assert.deepEqual([...kinds].sort(), ['endひだり', 'endみぎ', 'nextひだり', 'nextみぎ'].sort());
  assert.equal(positions.size, 8);
}
