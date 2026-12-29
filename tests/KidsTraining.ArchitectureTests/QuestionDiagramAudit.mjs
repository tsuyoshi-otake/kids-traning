import assert from 'node:assert/strict';
import { auditHistoryScenes } from './HistorySceneAudit.mjs';

// #142. These skills require a diagram in every variant. Other skills mix
// visual exercises and verbal questions about the same concept.
const required = new Set([
  'ruler-span', 'length-to-meter', 'length-compare-mm', 'length-story', 'capacity-fill', 'dl-cups',
  'left-right', 'number-line', 'number-line-big', 'times-of', 'story-in-line', 'elapsed-minutes', 'elapsed-cross-hour', 'elapsed-hours',
  'story-join', 'story-shortage', 'story-compare', 'story-inverse-compare', 'story-change-money', 'story-two-changes',
  'story-reverse-changes', 'minutes-after', 'minutes-before', 'hour-shift', 'hour-minute-convert', 'minute-second-convert', 'time-units',
  'line-chart-scale', 'line-chart-direction', 'line-chart-change', 'pie-chart-angle', 'band-chart-part',
  'square-area-expression', 'map-direction', 'route-order', 'map-distances', 'straight-angle', 'vertical-angles',
  'cube-edges', 'base-area-times-height', 'sector-area', 'slope-from-points', 'triangle-angle-sum',
  'isosceles-base-angles', 'isosceles-exterior-angle', 'congruent-sides', 'congruence-included-angle',
  'parallelogram-adjacent-angles', 'quadratic-rectangle', 'pythagorean-hypotenuse', 'pythagorean-leg',
  'similar-side-length', 'similar-area-ratio', 'similar-volume-ratio', 'inscribed-angle',
  'sine-lengths', 'tangent-lengths', 'slope-height', 'area-included-angle', 'cosine-rule-acute', 'cosine-rule-obtuse',
  'angle-bisector', 'circumradius', 'sine-rule', 'coordinate-distance', 'internal-coordinate', 'chord-from-center',
  'sine-area', 'washer-volume', 'reflection-angle', 'mirror-image', 'earthquake-location', 'series-circuit',
  'parallel-circuit', 'read-timetable', 'data-range', 'radian-arc', 'quadratic-maximum-model',
  'space-vector-length', 'area-polynomial-curves', 'integral-absolute-value', 'disk-volume',
  'counter', 'match-keigo-actors', 'modifier-target', 'subject-predicate', 'kanbun-order',
  'map-distribution', 'land-use-changes', 'change-in-counts', 'population-comparison', 'longitude-difference',
  'ocean-directions', 'latitude-longitude', 'crop-yields', 'exchange-rates', 'product-delivery',
  'weight-parts', 'weight-shape', 'force-distance', 'sunlight-temperature', 'butterfly-growth',
  'evaporation-comparison', 'pendulum-time', 'pendulum-conditions', 'germination-rate', 'germination-conditions',
  'light-path', 'spring-extension', 'sound-amplitude', 'seismic-waves', 'initial-tremor-duration', 'ohm-law', 'isobar-spacing',
  'motion-speed-forward', 'motion-speed-inverse', 'kinetic-energy-forward', 'kinetic-energy-inverse',
  'boyle-law-forward', 'boyle-law-inverse', 'dry-lapse-rate-forward', 'dry-lapse-rate-inverse',
  'stellar-parallax-forward', 'stellar-parallax-inverse', 'trophic-transfer-inverse'
]);
const explanationOnly = new Set(['order-by-cause', 'order-by-reference',
  'water-supply', 'separation-of-powers', 'insect-anatomy', 'water-state', 'blood-circulation', 'digestive-tract', 'closed-circuit']);
const sceneSkills = new Set(['event-cause', 'trace-events', 'pronoun-reference', 'infer-feelings', 'feeling-reason',
  'event-motivation', 'contrast-actions', 'repeated-expression', 'classical-scene', 'gesture-inference']);
const labels = svg => svg.children.filter(n => n.type === 'text').map(n => n.children[0]);
const props = (svg, type) => svg.children.filter(n => n.type === type).map(n => n.props);

function verifyReadingScenes(app, fixed, feelings) {
  const passages = app.readingPassages();
  assert.equal(new Set(passages.map(r => r.t)).size, passages.length);
  assert.ok(passages.length >= 197);
  assert.equal(feelings.size, 6);
  assert.ok(fixed.size >= 124);
  const walk = (node, visit) => {
    if (!node?.type) return;
    visit(node);
    for (const child of node.children) walk(child, visit);
  };
  const inspect = (svg, q) => {
    assert.equal(svg?.props['data-diagram'], 'reading-scene', q.prompt);
    assert.equal(svg.props.role, 'img');
    const frames = props(svg, 'svg');
    assert.ok(frames.length > 0 && frames.length <= 4);
    assert.equal(frames.length, labels(svg).length);
    const pictures = [];
    walk(svg, node => {
      const id = node.props['data-picture'];
      if (id) {
        assert.ok(node.children.length, 'Missing art ' + id + ' in ' + q.prompt);
        pictures.push(id);
      }
    });
    for (const label of labels(svg)) assert.ok(label && svg.props['aria-label'].includes(label));
    return { pictures, places: frames.map(f => f['data-setting']), captions: labels(svg) };
  };
  // A random draw is not evidence that every passage has been exercised.
  for (const row of passages) {
    const q = { grade: row.g, passageGrade: row.g, topic: 'dokkai', prompt: row.t + '\nもんだい： ' + row.q, answer: row.a };
    const quiz = app.problemDiagram(q, false), review = app.workedDiagram(q);
    const before = inspect(quiz, q), after = inspect(review, q);
    assert.notDeepEqual(before, after, q.prompt);
    assert.deepEqual(app.problemDiagram({ ...q, answer: '', prompt: row.t + '　もんだい： ' + row.q }, false), quiz);
    assert.equal(app.problemDiagram({ ...q, prompt: row.t + '\nもんだい： べつの しつもん' }, false), null);
    if (row.q === 'ねこは どこに いますか？') {
      assert.deepEqual(before.pictures, ['napCat', 'dog']);
      assert.doesNotMatch(JSON.stringify(quiz), /にわ|yard/);
      assert.deepEqual(after.places, ['yard']);
    }
    if (row.q === 'ぼうしの いろは？') {
      assert.doesNotMatch(JSON.stringify(quiz), /あか|赤い|redHat/);
      assert.ok(after.pictures.includes('friend.redHat'));
    }
    if (row.t.startsWith('みほは たね')) {
      assert.ok(!before.pictures.includes('leaves'));
      assert.deepEqual(after.captions, ['たね', 'め', 'はが 二まい']);
      assert.ok(review.props['aria-label'].includes('→'));
    }
    if (row.t.startsWith('けんは 一人で')) {
      assert.ok(!before.pictures.includes('carry'));
      assert.ok(after.pictures.includes('carry'));
    }
    if (row.t.startsWith('「ぼくは うたうよ」')) {
      assert.ok(!before.pictures.includes('friend.dance'));
      assert.ok(after.pictures.includes('friend.dance'));
      assert.doesNotMatch(review.props['aria-label'], /→/);
    }
  }
  for (const q of [...fixed.values(), ...feelings.values()]) {
    const before = inspect(app.problemDiagram(q, false), q);
    const after = inspect(app.workedDiagram(q), q);
    if (q.prompt.includes('美咲は発表')) {
      assert.ok(!before.pictures.includes('child.nod'));
      assert.deepEqual(after.pictures, ['friend.shake', 'paper', 'child.nod', 'friend.paper', 'paper']);
    }
    if (q.subtype === 'feeling-reason') {
      assert.ok(!before.captions.includes(q.answer));
      assert.ok(after.captions.includes(q.answer));
    }
  }
  return { passages: passages.length, feelings: feelings.size, fixed: fixed.size };
}

function verifyMultiplication(app) {
  const facts = new Set();
  const questions = app.drillBank('g2');
  assert.equal(questions.length, 100);
  for (const item of questions) {
    const [a, b] = item.text.split(' × ').map(Number);
    const q = { topic: 'mul', mode: 'num', op: 'mul', a, b, prompt: item.text, answer: String(a * b),
      multiplicationFactKey: a + 'x' + b, memoryAssessment: true };
    facts.add(q.multiplicationFactKey);
    const quiz = app.problemDiagram(q, false), worked = app.workedDiagram(q);
    assert.equal(props(quiz, 'circle').filter(p => p['data-plate']).length, b);
    const fruit = props(quiz, 'g').map(p => p['data-fruit']);
    assert.deepEqual(fruit, Array.from({length:a*b}, (_, i) => Math.floor(i/a) + 1));
    assert.ok(!JSON.stringify(quiz).includes('＝'));
    assert.ok(labels(worked).includes(a + ' × ' + b + ' ＝ ' + item.ans));
    if (b > 1) assert.ok(labels(worked).includes(Array(b).fill(a).join('＋') + ' ＝ ' + item.ans));
    assert.equal(app.drillDotModel({ id: 'g2' }, item), null);
    assert.deepEqual(app.drillDotModel({ id: 'g2', hint: item.hint }, item).diagram, quiz);
    assert.deepEqual(app.drillDotModel({ id: 'g2', revealed: true }, item).diagram, worked);
  }
  assert.equal(facts.size, 81);
  return facts.size;
}

function verifySubjectDiagram(q, quiz, worked) {
  if (q.subtype === 'counter') {
    assert.equal(props(quiz, 'rect').length, Number(q.readingTarget[0]));
    assert.ok(!JSON.stringify(quiz).includes(q.answer));
    assert.ok(labels(worked).some(t => t.endsWith(q.answer)));
  }
  if (q.skill === 'modifier-target' || /しゅご（|じゅつご（|くわしく して いる/.test(q.prompt)) {
    assert.ok(labels(quiz).at(-1).endsWith('？'));
    assert.ok(labels(worked).at(-1).endsWith(q.answer));
    const before = props(quiz, 'rect');
    const marked = props(worked, 'rect').flatMap((n, i) => n.fill !== before[i].fill ? [labels(worked)[i]] : []);
    assert.equal(marked.length, 1, q.prompt);
    assert.ok(marked[0].startsWith(q.answer), q.prompt);
  }
  if (q.skill === 'germination-rate') {
    const groups = [...q.prompt.matchAll(/(\d+)個中(\d+)個/g)];
    const seeds = props(quiz, 'circle');
    const rows = [...new Set(seeds.map(s => s.cy))];
    assert.equal(rows.length, 2);
    for (const [i, [, total, sprouted]] of groups.entries()) {
      const row = seeds.filter(s => s.cy === rows[i]);
      assert.equal(row.length, +total);
      assert.equal(row.filter(s => s.fill === s.stroke).length, +sprouted);
    }
  }
  if (q.skill === 'longitude-difference') {
    const longitude = [...q.prompt.matchAll(/(東経|西経|経度)(\d+)度/g)].map(m => (m[1] === '西経' ? -1 : 1) * m[2]);
    assert.ok(labels(quiz).includes('？'));
    assert.ok(labels(worked).includes(Math.abs(longitude[0] - longitude[1]) + '°'));
  }
}

function verifyRuler(q, quiz, worked) {
  const [, from, to] = q.prompt.match(/ものさしの (\d+)cmから (\d+)cmまで/);
  const n = to - from;
  assert.equal(q.answer, n + 'cm');
  const ticks = quiz.children.filter(node => node.type === 'text' && Number.isInteger(node.children[0]));
  const x = i => ticks[i].props.x;
  const dx = x(1) - x(0);
  assert.ok(dx > 0);
  ticks.forEach((node, i) => {
    assert.equal(node.children[0], i);
    assert.ok(Math.abs(x(i) - x(0) - i * dx) < 1e-6);
  });
  // Both the endpoint dots and the number highlights must align with the ticks.
  assert.deepEqual(props(quiz, 'circle').map(n => n.cx), [x(+from), x(+to), x(+from), x(+to)]);
  const span = props(quiz, 'rect').find(n => n.x === x(+from));
  assert.ok(Math.abs(span.width - n * dx) < 1e-6);
  assert.ok(labels(quiz).includes('？cm'));
  assert.ok(!labels(quiz).includes(q.answer));
  assert.ok(!quiz.props['aria-label'].includes('ずつ'));
  assert.ok(labels(worked).includes(q.answer));
  const counted = worked.children.filter(t => t.type === 'text' && t.props.y < span.y + span.height && t.props.y > span.y);
  assert.equal(counted.length, n);
  counted.forEach((t, i) => {
    assert.equal(t.children[0], i + 1);
    assert.ok(Math.abs(t.props.x - x(0) - (+from + i + .5) * dx) < 1e-6);
  });
}

function verifyGeometry(q, quiz, worked) {
  if (q.topic === 'clock' && q.visual?.delta) {
    const { h, m, delta } = q.visual;
    const time = h * 60 + m + delta;
    assert.equal(q.answer, Math.floor(time / 60) + '時' + time % 60 + '分');
    assert.equal(props(quiz, 'g').length, 1);
    assert.equal(props(worked, 'g').length, 2);
    assert.ok(!labels(quiz).includes(q.answer));
    assert.ok(labels(worked).includes(q.answer));
    assert.equal(props(quiz, 'line')[1].x1 > 180, delta > 0);
  }
  if (q.topic === 'clock' && q.visual?.total) {
    const bars = props(quiz, 'rect').filter((_, i) => i % 2);
    const minutesOrSeconds = bars.reduce((n, bar) => n + bar.width / 282 * 60, 0);
    assert.ok(Math.abs(minutesOrSeconds - q.visual.total) < 1e-6);
  }
  if (q.subtype === 'story-compare' || q.subtype === 'story-inverse-compare') {
    const [a, b, diff] = props(quiz, 'rect');
    assert.ok(Math.abs(b.width / a.width * q.visual.base - Number(q.answer)) < 1e-6);
    assert.ok(Math.abs(Math.abs(a.width - b.width) - diff.width) < 1e-6);
  }
  if (q.subtype === 'story-change-money') {
    const [a, b, change] = props(quiz, 'rect');
    const total = a.width + b.width + change.width;
    assert.ok(Math.abs(change.width / total * q.visual.total - Number(q.answer)) < 1e-6);
  }
  if (q.skill === 'straight-angle') {
    const [base, ray] = props(quiz, 'line');
    const degrees = Math.atan2(ray.y1 - ray.y2, ray.x2 - ray.x1) * 180 / Math.PI;
    assert.equal(base.y1, base.y2);
    assert.ok(Math.abs(degrees + Number(q.answer) - 180) < 1e-6, q.prompt);
  }
  if (q.skill === 'reflection-angle' && q.prompt.includes('反射角')) {
    const [, incoming, reflected] = props(worked, 'line');
    assert.equal(incoming.y1, reflected.y2);
    assert.equal(incoming.x2 - incoming.x1, reflected.x2 - reflected.x1);
    assert.equal(props(quiz, 'line').length, 2);
  }
  if (q.subtype === 'number-line' || q.subtype === 'number-line-big') {
    assert.ok(labels(quiz).includes('□'));
    assert.ok(!labels(quiz).map(String).includes(q.answer));
    assert.ok(labels(worked).includes(q.answer));
  }
  if (q.subtype === 'capacity-fill') {
    const [tank, water] = props(quiz, 'rect');
    const [, full, inside] = q.prompt.match(/(\d+)L.*水が (\d+)dL/);
    assert.ok(Math.abs(water.height / tank.height - inside / (10 * full)) < 1e-6);
  }
}

export function auditQuestionDiagrams(app) {
  // Reproduce the same questions on both exports, without changing the main audit's sequence.
  const random = Math.random;
  let seed = 42;
  Math.random = () => ((seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0) / 4294967296);
  const seen = new Set(), rulerPairs = new Set(), subjects = new Set(), samples = new Set();
  const fixedScenes = new Map(), feelingScenes = new Map(), social = new Map();
  let fixed = 0, generated = 0, fixedWithDrawing = 0, generatedWithDrawing = 0, fixedExplanationOnly = 0;
  const capacity = new Map([['1L は 何dL？', '1dL'], ['1L は 何mL？', '100mL'], ['1dL は 何mL？', '10mL']]);
  try {
    app.state.settings = { ...app.defaultSettings(), preferSchoolGrade: true };
    const catalog = app.curriculumCatalog();
    for (const unit of catalog) {
      const profile = app.ensureLearningProfile({ grade: unit.grade, name: '点検', stars: 0, xp: 0, mastery: {} });
      app.setState({ profiles: [profile], profileIdx: 0, screen: 'start' });
      subjects.add(unit.subjectId);
      const check = (q, item) => {
        if (q.topic === 'shakai') social.set(q.prompt, q);
        if (item) {
          assert.equal(q.prompt, item.prompt, unit.id);
          fixed++;
        } else generated++;
        const kind = q.subtype || q.skill || (q.topic === 'clock' && !q.isClock ? app.practiceSkill(q) : undefined);
        const measure = q.topic === 'measure' && q.grade >= 2 && !q.prompt.includes('たんいは');
        const needs = required.has(kind) || measure || /^絵の 中で/.test(q.prompt) || q.memoryAssessment ||
          /しゅご（|じゅつご（|くわしく して いる ことば|は なんの なかま？/.test(q.prompt) ||
          /^(北が上の地図|地図で学校から北へ|地図を見ると、三方|てこの左は|棒グラフで100と110|同じ物体に一直線上)/.test(q.prompt) ||
          (kind === 'design-dimensions' && q.prompt.includes('cm')) || q.prompt.startsWith('家から駅まで道が');
        const quiz = app.problemDiagram(q, false);
        if (needs) assert.ok(quiz, unit.id + ' ' + q.prompt);
        if (unit.subjectId === 'japanese' && (q.passageGrade || sceneSkills.has(kind)))
          assert.equal(quiz?.props['data-diagram'], 'reading-scene', q.prompt);
        if (quiz?.props['data-diagram'] === 'reading-scene') {
          if (item) fixedScenes.set(q.prompt, q);
          if (kind === 'feeling-reason') feelingScenes.set(q.prompt, q);
        }
        if (explanationOnly.has(kind) ||
            (kind === 'read-location' && q.topic === 'eigo')) {
          assert.equal(quiz, null);
          assert.equal(app.workedDiagram(q)?.type, 'svg', q.prompt);
        }
        if (!quiz && item && app.workedDiagram(q)?.props?.['data-diagram'] === kind && kind) fixedExplanationOnly++;
        if (!quiz || q.diagram || q.figureKind) return;
        const worked = app.workedDiagram(q);
        if (item) fixedWithDrawing++;
        else generatedWithDrawing++;
        seen.add(kind);
        assert.equal(quiz.type, 'svg', q.prompt);
        assert.equal(worked?.type, 'svg', q.prompt);
        if (kind === 'ruler-span') {
          verifyRuler(q, quiz, worked);
          rulerPairs.add(q.prompt);
          if (q.prompt.includes('4cmから 11cm')) {
            assert.deepEqual(app.problemDiagram({ ...q, visual: undefined }, false), quiz);
            assert.equal(app.practiceSkill(q), 'type-ruler-span');
          }
        }
        const tick = capacity.get(q.prompt);
        if (tick) {
          const [cup, water, level] = props(quiz, 'rect');
          assert.equal(level.height * 10, cup.height);
          assert.equal(water.height, cup.height);
          assert.equal(props(quiz, 'line').length, 9);
          assert.ok(labels(quiz).includes(tick));
          assert.ok(!JSON.stringify(quiz).includes(q.answer));
          assert.ok(labels(worked).some(s => s.endsWith('＝ ' + q.answer)));
          capacity.delete(q.prompt);
        }
        verifyGeometry(q, quiz, worked);
        verifySubjectDiagram(q, quiz, worked);
        const key = [unit.id, kind, q.prompt.replace(/\d+/g, '#')].join('|');
        if (!item && samples.has(key)) return;
        samples.add(key);
        if (measure) {
          const example = app.introLessonExample(unit, q);
          assert.notEqual(example.prompt, q.prompt);
          assert.equal(example.diagram?.type, 'svg', q.prompt);
        }
        for (const svg of [quiz, worked]) {
          assert.equal(svg.props.role, 'img');
          assert.ok(svg.props['aria-label'], q.prompt);
          assert.doesNotMatch(JSON.stringify(svg), /undefined|NaN|Infinity|cmcm|dLdL/, q.prompt);
        }
        const restored = JSON.parse(JSON.stringify(q));
        // Changing the answer must not change the problem image or its accessible name.
        assert.deepEqual(app.problemDiagram({ ...restored, answer: '非公開' }, false), quiz, q.prompt);
        app.setState({ screen: 'quiz', session: { questions: [restored], idx: 0, rolePlan: ['target', 'exit'],
          activeTargetTopic: unit.id, targetAsked: 1, targetIndependent: 1, supportTopics: {} } });
        const view = app.renderVals();
        assert.ok(view.isShapeViz && (view.modeChoices || view.modeNumeric), q.prompt);
        assert.deepEqual(view.shapeDiagram, quiz);
        assert.equal(view.fbDiagram, null);
        app.setState({ screen: 'feedback', lastResult: { q: restored, correct: false } });
        assert.deepEqual(app.renderVals().fbDiagram, worked);
        assert.deepEqual(app.unitReviewVisual(restored), worked);
      };
      for (const item of unit.questions || []) check(app.genFor(unit.id, profile, item.stage, item), item);
      if (!unit.questions?.length) {
        for (let stage = 1; stage <= 5; stage++)
          for (let i = 0; i < 300; i++) check(app.genFor(unit.id, profile, stage));
      }
    }
    assert.deepEqual([...required].filter(k => !seen.has(k)), []);
    assert.equal(capacity.size, 0);
    // A seeded draw can miss a pair. Exercise the entire 5 × 7 input space,
    // including a checkpoint saved before ruler endpoints were stored.
    for (let start = 0; start <= 5; start++) for (let n = 3; n <= 9; n++) {
      const end = start + n, prompt = 'ものさしの ' + start + 'cmから ' + end + 'cmまで、長さは 何cm？';
      const q = { topic: 'measure', subtype: 'ruler-span', prompt, answer: n + 'cm', visual: { start, end } };
      const quiz = app.problemDiagram(q, false);
      assert.deepEqual(app.problemDiagram({ ...q, visual: undefined }, false), quiz);
      verifyRuler(q, quiz, app.workedDiagram(q));
      rulerPairs.add(prompt);
    }
    assert.equal(rulerPairs.size, 42);
    const multiplicationFacts = verifyMultiplication(app);
    const readingScenes = verifyReadingScenes(app, fixedScenes, feelingScenes);
    const historyScenes = auditHistoryScenes(app, social);
    console.log('Question diagram audit', { units: catalog.length, subjects: subjects.size, fixed, generated,
      fixedWithDrawing, fixedExplanationOnly, generatedWithDrawing, rulerPairs: rulerPairs.size, multiplicationFacts, readingScenes, historyScenes });
  } finally {
    Math.random = random;
  }
}
