namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string PostcardGameScript = """
  postcardGame(step){
    // Keep the real photo and the scene the friend imagines separate.
    // Editing either sentence keeps the other detail intact.
    if(!Number.isInteger(step)||step<0||step>=24)return null;
    const round=Math.floor(step/8),base=round*8,place=step&1,activity=(step>>1)&1,shown=!!(step&4);
    const trips=[[1,0],[0,1],[1,1]], [where,what]=trips[round];
    const first='I went to the '+(place?'park.':'beach.'),second=activity?'I flew a kite.':'I played ball.';
    const speech=first+' '+second,success=shown&&where===place&&what===activity;
    const guide=success?'伝わった！ きのう行った場所と、そこで何をしたかを過去形で書けたね。':
      !shown?'きのうの写真を見て、絵はがきの英文を直そう。友だちにはどんな景色が伝わるかな？':
      where!==place?'友だちが思いうかべた場所がちがうよ。went のあとの行き先を見直そう。':
      '場所は合っているよ。ボール遊びなら played、たこを上げたなら flew を使おう。';
    const actions=success?[{label:round===2?'もう一度':'次の写真',step:round===2?0:base+8}]:
      [{label:'場所を変える',step:(step&~4)^1},{label:'遊びを変える',step:(step&~4)^2},
        {label:'友だちに見せる',step:step|4,disabled:shown}];
    const {put,box,line,label,draw,ink,blue,teal}=this.diagramCanvas('postcard');
    const {stamp}=this.readingArt();
    const scene=(x,park,kite)=>{
      box(x,29,164,101,'#bfe6ff',teal,8);
      box(x+1,98,162,31,park?'#ade18c':'#ffe5a6','none',5);
      if(!park){
        box(x+1,75,162,25,'#51b6dc','none');
        for(let i=0;i<3;i++)line(x+12+54*i,85,x+32+54*i,85,'white',3);
      }
      const pic=(id,cx,cy,size)=>put('g',null,stamp(id,x+cx,cy,size));
      pic(park?'tree':'sun',31,park?76:51,park?66:37);
      if(kite)line(x+86,94,x+126,57,ink,1.4);
      pic(kite?'kite':'ball',125,kite?57:105,kite?55:43);
      pic('child.happy',76,94,67);
    };
    label(88,21,'きのうの写真',ink,17);
    scene(6,where,what);
    label(272,21,'友だちの想像',ink,17);
    if(shown)scene(190,place,activity);
    else{
      box(190,29,164,101,'#fff',blue,9);
      put('g',null,stamp('friend.paper',260,80,92));
      label(319,74,'?',blue,32);
    }
    box(6,137,348,72,success?'#d9fbe9':'#fffaf1',success?teal:'#d3994c',9);
    label(180,166,first,ink,20);label(180,195,second,ink,20);
    const photo=(a,b)=>(a?'公園':'海辺')+'で'+(b?'たこあげ':'ボール遊び');
    return {title:'英語の絵はがき '+(round+1)+' / 3',speech,guide,actions,
      visual:draw(214,'きのうの写真は'+photo(where,what)+'。'+speech+(shown?' 友だちの想像は'+photo(place,activity)+'。':''))};
  }
""";
}
