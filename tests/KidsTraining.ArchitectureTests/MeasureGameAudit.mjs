import assert from 'node:assert/strict';

const nodes = tree => Array.isArray(tree) ? tree.flatMap(nodes) :
  tree?.type ? [tree, ...nodes(tree.children)] : [];
const marked = (tree, attr) => nodes(tree).filter(el => attr in el.props);
const button = (tree, label) => nodes(tree).find(el => el.type === 'button' && el.children.includes(label));

export function auditMeasureGames(Component, observe, violated) {
  const check = (name, run) => {
    const label = 'measurement games: ' + name;
    const app = new Component();
    app.props ||= {};
    app.state.settings = {...app.defaultSettings(), preferSchoolGrade:true};
    observe(label);
    try { run(app); } catch (error) { violated(label, error.message, error.stack); }
  };
  const profile = (app, grade) => {
    const p = app.ensureLearningProfile({grade, name:'テスト', stars:0, xp:0, mastery:{}});
    app.setState({profiles:[p], profileIdx:0, screen:'start'});
    return p;
  };
  check('every generated grade 2 and 3 measure question offers a playable task', app => {
    for (const grade of [2,3]) {
      const p = profile(app,grade);
      const games = new Set();
      for (let i=0;i<1000;i++) {
        const q = app.genFor('math.g'+grade+'.measure',p,i%5+1);
        const model = app.learningActivity(q,0);
        assert.ok(model?.launcher && model.actions.some(a=>!a.disabled),q.prompt);
        games.add(model.launcher);
        assert.deepEqual(app.learningActivity({...q,answer:'?',choices:[]},0),model,q.prompt);
      }
      assert.equal(games.size, grade===2?3:5);
    }
  });
  check('the familiar task is shared by the prompt, game and reader', app => {
    const q={topic:'measure',grade:2,prompt:'1L は 何dL？',answer:'10dL'};
    assert.equal(app.measurePrompt(q),'えんそくの 水 1Lは 何dL？');
    assert.equal(app.primaryPromptText(q),'えんそくの 水 1リットルは なんデシリットル？');
    assert.deepEqual(app.promptRich(q),app.withFurigana(app.measurePrompt(q)));
    assert.equal(q.prompt,'1L は 何dL？');
    assert.equal(app.measurePrompt({...q,prompt:'ぎゅうにゅうパックの かさ に あう たんいは？'}),null);
    assert.equal(app.measurePrompt({...q,topic:'story'}),null);
  });
  check('water targets use the original quantities and recover after overfilling', app => {
    for (const [prompt,base,pours,extra] of [
      ['1L は 何dL？',0,10], ['1dL は 何mL？',0,1], ['89dL は 何L何dL？',0,89],
      ['1500mL は 何L何dL？',0,15], ['4L2dL + 1L3dL は？',42,13],
      ['1L - 8dL は？',8,2], ['9L5dL - 7L2dL は？',72,23],
      ['ます',0,13,{subtype:'dl-cups',visual:{cups:13}}],
      ['すいとう',3,7,{subtype:'capacity-fill',visual:{full:1,inside:3}}],
    ]) {
      const q = {topic:'measure',grade:2,prompt,...extra};
      const task = n=>app.learningActivity(q,n);
      for (const delta of [-1,0,1]) {
        const model = task(pours+delta);
        assert.equal(model.visual.props['data-fill'],['under','exact','over'][delta+1],prompt);
        assert.equal(model.visual.props['data-water-dl'],base+pours+delta);
        const bottles = marked(model.visual,'data-packed-litre');
        assert.equal(bottles.length, Math.max(0,Math.floor((base+pours+delta-1)/10)));
        const keys = model.visual.children.filter(el=>el?.props.key!=null).map(el=>el.props.key);
        assert.equal(new Set(keys).size,keys.length,'bottles and graduations must have distinct keys');
      }
      const back = task(pours+1).actions.find(a=>a.label==='− 1dL');
      assert.equal(task(back.step).visual.props['data-fill'],'exact');
      assert.equal(task(-1),null);
      assert.equal(task(101),null);
    }
    for (const q of [{prompt:'1cm は 何mm？'},{prompt:'10mL は 何L何dL？'},
        {subtype:'capacity-fill',visual:{full:1,inside:20}},{subtype:'dl-cups',visual:{cups:Infinity}}]) {
      assert.equal(app.waterActivity(q,0),null);
    }
  });
  check('a tilted cup releases one dL, after the flight time, without losing water', app => {
    for(let from=0;from<100;from++){
      let previous=from;
      for(let i=0;i<=82;i++){
        const f=app.waterFrame(from,i/100);
        assert.ok(f.level>=previous&&f.level<=from+1);
        assert.ok(f.angle>=0&&f.angle<=90);
        assert.doesNotMatch(f.stream+f.pool,/NaN|Infinity/);
        if(i===8) {
          assert.ok(f.stream && f.angle>0);
          assert.equal(f.level,from);
        }
        if(i===36)assert.ok(f.level>from&&f.level<from+1);
        if(i===82)assert.deepEqual([f.level,f.angle,f.stream],[from+1,0,'']);
        previous=f.level;
      }
    }
  });
  check('measured lengths, weights and return journeys hit their targets', app => {
    const task = (q,n)=>app.learningActivity({topic:'measure',grade:3,...q},n);
    const ribbon = {subtype:'ruler-span',visual:{start:3,end:11}};
    const basket = {subtype:'mass-net',visual:{whole:'1200g',first:'かご 300g'}};
    const walk = {subtype:'distance-return',visual:{distance:'1km200m'}};
    for(const offset of [-1,0,1]){
      const mark=marked(task(ribbon,8+offset).visual,'data-ribbon-fit')[0].props;
      assert.equal(mark['data-ribbon-length'],8+offset);
      assert.equal(mark['data-ribbon-fit'],['short','exact','long'][offset+1]);
      const beam=marked(task(basket,9+offset).visual,'data-balance')[0].props;
      assert.equal(Math.sign(beam.y2-beam.y1),offset);
      const walker=marked(task(walk,24+offset).visual,'data-walk-fit')[0].props;
      assert.equal(walker['data-walk-metres'],2400+offset*100);
      assert.equal(walker['data-walk-fit'],['under','exact','over'][offset+1]);
    }
    assert.match(task({prompt:'ぎゅうにゅうパックの かさ に あう たんいは？'},4).guide,/1L/);
    assert.equal(task({prompt:'5kg は 何g？',grade:2},0),null);
  });
  check('a free game and a quiz keep their progress and scoring separate', app => {
    const p=profile(app,2);
    const before=JSON.stringify(p);
    app.openUnitPicker(2,'math','math.g2.measure');
    const games=()=>app.renderVals().unitPicker.games;
    button(games(),'みずくみゲーム').props.onClick();
    const q=app.state.learningTool.question;
    const add=button(games(),'＋ 1dL');
    add.props.onClick();
    add.props.onClick();
    assert.equal(app.state.learningTool.step,1);
    button(games(),'はじめから').props.onClick();
    assert.equal(app.state.learningTool.step,0);
    const close={currentTarget:{closest:()=>null}};
    nodes(games()).find(el=>el.type==='dialog').props.onCancel(close);
    assert.equal(app.state.learningTool,null);
    assert.equal(app.state.screen,'unit-picker');
    assert.equal(JSON.stringify(p),before);
    const item={...q,answer:'7dL',choices:['7dL','3dL','5dL','1dL'],mode:'choices',unitId:'math.g2.measure',difficulty:3};
    const session={questions:[item],idx:0,rolePlan:['target'],correct:0};
    app.setState({...app.freshQ(),screen:'quiz',session,choiceMiss:1});
    const view=()=>app.renderVals().learningActivity;
    button(view(),'みずくみゲーム').props.onClick();
    for(let i=0;i<7;i++)button(view(),'＋ 1dL').props.onClick();
    assert.equal(app.state.learningTool.step,7);
    const stale=button(view(),'＋ 1dL');
    button(view(),'もんだいに もどる').props.onClick(close);
    stale.props.onClick();
    assert.equal(app.state.learningTool,null);
    assert.deepEqual([app.state.screen,app.cur(),session.idx,session.correct,app.state.choiceMiss],
      ['quiz',item,0,0,1]);
    assert.equal(JSON.stringify(p),before);
  });
}
