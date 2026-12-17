import assert from 'node:assert/strict';

export function auditParentAnalysis(app) {
  auditParentUnitMastery(app.constructor);
  const probe = new app.constructor();
  probe.props ||= {};
  const timestamp = '2026-12-01T12:00:00Z';
  const events = [];
  for (let grade = 1; grade <= 12; grade++) {
    const question = { unitGrade: grade, unitId: 'math.' + grade, unitLabel: '計算', grade: 1 };
    for (const outcome of ['independent', 'assisted', 'incorrect', 'revealed']) {
      events.push({ timestamp, outcome, question, diagnosis: outcome === 'independent' ? '' : 'calculation' });
    }
  }
  const result = probe.parentAnalysis(events);
  assert.match(result.headline, /自力正解 25%（12 \/ 48問）/);
  assert.match(result.headline, /見直し後を含む正解 50%（24 \/ 48問）/);
  assert.equal(result.rows.length, 12);
  for (const [i, row] of result.rows.entries()) {
    const grade = i >= 9 ? '高校' + (i - 8) : i >= 6 ? '中学' + (i - 5) : '小学' + (i + 1);
    assert.equal(row.title, grade + '年　自力正解 25%（1 / 4問）');
    assert.match(row.reason, /計算で見直し 3問.+計算の手順.+3問/);
    assert.match(row.action, /途中の式/);
  }
  const old = { timestamp, question: { grade: 2, unitLabel: 'ことば' }, outcome: 'revealed' };
  const first = { ...old, outcome: 'independent' };
  assert.match(probe.parentAnalysis([old]).rows[0].reason, /分類の記録なし/);
  assert.match(probe.parentAnalysis([old, ...Array(499).fill(first)]).headline, /99\.8%（499 \/ 500問）/);
  assert.match(probe.parentAnalysis([old, ...Array(500).fill(first)]).headline, /100%（500 \/ 500問）/);
  assert.equal(probe.parentAnalysis([null, {}, { ...old, timestamp: 'invalid' }]).rows.length, 0);
  const unknown = { ...old, diagnosis: '__proto__' };
  assert.match(probe.parentAnalysis([unknown]).rows[0].reason, /分類の記録なし/);
  assert.match(probe.parentAnalysis([{...old, question: {grade: 13}}]).rows[0].title, /学年未登録/);

  // A real record must survive snapshot serialization. Nothing should appear
  // before the local dashboard's existing PIN gate or after clearing history.
  const descriptor = Object.getOwnPropertyDescriptor(globalThis, 'localStorage');
  const values = new Map([['kt_parent_pin_v1', '8042']]);
  const storage = {
    getItem: key => values.get(key) ?? null,
    setItem: (key, text) => values.set(key, text),
    removeItem: key => values.delete(key),
  };
  try {
    Object.defineProperty(globalThis, 'localStorage', { value: storage, configurable: true });
    probe.state.settings = probe.defaultSettings();
    probe.state.muted = true;
    const learner = probe.ensureLearningProfile({ name: 'テスト', grade: 12, mastery: {} });
    probe.setState({ profiles: [learner], profileIdx: 0, screen: 'start' });
    const samples = [
      ['keyboard', 'assisted', 'input', '入力・つづり'],
      ['dokkai', 'incorrect', 'conditions', '問いや条件'],
      ['add', 'assisted', 'calculation', '計算の手順'],
      ['other', 'revealed', 'concept', '考え方の確認'],
      ['other', 'assisted', 'support', 'ヒントや見直し'],
    ];
    for (const [i, [topic, outcome, diagnosis, label]] of samples.entries()) {
      probe.recordLearningHistory({ topic, grade: i + 1, unitLabel: '単元', answer: 'x' }, outcome, 0);
      const snapshot = JSON.parse(JSON.stringify(probe.historySnapshot()));
      assert.equal(snapshot.history.at(-1).diagnosis, diagnosis);
      assert.ok(probe.parentAnalysis(snapshot.history).rows[i].reason.includes(label));
    }
    for (const grade of [10, 11, 12]) {
      probe.recordLearningHistory({topic: 'other', unitGrade: grade, unitLabel: '高校の単元'}, 'independent', 1);
      const snapshot = probe.historySnapshot();
      assert.equal(snapshot.progress.grade, 12);
      assert.equal(snapshot.history.at(-1).question.unitGrade, grade);
      assert.ok(probe.parentAnalysis(snapshot.history).rows.at(-1).title.startsWith('高校' + (grade-9) + '年'));
    }
    probe.goParent();
    assert.equal(probe.renderVals().parentAnalysis, null);
    for (const digit of values.get('kt_parent_pin_v1')) probe.pinPress(digit);
    assert.deepEqual(probe.renderVals().parentAnalysis, probe.parentAnalysis(probe.historySnapshot().history));
    probe.clearLearningHistory();
    assert.equal(probe.renderVals().parentAnalysis.rows.length, 0);
  } finally {
    if (descriptor) Object.defineProperty(globalThis, 'localStorage', descriptor);
    else delete globalThis.localStorage;
  }
}

function auditParentUnitMastery(Component) {
  const app = new Component();
  app.props ||= {};
  app.state.muted = true;
  app.recordLearningHistory = () => {};
  for (let grade = 1; grade <= 12; grade++) {
    app.state.settings = { ...app.defaultSettings(), schoolGrade: grade, preferSchoolGrade: true };
    const learner = app.ensureLearningProfile({ name: 'テスト', grade, mastery: {} });
    app.setState({ profiles: [learner], profileIdx: 0, screen: 'parent' });
    const rows = app.renderVals().masteryRows;
    const units = app.curriculumCatalog().filter(unit => unit.grade === grade);
    assert.deepEqual(rows.map(row => row.unitId), units.map(unit => unit.id));
    assert.ok(rows.every(row => row.pctStr === '—'), 'an unattempted unit looks measured');
  }

  // Both units have the same topic ID. A result from the second unit must not
  // change the first or continue to appear when selecting a different grade.
  const learner = app.curP();
  const [first, second] = app.curriculumUnitsForTopic('eigo').filter(unit => unit.grade === 12);
  const q = { topic: second.topicId, unitId: second.id, unitGrade: second.grade, difficulty: 1, prompt: 'A', answer: 'B' };
  for (let i = 0; i < 5; i++) app.recordEvidence(learner, q, 'independent', 1);
  const row = id => app.renderVals().masteryRows.find(item => item.unitId === id);
  assert.equal(row(first.id).pctStr, '—');
  const measured = Math.round(learner.unitStats[second.id].confidence * 100) + '%';
  assert.equal(row(second.id).pctStr, measured);
  const settings = app.state.settings;
  app.setState({ settings: { ...settings, topics: { ...settings.topics, eigo: false } } });
  assert.equal(row(second.id).status, '対象外');
  app.setState({ settings: { ...settings, preferSchoolGrade: false } });
  assert.equal(row(second.id), undefined);
  const restored = app.ensureLearningProfile(JSON.parse(JSON.stringify(learner)));
  app.setState({ settings, profiles: [restored] });
  assert.equal(row(first.id).pctStr, '—');
  assert.equal(row(second.id).pctStr, measured);
}
