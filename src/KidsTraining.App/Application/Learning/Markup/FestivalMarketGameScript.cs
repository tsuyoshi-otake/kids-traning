namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string FestivalMarketGameScript = """
  festivalMarketGame(high,step){
    // Each price is a fresh trial in the same market. Only the afternoon
    // round changes the schedule, adding four orders at every price.
    if(!Number.isInteger(step)||step<0||step>28||(!high&&step>=16)||(step&7)>4)return null;
    const index=step&7,traded=!!(step&8),afternoon=!!(step&16),base=afternoon?16:0;
    const market=[100,150,200,250,300].map((price,i)=>({
      price,demand:10-2*i+(afternoon?4:0),supply:2+2*i
    }));
    const {price,demand,supply}=market[index];
    const sold=traded?Math.min(demand,supply):null,stock=supply-(sold??0);
    const gap=demand-supply,cleared=traded&&gap===0;
    const session=afternoon?'午後　気温が上昇':high?'午前の模擬店':'文化祭の模擬店';
    const result=!traded?'販売前':cleared?'需給一致！':gap>0?'不足 '+gap+'杯':'売れ残り '+stock+'杯';
    const guide=!traded?(afternoon?
        '暑くなり、どの価格でも需要量が午前より4杯増えた。新しい均衡価格を探そう。':
        '買いたい数が需要量、売りたい数が供給量。両方がそろう価格で販売しよう。'):
      gap>0?demand+'杯の注文に対して、用意できたのは'+supply+'杯。価格を変えて、不足を減らそう。':
      gap<0?supply+'杯用意したけれど、注文は'+demand+'杯。価格を変えて、売れ残りを減らそう。':
      afternoon?'均衡価格は午前の200円から'+price+'円に、取引量は6杯から'+sold+'杯に増えたね。':
      '完売！ '+price+'円で売りたい数と買いたい数が一致したよ。この価格を均衡価格というよ。';
    const actions=cleared?[high&&!afternoon?{label:'午後に進む',step:16+index}:{label:'もう一度',step:0}]:[
      {label:'50円下げる',step:index?base+index-1:step,disabled:index===0},
      {label:'50円上げる',step:index<4?base+index+1:step,disabled:index===4}
    ];
    if(!traded)actions.push({label:'販売する',step:step|8});

    const {put,box,line,label,draw,ink,teal,blue,orange}=this.diagramCanvas('festival-market');
    const dot=(cx,cy,r,fill,stroke='none')=>put('circle',{cx,cy,r,fill,stroke,strokeWidth:1.7});
    const path=(d,fill,stroke=ink)=>put('path',{d,fill,stroke,strokeWidth:1.6,strokeLinecap:'round'});
    // Cups on the stall are the actual unsold stock, never unmet demand.
    box(2,2,139,107,afternoon?'#ffe1ae':'#c9e7ee','none',10);
    for(const x of [13,130])line(x,25,x,87,ink,4);
    box(14,7,115,12,'#f08a38',ink,4);
    for(let i=0;i<8;i++){
      const x=6+16.5*i;
      path('M'+x+' 17h16.5v10q-8.25 11-16.5 0Z',i%2?'#fff7d7':'#ffb329');
    }
    box(18,65,38,30,'#17867d',ink,9);
    dot(37,53,16,'#ffd8ae',ink);
    path('M21 54Q18 35 37 35Q56 35 53 54L46 46Q33 52 21 54Z','#39465e');
    for(const x of [31,43])dot(x,55,1.7,ink);
    path('M33 61q4 4 8 0','none');
    dot(37,78,6,'#ffda51','white');
    for(let i=0;i<stock;i++){
      const x=60+14*(i%5),y=84-24*Math.floor(i/5);
      line(x+6,y-11,x+10,y-20,teal,2.5);
      path('M'+x+' '+(y-14)+'h12l-2 14h-8Z','#ffcb45');
      line(x+1,y-12,x+11,y-12,'#fff8cb',2.5);
    }
    if(cleared)for(const [x,y] of [[77,49],[108,57],[88,74]]){
      path('M'+x+' '+(y-9)+'l3 6 6 3-6 3-3 6-3-6-6-3 6-3Z','#ffe061','#ae6717');
    }
    box(6,85,131,25,'#126e67',ink,4);
    label(71,104,(traded?'残り ':'用意 ')+stock+'杯','white',17);
    box(148,2,210,108,'#fff','#b6d5d8',11);
    label(253,24,session,teal,17);
    label(253,55,'1杯 '+price+'円',ink,26);
    line(157,66,349,66,'#bed9df');
    if(traded){
      label(197,94,'販売 '+sold+'杯',ink,17);
      label(297,94,result,cleared?teal:orange,16);
    }else label(253,94,'価格を設定中',blue,17);

    // Keep the alternatives visible so the learner can compare both rows
    // at the same price and see what changed after the demand shift.
    box(2,118,356,96,'#fff','#a6bdc7',8);
    box(88+53*index,119,52,94,'#fff1c2','#cb8223',7);
    for(const y of [150,182])line(4,y,356,y,'#a6bdc7',1.2);
    for(const [r,name] of ['価格 円','需要量 杯','供給量 杯'].entries()){
      const y=140+32*r,color=[ink,blue,teal][r];
      label(45,y,name,color,16);
      market.forEach((row,i)=>label(114+53*i,y,[row.price,row.demand,row.supply][r],color,18));
    }
    const table=market.map(r=>r.price+'円で需要量'+r.demand+'杯、供給量'+r.supply+'杯').join('。');
    return {title:'レモネード市場',guide,actions,price,demand,supply,sold,
      visual:draw(216,session+'。選んだ価格は'+price+'円。'+(traded?'販売'+sold+'杯。':'')+result+(cleared?'':'。')+table+'。')};
  }
""";
}
