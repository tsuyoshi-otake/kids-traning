import assert from 'node:assert/strict';
import { auditSecondaryGames } from './SecondaryGameAudit.mjs';

const nodes = tree => Array.isArray(tree) ? tree.flatMap(nodes) :
  tree?.type ? [tree,...nodes(tree.children)] : [];
const button = (tree,name) => nodes(tree).find(el=>el.type==='button'&&el.children.includes(name));
const description = model => model.visual.props['aria-label'];
const diagram = model => model.visual.props['data-diagram'];
const close = {currentTarget:{closest:()=>null}};

// Follow the available controls, including the intermediate steps on a retry.
function playThrough(play,...labels) {
  let model=play(0);
  for(const label of labels){
    const choice=model.actions.find(a=>a.label===label&&!a.disabled);
    assert.ok(choice,model.title+' missing '+label+' after '+model.guide);
    model=play(choice.step);
  }
  return model;
}

export function auditEverydayGames(Component,observe,violated) {
  const check=(name,run)=>{
    const label='everyday games: '+name;
    const app=new Component();
    app.props ||= {};
    app.state.settings={...app.defaultSettings(),preferSchoolGrade:true};
    observe(label);
    try { run(app); } catch(error){ violated(label,error.message,error.stack); }
  };
  check('all games have finite, replayable actions with accessible feedback',app=>{
    const seen=new Set();
    for(const unit of app.curriculumCatalog()){
      for(const {name,play} of app.everydayGames(unit.id)){
        if(seen.has(name))continue;
        seen.add(name);
        const steps=new Set([0]);
        for(const n of steps){
          const model=play(n);
          assert.ok(model?.title&&model.guide&&description(model),name+' step '+n);
          assert.deepEqual(model,play(n));
          assert.doesNotMatch(JSON.stringify(model),/NaN|undefined|Infinity/);
          if(unit.topicId==='eigo'){
            const visible=nodes(model.visual).filter(el=>el.type==='text').flatMap(el=>el.children).join(' ');
            assert.ok(app.isEnglishChoice(model.speech)&&visible.includes(model.speech),name+' step '+n);
          }
          const available=model.actions.filter(a=>!a.disabled&&a.step!==n);
          assert.ok(available.length,name+' dead end at '+n);
          for(const a of available){
            assert.ok(a.label&&Number.isInteger(a.step)&&a.step>=0&&a.step<128);
            steps.add(a.step);
          }
        }
      }
    }
    assert.equal(seen.size,41);
  });
  check('a changed destination keeps the courier and cargo, and all orders can be delivered',app=>{
    const delivery=(...labels)=>playThrough(n=>app.deliveryGame(n),...labels);
    const wrong=['ねこは','パンを','えきへ','しゅっぱつ！'];
    assert.match(delivery(...wrong).guide,/どこで/);
    const first=[...wrong,'いきさきを かえる','いえへ','しゅっぱつ！'];
    assert.match(description(delivery(...first)),/ねこは パンを いえへ とどける/);
    const second=['つぎの おねがい','いぬは','えほんを','えきへ','しゅっぱつ！'];
    assert.match(delivery(...first,...second,'つぎの おねがい','ねこは','えほんを','いえへ','しゅっぱつ！').guide,/３かい/);
  });
  check('stationery is counted by shape, with sound changes and recoverable mismatches',app=>{
    const shop=(...labels)=>playThrough(n=>app.shopGame(n),...labels);
    const pencil='いろえんぴつ',add='＋ 1',give='わたす',next='つぎの おきゃくさん';
    assert.match(description(shop(pencil)),/いっぽん/);
    assert.match(description(shop(pencil,add)),/にほん/);
    assert.match(shop('おりがみ',give).guide,/ほそくて/);
    assert.match(shop(pencil,give).guide,/もう すこし/);
    const first=['おりがみ',give,pencil,add,add,give];
    assert.match(description(shop(...first)),/さんぼん。スタンプ 1こ/);
    assert.match(shop(...first,next,'ノート',add,give).guide,/おおい/);
    const second=[next,'ノート',add,give,'− 1',give];
    assert.match(description(shop(...first,...second)),/いっさつ。スタンプ 2こ/);
    assert.match(description(shop(...first,...second,next,'おりがみ',add,give)),/にまい。スタンプ 3こ/);
  });
  check('a vague memo prompts questions, a wrong landmark sends Yui to the pond',app=>{
    const show='ゆいに見せる',day='日付を変える',time='時こくを変える',place='場所を変える';
    const result=(...actions)=>playThrough(n=>app.invitationGame(n),...actions,show).outcome;
    assert.equal(result(),'date');
    assert.equal(result(day,day),'time');
    assert.equal(result(day,day,time),'place');
    assert.equal(result(day,day,time,place),'pond');
    assert.equal(result(day,day,time,place,show,place),'met');
  });
  check('the lamp needs both contacts, and only tests with a closed switch count',app=>{
    const light=(...actions)=>playThrough(n=>app.lightGame(n),...actions);
    const on='スイッチを いれる',clip='てつの クリップ',paper='かみ',foil='アルミはく';
    assert.equal(light(clip).tested,0);
    assert.equal(light(on).lit,false);
    assert.equal(light(on,paper).lit,false);
    assert.equal(light(on,paper,clip).lit,true);
    const all=[on,paper,clip,foil];
    assert.equal(light(...all).tested,3);
    assert.equal(light(...all).lit,true);
    assert.equal(light(...all,'はずす').lit,false);
    assert.equal(light(...all,'スイッチを きる').lit,false);
    assert.match(description(light(...all,'はずす')),/てつ ついた、かみ つかない、アルミ ついた/);
  });
  check('distance, direction and records change only on a trial',app=>{
    const run='はしらせる！',trial=(power,...labels)=>playThrough(n=>app.carGame(power,n),...labels);
    const d=model=>nodes(model.visual).find(el=>'data-distance' in el.props).props['data-distance'];
    assert.equal(d(trial('wind',run)),2);
    assert.equal(d(trial('wind',run,'つよい')),0);
    assert.match(description(trial('wind',run,'つよい',run)),/よわい 2m、ふつう ？、つよい 5m/);
    assert.ok(d(trial('rubber',run))<d(trial('rubber','6cm',run)));
    assert.match(trial('rubber','9cm',run).guide,/とおりすぎた/);
    assert.equal(d(trial('motor',run)),1);
    assert.equal(d(trial('motor','電池を逆にする',run)),-1);
    assert.equal(d(trial('motor','電池を逆にする','2こを直列に',run)),-2);
  });
  check('swing period depends on length, and seesaw balance on both mass and distance',app=>{
    const swing=(...steps)=>playThrough(n=>app.swingGame(n),...steps);
    const longer='10cm長く',add='100gを足す',move='支点からはなれる';
    assert.ok(Math.abs(swing(longer,longer).period/swing().period-Math.SQRT2)<1e-9);
    assert.ok(swing(longer,longer,add).synced);
    assert.equal(swing(longer,longer,add).period,swing(longer,longer).period);
    const tilt=(...steps)=>playThrough(n=>app.seesawGame(n),...steps).tilt;
    assert.equal(tilt(),-1);
    assert.equal(tilt(move,move,move),0);
    assert.equal(tilt(move,add),0);
    assert.equal(tilt(move,add,move),1);
  });
  check('a compass works even upside down, with the mailbox before the park',app=>{
    const walk=(mode,...labels)=>playThrough(n=>app.townWalkGame(mode,n),...labels);
    const pin=model=>nodes(model.visual).find(el=>'data-position' in el.props).props;
    const path=['ひがし','きた','ひがし','きた'];
    const normal=walk('north-up','ひがし'),flipped=walk('south-up','ひがし');
    assert.equal(pin(normal)['data-position'],pin(flipped)['data-position']);
    assert.ok(pin(normal).cy>pin(flipped).cy);
    for(const mode of ['north-up','south-up']){
      assert.match(walk(mode,'ひがし','ひがし','きた','きた').guide,/ポストに/);
      assert.match(walk(mode,...path).guide,/とうちゃく/);
    }
  });
  check('bakery restocks against weekday demand and allows a zero delivery',app=>{
    const add='＋ 1こ',sell='とどけて うる',empty='はこばず うる',next='つぎの ひへ';
    const shop=(...steps)=>playThrough(n=>app.bakeryGame(n),...steps);
    assert.match(shop(empty).guide,/たりない/);
    const extra=[add,add,add,add,sell];
    assert.match(shop(...extra).guide,/うれのこり/);
    const monday=[...extra,'つみなおす','− 1こ',sell];
    assert.match(shop(...monday).guide,/ぴったり/);
    assert.match(shop(...monday,next,...Array(6).fill(add),sell,next,empty).guide,/ぴったり/);
  });
  check('a truck serves the local store, a rail bridge reaches the far bank',app=>{
    const truck='みせへ トラック',train='かもつれっしゃ',tag='さんちの ふだ';
    const trip=(...labels)=>playThrough(n=>app.produceGame(n),...labels);
    assert.match(trip(train).guide,/せんろは ない/);
    const local=[truck,'ねだんの ふだ'];
    assert.match(trip(...local).guide,/とれた ばしょ/);
    const transfer=[...local,tag,'つぎの おみせへ',truck,'はたけに もどる','えきへ トラック',truck];
    assert.match(trip(...transfer).guide,/みちが ない/);
    assert.match(trip(...transfer,train,truck,tag).guide,/どちらの みせにも/);
  });
  check('an early opening preserves the items prepared for the school festival',app=>{
    const open='店を開く',stall=(...steps)=>playThrough(n=>app.reuseGame(n),...steps);
    const first=['マイバッグを持つ','道具をつめる',open];
    assert.equal(stall(open).needed,3);
    assert.equal(stall(...first).needed,2);
    const end=stall(...first,'準備にもどる','びんを洗う','ペンをさす','古新聞を集める','工場で紙にする',open);
    assert.ok(end.opened&&end.needed===0);
  });
  check('a town can fund any pair of projects, with distinct planned and actual costs',app=>{
    const projects=['図書館の本','ベンチ','街灯'],build='町を変える';
    const budget=(...labels)=>playThrough(n=>app.townBudgetGame(n),...labels);
    const all=budget(...projects);
    assert.match(description(all),/不足 25万円/);
    assert.ok(all.actions.find(a=>a.label===build).disabled);
    for(const [i,expense] of [57,61,50].entries()){
      const plan=[...projects,projects[i],build];
      assert.ok(description(budget(...plan)).includes('決算 '+expense+'万円'));
      assert.match(description(budget(...plan,'別の案を試す')),/計画/);
    }
  });
  check('English directions turn the traveller in place before moving',app=>{
    const walk=(...labels)=>playThrough(n=>app.townWalkGame('english',n),...labels);
    const go='Go straight.',east='Turn right.',north='Turn left.';
    const position=model=>nodes(model.visual).find(el=>'data-position' in el.props).props['data-position'];
    assert.equal(position(walk(go)),0,'pond');
    assert.equal(position(walk(east)),0);
    const edge=walk(east,go,go);
    assert.equal(position(edge),2);
    assert.ok(edge.actions.find(a=>a.label===go).disabled);
    assert.equal(walk(east,go,go,north,go,go).speech,'Thank you!');
  });
  check('fruit orders agree in number and return the fruit actually requested',app=>{
    const fruit=(...labels)=>playThrough(n=>app.picnicGame(n),...labels);
    const order='ちゅうもんする',retry='たのみなおす',next='つぎの メモ';
    const wrong=['Two','bananas',order];
    assert.match(description(fruit(...wrong)),/バナナ2こ/);
    const first=[...wrong,retry,'apples',order];
    assert.equal(fruit(...first).speech,'Two apples, please.');
    const second=[...first,next,'One','orange',order];
    assert.equal(fruit(...second).speech,'One orange, please.');
    assert.match(fruit(...second,next,'Three','bananas',order).guide,/しゅっぱつ/);
  });
  check('ask each friend their preference and exchange a wrong balloon',app=>{
    const give='わたす',ask='すきな いろを きく',next='つぎの こへ';
    const gift=(...labels)=>playThrough(n=>app.balloonGame(n),...labels);
    const wrong=[ask,'Blue, please.',give];
    assert.equal(gift(...wrong).speech,'I like yellow.');
    const final=gift(...wrong,'Yellow, please.',give,next,ask,'Red, please.',give,next,ask,'Blue, please.',give);
    assert.deepEqual(nodes(final.visual).map(el=>el.props['data-balloon']).filter(Boolean),['yellow','red','blue']);
    assert.equal(final.speech,'Thank you!');
  });
  check('club interviews remember a declined invitation and two successful meetups',app=>{
    const club=(...labels)=>playThrough(n=>app.clubGame(n),...labels);
    const ask='Can you play tennis?',when='When do you practice?',invite="Let's play on Friday!",back='ほかの子に聞く';
    const busy=['Mia',ask,when,invite];
    assert.match(club(...busy).speech,/busy/);
    assert.match(description(club(...busy,back)),/Monday/);
    const friday=[...busy,back,'Ken',ask,back,'Yui',ask,when,invite];
    assert.match(club(...friday).speech,/See you on Friday/);
    assert.match(club(...friday,'つぎはサッカー','Ken','Can you play soccer?',when,"Let's play on Monday!").speech,/See you on Monday/);
  });
  check('a postcard changes the imagined scene but preserves the actual photo',app=>{
    const card=(...labels)=>playThrough(n=>app.postcardGame(n),...labels);
    const show='友だちに見せる',place='場所を変える',activity='遊びを変える',next='次の写真';
    assert.match(description(card(show)),/写真は公園.*想像は海辺/);
    const first=[show,place,show];
    assert.match(description(card(...first)),/想像は公園でボール遊び/);
    const second=[...first,next,activity,show];
    assert.match(card(...second).speech,/beach\. I flew a kite/);
    assert.match(card(...second,next,place,activity,show).guide,/伝わった/);
  });
  check('English replay stops on a move or close, ignores late events and works without audio',app=>{
    const p=app.ensureLearningProfile({grade:3,name:'テスト',stars:0,xp:0,mastery:{}});
    app.setState({profiles:[p],profileIdx:0,screen:'start',muted:false});
    app.openUnitPicker(3,'english','english.g3.eigo');
    const view=()=>app.renderVals().unitPicker.games,read='🔊 えいごを きく',calls=[];
    let stops=0;
    app.englishSpeechAvailable=()=>true;
    app.drillSpeak=(text,end,english,slow,checkStart)=>{calls.push({text,end,english,checkStart});return true;};
    app.stopDrillSpeech=()=>{stops++;};
    try{
      button(view(),'くだものやさん').props.onClick();
      const old=button(view(),read).props.onClick;
      old();
      assert.equal(calls[0].text,'How many?');
      assert.equal(calls[0].english,true);
      assert.equal(calls[0].checkStart,true);
      button(view(),'Two').props.onClick();
      assert.equal(stops,1);
      old();
      assert.equal(calls.length,1);
      button(view(),read).props.onClick();
      calls[0].end(false);
      assert.equal(app.state.speakingEnglish,'Two');
      button(view(),'■ とめる').props.onClick();
      assert.equal(stops,2);
      app.setState({muted:true});
      assert.equal(button(view(),read),undefined);
      button(view(),'apples').props.onClick();
      app.setState({muted:false});
      app.englishSpeechAvailable=()=>false;
      assert.equal(button(view(),read),undefined);
      button(view(),'ちゅうもんする').props.onClick();
      app.englishSpeechAvailable=()=>true;
      const replay=button(view(),read).props.onClick;
      replay();
      assert.equal(calls[2].text,'Two apples, please.');
      calls[2].end(false);
      assert.ok(nodes(view()).some(el=>el.props.role==='status'&&el.children.join('').includes('おとが でなかった')));
      button(view(),read).props.onClick();
      assert.equal(calls[3].text,'Two apples, please.');
      nodes(view()).find(el=>el.type==='dialog').props.onCancel(close);
      assert.equal(stops,3);
      calls[3].end(false);
      replay();
      assert.equal(calls.length,4);
      assert.equal(app.state.speakingEnglish,'');
      assert.equal(app.state.englishReadError,false);
    }finally{app.stopEnglishSpeech();}
  });
  auditSecondaryGames(check,playThrough);
  check('secondary game speech follows the current invitation and stops on return',app=>{
    const p=app.ensureLearningProfile({grade:10,name:'テスト',stars:0,xp:0,mastery:{}});
    app.setState({profiles:[p],profileIdx:0,screen:'start',muted:false});
    app.openUnitPicker(10,'english','english.g10.communication-1');
    const view=()=>app.renderVals().unitPicker.games,read='🔊 英語を聞く',heard=[];
    app.englishSpeechAvailable=()=>true;
    app.drillSpeak=text=>{heard.push(text);return true;};
    app.stopDrillSpeech=()=>{};
    try{
      button(view(),'変更連絡と乗換').props.onClick();
      button(view(),read).props.onClick();
      assert.ok(button(view(),'■ 停止'));
      button(view(),'Sounds good!').props.onClick();
      button(view(),read).props.onClick();
      assert.deepEqual(heard,["Let's see a movie on Saturday!",'Meet at Park Station at three.']);
      button(view(),'閉じる').props.onClick(close);
      assert.equal(app.state.speakingEnglish,'');
      assert.equal(app.state.learningTool,null);
    }finally{app.stopEnglishSpeech();}
  });
  check('unit samples and real questions open the same games without changing learner evidence',app=>{
    let primary=0,secondary=0;
    for(const unit of app.curriculumCatalog()){
      const games=app.everydayGames(unit.id);
      if(!games.length)continue;
      const p=app.ensureLearningProfile({grade:unit.grade,name:'テスト',stars:0,xp:0,mastery:{}});
      app.setState({profiles:[p],profileIdx:0,screen:'start',session:null});
      const samples=new Map();
      const authored=unit.grade>=7?unit.questions:null;
      for(let i=0;i<(authored?.length??400);i++){
        const item=authored?.[i],q=app.genFor(unit.id,p,item?.stage??i%5+1,item);
        const game=games.find(g=>g.matches(q));
        if(game)samples.set(game.name,q);
        if(q.skill==='gis-overlays'&&q.prompt.includes('等高線'))assert.ok(!game);
        if(q.skill==='market-mechanism'&&q.prompt.includes('限界費用'))assert.ok(!game);
        if(q.skill==='light-path'&&q.prompt.includes('水へ'))assert.ok(!game);
        if(q.skill==='fair-comparison'&&!/風|ゴム/.test(q.prompt))assert.ok(!game);
      }
      for(const {name,play} of games){
        const q=samples.get(name);
        assert.ok(q,unit.id+' has no question for '+name);
        const original=JSON.stringify(p),expected=diagram(play(0));
        const tryGame=view=>{
          button(view(),name).props.onClick();
          assert.equal(nodes(view()).find(el=>el.props['data-diagram'])?.props['data-diagram'],expected);
          const controls=nodes(view()).find(el=>el.props.className==='kt-tool-actions');
          const act=controls.children.find(el=>!el.props.disabled).props.onClick;
          act();
          const changed=app.state.learningTool.step;
          assert.notEqual(changed,0);
          act();
          assert.equal(app.state.learningTool.step,changed,'stale double tap');
          if(unit.grade>=7)assert.ok(!nodes(view()).some(el=>el.props.className==='kt-tool-prompt'));
          button(view(),unit.grade>=7?'最初から':'はじめから').props.onClick();
          assert.equal(app.state.learningTool.step,0);
          nodes(view()).find(el=>el.type==='dialog').props.onCancel(close);
          act();
          assert.equal(app.state.learningTool,null);
          assert.equal(JSON.stringify(p),original);
        };
        app.setState({screen:'start',session:null});
        app.openUnitPicker(unit.grade,unit.subjectId,unit.id);
        tryGame(()=>app.renderVals().unitPicker.games);
        assert.equal(app.state.screen,'unit-picker');
        const session={questions:[q],idx:0,rolePlan:['target'],correct:0};
        app.setState({...app.freshQ(),screen:'quiz',session,choiceMiss:1});
        const before=structuredClone(session);
        tryGame(()=>app.renderVals().learningActivity);
        assert.equal(app.state.screen,'quiz');
        assert.equal(app.state.choiceMiss,1);
        assert.deepEqual(app.state.session,before);
        if(unit.grade>=7)secondary++;else primary++;
      }
    }
    assert.equal(primary,32);
    assert.equal(secondary,35);
  });
}
