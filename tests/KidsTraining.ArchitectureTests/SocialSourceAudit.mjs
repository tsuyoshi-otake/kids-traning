import assert from 'node:assert/strict';

const nodes = tree => Array.isArray(tree) ? tree.flatMap(nodes)
  : tree?.type ? [tree, ...nodes(tree.children)] : [];
const marked = (tree, key) => nodes(tree).map(n => n.props[key]).filter(v => v !== undefined);

export function auditSocialSource(Component, observe, violated) {
  const check = 'social studies: compare illustrated evidence and read north-up maps';
  observe(check);
  const original = Math.random;
  try {
    const app = new Component();
    app.props ||= {};
    app.state.settings = { ...app.defaultSettings(), preferSchoolGrade: true };
    // Fixed items only. Isolate their choice shuffle from other audits.
    let seed = 145;
    Math.random = () => ((seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0) / 4294967296);
    const selected = new Set(['photo-evidence', 'prefecture-map', 'island-areas', 'classify-landforms', 'map-directions', 'map-symbols']);
    const photos = new Set();
    let maps = 0, north = 0;
    for (const unit of app.curriculumCatalog().filter(u => u.subjectId === 'social' && [4, 5].includes(u.grade))) {
      const profile = app.ensureLearningProfile({ grade: unit.grade, name: '点検', stars: 0, xp: 0, mastery: {} });
      app.setState({ profiles: [profile], profileIdx: 0, screen: 'start' });
      for (const item of unit.questions.filter(q => selected.has(q.skill))) {
        const q = app.genFor(unit.id, profile, item.stage, item);
        const quiz = app.problemDiagram(q, false), solved = app.workedDiagram(q);
        assert.equal(solved?.type, 'svg', q.prompt);
        assert.deepEqual(app.problemDiagram({ ...q, answer: '未公開', explanation: '' }, false), quiz);
        assert.deepEqual(app.unitReviewVisual(JSON.parse(JSON.stringify(q))), solved);
        for (const svg of [quiz, solved].filter(Boolean)) {
          assert.ok(svg.props['aria-label'], q.prompt);
          assert.doesNotMatch(JSON.stringify(svg), /NaN|undefined|Infinity/);
        }
        if (q.skill === 'photo-evidence') {
          const scenes = marked(quiz, 'data-source-scene');
          const pair = q.prompt.includes('みこし');
          assert.equal(scenes.length, pair ? 2 : 1);
          photos.add(scenes[0]);
          assert.match(quiz.props['aria-label'], /説明をもとにした絵/);
          assert.deepEqual(marked(quiz, 'data-bridge'), pair ? ['wood', 'stone'] : q.prompt.includes('木の橋') ? ['wood'] : []);
          assert.deepEqual(marked(solved, 'data-source-scene'), scenes);
          assert.deepEqual(marked(quiz, 'data-evidence-focus'), scenes.map(() => false));
          assert.deepEqual(marked(solved, 'data-evidence-focus'), scenes.map(() => true));
          const initial = app.learningActivity(q, 0);
          assert.deepEqual(initial.visual, quiz);
          const focus = app.learningActivity(q, initial.actions[0].step);
          assert.deepEqual(marked(focus.visual, 'data-evidence-focus'), scenes.map(() => true));
          assert.equal(focus.actions[0].step, 0);
          assert.notDeepEqual(focus.visual, solved);
          assert.equal(app.socialSourceActivity(q, 2), null);
        } else {
          maps++;
          if (q.prompt.includes('北海道のすぐ南')) {
            north++;
            assert.equal(q.answer, '青森県');
            assert.deepEqual(new Set(q.choices), new Set(['青森県', '秋田県', '岩手県', '宮城県']));
            assert.ok(quiz && !JSON.stringify(quiz).includes('青森県'));
            assert.match(solved.props['aria-label'], /津軽海峡.*青森県/);
            const labels = nodes(solved).filter(n => n.type === 'text');
            const y = name => labels.find(n => n.children[0] === name).props.y;
            assert.ok(y('北海道') < y('津軽海峡') && y('津軽海峡') < y('青森県'));
          } else if (q.skill === 'prefecture-map') {
            assert.equal(quiz, null, q.prompt);
          } else if (q.skill === 'island-areas') {
            assert.equal(nodes(quiz).filter(n => n.type === 'path').length, 4);
            assert.match(solved.props['aria-label'], new RegExp(q.answer));
          }
        }
      }
    }
    assert.deepEqual([...photos].sort(), ['crossing', 'dance', 'festival-bridges', 'flood', 'streetcar']);
    assert.equal(north, 1);
    assert.equal(maps, 14);
  } catch (error) {
    violated(check, error.message, error.stack);
  } finally {
    Math.random = original;
  }
}
