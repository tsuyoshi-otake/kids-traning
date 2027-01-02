import assert from 'node:assert/strict';

// Practice stays at the edge of what a learner can solve, and a question never
// stays on screen without a way forward. Every clock here is an explicit
// argument, so no check depends on the speed of the computer.
export function auditLearningEdge(runtime) {
  const apps=[],random=Math.random;
  const elements=node=>Array.isArray(node)?node.flatMap(elements):
    node?.children||node?.props?.children?[node,...[node.children,node.props?.children].flat(9).flatMap(elements)]:[node];
  const text=node=>elements(node).filter(n=>['string','number'].includes(typeof n)).join('');
  const SUB='math.g2.sub',BANK='math.g8.linear-functions';

  function learner(grade,history=[]) {
    const app=new runtime.constructor();
    apps.push(app);
    app.props={};
    app.sfx=()=>{};
    app.scheduleAutoAdvance=()=>{};
    app.readLearningHistory=()=>history.slice();
    const p=app.ensureLearningProfile({name:'learner',grade,stars:0,xp:0,mastery:{}});
    app.setState({profiles:[p],profileIdx:0,screen:'start',muted:false,
      settings:{...app.defaultSettings(),schoolGrade:grade,preferSchoolGrade:true}});
    app._visible=true;
    app.pageInFront=()=>app._visible;
    return app;
  }
  // Puts one known question on screen in a real session.
  function ask(app,unitId,question,role='mixed') {
    const session=app.buildSession(app.curP(),1);
    session.questions[0]={...question,unitId,sessionRole:role};
    session.rolePlan[0]=role;
    app.setState({...app.freshQ(),screen:'quiz',session});
    app.setIntroLesson(app.cur(),false);
    return app.cur();
  }
  const numeric={topic:'sub',grade:2,difficulty:1,mode:'num',prompt:'12 - 4 - 4',answer:'4',explanation:'12−4=8。8−4=4。'};
  const authored=(app,id,stage,late,skip=0)=>{
    const unit=app.curriculumUnit(id);
    const item=app.curriculumBankPool(unit,stage).filter(q=>q.late===late&&!q.figure&&!q.diagram)[skip];
    return app.genFor(id,app.profileAtStage(app.curP(),id,stage),stage,item);
  };
  const wait=(app,at)=>app.syncStall(undefined,false,at);

  // ---- The data for ten steps -------------------------------------------
  function halves(app) {
    let split=0;
    for(const unit of app.curriculumCatalog()) {
      const reading=unit.id===app.readingUnitId(unit.grade);
      for(const stage of app.unitStages(unit.id)) {
        const bank=unit.generatorKey==='curriculum-bank';
        const late=bank?app.curriculumBankPool(unit,stage).filter(q=>q.late):unit.lateSkills?.[stage]||[];
        if(!late.length)continue;
        split++;
        assert.ok(!reading,unit.id+' adapts by reading length, not by half');
        if(bank){
          assert.ok(late.length<app.curriculumBankPool(unit,stage).length,unit.id+' level '+stage+' needs an easier half');
          continue;
        }
        // A skill that the generator never makes would leave one half empty.
        const profile=app.profileAtStage(app.curP(),unit.id,stage),made=new Set();
        for(let i=0;i<400&&!(late.every(s=>made.has(s))&&[...made].some(s=>!late.includes(s)));i++)
          made.add(app.practiceSkill(app.genFor(unit.id,profile,stage)));
        for(const skill of late)assert.ok(made.has(skill),unit.id+' level '+stage+' never makes '+skill);
        assert.ok([...made].some(s=>!late.includes(s)),unit.id+' level '+stage+' needs an easier half');
      }
    }
    assert.ok(split>600,'most levels have two halves: '+split);
  }

  // ---- Moving between steps ---------------------------------------------
  function steps() {
    const app=learner(8),unit=app.curriculumUnit(BANK),stat=app.topicStat(app.curP(),BANK),top=5;
    let quick=false;
    app.quickAnswer=()=>quick;
    const move=(half,solved,stage=top)=>{
      stat.evidenceWindow=(stat.evidenceWindow||[]).concat(solved?1:0).slice(-6);
      app.moveLearningStep(app.curP(),stat,{half},solved,unit,stage,top);
      return stat.half;
    };
    assert.equal(move(0,true),0,'one slow success stays');
    assert.equal(move(0,true),1,'two in a row move up');
    assert.equal(move(1,true),1,'the harder half stays');
    assert.equal(move(0,true),1,'also when a review supplied the easier half');
    assert.equal(move(1,false),0,'one miss returns to the easier half');
    assert.equal(move(0,false),0);
    assert.equal(stat.support,undefined,'nothing is known to help, so the level stays');
    stat.evidenceWindow=[];
    quick=true;
    assert.equal(move(0,true),1,'a quick success moves at once');
    assert.equal(move(undefined,true),0,'a level without halves has one step');
    move(0,true);
    stat.support={stage:3,skill:'somekind'};
    assert.equal(move(undefined,true,3),0,'the earned level starts again with the easier half');
    assert.equal(stat.support,undefined,'one success ends the step back');

    // The easier half alone does not complete a level.
    const fresh=app.blankUnitStat();
    assert.deepEqual(app.wantedHalf(fresh,BANK,1,'target'),{half:0,firm:false});
    fresh.evidenceWindow=[0,1,1];
    assert.deepEqual(app.wantedHalf(fresh,BANK,1,'target'),{half:1,firm:true},'the last success comes from the harder half');
    assert.equal(app.wantedHalf(fresh,BANK,1,'review'),null);
    assert.equal(app.wantedHalf({...fresh,level:5,retentionStartedAt:1},BANK,5,'mixed'),null,'a finished unit returns with both halves');
  }

  // Someone who solves nothing for a long time meets other kinds as well, and
  // returns with one success. SkillSupportAudit covers where each kind leads,
  // MemoryPacingAudit the letters, kanji and facts, whose kinds hold many items.
  function longWay() {
    const units=[['math.g1.sub',1],['math.g1.add',1],['math.g1.shape',1],['japanese.g1.dokkai',1],
      ['math.g2.hissan',2],[SUB,2],['math.g4.number-calculation',4],['math.g6.ratio-data',6],['japanese.g6.keigo-vocabulary',6],[BANK,8]];
    for(const [id,grade] of units) {
      const app=learner(grade),p=app.curP(),stat=app.topicStat(p,id),unit=app.curriculumUnit(id),top=app.unitStages(id).at(-1);
      app.quickAnswer=()=>false;
      const seen=[];
      let s;
      const start=()=>{
        s=Object.assign(app.buildSession(p,1),{activeTargetTopic:id,targetTopics:[id],reviewTopics:[],questions:[]});
        app.setState({session:s});
      };
      start();
      stat.level=top;
      const answer=solved=>{
        const q=app.generateSessionQuestion(p,s,'target');
        seen.push(q.difficulty+' '+app.practiceSkill(q));
        app.recordEvidence(p,q,solved?'independent':'incorrect',solved?1:0,{});
        return q;
      };
      for(let i=0,same=1;i<40;i++){
        // A session asks the unit it teaches ten times.
        if(i%10===0)start();
        answer(false);
        same=i&&seen[i]===seen[i-1]?same+1:1;
        assert.ok(same<=3,id+' asks the same kind again and again: '+seen.join(', '));
      }
      const kinds=new Set(Array.from({length:200},()=>app.practiceSkill(app.genFor(id,p,top)))).size;
      assert.ok(new Set(seen.map(x=>x.slice(2))).size>=Math.min(3,kinds),id+' offers several kinds: '+seen.join(', '));
      const back=!!app.supportStep(stat,unit),q=answer(true);
      assert.equal(q.difficulty<top,back);
      assert.equal(app.generateSessionQuestion(p,s,'target').difficulty,top,id+' returns with one success');
    }
  }

  // Reviews may ask for another half. No answer pattern may stop the climb.
  function sessions() {
    for(const [id,grade] of [[SUB,2],['math.g4.number-calculation',4],[BANK,8]]) for(const ability of [1,3,5]) {
      const app=learner(grade),p=app.curP();
      app.quickAnswer=()=>false;
      let s,below=0;
      for(let i=0;i<180;i++){
        if(i%10===0){
          s=app.buildSession(p,1);
          Object.assign(s,{activeTargetTopic:id,targetTopics:[id],reviewTopics:[],questions:[]});
        }
        const level=app.topicStage(p,id),q=app.generateSessionQuestion(p,s,'target');
        const step=(q.difficulty-1)*2+(q.half||0),solved=Math.random()<1/(1+Math.exp((step-ability-.5)*1.6));
        app.recordEvidence(p,q,solved?'independent':'incorrect',solved?1:0,{});
        if(app.topicStat(p,id).retentionStartedAt)break;
        below=solved&&q.difficulty<level?below+1:0;
        assert.ok(below<=1,id+' stays below level '+level+' after a success');
      }
    }
  }

  function selection() {
    // Real sessions, with every answer decided here.
    const run=(id,grade,answers)=>{
      const app=learner(grade),p=app.curP(),seen=[];
      app.quickAnswer=()=>false;
      const s=app.buildSession(p,1);
      Object.assign(s,{activeTargetTopic:id,targetTopics:[id],reviewTopics:[],questions:[]});
      for(const solved of answers){
        const stage=app.topicStage(p,id),q=app.generateSessionQuestion(p,s,'target');
        seen.push({level:stage,asked:q.difficulty,half:q.half,prompt:q.prompt,solved});
        app.recordEvidence(p,q,solved?'independent':'incorrect',solved?1:0,{});
      }
      return seen;
    };
    for(const [id,grade] of [[BANK,8],['math.g2.add',2]]){
      const up=run(id,grade,[1,0,1,1]);
      assert.equal(up[0].half,0,id+' starts easy');
      assert.equal(up[3].half,1,id+' finishes a level with the harder half');
      assert.equal(new Set(up.map(q=>q.prompt)).size,4,id+' does not repeat');
    }
    // The last question holds where the harder half is rare (grade 1
    // subtraction) and where a missed easier question is waiting for review.
    for(const [id,grade] of [['math.g1.sub',1],[SUB,2],['math.g2.measure',2],[BANK,8]])
      for(const answers of [[1,1,1,1],[0,1,1,1],[1,0,1,1]])
        for(let n=0;n<25;n++)
          assert.equal(run(id,grade,answers)[3].half,1,id+' ends '+answers.join('')+' with the harder half');
  }

  // A missed kind that exists only in the harder half returns after one success.
  function reviewWaits() {
    const app=learner(2),p=app.curP(),stat=app.topicStat(p,SUB),s=app.buildSession(p,1);
    app.quickAnswer=()=>false;
    Object.assign(s,{activeTargetTopic:SUB,targetTopics:[SUB],reviewTopics:[],questions:[]});
    Object.assign(stat,{level:3,half:0});
    const next=()=>app.generateSessionQuestion(p,s,'target');
    let hard;
    do hard=app.genFor(SUB,p,3);while(app.practiceSkill(hard)!=='type-missing-sub');
    app.recordEvidence(p,{...hard,half:1,sessionRole:'target'},'incorrect',0,{});
    const easier=next();
    assert.equal(easier.half,0,'an easier question comes first');
    app.recordEvidence(p,easier,'independent',1,{});
    assert.equal(app.practiceSkill(next()),'type-missing-sub','then the missed kind');
  }

  // ---- The learner's own pace -------------------------------------------
  function pace() {
    const row=(q,ms,extra={})=>({question:q,answerMs:ms,mistakes:0,outcome:'independent',...extra});
    const base=learner(2),q={...numeric,unitId:SUB},expected=base.expectedAnswerMs(q);
    assert.equal(base.usualAnswerMs(q),expected,'no history uses the estimate');
    const usual=rows=>learner(2,rows).usualAnswerMs({...q});
    assert.equal(usual([row(q,expected*2),row(q,expected*2)]),expected,'two answers are not a pace');
    assert.equal(usual(Array(3).fill(row(q,expected*2))),expected*2);
    assert.equal(usual(Array(5).fill(row(q,expected*50))),expected*4,'a long break is not a pace');
    assert.equal(usual(Array(5).fill(row(q,expected*2,{mistakes:1}))),expected,'misses are not a pace');
    const other={...q,unitId:'math.g2.add'};
    assert.equal(usual([...Array(9).fill(row(other,expected*3)),...Array(3).fill(row(q,expected*2))]),expected*2,'the same unit counts first');
    const app=learner(2,Array(5).fill(row(q,expected)));
    const quick=(ms,item=q)=>{app.answerElapsedMs=()=>ms;return app.quickAnswer(item);};
    assert.equal(quick(expected*.6),true);
    assert.equal(quick(expected*.9),false);
    assert.equal(quick(undefined),false);
    const choice={...q,mode:'choices',choices:['1','2','3','4']};
    assert.equal(quick(1500,choice),false,'a two-second choice may be a guess');
    // A long passage in upper grades is not a stall after half a minute.
    const long={...q,grade:11,prompt:'あ'.repeat(900)};
    assert.ok(app.stallWait({question:long,step:0,tried:false})>120000);
    assert.equal(app.stallWait({question:q,step:0,tried:false}),30000);
    assert.ok(app.stallWait({question:long,step:1,tried:false})<=60000);
  }

  // ---- A question that gets no answer -----------------------------------
  function sequence() {
    const app=learner(2),q=ask(app,SUB,numeric);
    wait(app,0);
    wait(app,29999);
    assert.equal(app.state.stallHelp,null);
    wait(app,30000);
    assert.equal(app.state.stallHelp.step,1,'the first hint needs no activity');
    assert.ok(app.state.stallHelp.text&&!app.hintGivesAnswer(q,app.state.stallHelp.text));
    assert.equal(app.state.usedAiHint,true);
    assert.equal(app.state.numChoices,null);

    // Nobody is there. Nothing more is given away, however long it takes.
    for(let t=31000;t<4000000;t+=250000)wait(app,t);
    assert.equal(app.state.stallHelp.step,1);
    assert.equal(app.state.screen,'quiz');

    // One touch of the mouse and then away again counts for a moment only.
    app.noteStallActivity(3900000);
    wait(app,3990000);
    app.noteStallActivity(3999000);
    assert.equal(app.state.stallHelp.step,1);
    app._stall.elapsed=0;

    // The mouse moves again, but no answer comes.
    let t=4000000;
    const moving=until=>{for(;t<until&&app.state.screen==='quiz';t+=1000)app.noteStallActivity(t);};
    moving(4000000+29000);
    assert.equal(app.state.stallHelp.step,1);
    moving(4000000+32000);
    assert.equal(app.state.stallHelp.step,2);
    assert.equal(app.state.numChoices.length,2,'two choices');
    assert.ok(app.state.numChoices.map(String).includes('4'));
    assert.equal(app.state.screen,'quiz','the learner still answers');
    moving(4000000+90000);
    assert.equal(app.state.screen,'feedback','then the answer and its reason');
    assert.equal(app.state.lastResult.revealed,true);
    assert.equal(app.state.lastResult.correct,false,'a shown answer is not a success');
    const shown=app.renderVals();
    assert.deepEqual([shown.showMissMark,shown.missHeading],[false,'いっしょに たしかめよう'],'nor a mistake');
    assert.equal(app._stall,null);
    const stat=app.topicStat(app.curP(),SUB);
    assert.ok(stat.practiceReviews?.length||stat.nextReviewAt,'it comes back later');

    // A second tap on More help must not press the new Show answer button.
    const clock=globalThis.performance;
    let now=30000;
    try{
      globalThis.performance={now:()=>now};
      for(const unit of [false,true]){
        const b=learner(2);
        if(unit)b.beginUnitSet(b.curriculumUnit(SUB),1,[{...numeric,unitId:SUB}]);
        else ask(b,SUB,numeric);
        wait(b,0);wait(b,30000);
        const button=()=>elements(b.renderVals().attemptNoticeRich).find(n=>n?.type==='button').props;
        assert.ok(b.renderVals().hasAttemptNotice);
        const more=button();
        more.onClick({currentTarget:{getBoundingClientRect:()=>({left:90,right:260,top:235,bottom:280})}});
        assert.equal(b.state.stallHelp.step,2);
        let stopped=false;
        b.renderVals().guardNextTap({clientX:180,clientY:255,preventDefault(){},stopPropagation(){stopped=true;}});
        assert.ok(stopped);
        now+=599;
        button().onClick();
        assert.equal(b.state.screen,'quiz');
        now++;
        more.onClick();
        assert.equal(b.state.screen,'quiz','ignore stale More help callbacks');
        button().onClick();
        assert.equal(b.state.lastResult.revealed,true);
      }
    }finally{globalThis.performance=clock;}
  }

  function interruptions() {
    const app=learner(2);
    ask(app,SUB,numeric);
    wait(app,0);wait(app,20000);
    app._visible=false;
    wait(app,20000);wait(app,900000);
    app._visible=true;
    wait(app,900000);wait(app,909999);
    assert.equal(app.state.stallHelp,null,'time in the background does not count');
    wait(app,910000);
    assert.equal(app.state.stallHelp.step,1);

    // Typing is progress.
    const b=learner(2);
    ask(b,SUB,numeric);
    wait(b,0);wait(b,29000);
    b.setState({input:'1'});
    wait(b,29500);wait(b,59000);
    assert.equal(b.state.stallHelp,null);
    wait(b,59500);
    assert.equal(b.state.stallHelp.step,1);

    // A solved question and the next one start with a clean clock.
    b.checkNumeric('4');
    assert.equal(b.state.screen,'feedback');
    wait(b,60000);
    assert.equal(b._stall,null);
    assert.equal(b.state.lastResult.correct,true);
    assert.equal(b.state.lastResult.helped||b.state.lastResult.points<1||b.state.usedAiHint,true,'solved with help');
    assert.equal(b.freshQ().stallHelp,null);
    assert.equal(app.freshQ().usedAiHint,false);
  }

  // The ten-frame label must not spell out the answer.
  function frames() {
    const app=learner(1);
    const label=(n1,n2)=>{
      ask(app,'math.g1.add',{topic:'add',grade:1,difficulty:1,mode:'num',n1,n2,prompt:n1+' + '+n2,answer:String(n1+n2),explanation:''});
      return app.renderVals().addFrames.map(f=>f.full);
    };
    assert.deepEqual(label(7,3),[false]);
    assert.deepEqual(label(8,5),[true,false]);
  }

  function choices() {
    const app=learner(8),q=ask(app,BANK,authored(app,BANK,1,false));
    assert.equal(q.mode,'choices');
    wait(app,0);app.advanceStall();app.advanceStall();
    assert.equal(app.state.stallHelp.keep.length,2);
    const shown=app.renderVals().choices.filter(c=>!c.hidden);
    assert.equal(shown.length,2,'two choices on screen');
    assert.ok(app.state.stallHelp.keep.includes(q.answer));
    assert.ok(text(app.renderVals().attemptNoticeRich).includes('解答と解説を見る'));

    // Sweep all answer positions and all possible distractor picks. Keep the
    // original reading order without making the second button the usual answer.
    const options=['0','1','2','3'],positions=[0,0];
    for(const answer of options)for(let pick=0;pick<3;pick++){
      app.rand=(low,high)=>{assert.deepEqual([low,high],[0,2]);return pick;};
      const pair=app.stallSupport({...q,choices:options,answer},2).stallHelp.keep;
      assert.equal(pair.length,2);
      assert.deepEqual(pair,options.filter(x=>pair.includes(x)));
      assert.ok(pair.includes(answer));
      positions[pair.indexOf(answer)]++;
    }
    assert.deepEqual(positions,[6,6]);
  }

  function arithmeticSupport(){
    const app=learner(2),add=app.hissanAdd(26,14),sub=app.hissanSub(48,15);
    const written={...numeric,topic:'hissan',writtenArithmetic:true,prompt:'38 + 47 + 29',answer:'114'};
    for(const [question,key,submit,expect] of [
      [numeric,'numChoices','checkNumeric','4'],
      [add,'hsStepChoices','submitHissanStep','10'],
      [written,'waStepChoices','submitWrittenStep','24']
    ]){
      const q=ask(app,question===numeric?SUB:'math.g2.hissan',{grade:2,difficulty:1,...question});
      wait(app,0);app.advanceStall();app.advanceStall();
      const pair=app.state[key];
      assert.equal(pair.length,2);
      assert.ok(pair.includes(expect));
      const wrong=pair.find(value=>value!==expect);
      for(const t of [1000,2000]){
        app[submit](wrong);wait(app,t);
        assert.deepEqual(app.state[key],pair,q.prompt+' keeps the same two choices on retry');
      }
      app[submit](expect);wait(app,3000);
      if(question===numeric){
        assert.equal(app.state.screen,'feedback');
        assert.equal(app.state.lastResult.points,.25);
      }else{
        assert.equal(app.state[key],null);
        assert.equal(app.state.stallHelp,null);
        assert.equal(app.state.usedAiHint,true);
      }
    }
    for(const [question,word] of [[add,'たし'],[sub,'ひこう'],[app.hissanSub(42,15),'かり']]){
      const q=ask(app,'math.g2.hissan',{grade:2,difficulty:1,...question});
      const hint=app.stallHint(q,1);
      assert.ok(hint.includes(word),q.prompt+' → '+hint);
      if(question===add){
        assert.match(hint,/そのまま/,'a sum of ten must be entered as two digits');
        assert.doesNotMatch(hint,/すうじだけ|10より/);
      }
    }
  }

  function resumeHelp(){
    const original=globalThis.localStorage,data=new Map();
    globalThis.localStorage={getItem:k=>data.get(k)??null,setItem:(k,v)=>data.set(k,v),removeItem:k=>data.delete(k)};
    try{
      const app=learner(8);
      ask(app,BANK,authored(app,BANK,1,false));
      wait(app,0);
      for(const step of [1,2]){
        const previous={...app.state};
        app.advanceStall();
        assert.ok(app.checkpointChangedSince(previous),'save help step '+step);
        assert.ok(app.saveLearningCheckpoint(true));
        const resumed=learner(8);
        assert.ok(resumed.restoreLearningCheckpoint());
        wait(resumed,0);wait(resumed,900000);
        assert.deepEqual(resumed.state.stallHelp,app.state.stallHelp);
        assert.equal(resumed.renderVals().choices.length,step===2?2:4);
        assert.equal(resumed._stall.step,step,'idle time does not reveal the answer');
        resumed.advanceStall();
        if(step===1)assert.equal(resumed.state.stallHelp.step,2);
        else assert.equal(resumed.state.lastResult.revealed,true);
      }
      const key=app.learningCheckpointKey(),checkpoint=JSON.parse(data.get(key));
      for(const stallHelp of [undefined,{step:3},{step:2,keep:['bad','data']}]){
        data.set(key,JSON.stringify({...checkpoint,stallHelp}));
        const resumed=learner(8);
        assert.ok(resumed.restoreLearningCheckpoint());
        assert.equal(resumed.state.stallHelp,null);
        assert.equal(resumed.renderVals().choices.length,4);
        assert.equal(resumed.state.usedAiHint,true);
      }
    }finally{
      if(original===undefined)delete globalThis.localStorage;else globalThis.localStorage=original;
    }
  }

  // ---- After a miss ------------------------------------------------------
  function followUp() {
    const app=learner(8),p=app.curP(),s=app.buildSession(p,1);
    const miss=(id,role)=>app.planFollowUp(s,{sessionRole:role},id,false);
    miss(BANK,'target');
    assert.equal(s.followUpTopic,undefined,'a target unit continues by itself');
    miss(BANK,'review');
    assert.equal(s.followUpTopic,BANK);
    assert.equal(app.takeFollowUp(s,[BANK]),BANK);
    assert.equal(app.takeFollowUp(s,[BANK]),'');
    miss(BANK,'review');
    assert.equal(s.followUpTopic,undefined,'one similar question, then move on');
    miss(SUB,'mixed');
    assert.equal(app.takeFollowUp(s,[BANK]),'','a unit the parent turned off does not return');
    app.planFollowUp(s,{sessionRole:'review'},'math.g8.congruence-proof',true);
    assert.equal(s.followUpTopic,undefined);
    Object.assign(s,{mixedClusterLeft:3,followedUp:''});
    app.planFollowUp(s,{sessionRole:'mixed'},BANK,false,true);
    assert.deepEqual([s.followUpTopic,s.mixedClusterLeft],[undefined,0],'a kind that stays too hard makes room for another unit');
  }

  // ---- Every hint --------------------------------------------------------
  function hints(app) {
    const fold=value=>String(value??'').normalize('NFKC').toLowerCase().replace(/\s/g,'');
    const profile=app.curP();
    let checked=0,examples=0;
    for(const unit of app.curriculumCatalog()) for(const stage of app.unitStages(unit.id)) {
      const at=app.profileAtStage(profile,unit.id,stage),bank=unit.generatorKey==='curriculum-bank';
      const questions=bank?app.curriculumBankPool(unit,stage).map(item=>app.genFor(unit.id,at,stage,item)):
        Array.from({length:12},()=>app.genFor(unit.id,at,stage));
      for(const q of questions) for(const step of [1,2]) {
        Object.assign(app.state,{screen:'quiz',session:{idx:0,questions:[q],rolePlan:['mixed'],attempt:1},...app.freshQ()});
        const hint=app.stallHint(q,step),answer=fold(q.answer),where=unit.id+' level '+stage+': '+q.prompt+' → '+hint;
        checked++;
        assert.ok(hint,'every question has a hint: '+where);
        assert.ok(hint.length<=170,'a hint is short: '+where);
        // The solved example ends in its own answer, which must be another one.
        const shown=hint.match(/→「(.+?)」。/)?.[1],number=value=>fold(value).match(/^-?\d+(?:[./]\d+)?/)?.[0];
        if(shown){
          examples++;
          assert.notEqual(fold(shown),answer,'an example has another answer: '+where);
          if(number(shown))assert.notEqual(number(shown),number(answer),'an example has another number: '+where);
          assert.ok(!fold(hint).includes('は'+answer+'。'),'an example does not state the answer: '+where);
          if(/^\d.*\D{4}/.test(answer))assert.ok(!fold(hint).includes(answer),'an example does not name the answer: '+where);
        }
        // Short answers such as a digit also occur in ordinary words. The
        // coaches check those themselves.
        if(q.mode!=='type'&&answer.length>=3&&/[^\d.%\-]/.test(answer)&&!/^\d/.test(answer))
          assert.ok(!fold(hint).includes(answer),'a hint does not give the answer: '+where);
      }
    }
    assert.ok(checked>9000);
    assert.ok(examples>100,'solved examples are in use');
  }

  function storage() {
    const app=learner(8),stat=app.topicStat(app.curP(),BANK);
    Object.assign(stat,{half:1});
    assert.equal(app.normalizeUnitStat(JSON.parse(JSON.stringify(stat))).half,1,'the step survives a restart');
    for(const bad of [undefined,'1',2,-1,null])
      assert.equal(app.normalizeUnitStat({...stat,half:bad}).half,0,'old or damaged data starts with the easier half');
  }

  try{
    let seed=153;
    Math.random=()=>(seed=Math.imul(seed,16807)>>>0)/2**32;
    const shared=learner(6);
    halves(shared);
    steps();longWay();sessions();selection();reviewWaits();pace();sequence();interruptions();frames();choices();followUp();storage();
    hints(shared);
    arithmeticSupport();resumeHelp();
  }finally{
    Math.random=random;
    for(const app of apps)app.clearStall();
  }
  return {observations:{'learning edge: two halves, own pace, stalled questions and follow-ups':1}};
}
