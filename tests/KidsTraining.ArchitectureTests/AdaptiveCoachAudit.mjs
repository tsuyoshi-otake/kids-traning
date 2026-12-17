import assert from 'node:assert/strict';

export function auditAdaptiveCoach(app) {
  // Keep the audit independent of random selection and shuffle order.
  const bank = app.curriculumCatalog().filter(unit => unit.generatorKey === 'curriculum-bank');
  const question = (unit, item) => ({
    ...item, unitId: unit.id, unitGrade: unit.grade, grade: unit.grade,
    topic: unit.topicId, difficulty: item.stage, mode: 'choices',
    choices: [item.distractors[2], item.answer, item.distractors[1], item.distractors[0]],
  });
  const find = (grade, skill, pattern) => {
    for (const unit of bank.filter(u => u.grade === grade)) {
      const item = unit.questions.find(x => x.skill === skill && pattern.test(x.prompt));
      if (item) return question(unit, item);
    }
    assert.fail('Missing grade ' + grade + ' ' + skill + ' ' + pattern);
  };

  for (const [grade, topic, skill, cue] of [
    [1, 'kazu', 'sequence', /まえ/],
    [2, 'frac', 'fraction-parts', /おなじ/],
    [3, 'rika', 'weight-shape', /ねんど/],
    [3, 'shakai', 'map-direction', /きた/],
    [3, 'sougou', 'question-person', /だれ/],
    [3, 'sougou', 'group-records', /わける/],
    [3, 'eigo', 'color-word', /red/],
    [3, 'eigo', 'reply-age', /How old/],
  ]) {
    const card = app.foundationCard({ grade, topic, skill }, 'conditions');
    assert.ok(card, skill);
    assert.match(card.join(' '), cue);
    assert.doesNotMatch(card.join(' '), /[一-龯々]/);
  }

  const subjects = new Set();
  for (const unit of bank) {
    for (const item of unit.questions) {
      const q = question(unit, item);
      const card = app.foundationCard(q, 'concept');
      if (!card) continue;
      subjects.add(unit.grade + '/' + unit.subjectId);
      assert.notEqual(card[1], q.prompt, q.prompt);
      assert.notEqual(card[2], card[3], q.prompt);
      // A text-only two-choice example may not depend on a hidden diagram,
      // or expose the answer to a reading assessment through ruby.
      const source = unit.questions.find(x => x.prompt === card[1]);
      if (source) {
        assert.equal(source.stage, q.difficulty);
        assert.equal(source.skill, q.skill);
        assert.ok(!source.figure && !source.diagram && !source.readingTarget && !source.display);
        assert.notEqual(source.answer, q.answer);
        assert.equal(card[2], source.answer);
        assert.ok(source.distractors.includes(card[3]));
      }
    }
  }
  for (const unit of bank) {
    if (unit.grade >= 4) assert.ok(subjects.has(unit.grade + '/' + unit.subjectId), unit.id);
  }

  const pendulum = find(5, 'pendulum-time', /10往復.*16秒.*1往復/);
  const before = structuredClone(pendulum);
  assert.equal(app.adaptiveChoiceReason(pendulum, '16秒'), 'conditions');
  assert.equal(app.adaptiveChoiceReason(pendulum, pendulum.answer), '');
  assert.equal(app.adaptiveChoiceReason(pendulum, '99秒'), '');
  assert.notEqual(app.foundationCard(pendulum, 'conditions')[1], app.foundationCard(pendulum, 'calculation')[1]);
  assert.deepEqual(app.foundationCard(pendulum, 'conditions'), app.foundationCard(pendulum, 'conditions'));
  assert.deepEqual(pendulum, before);

  const support = find(5, 'disaster-support-roles', /地域の人どうし/);
  assert.equal(support.answer, '共助');
  for (const [answer, cue] of [['自助', /家族/], ['公助', /市や県/]]) {
    const first = app.choiceRetryHint(support, answer, 1);
    assert.match(first, cue);
    assert.equal(app.choiceRetryHint({ ...support, choices: [...support.choices].reverse() }, answer, 1), first);
    assert.notEqual(app.choiceRetryHint(support, answer, 2), first);
    assert.equal(app.choiceRetryHint(support, answer, 3), '');
  }

  const bytes = find(10, 'data-size', /白黒2色/);
  assert.equal(app.adaptiveChoiceReason(bytes, '128バイト'), 'calculation');
  assert.match(app.choiceRetryHint(bytes, '128バイト', 2), /8ビット/);
  assert.notEqual(app.choiceRetryHint(bytes, '128バイト', 1), app.choiceRetryHint(bytes, '24バイト', 1));
  const inquiry = find(11, 'weighted-comparison', /参加率/);
  assert.match(app.choiceRetryHint(inquiry, '37.5％', 1), /人数/);
  const venue = find(12, 'proposal-constraints', /徒歩10分以内/);
  assert.match(app.choiceRetryHint(venue, '40席、徒歩5分、4000円', 1), /40席/);
  assert.match(app.choiceRetryHint(venue, '60席、徒歩12分、5000円', 1), /徒歩12分/);
  assert.equal(app.adaptiveChoiceReason(venue, '45席、徒歩10分、7000円'), 'calculation');
  const density = find(7, 'density-calculation', /./);
  assert.match(app.foundationCard(density, 'conditions').join(' '), /質量.*体積/);
  assert.equal(app.sameSkillPair({ ...density, skill: 'unknown' }, 'unknown', 7), null);
}
