import assert from 'node:assert/strict';

export function auditJuniorRegression(app) {
  const units = app.curriculumCatalog().filter(unit => unit.grade >= 7 && unit.grade <= 9);
  const rows = units.flatMap(unit => unit.questions.map(item => ({ unit, item })));
  const bySkill = (skill, grade) => rows.filter(({ unit, item }) => unit.grade === grade && item.skill === skill);
  const probe = new app.constructor();
  probe.props ??= {};
  const generate = ({ unit, item }) => {
    const p = probe.ensureLearningProfile({ grade: unit.grade, stars: 0, xp: 0, mastery: {} });
    return probe.genFor(unit.id, p, item.stage, item);
  };
  const systems = bySkill('scale-and-eliminate', 8);
  assert.ok(systems.length >= 3);
  for (const row of systems) {
    const q = generate(row);
    const [, left, right] = q.prompt.match(/^2x\+3y=(\d+)、x\+2y=(\d+)/);
    assert.equal(Number(q.answer), 2 * Number(right) - Number(left));
    // The two equations share a line, even when a small screen later wraps it.
    const hint = probe.mathCoachHint(q, row.item.distractors[0], 2);
    for (const guidance of [hint, q.explanation]) {
      assert.doesNotMatch(guidance, /[上下]の式/);
      assert.match(guidance, /2つ目の式.*1つ目の式/);
    }
  }
  const angles = bySkill('congruence-included-angle', 8);
  assert.ok(new Set(angles.map(({ item }) => item.answer)).size >= 3, 'one repeated answer bypasses the proof');
  for (const row of angles) {
    const q = generate(row);
    assert.ok(probe.learningActivity(q, 0), q.prompt);
    assert.match(q.explanation, /AB.*AC.*DE.*DF/);
  }
  for (const { item } of bySkill('quadratic-factorization', 9)) {
    const pair = item.prompt.match(/^x²([+-]\d+)x([+-]\d+)=0の解は/);
    if (!pair) continue;
    const roots = item.answer.match(/-?\d+/g).map(Number);
    assert.equal(roots.length, 2);
    for (const x of roots) {
      assert.equal(x * x + Number(pair[1]) * x + Number(pair[2]), 0);
      assert.ok(item.explanation.includes('x=' + x), item.prompt);
    }
  }

  assert.deepEqual(app.furiganaNumberAt('1回分裂する', 0), ['1回', 'いっかい']);
  assert.deepEqual(app.furiganaNumberAt('1回分の量', 0), ['1回分', 'いっかいぶん']);
  assert.match(JSON.stringify(app.gradeText(7, '線上に点イ')), /せんじょう/);
  const science = rows.filter(({ unit }) => unit.id.startsWith('science.'));
  assert.deepEqual([...new Set(science.map(({ unit }) => unit.grade))].sort(), [7, 8, 9]);
  for (const { item } of science) {
    if (item.diagram || item.figure) continue;
    assert.doesNotMatch(item.prompt, /調べた表です|^図の波形|^断面図で|^図で、|^火山灰の図で|図のどこを|並列につないだ図で|^同じ図で|動物の図で|^表にある/);
  }
  const completions = bySkill('perfect-completion', 9).filter(({ item }) => item.stage === 2);
  assert.ok(new Set(completions.map(({ item }) => item.answer)).size >= 2);
  const already = completions.find(({ item }) => item.prompt.includes('already started'));
  assert.match(already.item.answer, /もう始まった/);
  assert.match(already.item.explanation, /yet.*already/);
  const energy = bySkill('design-tradeoffs', 9).find(({ item }) => item.prompt.includes('使う電気'));
  assert.match(energy.item.answer, /消費電力量/);
  assert.match(energy.item.explanation, /電力.*W.*時間.*h.*Wh/);
}
