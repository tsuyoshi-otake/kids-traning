namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Social studies uses absolute bearings, even when north is at the
    // bottom. English directions are relative to the traveller's heading.
    private const string TownWalkGameScript = """
  townWalkGame(mode,step){
    const english=mode==='english',southUp=mode==='south-up';
    if(!Number.isInteger(step)||step<0||step>(english?108:17))return null;
    const code=english?Math.max(0,step-1):step,pos=code%9,posted=!english&&code>=9;
    const col=pos%3,row=Math.floor(pos/3),heading=english?Math.floor(code/9)%4:0;
    const neighbour=[row<2?pos+3:-1,col<2?pos+1:-1,row?pos-3:-1,col?pos-1:-1];
    const goal=pos===8&&(english||posted),actions=[];
    const bearing=['きた','ひがし','みなみ','にし'];
    let speech='',guide='';
    if(english){
      const commands=['Go straight.','Turn left.','Turn right.'];
      const last=step?Math.floor(code/36):-1,front=neighbour[heading];
      speech=goal?'Thank you!':step?commands[last]:'To the park, please.';
      guide=goal?'公園に着いたよ！ 向きを変えてから進むと、うまく案内できたね。':
        front<0?'この先は町の外。矢印を見て、曲がる向きを選ぼう。':
        front===3?'目の前は池だよ。矢印の向きを変えて、池を回りこもう。':
        last===1?'左に向いたよ。次はどちらに進む？':last===2?'右に向いたよ。次はどちらに進む？':
        '交差点を一つ進んだよ。矢印の向きから見て、公園はどっち？';
      if(!step)guide='公園まで英語で案内しよう。矢印は友だちの向きだよ。池は通れないよ。';
      commands.forEach((label,i)=>{
        const turn=(heading+[0,3,1][i])%4;
        const next=i||front<0||front===3?pos:front;
        const dest=1+next+9*turn+36*i;
        actions.push({label,step:dest,disabled:step===dest});
      });
    }else{
      guide=goal?'とうちゃく！ はがきを だしてから、こうえんに こられたね。':
        posted?'はがきを だしたよ。つぎは こうえんへ いこう。':
        pos===8?'こうえんの まえに、ポストに はがきを だそう。':
        (southUp?'この 地図は 下が 北だよ。':'ほういを みて、ひとつずつ すすもう。')+' まずは ポストへ！';
      neighbour.forEach((next,i)=>actions.push({label:bearing[i],disabled:next<0||next===3,
        step:next<0||next===3?step:next+(posted||next===4?9:0)}));
    }
    const {put,box,line,label,draw,ink,orange,teal,blue}=this.diagramCanvas(english?'directions':'town-walk');
    const {stamp}=this.readingArt();
    const picture=(id,x,y,size)=>put('g',null,stamp(id,x,y,size));
    const x=i=>39+(southUp?2-i%3:i%3)*86,y=i=>62+(southUp?Math.floor(i/3):2-Math.floor(i/3))*65;
    box(0,0,360,222,'#d7f2ce','none',14);
    box(6,4,348,32,'white',teal,12);
    label(180,27,speech||(posted?'✓ ポスト　→　':'① ポスト　→　')+(goal?'✓ こうえん':'② こうえん'),teal,19);
    for(let i=0;i<3;i++){
      line(x(3*i),y(3*i),x(3*i+2),y(3*i+2),'#fff6db',19);
      line(x(i),y(i),x(i+6),y(i+6),'#fff6db',19);
    }
    for(let i=0;i<9;i++){
      if(i===3){
        put('ellipse',{cx:x(i),cy:y(i),rx:32,ry:24,fill:'#73cff1',stroke:blue,strokeWidth:2});
        for(const dy of [-7,3])put('path',{d:'M'+(x(i)-18)+' '+(y(i)+dy)+'q5 6 11 0t11 0t11 0',fill:'none',stroke:'white',strokeWidth:3});
      }else put('circle',{cx:x(i),cy:y(i),r:6,fill:'#d1b391',stroke:'white',strokeWidth:2});
    }
    for(const [i,id] of [[0,'house'],[4,'mailbox'],[8,'slide']]){
      const target=i===(english||posted?8:4);
      if(target)box(x(i)-31,y(i)-25,62,52,'#fff4b7',orange,12);
      picture(id,x(i),y(i),48);
    }
    for(const [a,b] of [[82,96],[168,96],[82,160],[168,160]])picture('tree',a,b,36);
    const px=x(pos),py=y(pos);
    put('circle',{cx:px,cy:py,r:21,fill:'#226091',stroke:'white',strokeWidth:3,'data-position':pos});
    if(english){
      put('path',{d:'M0 -16L14 12L0 6L-14 12Z',transform:'translate('+px+' '+py+') rotate('+(90*heading)+')',
        'data-heading':heading,fill:'#ffec85',stroke:'white',strokeWidth:1.5});
    }else picture(goal?'child.happy':'child.walk',px,py,41);
    box(252,42,103,175,'#fffff5','#8cbd9f',12);
    if(english){
      picture(goal?'friend.happy':'friend.wave',302,84,76);
      label(304,135,'Park',teal,18);
      picture('slide',304,174,67);
    }else{
      const north=southUp?1:-1;
      put('path',{d:'M0 -23L-12 14L0 7L12 14Z',transform:'translate(304 96) rotate('+(southUp?180:0)+')',fill:orange});
      label(304,102+north*37,'北',orange,18);label(304,102-north*37,'南',ink,17);
      label(304+34*north,102,'西',ink,17);label(304-34*north,102,'東',ink,17);
      line(260,149,347,149,'#9ac5a7');
      picture(posted?'slide':'mailbox',304,181,58);
    }
    const locations=['ひだりした','したの まんなか','みぎした','ひだりの まんなか','まんなか',
      'みぎの まんなか','ひだりうえ','うえの まんなか','みぎうえ'];
    const where=i=>locations[southUp?8-i:i];
    const description=(english?speech+' ':'北は'+(southUp?'下':'上')+'。')+'いまは '+where(pos)+'。'+
      (english?'むきは '+bearing[heading]+'。':posted?'はがきは だしたよ。':'ポストは '+where(4)+'。')+
      'いけは '+where(3)+'。こうえんは '+where(8)+'。';
    return {title:english?'公園へ道案内':southUp?'さかさま地図':'まちたんけん',speech,guide,visual:draw(222,description),
      actions:goal?[{label:'もう いちど',step:0}]:actions};
  }
""";
}
