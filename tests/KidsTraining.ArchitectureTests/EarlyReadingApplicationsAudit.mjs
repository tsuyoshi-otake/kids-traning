import assert from 'node:assert/strict';

function withoutRuby(value) {
  if (Array.isArray(value)) return value.map(withoutRuby).join('');
  if (value?.type === 'ruby') return '';
  if (value?.children) return withoutRuby(value.children);
  return String(value ?? '');
}

export function auditEarlyReadingApplications(app) {
  const skills = [
    ['read-details', 'read-details', 'sequence', 'reason', 'read-details'],
    ['read-details', 'sequence', 'reason', 'reference', 'feeling'],
    ['read-details', 'sequence', 'reason', 'sequence', 'read-details']
  ];
  const probe = Object.create(app);
  const learner = probe.ensureLearningProfile({ grade: 1, name: 'テスト', mastery: {}, xp: 0, stars: 0 });
  probe.pickDokkai(learner);
  const applications = probe.earlyReadingApplications();
  const texts = probe._readingPassages.map(row => row.t.replace(/\s/g, ''));
  assert.equal(new Set(texts).size, texts.length, 'Repeated reading passage');
  for (const [i, stages] of skills.entries()) {
    const grade = i + 1;
    const rows = applications.filter(r => r.g === grade);
    for (const [j, skill] of stages.entries()) {
      const stage = j + 1;
      const cases = rows.filter(r => r.s === stage);
      const key = 'Grade ' + grade + ' stage ' + stage;
      assert.ok(cases.length >= 4, key);
      assert.equal(cases.length * stages.length, rows.length, key);
      assert.equal(new Set(cases.map(r => r.a)).size, cases.length, key);

      const task = row => ({ topic: 'dokkai', grade, prompt: row.q });
      const focus = app.practiceCode(task(cases[0]));
      const pool = probe._readingPassages.filter(row =>
        row.g === grade && row.s === stage && app.practiceCode(task(row)) === focus);
      assert.ok(focus && pool.length >= cases.length, key);
      probe.effectiveGrade = () => grade;
      probe.topicStage = () => stage;
      for (const row of cases) {
        // Exercise every eligible index without changing the host app's RNG or order of choices.
        const index = pool.findIndex(entry => entry.t === row.t);
        assert.ok(index >= 0, row.t);
        probe.rand = (min, max) => {
          delete probe.rand;
          assert.equal(min, 0);
          assert.equal(max, pool.length - 1, row.q);
          return index;
        };
        const q = { ...probe.pickDokkai({ ...learner, grade, _practiceFocus: focus }), grade };
        assert.equal(q.prompt, row.t + '\nもんだい： ' + row.q);
        assert.equal(app.practiceSkill(q), skill, q.prompt);
        assert.equal(q.answer, row.a);
        assert.equal(q.explanation, row.e);
        assert.equal(new Set(q.choices).size, 4, row.q);
        assert.deepEqual(new Set(q.choices), new Set([row.a, ...row.c]));
        assert.ok(app.readingPunctuation(row.t)?.stops.length >= 2, row.t);
        assert.ok(app.readingPunctuation(row.q) && app.readingPunctuation(row.e), row.q);
        const hints = [app.readingActivity(q, 1)?.guide, ...[1, 2].map(n => app.languageCoachHint(q, row.c[0], n))];
        assert.equal(new Set(hints).size, 3, row.q);
        for (const hint of hints) assert.ok(hint?.trim() && !hint.includes(q.answer), row.q);

        if (grade === 1) assert.doesNotMatch([q.prompt, ...q.choices, row.e].join(''), /\p{Script=Han}/u);
        const views = [app.promptRich(q), app.explanationRich(q),
          ...q.choices.map((choice, k) => app.questionChoiceRich(q, k, choice))];
        for (const view of views) assert.doesNotMatch(withoutRuby(view), /\p{Script=Han}/u, row.q);
      }
    }
  }
}
