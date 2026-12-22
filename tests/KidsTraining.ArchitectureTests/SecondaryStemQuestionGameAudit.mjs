import assert from 'node:assert/strict';

// Compare the visible calculation, not a private answer field. Target real bank
// entries by a distinctive clause so two different tasks on one skill cannot mix.
function visible(node){
  if(typeof node==='string'||typeof node==='number')return String(node);
  if(Array.isArray(node))return node.map(visible).join('');
  if(!node||node.type==='rt')return '';
  const text=visible(node.children);
  return node.type==='sup'&&text==='2'?'²':text;
}

export function auditSecondaryStemQuestionGame(Component,observe,violated){
  const app=new Component();
  const questions=[];
  for(const unit of app.curriculumCatalog()){
    if(unit.grade<7)continue;
    for(const item of unit.questions||[])questions.push({...item,grade:unit.grade,unitId:unit.id});
  }
  const check=(skill,fragment,steps,expected)=>{
    const name='STEM question game: '+skill+' '+fragment;
    observe(name);
    try{
      const q=questions.find(item=>item.skill===skill&&item.prompt.includes(fragment));
      assert.ok(q,'authored scenario missing');
      const game=app.questionGame(q);
      assert.ok(game,'no game');
      let model=game.play(0);
      for(let i=1;i<=steps;i++){
        const action=model.actions.find(a=>!a.disabled&&a.step===i);
        assert.ok(action,'unreachable observation '+i);
        model=game.play(action.step);
      }
      const display=visible(model.visual).replace(/\s/g,'');
      assert.ok(display.includes(expected),'expected '+expected+' in '+display);
      assert.equal(game.play(-1),null);
      assert.equal(game.play(101),null);
    }catch(error){violated(name,error.message,error.stack);}
  };
  check('linear-unit-price','470円',13,'合計470円');
  check('linear-two-step','3x-4=11',5,'3×5-4＝11');
  check('mixed-price-count','1150円',3,'合計1150円');
  check('substitution','x+y=9',3,'x＝3y＝6');
  check('eliminate-by-addition','x-y=1',4,'x＝4y＝3');
  check('direct-proportion-value','y=-4x',3,'y＝-12');
  check('direct-proportion-constant','点(-2, -8)',7,'y＝20');
  check('direct-proportion-constant','点(2, -6)',3,'y＝-6');
  check('quadratic-factorization','x²-5x+6',3,'(x-2)(x-3)');
  check('quadratic-rectangle','写真',6,'7cm×横12cm＝84cm²');
  check('quadratic-rectangle','広場',3,'4m×横9m＝36m²');
  check('quadratic-maximum-model','長さ24m',5,'6m×横6m＝36m²');
  check('closed-interval-max','噴水',2,'高さ8m');
  check('closed-interval-max','保管庫',5,'温度13℃');
  check('closed-interval-max','予想利益',3,'利益39千円');
  check('arithmetic-term','公差4',7,'＝33');
  check('arithmetic-series','初項4',9,'＝175');
  check('vector-linear-combination','a=(5,2)',5,'(13,0)');
  check('map-distances','地図ア',7,'イ1cmあたり200m4cm→800m');
  check('map-distances','1.5km',6,'6cm→1500m');
  check('gis-overlays','道路が6cm',6,'6cm→1500m');
  check('queue-simulation','待ち2件',6,'待ち5件');
  check('queue-simulation','到着は順に',6,'待ち1件');
  check('queue-simulation','初めに3件',4,'待ち0件');
  check('reflection-angle','30度',2,'入射角60°');
  check('reflection-angle','垂直に入った',1,'同じ道を逆向き');
  check('light-path','鏡で跳ね返る',1,'鏡で光が跳ね返る');
  check('ohm-law','12Ω',6,'0.5A');
  check('ohm-law','0.2A',3,'20Ω');
  check('ohm-comparison','5Ωと10Ω',1,'5Ω→0.2A10Ω→0.1A');
  check('series-circuit','3Ωと7Ω',2,'10Ω');
  check('parallel-circuit','300mA',2,'合流後0.4A');
  check('parallel-circuit','0.7A',2,'枝②0.5A');
  check('mechanical-energy','50J',32,'運動32J');
  check('mechanical-energy','6J',6,'位置の増加5J');
  check('electrical-energy-forward','映写機',30,'78000J');
  check('electrical-energy-forward','温室',5,'0.9kWh');
  check('electrical-energy-forward','節約',30,'4.2kWh');
  check('electrical-energy-inverse','7200J',2,'120秒');
  check('kinetic-energy-forward','8m/s',8,'64J');
  check('kinetic-energy-inverse','25J',5,'5m/s');
  check('heat-capacity-forward','8K',8,'3360J');
  check('heat-capacity-inverse','5040J',12,'12K');
}
