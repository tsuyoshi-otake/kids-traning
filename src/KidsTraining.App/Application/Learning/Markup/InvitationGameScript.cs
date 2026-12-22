namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string InvitationGameScript = """
  invitationGame(step){
    // Three wordings per detail. Only a shown memo (the second 27 states)
    // affects where Yui goes. An edit always returns to the draft.
    if(!Number.isInteger(step)||step<0||step>=54)return null;
    const draft=step%27,shown=step>=27;
    const day=draft%3,time=Math.floor(draft/3)%3,place=Math.floor(draft/9);
    const date=['来週','5月4日','5月3日'][day],hour=['昼すぎ','午後2時','午後3時'][time];
    const where=['公園','公園の池','公園の時計の下'][place];
    const when=date+'、'+hour+'に、',meeting=where+'で会おう！';
    const outcome=!shown?'draft':!day?'date':!time?'time':!place?'place':
      day===1?'late-day':time===2?'late-hour':place===1?'pond':'met';
    const [speech,guide]={
      draft:['ゆいをさそおう',draft?'「'+when+meeting+'」 ゆいに見せてみよう。':
        '上の約束に合わせて、下のメモを書きかえよう。ゆいに見せると、返事が来るよ。'],
      date:['来週の何日？','ゆい「読む日がちがうと、来週がいつか分からないよ。何月何日かな？」'],
      time:['何時に行くの？','ゆい「昼すぎって、1時かな、3時かな？ 何時か教えてね。」'],
      place:['公園のどこ？','ゆい「公園は広いよ。何を目じるしにすればいい？」'],
      'late-day':['4日に行くね！','ゆいが来るのは、約束の1日あとだよ。メモの日付を見直そう。'],
      'late-hour':['午後3時だね！','ゆいが来るのは、約束の1時間あとだよ。メモの時こくを見直そう。'],
      pond:['池にいるよ！','ゆいはメモを読んで池に行ったよ。時計の下に来てもらうには、どこを直そう？'],
      met:['会えたね！','ゆいと会えた！ 日付、時こく、目じるしを書いたから、読む日が変わっても分かるね。']
    }[outcome];
    const {put,box,line,label,draw,ink,teal,blue,orange}=this.diagramCanvas('invitation');
    const dot=(cx,cy,r,fill,stroke='none')=>put('circle',{cx,cy,r,fill,stroke,strokeWidth:2});
    const path=(d,fill,stroke='none')=>put('path',{d,fill,stroke,strokeWidth:2,strokeLinecap:'round'});
    box(1,1,358,208,'#dff5ff','none',14);
    box(2,2,356,31,'#fff5d1','#e2b964',9);
    label(32,24,'約束',orange,17);
    label(202,24,'5月3日　午後2時　公園の時計の下',ink,17);
    dot(266,58,15,'#ffcc56');
    path('M2 104Q55 65 152 95T358 84V144H2Z','#99d7ae');
    path('M2 116Q190 86 358 108V150H2Z','#cbeb99');
    for(const x of [308,337]){
      const y=x===308?76:64;
      line(x,y,x,102,'#995a35',7);
      dot(x,y,19,'#41b792',teal);
      dot(x-6,y-7,5,'#84d6a9');
    }
    put('ellipse',{cx:299,cy:122,rx:54,ry:15,fill:'#76d8f5',stroke:blue,strokeWidth:2});
    path('M265 120h25m9 7h17m1 -11h12','none','#fff');
    // The park clock always shows the agreed time, even when the memo is wrong.
    box(33,75,10,55,'#69c5bd',ink,3);
    box(22,124,32,8,teal,ink,3);
    dot(38,68,26,teal,ink);
    dot(38,68,21,'#fffef5');
    path('M38 52V68L51 61','none',ink);
    dot(38,68,3,orange);
    const child=(x,shirt,hair)=>{
      const e=React.createElement;
      put('g',{transform:'translate('+x+' 98)',stroke:ink,strokeWidth:2,strokeLinecap:'round','data-invitation':outcome},
        e('ellipse',{cy:34,rx:17,ry:4,fill:'#81b883',stroke:'none'}),
        e('path',{d:'M-5 22V32H-8M5 22V32H8',fill:'none',strokeWidth:4}),
        e('path',{d:'M-9 16L-15 22M9 16L16 9',fill:'none',strokeWidth:4}),
        e('rect',{x:-10,y:9,width:20,height:16,rx:5,fill:shirt}),
        e('circle',{r:14,fill:'#ffdebb'}),
        e('path',{d:'M-14 -1Q-14 -16 0 -15Q14 -15 14 -2Q5 -3 1 -9Q-4 -3 -14 -1',fill:hair}),
        e('path',{d:'M-5 0v2M5 0v2M-3 6Q0 9 3 6',fill:'none'}));
    };
    child(94,'#ff9b5b','#653f32');
    if(outcome==='pond'||outcome==='met')child(outcome==='met'?137:216,'#6ca4fc','#303954');
    box(78,40,164,34,'#fff',outcome==='met'?teal:blue,16);
    label(160,63,speech,outcome==='met'?teal:blue,18);
    box(2,144,356,64,'#fffefa','#dfc29d',10);
    box(10,154,58,43,'#fbe6ca','none',7);
    label(39,182,'メモ',orange,18);
    label(211,170,when,ink,19);
    label(211,196,meeting,ink,19);
    const change=(label,value,scale)=>({label,step:draft+scale*(value===2?-2:1)});
    return {title:'待ち合わせのメモを直そう',guide,outcome,
      visual:draw(210,'約束は5月3日、午後2時、公園の時計の下。メモは「'+when+meeting+'」 '+speech),
      actions:[change('日付を変える',day,1),change('時こくを変える',time,3),change('場所を変える',place,9),
        {label:'ゆいに見せる',step:draft+27,disabled:shown}]};
  }
""";
}
