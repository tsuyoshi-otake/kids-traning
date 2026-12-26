import assert from 'node:assert/strict';

// A single keyed answer is only fair if the question itself supplies the conditions.
export function auditUpperPrimaryRegression(app) {
  const units = app.curriculumCatalog().filter(u => u.grade >= 4 && u.grade <= 6);
  function questions(id, skill) {
    const unit = units.find(u => u.id === id);
    assert.ok(unit, id);
    const items = unit.questions.filter(item => item.skill === skill);
    assert.ok(items.length, id + ' ' + skill);
    return items.map(item => app.pickCurriculumBank(unit, item.stage, item));
  }

  for (const q of questions('math.g4.number-calculation', 'round-place')) {
    const amounts = [...q.prompt.matchAll(/(\d+)(冊|円|人|m)?/g)];
    const digits = amounts[0];
    const place = q.prompt.match(/(千|百|十)の位まで/);
    assert.ok(digits && place, q.prompt);
    assert.match(q.prompt, /四捨五入/);
    const step = { 千: 1000, 百: 100, 十: 10 }[place[1]];
    const input = Number(digits[1]);
    const value = q.prompt.includes('のべ人数') ? input + Number(amounts[1][1]) :
      q.prompt.includes('残りの道のり') ? input - Number(amounts[1][1]) : input;
    const rounded = Math.round(value / step) * step;
    assert.equal(q.answer, String(rounded) + (digits[2] || ''), q.prompt);
    assert.ok(q.explanation.includes({ 千: '百', 百: '十', 十: '一' }[place[1]] + 'の位'), q.prompt);
  }

  for (const skill of ['scale-enlarge', 'scale-reduce']) {
    for (const q of questions('math.g6.geometry-measurement', skill)) {
      const [length, numerator, denominator] = q.diagram.values;
      // State the original length first. In the reverse reading, e.g. a drawing
      // with an 8 cm side at half scale, the 16 cm distractor would be correct.
      const source = q.prompt.indexOf(length + 'cm');
      const scale = q.prompt.indexOf(denominator === 1 ? numerator + '倍' : numerator + '/' + denominator);
      assert.ok(source >= 0 && scale > source, q.prompt);
      const expected = length * numerator / denominator + 'cm';
      assert.equal(q.answer, expected, q.prompt);
      assert.ok(q.explanation.includes(expected), q.prompt);
    }
  }

  for (const q of questions('math.g6.fraction-expression', 'whole-to-fraction')) {
    const values = q.choices.map(choice => {
      assert.match(choice, /^\d+\/[1-9]\d*$/, q.prompt);
      const [numerator, denominator] = choice.split('/').map(Number);
      return numerator / denominator;
    });
    assert.equal(values.length, 4, q.prompt);
    assert.equal(new Set(values).size, 4, q.choices.join(', '));
    assert.ok(q.choices.some(choice => choice !== q.answer && choice.endsWith('/1')), q.prompt);
  }

  const tree = questions('science.g4.life-seasons', 'seasonal-records')
    .find(q => q.answer === '冬に葉が残るか');
  assert.ok(tree);
  // Each of the other three choices must be observable from the supplied record.
  for (const detail of ['校庭', '晴れ', '緑色']) assert.ok(tree.prompt.includes(detail), tree.prompt);
  assert.doesNotMatch(tree.prompt, /冬/);

  const sky = questions('science.g4.earth-sky', 'sky-position').find(q => q.answer === '時刻と方角');
  assert.ok(sky);
  assert.match(sky.prompt, /日による|日を変えて/);
  const motor = questions('science.g4.matter-energy', 'motor-current')
    .find(q => q.answer === '小さいとき10回、大きいとき16回');
  assert.ok(motor);
  assert.match(motor.prompt, /同じ時間|\d+秒ずつ/);

  // Do not ask children to inspect a diagram or photo that is not on the page.
  for (const unit of units.filter(u => u.id.startsWith('science.'))) {
    for (const item of unit.questions) {
      const q = app.pickCurriculumBank(unit, item.stage, item);
      if (q.figure || q.diagram || /「[^」]+→[^」]+」の図/.test(q.prompt)) continue;
      if (app.scienceActivity({ ...q, grade: unit.grade }, 0)) continue;
      assert.doesNotMatch(q.prompt, /(?:写真|図)です。|の図で[、は]|の絵で、/);
    }
  }
}
