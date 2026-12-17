import assert from 'node:assert/strict';

export function auditTutorPractice(app) {
  const probe = Object.create(app);
  probe.props = app.props || {};
  const learner = probe.ensureLearningProfile({ grade: 2, name: 'テスト', mastery: {}, stars: 0, xp: 0 });
  probe.state = { ...app.state, profiles: [learner], profileIdx: 0,
    settings: { ...probe.defaultSettings(), preferSchoolGrade: true, schoolGrade: 2 } };
  let seed = 47;
  probe.rand = (lo, hi) => {
    seed = Math.imul(1664525, seed) + 1013904223 >>> 0;
    return lo + Math.floor(seed / 4294967296 * (hi - lo + 1));
  };
  const pairFor = (q, excluded = []) => {
    const before = JSON.stringify([q, learner, probe.state.session]);
    const pair = probe.tutorPractice(q, excluded);
    assert.equal(JSON.stringify([q, learner, probe.state.session]), before, 'Tutor changed scored work');
    assert.ok(pair, q.prompt);
    const { lesson, check } = pair;
    assert.equal(lesson.original, q);
    assert.ok(![q.prompt, ...excluded].includes(check.prompt));
    assert.notEqual(check.answer, lesson.answer);
    assert.equal(probe.practiceSkill(check.original), probe.practiceSkill(q));
    for (const key of ['unitId', 'grade', 'difficulty', 'mode']) assert.equal(check.original[key], q[key]);
    for (const plan of [lesson, check]) {
      assert.equal(plan.prompt, plan.original.prompt);
      assert.equal(plan.answer, String(plan.original.answer));
      assert.equal(plan.steps.at(-1).expected, plan.answer);
      assert.ok(plan.steps.length >= 2);
      if (plan.original.mode === 'choices') assert.deepEqual(plan.choices, plan.original.choices);
      for (const step of plan.steps) {
        assert.ok(step.say && step.help && step.visual?.type && step.expected);
        if (step.choices) assert.ok(step.choices.includes(step.expected));
        assert.ok(!step.say.includes(plan.original.explanation));
      }
      assert.ok(!plan.questionVisual, 'Independent check should not reuse the guided diagram');
    }
    return pair;
  };

  const story = (grade, stage, subtype) => probe.genFor('math.g' + grade + '.story',
    learner, stage, undefined, probe.practiceCode({ topic: 'story', subtype }));
  const join = story(1, 1, 'story-join');
  assert.equal(pairFor(join).lesson.steps[0].expected, 'たしざん');
  const change = story(2, 5, 'story-change-money');
  const money = pairFor(change);
  for (const plan of [money.lesson, money.check]) {
    const [x, y, paid] = plan.prompt.match(/\d+/g).map(Number).sort((a, b) => a - b);
    assert.equal(plan.steps[0].expected, String(x + y));
    assert.equal(plan.answer, String(paid - x - y));
  }
  pairFor(change, [money.check.prompt]);
  const two = pairFor(story(1, 5, 'story-two-changes')).lesson;
  const [start, gone] = two.prompt.match(/\d+/g).map(Number);
  assert.equal(two.steps[0].expected, String(start - gone));
  const expression = probe.genFor('math.g1.story', learner, 1, undefined,
    probe.practiceCode({ topic: 'story', skill: 'subtract-expression' }));
  assert.equal(pairFor(expression).lesson.steps[0].expected, 'へる');

  const row = probe.earlyReadingApplications().find(item => item.g === 1 && item.s === 1 && item.q.startsWith('けんが'));
  const reading = { ...probe.genFor('japanese.g1.dokkai', learner, 1),
    prompt: row.t + '\nもんだい： ' + row.q, answer: row.a, choices: [row.a, ...row.c], explanation: row.e };
  const lesson = pairFor(reading).lesson;
  assert.equal(lesson.steps[0].expected, '2');
  assert.deepEqual(lesson.steps[0].choices, ['1', '2']);
  const opposites = probe.tutorPracticePlan({ ...reading, topic: 'goi', unitId: 'japanese.g1.goi',
    prompt: '「あつい」の はんたいの ことばは？', answer: 'さむい', choices: ['さむい', 'あかい', 'あまい'] });
  assert.ok(opposites.steps[0].choices.includes(opposites.steps[0].expected));
  assert.equal(opposites.steps.at(-1).expected, 'さむい');

  assert.equal(probe.tutorPractice({ ...reading, choices: ['ちがう'] }), null);
  assert.equal(probe.tutorPractice({ ...reading, readingTarget: '音声' }), null);
  assert.equal(probe.tutorPractice({ ...change, answer: '9999' }), null);
  assert.equal(probe.tutorPractice({ ...join, isTape: true }), null);
  let draws = 0;
  probe.genFor = () => { draws++; return join; };
  assert.equal(probe.tutorPractice(join), null);
  assert.equal(draws, 24, 'A repeated generator stops at the practice search limit');
}
