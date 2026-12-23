namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string PrimaryInquiryQuestionGameScript = """
  primaryInquiryQuestionGame(q,step){
    if(!Number.isInteger(step)||step<0||q.grade<3||q.grade>6)return null;
    if(q.topic==='shakai')return this.primarySocialQuestionGame(q,step);
    if(q.topic!=='rika')return null;
    switch(q.skill){
      case 'closed-circuit':case 'electric-conductors':return this.inquiryCircuit(q,step);
      case 'force-distance':case 'fair-comparison':return this.inquiryCar(q,step);
      case 'motor-comparison':case 'motor-current':case 'motor-direction':return this.inquiryMotor(q,step);
      case 'pendulum-time':case 'pendulum-conditions':return this.inquiryPendulum(q,step);
      case 'lever-effect':case 'lever-balance':return this.inquiryLever(q,step);
      default:return null;
    }
  }
  // One bit per trial. Keep previous observations visible when the learner
  // changes a condition. Optional magnitudes share a scale within this trial.
  inquiryTrials(step,title,guide,trials){
    const end=(1<<trials.length)-1;
    if(!trials.length||trials.length>4||step>end)return null;
    const scale=Math.max(...trials.map(t=>t[2]||0));
    const rows=trials.map(([name,result,value],i)=>{
      if(!(step&(1<<i)))return this.withFurigana(name+'　？');
      const text=name+'　'+result;
      if(!scale||value===undefined)return this.withFurigana(text);
      return React.createElement('div',null,this.withFurigana(text),
        React.createElement('div',{'aria-hidden':true,style:{height:9,background:'#cddfed',borderRadius:5}},
          React.createElement('div',{style:{height:'100%',width:(100*value/scale)+'%',background:'#08756d',borderRadius:5}})));
    });
    const actions=trials.map(([label],i)=>({label,step:step^(1<<i),selected:!!(step&(1<<i))}));
    return {title,guide,visual:this.questionGameBoard(title,rows),actions};
  }
  inquiryCircuit(q,step){
    const test=q.skill==='electric-conductors',on=q.prompt.includes('はずして');
    if(step>2)return null;
    const bridge=test?['すきま','てつ','かみ'][step]:(step===0?on:step===1)?'どう線':'すきま';
    const lit=bridge==='てつ'||bridge==='どう線';
    const {box,label,line,put,draw,ink,orange,teal}=this.diagramCanvas(q.skill);
    const wire=lit?teal:ink;
    box(2,2,356,160,'#edf6fb','#c4ddea',12);
    put('path',{d:'M136 124H39V51H149 M211 51H315V124H224',stroke:wire,fill:'none',strokeWidth:5});
    box(136,106,88,36,'#ffdc88',ink,6);
    label(154,131,'−',ink,20);label(203,131,'＋',ink,20);
    if(bridge!=='すきま')box(142,42,76,18,lit?'#74d9bf':'#fff',wire,4);
    label(180,32,bridge,ink,18);
    for(const cx of [149,211])put('circle',{cx,cy:51,r:5,fill:wire});
    put('circle',{cx:315,cy:88,r:23,fill:lit?'#ffe360':'#fff',stroke:ink,strokeWidth:3});
    line(302,75,328,101);line(302,101,328,75);
    if(lit)for(const x of [284,346])line(x,82,x,94,orange,4);
    const state=lit?'ついた！':'つかない';
    label(180,91,state,lit?orange:ink,21);
    return {title:'まめ電球を つけよう',visual:draw(164,bridge+'。まめ電球は '+state),
      guide:test?'てつと かみを はさみ、あかりを くらべよう。':'どう線を つないだり はずしたり して、みちを たどろう。',
      actions:test?[{label:'てつを はさむ',step:1,selected:step===1},{label:'かみを はさむ',step:2,selected:step===2},
        {label:'はずす',step:0,disabled:!step}]:[{label:lit?'1本 はずす':'つなぐ',step:lit?2:1}]};
  }
  inquiryCar(q,step){
    const wind=q.prompt.includes('風'),rubber=q.prompt.includes('ゴム');
    if((!wind&&!rubber)||step>3)return null;
    const values=wind?Array.from(q.prompt.matchAll(/(\d+)m/g),m=>+m[1]):[];
    const lengths=rubber?(q.choices||[]).flatMap(c=>Array.from(c.matchAll(/(\d+)cm/g),m=>m[1]+'cm')):[];
    const names=wind?['弱い 風','強い 風']:lengths.length===2?lengths:['すこし のばす','長く のばす'];
    const {box,label,line,put,draw,ink,teal,blue}=this.diagramCanvas(q.skill);
    const summary=[];
    for(let i=0;i<2;i++){
      const ran=step&(1<<i),y=53+i*80,color=i?teal:blue;
      const measured=values.length===2;
      const x=34+(ran?measured?272*values[i]/Math.max(...values):i?272:110:0);
      const note=ran?(measured?values[i]+'m':i?'とおく':'ちかく'):'スタート';
      box(5,y-48,350,73,'#edf6fb','#d7e7f1',10);
      line(20,y+12,340,y+12,ink,3);
      label(90,y-25,names[i],ink,18);label(262,y-25,note,color,18);
      line(34,y+12,x,y+12,color,5);
      box(x-21,y-6,42,13,color,color,4);box(x-11,y-14,21,8,'#fff',color,4);
      for(const cx of [x-12,x+12])put('circle',{cx,cy:y+7,r:6,fill:ink});
      summary.push(names[i]+' '+note);
    }
    return {title:'同じ 車を はしらせよう',visual:draw(162,summary.join('。')),
      guide:'車と ばしょは 同じだよ。'+(wind?'風の 強さ':'ゴムの 長さ')+'を かえて くらべよう。',
      actions:names.map((label,i)=>({label,step:step^(1<<i),selected:!!(step&(1<<i))}))};
  }
  inquiryMotor(q,step){
    const p=q.prompt;
    const compare=(guide,trials)=>this.inquiryTrials(step,'モーターの実験',guide,trials);
    if(q.skill==='motor-direction'){
      const car=p.includes('車');
      return compare('電池の向きを入れかえて、動きを見比べよう。',[
        ['−　＋',car?'電流 →　車は前へ':'電流 →　回転 ↻'],['＋　−',car?'電流 ←　車は後ろへ':'電流 ←　回転 ↺']]);
    }
    const records=Array.from(p.matchAll(/(\d+)秒で(\d+)(回|m)/g));
    if(records.length===2){
      const car=records[0][3]==='m';
      return compare('時間がちがうときは、同じ時間あたりに直してみよう。',records.map(([,t,n,unit],i)=>{
        const time=car?Math.min(...records.map(r=>+r[1])):1,rate=Number((n*time/t).toFixed(2));
        return [(car?'電池'+(i+1)+'個':['ア','イ'][i])+'　'+t+'秒で'+n+unit,time+'秒あたり'+rate+unit,rate];
      }));
    }
    const runs=Array.from(p.matchAll(/(\d+)回(?!転)/g),m=>+m[1]);
    if(p.includes('箱に当たった')){
      return compare('羽の動きを調べよう。条件がちがった記録はどれかな？',
        runs.slice(0,3).map((n,i)=>[(i+1)+'回目',n+'回　'+(n===runs.at(-1)?'箱に接触':'接触なし'),n]));
    }
    if(p.includes('小さいとき')){
      const pairs=(q.choices||[]).map(c=>Array.from(c.matchAll(/(\d+)回/g),m=>+m[1]));
      if(pairs.some(pair=>!pair.length))return null;
      return compare('同じ時間で、回った数が増える記録をさがそう。',pairs.map(([a,b=a],i)=>
        ['記録'+(i+1),'小さい電流 '+a+'回 → 大きい電流 '+b+'回']));
    }
    const wiring=p.includes('つなぎ方');
    const labels=wiring?['直列','並列']:['電池1個','電池2個の直列'];
    return compare((p.includes('羽')?'羽と':'')+'モーターと時間をそろえて、回り方を比べよう。',
      labels.map((label,i)=>[label,runs.length===2?runs[i]+'回':(wiring?!i:i)?'速めに回る':'ゆっくり回る',runs[i]]));
  }
  inquiryPendulum(q,step){
    const p=q.prompt;
    if(p.includes('長さ25cm'))return this.scienceActivity(q,step);
    const compare=(guide,trials)=>this.inquiryTrials(step,'振り子の実験',guide,trials);
    const seconds=Array.from(p.matchAll(/(\d+(?:\.\d+)?)秒/g),m=>+m[1]);
    const counts=Array.from(p.matchAll(/(\d+)往復/g),m=>+m[1]);
    if(q.skill==='pendulum-conditions'){
      if(p.includes('重くして'))return compare('長さはそのまま。おもりを取りかえよう。',['軽い','重い'].map(x=>[x,counts[0]+'往復で'+seconds[0]+'秒',seconds[0]]));
      return compare('はじめの振り子から、1つだけ変えてくらべよう。',[
        ['糸を長くする','1往復に時間がかかる'],['おもりを重くする','時間はほぼ同じ'],
        ['ふれはばを少し変える','小さなふれはばでは時間はほぼ同じ']]);
    }
    if(seconds.length===3){
      const sum=seconds.reduce((a,b)=>a+b);
      return compare(counts[0]+'往復を3回測ったよ。合計を何でわればいいかな？',[
        ['記録をたす',seconds.join(' + ')+' ＝ '+sum+'秒'],['3回に分ける',sum+' ÷ 3 ＝ '+sum/3+'秒']]);
    }
    // Read each time with its own count. The story also mentions 1往復 on its own.
    const paired=Array.from(p.matchAll(/([アイ])は(\d+)秒で(\d+)往復/g));
    if(paired.length===2)return compare('アとイの音が出る間かくを、1往復ずつに直そう。',
      paired.map(([,name,s,n])=>[name,s+'秒 ÷ '+n+'往復 ＝ '+s/n+'秒',s/n]));
    const oneWay=p.includes('左のはし')||p.includes('左から');
    const n=oneWay?(counts[0]||1):Math.max(...counts);
    if(!Number.isInteger(n)||n<1||n>30||step>2*n)return null;
    const period=!seconds.length?0:oneWay?seconds[0]*2:seconds[0]/n;
    const {box,line,put,draw,ink,teal,label}=this.diagramCanvas('pendulum');
    const side=step%2?'右':'左',x=step%2?257:103;
    box(124,5,112,12,ink);
    put('path',{d:'M103 99A113 113 0 0 0 257 99',fill:'none',stroke:teal,strokeWidth:3,strokeDasharray:'4 5'});
    line(180,16,x,99,ink,4);put('circle',{cx:x,cy:99,r:14,fill:teal});
    const record=side+'のはし　'+step/2+'往復'+(seconds.length?'　'+Number((step*period/2).toFixed(2))+'秒':'');
    label(180,154,record,teal,18);
    const actions=[{label:step%2?'左へもどる':'右へふる',step:Math.min(step+1,2*n),disabled:step===2*n}];
    if(n>1)actions.push({label:n+'往復まで進める',step:n*2,disabled:step===2*n});
    actions.push({label:'最初にもどす',step:0,disabled:!step});
    return {title:'振り子を動かそう',visual:draw(168,record),actions,
      guide:'左のはしから出発。どこで1往復になるかな？'};
  }
  inquiryLever(q,step){
    const p=q.prompt;
    if(q.skill==='lever-effect'){
      const marks=p.includes('移し')?Array.from(p.matchAll(/(\d+)目もり/g),m=>[+m[1],1]):
        (q.choices||[]).map(c=>c.match(/(\d+)目もりに(\d+)個/)).filter(Boolean).map(m=>[+m[1],+m[2]]);
      return this.inquiryTrials(step,'右にかたむける力','おもりを置き、支点からの距離をかけて比べよう。',
        marks.map(([d,n])=>[d+'目もりに'+n+'個',n+' × '+d+' ＝ '+n*d,n*d]));
    }
    if(p.includes('同じ距離')){
      const [,l,r]=p.match(/左に(\d+)個、右に(\d+)個/)||[];
      if(!l||step>+r)return null;
      const left=+l+step;
      return {title:'左におもりを足そう',guide:'支点から同じ距離だよ。水平になるまで、左に足してみよう。',
        visual:this.questionGameBoard('てこ',['左　'+left+'個（＋'+step+'個）','右　'+r+'個',left===+r?'水平':left<+r?'右が下':'左が下']),
        actions:[{label:'1個足す',step:Math.min(step+1,+r),disabled:step===+r},{label:'1個外す',step:Math.max(0,step-1),disabled:!step}]};
    }
    const given=Array.from(p.matchAll(/(\d+)目もりに(?:おもり)?(\d+)個/g));
    if(given.length===2)return this.inquiryTrials(step,'てこの左右を比べよう','左右におもりをかけて、かたむける力を比べよう。',
      given.map(([,d,n],i)=>[['左にかける','右にかける'][i],n+' × '+d+' ＝ '+n*d,n*d]));
    return this.scienceActivity(q,step);
  }
""";
}
