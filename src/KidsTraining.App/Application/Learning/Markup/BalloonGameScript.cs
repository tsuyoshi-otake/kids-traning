namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string BalloonGameScript = """
  balloonGame(step){
    if(!Number.isInteger(step)||step<0||step>=24)return null;
    const round=step>>3,phase=step&7,base=round*8;
    const likes=[2,0,1],people=['child','friend','peer'],colors=['red','blue','yellow'];
    const chosen=phase<2?-1:(phase-2)%3,given=phase>=5,matched=given&&chosen===likes[round];
    const request=i=>colors[i][0].toUpperCase()+colors[i].slice(1)+', please.';
    const speech=!phase?'What color do you like?':matched?'Thank you!':
      chosen===-1||given?'I like '+colors[likes[round]]+'.':request(chosen);
    const guide=!phase?'おまつりで ふうせんを プレゼント！ ほしの ついた こに すきな いろを きこう。':
      phase===1?'すきな いろを おしえてくれたよ。おみせで その いろを たのもう。':
      !given?'この いろで いいかな？ ともだちに わたしてみよう。':
      !matched?'ほしい いろと ちがうみたい。もういちど たのんでみよう。':
      round===2?'みんな すきな いろを もらえたね！':'よろこんで くれたね！ つぎの こにも きいてみよう。';
    const actions=!phase?[{label:'すきな いろを きく',step:base+1}]:
      matched?[{label:round===2?'もう いちど':'つぎの こへ',step:round===2?0:base+8}]:
      given||phase===1?colors.map((_,i)=>({label:request(i),step:base+2+i})):
      [{label:'わたす',step:step+3},{label:'いろを かえる',step:base+1}];
    const {put,box,line,label,draw,ink,teal}=this.diagramCanvas('balloons');
    const {stamp}=this.readingArt(),paint=['#f25752','#4c96eb','#ffda4b'];
    box(0,0,360,216,'#d2f2ff','none',12);
    box(8,5,344,35,'white',teal,14);
    label(180,29,speech,ink,20);
    for(let x=0;x<360;x+=30)put('path',{d:'M'+x+' 44l14 13 15 -13Z',fill:paint[x/30%3]});
    box(0,173,360,43,'#a6dda6','none',9);
    for(const [i,person] of people.entries()){
      const x=59+121*i,active=round===i,has=i<round||active&&matched;
      const color=has?likes[i]:active?chosen:-1;
      if(active&&!matched){
        box(x-54,65,108,145,'#fff8e8','#d28515',18);
        label(x-29,100,'★','#b1590a',25);
      }
      if(color!==-1){
        const cx=x+24;
        line(cx,118,x+15,169,ink,1.6);
        put('ellipse',{cx,cy:94,rx:22,ry:26,fill:paint[color],stroke:ink,strokeWidth:1.8,'data-balloon':colors[color]});
        put('ellipse',{cx:cx-9,cy:83,rx:4,ry:7,fill:'#ffffffbb',transform:'rotate(35 '+(cx-9)+' 83)'});
        put('path',{d:'M'+cx+' 120l-5 6h10Z',fill:paint[color],stroke:ink});
      }
      const pose=has?'happy':active&&given?'worry':active?'talk':'wave';
      put('g',null,stamp(person+'.'+pose,x-8,164,82));
    }
    const received=round+Number(matched);
    return {title:'ふうせんの プレゼント',guide,speech,actions,visual:draw(216,
      (round+1)+'にんめ。'+speech+' '+(chosen<0?'':['あか','あお','きいろ'][chosen]+'の ふうせん。')+received+'にんに わたせたよ。')};
  }
""";
}
