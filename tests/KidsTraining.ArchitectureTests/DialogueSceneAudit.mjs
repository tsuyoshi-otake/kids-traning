import assert from 'node:assert/strict';

export function auditDialogueScene(Component, observe, violated) {
  const name = 'Japanese dialogue: speaker cues and changes in feeling';
  observe(name);
  try {
    const app = new Component();
    app.props ||= {};
    app.state.settings = { ...app.defaultSettings(), preferSchoolGrade: true };
    let primary = 0, middle = 0, transitions = 0;
    const checkFeelings = (q, expected) => {
      const quiz = app.problemDiagram(q, false), worked = app.workedDiagram(q);
      const band = svg => svg.children.find(node => node.props?.['data-feelings']);
      assert.equal(band(quiz), undefined, q.prompt);
      const labels = band(worked).children.filter(n => n.type === 'text').map(n => n.children[0]);
      assert.deepEqual(labels, expected, q.prompt);
      assert.ok(worked.props['aria-label'].includes(expected.join(' → ')));
    };
    const primaryStories = app.readingPassages().filter(row => row.scene.feelings);
    assert.ok(primaryStories.length >= 8);
    for (const row of primaryStories) {
      const q = { grade: row.g, topic: 'dokkai', prompt: row.t + '\nもんだい： ' + row.q };
      checkFeelings(q, row.scene.feelings);
    }
    const sota = primaryStories.find(row => row.q.includes('そうたの 気もちは'));
    assert.deepEqual(sota.scene.feelings, ['どきどき', 'あんしん']);
    for (const unit of app.curriculumCatalog()) {
      if (unit.subjectId !== 'japanese' || unit.grade < 4) continue;
      for (const item of unit.questions) {
        const q = { ...item, topic: unit.topicId, grade: unit.grade };
        if (app.readingSceneFor(q)?.feelings) {
          checkFeelings(q, app.readingSceneFor(q).feelings);
          transitions++;
        }
        const quiz = app.problemDiagram(q, false);
        if (!quiz?.props['data-dialogue']) continue;
        const cards = quiz.children.filter(n => n.props['data-speaker']);
        const speakers = cards.map(n => n.props['data-speaker']);
        assert.equal(new Set(speakers).size, 2, q.prompt);
        assert.deepEqual(quiz, app.problemDiagram({ ...q, answer: '別のこたえ' }, false));
        const quotes = Array.from(q.prompt.matchAll(/「([^」]+)」/g), m => m[1]);
        assert.equal(quotes.length, 2);
        speakers.forEach((speaker, i) => {
          assert.ok(quiz.props['aria-label'].includes(speaker + '「' + quotes[i] + '」'));
          const lines = cards[i].children.filter(n => n.type === 'text').map(n => n.children[0]);
          assert.ok(lines.every(line => line.length > 0 && line.length <= 11));
          assert.equal(lines.join(''), quotes[i]);
        });
        const worked = app.workedDiagram(q);
        assert.equal(worked.props['aria-label'].split(' → ').length, 3);
        if (q.grade > 6) {
          middle++;
          continue;
        }
        primary++;
        const model = app.learningActivity(q, 0);
        assert.ok(model.actions.some(a => a.label === 'かぎかっこの中'));
        for (const speaker of speakers) {
          const action = model.actions.find(a => a.label === speaker);
          const focused = app.learningActivity(q, action.step);
          assert.deepEqual(focused.actions.filter(a => a.selected).map(a => a.label), [speaker]);
          assert.notDeepEqual(focused.visual, model.visual);
        }
        if (q.prompt.includes('昼は暑いから')) {
          assert.doesNotMatch(JSON.stringify(quiz), /暑さと道の混み方/);
          assert.match(worked.props['aria-label'], /昼は暑い → 朝に走る.*朝は道が混む → 夕方に走る/);
          assert.equal(app.dialogueSceneDiagram({ ...q, prompt: q.prompt + '別の問い' }, false), null);
        }
      }
    }
    assert.ok(primary >= 12 && middle >= 11 && transitions >= 7, JSON.stringify({ primary, middle, transitions }));
  } catch (error) {
    violated(name, error.message, error.stack);
  }
}
