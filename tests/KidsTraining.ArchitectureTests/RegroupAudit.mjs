import assert from 'node:assert/strict';

const parts = tree => Array.isArray(tree) ? tree.flatMap(parts) :
  tree?.type ? [tree.props, ...parts(tree.children)] : [];
const values = (tree, key) => parts(tree).map(p=>p[key]).filter(n=>n!==undefined);
const total = amounts => amounts.reduce((sum,v)=>sum+v,0);

export function auditRegroup(Component,observe,violated){
  const name='place value blocks and Japanese money';
  const random=Math.random;
  let seed=145;
  Math.random=()=>((seed=(Math.imul(seed,1664525)+1013904223)>>>0)/4294967296);
  try{
    const app=new Component();
    app.props||={};
    app.state.settings={...app.defaultSettings(),preferSchoolGrade:true};
    const inspect=q=>{
      const initial=app.problemDiagram(q,false),worked=app.workedDiagram(q);
      assert.equal(worked?.type,'svg',q.prompt);
      assert.deepEqual(initial,app.problemDiagram({...q,answer:'秘密'},false));
      assert.doesNotMatch(JSON.stringify(worked),/undefined|NaN|Infinity/);
      return {initial,worked};
    };
    for(const [a,b,add,tier] of [[8,5,true,2],[27,9,true,4],[90,70,true,4],[130,80,false,4],[13,8,false,3],[71,16,false,4],[800,500,true,5]]){
      const q={grade:2,difficulty:tier,prompt:a+(add?' + ':' - ')+b,answer:String(add?a+b:a-b),
        ...add?{topic:'add',n1:a,n2:b}:{topic:'sub',a,b}};
      const {initial,worked}=inspect(q);
      if(tier<=2)assert.equal(initial,null);
      else assert.equal(initial.props['data-diagram'],add?'carry-blocks':'borrow-blocks');
      assert.match(worked.props['aria-label'],new RegExp(q.answer+'。$'));
      let exchanged=false;
      for(let i=0;i<28;i++){
        const model=app.learningActivity(q,i);
        const rods=values(model.visual,'data-bundle'),blocks=values(model.visual,'data-single');
        assert.equal(total(rods)+total(blocks),add?a+b:a,q.prompt);
        const next=model.actions[0];
        if(next.disabled)break;
        if(/ばらす|まとめる/.test(next.label)){
          const after=app.learningActivity(q,next.step).visual;
          assert.equal(values(after,'data-bundle').length-rods.length,add?1:-1);
          assert.equal(values(after,'data-single').length-blocks.length,add?-10:10);
          exchanged=true;
        }
      }
      assert.ok(exchanged,q.prompt);
      observe(name);
    }
    for(const prompt of ['8 + 5 + 3','8 + □ = 13','8 + (2 + 3)']){
      assert.equal(app.regroupDiagram({grade:1,topic:'add',n1:8,n2:5,prompt},true),null);
    }
    const seen=new Set();
    for(const grade of [1,2,3]){
      const p=app.ensureLearningProfile({grade,name:'テスト',stars:0,xp:0,mastery:{}});
      app.setState({profiles:[p],profileIdx:0,screen:'start'});
      for(let stage=1;stage<=5;stage++)for(let i=0;i<32;i++){
        const q=app.genFor('math.g'+grade+'.money',p,stage);
        const before=structuredClone(q),plan=app.shoppingPlan(q);
        assert.ok(plan,q.prompt);
        const {initial,worked}=inspect(q);
        if(q.isMoney)assert.equal(initial,null);
        else assert.equal(initial?.type,'svg',q.prompt);
        const amount=plan.result.text.endsWith('まい')?plan.result.pieces.length:total(plan.result.pieces);
        assert.equal(amount,parseInt(q.answer,10),q.prompt);
        const expected=[...plan.inputs,plan.result].flatMap(row=>row.pieces);
        assert.deepEqual(values(worked,'data-coin-yen'),expected.filter(v=>v<1000));
        assert.deepEqual(values(worked,'data-note-yen'),expected.filter(v=>v===1000));
        assert.deepEqual(q,before);
        if(seen.has(plan.kind))continue;
        seen.add(plan.kind);
        const count=plan.spent||plan.moves?.length||q.moneyPieces.length;
        const finished=app.learningActivity(q,count);
        assert.ok(finished.actions[0].disabled);
        assert.equal(finished.actions[1].step,count-1);
        assert.deepEqual(finished,app.learningActivity(q,count+1));
      }
    }
    assert.deepEqual([...seen].sort(),['change','count','exchange','missing','spent','sum','total']);
    assert.equal(app.shoppingPlan({moneyPlan:{kind:'change',paid:1000,price:-1}}),null);
  }catch(error){
    violated(name,error.message,error.stack);
  }finally{
    Math.random=random;
  }
}
