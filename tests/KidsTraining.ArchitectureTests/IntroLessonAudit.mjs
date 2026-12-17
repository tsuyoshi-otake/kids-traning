import assert from 'node:assert/strict';

// Use a fresh component. The caller's generator, profile, timers and storage
// must be unchanged by a non-scoring lesson preview.
export function auditIntroLesson(runtime) {
  const app = new runtime.constructor();
  app.props ||= {};
  const profile = app.ensureLearningProfile({ name: 'テスト', grade: 1, mastery: {}, xp: 0, stars: 0 });
  app.setState({ profiles: [profile], profileIdx: 0, settings: app.defaultSettings(), muted: true });
  const grades = new Set();
  function withoutRuby(node) {
    if (typeof node === 'string') return node;
    if (Array.isArray(node)) return node.map(withoutRuby).join('');
    return node?.type === 'ruby' ? '' : (node?.children ?? []).map(withoutRuby).join('');
  }
  function checkReadings(sample, grade = 1) {
    for (const text of [sample.prompt, sample.why, sample.result, ...sample.flow.split('|')]) {
      const rendered = app.gradeText(grade, text);
      if (grade < 10) assert.doesNotMatch(withoutRuby(rendered), /[一-龯々]/, text);
      else assert.ok(rendered && !JSON.stringify(rendered).includes('undefined'), text);
    }
  }
  function show(unit, role = 'mixed', unitPractice = null, item = undefined) {
    const q = app.genFor(unit.id, profile, item?.stage ?? app.unitStages(unit)[0], item);
    const session = { attempt: 1, idx: 0, questions: [q], rolePlan: [role, 'target', 'exit'], activeTargetTopic: unit.id,
      targetAsked: 0, targetIndependent: 0, supportTopics: {}, questionCounts: {}, unitPractice };
    app.registerSessionQuestion(profile, session, q, app.questionIdentity(q), role);
    app.setState({ ...app.freshQ(), screen: 'quiz', session });
    return q;
  }

  for (const unit of app.curriculumCatalog()) {
    const q = show(unit);
    grades.add(unit.grade);
    const snapshot = JSON.stringify([profile, app.state.session]);
    const view = app.introLessonView();
    const sample = app.introLessonExample(unit, q);
    assert.ok(view.open && view.prompt && view.flow.length && view.why && view.result, unit.id);
    assert.notEqual(sample.prompt, q.prompt, unit.id);
    checkReadings(sample, unit.grade);
    if (unit.generatorKey === 'curriculum-bank') {
      const model = unit.questions.find(item => item.prompt === sample.prompt && item.explanation === sample.why);
      if (model) {
        assert.notEqual(String(model.answer), String(q.answer), unit.id);
        if (model.figure || model.diagram) assert.ok(view.diagram, unit.id);
      } else assert.equal(sample.exampleSkill, app.practiceSkill(q), unit.id);
      // A stage can mix e.g. decimal multiplication and division. A different
      // answer alone cannot establish that the lesson teaches the right method.
      for (const item of unit.questions) {
        const actual = app.genFor(unit.id, profile, item.stage, item);
        const other = app.introLessonExample(unit, actual);
        assert.notEqual(other.prompt, actual.prompt, unit.id);
        checkReadings(other, unit.grade);
        assert.notEqual(other.result, 'この れいの こたえは「' + actual.answer + '」。', unit.id);
        const lesson = unit.questions.find(x => x.prompt === other.prompt && x.explanation === other.why);
        const skill = app.practiceSkill(actual);
        assert.ok(skill && other.why && other.result && other.flow, item.prompt);
        if (lesson) {
          assert.notEqual(lesson.answer, actual.answer, item.prompt);
          assert.equal(lesson.stage, actual.difficulty, item.prompt);
          assert.equal(app.practiceSkill(app.genFor(unit.id, profile, lesson.stage, lesson)), skill, item.prompt);
        } else assert.equal(other.exampleSkill, skill, item.prompt);
      }
    }
    view.onStart();
    assert.equal(app.introLessonOpen(), false);
    app.introLessonView().onReview();
    assert.equal(app.introLessonOpen(), true);
    assert.equal(JSON.stringify([profile, app.state.session]), snapshot, unit.id);
    const checkpoint = JSON.parse(JSON.stringify(app.checkpointState()));
    app.setState({ session: checkpoint.session });
    assert.equal(app.introLessonOpen(), false, unit.id + ' restored within a session');
  }
  assert.deepEqual([...grades].sort((a,b) => a-b), [1,2,3,4,5,6,7,8,9,10,11,12]);
  const square = app.introLessonExample(app.curriculumUnit('math.g2.shape'), { answer: '長方形' });
  assert.equal(square.diagram.children.filter(child => child.props['data-equal-side'] !== undefined).length, 4);
  const math = (grade, topic, prompt, details = {}) => {
    const unit = app.curriculumUnit('math.g' + grade + '.' + topic);
    const example = app.introLessonExample(unit, { grade, topic, prompt, ...details });
    checkReadings(example);
    assert.notEqual(example.prompt, prompt);
    const shown = [example.prompt, example.flow, example.why, example.result].join(' ');
    assert.doesNotMatch(shown, /undefined|NaN/);
    if (grade === 1) assert.doesNotMatch(shown, /÷|\d × \d|cm|mm|dL/);
    return { ...example, shown };
  };
  // Several stages mix exercises with superficially similar wording that
  // require a different operation or a different quantity as the answer.
  assert.match(math(1, 'story', 'わたしも いれて', { subtype: 'story-in-line' }).flow, /2 ＋ 1 ＋ 3/);
  assert.match(math(2, 'story', 'まえから 2ばんめ', { subtype: 'story-in-line' }).flow, /− 1/);
  assert.match(math(2, 'story', 'つかうと のこり', { subtype: 'story-reverse' }).result, /＋/);
  assert.match(math(3, 'story', '1人ずつ 分けると').shown, /÷/);
  assert.match(math(3, 'story', 'ふねの かず', { subtype: 'story-remainder-round-up' }).result, /もう 1そう/);
  assert.match(math(3, 'div', '7 ÷ 2', { n: 7, d: 2, answer: '3 あまり 1' }).result, /あまり.*ちいさい/);
  assert.match(math(3, 'div', '1人に 3こずつ。もとめるのは？').result, /なんにん/);
  assert.match(math(3, 'div', '2人で わけます。もとめるのは？').result, /なんこずつ/);
  assert.match(math(2, 'mul', '7 × 2', { a: 7, b: 2, answer: '14' }).result, /7 × 3 ＝ 21/);
  assert.match(math(1, 'groups', '2こずつの まとまり').flow, /＋/);
  assert.match(math(2, 'order', '13 − (4 + 3)').flow, /6 ＋ 4.*− 10/);
  assert.match(math(2, 'order', '3 + 6 □ 2 + 7').why, /ひだりも みぎも/);
  assert.match(math(2, 'frac', '8この 1\/4', { subtype: 'frac-quantity' }).why, /おなじ かずずつ/);
  const sum = math(3, 'frac', '1/7 + 2/7', { diagram: { kind: 'sum' } });
  assert.ok(sum.diagram);
  assert.match(sum.result, /3\/5/);
  assert.match(math(3, 'frac', '0.9 − 0.3').flow, /6 − 2 ＝ 4/);
  assert.match(math(1, 'measure', 'いちばん たくさん はいる', { subtype: 'compare-volume' }).why, /おなじ コップ/);
  assert.match(math(2, 'measure', '4cmから 8cm', { subtype: 'ruler-span' }).result, /おわりから はじめ/);
  assert.match(math(2, 'measure', '45mm は 何cm何mm？').flow, /1cm ＝ 10mm/);
  assert.match(math(2, 'measure', '3dL は 何mL？').flow, /1dL ＝ 100mL/);
  assert.match(math(3, 'measure', '1kmの みち', { subtype: 'distance-left' }).flow, /1km ＝ 1000m/);
  assert.match(math(3, 'measure', 'かごと みかん', { subtype: 'mass-net' }).why, /おもさを ひこう/);
  const corners = math(2, 'shape', 'かど', { figureKind: 'rightTriangle' }).diagram;
  assert.equal(corners.children.filter(child => child.props['data-right-angle'] !== undefined).length, 1);
  assert.match(math(3, 'shape', '半径 6cm の 円の 直径は？', { figureKind: 'circle' }).result, /ちょっけいは 6cm/);
  assert.match(math(3, 'shape', 'はこの へん', { figureKind: 'edges' }).result, /てんせん/);

  const unit = app.curriculumUnit('math.g1.add');
  for (const role of ['review', 'exit', 'check']) {
    show(unit, role);
    assert.equal(app.introLessonView().available, false, role);
    assert.equal(app.introLessonOpen(), false, role);
  }
  show(unit, 'mixed', { id: unit.id });
  assert.equal(app.introLessonOpen(), false);
  assert.equal(app.introLessonView().available, true);
  show(unit, 'target');
  assert.equal(app.renderVals().isQuiz, false);
  assert.equal(app.renderVals().introLesson.open, true);
  app.introLessonView().onStart();
  assert.equal(app.renderVals().isQuiz, true);
  profile.unitStats[unit.id].attempts = 1;
  show(unit, 'target');
  assert.equal(app.introLessonOpen(), false);
  assert.equal(app.introLessonView().available, true);
  app.setState({ input: '3' });
  app.introLessonView().onReview();
  const calls = [];
  app.drillSpeak = (text, done, english) => { calls.push({ text, done, english }); return true; };
  app.stopDrillSpeech = () => {};
  app.introLessonView().onListen();
  assert.equal(calls.length, 0, 'muted lessons stay silent');
  app.setState({ muted: false });
  try {
    app.introLessonView().onListen();
    app.introLessonView().onListen();
    assert.equal(calls.length, 2);
    assert.ok(!calls[0].english && calls[0].text);
    calls[0].done(false);
    assert.equal(app.state.lessonVoiceStatus, 'playing', 'old completion ignored');
    calls[1].done(false);
    assert.ok(app.introLessonView().notice);
    app.introLessonView().onListen();
    app.introLessonView().onStart();
    calls[2].done(true);
    assert.equal(app._lessonVoice, null);
    assert.equal(app.state.input, '3', 'manual replay leaves partial input untouched');
    show(app.curriculumUnit('english.g3.eigo'));
    app.introLessonView().onListen();
    for (let i = 3; i < calls.length && i < 12; i++) calls[i].done(true);
    assert.ok(calls.some(part => part.english && part.text.includes('apples')));
    assert.equal(app._lessonVoice, null);

    // High-school examples mix the English utterance with a Japanese explanation.
    // Exercise the real splitter and completion chain without a device speech engine.
    for (const course of app.curriculumCatalog().filter(u => u.grade >= 10 && u.subjectId === 'english')) {
      for (const item of course.questions) {
        const q = show(course, 'mixed', null, item);
        assert.equal(q.prompt, item.prompt);
        app.setIntroLesson(q, true);
        calls.length = 0;
        app.introLessonView().onListen();
        for (let i = 0; i < calls.length && i < 64; i++) calls[i].done(true);
        assert.ok(calls.some(part => part.english && /[A-Za-z]/.test(part.text)), item.prompt);
        assert.ok(calls.some(part => !part.english && /[一-龯ぁ-んァ-ン]/.test(part.text)), item.prompt);
        assert.ok(calls.every(part => !part.english || !/[一-龯ぁ-んァ-ン]/.test(part.text)), item.prompt);
        assert.equal(app._lessonVoice, null, item.prompt);
      }
    }
  } finally {
    app.stopLessonVoice();
  }
}
