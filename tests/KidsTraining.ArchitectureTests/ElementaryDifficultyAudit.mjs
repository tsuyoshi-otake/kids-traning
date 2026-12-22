import assert from 'node:assert/strict';

// The answer, alternatives and the work needed to get there all matter.
// Exercise the same staged questions as the unit picker, including later applications.
export function auditElementaryDifficulty(Component, observe, violated) {
  const app = new Component();
  app.props ||= {};
  app.state.settings = { ...app.defaultSettings(), preferSchoolGrade: true };
  function check(name, run) {
    const title = 'elementary difficulty: ' + name;
    observe(title);
    try { run(); } catch (error) { violated(title, error.message, error.stack); }
  }
  const profiles = [1,2,3].map(grade => app.ensureLearningProfile({ grade, name:'テスト', mastery:{} }));
  function draw(grade, topic, stage, count = 180) {
    const id = 'math.g' + grade + '.' + topic;
    return Array.from({length:count}, () => app.genFor(id, profiles[grade-1], stage));
  }
  const random = Math.random;
  let seed = 150;
  try {
    Math.random = () => ((seed = (Math.imul(1664525,seed) + 1013904223) >>> 0) / 4294967296);
    check('number lines and alternatives stay in the current place-value range', () => {
      const limits = [[10,10,20,120,120],[999,999,1000,9999,10000],[99999,99999,99999,99999,100000000]];
      limits.forEach((stages, index) => stages.forEach((limit, i) => {
        for (const q of draw(index+1,'kazu',i+1)) {
          assert.equal(new Set(q.choices).size, 4, q.prompt);
          assert.ok(q.choices.includes(q.answer), q.prompt);
          for (const v of [q.prompt, ...q.choices].join(' ').match(/\d+/g) || []) {
            assert.ok(Number(v) <= limit, q.prompt + ' / ' + v + ' > ' + limit);
          }
          if (q.prompt.includes('いちばん 大きい')) {
            assert.equal(Number(q.answer), Math.max(...q.choices.map(Number)));
            if (index === 1 && i === 1) assert.ok(q.choices.every(v => Number(v) >= 100));
          }
        }
      }));
    });
    check('grade 1 groups can be counted and grade 2 starts with direct coin questions', () => {
      for (const stage of [1,2,3,4,5]) {
        const limit = stage === 1 ? 10 : 20;
        for (const q of draw(1,'groups',stage)) {
          assert.ok(q.groupCount*q.groupSize <= limit, q.prompt);
          assert.ok(q.choices.every(v => Number(v) <= limit), q.prompt);
        }
      }
      const kinds = stage => new Set(draw(2,'money',stage).map(q => q.moneyPlan.kind));
      assert.deepEqual(kinds(1), new Set(['total','exchange']));
      assert.ok(kinds(2).has('missing'));
    });
    check('plane shapes and simple shaded parts precede folds and boxes', () => {
      const shapes = stage => new Set(draw(2,'shape',stage).map(q => q.figureKind));
      assert.deepEqual(shapes(1), new Set(['triangle','quadrilateral','rectangle','square']));
      assert.ok(shapes(2).has('rightAngle'));
      assert.ok(shapes(3).has('box'));
      for (const q of draw(2,'frac',1)) {
        assert.ok([2,4].includes(q.fd) && q.fn === 1);
        assert.equal(q.answer,'1/'+q.fd);
      }
    });
    check('read a ruler from zero before subtracting marks or exchanging units', () => {
      const first = draw(2,'measure',1);
      const lengths = new Set();
      for (const q of first) {
        if (q.subtype === 'ruler-span') {
          assert.equal(q.visual.start,0);
          assert.equal(q.answer,q.visual.end+'cm');
          lengths.add(q.visual.end);
        } else {
          assert.match(q.prompt,/たんいは？$|^1cm は 何mm？$|^1L は 何dL？$/);
        }
        assert.doesNotMatch(q.choices.join(' '),/kg|\bg\b/);
      }
      assert.equal(lengths.size,7);
      const second = draw(2,'measure',2);
      assert.ok(second.some(q => q.subtype === 'ruler-span' && q.visual.start>0));
      for (const q of second) {
        assert.ok(!q.subtype || q.subtype === 'ruler-span', q.prompt);
        if (q.visual) assert.ok(q.visual.end <= 10, q.prompt);
        assert.doesNotMatch(q.prompt,/mL/);
      }
      let regrouped = false, cut = false;
      for (const stage of [3,4]) {
        const items = draw(2,'measure',stage,400);
        for (const type of ['length-to-meter','length-story','cmmm-add','cmmm-sub']) {
          assert.ok(items.some(q => q.subtype === type), type);
        }
        for (const q of items) {
          if (q.subtype === 'length-story' && q.visual.whole) cut = true;
          if (!['cmmm-add','cmmm-sub'].includes(q.subtype)) continue;
          const [a,b] = q.prompt.split(/ [+-] /).map(v => Number(v.match(/(\d+)mm/)?.[1] || 0));
          if (q.subtype === 'cmmm-add' ? a+b>=10 : a<b) regrouped = true;
        }
        assert.equal(regrouped, stage === 4);
        assert.equal(cut, stage === 4);
      }
      assert.ok(!draw(3,'measure',1).some(q => q.subtype === 'mass-net'));
      assert.ok(draw(3,'measure',2).some(q => q.subtype === 'mass-net'));
    });
    check('multi-step scales and reverse averages have peers after the introductory stage', () => {
      const pool = (id,stage) => app.curriculumBankPool(app.curriculumUnit(id),stage);
      const maps = 'social.g4.local-inquiry', means = 'math.g5.rate-statistics';
      const multi = q => /公園を通って|川ぞいは何m短い|家から学校まで実際/.test(q.prompt);
      assert.ok(!pool(maps,1).some(multi));
      assert.equal(pool(maps,3).filter(multi).length,3);
      assert.ok(pool(means,1).every(q => q.skill === 'mean-value'));
      const reverse = pool(means,3).filter(q => q.skill === 'mean-to-total');
      assert.ok(reverse.length >= 2);
      assert.equal(reverse.find(q => q.prompt.includes('3日目'))?.answer,(6*3-4-6)+'km');
    });
  } finally {
    Math.random = random;
  }
}
