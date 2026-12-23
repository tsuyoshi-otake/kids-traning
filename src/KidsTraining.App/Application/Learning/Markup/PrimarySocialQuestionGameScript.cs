namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string PrimarySocialQuestionGameScript = """
  primarySocialQuestionGame(q,step){
    const p=q.prompt;
    switch(q.skill){
      case 'map-direction':case 'map-directions':case 'route-order':return this.inquiryMap(q,step);
      case 'shop-labels':{
        const item=p.includes('りんご')?'りんご':'トマト';
        return this.inquiryTrials(step,item+'の ふだ','ふだを めくろう。お金は「円」、とれた ばしょは 町の 名まえが めじるしだよ。',
          (q.choices||[]).map((text,i)=>[(i+1)+'まいめ',text]));
      }
      case 'shop-sales-planning':
        return this.inquiryTrials(step,'パンの しいれ','よう日ごとの メモを みて、パンの のこりを へらそう。',[
          ['よく うれる 日','いつもと 同じだと、たりなくなる'],['あまり うれない 日','いつもと 同じだと、のこる']]);
      case 'product-delivery':case 'food-distribution':case 'choose-transport':case 'inventory-planning':
        return this.inquirySupply(q,step);
      case 'reuse-recycling':case 'waste-prevention':
        return this.inquiryReuse(q,step);
      case 'budget-allocation':case 'budget-documents':case 'public-services':
        return this.inquiryBudget(q,step);
      default:return null;
    }
  }
  inquiryMap(q,step){
    const p=q.prompt,route=q.skill==='route-order',turn=p.includes('右に直角'),station=p.includes('駅');
    const south=p.includes('上は南'),compass=south||p.includes('方位を確かめる印');
    const {put,line,box,label,draw,teal,ink,orange,blue}=this.diagramCanvas(q.skill);
    if(compass){
      if(step>2)return null;
      const flipped=step===2;
      box(75,3,210,170,'#ebf6db',teal,9);
      line(76,96,284,96,'#fff',20);line(213,5,213,171,'#fff',18);
      if(step){
        put('path',{d:'M180 35L158 127L180 111L202 127Z',fill:ink,transform:'rotate('+(flipped?180:0)+' 180 88)'});
        label(120,96,flipped?'東':'西',ink);label(240,96,flipped?'西':'東',ink);
      }
      const top=step?(flipped?'南':'北'):south?'南':'？';
      label(180,27,top,blue);
      if(step)label(180,164,flipped?'北':'南',orange);
      return {title:'地図を回そう',visual:draw(176,'地図の上は'+top+'。'+(step?'矢印は'+(flipped?'下':'上'):'矢印はまだない')),
        guide:'北を指す矢印を置こう。地図を回すと、矢印の先はどう動くかな？',
        actions:[{label:step?'地図を半回転':'矢印を置く',step:step?3-step:south?2:1}]};
    }
    const left=p.includes('すぐ左');
    const places=route?[[60,125,'学校'],[180,50,'郵便局'],[300,125,'公園']]:
      turn?[[95,147,'学校'],[95,46,'角'],[280,46,'']]:
      station?[[180,44,'学校'],[180,147,'駅']]:[[left?270:90,105,'学校'],[left?90:270,105,'公園']];
    if(step>=places.length)return null;
    box(2,2,356,190,'#edfaed','#c4dbc7',12);
    for(let i=1;i<places.length;i++){
      const [x,y]=places[i-1],[xx,yy]=places[i];
      line(x,y,xx,yy,'#d5cbb9',24);
      if(i<=step)line(x,y,xx,yy,teal,7);
    }
    for(const [i,[x,y,name]] of places.entries()){
      box(x-39,y-16,78,32,i===step?'#ffeda6':'#fff',i===step?orange:ink,8);
      label(x,y+6,name||'？',ink,18);
      if(i===step)put('path',{d:'M'+x+' '+(y-16)+'l-9 -14h18Z',fill:orange});
    }
    const dir=station?'南':turn?step===1?'北':'東':left?'西':'東';
    if(!route){
      label(30,29,'北',blue,17);label(30,55,'↑',blue,24);
      if(step)label(318,181,dir,teal,21);
    }
    const last=step===places.length-1;
    return {title:'道を たどろう',visual:draw(194,'学校から '+(step&&!route?dir+'へ ':'')+'いまは '+(places[step][2]||'まがった さき')),
      guide:route?'とおった ばしょを、じゅんに いって みよう。':'北を たしかめて、すすんだ むきを 見よう。',
      actions:[{label:last?'学校へ もどる':turn&&step?'右に まがる':'すすむ',step:last?0:step+1}]};
  }
  inquirySupply(q,step){
    const p=q.prompt;
    if(q.skill==='inventory-planning'&&p.includes('在庫')){
      const [incoming,sold,start,target]=Array.from(p.matchAll(/(\d+)個/g),m=>+m[1]);
      if(!Number.isInteger(target)||step>target+2)return null;
      const extra=Math.max(0,step-2),stock=start+(step?incoming:0)-(step>=2?sold:0)+extra;
      const actions=step<2?[{label:step?'午後に'+sold+'個売る':'午前に'+incoming+'個受け取る',step:step+1}]:
        [{label:'1個取りよせる',step:Math.min(step+1,target+2),disabled:extra>=target},{label:'1個もどす',step:Math.max(2,step-1),disabled:!extra}];
      return {title:'在庫を調整しよう',visual:this.questionGameBoard('店の品物',['今ある数　'+stock+'個','追加　'+extra+'個','目標　'+target+'個']),
        guide:step>=2&&stock===target?'閉店時の目標ぴったり！':'朝から順に数を動かして、閉店時の目標に合わせよう。',actions};
    }
    if(p.includes('飛行機')){
      const trials=Array.from(p.matchAll(/(船|飛行機)は(\d+)日で(\d+)万円/g),([,type,days,cost])=>
        [type+'で運ぶ',days+'日　'+cost+'万円',+days]);
      return this.inquiryTrials(step,'到着日をくらべよう','横の長さはかかる日数だよ。期限に間に合う方法と費用を見よう。',trials);
    }
    if(p.includes('道のり')&&p.includes('魚')){
      const trials=(q.choices||[]).map(c=>c.match(/港から(\d+)kmの(.+?)(?:で|を)/)).filter(Boolean);
      return this.inquiryTrials(step,'魚を運ぼう','市場から町へもどると、その分の道のりも加わるよ。',
        trials.map(([,km,dest])=>[dest,km+'km'+(dest==='市場'?' ＋ 帰り':''),+km]));
    }
    // The later 1台 is one trip's vehicle, not a third way to carry the load.
    const merged=p.match(/(\d+)台で別々に.*?(\d+)台にまとめた/);
    if(merged){
      return this.inquiryTrials(step,'荷物を積みかえよう','同じ量の荷物。道を走る車は何台変わったかな？',
        [['別々に運ぶ',merged[1]+'台',+merged[1]],['まとめる',merged[2]+'台',+merged[2]]]);
    }
    if(p.includes('牛乳')){
      const [train,car,limit]=Array.from(p.matchAll(/(\d+)時間/g),m=>+m[1]);
      return this.inquiryTrials(step,'牛乳を冷やして運ぼう','冷やせる方法で、'+limit+'時間以内に着くか調べよう。',
        [['駅まで','列車で'+train+'時間',train],['駅から店まで','車で'+car+'時間',car],
         ['出発から店まで',train+' ＋ '+car+' ＝ '+(train+car)+'時間',train+car]]);
    }
    // The same illustrated stops as the lesson. Conceal each stop until
    // visited, even for routes that only appear in worked explanations.
    const route=this.industryRoute(q,true);
    if(!route)return null;
    const stops=route.stops,last=stops.length-1;
    if(step>last)return null;
    return {title:'とどけて みよう',visual:this.industryStrip({stops,reason:''},step),
      guide:step===last?route.reason:'つぎは どこかな？ はこぶ ものや、つたえる ことを たしかめよう。',
      actions:[{label:step===last?'もう いちど':'つぎへ すすむ',step:step===last?0:step+1},
        {label:'ひとつ もどる',step:Math.max(0,step-1),disabled:!step}]};
  }
  inquiryReuse(q,step){
    const p=q.prompt;
    if(q.skill==='waste-prevention'){
      const bag=p.includes('ふくろ');
      return this.inquiryTrials(step,'ごみを減らそう','どの時点でごみが出るかな？',bag?
        [['自分のふくろを使う','店のふくろは0枚'],['店でもらう','使い終わったふくろが残る']]:
        [['もらう前','断ればごみは出ない'],['使った後','また使えるか調べる'],['使えなくなった後','材料になるか調べる']]);
    }
    const actions=[
      ['新聞','細かくする','紙の材料','すいて乾かす','新しい紙'],
      ['服','弟にわたす','弟の手元に同じ服','弟が着る','同じ服'],
      ['びん','洗う','きれいなびん','飲み物を入れる','同じびん'],
      ['本','下の学年にわたす','下の学年の手元に同じ本','読んでもらう','同じ本'],
      ['あきかん','とかす','金属の材料','形を作り直す','新しいかん'],
      ['コップ','会場で集める','返ってきたコップ','洗って保管する','次の年に使えるコップ']
    ].find(([name])=>p.includes(name));
    if(!actions||step>2)return null;
    const [item,first,middle,second,end]=actions;
    return {title:'使った後をたどろう',visual:this.questionGameBoard('ものの変化',[item,step?'↓ '+middle:'？',step===2?'↓ '+end:'？']),
      guide:'もとの形は残っているかな？ 材料にもどしたかな？',
      actions:[{label:[first,second,'もとにもどす'][step],step:(step+1)%3}]};
  }
  inquiryBudget(q,step){
    const p=q.prompt;
    const compare=(guide,trials)=>this.inquiryTrials(step,'市の仕事',guide,trials);
    if(q.skill==='public-services'){
      if(p.includes('車いす'))return compare('車いすを使う人の立場で入口を通ってみよう。',[
        ['階段だけ','車輪が段差に当たる'],['段差をなくす','車輪がつながった道を進める']]);
      if(p.includes('税金'))return compare('みんなで出し合ったお金はだれを支えるのかな？',[
        ['教育に使う','地域の子どもが学ぶ'],['福祉に使う','支援が必要な住民を助ける'],['施設に使う','市民が利用する']]);
      return compare('本を借りに行こう。だれが使えるかな？',[
        ['家でさがす','家の本だなにある家族の本'],['市の施設でさがす','市立図書館で多くの住民が利用できる本']]);
    }
    const money=Array.from(p.matchAll(/(\d+)万円/g),m=>+m[1]);
    if(q.skill==='budget-documents'){
      if(p.includes('公園'))return compare('公園に必要な費用はいつ発生するかな？',[
        ['作る年','公園の工事費'],['その次の年','手入れや修理の費用'],['さらに次の年','また手入れや修理が必要']]);
      return compare('図書館のお金を調べよう。計画と結果を分けよう。',[
        ['年の初め','予算　使う予定'+(money.length?' '+money[0]+'万円':'')],['年の終わり','決算　実際に使った額を集計']]);
    }
    const [total,a,b,c]=money;
    const model=(rows,guide,actions)=>({title:'予算を動かそう',visual:this.questionGameBoard('予算 '+total+'万円',rows),guide,actions});
    if(p.includes('ベンチ')){
      const limit=Math.floor((total-a)/b);
      if(step>limit)return null;
      const left=total-a-step*b;
      return model(['点検用 '+a+'万円','交換 '+step+'台 × '+b+'万円','交換に使える残り '+left+'万円'],
        left<b?'もう1台分は残っていないね。':'点検の分を取っておき、ベンチを交換しよう。',
        [{label:'1台交換する',step:Math.min(limit,step+1),disabled:left<b},{label:'1台もどす',step:Math.max(0,step-1),disabled:!step}]);
    }
    if(p.includes('合計を守る')){
      const park=step?b:a;
      if(step>1)return null;
      return model(['公園 '+park+'万円','図書館 '+(total-park)+'万円'],'合計は一定だよ。図書館の分はどう動くかな？',
        [{label:'公園を'+(step?a:b)+'万円に',step:1-step}]);
    }
    if(p.includes('%')){
      const rate=+p.match(/(\d+)%/)[1],used=step?total*rate/100:0;
      if(step>1)return null;
      return model(['使った分 '+used+'万円','残り '+(total-used)+'万円'],'本を買う前と後で、残りを比べよう。',
        [{label:step?'買う前にもどす':rate+'%分を買う',step:1-step}]);
    }
    const items=c===undefined?[['遊具',a],['道',b]]:[['学校',a],['公園',b],['道路',c]];
    if(step>=(1<<items.length))return null;
    const used=items.reduce((sum,[,cost],i)=>sum+((step&(1<<i))?cost:0),0);
    const rows=['使った分 '+used+'万円','残り '+(total-used)+'万円'];
    if(c!==undefined)rows.push('全体の '+Number((10*used/total).toFixed(2))+'割');
    return model(rows,'使う先を選ぼう。もう一度押すと、その分をもどせるよ。',
      items.map(([name,cost],i)=>({label:name+' '+cost+'万円',step:step^(1<<i),selected:!!(step&(1<<i))})));
  }
""";
}
