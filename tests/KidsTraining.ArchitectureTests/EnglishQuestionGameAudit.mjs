import assert from 'node:assert/strict';

export function auditEnglishQuestionGame(Component,observe,violated){
  const app=new Component();
  app.props ||= {};
  app.state.settings={...app.defaultSettings(),preferSchoolGrade:true};
  const check=(title,run)=>{
    const label='English question game: '+title;
    observe(label);
    try{run();}catch(error){violated(label,error.message,error.stack);}
  };
  const play=(q,...labels)=>{
    const game=app.questionGame(q);
    assert.ok(game,q.prompt);
    let model=game.play(0);
    for(const label of labels){
      const action=model.actions.find(a=>a.label===label&&!a.disabled);
      assert.ok(action,model.title+' missing '+label+' after '+model.guide);
      model=game.play(action.step);
    }
    return model;
  };
  const grade3={topic:'eigo',grade:3,unitId:'english.g3.eigo'};
  check('both number directions and the exact requested objects follow the tray',()=>{
    const q={...grade3,skill:'number-and-item',prompt:'ねこが 3びき いる 絵に 合う ことばは？',answer:'three cats'};
    const plus='＋ 1',check='たしかめる';
    assert.equal(play(q).speech,'');
    assert.equal(play(q,plus).speech,'one cat');
    const wrong=play(q,plus,plus,check);
    assert.equal(wrong.speech,'two cats');
    assert.match(wrong.guide,/ふやそう/);
    const right=play(q,plus,plus,check,plus,check);
    assert.equal(right.speech,'three cats');
    assert.match(right.visual.props['aria-label'],/ねこ 3/);
    const eight={...grade3,skill:'request-number',prompt:'色えんぴつが 8本 ほしい ときは、何と 言う？',answer:'Eight, please.'};
    assert.equal(play(eight,...Array(8).fill(plus),check).speech,eight.answer);
    for(const [prompt,answer] of [['英語「ten」の いみは？','10'],['「10」を 英語で いうと？','ten']]){
      const model=play({...grade3,skill:'number-word',prompt,answer},...Array(10).fill(plus),check);
      assert.equal(model.speech,'ten');
      assert.match(model.guide,/ぴったり/);
    }
  });
  check('the picture deck follows all options, including a non-target pair and a retry',()=>{
    const q={...grade3,skill:'food-word',prompt:'英語「apple」の いみは？',answer:'りんご',
      choices:['ぎゅうにゅう','ごはん','バナナ','りんご']};
    assert.equal(play(q).visual.props['aria-label'],q.choices.join('、'));
    assert.equal(play(q,'2　ごはん','milk','rice').speech,'rice');
    const alt={...q,skill:'request-color',prompt:'きいろの クレヨンを かりたいよ。「□, please.」の □は？',
      answer:'Yellow',choices:['Green','White','Brown','Yellow']};
    assert.match(play(alt).guide,/クレヨン/);
    assert.equal(play(alt,'4　きいろ','Yellow, please.').speech,'Yellow, please.');
    const pair={...q,skill:'color-and-item',prompt:'しろい うさぎの 絵に 合う ことばは？',answer:'white rabbit',
      choices:['brown cat','white rabbit','white cat','brown rabbit']};
    assert.equal(play(pair,'brown','white','rabbit').speech,pair.answer);
  });
  check('a real bus time crosses the hour, and the invitation is reconstructed verbatim',()=>{
    const common={topic:'eigo',grade:7,unitId:'english.g7.five-domains-foundation'};
    const bus={...common,skill:'arrival-time',prompt:'The bus leaves at 9:10. Please come twenty minutes early.　何時に来てほしい？',answer:'8時50分'};
    const model=play(bus,...Array(4).fill('5分戻す'),'時刻を確認');
    assert.match(model.guide,/合った/);
    assert.match(JSON.stringify(model.visual),/8時50分/);
    assert.equal(model.speech,bus.prompt.split('　')[0]);
    const q={...common,skill:'meeting-details',prompt:'メモに Meet at the station at three. Bring your ball. とあります。どこで何時に会う？',answer:'駅で3時に'};
    const ordered=['Meet at','the station','at three.','Bring your','ball.'];
    assert.equal(play(q,'ball.',...ordered).speech,ordered.join(' '));
  });
  check('compare actual wins and games before assembling the report',()=>{
    const q={topic:'eigo',grade:12,unitId:'english.g12.communication-3',skill:'compare-metrics',
      prompt:'A team won 12 of 20 games last year and 14 of 28 this year.　勝った数と勝率は？',
      answer:'More wins but a lower win rate.'};
    const compare=play(q,'数字を比べる');
    assert.match(JSON.stringify(compare.visual),/12 ÷ 20 ＝ 60%.*14 ÷ 28 ＝ 50%/);
    const build=play(q,'数字を比べる','結果を英語にする');
    assert.ok(!build.actions.map(a=>a.label).join(' ').includes(q.answer));
    const drinks=play({...q,grade:11,unitId:'english.g11.communication-2',skill:'summarize-evidence',
      prompt:'In a survey, 18 chose tea, 12 chose coffee and 10 chose water. Each person chose one drink.　結果を正しく表す文は？',
      answer:'Tea led without winning a majority.'},'数字を比べる');
    assert.match(JSON.stringify(drinks.visual),/18 ÷ 40 ＝ 45%/);
  });
  check('all authored English game prompts can be played and spoken to completion',()=>{
    const grades=new Set();
    for(const unit of app.curriculumCatalog().filter(u=>u.subjectId==='english'&&u.grade>=4)){
      const p=app.ensureLearningProfile({grade:unit.grade,name:'テスト',stars:0,xp:0,mastery:{}});
      app.setState({profiles:[p],profileIdx:0,screen:'start',session:null});
      const games=app.everydayGames(unit.id);
      for(const item of unit.questions||[]){
        const q=app.genFor(unit.id,p,item.stage,item);
        if(!games.some(g=>g.matches(q)))continue;
        grades.add(unit.grade);
        const game=app.questionGame(q);
        assert.ok(game,q.prompt);
        const steps=new Set([0]),heard=new Set();
        for(const step of steps){
          const model=game.play(step);
          assert.ok(model?.visual&&model.guide&&model.actions.length,q.prompt+' step '+step);
          if(model.speech){
            assert.ok(app.isEnglishChoice(model.speech),q.prompt+' → '+model.speech);
            heard.add(model.speech);
          }
          for(const a of model.actions)if(!a.disabled){
            assert.ok(a.label&&Number.isSafeInteger(a.step)&&a.step>=0&&a.step<32);
            steps.add(a.step);
          }
        }
        assert.ok(heard.size,q.prompt);
        if(app.isEnglishChoice(q.answer))assert.ok([...heard].some(s=>s.includes(q.answer)),q.prompt+' → '+q.answer);
      }
    }
    assert.deepEqual([...grades].sort((a,b)=>a-b),[4,5,6,7,8,9,10,11,12]);
  });
}
