namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Reading activities match a target dial. Duration activities start at the
    // stated time and trace an interval, including the turn past twelve.
    private const string ClockMotionScript = """
  clockMotionPlan(q){
    const valid=(n,lo,hi)=>Number.isInteger(n)&&n>=lo&&n<=hi;
    const dial=(h,m)=>valid(h,1,12)&&valid(m,0,59);
    if(q.isClock){
      if(!dial(q.h,q.m))return null;
      const hours=q.ask==='hour';
      return {hours,origin:hours?0:q.h*60,span:hours?12:60,reference:q};
    }
    if(q.interval){
      const {hour,start,end}=q.interval;
      if(q.subtype==='elapsed-hours'){
        return valid(start,1,11)&&valid(end,1,11)?{hours:true,origin:start*60,span:12-start+end}:null;
      }
      if(!dial(hour,start)||!valid(end,0,59))return null;
      const span=end-start+(q.subtype==='elapsed-cross-hour'?60:0);
      return valid(span,1,60)?{origin:hour*60+start,span}:null;
    }
    const {h,m,delta}=q.visual||{};
    if(!dial(h,m)||!valid(Math.abs(delta),1,60))return null;
    return {origin:h*60+m,span:Math.abs(delta),back:delta<0};
  }
  clockMotionActivity(q,step){
    const plan=this.clockMotionPlan(q);
    if(!plan||!Number.isInteger(step)||step<0||step>plan.span)return null;
    const {origin,span,hours,reference,back}=plan;
    const dial=total=>({h:Math.floor(total/60)%12||12,m:total%60});
    // The math renderer reads "10:40" as a ratio, so spell out both units.
    const time=t=>t.h+'じ'+(t.m?this.minuteText(t.m):'');
    const start=reference||dial(origin),now=dial(origin+(back?-1:1)*step*(hours?60:1));
    const elapsed=step+(hours?'じかん':this.minuteWord(step));
    const direction=back?'もどす':'すすめる';
    const {put,label,draw,ink,blue,teal,orange}=this.diagramCanvas('clock-motion');
    const left=reference?'もんだい':'はじめ';
    label(82,23,left,blue,19);
    label(278,23,reference?'あわせよう':'いま',teal,19);
    for(const [x,t] of [[82,start],[278,now]]){
      put('g',{},this.clockDiagram(t,false,'translate('+x+' 116) scale(.62)'));
    }
    // One slice per tick keeps full turns and counter-clockwise motion unambiguous.
    const ticks=hours?12:60,base=hours?origin/60:origin%60;
    const tip=i=>{
      const a=(base+(back?-i:i))*2*Math.PI/ticks;
      return [278+79*Math.sin(a),116-79*Math.cos(a)];
    };
    for(let i=0;i<step;i++){
      const passedTwelve=hours?base+i>=12:back?i>=base:base+i>=60;
      put('path',{'data-motion-tick':i,d:'M'+tip(i)+' A79 79 0 0 '+(back?0:1)+' '+tip(i+1),
        stroke:passedTwelve?orange:teal,strokeWidth:6,fill:'none'});
    }
    const [cx,cy]=tip(step);
    put('circle',{cx,cy,r:4,fill:ink});
    put('path',{d:'M166 116 H194 M185 107 L194 116 L185 125',fill:'none',stroke:ink,strokeWidth:4});
    label(180,222,elapsed+(back?' まえ':' すすんだ'),teal,21);
    const guide=reference?(hours?'みじかい はり':'ながい はり')+'を ひだりの とけいに あわせよう。':
      time(start)+' から '+elapsed+(back?' もどすと ':' すすむと ')+time(now)+'。';
    const actions=[{label:hours?'1じかん '+direction:'1ぷん '+direction,step:step+1,disabled:step===span}];
    if(!hours&&span>=5)actions.push({label:'5ふん '+direction,step:step+5,disabled:step+5>span});
    actions.push({label:'ひとつ もどる',step:step-1,disabled:step===0});
    const description=left+'。'+this.clockHandDescription(start)+'うごかした とけい。'+this.clockHandDescription(now)+' '+elapsed;
    return {title:'はりを うごかそう',visual:draw(235,description),guide,actions,slider:{max:span,label:'はりを '+direction}};
  }
""";
}
