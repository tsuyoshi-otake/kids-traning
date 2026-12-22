namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ShopGameScript = """
  shopGame(step){
    // One tray holds a single kind of stationery, in quantities 1..3.
    // A handover is separate so a child can count aloud before committing.
    if(!Number.isInteger(step)||step<0||step>=60)return null;
    const stock=[['いろえんぴつ','本','ほそくて ながい'],['おりがみ','枚','うすくて ひらたい'],['ノート','冊','ページを とじた']];
    const round=Math.floor(step/20),base=round*20,slot=step%10,handed=step-base>=10;
    const [want,quantity]=[[0,3],[2,1],[1,2]][round];
    const item=Math.floor((slot-1)/3),count=slot?slot-item*3:0;
    const say=(i,n)=>this.furiganaNumberAt(n+stock[i][1],0)[1];
    const order=say(want,quantity),right=item===want&&count===quantity,done=right&&handed;
    const request=done?'ありがとう！':order+' ください';
    const onTray=slot?stock[item][0]+' '+say(item,count):'';
    const guide=done?(round<2?'ぴったり！ つぎの おきゃくさんも まっているよ。':'みんなに わたせたね！ おみせは だいせいこう。'):
      !slot?'かぞえかたが ヒントだよ。どの しなものを おぼんに のせる？':
      !handed?'「'+onTray+'」で いいかな？ かずを あわせて わたそう。':
      item!==want?'「'+order+'」は '+stock[want][2]+' ものだよ。しなものを かえてみよう。':
      count<quantity?'もう すこし ほしいな。もういちど かぞえてみよう。':'ちょっと おおいよ。へらして かぞえてみよう。';
    const actions=done?[round===2?{label:'もう いちど',step:0}:{label:'つぎの おきゃくさん',step:base+20}]:
      stock.map(([name],i)=>({label:name,selected:item===i,step:base+3*i+1,disabled:item===i}));
    if(slot&&!done)actions.push({label:'− 1',step:base+(count>1?slot-1:0)},{label:'＋ 1',step:base+slot+1,disabled:count===3},
      {label:'わたす',step:base+slot+10,disabled:handed});

    const {put,box,label,line,draw,ink,teal,orange}=this.diagramCanvas('stationery');
    const circle=(cx,cy,r,fill,stroke='none')=>put('circle',{cx,cy,r,fill,stroke,strokeWidth:2});
    const path=(d,fill,stroke=ink)=>put('path',{d,fill,stroke,strokeWidth:2});
    box(1,1,358,209,'#fff2cf','none',12);
    for(let i=0;i<12;i++)box(i*30,0,30,22,i%2?'#f78b73':'#ffcb69','none',6);
    // The customer changes with each order.
    const fur=['#cb8250','#fffaf4','#f5b840'][round];
    for(const x of [32,86]){
      circle(x,46,14,fur,ink);
      circle(x,46,8,'#ffb49e');
    }
    circle(59,73,39,fur,ink);
    for(const x of [43,75]){
      circle(x,69,3.8,ink);
      circle(x+(x<59?-5:5),80,5,'#fa957f');
    }
    circle(59,83,12,'#fff5e4');
    path('M55 79h8l-4 4Z',ink);
    path(done?'M52 85q7 13 14 0Z':'M52 86q4 4 7-2q3 6 7 2','none');
    box(108,31,245,66,'white',teal,14);
    path('M109 58L94 69L109 77','white',teal);
    label(231,60,request,teal,19);
    for(let i=0;i<3;i++){
      const earned=i<round+Number(done);
      circle(202+i*30,80,10,earned?'#ffe07a':'#e6f0f6',earned?orange:'#a4bbcb');
      if(earned)label(202+i*30,86,'✓',orange,16);
    }
    box(1,107,358,104,'#d79562','none',10);
    box(12,116,336,85,done?'#d7f8e1':'#fffdf9','#9e5938',13);
    const product=(i,x)=>{
      if(i===0){
        path('M'+(x-32)+' 149l16 -8v16Z','#fbd09c');
        path('M'+(x-32)+' 149l6 -3v6Z',ink);
        box(x-16,141,48,16,'#f37563',ink,3);
        line(x-14,146,x+28,146,'#ffe7bb',3);
      }else if(i===1){
        path('M'+(x-24)+' 128h33l15 15v26h-48Z','#8dddc8');
        path('M'+(x+9)+' 128v15h15Z','#fff7cf');
      }else{
        box(x-20,126,40,46,'#75b7f2',ink,3);
        line(x-13,128,x-13,170);
        box(x-7,134,21,10,'white','none',1);
      }
    };
    for(let i=0;i<(slot?count:3);i++)product(slot?item:i,180+(i-(slot?count-1:2)/2)*103);
    if(slot)label(180,194,onTray,ink,18);
    else stock.forEach(([name],i)=>label(77+103*i,193,name,ink,15));
    return {title:'ぶんぼうぐの おみせ',actions,guide,visual:draw(212,request+(done?'':'。')+
      (slot?onTray:stock.map(s=>s[0]).join('、'))+'。スタンプ '+(round+Number(done))+'こ。')};
  }
""";
}
