namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // The polygon lesson owns the rotated points and hit regions. One bit
    // per region prevents repeated taps from decorating the same part twice.
    private const string CookieGameScript = """
  cookieGame(q,regions,step){
    const h=React.createElement,n=regions.length/2;
    const all=(1<<regions.length)-1,edges=(1<<n)-1,corners=all^edges;
    const mask=step&all,wrong=step>all,done=mask===all;
    const first=String(q.partTask||'').includes('vert')?corners:edges;
    const required=(mask&first)===first?all^first:first;
    const cream=required===edges;
    const targets=regions.map((region,i)=>{
      const bit=1<<i,selected=!!(mask&bit),side=!!region.b;
      return {...region,selected,step:selected?mask:bit&required?mask|bit:mask|(all+1),
        label:region.label+(selected?(side?' クリームつき':' チョコつき'):'')};
    });
    const points=targets.slice(0,n).map(t=>t.a);
    const center=points.reduce(([cx,cy],[x,y])=>[cx+x/n,cy+y/n],[0,0]);
    const layers=[],polygon=(stroke,width,fill,extra)=>layers.push(h('polygon',{
      points:points.join(' '),fill,stroke,strokeWidth:width,strokeLinejoin:'round',...extra}));
    layers.push(h('rect',{x:4,y:2,width:432,height:236,rx:40,fill:'#9cdccf'}),
      h('rect',{x:10,y:8,width:420,height:224,rx:36,fill:'#fff8e8'}));
    polygon('#874321',13,'#b65e29',{transform:'translate(0 5)'});
    polygon('#c97831',9,'#faca79',{'data-cookie':done?'done':cream?'cream':'chocolate'});
    const dot=(cx,cy,r,fill,stroke='none')=>layers.push(h('circle',{cx,cy,r,fill,stroke,strokeWidth:2}));
    const [cx,cy]=center;
    dot(cx-14,cy-4,4,'#682e20');dot(cx+14,cy-4,4,'#682e20');
    layers.push(h('path',{d:'M'+(cx-7)+' '+(cy+5)+'q7 9 14 0',stroke:'#682e20',strokeWidth:3,strokeLinecap:'round',fill:'none'}));
    for(const [i,t] of targets.entries()){
      if(!t.selected)continue;
      const [x,y]=t.a;
      if(t.b){
        const [u,v]=t.b;
        layers.push(h('line',{'data-icing':i,x1:x,y1:y,x2:u,y2:v,stroke:'#ff839c',strokeWidth:16,strokeLinecap:'round'}),
          h('line',{x1:x,y1:y,x2:u,y2:v,stroke:'#fff6ec',strokeWidth:7,strokeDasharray:'2 10',strokeLinecap:'round'}));
      }else{
        layers.push(h('circle',{'data-chip':i-n,cx:x,cy:y,r:12,fill:'#743a29',stroke:'#49261b',strokeWidth:2}));
        dot(x-3,y-4,4,'#c78a61');
      }
    }
    if(done)for(const [x,y] of [[33,51],[394,175],[407,37],[43,194]]){
      layers.push(h('path',{d:'M'+x+' '+y+'l4 9 9 4-9 4-4 9-4-9-9-4 9-4Z',fill:'#ffc441',stroke:'#cd711a',strokeWidth:2}));
    }
    const vertex=q.grade===1?'かど':'ちょうてん';
    const task=cream?'へんを おして、クリームを ぬろう。':vertex+'を おして、チョコを おこう。';
    const guide=done?'できた！ へんも '+vertex+'も '+n+'つずつ。':
      (wrong?(cream?'そこは '+vertex+'だよ。':'そこは へんだよ。'):'')+task;
    const count=targets.filter(t=>t.selected&&!!t.b===cream).length;
    return {title:'クッキーやさん',guide,targets,actions:[],
      visual:h('svg',{viewBox:'0 0 440 240',role:'img',
        'aria-label':guide+(done?'':count+'かしょ かざったよ。')},...layers)};
  }
""";
}
