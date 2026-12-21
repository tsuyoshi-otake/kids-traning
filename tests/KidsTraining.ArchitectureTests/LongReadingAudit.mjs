import assert from 'node:assert/strict';

function nodes(root, predicate) {
  const matches = [];
  function visit(n) {
    if (Array.isArray(n)) return n.forEach(visit);
    if (!n?.type) return;
    if (predicate(n)) matches.push(n);
    n.children.forEach(visit);
  }
  visit(root);
  return matches;
}

export function auditLongReading(Component, observe, violated, corpus) {
  const descriptor = Object.getOwnPropertyDescriptor(globalThis, 'localStorage');
  const storage = new Map();
  Object.defineProperty(globalThis, 'localStorage', { configurable: true, value: {
    getItem: key => storage.get(key) ?? null, setItem: (key, value) => storage.set(key, String(value)),
    removeItem: key => storage.delete(key),
  } });
  const app = new Component();
  app.props ??= {};
  app.state.settings = { ...app.defaultSettings(), preferSchoolGrade: true, schoolGrade: 2 };
  const profile = app.ensureLearningProfile({ grade: 2, name: 'よみとり', stars: 9, xp: 60, mastery: {} });
  const picker = () => app.renderVals().unitPicker;
  const books = () => nodes(picker().readings, n => n.type === 'button');
  const run = (name, test) => {
    try { test(); observe(name); }
    catch (error) { violated(name, error.message, error.stack); }
  };
  try {
    const texts = new Set();
    for (let grade = 1; grade <= 12; grade++) {
      run('three linked reading sets and independent progress in grade ' + grade, () => {
        storage.clear();
        app.setState({ profiles: [profile], profileIdx: 0, screen: 'start', muted: true,
          session: null, unitSummary: null, unitChoice: null });
        const id = app.readingUnitId(grade), unit = app.curriculumUnit(id);
        // Check every authored pair. A text-only fallback can still have a valid aria-label.
        if (grade >= 4) {
          const illustrated = unit.questions.filter(q => q.reading?.scene);
          assert.ok(illustrated.length >= 15);
          for (const row of illustrated) for (const worked of [false, true]) {
            const panel = app.problemDiagram({ ...row, grade }, worked);
            const frames = nodes(panel, n => n.props['data-clue']);
            assert.equal(frames.length, 2);
            for (const frame of frames)
              assert.ok(frame.children.some(n => n.type === 'svg' && n.children.length), row.prompt);
          }
        }
        app.openUnitPicker(grade, 'japanese');
        assert.deepEqual(books().map(n => n.props['data-book-level']), [3, 4, 5]);
        const stale = books()[0].props.onClick;
        app.openUnitPicker(grade, 'math');
        stale();
        assert.equal(app.state.screen, 'unit-picker');
        assert.equal(picker().readings, null);
        const titles = new Set();
        for (const stage of [3, 4, 5]) {
          app.openUnitPicker(grade, 'japanese', stage === 3 ? undefined : id);
          const button = books().find(n => n.props['data-book-level'] === stage);
          assert.ok(button);
          button.props.onClick();
          assert.equal(app.state.screen, 'quiz');
          const set = app.state.session.questions;
          assert.equal(set.length, 3);
          assert.equal(new Set(set.map(q => q.reading.focus)).size, 3);
          assert.equal(new Set(set.map(q => q.prompt)).size, 3);
          const text = set[0].prompt.slice(0, set[0].prompt.lastIndexOf('\n'));
          assert.equal(text.split('\n\n').filter(p => p.trim()).length, stage);
          assert.ok(!texts.has(text));
          texts.add(text);
          const title = set[0].longReading.title;
          titles.add(title);
          corpus.record({ prompt: title }, { grade, unit: id, stage, kind: 'book-title' });
          for (const [i, q] of set.entries()) {
            assert.equal(app.cur(), q);
            assert.equal(q.difficulty, stage);
            assert.equal(q.unitId, id);
            assert.equal(q.longReading.number, i + 1);
            assert.equal(q.longReading.title, title);
            assert.equal(q.prompt.slice(0, q.prompt.lastIndexOf('\n')), text);
            assert.ok(q.prompt.endsWith('？') && q.explanation.length >= 12);
            assert.equal(new Set(q.choices.map(x => x.trim())).size, 4);
            assert.ok(q.choices.includes(q.answer));
            const { first, second, link, mood, scene } = q.longReading;
            assert.ok(first && second && first !== second && first.length <= 12 && second.length <= 12 && link.length <= 18);
            const hints = [1, 2].map(miss => app.choiceRetryHint(q, '', miss));
            assert.ok(hints[0] && hints[1].includes(first) && hints[1].includes(second));
            corpus.record({ ...q, retryHints: [...hints, first, second, link] }, { grade, unit: id, stage, kind: 'book' });
            assert.equal(nodes(app.promptRich(q), n => n.props.className === 'kt-reading-paragraph').length, stage);
            assert.equal(nodes(app.questionRich(q, 'prompt', q.prompt), n => n.type === 'details')[0].props.open, false);
            assert.ok(app.learningActivity(q, stage).actions.some(a => a.selected && a.step === stage));
            const quiz = app.problemDiagram(q, false), solved = app.workedDiagram(q);
            assert.equal(quiz.props['data-scene'], scene);
            assert.equal(quiz.props['data-mood'], 'neutral');
            assert.equal(solved.props['data-mood'], mood);
            assert.ok(solved.props['aria-label'].includes(link));
            assert.equal(nodes(quiz, n => n.props['data-clue']).length, 2);
            if (grade === 2 && scene === 'route') {
              const art = nodes(quiz, n => n.props['data-picture']).map(n => n.props['data-picture']);
              if (i === 1) assert.ok(art.includes('stroller') && art.includes('stone-steps'));
              if (i === 0) {
                assert.ok(art.includes('cherry-tree'));
                assert.doesNotMatch(JSON.stringify(quiz), /五分|八分/);
                assert.match(solved.props['aria-label'], /八分.*五分/);
              }
            }
            const redacted = { ...q, answer: '', explanation: '', longReading: { ...q.longReading, link: '', mood: '' } };
            assert.deepEqual(app.problemDiagram(redacted, false), quiz);
            assert.equal(app.checkpointState(), null);
            app.finishScoredQuestion(q, i === 1 ? 1 : 0, {});
            assert.equal(app.state.screen, 'feedback');
            app.finishScoredQuestion(q, 0, {});
            app.next();
          }
          assert.equal(app.state.screen, 'unit-finish');
          assert.equal(app.state.unitSummary.book, title);
          assert.equal(app.state.unitSummary.missed.length, 1);
          picker().onRetry();
          assert.equal(app.state.session.questions.length, 1);
          assert.equal(app.cur().prompt, set[1].prompt);
          app.finishScoredQuestion(app.cur(), 0, {});
          app.next();
          picker().onRestart();
          assert.deepEqual(app.state.session.questions.map(q => q.prompt), set.map(q => q.prompt));
          app.quitQuiz();
          assert.equal(app.state.screen, 'unit-picker');
          const record = app.unitReviewPage(profile).profile.units.find(row => row.id === id);
          assert.equal(record.attempts, (stage - 2) * 4);
          assert.equal(record.independent, (stage - 2) * 3);
          assert.equal(record.readingHistory.at(-1).focus, set[1].reading.focus);
          assert.equal(nodes(picker().readings, n => n.type === 'b' && n.children[0] === 'おすすめ').length, 1);
          assert.ok(!JSON.stringify([...storage.values()]).includes(text));
          assert.ok(app.unitPracticeSet(unit, stage).every(q => !q.longReading));
        }
        assert.equal(titles.size, 3);
        assert.deepEqual([profile.grade, profile.stars, profile.xp], [2, 9, 60]);
        const old = books()[0].props.onClick;
        app.state.settings.topics[unit.topicId] = false;
        try {
          old();
          assert.equal(app.state.screen, 'unit-picker');
          assert.equal(picker().readings, null);
        } finally { app.state.settings.topics[unit.topicId] = true; }
      });
    }
    run('grade 2 scenes show routes, physical actions and the worked sequence', () => {
      for (const [prefix, before, after] of [
        ['学校から 家に 帰る とちゅう', 'minaMap', 'minaRoute'],
        ['「海の 音を 聞いて', 'shellToEar', 'seaSound'],
        ['あきは 小さい 子に', 'ropeLesson', 'ropeCheer'],
        ['りさが 水を くんで', 'canToGarden', 'leakCan'],
        ['こうは 林で', 'acornsFound', 'chosenNut'],
      ]) {
        const row = app.primaryExtendedReading().find(b => b.g === 2 && b.t.startsWith(prefix));
        const q = { grade: 2, topic: 'dokkai', passageGrade: 2, prompt: row.t + '　もんだい： ' + row.q, answer: row.a };
        const pictures = svg => nodes(svg, n => n.props['data-picture']).map(n => n.props['data-picture']);
        const quiz = pictures(app.problemDiagram(q, false));
        assert.ok(quiz.includes(before) && !quiz.includes(after), prefix);
        assert.ok(pictures(app.workedDiagram(q)).includes(after), prefix);
      }
    });
  } finally {
    if (descriptor) Object.defineProperty(globalThis, 'localStorage', descriptor);
    else delete globalThis.localStorage;
  }
}
