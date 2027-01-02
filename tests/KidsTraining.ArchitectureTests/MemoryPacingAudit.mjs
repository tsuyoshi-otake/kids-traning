import assert from 'node:assert/strict';

// Letters, kanji and times tables are remembered one by one. New ones wait while three
// are not remembered yet, and every one of them is reached in the end.
export function auditMemoryPacing(runtime) {
  const app = new runtime.constructor(), realNow = Date.now;
  app.props ||= {};
  let clock = Date.UTC(2026, 3, 6, 9);
  const units = app.curriculumCatalog().filter(u => ['moji', 'kokugo', 'mul'].includes(u.generatorKey));
  assert.equal(units.filter(u => u.generatorKey === 'moji').length, 3);
  assert.equal(units.filter(u => u.generatorKey === 'kokugo').length, 6);
  assert.ok(units.some(u => u.generatorKey === 'mul'));
  // The thing to remember, told from what the child sees.
  const itemOf = q => q.subtype === 'kotoba' || q.subtype === 'kanji-picture' ? '' :
    q.topic === 'moji' ? q.prompt : q.topic === 'kokugo' ? (q.subtype === 'reading' ? q.word : q.answer) :
      q.memoryAssessment ? q.multiplicationFactKey : '';
  function learner(unit, level, saved = {}) {
    const profile = app.ensureLearningProfile({ name: 'テスト', grade: unit.grade, mastery: {}, xp: 0, stars: 0 });
    app.setState({ profiles: [profile], profileIdx: 0, settings: app.defaultSettings(), muted: true });
    Object.assign(profile.unitStats[unit.id], { level }, saved);
    const session = { questions: [], supportTopics: {}, questionCounts: {}, targetTopics: [unit.id], activeTargetTopic: unit.id, reviewTopics: [] };
    return { profile, session, unit, get stat() { return profile.unitStats[unit.id]; } };
  }
  function ask(child, role = 'target') {
    const own = Object.hasOwn(app, 'sessionTopic'), before = app.sessionTopic;
    app.sessionTopic = () => child.unit.id;
    try { return app.generateSessionQuestion(child.profile, child.session, role); }
    finally { if (own) app.sessionTopic = before; else delete app.sessionTopic; }
  }
  const reply = (child, q, right) => { app.recordEvidence(child.profile, q, right ? 'independent' : 'incorrect', 0, { userAnswer: '' }); clock += 20000; };
  const waiting = child => app.practiceQueue(child.stat).length;

  Date.now = () => clock;
  try {
    // Kanji take longest to prepare. Their levels only differ in the pool of words, before and after level 3.
    const kanji = unit => unit.generatorKey === 'kokugo';
    for (const unit of units) for (const level of kanji(unit) ? [[1], [1, 5], [5], [1], [5], [5]][unit.grade - 1] : app.unitStages(unit)) {
      const label = unit.id + ' level ' + level;
      // A child who never succeeds meets three at most, however long the practice.
      const stuck = learner(unit, level), met = new Set();
      for (let i = 0; i < (kanji(unit) ? 20 : 60); i++) {
        const q = ask(stuck), item = itemOf(q);
        if (item) met.add(item);
        reply(stuck, q, false);
      }
      assert.ok(met.size >= 2 && met.size <= 3, label + ' introduces three: ' + [...met].join(' '));

      // Whatever is answered, a new one never joins three that are still open.
      const mixed = learner(unit, level), seen = new Set(), open = new Map();
      // An unlucky start may keep three open for 40 questions, so wait for the fourth.
      for (let i = 0; i < (kanji(unit) ? 40 : 150) || seen.size <= 3 && i < 150; i++) {
        mixed.stat.level = level; mixed.stat.retentionStartedAt = null; mixed.stat.masteredAt = null;
        const q = ask(mixed), item = itemOf(q), right = Math.random() < .55;
        if (item && !seen.has(item)) assert.ok(open.size < 3, label + ' adds ' + item + ' to ' + [...open.keys()].join(' '));
        reply(mixed, q, right);
        if (!item) continue;
        seen.add(item);
        // Two successes with practice between them close it. The queue decides when they count.
        const code = app.practiceCode(q), row = app.practiceQueue(mixed.stat).find(r => r.skill === code);
        if (row) open.set(item, row.hits); else open.delete(item);
        // Neither does a remembered one that is missed again.
        assert.ok(open.size <= 3, label + ' keeps open ' + [...open.keys()].join(' '));
      }
      assert.ok(seen.size > 3, label + ' moves on: ' + seen.size);
    }

    // Success brings the next one, without repeating what was just answered.
    for (const unit of units) {
      const level = app.terminalUnitStage(unit), child = learner(unit, level), seen = [];
      for (let i = 0; i < 25; i++) {
        child.stat.level = level; child.stat.retentionStartedAt = null; child.stat.masteredAt = null; delete child.stat.spacedReviews;
        const q = ask(child), item = itemOf(q);
        if (item) seen.push(item);
        reply(child, q, true);
      }
      assert.ok(new Set(seen).size >= seen.length * .6, unit.id + ' ' + new Set(seen).size + ' of ' + seen.length);
    }

    // Letters follow their usual order. Kanji do not: the list is sorted by reading.
    const letters = learner(units.find(u => u.id === 'japanese.g1.moji'), 5), order = [];
    while (order.length < 26) {
      letters.stat.level = 5; letters.stat.retentionStartedAt = null;
      const q = ask(letters);
      if (q.subtype === 'alphabet') { const c = /「(.)」/.exec(q.prompt)[1]; if (!order.includes(c)) order.push(c); }
      reply(letters, q, true);
    }
    order.forEach((c, i) => assert.ok(Math.abs(c.charCodeAt(0) - 65 - i) <= 25 && c.charCodeAt(0) - 65 <= i + 2, 'alphabet order ' + order.join('')));

    // One that was missed is learned after two separate successes. Only then a fourth appears.
    const child = learner(units.find(u => u.id === 'japanese.g4.kanji-reading-writing'), 5), first = new Set();
    while (first.size < 3) { const q = ask(child); first.add(itemOf(q)); reply(child, q, false); }
    const wins = new Map();
    for (let i = 0; i < 40; i++) {
      const q = ask(child), item = itemOf(q);
      if (!first.has(item)) break;
      wins.set(item, (wins.get(item) || 0) + 1);
      reply(child, q, true);
    }
    assert.ok([...wins.values()].some(n => n >= 2), 'two successes come first ' + JSON.stringify([...wins]));

    // Progress saved before this rule may hold six open ones and no record of what was met.
    for (const unit of units) {
      const old = learner(unit, 5), rows = [];
      for (let i = 0; rows.length < 6 && i < 2000; i++) {
        const q = app.genFor(unit.id, old.profile, 5), item = itemOf(q), skill = app.practiceCode(q);
        if (item && !rows.some(r => r.skill === skill)) rows.push({ skill, item: app.questionFingerprint(app.questionIdentity(q)), stage: 5, hits: 0, after: 0, misses: 1, at: clock });
      }
      assert.equal(rows.length, 6, unit.id);
      old.stat.practiceReviews = rows; old.stat.attempts = 40;
      const allowed = new Set(rows.map(r => r.skill));
      for (let i = 0; i < (kanji(unit) ? 30 : 80); i++) {
        old.stat.level = 5; old.stat.retentionStartedAt = null;
        const q = ask(old), full = waiting(old) >= 3 && app.practiceQueue(old.stat).filter(r => allowed.has(r.skill)).length >= 3;
        if (itemOf(q) && full) assert.ok(allowed.has(app.practiceCode(q)), unit.id + ' keeps to the open ones');
        allowed.add(app.practiceCode(q));
        reply(old, q, true);
      }
      assert.ok(allowed.size > 6, unit.id + ' continues from an old record');
    }

    // Repeating an open one is practice. The level counts its first answer and the one that closes it.
    for (const unit of units.filter(u => u.generatorKey !== 'mul')) {
      const level = learner(unit, 5), q = ask(level), item = itemOf(q);
      const again = right => { const next = structuredClone(q); next.sessionRole = 'target'; reply(level, next, right); return level.stat.evidenceWindow.join(''); };
      if (!item) continue;
      const window = [];
      for (const right of [false, false, true]) window.push(again(right));
      assert.deepEqual(window, ['0', '0', '0'], unit.id + ' practice is no evidence');
      level.stat.attempts += 2;
      assert.equal(again(true), '01', unit.id + ' remembered');
      assert.equal(again(true), '011', unit.id + ' known');
    }

    // A letter missed on an earlier level still comes back after the level has risen.
    const risen = learner(units.find(u => u.id === 'japanese.g1.moji'), 4);
    let katakana; while (!katakana) { const q = app.genFor(risen.unit.id, risen.profile, 4); if (q.subtype === 'katakana') katakana = q; }
    katakana.sessionRole = 'target'; reply(risen, katakana, false); risen.stat.level = 5; risen.stat.supportDepth = 0;
    let back = false; for (let i = 0; i < 6 && !back; i++) { const q = ask(risen); back = q.prompt === katakana.prompt; reply(risen, q, true); }
    assert.ok(back, 'a missed katakana returns on level 5');

    // Grade 1 pictures name a kanji, so they wait until it was introduced.
    const pictures = learner(units.find(u => u.id === 'japanese.g1.kokugo'), 5), known = new Set(); let shown = 0;
    for (let i = 0; i < 120; i++) {
      pictures.stat.level = 5; pictures.stat.retentionStartedAt = null;
      const q = ask(pictures);
      if (q.subtype === 'kanji-picture') { shown++; assert.ok(known.has(q.answer), 'picture of ' + q.answer); }
      else known.add(itemOf(q));
      reply(pictures, q, true);
    }
    assert.ok(shown, 'pictures still appear');

    // Practice that the child selects is not limited, and does not read or change the record.
    for (const unit of units) {
      const free = learner(unit, 5), before = JSON.stringify(free.profile), items = new Set();
      for (let i = 0; i < 120; i++) items.add(itemOf(app.genFor(unit.id, free.profile, 5)));
      assert.ok(items.size > 3, unit.id + ' free practice'); assert.equal(JSON.stringify(free.profile), before);
    }

    // The record is optional, bounded and survives saving. Damaged entries are dropped.
    const saved = JSON.parse(JSON.stringify(letters.stat));
    assert.ok(saved.met.length >= 26);
    assert.deepEqual(app.normalizeUnitStat(saved).met, saved.met);
    assert.deepEqual(app.normalizeUnitStat({ met: ['ab12', 'ab12', 'x y', 3, null, 'a', 'cd34'] }).met, ['ab12', 'cd34']);
    assert.deepEqual(app.normalizeUnitStat({ met: 'broken' }).met, []);
    assert.equal('met' in app.normalizeUnitStat({ attempts: 1 }), false);
    assert.ok(app.normalizeUnitStat({ met: Array.from({ length: 900 }, (_, i) => 'k' + i.toString(36).padStart(3, '0')) }).met.length <= 320);
    for (const unit of units.filter(u => u.generatorKey === 'moji')) {
      const names = new Set();
      for (let i = 0; i < 3000; i++) { const q = app.genFor(unit.id, letters.profile, 2 + i % 4); if (itemOf(q)) names.add(app.practiceCode(q)); }
      assert.ok(names.size <= 320, unit.id + ' fits the record: ' + names.size);
    }
    for (let grade = 1; grade <= 6; grade++) assert.ok(app.kanjiCurriculumEntries().filter(e => e.g === grade).length <= 250, 'kanji fit the record');
    const other = learner(units.find(u => u.id === 'japanese.g1.kokugo'), 1), sum = app.genFor('math.g1.add', other.profile, 1);
    sum.sessionRole = 'target'; app.recordEvidence(other.profile, sum, 'independent', 0, {});
    assert.equal('met' in other.profile.unitStats['math.g1.add'], false, 'other units keep no list');
  } finally { Date.now = realNow; }
  return units.length;
}
