import assert from 'node:assert/strict';

function create(Component, grade, name='計画') {
  const app = new Component();
  app.props = {};
  const p = app.ensureLearningProfile({grade, name, stars:7, xp:15, mastery:{}});
  app.setState({profiles:[p], profileIdx:0, screen:'start', muted:true,
    settings:{...app.defaultSettings(),schoolGrade:grade,preferSchoolGrade:true}});
  return app;
}

function checkFirstError(Component) {
  const a = create(Component, 5, '割合');
  const p = a.curP(), u = a.curriculumUnit('math.g5.rate-statistics');
  const questions = u.questions.filter(it=>it.stage===3 && it.skill==='percent-part')
    .slice(0,2).map(it=>({...a.genFor(u.id,p,3,it),sessionRole:'target'}));
  const session = {...a.buildSession(p,1),idx:0,questions,activeTargetTopic:u.id};
  a.setState({...a.freshQ(),session,screen:'quiz'});
  for (let i=0; i<2; i++) {
    const wrong = i===0 ? '20人' : '25人';
    assert.ok(a.cur().choices.includes(wrong));
    a.submit(wrong);
    assert.equal(a.state.firstReason,'conditions');
    if(i===1) {
      const checkpoint = a.checkpointState();
      assert.equal(checkpoint.firstReason,'conditions');
      assert.ok(a.saveLearningCheckpoint(true));
      a.setState({firstReason:'',session:null,screen:'start'});
      assert.ok(a.restoreLearningCheckpoint());
      assert.equal(a.state.firstReason,'conditions');
    }
    a.submit(a.cur().answer);
    assert.equal(a.state.lastResult.helped,true);
    assert.equal(a.readLearningHistory().at(-1).diagnosis,'conditions');
    if(i===0) {
      session.idx=1;
      a.setState({...a.freshQ(),lastResult:null,session,screen:'quiz'});
      assert.equal(a.state.firstReason,'');
    }
  }
  assert.equal(a.foundationForResult(a.state.lastResult)?.[0], 'もとにする量');
  assert.equal(a.validFirstReason('forged value'),'');
  a.clearLearningCheckpoint();
}

// The regular question sampler does not visit these supplemental banks.
function checkStudioReadings(app) {
  const plain = node => {
    if (typeof node === 'string') return node;
    if (Array.isArray(node)) return node.map(plain).join('');
    return node?.type === 'ruby' ? '' : plain(node?.children || []);
  };
  // Some newly added short forms also prefix existing words for clock time.
  for (const [word,reading] of [['開始時刻','かいしじこく'],['出発時刻','しゅっぱつじこく'],['八分音符','はちぶおんぷ']]) {
    const annotated=app.gradeText(7,word);
    assert.equal(plain(annotated),'');
    assert.ok(JSON.stringify(annotated).includes(reading),word);
  }
  function check(value, grade) {
    if (typeof value === 'string') {
      assert.doesNotMatch(plain(app.gradeText(grade, value)), /[一-龯々]/, value);
    } else if (value && typeof value === 'object') {
      for (const nested of Object.values(value)) check(nested, grade);
    }
  }
  for (let grade=1;grade<=9;grade++) {
    check(app.englishSpeakingLessons(grade), grade);
    check(app.responseStudioBank(grade), grade);
    check(app.writingStudioLessons(grade), grade);
    if (grade >= 7) {
      check(app.practicalCourses(grade), grade);
      check(app.examPapers(grade), grade);
    }
  }
}

export function auditStudyPlanning(runtime) {
  checkStudioReadings(runtime);
  const Component=runtime.constructor;
  const descriptor=Object.getOwnPropertyDescriptor(globalThis,'localStorage'), values=new Map();
  const storage={getItem:k=>values.get(k)??null,setItem:(k,v)=>values.set(k,String(v)),removeItem:k=>values.delete(k)};
  Object.defineProperty(globalThis,'localStorage',{configurable:true,value:storage});
  const realNow=Date.now;
  let now=new Date(2026,11,1,10).getTime();
  Date.now=()=>now;
  try {
    for(let g=1;g<=12;g++) {
      values.clear();
      const app=create(Component,g);
      const units=app.curriculumCatalog().filter(u=>u.grade===g);
      if(g<=3)for(const entry of units)assert.doesNotMatch(app.studyUnitLabel(entry),/[一-龯々]/);
      const u=units[1],stage=app.unitStages(u)[0];
      const goal={stage,date:app.studyDay(new Date(now+2*86400000)),goal:90};
      assert.ok(app.renderVals().studyEntry);
      app.openStudio();
      assert.equal(app.state.studioGrade,g);
      assert.ok(app.renderVals().studio);
      assert.ok(Object.hasOwn(app.studyModes(g),g<=6?'discovery':'exam'));
      app.openStudio('plan',g);
      assert.equal(app.changeStudyTarget(u.id,{...goal,date:'2026-02-30'}),false);
      assert.equal(app.changeStudyTarget(u.id,{...goal,goal:101}),false);
      assert.equal(app.changeStudyTarget(u.id,{...goal,skill:'invalid'}),false);
      assert.ok(app.changeStudyTarget(u.id,goal));
      assert.ok(app.renderVals().studio);
      const restored=create(Component,g);
      const task=restored.studyRecommendations(g)[0];
      assert.equal(task.id,u.id);
      assert.equal(task.days,2);
      assert.equal(task.phase,'直前確認');
      const week=restored.studyAgenda([task]);
      assert.equal(week.length,3);
      assert.equal(week.at(-1).day,goal.date);
      assert.equal(week.at(-1).sets[0].step,'解き直し');
      assert.equal(create(Component,g,'別の人').studyPlan().targets[u.id],undefined);
      const stats=JSON.stringify(app.curP());
      assert.equal(app.recordStudyResult(g,u.id,stage,false),true);
      assert.equal(app.studyRecommendations(g)[0].missed,true);
      assert.equal(JSON.stringify(app.curP()),stats);
      assert.equal(app.openStudyUnit(u.id,stage),true);
      assert.equal(app.state.screen,'quiz');
      assert.equal(app.cur().unitId,u.id);
      assert.equal(app.cur().difficulty,stage);
      assert.ok(app.state.session.unitPractice);
      app.finishScoredQuestion(app.cur(),0,{});
      assert.equal(app.studyPlan().results[u.id].length,2);
      assert.equal(app.curP().stars,7);
      assert.equal(app.curP().xp,15);
      assert.equal(app.curP().unitStats[u.id].attempts,0);
      for(let i=0;i<16;i++)app.recordStudyResult(g,u.id,stage,true);
      assert.equal(app.studyPlan().results[u.id].length,12);
      assert.ok(app.applyLearningReset('history'));
      assert.ok(app.studyPlan().targets[u.id]);
      assert.deepEqual(app.studyPlan().results,{});
      assert.ok(app.applyLearningReset('full'));
      assert.deepEqual(create(Component,g).studyPlan().targets,{});
      app.state.settings.topics={...app.state.settings.topics,[u.topicId]:false};
      assert.ok(!app.studyRecommendations(g).some(r=>r.id===u.id));
    }
    values.clear();
    checkFirstError(Component);
    const senior=create(Component,12);
    const subjects=senior.curriculumCatalog().filter(u=>u.grade===12&&u.subjectId==='math').slice(0,2);
    assert.equal(subjects.length,2);
    for(const [i,unit] of subjects.entries()) {
      const {stage,skill}=unit.questions[0];
      const target={stage,skill,date:'2026-12-21',goal:80};
      assert.equal(senior.changeStudyTarget(unit.id,{...target,mock:-1}),false);
      assert.ok(senior.changeStudyTarget(unit.id,{...target,mock:i?0:85}));
      assert.equal(senior.recordStudyResult(12,unit.id,stage,false,'outside'),false);
    }
    const selected=create(Component,12).studyRecommendations(12).filter(r=>r.target);
    assert.equal(selected[0].id,subjects[1].id);
    const agenda=senior.studyAgenda(selected);
    assert.equal(agenda.length,7);
    assert.ok(agenda.every(day=>day.sets.length===1));
    assert.notEqual(agenda[0].sets[0].row.id,agenda[1].sets[0].row.id);
    senior.openStudio('plan',12);
    const r=selected[0];
    assert.ok(senior.openStudyUnit(r.id,r.stage,false,r.target.skill,true));
    assert.equal(senior.introLessonOpen(),true);
    assert.equal(senior.state.session.unitPractice.example,senior.cur());
    const app=create(Component,7);
    const u=app.curriculumUnit('math.g7.linear-equations');
    app.openStudio('plan',7);
    assert.equal(app.openStudyUnit(u.id,3,false,'linear-two-step'),true);
    assert.ok(app.state.session.questions.every(q=>q.skill==='linear-two-step'));
    const other=create(Component,8);
    storage.setItem=()=>{throw Error('quota');};
    assert.equal(other.changeStudyTarget(u.id,{stage:3,goal:85}),false);
    assert.equal(other._studyStorageError,true);
    assert.equal(senior.applyLearningReset('full'),false);
    assert.equal(Object.keys(create(Component,12).studyPlan().targets).length,2);
    const reset=create(Component,12);
    reset.curP().progressResetAt=now;
    assert.deepEqual(reset.studyPlan().targets,{});
    assert.deepEqual(reset.studyPlan().results,{});
  } finally {
    Date.now=realNow;
    if(descriptor)Object.defineProperty(globalThis,'localStorage',descriptor);
    else delete globalThis.localStorage;
  }
}
