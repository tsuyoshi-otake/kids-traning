import assert from 'node:assert/strict';

// After repeated misses a learner meets something that helps with the same kind
// of question: an easier one, one it is built on, or a small learning question.
// A lower level alone is no help, because most units put another topic there.
export function auditSkillSupport(runtime) {
  const Runtime=runtime.constructor,apps=[];
  const fold=value=>String(value??'').normalize('NFKC').replace(/\s/g,'');
  const number=value=>fold(value).match(/^[-−]?\d+(?:[.\/]\d+)?/)?.[0];

  function learner(grade,unitId,level) {
    const app=new Runtime();
    apps.push(app);
    app.props={};
    app.sfx=()=>{};
    app.readLearningHistory=()=>[];
    app._timers=0;
    app.scheduleSaves=()=>{};
    const p=app.ensureLearningProfile({name:'learner',grade,stars:0,xp:0,mastery:{}});
    app.setState({profiles:[p],profileIdx:0,screen:'start',muted:false,
      settings:{...app.defaultSettings(),schoolGrade:grade,preferSchoolGrade:true}});
    app.setState({session:app.buildSession(app.curP(),1)});
    if(unitId)Object.assign(app.curP().unitStats[unitId],{level,evidenceWindow:[],stageAttempts:0});
    return app;
  }
  const draw=(app,unit,stage,wanted,tries=400)=>{
    const pool=unit.generatorKey==='curriculum-bank'?app.curriculumBankPool(unit,stage):null;
    for(let i=0;i<(pool?pool.length:tries);i++){
      const q=app.genFor(unit.id,app.curP(),stage,pool?.[i]);
      if(wanted(q))return q;
    }
    return null;
  };
  const answer=(app,q,outcome,role='target')=>
    app.recordEvidence(app.curP(),{...q,sessionRole:role},outcome,outcome==='independent'?1:0,{userAnswer:''});
  const nextQuestion=(app,unit,role='target')=>{
    app.sessionTopic=()=>unit.id;
    return app.generateSessionQuestion(app.curP(),app.state.session,role);
  };
  const catalog=runtime.curriculumCatalog();
  const memory=unit=>['moji','kokugo','mul','keyboard'].includes(unit.topicId);

  try {
    // Every declared basis is really asked below the kind that rests on it.
    {
      const app=learner(6);
      const declared=app.skillBases(),missing=[];
      for(const [scope,rows] of Object.entries(declared)){
        const units=catalog.filter(unit=>unit.id===scope||unit.topicId===scope&&unit.grade<=3);
        assert.ok(units.length,'unknown unit or topic in the prerequisite table: '+scope);
        const kinds=new Map(units.map(unit=>[unit,app.unitStages(unit).map(stage=>{
          const seen=new Set(),pool=unit.generatorKey==='curriculum-bank'?app.curriculumBankPool(unit,stage):null;
          for(let i=0;i<(pool?pool.length:900);i++)seen.add(app.practiceSkill(app.genFor(unit.id,app.curP(),stage,pool?.[i])));
          return seen;
        })]));
        for(const [kind,bases] of Object.entries(rows))for(const basis of bases)
          if(![...kinds.values()].some(levels=>levels.some((seen,at)=>seen.has(kind)&&levels.slice(0,at).some(below=>below.has(basis)))))
            missing.push(scope+' '+kind+' → '+basis);
      }
      assert.deepEqual(missing,[],'a declared basis never appears on a lower level');
    }

    // Each unit, each level and each kind: where do two misses in a row lead?
    {
      let same=0,basis=0,stay=0;
      for(const unit of catalog){
        const app=learner(unit.grade),stages=app.unitStages(unit);
        for(const stage of stages){
          const pool=unit.generatorKey==='curriculum-bank'?app.curriculumBankPool(unit,stage):null,seen=new Map();
          for(let i=0;i<(pool?pool.length:40);i++){
            const q=app.genFor(unit.id,app.curP(),stage,pool?.[i]),skill=app.practiceSkill(q);
            if(skill&&!seen.has(skill))seen.set(skill,q);
          }
          for(const [skill,q] of [...seen].slice(0,6)){
            const stat=app.curP().unitStats[unit.id]=Object.assign(app.blankUnitStat(),{level:stage});
            answer(app,q,'incorrect');
            assert.equal(app.supportStep(stat,unit),null,unit.id+': one miss does not lower the level');
            answer(app,q,'incorrect');
            const step=app.supportStep(stat,unit),where=unit.id+' L'+stage+' '+skill;
            if(memory(unit)){assert.equal(step,null,where+': a level to remember is no step down');continue;}
            if(!step){stay++;continue;}
            assert.ok(step.stage<stage,where+': the next question is from a lower level');
            const allowed=[skill,...app.skillBases(unit,skill)];
            const code=kind=>app.questionFingerprint(unit.topicId+'|'+kind);
            assert.ok(allowed.some(kind=>code(kind)===step.skill),where+': leads to an unrelated kind');
            const next=nextQuestion(app,unit),kind=app.practiceSkill(next);
            assert.ok(allowed.includes(kind),where+': asked '+kind);
            assert.equal(next.difficulty,step.stage,where+': asked at the level of the step');
            assert.equal(next.practiceStep,'bridge',where+': says that this is a step back to the basics');
            kind===skill?same++:basis++;
            // One correct answer returns to the level that was earned.
            answer(app,next,'independent');
            assert.equal(app.supportStep(stat,unit),null,where+': one correct answer ends the step');
            assert.equal(app.statStage(stat),stage,where+': the earned level is kept');
            assert.equal(nextQuestion(app,unit).difficulty,stage,where+': the earned level returns at once');
          }
        }
      }
      assert.ok(same>150&&basis>40&&stay>150,'kinds with and without an easier step: '+[same,basis,stay]);
    }

    // The kinds that the two learners met.
    {
      const sub=catalog.find(unit=>unit.id==='math.g1.sub'),app=learner(1,sub.id,5),stat=app.curP().unitStats[sub.id];
      const three=draw(app,sub,5,q=>app.practiceSkill(q)==='two-steps');
      answer(app,three,'incorrect');answer(app,three,'revealed');
      const next=nextQuestion(app,sub);
      assert.ok(['two-steps','regroup'].includes(app.practiceSkill(next))&&next.difficulty===4,'three numbers lead to borrowing');
      answer(app,next,'incorrect');
      assert.ok(app.supportStep(stat,sub),'a miss on the easier question keeps the help');
      const ways=catalog.find(unit=>unit.id==='math.g6.ratio-data'),six=learner(6,ways.id,5);
      const q=draw(six,ways,5,item=>six.practiceSkill(item)==='unordered-pairs');
      for(let i=0;i<3;i++)answer(six,q,'incorrect');
      assert.equal(six.supportStep(six.curP().unitStats[ways.id],ways),null,'counting ways has no basis in this unit');
      for(let i=0;i<2;i++){
        const other=nextQuestion(six,ways);
        assert.notEqual(six.practiceSkill(other),'unordered-pairs','a kind missed three times rests for two questions');
        assert.equal(other.difficulty,5,'the level stays');
        answer(six,other,'independent');
      }
      assert.equal(six.practiceSkill(nextQuestion(six,ways)),'unordered-pairs','and then returns');
    }

    // A success in between starts the count again.
    {
      const unit=catalog.find(item=>item.id==='math.g1.sub'),app=learner(1,unit.id,5),stat=app.curP().unitStats[unit.id];
      const q=draw(app,unit,5,item=>app.practiceSkill(item)==='two-steps');
      answer(app,q,'incorrect');
      const other=draw(app,unit,5,item=>app.practiceSkill(item)==='two-steps'&&item.prompt!==q.prompt);
      answer(app,other,'independent');
      answer(app,q,'incorrect');
      assert.equal(app.practiceQueue(stat)[0].misses,1,'an earlier success is not forgotten');
      assert.equal(app.supportStep(stat,unit),null,'one miss after a success does not lower the level');
    }

    // In the mixed part, a kind that stays too hard gives way to another unit.
    {
      const unit=catalog.find(item=>item.id==='math.g6.ratio-data'),app=learner(6,unit.id,5),s=app.state.session;
      const q=draw(app,unit,5,item=>app.practiceSkill(item)==='unordered-pairs');
      Object.assign(s,{mixedClusterTopic:unit.id,mixedClusterLeft:3,followedUp:''});
      answer(app,q,'incorrect','mixed');
      assert.equal(s.followUpTopic,unit.id,'one more chance after the first miss');
      answer(app,q,'incorrect','mixed');answer(app,q,'incorrect','mixed');
      assert.equal(s.mixedClusterLeft,0,'the group ends');
    }

    // Saved progress: the old step is dropped, a damaged one is ignored.
    {
      const unit=catalog.find(item=>item.id==='math.g1.sub'),app=learner(1,unit.id,5);
      const code=app.questionFingerprint('sub|regroup');
      const old=app.normalizeUnitStat({level:5,supportDepth:2,half:1,attempts:9});
      assert.ok(!('supportDepth' in old)&&!old.support&&old.level===5,'progress from the earlier version returns to the earned level');
      const kept=app.normalizeUnitStat({level:5,support:{stage:4,skill:code}});
      assert.deepEqual(kept.support,{stage:4,skill:code},'a step survives a restart');
      for(const support of [null,4,'x',{stage:0,skill:code},{stage:5,skill:code},{stage:3.5,skill:code},{stage:4,skill:'<b>'},{stage:4}]){
        const stat={...app.blankUnitStat(),level:5,support};
        assert.equal(app.supportStep(stat,unit),null,'damaged step: '+JSON.stringify(support));
        assert.equal(app.normalizeUnitStat(stat).support&&app.supportStep(app.normalizeUnitStat(stat),unit)||null,null);
      }
      // A step to a kind that is no longer asked must not stop the session.
      const stat=app.curP().unitStats[unit.id];
      stat.support={stage:4,skill:'zzzzzz'};
      assert.equal(nextQuestion(app,unit).difficulty,5,'an unknown kind returns to the earned level');
      assert.equal(stat.support,undefined);
    }

    // Every kind has a learning question that fits its grade.
    {
      const app=learner(6),without=new Map(),broken=[];
      let cards=0;
      for(const unit of catalog){
        if(['moji','kokugo','mul','keyboard'].includes(unit.topicId))continue;
        for(const stage of app.unitStages(unit)){
          const pool=unit.generatorKey==='curriculum-bank'?app.curriculumBankPool(unit,stage):null;
          for(let i=0;i<(pool?pool.length:300);i++){
            const q=app.genFor(unit.id,app.curP(),stage,pool?.[i]),skill=app.practiceSkill(q),where=unit.id+' '+skill;
            for(const reason of ['concept','calculation','conditions']){
              const card=app.foundationCard(q,reason);
              if(!card){without.set(where,q.prompt);continue;}
              cards++;
              const [title,prompt,right,wrong,why]=card;
              if(card.length!==5||card.some(part=>typeof part!=='string'||!part.trim())||fold(right)===fold(wrong))broken.push(where+' '+card);
              if(fold(prompt)===fold(q.prompt))broken.push(where+': repeats the question');
              if(prompt.length>110||why.length>100||title.length>20)broken.push(where+': too long');
            }
          }
        }
      }
      assert.deepEqual([...without],[],'kinds without a learning question');
      assert.deepEqual([...new Set(broken)],[],'broken learning questions');
      assert.ok(cards>5000);
    }
    // The cards written for one kind do not give its answer away as their own.
    {
      const app=learner(6),clash=new Map(),asked=new Set(catalog.flatMap(unit=>(unit.questions||[]).map(item=>fold(item.prompt))));
      for(const unit of catalog)for(const stage of app.unitStages(unit)){
        const pool=unit.generatorKey==='curriculum-bank'?app.curriculumBankPool(unit,stage):null;
        for(let i=0;i<(pool?pool.length:300);i++){
          const q=app.genFor(unit.id,app.curP(),stage,pool?.[i]),card=app.skillCheck(q,unit.grade,app.practiceSkill(q));
          if(card&&(fold(card[2])===fold(q.answer)||number(card[2])&&number(card[2])===number(q.answer)))
            clash.set(unit.id+' '+app.practiceSkill(q),q.prompt+' / '+card[1]+' → '+card[2]);
          if(card&&asked.has(fold(card[1])))clash.set(card[1],'is a question of its own, so the card would give it away');
        }
      }
      assert.deepEqual([...clash],[],'a learning question has the same answer as the question');
    }

    // The learning question opens after the second miss and has to be answered.
    {
      const elements=node=>Array.isArray(node)?node.flatMap(elements):
        node?.children||node?.props?.children?[node,...[node.children,node.props?.children].flat(9).flatMap(elements)]:[node];
      const buttons=node=>elements(node).filter(item=>item?.type==='button');
      const setup=()=>{
        const unit=catalog.find(item=>item.id==='math.g6.ratio-data'),app=learner(6,unit.id,5),s=app.state.session;
        const pool=app.curriculumBankPool(unit,5).filter(item=>app.practiceSkill(item)==='unordered-pairs');
        const q={...app.genFor(unit.id,app.curP(),5,pool[0]),sessionRole:'target'};
        const show=(question,correct=false)=>{
          s.questions[s.idx]=question;
          app.setState({screen:'feedback',answerCopy:null,lastResult:{q:question,correct,helped:correct,userAns:'',copied:false,points:0}});
        };
        return {unit,app,s,q,show};
      };
      const advances=app=>{const before=app.state.session.idx,screen=app.state.screen;app.next();
        const moved=app.state.session.idx!==before||app.state.screen!==screen;return moved;};
      const {app,s,q,show,unit}=setup(),stat=app.curP().unitStats[unit.id];
      answer(app,q,'incorrect');show(q);
      assert.equal(app.foundationView(app.state.lastResult),null,'nothing after the first miss');
      assert.equal(app.foundationRequired(),false);
      answer(app,q,'incorrect');show(q);
      assert.equal(app.foundationView(app.state.lastResult),null,'the answer is entered first');
      assert.equal(app.foundationRequired(),true);
      const snapshot=()=>JSON.stringify([stat,s.correct,s.targetAsked,s.targetIndependent,app.curP().xp,app.curP().stars]);
      const before=snapshot();
      app.answerCopyDone();
      assert.ok(!app._autoAdvanceTimer,'the screen waits for the learning question');
      let view=app.foundationView(app.state.lastResult);
      assert.equal(buttons(view).length,2,'two choices, already open');
      assert.equal(advances(app),false,'there is no way past it');
      const resumed=JSON.parse(JSON.stringify(app.checkpointState?.()||null));
      assert.ok(resumed,'the screen can be saved');
      buttons(view)[0].props.onClick();
      assert.equal(app.foundationRequired(),true,'a second tap on the last key chooses nothing');
      app._feedbackTapAt-=500;
      buttons(view)[0].props.onClick();
      assert.ok(['right','wrong'].includes(app.state.lastResult.foundation));
      assert.ok(app.justTapped(),'nor does it press the next button');
      assert.equal(app.foundationRequired(),false);
      view=app.foundationView(app.state.lastResult);
      assert.ok(view&&!buttons(view).length,'the reason stays on screen');
      app.scheduleAutoAdvance();
      assert.ok(!app._autoAdvanceTimer,'the learner decides when to go on');
      assert.equal(snapshot(),before,'no score, evidence or history changes');
      assert.equal(s.checked.length,1);
      assert.equal(advances(app),true,'then the lesson goes on');
      // Once per kind and session. Later it is offered, as before.
      answer(app,q,'incorrect');show(q);
      assert.equal(app.foundationRequired(),false,'once per kind in a session');
      assert.equal(buttons(app.foundationView(app.state.lastResult)).length,1,'offered as a button');
      // A learner who stopped here meets the same learning question again.
      app.setState({...resumed,screen:'feedback'});
      assert.equal(app.foundationRequired(),true,'resumed before the learning question was answered');
      assert.equal(buttons(app.foundationView(app.state.lastResult)).length,2);
      // Help counts as a miss, but there is no answer to enter.
      const helped=setup();
      answer(helped.app,helped.q,'assisted');answer(helped.app,helped.q,'assisted');helped.show(helped.q,true);
      assert.equal(buttons(helped.app.foundationView(helped.app.state.lastResult)).length,2,'open at once after a helped answer');
      helped.app.scheduleAutoAdvance();
      assert.ok(!helped.app._autoAdvanceTimer);
    }
  } finally {
    for(const app of apps)app.clearAutoAdvance?.();
  }
}
