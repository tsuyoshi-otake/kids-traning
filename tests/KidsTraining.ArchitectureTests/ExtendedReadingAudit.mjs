import assert from 'node:assert/strict';

export function auditExtendedReading(Component,observe,violated){
  const run=(name,test)=>{
    try{test();observe(name);}
    catch(error){violated(name,error.message,error.stack);}
  };
  const app=new Component();
  app.props||={};
  app.state.settings={...app.defaultSettings(),preferSchoolGrade:true};
  const profile=g=>app.ensureLearningProfile({grade:g,name:'読解'+g,xp:0,stars:0,mastery:{}});
  for(let g=1;g<=12;g++)run('extended reading texts, original clues and paragraphs in grade '+g,()=>{
    const p=profile(g),unit=app.curriculumUnit(app.readingUnitId(g));
    app.setState({profiles:[p],profileIdx:0,screen:'start'});
    const rows=g<=3?app.primaryExtendedReading().filter(r=>r.g===g):unit.questions.filter(q=>q.reading);
    const lengths=[],skills=new Set(),texts=new Set();
    let multi=0;
    for(const stage of app.unitStages(unit)){
      const set=rows.filter(r=>(r.s??r.stage)===stage);
      assert.ok(set.length>=(g<=3?4:3),unit.id+'/'+stage);
      if(g>=4)assert.ok(new Set(set.map(r=>r.answer)).size>=3);
      for(const row of set){
        const q=g<=3?{grade:g,unitId:unit.id,topic:'dokkai',passageGrade:g,readingStage:stage,
          prompt:row.t+'\nもんだい： '+row.q,answer:row.a,choices:[row.a,...row.c],explanation:row.e,
          reading:{depth:row.depth,focus:row.focus}}:app.genFor(unit.id,p,stage,row);
        const text=row.t||q.prompt.slice(0,q.prompt.lastIndexOf('\n'));
        assert.ok(!texts.has(text),text);
        texts.add(text);
        lengths.push(text.replace(/\s/g,'').length);
        assert.equal(new Set(q.choices.map(c=>c.replace(/\s/g,''))).size,4,q.prompt);
        assert.ok(q.choices.includes(q.answer)&&q.explanation.length>=12,q.prompt);
        assert.ok([1,2,3].includes(q.reading.depth));
        skills.add(q.reading.focus);
        if(text.includes('\n\n')){
          ++multi;
          const rich=app.promptRich(q);
          assert.equal(rich.props.className,'kt-reading-passage');
          assert.equal(rich.children[0].children.filter(n=>n?.props?.className==='kt-reading-paragraph').length,
            text.split('\n\n').length,q.prompt);
          assert.equal(rich.children.at(-1).props.className,'kt-reading-question');
        }
        const quiz=app.problemDiagram(q,false),solved=app.workedDiagram(q);
        assert.ok(quiz&&solved,q.prompt);
        if(g<=3)continue;
        assert.equal(quiz.props['data-diagram'],'passage');
        const guide=q.reading,aria=quiz.props['aria-label'];
        assert.ok(aria.includes(guide.first)&&aria.includes(guide.second),aria);
        assert.ok(!aria.includes(guide.link),q.prompt);
        assert.ok(solved.props['aria-label'].includes(guide.link),q.prompt);
        assert.deepEqual(app.problemDiagram({...q,answer:'',explanation:'',reading:{...guide,link:'見せない'}},false),quiz);
        const model=app.learningActivity(q,0);
        assert.ok(model?.actions.some(a=>a.label==='2段落'));
        assert.ok(app.learningActivity(q,2).guide);
      }
    }
    assert.ok(skills.size>=4);
    assert.ok(multi>=(g<=3?8:15));
    assert.ok(Math.max(...lengths)>Math.min(...lengths)+25);
  });
  run('short inference and long literal recall can move in opposite directions',()=>{
    const long={prompt:'長い文章の手がかり。'.repeat(13),reading:{focus:'detail',depth:1}};
    const deep={prompt:'なぜだろう？',reading:{focus:'reason',depth:3}};
    const record=(readLong,readDeep)=>({attempts:4,independent:2,readingHistory:
      [long,long,deep,deep].map((row,i)=>({...row.reading,item:'v'+i,long:i<2,correct:i<2?readLong:readDeep}))});
    const a=app.readingPlan(record(false,true)),b=app.readingPlan(record(true,false));
    assert.deepEqual([a.length,a.depth],[-1,1]);
    assert.deepEqual([b.length,b.depth],[1,-1]);
    assert.deepEqual(a.weak,['detail']);
    assert.deepEqual(b.weak,['reason']);
    const base={...long,reading:{...long.reading,focus:'reason'}};
    assert.equal(app.readingOrder([base,deep],a,2)[0],deep);
    assert.equal(app.readingOrder([base,deep],b,2)[0],base);
    assert.equal(app.readingOrder([long,deep],a,2)[0],long);
    assert.equal(app.readingOrder([long,deep],b,2)[0],deep);
    assert.equal(app.readingPlan({attempts:3,independent:0}),null);
    assert.deepEqual(app.readingHistory([null,{},'x',{...a,item:'raw passage'}]),[]);
  });
  run('reading evidence follows the owning profile and survives only valid history',()=>{
    const desc=Object.getOwnPropertyDescriptor(globalThis,'localStorage'),storage=new Map();
    Object.defineProperty(globalThis,'localStorage',{configurable:true,writable:true,value:{
      getItem:key=>storage.get(key)??null,setItem:(key,value)=>storage.set(key,String(value))}});
    try{
      const p=profile(5),sibling=profile(5),id=app.readingUnitId(5),unit=app.curriculumUnit(id);
      app.setState({profiles:[p,sibling],profileIdx:0,screen:'start'});
      const item=unit.questions.find(row=>row.reading?.focus==='feeling');
      const q=app.genFor(id,p,item.stage,item);
      q.sessionRole='target';
      app.recordEvidence(p,q,'assisted',0);
      const stat=p.unitStats[id];
      assert.equal(stat.readingHistory.length,1);
      assert.equal(stat.readingHistory[0].correct,false);
      assert.equal(stat.readingHistory[0].focus,'feeling');
      assert.equal(app.unitReviewPage(p).profile.units.length,0);
      const run={id,stage:item.stage,prior:new Map()};
      // Two misses on feelings and two independent detail answers. Preserve
      // the stage, but offer an unseen passage on the more difficult skill.
      const attempts=unit.questions.filter(r=>r.stage===item.stage&&r.reading?.focus==='feeling').slice(0,2)
        .concat(unit.questions.filter(r=>r.stage===item.stage&&r.skill==='quote-exactly').slice(0,2));
      for(const row of attempts)app.recordUnitAttempt(run,app.genFor(id,p,item.stage,row),!row.reading);
      const page=app.unitReviewPage(p).profile.units[0];
      assert.equal(page.attempts,4);
      assert.deepEqual(app.readingPlan(page).weak,['feeling']);
      for(let i=0;i<8;i++){
        const practice=app.unitPracticeSet(unit,item.stage);
        assert.equal(practice[0].reading?.focus,'feeling');
        assert.ok(!attempts.some(row=>row.prompt===practice[0].prompt));
        assert.ok(practice.every(row=>row.unitId===id&&row.difficulty===item.stage));
      }
      const progress=sibling.unitStats[id]=Object.assign(app.blankUnitStat(),{
        attempts:4,independent:2,readingHistory:page.readingHistory,level:item.stage});
      const session={activeTargetTopic:id,targetAsked:0,targetIndependent:0,supportTopics:{},
        questionCounts:{},lastQuestionKey:'',questions:[],idx:0};
      const next=app.generateSessionQuestion(sibling,session,'target');
      assert.equal(next.reading?.focus,'feeling');
      assert.ok(!attempts.some(row=>row.prompt===next.prompt));
      assert.equal(progress.level,item.stage);
      for(let i=0;i<26;i++)app.recordUnitAttempt(run,q,i%2===1);
      const stored=app.unitReviewPage(p).profile.units[0];
      assert.equal(stored.readingHistory.length,24);
      assert.equal(stored.readingHistory.at(-1).correct,true);
      assert.match(app.readingGoal(stored,5),/気持ち/);
      assert.ok(!storage.get(app.unitReviewKey()).includes(q.prompt.slice(0,10)));
      assert.equal(app.unitReviewPage(sibling).profile.units.length,0);
      assert.equal(stat.readingHistory.length,1);
      assert.deepEqual(app.normalizeUnitStat(stat).readingHistory,stat.readingHistory);
      p.progressResetAt=1;
      assert.equal(app.unitReviewPage(p).profile.units.length,0);
      assert.equal(app.readingSample({...q,unitId:'math.g5.fractions'},true),null);
    }finally{
      if(desc)Object.defineProperty(globalThis,'localStorage',desc);
      else delete globalThis.localStorage;
    }
  });
}
