namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Count only the learner's 100 m steps. On a round trip the counter
    // continues while the walker retraces the same road.
    private const string WalkActivityScript = """
  walkActivity(q,step){
    if(q.grade!==3||!Number.isInteger(step)||step<0)return null;
    const school=q.subtype==='distance-left',round=q.subtype==='distance-return';
    let start=0,leg,distance;
    if(school){
      const first=/^([2-9])00m$/.exec(q.visual?.first);
      if(!first||q.visual.whole!=='1km')return null;
      start=Number(first[1]);leg=10;distance=q.visual.whole;
    }else if(round){
      distance=q.visual?.distance;
      const given=/^([1-3])km([1-8])00m$/.exec(distance);
      if(!given)return null;
      leg=Number(given[1])*10+Number(given[2]);
    }else{
      const expr=this.measureExpression(q);
      if(!expr||expr.op||expr.target!=='何m'||!/^([1-9])km$/.test(expr.left))return null;
      distance=expr.left;leg=Number(distance[0])*10;
    }
    const end=round?leg*2:leg-start;
    if(step>end+1)return null;
    const back=round&&step>=leg,fit=step<end?'under':step===end?'exact':'over';
    const x=n=>48+264*n/leg,here=x(back?end-step:start+step);
    const {put,box,line,label,draw,ink,blue,teal,orange}=this.diagramCanvas('walk');
    const goal=school?'がっこう':'こうえん',color=fit==='over'?orange:back?teal:blue;
    box(1,1,358,156,'#dff5ff','none',14);
    put('path',{d:'M1 100Q95 30 190 87T359 75V149H1Z',fill:'#b4e5ae'});
    label(48,23,'いえ',ink,17);
    label(312,23,goal,ink,17);
    label(180,24,distance,blue,21);
    put('path',{d:'M91 41H269M98 36L91 41 98 46M262 36L269 41 262 46',fill:'none',stroke:blue,strokeWidth:2});
    box(28,54,40,29,'#fff2c9',ink,2);
    put('path',{d:'M21 56L48 33 75 56Z',fill:'#fc8562',stroke:ink,strokeWidth:2});
    box(35,64,9,9,'#8bdeef',ink,1);
    box(51,63,10,20,'#d79b72',ink,2);
    if(school){
      box(282,48,60,35,'#fff',ink,2);
      box(301,37,22,46,'#ffe396',ink,2);
      put('circle',{cx:312,cy:49,r:8,fill:'white',stroke:ink,strokeWidth:2});
      put('path',{d:'M312 43V49H317',fill:'none',stroke:ink,strokeWidth:2});
      box(307,68,10,15,blue,ink,1);
      for(const x of [287,328])for(const y of [54,68])box(x,y,9,8,'#aaebfb',blue,1);
    }else{
      for(const x of [297,329]){
        line(x,60,x,83,'#99603d',7);
        put('circle',{cx:x,cy:x===297?51:58,r:x===297?18:14,fill:x===297?'#48ba8b':'#94d462',stroke:teal,strokeWidth:2});
      }
    }
    box(2,114,356,31,'#fff3cf','#e5c585',10);
    if(start)line(x(0),132,x(start),132,'#a4aeb7',7);
    line(x(start),132,back?x(leg):here,132,blue,7);
    if(back)line(x(leg),132,here,132,teal,7);
    for(let i=0;i<=leg;i++){
      const major=i%10===0||i===leg;
      line(x(i),major?118:125,x(i),129,ink,major?2:1);
    }
    if(start)line(x(start),115,x(start),143,orange,3);
    const e=React.createElement;
    put('g',{'data-walk-metres':step*100,'data-walk-fit':fit,
      transform:'translate('+here+' 132) scale('+(back?-1:1)+' 1)',stroke:ink,strokeWidth:2.5},
      e('path',{d:'M0 -12l-6 11h-4 M0 -12l7 11h4',fill:'none',strokeWidth:4,strokeLinecap:'round'}),
      e('rect',{x:-13,y:-24,width:12,height:13,rx:4,fill:'#fa774d'}),
      e('rect',{x:-6,y:-25,width:13,height:16,rx:5,fill:'#ffcf58'}),
      e('circle',{cx:1,cy:-31,r:10,fill:'#ffdfb4'}),
      e('circle',{cx:5,cy:-31,r:1.5,fill:ink,stroke:'none'}),
      e('path',{d:'M-10 -35Q-5 -51 10 -37L16 -35Z',fill:'#f66850'}));
    const caption=school?'ここから':round?'あるいた きょり':'いえから';
    label(180,183,caption+'  '+step*100+'m',color,21);
    const guide=fit==='over'?'とおりすぎたよ。ひとつ もどろう。':
      fit==='exact'?(round?'いえに とうちゃく！ いきと かえりを あわせたね。':goal+'に とうちゃく！ 1km は 1000m だよ。'):
      back?'こうえんから おなじ みちで いえに かえろう。':
      school?q.visual.first+' あるいた ところから がっこうまで すすもう。':'いえから こうえんまで すすもう。';
    const actions=[1,5,-1].map(n=>({label:n<0?'ひとつ もどる':n*100+'m すすむ',
      step:step+n,disabled:step+n<0||step+n>end+1||round&&!back&&step+n>leg}));
    const description='いえから '+goal+'まで '+distance+'。'+caption+' '+step*100+'m。'+guide;
    return {title:round?'こうえんに いって かえろう':goal+'まで あるこう',launcher:'おさんぽゲーム',
      visual:draw(195,description),guide,actions};
  }
""";
}
