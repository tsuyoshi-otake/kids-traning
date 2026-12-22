namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string TownBudgetGameScript = """
  townBudgetGame(step){
    // The three low bits describe a proposal. Bit 3 shows the year-end
    // accounts for that proposal. Every affordable pair is a valid choice.
    const projects=[
      {name:'図書館の本',plan:30,paid:27,wish:'新刊を読みたい',thanks:'新刊を借りたよ'},
      {name:'ベンチ',plan:25,paid:23,wish:'公園で休みたい',thanks:'座って休めたよ'},
      {name:'街灯',plan:35,paid:34,wish:'夜道が暗いよ',thanks:'足元が見えるよ'}
    ];
    const mask=step&7,settled=!!(step&8),budget=65;
    const chosen=projects.filter((_,i)=>mask&(1<<i));
    const planned=chosen.reduce((sum,p)=>sum+p.plan,0);
    const ready=chosen.length===2&&planned<=budget;
    if(!Number.isInteger(step)||step<0||step>15||settled&&!ready)return null;
    const total=settled?chosen.reduce((sum,p)=>sum+p.paid,0):planned;
    const balance=budget-total;
    const sums=['予算 '+budget+'万円',(settled?'決算 ':'計画 ')+total+'万円',
      (balance<0?'不足 ':'残り ')+Math.abs(balance)+'万円'];
    const actions=settled?[{label:'別の案を試す',step:mask}]:projects.map((p,i)=>({
      label:p.name,selected:!!(mask&(1<<i)),step:mask^(1<<i)
    }));
    if(!settled)actions.push({label:'町を変える',step:ready?mask|8:mask,disabled:!ready});
    const guide=settled?'2つの願いがかなった！ 計画は'+planned+'万円。決算を見ると実際に使ったのは'+total+'万円だね。':
      balance<0?(-balance)+'万円足りないよ。来年にまわすものをもう一度押して、計画から外そう。':
      ready?'予算におさまった！ 「町を変える」で、住民の声と決算を確かめよう。':
      mask?chosen[0].name+'に'+planned+'万円を使う計画だね。あと1つ選ぼう。':
      '市の予算は65万円。住民の声を聞いて、今年かなえる願いを2つ選ぼう。';

    const {box,line,label,put,draw,ink,blue,teal,orange}=this.diagramCanvas('town-budget');
    const circle=(cx,cy,r,fill,stroke='none')=>put('circle',{cx,cy,r,fill,stroke,strokeWidth:2});
    const path=(d,fill,stroke='none')=>put('path',{d,fill,stroke,strokeWidth:2});
    const notes=projects.map((p,i)=>{
      const x=62+i*118,active=!!(mask&(1<<i)),tint=active?teal:ink;
      const price=settled?(active?p.paid:0):p.plan;
      const voice=settled&&active?p.thanks:p.wish;
      const alert=i===2&&balance<0;
      box(x-56,2,112,32,alert?'#ffecdc':'#fff',alert?orange:'#a1c0cc',9);
      label(x,24,sums[i],alert?orange:ink,16);
      box(x-56,41,112,168,active?'#daffe9':'#fff',active?teal:'#a1c0cc',10);
      label(x,62,voice,tint,15);
      box(x-51,70,102,81,i===2?'#293e68':'#caecfa','none',7);
      if(i===0){
        // The library stays open even if new books are not in the plan.
        box(21,95,82,51,'#fff1c8',ink,3);
        path('M15 96L62 74L109 96Z','#f49a69',ink);
        circle(62,87,4,'#fff9cd',ink);
        for(const y of [118,139]){
          line(27,y,97,y,ink,3);
          for(let j=0;j<(active?8:2);j++){
            const h=12+(y+j)%3*2;
            box(30+j*8,y-h-1,6,h,['#ff9675','#6ab8f5','#78d9be','#ffdb6c'][j%4],ink,1);
          }
        }
      }else if(i===1){
        path('M129 130Q172 108 231 128V149H129Z','#88c88e');
        line(152,102,152,133,'#835633',7);
        circle(152,96,17,'#65b279',teal);
        circle(209,86,9,'#ffdb69');
        if(active){
          for(const leg of [165,211])line(leg,123,leg,143,ink,5);
          box(158,109,60,12,'#ffb057',ink,3);
          box(155,125,66,8,'#ffe09f',ink,3);
        }
      }else{
        circle(269,85,8,'#ffefac');
        for(const [u,v] of [[287,93],[315,81],[336,99]])circle(u,v,1.6,'#fff');
        box(253,116,34,21,'#849abb',ink,2);
        path('M249 117L270 102L291 117Z','#db7d68',ink);
        box(263,121,9,9,'#ffe2a5',ink,1);
        box(248,137,100,12,'#536786','none',3);
        if(active){
          path('M310 101L284 144H340L318 101Z','#ffe690');
          path('M334 139V94H314V100','none','#f5f8ff');
          box(304,97,20,7,'#fff7c3','#f5aa40',3);
        }
      }
      label(x,173,p.name,tint,18);
      label(x,198,(active?'✓ ':'')+price+'万円',active?teal:blue,17);
      return p.name+' '+(active?'選択中':'未選択')+' '+price+'万円。住民「'+voice+'」';
    });
    return {title:settled?'市の決算を見てみよう':'わたしたちの市の予算',guide,actions,
      visual:draw(212,sums.join('、')+'。'+notes.join('。'))};
  }
""";
}
