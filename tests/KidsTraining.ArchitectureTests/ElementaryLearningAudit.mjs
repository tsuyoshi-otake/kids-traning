import assert from 'node:assert/strict';

// Exercise the generated app from placement to review, including what a learner can see.
export function auditElementaryLearning(Component, observe, violated) {
  const check = (name, run) => {
    const app = new Component();
    app.props ||= {};
    app.state.settings = app.defaultSettings();
    const label = 'elementary learning: ' + name;
    observe(label);
    try { run(app); }
    catch (error) { violated(label, error.message, error.stack); }
  };
  const profile = (app, grade) => {
    const p = app.ensureLearningProfile({ grade, name: 'テスト', stars: 0, xp: 0, mastery: {} });
    app.state.settings.preferSchoolGrade = true;
    app.setState({ profiles: [p], profileIdx: 0, screen: 'start' });
    return p;
  };
  const quiz = (app, q) => {
    app.setState({ screen: 'quiz', session: { questions: [q], idx: 0, rolePlan: ['target','target','target','exit'],
      activeTargetTopic: q.unitId, targetAsked: 2, targetIndependent: 1, supportTopics: {} } });
    return app.renderVals();
  };
  const feedback = (app, q, correct) => {
    app.setState({ screen: 'feedback', lastResult: { q, correct } });
    return app.renderVals();
  };
  const geometry = (svg, attribute) => svg.children.filter(child => child.props[attribute] !== undefined);

  for (const grade of [1, 2, 3, 4, 5, 6]) {
    if (grade <= 3) check('grade ' + grade + ' reading progresses within the grade with a full set of passages per stage', app => {
      const p = profile(app, grade), seen = new Set();
      for (let stage = 1; stage <= 5; stage++) {
        const passages = new Set();
        for (let i = 0; i < 90; i++) {
          const q = app.genFor('japanese.g' + grade + '.dokkai', p, stage);
          assert.equal(q.passageGrade, grade);
          assert.equal(q.readingStage, stage);
          const [text, question] = q.prompt.split('\nもんだい： ');
          assert.ok(text && question && q.explanation, q.prompt);
          if (i === 0) {
            const paragraph = quiz(app, q).prompt;
            assert.equal(paragraph.props.className, 'kt-reading-passage');
            assert.equal(paragraph.children[1].props.className, 'kt-reading-question');
          }
          assert.ok(!seen.has(text), q.prompt);
          assert.equal(new Set(q.choices).size, 4);
          assert.ok(q.choices.includes(q.answer));
          passages.add(text);
        }
        assert.ok(passages.size >= app.stageEvidenceRequired(stage).attempts, 'stage '+stage+': '+passages.size);
        for (const text of passages) seen.add(text);
      }
    });

    check('grade ' + grade + ' placement uses the selected grade and never completes earlier units', app => {
      for (const prefer of [false, true]) for (const correct of [false, true]) {
        app.state.settings.preferSchoolGrade = prefer;
        // Setup overlays an existing learner. Keep that profile available to the shared dashboard renderer.
        const original = app.ensureLearningProfile({ grade: 1, name: '既存', mastery: {}, stars: 0, xp: 0 });
        app.setState({ profiles: [original], profileIdx: 0, setupGrade: grade, setupName: 'テスト' });
        const items = app.buildCalib();
        assert.equal(items.length, 18);
        if (grade >= 4) {
          assert.equal(new Set(items.map(it => app.questionIdentity(it.q))).size, 18);
          const idx = items.findIndex(it => it.q.topic === 'shape');
          app.setState({ screen: 'calib', calib: { items, idx, results: {} } });
          assert.equal(app.renderVals().shapeDiagram?.type, 'svg');
        }
        const ids = new Set(items.map(it => it.q.unitId));
        assert.equal(ids.size, 6);
        for (const { q } of items) assert.equal(q.grade, grade, q.unitId);
        app.setState({ screen: 'calib', calib: { items, idx: 0, results: {} } });
        for (const it of items) app.calibAnswer(it.choices.find(c => (String(c) === String(it.q.answer)) === correct));
        const p = app.ensureLearningProfile(app.curP());
        for (const [id, stat] of Object.entries(p.unitStats)) {
          assert.equal(stat.attempts, ids.has(id) ? 3 : 0, id);
          assert.equal(stat.independent, ids.has(id) && correct ? 3 : 0, id);
          assert.equal(app.topicComplete(p, id), false, id);
        }
        assert.equal(app.activeCurriculumGrade(p), prefer ? grade : 1);
      }
    });
    if (grade > 3) continue;

    check('grade ' + grade + ' shows the actual goal and distinguishes new work from mistakes', app => {
      const p = profile(app, grade);
      const id = app.nextCurriculumTopic(p);
      const unit = app.curriculumUnit(id);
      const view = app.renderVals();
      assert.ok(view.missionTargetText.includes(app.topics[unit.topicId].label), view.missionTargetText);
      assert.equal(view.hasWeak, false);
      const q = { ...app.genFor(id, p, 1), sessionRole: 'target' };
      const current = quiz(app, q);
      assert.equal(current.questionGradeLabel, grade + 'ねんせい');
      assert.equal(current.isWeakTopic, false);
      assert.match(current.questionRoleLabel, /めあて.*1.*3/);
      assert.ok(app.sessionTargetLabel(app.state.session).includes(app.topics[q.topic].label));
      app.recordEvidence(p, q, 'assisted', .5, {});
      assert.equal(app.renderVals().isWeakTopic, true);
      app.setState({ screen: 'start', session: null });
      assert.equal(app.renderVals().weakLabels, app.topics[q.topic].label);
    });

    check('grade ' + grade + ' support never stacks the review discount twice', app => {
      const p = profile(app, grade), id = 'math.g' + grade + '.add', stat = p.unitStats[id];
      stat.level = 4;
      const s = { supportTopics: {}, targetAsked: 0, targetIndependent: 0 };
      app.state.session = s;
      const answer = (difficulty, outcome) => app.recordEvidence(p, { unitId: id, topic: 'add', sessionRole: 'target', difficulty }, outcome, outcome === 'independent' ? 1 : 0, {});
      answer(4, 'incorrect');
      assert.equal(app.sessionStage(p, s, id, 'target'), 3);
      assert.equal(app.sessionStage(p, s, id, 'review'), 3);
      answer(3, 'revealed');
      assert.equal(app.sessionStage(p, s, id, 'review'), 2);
      answer(2, 'independent');
      assert.equal(app.sessionStage(p, s, id, 'target'), 3);
      answer(3, 'independent');
      assert.equal(app.sessionStage(p, s, id, 'target'), 4);
      assert.equal(stat.level, 4);
      assert.deepEqual(stat.evidenceWindow, [0]);
      for (let n = 0; n < 4; n++) answer(4, 'independent');
      assert.equal(stat.level, 5);
    });
  }

  check('a completed unit leaves a mixed block even when its review is due', app => {
    const p = profile(app, 1), id = 'japanese.g1.moji';
    const session = app.buildSession(p, 1);
    session.mixedClusterTopic = id;
    session.mixedClusterLeft = 3;
    Object.assign(p.unitStats[id], { level: 5, retentionStartedAt: 1, nextReviewAt: 1 });
    for (let n = 0; n < 8; n++) assert.notEqual(app.sessionTopic(p, session, 'mixed'), id);
    session.reviewTopics = [id];
    assert.equal(app.sessionTopic(p, session, 'review'), id);
  });

  for (const grade of [4, 5, 6]) {
    check('grade ' + grade + ' has distinct practice at every authored level and introductory words in context', app => {
      const p = profile(app, grade);
      const units = app.curriculumCatalog().filter(unit => unit.grade === grade);
      assert.ok(units.length >= (grade === 4 ? 13 : 14));
      const kanji = new Set(app.kanjiCurriculumEntries().filter(k => k.g === grade).map(k => k.k));
      for (const unit of units) {
        for (const stage of app.unitStages(unit)) {
          if (unit.generatorKey === 'kokugo') {
            const prompts = new Set();
            for (let i = 0; i < 35; i++) {
              const q = app.genFor(unit.id, p, stage);
              assert.equal(q.kanjiGrade, grade);
              const target = q.subtype === 'reading' ? q.word : q.answer;
              assert.ok([...target].some(k => kanji.has(k)), target);
              if (stage <= 2) assert.ok(q.pre || q.post, q.prompt);
              assert.doesNotMatch(q.explanation, /いみ：\d年生/);
              prompts.add(q.prompt);
            }
            assert.ok(prompts.size >= 3);
            continue;
          }
          const items = unit.questions.filter(q => q.stage === stage);
          assert.ok(new Set(items.map(q => q.prompt)).size >= 3, unit.id + ' stage ' + stage);
          for (const item of items) {
            const q = app.genFor(unit.id, p, stage, item);
            assert.equal(q.grade, grade);
            assert.equal(q.difficulty, stage);
            assert.equal(q.prompt, item.prompt);
            assert.equal(new Set(q.choices).size, 4, q.prompt);
            assert.ok(q.choices.includes(q.answer) && q.explanation, q.prompt);
            if (grade === 6 && unit.topicId === 'frac') assert.doesNotMatch(q.answer, /\d[axy]円/);
            if (grade === 4 && unit.topicId === 'eigo') assert.ok(q.speakChoices, q.prompt);
          }
        }
      }
    });

    check('grade ' + grade + ' support steps through the authored levels and restores the earned level', app => {
      const p = profile(app, grade);
      const unit = app.curriculumCatalog().find(u => u.grade === grade && app.unitStages(u).join() === '1,3,5');
      const id = unit.id, s = { supportTopics: {}, targetAsked: 0, targetIndependent: 0 };
      app.state.session = s;
      p.unitStats[id].level = 5;
      for (const [difficulty, outcome, next] of [[5, 'incorrect', 3], [3, 'revealed', 1], [1, 'independent', 3], [3, 'independent', 5]]) {
        assert.equal(app.sessionStage(p, s, id, 'target'), difficulty);
        app.recordEvidence(p, {unitId:id, topic:unit.topicId, sessionRole:'target', difficulty}, outcome, outcome === 'independent' ? 1 : 0, {});
        assert.equal(app.sessionStage(p, s, id, 'target'), next);
      }
    });

    check('grade ' + grade + ' displays the figures in practice and the worked steps after answering', app => {
      const p = profile(app, grade), kinds = new Set();
      let charts = 0;
      for (const u of app.curriculumCatalog().filter(u => u.grade === grade && u.subjectId === 'math')) {
        for (const item of u.questions) {
          const q = app.genFor(u.id, p, item.stage, item);
          if (u.topicId === 'shape') assert.ok(q.diagram, q.prompt);
          if (!q.diagram && !q.figure) continue;
          const view = quiz(app, q);
          assert.equal(view.fbDiagram, null);
          const result = feedback(app, q, false);
          assert.ok(result.showExplanation && result.fbDiagram, q.prompt);
          if (q.figure) {
            charts++;
            assert.equal(result.fbDiagram.type, 'figure');
            continue;
          }
          const { kind, values:[a,b,c] } = q.diagram;
          kinds.add(kind);
          for (const drawing of [view.shapeDiagram, result.fbDiagram]) {
            assert.equal(drawing?.type, 'svg', q.prompt);
            assert.ok(drawing.props['aria-label'], q.prompt);
            assert.doesNotMatch(JSON.stringify(drawing), /NaN|Infinity|undefined/, q.prompt);
          }
          if (kind === 'area') assert.equal(q.answer, /式は/.test(q.prompt)?a+'×'+b:a*b+(/何こ/.test(q.prompt)?'こ':'cm²'));
          if (kind === 'volume') assert.equal(q.answer, /式は/.test(q.prompt)?[a,b,c].join('×'):a*b*c+(/何こ/.test(q.prompt)?'こ':'cm³'));
          if (kind === 'cylinderVolume') assert.equal(q.answer, a*a*314*b/100+'cm³');
          if (kind === 'percent') assert.equal(parseInt(q.answer), a*b/100);
          if (kind === 'speed') assert.equal(parseInt(q.answer), a/b);
          if (kind === 'inverse') assert.equal(q.answer, String(a*b/c)+(/何cm/.test(q.prompt)?'cm':''));
          if (kind === 'decimalAbacus') {
            assert.equal(q.answer, (10*a+b+(c+(q.diagram.values[3]||0))/10).toFixed(1));
            assert.equal(view.shapeDiagram.children.filter(n => n.type === 'polygon').length, 15);
          }
          if (kind === 'polygonArea' || kind === 'diamondArea') {
            assert.equal(q.answer, (a+(c||0))*b/2+'cm²');
            assert.notDeepEqual(view.shapeDiagram, result.fbDiagram);
          }
          if (kind === 'cases') {
            assert.equal(q.answer, a ? '6通り' : '3通り');
            const pairs = svg => svg.children.filter(n => n.type === 'text' && /^[ABC]{2}$/.test(n.children[0]));
            assert.equal(pairs(view.shapeDiagram).length, 0);
            assert.equal(pairs(result.fbDiagram).length, a ? 6 : 3);
            assert.equal(view.questionCategoryLabel, '場合の数');
          }
        }
      }
      assert.ok(charts >= 2);
      const required = {4:['area','position','decimalAbacus','perpendicular','multiple','sum','difference'],
        5:['polygonArea','diamondArea','triangulate','circle','volume','speed','percent','difference'],
        6:['product','quotient','cylinderVolume','inverse','estimate','cases','ratio','scale']};
      for (const kind of required[grade]) assert.ok(kinds.has(kind), kind);
    });
  }

  check('grade 4 written decimals align place values and restore the decimal quotient', app => {
    const p = profile(app, 4), u = app.curriculumUnit('math.g4.number-calculation');
    for (const [prompt, result, steps] of [['3.48+1.7は？','5.18',['8','11','5']],
      ['6.2-0.85は？','5.35',['5','3','5']], ['7.2÷3は？','2.4',['72','2','6','1','12','4','12','0','2.4']]]) {
      const q = app.genFor(u.id, p, 3, u.questions.find(item => item.prompt === prompt));
      const plan = app.writtenArithmeticPlan(q);
      assert.deepEqual(plan.steps.map(s => s.expect), steps);
      const lines = n => app.writtenArithmeticView(plan, n).lines;
      assert.ok(lines(0).every(l => !l.text.includes(result)));
      assert.ok(lines(steps.length).some(l => l.text.endsWith(result)));
      if (plan.kind !== 'division') {
        const points = lines(0).filter(l => l.tone === 'number').map(l => l.text.indexOf('.'));
        assert.ok(points[0] > 0 && points[0] === points[1]);
      }
    }
  });

  check('two mistakes prompt different hints before the worked solution', app => {
    const p = profile(app, 5), u = app.curriculumUnit('math.g5.geometry-measurement');
    const q = app.genFor(u.id, p, 4, u.questions.find(item => item.prompt.includes('上底')));
    assert.equal(quiz(app, q).hasAttemptNotice, false);
    assert.ok(q.choices.includes('20cm²'));
    for (const question of [/直角/, /2つ合わせ/]) {
      app.submit('20cm²');
      const view = app.renderVals();
      assert.equal(app.state.screen, 'quiz');
      assert.match(view.attemptNotice, question);
      assert.ok(!view.attemptNotice.includes(q.answer));
      assert.equal(view.fbDiagram, null);
    }
    app.submit(q.answer);
    assert.equal(app.state.screen, 'feedback');
    assert.equal(app.state.lastResult.points, 0.25);
    assert.ok(app.renderVals().fbDiagram);
  });

  check('grade 1 clock, quantity and order questions have usable figures in placement and practice', app => {
    const p = profile(app, 1);
    const samples = new Map();
    for (let i = 0; i < 120; i++) {
      const q = app.genFor(i % 2 ? 'math.g1.clock' : 'math.g1.kazu', p, 1);
      for (const flag of ['isClock', 'isCount', 'isOrder']) if (q[flag]) samples.set(flag, q);
    }
    assert.equal(samples.size, 3);
    for (const q of samples.values()) {
      app.setState({ screen: 'calib', calib: { items: [{ q, choices: q.choices }], idx: 0 } });
      for (const view of [app.renderVals(), quiz(app, q)]) {
        if (q.isClock) {
          assert.equal(view.clockDiagram.children.filter(n => n.type === 'text').length, 12);
          assert.equal(geometry(view.clockDiagram, 'data-tick').length, 60);
          const hands = geometry(view.clockDiagram, 'data-hand');
          assert.equal(hands.find(n => n.props['data-hand'] === 'hour').props.transform, 'rotate(' + (q.h % 12 * 30) + ')');
          assert.equal(hands.find(n => n.props['data-hand'] === 'minute').props.transform, 'rotate(0)');
          assert.doesNotMatch(view.clockAskLabel, /\d/);
          assert.ok(view.clockAria.includes(String(q.h)));
        } else {
          assert.equal(view.measureRows[0]?.cells.length, q.isCount ? q.count : q.oc);
          if (q.isOrder) {
            const cells = view.measureRows[0].cells;
            assert.equal(cells.filter(cell => cell.style.includes('#f2a03d')).length, 1);
            assert.ok(cells[q.od === 'ひだり' ? q.op - 1 : q.oc - q.op].style.includes('#f2a03d'));
          }
        }
      }
    }
  });

  check('clock feedback counts from 12, moves both hands, and handles the 12 to 1 boundary', app => {
    const p = profile(app, 2);
    for (const m of [5, 15, 30, 40, 55]) {
      const answer = '12じ' + app.minuteText(m);
      const q = { ...app.genFor('math.g2.clock', p, 4), isClock: true, h: 12, m, ask: 'both', answer,
        explanation: app.clockExplain(12, m, 'both', answer) };
      const view = quiz(app, q);
      assert.match(view.clockAria, /12 と 1 の間/);
      assert.doesNotMatch(view.clockAskLabel, /[0-9]/);
      assert.equal(geometry(view.clockDiagram, 'data-minutes').length, 0);
      assert.equal(view.fbDiagram, null);
      const hands = geometry(view.clockDiagram, 'data-hand');
      assert.equal(hands.find(n => n.props['data-hand'] === 'hour').props.transform, 'rotate(' + m / 2 + ')');
      assert.equal(hands.find(n => n.props['data-hand'] === 'minute').props.transform, 'rotate(' + m * 6 + ')');
      assert.match(q.explanation, /12 と 1 の あいだ/);
      assert.ok(q.explanation.includes(Array.from({length:m/5}, (_,i) => 5*(i+1)).join('、')));
      for (const correct of [true, false]) {
        const result = feedback(app, q, correct);
        assert.equal(result.showExplanation, true);
        assert.equal(geometry(result.fbDiagram, 'data-minutes')[0].props['data-minutes'], m);
      }
    }
  });

  check('clock levels build from hours to individual ticks, elapsed time and seconds', app => {
    for (const grade of [1, 2, 3]) {
      const p = profile(app, grade), cases = new Map();
      for (let i = 0; i < 450; i++) {
        const stage = i % 5 + 1, q = app.genFor('math.g' + grade + '.clock', p, stage);
        if (q.isClock) {
          if (grade === 1 && stage === 1) assert.equal(q.m, 0);
          if (q.m % 5) {
            assert.ok(grade >= 2 && stage >= 4);
            const start = Math.floor(q.m / 5) * 5;
            assert.ok(q.explanation.includes(start + '＋' + q.m % 5 + '＝' + q.m));
            assert.equal(q.answer, q.h + 'じ' + app.minuteText(q.m));
            cases.set('ticks', q);
          }
        }
        if (q.subtype === 'elapsed-cross-hour') {
          const { hour, start, end } = q.interval;
          assert.equal(q.answer, (60 - start + end) + '分');
          assert.ok(q.prompt.includes(hour+'時'+start+'分') && q.prompt.includes((hour+1)+'時'+end+'分'));
          cases.set('elapsed', q);
        }
        if (q.subtype === 'minute-second-convert') {
          assert.equal(grade, 3);
          const [,m,s] = q.prompt.match(/(\d+)分(\d+)秒/);
          assert.equal(q.answer, (Number(m)*60 + Number(s)) + '秒');
          cases.set('seconds', q);
        }
      }
      if (grade === 1) assert.equal(cases.size, 0);
      else {
        const q = cases.get('ticks'), interval = cases.get('elapsed');
        assert.ok(q && interval);
        assert.match(quiz(app, q).clockAria, /[1-4] 目盛り進んだ位置/);
        assert.equal(quiz(app, interval).fbDiagram, null);
        const labels = feedback(app, interval, true).fbDiagram.children.filter(n=>n.type==='text').map(n=>n.children[0]);
        assert.ok(labels.includes((interval.interval.hour+1)+':00'));
        assert.ok(labels.includes((60-interval.interval.start)+'分') && labels.includes(interval.interval.end+'分'));
        assert.equal(cases.has('seconds'), grade === 3);
      }
    }
  });

  check('shape diagrams reflect the measurements and reserve constructions for feedback', app => {
    const cases = new Map();
    for (const grade of [1, 2, 3]) {
      const p = profile(app, grade);
      for (let i = 0; i < 360; i++) {
        const q = app.genFor('math.g' + grade + '.shape', p, i % 5 + 1);
        const key = q.subtype === 'shape-cut' ? 'cut' : q.radius ? 'radius' : q.diameter ? 'diameter'
          : q.sides ? 'sides' : q.subtype === 'box-edges' ? 'dimensions' : q.figureKind;
        assert.ok(key && q.explanation, q.prompt);
        if (cases.has(key)) continue;
        cases.set(key, q);
        const initial = quiz(app, q).shapeDiagram;
        const solved = feedback(app, q, false).fbDiagram;
        assert.equal(solved?.type, 'svg', q.prompt);
        if (key === 'join') {
          assert.equal(initial, null);
          assert.equal(solved.children.filter(n => n.type === 'polygon').length, 2);
          continue;
        }
        assert.equal(initial?.type, 'svg', q.prompt);
        assert.ok(initial.props['aria-label']);
        const texts = svg => svg.children.filter(n => n.type === 'text').map(n => n.children[0]);
        if (key === 'cut') {
          assert.equal(initial.children.filter(n => n.type === 'polygon').length, 1);
          assert.equal(solved.children.filter(n => n.type === 'polygon').length, 2);
        }
        if (key === 'radius' || key === 'diameter') {
          assert.deepEqual(texts(initial), [q[key] + 'cm']);
          assert.ok(texts(solved).includes(q.answer));
        }
        if (key === 'sides') assert.equal(texts(solved).reduce((sum, x) => sum + parseInt(x), 0)+'cm', q.answer);
        if (key === 'dimensions') {
          assert.equal(geometry(initial, 'data-edge').length, 12);
          assert.equal(geometry(initial, 'strokeDasharray').length, 3);
          assert.equal(geometry(solved, 'data-edge').filter(n => n.props.strokeWidth === 6).length, 4);
        }
        if (key === 'vertices') assert.equal(solved.children.filter(n => n.type === 'circle').length, 8);
        if (['equilateral','isosceles'].includes(key)) {
          assert.equal(geometry(initial, 'data-equal-side').length, key === 'equilateral' ? 3 : 2);
        }
      }
    }
    for (const key of ['join','cut','vertices','dimensions','sides','radius','diameter','equilateral','isosceles']) {
      assert.ok(cases.has(key), key);
    }
  });

  check('arithmetic explanations use intermediate steps and division groups match the question', app => {
    assert.match(app.explainMentalCalculation(8,5,'+'), /8 \+ 2 = 10.*10 \+ 3 = 13/);
    assert.match(app.explainMentalCalculation(13,7,'-'), /13 - 3 = 10.*10 - 4 = 6/);
    assert.match(app.explainMentalCalculation(30,9,'-'), /10 - 9 = 1.*20 \+ 1 = 21/);
    assert.match(app.explainMentalCalculation(70,60,'+'), /7 \+ 6 = 13.*130/);
    assert.match(app.explainMultiplicationFact(7,6), /7 × 5 = 35.*35 \+ 7 = 42/);
    const addition = { topic: 'add', grade: 1, explanation: app.explainMentalCalculation(8,5,'+') };
    assert.equal(app.explanationRich(addition).length, 3);
    assert.ok(app.explanationRich(addition).every(node => node.type === 'div'));
    const p = profile(app, 3), modes = new Set();
    for (let i = 0; i < 40; i++) {
      const q = app.genFor('math.g3.div', p, 1);
      const groups = quiz(app, q).mulGroups;
      assert.equal(q.n / q.d, Number(q.answer));
      assert.equal(groups.length, q.byGroup ? Number(q.answer) : q.d);
      assert.ok(groups.every(g => g.cells.length === (q.byGroup ? q.d : Number(q.answer))));
      modes.add(!!q.byGroup);
    }
    assert.equal(modes.size, 2);
  });

  check('early story choices only use learned operations and never require negative results', app => {
    for (const op of ['＋', '−']) {
      for (let a = 3; a <= 12; a++) for (let b = 2; b <= (op === '＋' ? 9 : a-1); b++) {
        const choices = app.storyEquationChoices(a,b,op);
        assert.ok(choices.includes(a + op + b));
        const values = choices.map(text => {
          const [,left,sign,right] = text.match(/^(\d+)([＋−])(\d+)$/);
          return Number(left) + (sign === '＋' ? 1 : -1) * Number(right);
        });
        assert.equal(new Set(values).size, 4, choices.join(', '));
        assert.ok(values.every(n => n >= 0));
      }
    }
  });

  check('grade 3 fractions and decimals have four mathematically different choices', app => {
    const p = profile(app, 3);
    const variants = new Set(), topLevel = new Set();
    for (let i = 0; i < 600; i++) {
      const stage = i % 5 + 1, q = app.genFor('math.g3.frac', p, stage);
      const values = q.choices.map(text => {
        const [numerator,denominator='1'] = text.split('/');
        return Number(numerator) / Number(denominator);
      });
      assert.ok(values.every(Number.isFinite));
      assert.equal(new Set(values).size, 4, q.choices.join(', '));
      if (stage === 1) variants.add(q.fd + '/' + q.firstColored);
      if (stage === 5) topLevel.add(app.genFor('math.g3.kazu', p, stage).prompt);
    }
    assert.ok(variants.size >= app.stageEvidenceRequired(1).attempts);
    assert.ok(topLevel.size >= app.stageEvidenceRequired(5).attempts);
  });

  check('grade 2 fraction diagrams shade exactly the part in the question', app => {
    const p = profile(app, 2);
    const positions = new Set(), firstStage = new Set();
    for (let i = 0; i < 100; i++) {
      const q = app.genFor('math.g2.frac', p, i % 5 + 1);
      if (q.subtype === 'frac-quantity') {
        const groups = quiz(app, q).mulGroups;
        assert.equal(groups.length, q.groupCount);
        assert.ok(groups.every(group => group.cells.length === parseInt(q.answer)));
        continue;
      }
      const cells = quiz(app, q).measureRows[0].cells;
      assert.equal(cells.length, q.fd);
      assert.deepEqual(cells.map((cell,j) => cell.style.includes('#d64f8e') ? j : -1).filter(j => j >= 0), [q.firstColored]);
      positions.add(q.firstColored);
      if (i % 5 === 0) firstStage.add(q.answer);
    }
    assert.ok(positions.size > 1);
    assert.deepEqual(firstStage, new Set(['1/2','1/4']));
  });

  check('support diagrams follow the presented level and omit blank frames', app => {
    const p = profile(app, 1);
    p.unitStats['math.g1.add'].level = 4;
    const q = app.genFor('math.g1.add', p, 1);
    assert.equal(quiz(app, q).isAddViz, true);
    for (const id of ['math.g1.add', 'math.g2.sub']) {
      for (let i = 0; i < 80; i++) {
        const item = app.genFor(id, p, 2);
        if (item.prompt.includes('□')) assert.equal(quiz(app, item).isAddViz, false);
      }
    }
  });

  check('grade 3 kanji practise current targets and keep later kanji out of choices', app => {
    const p = profile(app, 3);
    const learned = new Set(app.kanjiCurriculumEntries().filter(e => e.g <= 3).map(e => e.k));
    for (let level = 1; level <= 5; level++) {
      let current = 0;
      for (let i = 0; i < 180; i++) {
        const q = app.genFor('japanese.g3.kokugo', p, level);
        if (q.subtype === 'kanji-picture') continue;
        assert.equal(q.kanjiGrade, 3, q.prompt);
        current++;
        for (const word of [q.word, ...q.choices]) {
          for (const ch of word.match(/\p{Script=Han}/gu) || []) assert.ok(learned.has(ch), word);
        }
      }
      assert.ok(current > 0);
    }
  });

  for (const id of ['math.g2.money', 'math.g3.money', 'social.g3.shakai', 'science.g3.rika', 'integrated.g3.sougou']) {
    check(id + ' has varied, answerable practice at each level', app => {
      const p = profile(app, app.curriculumUnit(id).grade);
      for (const stage of id.endsWith('.money') ? [1, 2, 4] : [1, 2, 3, 4, 5]) {
        const prompts = new Map();
        for (let i = 0; i < 120; i++) {
          const q = app.genFor(id, p, stage);
          assert.equal(new Set(q.choices).size, 4, q.prompt);
          assert.ok(q.choices.includes(q.answer) && q.explanation, q.prompt);
          if (!id.endsWith('.money')) assert.ok(q.activityPrompt, q.prompt);
          if (prompts.has(q.prompt)) assert.equal(prompts.get(q.prompt), q.answer);
          prompts.set(q.prompt, q.answer);
        }
        assert.ok(prompts.size >= app.stageEvidenceRequired(stage).attempts, 'level ' + stage + ': ' + prompts.size);
      }
    });
  }
}
