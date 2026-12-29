import assert from 'node:assert/strict';

// Issues #161 and #162. A child who knows nothing about the subject can still avoid choices that say
// "only" or "always" and then take the longest one. That habit must stay close to chance (25%).
const ABSOLUTE = /だけ|必ず|かならず|すべて|全部|ぜんぶ|全員|いつも|毎回|まったく|決して/;
const TOPIC_LIMIT = 45, SCHOOL_LIMIT = 36, ENOUGH = 20;
// The smallest number of questions each school must contribute, so that an empty scan cannot pass.
const REVIEWED = { 小: 900, 中: 700, 高: 850 };
const schoolOf = grade => grade <= 6 ? '小' : grade <= 9 ? '中' : '高';
const length = text => [...text].length;

export function guessWithoutKnowledge(answer, choices) {
  const calm = choices.filter(choice => !ABSOLUTE.test(choice)), pool = calm.length ? calm : choices;
  const longest = Math.max(...pool.map(length)), picks = pool.filter(choice => length(choice) === longest);
  return picks.includes(answer) ? 1 / picks.length : 0;
}

export function auditChoiceCues(app) {
  const rows = [];
  const add = (unit, prompt, answer, choices) => {
    // The length of a number or a single word says little about whether it is right.
    if (Math.max(...choices.map(length)) >= 6) rows.push({ topic: unit.topicId, grade: unit.grade, prompt, answer, choices });
  };
  for (const unit of app.curriculumCatalog()) {
    if (unit.grade >= 4) {
      for (const q of unit.questions) add(unit, q.prompt, String(q.answer), [q.answer, ...q.distractors].map(String));
    } else if (unit.grade === 3 && ['shakai', 'rika', 'sougou'].includes(unit.topicId)) {
      const profile = app.ensureLearningProfile({ name: 'テスト', grade: 3, mastery: {}, xp: 0, stars: 0 }), seen = new Set();
      for (const stage of app.unitStages(unit.id)) for (let i = 0; i < 80; i++) {
        const q = app.genFor(unit.id, profile, stage);
        if (q.mode !== 'choices' || seen.has(q.prompt)) continue;
        seen.add(q.prompt);
        add(unit, q.prompt, String(q.answer), q.choices.map(String));
      }
    }
  }
  const rate = list => 100 * list.reduce((sum, q) => sum + guessWithoutKnowledge(q.answer, q.choices), 0) / list.length;
  const high = [];
  for (const [name, list] of Map.groupBy(rows, q => (q.grade === 3 ? '小3' : schoolOf(q.grade)) + ' ' + q.topic)) {
    if (list.length >= ENOUGH && rate(list) > TOPIC_LIMIT) high.push(name + ' ' + rate(list).toFixed(0) + '%');
  }
  const schools = Map.groupBy(rows, q => schoolOf(q.grade));
  for (const [school, least] of Object.entries(REVIEWED)) {
    const list = schools.get(school) ?? [];
    assert.ok(list.length > least, 'choice wording reviewed: ' + school + ' ' + list.length);
    if (rate(list) > SCHOOL_LIMIT) high.push(school + ' ' + rate(list).toFixed(1) + '%');
  }
  assert.deepEqual(high, [], 'answers can be guessed from their wording');
}
