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
  // Where the kanji itself is asked, the exercise shows it without a reading too.
  const asksKanji = kind => /^(kanji-|type-kanji)/.test(kind);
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
    assert.ok(view.open && view.prompt && view.why && view.result && view.hasBoard === (view.hasFlow || view.hasDiagram), unit.id);
    assert.ok(sample.prompt !== q.prompt || sample.diagram, unit.id);
    assert.equal(app.introLessonExample(unit, q), sample, unit.id + ' keeps one example per question');
    if (!asksKanji(sample.kind)) checkReadings(sample, unit.grade);
    if (unit.generatorKey === 'curriculum-bank') {
      const model = unit.questions.find(item => item.prompt === sample.prompt && item.explanation === sample.why);
      if (model) {
        assert.notEqual(String(model.answer), String(q.answer), unit.id);
        if (model.figure || model.diagram) assert.ok(view.diagram, unit.id);
      }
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
        assert.equal(other.kind, skill, item.prompt);
        if (lesson) {
          assert.notEqual(lesson.answer, actual.answer, item.prompt);
          assert.equal(lesson.stage, actual.difficulty, item.prompt);
          assert.equal(app.practiceSkill(app.genFor(unit.id, profile, lesson.stage, lesson)), skill, item.prompt);
        }
      }
    } else {
      // The example teaches the kind of question that follows, on every level.
      const seen = new Map();
      for (const stage of app.unitStages(unit)) for (let i = 0; i < 80; i++) {
        const actual = app.genFor(unit.id, profile, stage), kind = app.lessonKind(actual), where = [unit.id, stage, kind].join(' ');
        assert.ok(kind, where + ' ' + actual.prompt);
        seen.set(kind, (seen.get(kind) || 0) + 1);
        if (seen.get(kind) > 6) continue;
        const other = app.introLessonExample(unit, actual);
        assert.equal(other.kind, kind, where + ' ' + actual.prompt);
        assert.ok(other.why && other.result && (other.flow || other.diagram || other.prompt), where);
        assert.ok(other.prompt !== actual.prompt || other.diagram, where + ' repeats the question');
        assert.notEqual(other.result, 'この れいの こたえは「' + actual.answer + '」。', where);
        assert.doesNotMatch([other.prompt, other.flow, other.why, other.result].join(' '), /undefined|NaN/, where);
        if (!asksKanji(kind)) checkReadings(other, unit.grade);
      }
      assert.ok(seen.size <= 25, unit.id + ' has more kinds than a saved record keeps');
    }
    // A rare kind must not depend on lucky draws for its example.
    if (unit.topicId === 'eigo') for (const stage of app.unitStages(unit)) {
      const tried = new Map();
      for (let i = 0; i < 500; i++) {
        const actual = app.genFor(unit.id, profile, stage), kind = app.lessonKind(actual), count = (tried.get(kind) || 0) + 1;
        tried.set(kind, count);
        if (count <= 12) assert.equal(app.introLessonExample(unit, actual).kind, kind, [unit.id, stage, kind, actual.prompt, 'has no example'].join(' '));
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
  // One example covers the three particles, so it never teaches another one than the question asks.
  const bun = app.curriculumUnit('japanese.g1.bun');
  for (const answer of ['は', 'を', 'へ']) {
    const q = { topic: 'bun', subtype: 'particle-blank', answer, prompt: '' }, card = app.introLessonExample(bun, q);
    assert.equal(app.lessonKind(q), 'particle');
    assert.ok(card.flow.includes('→ ' + answer) && card.why.includes('「' + answer + '」'), answer);
  }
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
  // A long example is scrolled to its button. The question still starts at its first line.
  const page = globalThis.window, scrolls = [];
  globalThis.window = { scrollTo: (...to) => scrolls.push(to) };
  try { app.introLessonView().onStart(); } finally {
    if (page === undefined) delete globalThis.window; else globalThis.window = page;
  }
  assert.deepEqual(scrolls, [[0, 0]]);
  assert.equal(app.renderVals().isQuiz, true);
  auditLessonTiming(app, profile);
  profile.unitStats[unit.id].attempts = 1;
  profile.unitStats[unit.id].lessons = Object.fromEntries(['plain', 'regroup'].map(kind => [app.questionFingerprint('add|' + kind), 0]));
  let known;
  do known = show(unit, 'target'); while (!['plain', 'regroup'].includes(app.lessonKind(known)));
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
    const english = app.curriculumUnit('english.g3.eigo');
    for (const stage of app.unitStages(english)) for (let k = 0; k < 20; k++) {
      const q = app.genFor(english.id, profile, stage), session = app.state.session;
      app.setState({ session: { ...session, idx: 0, questions: [Object.assign(q, { sessionRole: 'target' })] } });
      app.setIntroLesson(q, true);
      calls.length = 0;
      app.introLessonView().onListen();
      for (let i = 0; i < calls.length && i < 64; i++) calls[i].done(true);
      assert.ok(calls.some(part => part.english && /[A-Za-z]/.test(part.text)), q.prompt);
      assert.ok(calls.every(part => !part.english || !/[一-龯ぁ-んァ-ン]/.test(part.text)), q.prompt);
      assert.equal(app._lessonVoice, null, q.prompt);
    }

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

// When the example opens by itself: before a kind that was not explained yet, and
// again after two misses in a row. Everything else starts with the question.
function auditLessonTiming(app, profile) {
  const unit = app.curriculumUnit('math.g2.kazu'), stat = profile.unitStats[unit.id];
  const session = { attempt: 1, idx: 0, questions: [], rolePlan: ['target'], activeTargetTopic: unit.id, targetAsked: 0,
    targetIndependent: 0, supportTopics: {}, questionCounts: {}, unitPractice: null };
  const make = kind => { for (let i = 0; i < 4000; i++) for (const stage of app.unitStages(unit)) { const q = app.genFor(unit.id, profile, stage); if (app.lessonKind(q) === kind) return q; } throw new Error('no ' + kind); };
  const ask = (kind, role = 'target') => {
    const q = make(kind);
    app.registerSessionQuestion(profile, session, q, app.questionIdentity(q), role);
    session.questions.push(q); session.idx = session.questions.length - 1;
    app.setState({ ...app.freshQ(), screen: 'quiz', session });
    return app.introLessonOpen();
  };
  const answer = outcome => app.recordEvidence(profile, session.questions.at(-1), outcome, 0, {});
  const other = () => { stat.lessons = { ...stat.lessons, [app.lessonCode(make('compare'))]: 0 }; assert.equal(ask('compare'), false); };
  Object.assign(stat, app.blankUnitStat(), { attempts: 3 });
  delete stat.lessons;

  assert.equal(ask('sequence', 'review'), false, 'a review does not introduce a kind');
  assert.equal(ask('sequence'), true, 'a kind that is new');
  assert.equal(ask('place-value'), false, 'never two examples in a row');
  answer('revealed');
  assert.equal(ask('place-value'), true, 'a skipped kind is explained after a miss');
  other();
  assert.equal(ask('sequence'), false, 'explained once');
  answer('revealed');
  assert.equal(ask('sequence'), false, 'one miss');
  answer('assisted');
  assert.equal(ask('sequence', 'review'), true, 'two misses in a row, in a review too');
  assert.equal(app.introLessonView().open, true);
  app.introLessonView().onStart();
  assert.equal(app.introLessonOpen(), false);
  assert.equal(app.introLessonView().available, false, 'a review keeps no example button');
  other();
  assert.equal(ask('sequence'), false, 'the repeated example is not repeated again');
  answer('revealed');
  ask('sequence');
  answer('independent');
  ask('sequence');
  answer('revealed');
  assert.equal(ask('sequence'), false, 'a success in between starts the count again');
  ask('type-digit-place');
  other();
  Object.assign(stat, { attempts: 9 });
  delete stat.lessons;
  assert.equal(ask('place-value'), true);
  other();
  answer('independent');
  for (const role of ['exit', 'check']) assert.equal(ask('sequence', role), false, role);
  const saved = JSON.parse(JSON.stringify(stat));
  for (const done of ['retentionStartedAt', 'masteredAt']) {
    stat[done] = Date.now(); delete stat.lessons;
    for (const role of ['target', 'mixed', 'review']) assert.equal(ask('sequence', role), false, done + ' ' + role);
    stat[done] = null;
  }
  session.unitPractice = { id: unit.id };
  assert.equal(ask('sequence'), false, 'unit practice');
  session.unitPractice = null;

  // Saved progress keeps the record. A damaged one is dropped without touching the rest.
  assert.deepEqual(app.normalizeUnitStat(saved).lessons, saved.lessons);
  assert.ok(Object.keys(saved.lessons).length >= 2);
  assert.deepEqual(app.normalizeUnitStat({ ...saved, lessons: { ab12: 0, cd34: 1, ef56: 2, 'x y': 0, ij90: 3, gh78: '0', a: 0 } }).lessons, { ab12: 0, cd34: 1, ef56: 2 });
  assert.deepEqual(app.normalizeUnitStat({ ...saved, lessons: 'broken' }).lessons, {});
  assert.equal('lessons' in app.normalizeUnitStat({ attempts: 1 }), false);
  const many = Object.fromEntries(Array.from({ length: 90 }, (_, i) => ['k' + i + 'z', 0]));
  assert.equal(Object.keys(app.normalizeUnitStat({ lessons: many }).lessons).length, 32);
  Object.assign(stat, app.blankUnitStat());
  delete stat.lessons;
}
