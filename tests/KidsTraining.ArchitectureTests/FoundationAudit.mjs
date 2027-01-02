import assert from 'node:assert/strict';

function plain(node) {
  if (typeof node === 'string') return node;
  if (Array.isArray(node)) return node.map(plain).join('');
  return node?.type === 'ruby' ? '' : plain(node?.children ?? []);
}

export function auditFoundation(app) {
  const catalog = app.curriculumCatalog();
  const cards = new Set();
  for (let grade = 1; grade <= 12; grade++) {
    const profile = app.ensureLearningProfile({ name: 'テスト', grade, mastery: {}, xp: 0, stars: 0 });
    app.setState({ profiles: [profile], profileIdx: 0, settings: app.defaultSettings(), muted: true });
    const pairs = new Map();
    function collect(q) {
      const key = q.unitId + '/' + q.difficulty + '/' + app.practiceCode(q);
      for (const reason of ['concept', 'conditions', 'calculation']) {
        const card = app.foundationCard(q, reason);
        if (!card) continue;
        assert.equal(card.length, 5);
        assert.ok(card.every(s => typeof s === 'string' && s.trim()), key);
        assert.notEqual(card[2], card[3], key);
        if (!cards.has(card[1]) && grade < 10) {
          for (const s of card) assert.doesNotMatch(plain(app.gradeText(grade, s)), /[一-龯々]/, s);
        }
        cards.add(card[1]);
        if (!pairs.has(key)) pairs.set(key, []);
        if (!pairs.get(key).some(x => x.prompt === q.prompt)) pairs.get(key).push(q);
      }
    }
    if (grade <= 3) {
      for (const unit of catalog.filter(u => u.grade === grade &&
        ['add','sub','shape','mul','div','bun','story','dokkai'].includes(u.topicId))) {
        for (const stage of app.unitStages(unit)) {
          for (let i = 0; i < 4; i++) collect(app.genFor(unit.id, profile, stage));
        }
      }
      for (const n of [6, 7]) {
        collect({ grade, topic: 'add', unitId: 'math.g' + grade + '.add', prompt: n + ' ＋ 5',
          answer: String(n + 5), n1: n, n2: 5, mode: 'num', difficulty: 2 });
        collect({ grade, topic: 'bun', unitId: 'japanese.g' + grade + '.bun', subtype: 'particle-blank',
          prompt: (n === 6 ? 'みず' : 'おちゃ') + '（　）のむ。', answer: 'を', difficulty: 1 });
      }
    } else {
      for (const unit of catalog.filter(u => u.grade === grade)) {
        for (const item of unit.questions) collect(app.genFor(unit.id, profile, item.stage, item));
      }
    }
    const candidates = [...pairs.values()].filter(qs => qs.length >= 2);
    const subjects = new Set(candidates.map(qs => qs[0].unitId.split('.')[0]));
    assert.ok(subjects.has('math') && subjects.has(grade <= 6 ? 'japanese' : 'english'), 'grade ' + grade);
    for (const [a, b] of candidates) {
      const id = a.unitId, stat = profile.unitStats[id] = app.blankUnitStat();
      const first = {...a, sessionRole:'target'}, q = {...b, sessionRole:'review'};
      const session = { questions: [q], idx: 0, correct: 3, targetIndependent: 1 };
      const lr = { correct: false, revealed: true, q };
      app.setState({ screen: 'feedback', session, lastResult: lr });
      const record = (task, outcome) => {
        stat.attempts++;
        app.recordPracticeReview(stat, task, outcome, task.difficulty, Date.now());
      };
      const marks = () => JSON.stringify([profile, { ...session, checked: 0 }]);
      // Two choices, one answer, then the reason. Nothing else changes.
      const answerCard = panel => {
        const choices = panel.children[2].children;
        assert.equal(choices.length, 2);
        choices[0].props.onClick();
        const resolved = app.state.lastResult;
        assert.match(resolved.foundation, /^(right|wrong)$/);
        assert.equal(app.foundationView(resolved).children[2].props.role, 'status');
        choices[1].props.onClick();
        assert.equal(app.state.lastResult, resolved, 'ignore stale taps');
      };
      record(first, 'incorrect');
      assert.equal(app.foundationView({...lr, q:first}), null, 'one miss');
      record(q, 'revealed');
      stat.practiceReviews = app.practiceQueue(JSON.parse(JSON.stringify(stat)));
      assert.equal(app.foundationView({...lr, correct:true, helped:false}), null);
      assert.equal(app.foundationView({...lr, q:{...q, skill:'unrelated'}}), null);
      const before = marks();
      // The first one of a kind is part of the lesson, except for facts to remember.
      assert.equal(app.foundationRequired(lr), !app.memoryTopic(q), id);
      if (app.foundationRequired(lr)) {
        const copied = { ...lr, copied: true };
        if (app.answerCopyPending()) assert.equal(app.foundationView(lr), null, 'the answer is entered first');
        app.setState({ lastResult: copied });
        app._feedbackTapAt = 0;
        answerCard(app.foundationView(copied));
        assert.deepEqual(session.checked, [app.practiceCode(q)]);
        assert.equal(app.foundationRequired(), false);
        app.setState({ lastResult: lr });
      }
      // Afterwards it is an offer.
      const start = app.foundationView(lr);
      assert.equal(start?.type, 'button', id + ' ' + app.practiceSkill(q));
      start.props.onClick();
      answerCard(app.foundationView(app.state.lastResult));
      assert.equal(marks(), before, 'never change marks or evidence');
      record(q, 'independent');
      assert.equal(app.foundationView(lr), null, 'independent retry');
      session.unitPractice = {missed:[{q:first},{q}]};
      assert.ok(app.foundationView(lr), 'unscored practice ' + id);
      session.unitPractice = {missed:[{q}]};
      assert.equal(app.foundationView(lr), null);
    }
  }
  const join = {grade:1, topic:'story', subtype:'story-join', explanation:'2 ＋ 3 ＝ 5'};
  assert.equal(app.foundationCard(join,'conditions')[2], '4 ＋ 3');
  assert.equal(app.foundationCard(join,'calculation')[2], '2');
  const percent = {grade:5, topic:'chart', skill:'percent-part', prompt:'80人の25%は何人？', answer:'20人'};
  assert.equal(app.practiceDiagnosis(percent,'incorrect',{userAnswer:'25人'}), 'conditions');
  assert.equal(app.practiceDiagnosis(percent,'incorrect',{userAnswer:'16人'}), 'calculation');
  assert.notEqual(app.foundationCard(percent,'conditions')[1], app.foundationCard(percent,'calculation')[1]);
  assert.ok(cards.size >= 65, cards.size + ' distinct foundation prompts');
}
