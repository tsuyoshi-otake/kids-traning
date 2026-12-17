import assert from 'node:assert/strict';

// Use the app's normal session builder and exported question generators. Keep
// its clock and random stream separate from the surrounding curriculum audit.
export function auditSpacedPractice(runtime) {
  const app = new runtime.constructor();
  app.props ||= {};
  app.state.settings = { ...app.defaultSettings(), preferSchoolGrade: true };
  app.recordLearningHistory = () => {};
  const day = 86400000, start = Date.UTC(2026, 11, 1, 6);
  const realClock = Date.now, realRandom = Math.random;
  let now = start, seed = 134;
  Date.now = () => now;
  Math.random = () => ((seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0) / 4294967296);

  try {
    // Three next-day probes for every real stage, including letter, kanji
    // and multiplication pools too large to rely on 24 random draws.
    // Reseed each case so changing one selector cannot shift the next input.
    let sample = 0;
    for (let grade = 1; grade <= 12; grade++) {
      const p = app.ensureLearningProfile({ grade, mastery: {} });
      for (const unit of app.curriculumCatalog().filter(u => u.grade === grade)) {
        const id = unit.id;
        for (const stage of app.unitStages(unit)) for (let i = 0; i < 3; i++) {
          seed = 134 + sample++ * 2654435761;
          now = start;
          const stat = p.unitStats[id] = { ...app.blankUnitStat(), level: stage };
          const first = app.genFor(id, p, stage);
          app.recordEvidence(p, { ...first, sessionRole: 'mixed' }, 'independent', 1);
          const before = structuredClone(stat);
          const s = { activeTargetTopic: id, targetTopics: [id], questions: [],
            supportTopics: {}, questionCounts: {}, lastQuestionKey: '', reviewTopics: [id] };
          now += day;
          const q = app.generateSessionQuestion(p, s, 'review');
          assert.equal(q.unitId, id);
          assert.equal(q.difficulty, stage);
          assert.ok(app.practiceCode(first), first.prompt);
          assert.equal(app.practiceCode(q), app.practiceCode(first), id + ' ' + first.prompt);
          assert.deepEqual(stat.spacedReviews, before.spacedReviews);
          assert.deepEqual(stat.multiplicationFacts, before.multiplicationFacts);
          assert.equal(stat.attempts, before.attempts);
          if (q.choices?.length) {
            assert.equal(new Set(q.choices).size, q.choices.length);
            assert.ok(q.choices.includes(q.answer));
          }
        }
      }
    }
    assert.ok(sample > 0);
    seed = 134;
    for (let grade = 1; grade <= 12; grade++) {
      now = start;
      const p = app.ensureLearningProfile({ grade, mastery: {} });
      const unit = app.curriculumCatalog().find(u => u.grade === grade &&
        (grade <= 3 ? u.topicId === 'bun' : u.questions.length));
      const id = unit.id, stage = app.unitStages(unit)[0];
      let q;
      for (let draw = 0; draw < 100; draw++) {
        q = app.genFor(id, p, stage, unit.questions.find(item => item.stage === stage));
        if (grade > 3 || q.punctuation?.kind === 'stop') break;
      }
      const skill = app.practiceCode(q);
      assert.ok(skill, id);
      app.setState({ profiles: [p], profileIdx: 0, session: null });
      app.recordEvidence(p, { ...q, sessionRole: 'mixed' }, 'independent', 1);
      const resumed = app.ensureLearningProfile({ ...structuredClone(p), learningCatalogRevision: 'older' });
      app.setState({ profiles: [resumed] });
      const stat = resumed.unitStats[id];
      // Isolate the skill calendar from the independent unit-level interval.
      stat.nextReviewAt = start + 21 * day;
      let last = q;
      for (const [step, offset] of [1, 3, 7].entries()) {
        now = start + offset * day - 1;
        assert.ok(!app.dueTopics(resumed).includes(id), id + ' early');
        now++;
        assert.ok(app.dueTopics(resumed).includes(id), id + ' due ' + offset);
        const session = app.buildSession(resumed, 1);
        const review = session.questions[0];
        assert.equal(review.sessionRole, 'review');
        assert.equal(review.unitId, id);
        assert.ok(!session.reviewTopics.includes(id));
        assert.equal(app.practiceCode(review), skill);
        assert.notEqual(review.prompt, last.prompt, id);
        assert.equal(review.practiceStep, 'spaced-' + step + '-recall');
        assert.match(app.practiceStepLabel(review), /おさらい/);
        app.recordEvidence(resumed, review, 'independent', 1);
        assert.equal(stat.nextReviewAt, start + 21 * day);
        assert.equal(stat.retentionStep, 0);
        assert.ok(!app.practiceDue(resumed, id), id + ' duplicated');
        last = review;
      }
      assert.equal(stat.spacedReviews, undefined);
      assert.equal(stat.attempts, 4);
      assert.equal(p.unitStats[id].attempts, 1);
    }

    // These labels are areas to check. They must not claim a wrong final
    // answer when the history event was actually assisted or revealed.
    const condition = { prompt: '24 この うち 6 こ。のこりは 何こ？', answer: '18' };
    for (const [q, outcome, meta, expected] of [
      [condition, 'incorrect', { userAnswer: '24' }, 'conditions'],
      [{ ...condition, topic: 'story' }, 'incorrect', { userAnswer: '17' }, 'calculation'],
      [{ topic: 'story' }, 'assisted', {}, 'conditions'],
      [{ topic: 'add' }, 'incorrect', {}, 'calculation'],
      [{ unitId: 'math.g7.signed-numbers', prompt: '−7 ＋ 2' }, 'incorrect', {}, 'calculation'],
      [{ topic: 'keyboard' }, 'assisted', {}, 'input'],
      [{ topic: 'add' }, 'revealed', {}, 'concept'],
      [{}, 'assisted', {}, 'support'],
      [condition, 'independent', { userAnswer: '18' }, ''],
    ]) assert.equal(app.practiceDiagnosis(q, outcome, meta), expected);

    now = start;
    const p = app.ensureLearningProfile({ grade: 5, mastery: {} });
    const u = app.curriculumCatalog().find(unit => unit.grade === 5 && unit.questions.length);
    const id = u.id, stat = p.unitStats[id];
    stat.level = 3;
    const q = { ...app.genFor(id, p, 3), sessionRole: 'review' };
    const mark = (outcome, stage = 3) => app.recordEvidence(p, { ...q, difficulty: stage }, outcome, 0);
    mark('revealed');
    assert.equal(stat.spacedReviews[0].reason, 'concept');
    assert.equal(app.practicePlan(stat)[0].hits, 0);
    now += day;
    mark('independent', 1);
    assert.equal(stat.spacedReviews[0].step, 0, 'bridge cannot advance a harder skill');
    mark('independent');
    assert.equal(stat.spacedReviews[0].step, 1);
    mark('independent');
    assert.equal(stat.spacedReviews[0].step, 1);
    now += day * 2;
    mark('incorrect');
    assert.equal(stat.spacedReviews[0].step, 0, 'new miss resets the calendar');
    assert.equal(app.spacedDueAt(stat.spacedReviews[0]), now + day);
    now += day * 12;
    mark('independent');
    mark('independent');
    assert.equal(app.spacedDueAt(stat.spacedReviews[0]), now + day, 'no catch-up burst');
    assert.match(app.practiceStepLabel({ practiceStep: 'spaced-0-conditions' }), /といを よもう/);

    // A scheduled star confirmation outranks a due skill at a lower stage.
    now += day;
    stat.retentionStartedAt = now - 1;
    stat.level = app.terminalUnitStage(id);
    stat.nextReviewAt = now;
    const s = { supportTopics: {} };
    assert.equal(app.sessionStage(p, s, id, 'review'), stat.level);
    stat.nextReviewAt = now + 21 * day;
    assert.equal(app.sessionStage(p, s, id, 'review'), 3);
    mark('independent');
    assert.equal(stat.retentionStep, 0);
    assert.equal(stat.nextReviewAt, now + 21 * day);

    for (let i = 0; i < 20; i++) {
      const task = { ...q, skill: 'probe-' + i, prompt: 'private-' + i };
      app.recordEvidence(p, task, i % 3 ? 'independent' : 'incorrect', 0);
      const pending = [...app.practiceQueue(stat), ...app.spacedQueue(stat)];
      assert.ok(new Set(pending.map(row => row.skill || row.item)).size <= 6);
      assert.ok(!JSON.stringify(pending).includes('private-'));
    }
    const snapshot = structuredClone(stat);
    app.recordPracticeReview(stat, { ...q, sessionRole: 'calib' }, 'incorrect', 3, now);
    assert.deepEqual(stat, snapshot);
    const row = stat.spacedReviews[0];
    assert.deepEqual(app.spacedQueue({ spacedReviews: [null, {}, { ...row, last: -1 },
      { ...row, step: -1 }, { ...row, reason: 'untrusted' }, { ...row, skill: '<script>' }] }), []);
    assert.deepEqual(app.spacedQueue(app.blankUnitStat()), []);
  } finally {
    Date.now = realClock;
    Math.random = realRandom;
  }
}
