import assert from 'node:assert/strict';

// Every addition or subtraction a learner does to reach the answer, read from the
// question and its explanation. "7 + 5 + 4" is 7 + 5 first and then 12 + 4.
function calculations(q) {
  const text = [String(q.prompt).replace('□', q.answer), q.explanation].join('。').normalize('NFKC')
    .replace(/\s*([+=−-])\s*/g, '$1').replace(/([+−-])[^\d\s。、]+\s*(?=\d)/g, '$1');
  return (text.match(/\d+(?:[+−-]\d+)+/g) || []).flatMap(line => {
    const [first, ...rest] = line.match(/[+−-]?\d+/g);
    let total = Number(first);
    return rest.map(term => {
      const add = term[0] === '+', n = Number(term.slice(1)), before = total;
      total += add ? n : -n;
      return { text: before + term, small: Math.min(add ? before : total, n), large: Math.max(add ? before : total, n) };
    });
  });
}
// Grade 1 adds one-digit numbers, tens up to 100, and a one-digit number to a larger
// one without carrying. A subtraction is in range when the addition that undoes it is.
const gradeOneSum = ({ small, large }) => large <= 10 || (small % 10 === 0 && large % 10 === 0 && small + large <= 100) ||
  (small < 10 && large < 100 && large % 10 + small < 10);
const threeNumbers = /\d+\s*[+＋−-]\s*\d+\s*[+＋−-]\s*\d+/;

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
    check('every grade 1 calculation can be done with grade 1 sums', () => {
      const seen = new Set();
      for (const unit of app.curriculumCatalog().filter(u => u.grade === 1 && u.id.startsWith('math.'))) {
        for (const stage of app.unitStages(unit)) for (const q of draw(1,unit.topicId,stage,400)) {
          for (const step of calculations(q)) {
            assert.ok(gradeOneSum(step), unit.id + ' level ' + stage + ': ' + q.prompt + ' needs ' + step.text);
            seen.add(unit.topicId + (q.subtype === 'chart-total' ? '-total' : ''));
          }
        }
      }
      for (const topic of ['add','sub','story','chart-total']) assert.ok(seen.has(topic), 'no calculation read from ' + topic);
    });
    check('grade 3 divides to one digit, or place by place, without long division', () => {
      const seen = new Set();
      for (const stage of [1,2,3,4,5]) for (const q of draw(3,'div',stage,400)) {
        assert.equal(app.writtenArithmeticPlan(q), null, q.prompt);
        if (q.op !== 'div') continue;
        const byPlace = [...String(q.n)].every(digit => Number(digit) % q.d === 0);
        assert.ok(q.n < q.d * 10 || byPlace, 'level ' + stage + ': ' + q.prompt);
        const example = app.introLessonExample(app.curriculumUnit('math.g3.div'), q);
        assert.ok(![example.prompt, example.flow].join('|').includes(q.prompt), q.prompt + ' is worked out in its own example');
        if (q.subtype === 'div-tens') assert.match(app.stallHint(q,1), /10の まとまり/, q.prompt);
        if (stage === 5) seen.add(q.n % q.d ? 'remainder' : byPlace && q.n >= q.d * 10 ? 'place by place' : 'one digit');
      }
      assert.deepEqual(seen, new Set(['remainder','place by place']));
    });
    // Two-digit sums and the subtractions that undo them, and three-digit numbers
    // whose hundreds stay as they are. The rest is grade 3.
    const gradeTwoColumn = (add, a, b) => {
      const part = a % 100;
      if (a >= 100 && b < 100 && (add ? part + b < 100 : part >= b)) return add ? 'three-digit plus' : 'three-digit minus';
      if (add) return a < 100 && b < 100 ? a + b < 100 ? 'two-digit plus' : 'sum over 100' : '';
      return a < 100 ? 'two-digit minus' : b < 100 && a - b < 100 ? a === 100 ? '100 minus' : 'undo a sum over 100' : '';
    };
    check('grade 2 written sums stay below a carry into or out of the hundreds', () => {
      const seen = new Set();
      for (const stage of [4,5]) for (const q of draw(2,'hissan',stage,1500)) {
        assert.ok(app.writtenArithmeticPlan(q), q.prompt + ' has no written board');
        const add = q.op === '＋', numbers = [q.a,q.b,q.c].filter(Number.isInteger);
        const total = add ? numbers.reduce((sum,n) => sum + n) : q.a - q.b;
        const kind = numbers.length === 3 ? numbers.every(n => n < 100) && 'three numbers' : gradeTwoColumn(add, q.a, q.b);
        assert.equal(q.answer, String(total), q.prompt);
        assert.ok(kind, 'level ' + stage + ': ' + q.prompt);
        assert.equal(add, stage === 4, 'level ' + stage + ': ' + q.prompt);
        seen.add(kind);
      }
      assert.deepEqual([...seen].sort(), ['100 minus','sum over 100','three numbers','three-digit minus','three-digit plus','undo a sum over 100']);
      const later = draw(3,'hissan',1,400);
      for (const op of ['＋','−']) assert.ok(later.some(q => q.op === op && q.a >= 100 && q.b >= 100), 'grade 3 starts with ' + op);
    });
    check('the grade 2 written-sum drills stay inside grade 2', () => {
      const count = id => {
        const kinds = {}, asked = new Set();
        for (const q of app.drillBank(id)) {
          const [, a, op, b] = /^(\d+) ([＋−]) (\d+)$/.exec(q.text), add = op === '＋', left = Number(a), right = Number(b);
          const kind = gradeTwoColumn(add, left, right);
          assert.ok(kind, id + ' question ' + q.no + ': ' + q.text);
          assert.equal(Number(q.ans), add ? left + right : left - right, q.text);
          assert.ok(!asked.has(q.text), id + ' repeats ' + q.text);
          asked.add(q.text);
          kinds[kind] = (kinds[kind] || 0) + 1;
        }
        assert.equal(asked.size, 100, id);
        return kinds;
      };
      assert.deepEqual(count('h2n'), { 'two-digit plus': 25, 'two-digit minus': 25, 'three-digit plus': 25, 'three-digit minus': 25 });
      assert.deepEqual(count('h2'), { 'two-digit plus': 20, 'two-digit minus': 20, 'sum over 100': 15, 'three-digit plus': 15,
        'three-digit minus': 18, 'undo a sum over 100': 8, '100 minus': 4 });
    });
    check('three numbers are a kind of their own, with an example of three numbers', () => {
      for (const [grade, topic] of [[1,'add'],[1,'sub'],[2,'add'],[2,'sub'],[2,'hissan'],[3,'add'],[3,'sub']]) {
        const unit = app.curriculumUnit('math.g' + grade + '.' + topic), kinds = [new Set(), new Set()];
        for (const stage of [1,2,3,4,5]) for (const q of draw(grade,topic,stage)) {
          const three = /^\d+ [+-] \d+ [+-] \d+$/.test(q.prompt), kind = app.lessonKind(q);
          if (!three && !/^\d+ [+-] \d+$/.test(q.prompt) || kinds[Number(three)].has(kind)) continue;
          kinds[Number(three)].add(kind);
          const example = app.introLessonExample(unit, q);
          assert.equal(threeNumbers.test(example.prompt), three, unit.id + ': ' + q.prompt + ' is explained with ' + example.prompt);
          // The written sums show each step on their own board.
          if (three && topic !== 'hissan') {
            assert.equal(example.flow.split('|').length, 2, unit.id + ' shows both steps of ' + example.prompt);
            assert.match(app.foundationCard(q,'concept')[1], threeNumbers, unit.id + ' asks for the first step');
          }
          if (grade === 1) for (const step of calculations({ prompt: example.prompt, answer: '', explanation: example.flow })) {
            assert.ok(gradeOneSum(step), example.prompt + ' needs ' + step.text);
          }
        }
        assert.ok(kinds[0].size && kinds[1].size, unit.id);
        assert.deepEqual([...kinds[1]].filter(kind => kinds[0].has(kind)), [], unit.id);
      }
    });
    check('vertical angles wait for grade 8', () => {
      const grades = app.curriculumCatalog().flatMap(u => (u.questions || []).filter(q => /対頂角/.test(q.prompt)).map(() => u.grade));
      assert.deepEqual(grades, [8,8]);
    });
  } finally {
    Math.random = random;
  }
}
