import assert from 'node:assert/strict';

// Use the actual generated and fixed questions. An orphaned art entry after a
// wording edit must fail, even if every remaining image still looks correct.
export function auditHistoryScenes(app, social) {
  const { questions, panels } = app.historyCatalog();
  const used = new Set(), grades = new Set();
  const scenes = svg => svg.children.filter(n => n.type === 'svg');
  const keys = svg => scenes(svg).map(n => n.props['data-history-scene']);
  const words = svg => svg.children.filter(n => n.type === 'text').map(n => n.children[0]);
  const sample = prefix => {
    const rows = [...social.values()].filter(q => q.prompt.startsWith(prefix));
    assert.equal(rows.length, 1, prefix);
    return rows[0];
  };
  let quizCount = 0;
  for (const [prompt, plan] of questions) {
    const q = social.get(prompt);
    assert.ok(q, 'No social studies question for ' + prompt);
    grades.add(q.grade);
    const quiz = app.problemDiagram(q, false);
    const review = app.workedDiagram(q);
    assert.equal(review?.props['data-diagram'], 'history-scene', prompt);
    assert.deepEqual(keys(review), plan.review, prompt);
    assert.deepEqual(app.unitReviewVisual(JSON.parse(JSON.stringify(q))), review, prompt);
    if (plan.quiz.length) {
      assert.deepEqual(keys(quiz), plan.quiz, prompt);
      assert.doesNotMatch(quiz.props['aria-label'], /答えの場面/);
      quizCount++;
    } else assert.equal(quiz, null, prompt);
    assert.deepEqual(app.problemDiagram({ ...q, answer: '別の答え', explanation: '' }, false), quiz, prompt);
    for (const svg of [quiz, review].filter(Boolean)) {
      assert.equal(svg.props.role, 'img');
      assert.match(svg.props['aria-label'], /^くらしの例。/);
      assert.doesNotMatch(JSON.stringify(svg), /NaN|undefined|Infinity/, prompt);
      for (const frame of scenes(svg)) {
        const id = frame.props['data-history-scene'];
        used.add(id);
        const [building, object, person] = frame.children;
        assert.ok(building.props['data-history-setting'] && building.children.length, id);
        assert.ok(person.props['data-history-dress'] && person.children.length, id);
        assert.ok(object.props['data-history-object'] && object.children.length, id);
        assert.ok(svg.props['aria-label'].includes(panels[id][6]), id);
      }
    }
  }
  assert.deepEqual(used, new Set(Object.keys(panels)));
  assert.ok(questions.size >= 88 && quizCount >= 74);
  assert.deepEqual(grades, new Set([3, 6, 7, 8, 9, 10, 11, 12]));
  const timeline = sample('年表に「江戸時代');
  const quiz = app.problemDiagram(timeline, false), review = app.workedDiagram(timeline);
  assert.deepEqual(keys(quiz), ['edo', 'meiji', 'taisho', 'showa']);
  assert.deepEqual(words(review), ['江戸', '町の店', '着物', '明治', 'れんが街', '洋服',
    '大正', '路面電車', 'はかま', '昭和', '団地', 'テレビ']);
  for (const layer of [0, 1, 2]) {
    const images = scenes(quiz).map(scene => JSON.stringify(scene.children[layer].children));
    assert.equal(new Set(images).size, 4, 'Each period should have different scenery, objects and clothing');
  }
  assert.equal(timeline.answer, '大正時代');
  assert.match(review.props['aria-label'], /答えの場面、大正/);
  const borders = svg => svg.children.filter(n => n.type === 'rect' && n.props.fill === 'none');
  assert.deepEqual(borders(quiz).map(n => n.props.strokeWidth), [1.5, 1.5, 1.5, 1.5]);
  assert.deepEqual(borders(review).map(n => n.props.strokeWidth), [1.5, 1.5, 3, 1.5]);

  for (const [prefix, expected] of [
    ['奈良時代、平安時代、江戸時代', ['nara', 'heian', 'edo']],
    ['室町時代、足利義政', ['study', 'tatami']],
    ['弥生時代に広がった水田', ['jomon', 'irrigation']],
    ['新聞に続き、同じニュース', ['radio', 'showa']]
  ]) {
    const q = sample(prefix);
    assert.equal(app.problemDiagram(q, false), null);
    assert.deepEqual(keys(app.workedDiagram(q)), expected);
  }
  const growth = sample('日本の高度経済成長期に、多くの家庭');
  const diet = sample('縄文時代の人々の食生活');
  assert.doesNotMatch(JSON.stringify(app.problemDiagram(diet, false)), /貝殻|魚の骨|shells/);
  assert.deepEqual(keys(app.workedDiagram(diet)), ['shells', 'yayoi']);
  assert.doesNotMatch(JSON.stringify(app.problemDiagram(growth, false)), /テレビ|洗濯機/);
  assert.deepEqual(keys(app.workedDiagram(growth)), ['showa', 'wash']);
  assert.deepEqual(keys(app.problemDiagram(sample('むかしは 井戸'), false)), ['well', 'tap']);
  assert.deepEqual(keys(app.problemDiagram(sample('年表に「710年'), false)), ['heijo', 'heianKyo']);
  assert.equal(app.problemDiagram({ ...timeline, prompt: '歴史を年代順に整理する資料は？' }, false), null);
  assert.equal(app.problemDiagram({ ...timeline, topic: 'rika' }, false), null);
  return { questions: questions.size, quizCount, panels: used.size };
}
