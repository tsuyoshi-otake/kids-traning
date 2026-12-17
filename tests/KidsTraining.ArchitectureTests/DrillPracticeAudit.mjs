import assert from 'node:assert/strict';

// These exercises share the real drill bank, answer logic and correction pass. Drive
// the view callbacks so the transient set cannot accidentally start a recorded run.
export function auditDrillPractice(Component, storage, observe, violated) {
  const check = (name, run) => {
    const label = 'drill practice: ' + name;
    const app = new Component();
    app.props = app.props || {};
    storage.clear();
    observe(label);
    try {
      run(app);
    } catch (error) {
      violated(label, error.message, error.stack);
    } finally {
      app.clearDrillEcho();
      storage.clear();
    }
  };

  check('all 800 questions give a clue before the answer, then a worked step or example', app => {
    for (const { id } of app.drillCourses().filter(c => !c.format)) {
      for (const q of app.drillBank(id)) {
        assert.ok(q.hint && q.explanation && q.hint !== q.explanation, id + ' ' + q.text);
        if (q.kind === 'num') {
          assert.ok(!(q.hint.match(/\d+/g) || []).map(Number).includes(q.ans), q.text + ' ' + q.hint);
          assert.match(q.explanation, /＝|→/);
          assert.equal(app.drillDotModel({ id }, q), null);
          const hint = app.drillDotModel({ id, hint: q.hint }, q);
          const model = app.drillDotModel({ id, revealed: true }, q);
          if (id === 'g1') {
            const dots = hint.groups[0].dots;
            const counted = q.text.includes('□') ? dots.filter(dot => dot.kind !== 'base')
              : dots.filter(dot => dot.kind !== 'remove');
            assert.equal(counted.length, q.ans, q.text);
          }
          if (id === 'g2' || id === 'd3') {
            const values = q.text.match(/\d+/g).map(Number);
            if (id === 'd3') assert.equal(hint, null);
            assert.equal(model.groups.length, id === 'g2' ? values[1] : q.ans);
            assert.equal(model.groups.flatMap(group => group.dots).length, id === 'g2' ? q.ans : values[0]);
          }
        } else {
          assert.doesNotMatch(q.hint, /[一-龠]/);
          if (q.ans.length > 1) assert.ok(!q.hint.includes(q.ans), q.text + ' ' + q.hint);
          assert.ok(q.explanation.includes(q.text), q.text + ' ' + q.explanation);
          if (['ひ', 'あう', 'はかる'].includes(q.ans)) {
            assert.ok(q.context.includes('□') && !q.context.includes(q.text), q.text);
          }
        }
      }
    }
    const find = (id, prompt) => app.drillBank(id).find(q => q.text === prompt);
    assert.match(app.drillRetryHint({ id: 'h2', answerMode: 'input' }, find('h2', '24 ＋ 16'), '04'), /みぎの 一の くらい/);
    assert.match(app.drillRetryHint({ id: 'h2' }, find('h2', '802 − 467'), '331'), /百から 十、十から 一へ/);
    assert.match(app.drillRetryHint({ id: 'h2' }, find('h2', '24 ＋ 16'), '30'), /十の くらい.*くりあがり/);
    assert.match(app.drillRetryHint({ id: 'h2' }, find('h2', '31 − 12'), '29'), /十の くらい.*かした/);
    assert.match(app.drillRetryHint({ id: 'p2' }, find('p2', '15 − (1 ＋ 9)'), '23'), /まとめて ひこう/);
    assert.match(app.drillRetryHint({ id: 'g2' }, find('g2', '6 × 5'), '24'), /あと ひとくみ/);
    assert.match(find('d3', '56 ÷ □ ＝ 8').explanation, /8×7＝56/);
    assert.match(find('p2', '15 − (1 ＋ 9)').explanation, /1＋9＝10.*15−10/);
    assert.match(find('h2', '802 − 467').explanation, /12−7＝5.*9−6＝3.*7−4＝3/);
    assert.match(find('h2', '24 ＋ 16').explanation, /4＋6＝10.*2＋1＋1＝4/);
    assert.match(find('g1', '9 ＋ 2').explanation, /9＋1＝10.*10＋1＝11/);
  });

  check('arithmetic uses both smaller and larger distractors and kanji slots vary across runs', app => {
    for (const { id } of app.drillCourses().filter(c => !c.format)) {
      const bank = app.drillBank(id);
      for (const answerMode of id.startsWith('k') ? ['reading', 'writing'] : ['choice']) {
        const positions = [285, 987654321].map(choiceSeed => {
          const d = { id, answerMode, choiceSeed, choiceOrder: app.drillChoiceOrder(bank.length, choiceSeed) };
          let smaller = 0;
          const slots = bank.map(base => {
            const q = app.drillPresentedQuestion(d, base);
            const tiles = app.drillChoices(d, q);
            assert.deepEqual(tiles, app.drillChoices(d, q));
            assert.equal(tiles.filter(x => x === q.ans).length, 1);
            if (id === 'd3') assert.ok(tiles.every(n => n >= 1 && n <= 9));
            if (Math.min(...tiles) === q.ans) smaller++;
            return tiles.indexOf(q.ans);
          });
          if (answerMode === 'choice') assert.ok(smaller >= 35 && smaller <= 65, id + ' ' + smaller);
          else for (let i = 0; i < 4; i++) assert.equal(slots.filter(slot => slot === i).length, 25);
          return slots;
        });
        assert.notDeepEqual(positions[0], positions[1], id + ' ' + answerMode);
      }
    }
  });

  check('each open stage offers five distinct questions in both modes, with isolated retries', app => {
    const view = () => app.renderVals().drillView;
    const question = () => app.drillPresentedQuestion(app.state.drill, app.drillQuestion());
    const right = () => {
      const q = question();
      if (view().showPad) {
        const digits = String(q.ans).split('');
        if (view().showHissanInput) digits.reverse();
        for (const digit of digits) app.drillPress(digit);
        app.drillSubmit();
      } else {
        view().picks.find(p => p.label === String(q.ans)).onClick();
      }
      assert.equal(view().showEcho, true);
      app.drillFlushEcho();
    };
    for (const course of app.drillCourses().filter(c => !c.format)) {
      const record = app.drillDefaultRecord(course);
      for (const st of record.stages) st.runs = 1;
      storage.set('kt_drill_v1', JSON.stringify({ [course.id]: record }));
      const original = [...storage];
      for (const stage of record.stages.keys()) {
        const { from, to } = app.drillStageRange(course, stage);
        for (const button of ['onFirst', 'onSecond']) {
          app.selectDrillCourse(course.id);
          app.selectDrillStage(stage);
          const mode = () => app.renderVals().drillModeView;
          assert.equal(mode().stagePressed, 'true');
          mode().onPractice();
          assert.equal(mode().practicePressed, 'true');
          mode()[button]();
          const set = app.state.drill.practice;
          assert.equal(new Set(set.map(q => q.text + '|' + q.ans)).size, 5);
          assert.ok(set.every(q => q.no > from && q.no <= to));
          if (course.id === 'd3' && stage < 3) assert.equal(new Set(set.map(q => q.ans)).size, 3);
          assert.ok(view().showHelp && !view().showHint && !view().showAnswer);
          view().onHelp();
          assert.equal(view().hint, set[0].hint);
          assert.ok(view().showHint && !view().showAnswer && !view().showHelp);
          right();
          app.drillChoose('wrong');
          assert.ok(view().showHint && !view().showAnswer);
          assert.match(view().retryText, /もういちど/);
          app.drillChoose('wrong');
          assert.ok(view().showAnswer && !view().showHint);
          assert.equal(view().steps.join(''), set[1].explanation);
          app.drillChoose('wrong');
          assert.ok(view().showCopy && app.state.drill.idx === 1);
          for (let i = 1; i < 5; i++) right();
          assert.equal(view().countText, 'なおし 1 / 1');
          assert.equal(app.drillQuestion().no, set[1].no);
          right();
          assert.ok(view().finished && !view().showUnlockNote && !view().showGoNextStage);
          assert.equal(app.state.drill.perfect, 3);
          view().onRestart();
          assert.deepEqual(app.state.drill.practice.map(q => q.no).sort(), set.slice(0, 2).map(q => q.no).sort());
          right();
          right();
          assert.equal(app.state.drill.perfect, 2);
          assert.equal(view().finished, true);
          app.exitDrill();
          assert.deepEqual([...storage], original);
        }
      }
    }
  });

  check('prioritize open and last-run misses, keep locks, saved corrections and scores intact', app => {
    const course = app.drillCourse('g2');
    app.startDrillPractice('g2', 1, 'choice');
    assert.ok(!app.state.drill);
    const record = app.drillDefaultRecord(course);
    record.stages[0] = { idx: 9, runs: 1, perfect: 8, best: 8, mistakes: 2, again: [4], againAt: 0 };
    record.opts[2] = { c: 6, t: 3, r: 0 };
    storage.set('kt_drill_v1', JSON.stringify({ g2: record }));
    storage.set('kt_drill_log_v1', JSON.stringify({
      open: { g2: [6, 10] },
      runs: [{ at: '2026-01-02T03:04:05Z', course: 'g2', stage: 0, missed: [{ q: '1 × 5', a: '5' }] }],
    }));
    const original = [...storage];
    app.startDrillPractice('g2', 0, 'choice');
    const set = app.state.drill.practice;
    assert.deepEqual(set.slice(0, 2).map(q => q.no), [7, 5]);
    assert.ok(!set.some(q => q.no === 2));
    app.drillChoose(app.drillQuestion().ans);
    app.exitDrill();
    app.drillFlushEcho();
    assert.deepEqual([...storage], original);
    app.startDrill('g2', false, 'choice', 0);
    assert.equal(app.renderVals().drillView.countText, 'なおし 1 / 1');
    assert.equal(app.drillQuestion().no, 5);
    assert.equal(app.state.drill.perfect, 8);
    app.drillChoose(5);
    app.drillFlushEcho();
    const finish = app.renderVals().drillView;
    assert.ok(finish.finished && finish.showPractice);
    finish.onPractice();
    assert.equal(app.state.drill.practice.length, 5);
    assert.equal(app.readDrillLog().runs.length, 1);
  });
}
