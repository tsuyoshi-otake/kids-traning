import assert from 'node:assert/strict';

const assessed = ['math', 'japanese', 'english', 'science', 'social', 'technology'];

function verifyReading(app, q) {
  const f = q.figure;
  assert.equal(f.kind, 'table');
  const site = q.prompt.match(/地点([A-D])/)[1];
  const [x, y] = f.table[f.rowLabels.indexOf(site)];
  const readings = {
    'seismic-delay-compare': y - x,
    'seismic-delay-apply': (y - x) * 6,
    'population-balance-compare': x - y,
    'population-balance-apply': 80 + 5 - 3 + x - y,
    'surface-albedo-compare': 100 * y / x,
    'surface-albedo-apply': x - y,
  };
  assert.equal(parseFloat(q.answer), readings[q.skill], q.prompt);
  const view = app.workedDiagram(q);
  assert.equal(view.type, 'figure');
  const content = JSON.stringify(view);
  assert.ok(!content.includes('／'), q.prompt);
  if (q.skill.startsWith('surface-albedo-')) {
    assert.ok(content.includes('ワット毎平方メートル'), q.prompt);
  }
}

// Shared words such as 加速度 and mol occur in problems that require different laws.
const scienceHintTopics = {
  'uniform-acceleration': /時間/,
  'net-force': /合力/,
  'molar-mass': /質量/,
  'molar-concentration': /溶液/,
  'reaction-enthalpy': /熱量/,
  'reaction-rate': /濃度/,
};

function verifyMathChoices(q, first) {
  if (q.skill === 'combine-radicals') assert.match(first, /根号/);
  if (q.skill === 'rationalize-conjugate') {
    assert.match(q.prompt, /aとbがともに整数/);
    const [top, radicand, subtrahend] = q.prompt.match(/\d+/g).map(Number);
    assert.equal(Number(q.answer), top * subtrahend / (radicand - subtrahend ** 2), q.prompt);
    assert.match(first, /分母/);
  }
  if (q.skill === 'disprove-implication') {
    const [premise, conclusion] = q.prompt.match(/\d+/g).map(Number);
    const valid = q.choices.filter(x => Number(x) ** 2 >= premise && Number(x) < conclusion);
    assert.deepEqual(valid, [q.answer], q.prompt);
  }
  if (q.choices.some(choice => /^-?\d+\/\d+$/.test(choice))) {
    const values = q.choices.map(choice => {
      assert.match(choice, /^-?\d+(?:\/[1-9]\d*)?$/, q.prompt);
      const [num, den = 1] = choice.split('/').map(Number);
      return num / den;
    });
    assert.equal(new Set(values).size, values.length, q.prompt);
  }
}

function verifyBank(app) {
  const high = app.curriculumCatalog().filter(unit => unit.grade >= 10);
  const prompts = new Set();
  let tables = 0, spoken = 0;
  for (const [grade, units, count] of [[10, 16, 605], [11, 17, 635], [12, 17, 635]]) {
    const rows = high.filter(u => u.grade === grade);
    assert.equal(rows.length, units);
    assert.equal(rows.reduce((sum, u) => sum + u.questions.length, 0), count);
    assert.deepEqual(new Set(rows.map(u => u.subjectId)), new Set([...assessed, 'integrated']));
  }
  for (const unit of high) {
    assert.deepEqual(app.unitStages(unit), [1, 2, 3, 4, 5], unit.id);
    const answers = new Map();
    for (const item of unit.questions) {
      const q = {...app.pickCurriculumBank(unit, item.stage, item), grade:unit.grade, unitId:unit.id};
      assert.ok(q.skill && q.explanation && !prompts.has(q.prompt), q.prompt);
      prompts.add(q.prompt);
      assert.equal(q.choices.length, 4);
      assert.equal(new Set(q.choices).size, 4, q.prompt);
      assert.ok(q.choices.includes(q.answer), q.prompt);
      const key = item.stage + '/' + q.skill;
      if (!answers.has(key)) answers.set(key, new Set());
      answers.get(key).add(q.answer);
      if (unit.subjectId === 'english') {
        assert.ok(q.speakChoices, q.prompt);
        spoken++;
      }
      if (q.figure) {
        verifyReading(app, q);
        tables++;
      }
      const wrong = q.choices.find(c => c !== q.answer);
      const first = app.highSchoolHint(q, wrong, 1);
      const second = app.highSchoolHint(q, wrong, 2);
      assert.ok(first.trim() && second.trim() && first !== second, q.prompt);
      if (unit.subjectId === 'math') verifyMathChoices(q, first);
      if (unit.subjectId === 'science') {
        const topic = scienceHintTopics[q.skill.replace(/-(forward|inverse)$/, '')];
        if (topic) {
          assert.match(first, topic, q.prompt);
          assert.match(second, topic, q.prompt);
        }
      }
      if (q.answer === 'Most students in this class agreed.') {
        const [total, agreed] = q.prompt.match(/\d+/g)?.map(Number) ?? [];
        assert.ok(agreed > total / 2 && agreed < total, q.prompt);
        assert.match(q.explanation, /過半数/);
      }
      if (q.skill === 'read-qualification') assert.match(second, /範囲/, q.prompt);
      if (q.skill === 'historical-spelling') assert.match(first, /仮名遣い/, q.prompt);
      if (q.skill === 'kanbun-negative-scope') assert.match(first, /否定/, q.prompt);
      if (q.skill === 'kanbun-order') assert.match(first, /書き下し/, q.prompt);
      if (q.skill === 'population-balance' && q.prompt.includes('増減')) assert.match(second, /自然増減.*社会増減/, q.prompt);
      if (q.skill === 'binary-values') assert.match(second, /位の重み/, q.prompt);
      if (q.skill === 'weighted-comparison') assert.match(second, /全体の人数/, q.prompt);
    }
    for (const [key, set] of answers) assert.ok(set.size >= 3, unit.id + ' ' + key);
  }
  assert.equal(prompts.size, 1875);
  assert.equal(tables, 24);
  assert.equal(spoken, 189);
  assert.match(JSON.stringify(app.gradeText(12, '漸化式')), /ぜんかしき/);
}

function setup(Component, grade) {
  const app = new Component();
  app.props = {};
  app.recordLearningHistory = () => {};
  const profile = app.ensureLearningProfile({name:'試験', grade, xp:0, stars:0, mastery:{}});
  const settings = {...app.defaultSettings(), schoolGrade:grade, count:20, pass:15};
  app.setState({profiles:[profile], profileIdx:0, setupGrade:grade, screen:'start', settings, muted:true});
  assert.equal(app.activeCurriculumGrade(profile), 1);
  app.setState({settings:{...settings, preferSchoolGrade:true}});
  assert.equal(app.activeCurriculumGrade(profile), grade);
  return [app, profile];
}

function verifyExistingProgress(Component) {
  const [app, profile] = setup(Component, 9);
  const middle = app.currentGradeTopics(profile);
  const saved = JSON.parse(JSON.stringify(profile));
  saved.learningCatalogRevision = 'previous-catalog';
  saved.xp = 345;
  saved.stars = 7;
  const added = app.curriculumCatalog().filter(u => u.grade >= 10);
  for (const unit of added) {
    delete saved.unitStats[unit.id];
    delete saved.mastery[unit.id];
  }
  for (const id of middle) saved.unitStats[id] = app.completedUnitStat();
  saved.unitStats[middle[0]].attempts = 21;
  const restored = app.ensureLearningProfile(saved);
  assert.equal(restored.xp, 345);
  assert.equal(restored.stars, 7);
  assert.equal(restored.unitStats[middle[0]].attempts, 21);
  assert.equal(app.activeCurriculumGrade(restored), 10);
  for (const unit of added) {
    assert.equal(restored.unitStats[unit.id].attempts, 0);
    assert.ok(!app.topicComplete(restored, unit.id), unit.id);
  }
}

function verifyProgression(Component, grade) {
  const [app, profile] = setup(Component, grade);
  const items = app.buildCalib();
  assert.equal(items.length, 18);
  assert.ok(items.every(i => i.q.grade === grade));
  assert.equal(new Set(items.map(i => app.questionIdentity(i.q))).size, 18);
  for (const subject of assessed) {
    assert.equal(items.filter(i => app.curriculumUnit(i.q.unitId)?.subjectId === subject).length, 3);
  }
  if (grade >= 10) {
    const v = app.renderVals(), label = '高校' + (grade - 9) + '年';
    assert.equal(v.gradeOpts[grade - 1].label, label);
    assert.equal(v.profileGrade, label + '生');
    assert.equal(v.currentLearningGrade, label + '相当');
    assert.equal(v.parentSchoolGradeText, label);
    const first = app.curriculumUnit(app.nextCurriculumTopic(profile));
    assert.ok(app.missionTargetText(profile).includes(first.label.slice(label.length).trim()));
  }
  const ids = app.currentGradeTopics(profile);
  assert.ok(ids.length && ids.every(id => app.curriculumUnit(id).grade === grade));
  for (const id of ids.slice(0, -1)) profile.unitStats[id] = app.completedUnitStat();
  assert.equal(app.activeCurriculumGrade(profile), grade);
  assert.deepEqual(app.frontierTopics(profile), [ids.at(-1)]);
  profile.unitStats[ids.at(-1)] = app.completedUnitStat();
  const next = Math.min(12, grade + 1);
  assert.equal(app.activeCurriculumGrade(profile), next);
  assert.equal(app.curriculumUnit(app.nextCurriculumTopic(profile)).grade, next);
  if (grade === 12) assert.ok(app.buildSession(profile, 1).questions[0]);
}

function verifyRetry(Component, grade) {
  const [app, profile] = setup(Component, grade);
  const session = app.buildSession(profile, 1);
  app.setState({...app.freshQ(), session, screen:'quiz'});
  const q = app.cur();
  assert.equal(q.grade, grade);
  assert.ok(app.validLearningCheckpoint(app.checkpointState()));
  const [younger] = setup(Component, 9);
  assert.equal(younger.validLearningCheckpoint(app.checkpointState()), false);
  app.setIntroLesson(q, false);
  app.submit(q.choices.find(c => c !== q.answer));
  assert.equal(app.state.choiceMiss, 1);
  assert.ok(app.renderVals().attemptNoticeRich);
  app.submit(q.answer);
  assert.equal(app.state.screen, 'feedback');
  assert.ok(app.state.lastResult.helped);
  assert.ok(app.validLearningCheckpoint(app.checkpointState()));
}

export function auditHighSchool(app) {
  verifyBank(app);
  verifyExistingProgress(app.constructor);
  for (const grade of [7, 8, 9, 10, 11, 12]) verifyProgression(app.constructor, grade);
  for (const grade of [10, 11, 12]) verifyRetry(app.constructor, grade);
}
