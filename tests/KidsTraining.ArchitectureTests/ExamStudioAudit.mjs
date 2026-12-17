import assert from 'node:assert/strict';

function elements(tree, tag) {
  if (!tree || typeof tree !== 'object') return [];
  return [...(tree.type === tag ? [tree] : []), ...(tree.children ?? []).flatMap(node => elements(node, tag))];
}

function action(tree, label) {
  const node = elements(tree, 'button').find(b => label.test(b.children.join('')));
  assert.ok(node, 'Missing exam action ' + label);
  return node.props.onClick;
}

function verifyPapers(app) {
  const prompts = new Set();
  for (let grade = 7; grade <= 12; grade++) {
    const papers = app.examPapers(grade);
    assert.ok(papers.length >= 2);
    for (const paper of papers) {
      assert.ok(paper.minutes > 0 && paper.sources.length >= 3 && paper.items.length >= 5, paper.title);
      for (const s of paper.sources) {
        assert.ok(s.title && s.body, paper.title);
        for (const row of s.table ?? []) assert.equal(row.length, s.table[0].length);
      }
      if (grade === 9 || grade === 12) {
        assert.ok(paper.sources.some(s => s.table));
        assert.ok(paper.items.some(q => app.curriculumUnit(q.unitId)?.grade < grade), paper.title);
        assert.ok(paper.items.some(q => /資料[A-C][・〜と][A-C]/.test(q.prompt)), paper.title);
      }
      for (const item of paper.items) {
        const unit = app.curriculumUnit(item.unitId);
        assert.ok(unit && unit.grade <= grade, item.unitId);
        assert.ok(unit.questions.some(q => q.stage === item.stage && q.skill === item.skill),
          [item.unitId, item.stage, item.skill].join(' / '));
        assert.ok(item.why && item.focus && !prompts.has(item.prompt), item.prompt);
        prompts.add(item.prompt);
        assert.equal(new Set(item.choices).size, 4);
        assert.equal(item.choices.length, 4);
        assert.ok(item.choices.includes(item.answer));
      }
    }
  }
  assert.ok(prompts.size >= 64);
  assert.deepEqual(app.examPapers(6), []);
}

export function auditExamStudio(app) {
  verifyPapers(app);
  const exam = new app.constructor();
  exam.props = {};
  const saved = [], opened = [];
  exam.recordStudyResult = (...args) => { saved.push(args); return true; };
  exam.openStudyUnit = (...args) => { opened.push(args); return true; };
  exam.setState({ screen:'start', settings:exam.defaultSettings(), muted:true });
  const timers = new Map();
  const { setInterval, clearInterval } = globalThis;
  let timerId = 0;
  try {
    globalThis.setInterval = (fn, delay) => {
      assert.equal(delay, 1000);
      assert.equal(timers.size, 0);
      timers.set(++timerId, fn);
      return timerId;
    };
    globalThis.clearInterval = id => timers.delete(id);
    for (let grade = 7; grade <= 12; grade++) {
      exam.openStudio('exam', grade);
      const view = () => exam.examStudioView(grade);
      const current = () => exam.state.studioData;
      const start = action(view(), /^第1回を始める/);
      start();
      start();
      const paper = current().paper;
      assert.equal(timers.size, 1);
      const tick = timers.get(timerId);
      assert.equal(current().remaining, paper.seconds);
      assert.ok(!JSON.stringify(view()).includes(paper.items[0].why));
      const before = saved.length;
      const missed = paper.items.findIndex(q => exam.curriculumUnit(q.unitId).grade < grade);
      const target = Math.max(0, missed);
      for (let i = 0; i < paper.items.length; i++) {
        const q = paper.items[i];
        const answer = i === target ? q.choices.find(c => c !== q.answer) : q.answer;
        const pick = () => elements(view(), 'button').find(b => b.props['aria-pressed'] !== undefined &&
          b.props['aria-label'] === answer).props.onClick();
        pick();
        if (i === 0) {
          pick();
          assert.equal(current().answers[0], null);
          pick();
        }
        action(view(), /^(次の問題|提出前に確認)$/)();
      }
      assert.equal(saved.length, before);
      const submit = action(view(), /^提出して採点$/);
      submit();
      submit();
      tick();
      assert.equal(timers.size, 0);
      assert.equal(current().correct, paper.items.length - 1);
      assert.equal(current().missed.length, 1);
      assert.equal(saved.length, before + paper.items.length);
      const q = paper.items[target], unit = exam.curriculumUnit(q.unitId);
      assert.deepEqual(saved[before + target], [unit.grade, unit.id, q.stage, false, q.skill]);
      action(view(), /」を練習$/)();
      assert.deepEqual(opened.at(-1), [unit.id, q.stage, false, q.skill]);
      action(view(), /^失点した1問を解き直す/)();
      const retry = current().paper;
      assert.equal(retry.items.length, 1);
      assert.equal(retry.items[0].prompt, q.prompt);
      assert.equal(current().answers[0], null);
      tick(); // An already queued event from the submitted paper cannot score this retry.
      assert.equal(current().phase, 'running');
      exam.examEvent(retry, 'choose', q.answer, 0);
      current().deadline = Date.now() - 1;
      timers.get(timerId)();
      assert.equal(current().correct, 1);
      assert.equal(current().remaining, 0);
      assert.equal(timers.size, 0);
      assert.equal(saved.length, before + paper.items.length + 1);
      action(view(), /^演習を選び直す$/)();
      action(view(), /^第2回を始める$/)();
      const second = current().paper;
      current().deadline = Date.now() - 1;
      exam.examEvent(second, 'choose', second.items[0].answer, 0);
      assert.equal(current().correct, 0);
      assert.equal(current().subjects.reduce((sum,s) => sum + s.blank, 0), second.items.length);
      assert.equal(saved.length, before + paper.items.length + 1);
      assert.equal(timers.size, 0);
      action(view(), /^演習を選び直す$/)();
      action(view(), /^第1回を始める$/)();
      const previous = exam.state.studioData;
      const cancelled = timers.get(timerId);
      exam.openStudio('home', grade);
      exam.syncStudyStudio({screen:'studio', studioMode:'exam', studioGrade:grade, studioData:previous});
      cancelled();
      assert.equal(timers.size, 0);
      assert.equal(saved.length, before + paper.items.length + 1);
    }
    exam.openStudio('exam', 12);
    exam.setState({settings:{topics:{chart:false}}});
    action(exam.examStudioView(12), /^第2回を始める/)();
    assert.ok(exam.state.studioData.paper.items.every(q => exam.curriculumUnit(q.unitId).topicId !== 'chart'));
    exam.stopStudyMedia();
    assert.equal(timers.size, 0);
  } finally {
    exam.stopExamStudio();
    globalThis.setInterval = setInterval;
    globalThis.clearInterval = clearInterval;
  }
}
