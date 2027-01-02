import assert from 'node:assert/strict';

// Exercise the exported runtime. No learner history or network I/O is needed.
export function auditPracticeReview(Component, observe, violated, corpus) {
  const check = (label, run) => {
    const app=new Component();
    app.props ||= {};
    app.state.settings={...app.defaultSettings(),preferSchoolGrade:true};
    app.recordLearningHistory=()=>{};
    const name='individual practice: '+label;
    observe(name);
    try { run(app); } catch(error) { violated(name,error.message,error.stack); }
  };
  const learner=(app,grade)=>{
    const p=app.ensureLearningProfile({name:'テスト',grade,mastery:{}});
    app.setState({profiles:[p],profileIdx:0,screen:'start',session:null});
    return p;
  };
  const session=(id)=>({activeTargetTopic:id,targetTopics:[id],questions:[],idx:0,correct:0,
    questionCounts:{},lastQuestionKey:'',reviewTopics:[],targetAsked:0,targetIndependent:0,rolePlan:['target','exit']});

  check('all authored stages and lower reading levels have distinct items',app=>{
    const p=learner(app,1);
    app.genFor('japanese.g1.dokkai',p,1);
    for(let grade=1;grade<=3;grade++)for(let stage=1;stage<=5;stage++){
      const pool=app._readingPassages.filter(item=>item.g===grade&&item.s===stage);
      assert.ok(new Set(pool.map(item=>item.t)).size>=8,grade+'/'+stage);
      for(const item of pool){
        assert.equal(new Set([item.a,...item.c]).size,4,item.q);
        assert.ok(item.e&&item.q&&item.t);
      }
      observe('distinct reading passages in grade '+grade,pool.length);
    }
    for(const unit of app.curriculumCatalog().filter(u=>u.generatorKey==='curriculum-bank')){
      for(const stage of app.unitStages(unit)){
        const pool=app.curriculumBankPool(unit,stage);
        const prompts=new Set(pool.map(q=>q.prompt.replace(/\s/g,'')));
        assert.equal(prompts.size,pool.length,unit.id+' stage '+stage+' duplicate');
        assert.ok(prompts.size>=6,unit.id+' stage '+stage);
        observe('authored questions in grade '+unit.grade,prompts.size);
        for(const q of pool){
          assert.ok(q.explanation&&q.answer&&q.prompt,unit.id);
          assert.equal(new Set([q.answer,...q.distractors]).size,4,q.prompt);
          if(q.skill)assert.match(q.skill,/^[a-z][a-z0-9-]*$/,q.prompt);
        }
      }
    }
  });

  check('authored retry guidance is staged, read-only and covered by the reading audit',app=>{
    for(let grade=4;grade<=12;grade++){
      const p=learner(app,grade);
      for(const u of app.curriculumCatalog().filter(u=>u.grade===grade&&u.questions.length)){
        for(const item of u.questions){
          const q=app.genFor(u.id,p,item.stage,item);
          if(app.writtenArithmeticPlan(q))continue;
          const before=structuredClone(q);
          for(const wrong of item.distractors){
            const retryHints=[1,2].map(miss=>app.choiceRetryHint(q,wrong,miss)||app.upperRetryHint(q,miss));
            assert.ok(retryHints.every(h=>h.trim()),u.id+' '+q.prompt+' '+wrong);
            assert.notEqual(retryHints[0],retryHints[1],q.prompt);
            assert.ok(retryHints.every(h=>h.length<=80&&!/undefined|NaN|\[object/.test(h)),q.prompt);
            corpus.record({retryHints},{grade,unit:u.id,kind:'retry'});
            observe('grade '+grade+' two-step hints per distractor');
          }
          assert.deepEqual(q,before);
          assert.equal(app.choiceRetryHint(q,item.distractors[0],3),'');
        }
      }
    }
  });

  // A controlled comparison changes only the pending review queue. For each
  // authored item with a peer, hold stage, last question and exposure constant.
  // Isolated examples are counted separately, never as successes.
  for(let grade=4;grade<=12;grade++)check('grade '+grade+' selects a different item for the missed skill',app=>{
    const p=learner(app,grade);
    let eligible=0,matched=0,rotation=0,total=0;
    for(const unit of app.curriculumCatalog().filter(u=>u.grade===grade&&u.questions.length)){
      for(const stage of app.unitStages(unit)){
        const pool=app.curriculumBankPool(unit,stage).map(item=>app.genFor(unit.id,p,stage,item));
        const skills=pool.map(q=>app.practiceSkill(q));
        for(const [index,source] of pool.entries()){
          total++;
          if(!skills[index]||!skills.some((skill,i)=>i!==index&&skill===skills[index]))continue;
          eligible++;
          const s=session(unit.id);
          const stat=p.unitStats[unit.id]={...app.blankUnitStat(),level:stage};
          const q={...source,sessionRole:'review'};
          app.registerSessionQuestion(p,s,q,app.questionIdentity(q),'review');
          app.recordEvidence(p,q,'incorrect',0);
          const baseline=pool[index===0?1:0];
          if(app.practiceSkill(baseline)===skills[index])rotation++;
          const before=structuredClone(stat.practiceReviews);
          const next=app.generateSessionQuestion(p,s,'target');
          assert.equal(next.unitId,unit.id);
          assert.equal(next.difficulty,stage);
          assert.notEqual(next.prompt,source.prompt);
          assert.equal(app.practiceSkill(next),skills[index],unit.id+' '+source.prompt);
          assert.equal(next.practiceStep,'similar');
          assert.equal(stat.attempts,1);
          assert.deepEqual(stat.practiceReviews,before);
          matched++;
        }
      }
    }
    assert.equal(eligible,total,'each stage must have a peer for every skill');
    assert.ok(eligible>0&&matched===eligible&&matched>rotation);
    observe('grade '+grade+' same-skill selection '+matched+'/'+eligible+' vs rotation '+rotation+' (of '+total+' authored)',matched);
  });

  for (const grade of [1,2,3])check('grade '+grade+' generated practice targets missed punctuation',app=>{
    const p=learner(app,grade),id='japanese.g'+grade+'.bun';
    let control=0,matched=0,waited=0;
    for(let i=0;i<90;i++){
      const s=session(id),kind=['stop','comma','speech'][i%3];
      let q;
      for(let draw=0;draw<150;draw++){
        q=app.genFor(id,p,3);
        if(q.punctuation?.kind===kind)break;
      }
      assert.equal(q.punctuation?.kind,kind);
      const stat=p.unitStats[id]={...app.blankUnitStat(),level:3};
      app.registerSessionQuestion(p,s,q,app.questionIdentity(q),'target');
      app.recordEvidence(p,q,['incorrect','assisted','revealed'][i%3],0);
      assert.equal(app.sessionStage(p,id,'target'),3,'one miss keeps the level');
      const baseline=app.genFor(id,p,3);
      if(baseline.punctuation?.kind===kind&&baseline.prompt!==q.prompt)control++;
      const next=app.generateSessionQuestion(p,s,'target');
      assert.notEqual(next.prompt,q.prompt);
      if(next.punctuation?.kind===kind){
        matched++;
        assert.equal(next.practiceStep,'similar');
      }else{
        // A kind from the harder half waits for one success in the easier half.
        assert.equal(q.half??Number(app.curriculumUnit(id).lateSkills[3].includes(app.practiceSkill(q))),1);
        assert.equal(next.half,0);
        app.recordEvidence(p,next,'independent',1);
        const back=app.generateSessionQuestion(p,s,'target');
        assert.equal(back.punctuation?.kind,kind);
        assert.equal(back.practiceStep,'similar');
        waited++;
      }
      assert.equal(stat.practiceReviews.length,1);
    }
    assert.ok(matched+waited===90&&matched>control,'matched '+matched+' waited '+waited+' control '+control);
    observe('grade '+grade+' fresh punctuation practice '+matched+'/90 vs random first draw '+control,matched);
  });

  for(let grade=1;grade<=12;grade++)check('grade '+grade+' resumes a due skill and confirms it the next day',app=>{
    const p=learner(app,grade);
    const u=app.curriculumCatalog().find(unit=>unit.grade===grade&&(grade<=3?unit.topicId==='bun':unit.questions.length));
    const id=u.id,stat=p.unitStats[id],stage=app.unitStages(u)[0];
    stat.level=stage;
    const first=session(id);
    let q;
    for(let draw=0;draw<100;draw++){
      q=app.genFor(id,p,stage,u.questions.find(item=>item.stage===stage));
      if(grade>=4||q.punctuation?.kind==='stop')break;
    }
    const skill=app.practiceCode(q);
    assert.ok(skill,q.prompt);
    app.registerSessionQuestion(p,first,q,app.questionIdentity(q),'target');
    app.recordEvidence(p,q,['assisted','incorrect','revealed'][grade%3],0);
    const saved=JSON.parse(JSON.stringify(p));
    const resumed=app.ensureLearningProfile(saved);
    app.setState({profiles:[resumed],profileIdx:0});
    const restored=resumed.unitStats[id];
    // The similar question is drawn at random. Where a kind has three examples, about one
    // session in 20,000 only finds the missed one: the review then waits for the next session.
    let next,task;
    for(let draw=0;draw<2&&task?.practiceStep!=='similar';draw++){
      assert.equal(app.practicePlan(restored).length,1,q.prompt);
      next=session(id);
      next.reviewTopics=[id];
      task=app.generateSessionQuestion(resumed,next,'review');
    }
    assert.equal(task.practiceStep,'similar',q.prompt);
    assert.equal(app.practiceCode(task),skill);
    assert.notEqual(task.prompt,q.prompt);
    assert.equal(next.reviewTopics.length,0);
    assert.equal(restored.attempts,1);
    app.recordEvidence(resumed,task,'independent',1);
    assert.equal(restored.practiceReviews[0].hits,1);
    assert.equal(app.practicePlan(restored).length,0);
    restored.nextReviewAt=Date.now()-1;
    restored.practiceReviews[0].at-=86400000;
    const tomorrow=session(id);
    tomorrow.reviewTopics=[id];
    const confirmation=app.generateSessionQuestion(resumed,tomorrow,'review');
    assert.equal(confirmation.practiceStep,'confirm');
    assert.equal(app.practiceCode(confirmation),skill);
    app.recordEvidence(resumed,confirmation,'independent',1);
    assert.equal(restored.practiceReviews,undefined);
    assert.equal(stat.attempts,1);
  });

  check('prioritize a repeated miss among due units without starving older reviews',app=>{
    const p=learner(app,5),units=app.curriculumCatalog().filter(u=>u.grade===5&&u.questions.length);
    const [a,b,c]=units.map(u=>u.id);
    const now=Date.now();
    for(const id of [a,b,c])p.unitStats[id].nextReviewAt=now-1000;
    for(const id of [b,c]){
      const q={...app.genFor(id,p,1),sessionRole:'review'};
      app.recordEvidence(p,q,'incorrect',0);
      if(id===c)app.recordEvidence(p,q,'incorrect',0);
    }
    const s=session(a);
    s.reviewTopics=[a,b,c];
    assert.equal(app.sessionTopic(p,s,'review'),c);
    assert.deepEqual(s.reviewTopics,[a,b]);
    p.unitStats[a].nextReviewAt-=7*86400000;
    assert.equal(app.sessionTopic(p,s,'review'),a);
    p.unitStats[b].nextReviewAt=now+86400000;
    assert.equal(app.sessionTopic(p,s,'review'),a);
    assert.deepEqual(s.reviewTopics,[b]);
  });

  check('lower stages, unrelated successes and immediate retries cannot certify recovery',app=>{
    const p=learner(app,4),id='math.g4.geometry-measurement',unit=app.curriculumUnit(id);
    const stat=p.unitStats[id],s=session(id);
    const q={...app.genFor(id,p,1,unit.questions.find(item=>item.diagram?.kind==='area')),sessionRole:'target'};
    const failed={...q,difficulty:3};
    stat.level=3;
    app.setState({session:s});
    app.recordEvidence(p,failed,'revealed',0);
    assert.equal(stat.practiceReviews[0].stage,3);
    app.recordEvidence(p,q,'independent',1);
    assert.equal(stat.practiceReviews[0].hits,0);
    assert.equal(stat.support,undefined);
    const other={...q,diagram:{kind:'angle',values:[90]},skill:'angle-size',prompt:'角の大きさは？'};
    app.recordEvidence(p,other,'independent',1);
    assert.equal(stat.practiceReviews[0].hits,0);
    app.recordEvidence(p,failed,'independent',1);
    assert.equal(stat.practiceReviews[0].hits,1);
    app.recordEvidence(p,failed,'independent',1);
    assert.equal(stat.practiceReviews[0].hits,1);
    app.recordEvidence(p,other,'independent',1);
    assert.equal(app.practicePlan(stat)[0].hits,1);
    app.recordEvidence(p,failed,'independent',1);
    assert.equal(app.practiceQueue(stat).length,0);
    assert.equal(s.correct,6);
    assert.ok(app.questionIdentity(q)===app.questionIdentity({...q,practiceStep:'confirm',skill:'area'}));
  });

  check('recovery remains per learner, bounded and compatible across catalog updates',app=>{
    const p=learner(app,7),id='math.g7.linear-equations';
    const q=app.genFor(id,p,1);
    const stat=p.unitStats[id];
    app.recordPracticeReview(stat,{...q,sessionRole:'calib'},'incorrect',1,100);
    assert.equal(stat.practiceReviews,undefined);
    for(let i=0;i<12;i++){
      const task={...q,sessionRole:'target',skill:'task-'+i,prompt:'item '+i};
      app.recordEvidence(p,task,'incorrect',0);
    }
    assert.equal(stat.practiceReviews.length,6);
    assert.ok(!JSON.stringify(stat.practiceReviews).includes('item '));
    const restored=app.ensureLearningProfile({...structuredClone(p),learningCatalogRevision:'older'});
    assert.deepEqual(restored.unitStats[id].practiceReviews,stat.practiceReviews);
    assert.deepEqual(app.practiceQueue({practiceReviews:[null,{},'bad',...Array(10).fill({hits:-1})]}),[]);
    assert.deepEqual(app.practiceQueue(app.blankUnitStat()),[]);
    assert.deepEqual(app.practiceQueue(learner(app,7).unitStats[id]),[]);
    assert.equal(app.practiceReady({at:100,after:9},7,100+86400000),true);
  });
}
