import assert from 'node:assert/strict';

export function auditScienceObservation(Component, observe, violated) {
  const check = 'science: observations keep the setup, reveal results only in steps or feedback';
  try {
    const app = new Component();
    app.props ||= {};
    app.state.settings = { ...app.defaultSettings(), preferSchoolGrade: true };
    const seen = new Set();
    const props = (svg, tag) => svg.children.filter(el => el.type === tag).map(el => el.props);
    function inspect(q) {
      const plan = app.scienceObservationPlan(q);
      if (!plan) return;
      const quiz = app.problemDiagram(q, false), worked = app.workedDiagram(q);
      assert.equal(quiz.props['data-diagram'], q.skill, q.prompt);
      assert.deepEqual(quiz, app.problemDiagram({ ...q, answer: '非公開' }, false));
      assert.notDeepEqual(quiz, worked, q.prompt);
      assert.ok(!quiz.props['aria-label'].includes(plan.summary), q.prompt);
      assert.ok(worked.props['aria-label'].includes(plan.summary), q.prompt);
      const steps = plan.stages.map((_, index) => app.learningActivity(q, index));
      assert.equal(app.scienceObservationActivity(q, steps.length), null);
      steps.forEach(({actions,visual}, index) => {
        assert.deepEqual(actions.map(a => a.step), plan.stages.map((_, i) => i));
        assert.equal(actions.filter(a => a.selected)[0].step, index);
        assert.ok(visual.props['aria-label']);
        assert.doesNotMatch(JSON.stringify(visual), /NaN|Infinity|undefined/);
        if (index) assert.notDeepEqual(visual, steps[index - 1].visual);
      });
      if (q.skill === 'shadow-direction') {
        const shadows = svg => props(svg,'line').filter(line => line['data-shadow'] !== undefined);
        const sunPositions = svg => props(svg,'circle').filter(c => c.r === 10);
        assert.equal(sunPositions(quiz).length, 0);
        assert.deepEqual(shadows(quiz), shadows(worked));
        assert.deepEqual(shadows(worked).map(l => Math.sign(l.x2 - l.x1)), [1, 0, -1]);
        assert.deepEqual(steps.map(step => sunPositions(step.visual).length), [1, 2, 3]);
        const positions = sunPositions(worked);
        assert.ok(positions[1].cy < positions[0].cy && positions[1].cy < positions[2].cy);
        shadows(worked).forEach((l, i) => assert.ok((l.x2 - l.x1) * (positions[i].cx - l.x1) <= 0));
      }
      if (plan.kind === 'bubble') {
        const bubbles = svg => props(svg,'circle').map(c => c.r);
        const sizes = bubbles(worked);
        assert.equal(bubbles(quiz).length, 2);
        assert.equal(sizes.length, 6);
        assert.ok(sizes[0] > sizes[2] && sizes[4] === sizes[0]);
      }
      if (plan.kind === 'water') {
        assert.match(worked.props['aria-label'], /50 − 42 ＝ 8目もり/);
      }
      if (plan.kind === 'plant') {
        assert.match(worked.props['aria-label'], plan.values.length === 4 ? /アは7cm、イは6cm/ : /13 − 8 ＝ 5cm/);
      }
      if (plan.kind === 'tube') assert.match(worked.props['aria-label'], /差は3目もり/);
      if (plan.kind === 'candle' && q.prompt.includes('0.04％')) {
        assert.match(quiz.props['aria-label'], /ア21％.*イ0.04％.*ア17％.*イ3％/);
        assert.ok(!quiz.props['aria-label'].includes('二酸化炭素'));
      }
      seen.add(plan.kind);
      observe(check);
    }
    const p = app.ensureLearningProfile({grade:3, name:'点検', stars:0, xp:0, mastery:{}});
    app.setState({profiles:[p],profileIdx:0,screen:'start'});
    // Enumerate the actual generators instead of assuming that random draws hit every comparison.
    app.pickRika(p);
    for (const make of app._rikaStages.flat()) inspect({ ...make(), grade:3 });
    for (const unit of app.curriculumCatalog().filter(u => u.subjectId === 'science' && u.grade >= 4 && u.grade <= 6)) {
      for (const item of unit.questions || []) inspect({ ...item, topic:'rika', grade:unit.grade });
    }
    for (const kind of ['sun','paper','wind','rubber','soil','air','bubble','rod','tube','plate','ball','bag','plant','water','candle']) {
      assert.ok(seen.has(kind), 'unexercised observation ' + kind);
    }
  } catch (error) {
    violated(check, error.message, error.stack);
  }
}
