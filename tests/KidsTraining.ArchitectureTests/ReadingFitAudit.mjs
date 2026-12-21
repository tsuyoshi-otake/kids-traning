import assert from 'node:assert/strict';

export function auditReadingFit(Component,observe,violated){
  const name='reading demand respects school grade, independent attempts, practice ownership and required reviews';
  const random=Math.random;
  const storage=Object.getOwnPropertyDescriptor(globalThis,'localStorage');
  let seed=145;
  Math.random=()=>((seed=(Math.imul(1664525,seed)+1013904223)>>>0)/4294967296);
  try{
    Object.defineProperty(globalThis,'localStorage',{configurable:true,writable:true,value:{getItem:()=>null}});
    const app=new Component();
    app.props||={};
    app.state.settings={...app.defaultSettings(),preferSchoolGrade:true};
    const profile=grade=>app.ensureLearningProfile({name:'テスト'+grade,grade,xp:0,stars:0,mastery:{}});
    const own=profile(2),other=profile(2),id='japanese.g2.dokkai';
    const stat=own.unitStats[id]=app.blankUnitStat();
    for(let g=1;g<=12;g++){
      const unit=app.curriculumUnit(app.readingUnitId(g));
      assert.equal(unit.grade,g);
      assert.equal(unit.subjectId,'japanese');
      observe(name);
    }
    assert.equal(app.dailyReadingPreference(own,2),0);
    for(const [trials,expected] of [[[0,0,0],0],[[1,0,0,1],-1],[[1,1,0,1],0],[[1,1,1,1],1],[[0,1,1,1,1],1],[[0,1,0,1,0],-1]]){
      stat.attempts=trials.length;
      stat.independent=trials.reduce((a,b)=>a+b,0);
      stat.evidenceWindow=trials;
      assert.equal(app.dailyReadingPreference(own,2),expected);
      assert.equal(app.dailyReadingPreference(other,2),0);
      assert.equal(app.dailyReadingPreference(own,3),0);
    }
    Object.assign(stat,{attempts:40,independent:36,evidenceWindow:[0,0,0,1]});
    assert.equal(app.dailyReadingPreference(own,2),-1);
    const brief={prompt:'どこで あそんだ？'},reason={prompt:'ふたりの 気もちが ちがう 理由は？'};
    const pool=[reason,brief];
    assert.equal(app.readingOrder(pool,-1)[0],brief);
    assert.equal(app.readingOrder(pool,1)[0],reason);
    assert.deepEqual(pool,[reason,brief]);
    const p=profile(5),unit=app.curriculumUnit('japanese.g5.language-information');
    app.setState({profiles:[p],profileIdx:0,screen:'start'});
    const stage=app.unitStages(unit)[0];
    const progress=p.unitStats[unit.id]=app.blankUnitStat();
    const pick=independent=>{
      Object.assign(progress,{attempts:5,independent,level:stage,recentQuestionFingerprints:[]});
      const s={activeTargetTopic:unit.id,targetAsked:0,targetIndependent:0,supportTopics:{},questionCounts:{},lastQuestionKey:'',questions:[],idx:0};
      const q=app.generateSessionQuestion(p,s,'target');
      assert.equal(q.unitId,unit.id);
      assert.equal(q.difficulty,stage);
      return q;
    };
    const short=pick(1),complex=pick(5);
    assert.ok(app.readingDemand(short)<app.readingDemand(complex));
    // A past preference cannot displace a scheduled skill or change a pinned question.
    const fixed=unit.questions.find(item=>item.prompt===short.prompt);
    assert.equal(app.genFor(unit.id,p,stage,fixed).prompt,short.prompt);
    const plan=app.practicePlan;
    app.practicePlan=()=>[{item:app.questionFingerprint(app.questionIdentity(short)),stage,skill:app.practiceCode(short),hits:0}];
    assert.equal(app.practiceCode(pick(5)),app.practiceCode(short));
    app.practicePlan=plan;

    // Read actual pending practice events, including a reset and another child.
    app._unitReviewDraft={owner:app.unitReviewOwner(p),resetAt:0,pending:
      Array.from({length:5},(_,i)=>({id:unit.id,stage,skill:'',item:'a'+i,first:true,at:100+i}))};
    assert.equal(app.practiceReadingPreference(p,5),1);
    const seen=new Set();
    for(let i=0;i<10;i++){
      const set=app.unitPracticeSet(unit,stage);
      assert.equal(set.length,5);
      assert.equal(new Set(set.map(q=>q.prompt)).size,5);
      for(const q of set)seen.add(q.prompt);
    }
    assert.ok(seen.size>5,'rotate practice texts under a stable preference');
    p.progressResetAt=500;
    assert.equal(app.practiceReadingPreference(p,5),0);
    const sibling=profile(5);
    app.setState({profiles:[p,sibling]});
    assert.equal(app.practiceReadingPreference(sibling,5),0);
    app._unitReviewDraft=null;

    app.setState({profiles:[own,other],profileIdx:0,screen:'start'});
    const page={profile:{units:[{id,stage:2,attempts:5,independent:1}]}};
    app.unitReviewPage=user=>user===own?page:{profile:{units:[]}};
    assert.equal(app.practiceReadingPreference(other,2),0);
    const practice=independent=>{
      page.profile.units[0].independent=independent;
      seed=145;
      const set=app.unitPracticeSet(app.curriculumUnit(id),2,3);
      assert.equal(set.length,3);
      assert.ok(set.every(q=>q.passageGrade===2&&q.readingStage===2));
      return app.readingDemand(set[0]);
    };
    assert.ok(practice(1)<practice(5));
    const story=app.curriculumUnit('math.g2.story');
    const q={topic:'story',unitId:story.id,grade:2,difficulty:1,prompt:'切手が 6枚、封筒が 15枚 あります。どちらが 何枚 おおいですか？'};
    const before=structuredClone(q);
    for(const independent of [0,5]){
      page.profile.units[0].independent=independent;
      app.beginUnitSet(story,1,[q],null);
      const support=app.readingPrompt(q);
      if(!independent){
        assert.match(support,/6まい。\nふうとうが 15まい/);
        assert.equal(app.promptRich(q).props.className,'kt-reading-support');
        assert.equal(app.primaryPromptText(q),app.primarySpokenText(q,support));
      }else assert.equal(support,null);
      assert.deepEqual(q,before);
      app.setState({screen:'calib'});
      assert.equal(app.readingPrompt(q),null);
    }
  }catch(error){violated(name,error.message,error.stack);}
  finally{
    Math.random=random;
    if(storage)Object.defineProperty(globalThis,'localStorage',storage);
    else delete globalThis.localStorage;
  }
}
