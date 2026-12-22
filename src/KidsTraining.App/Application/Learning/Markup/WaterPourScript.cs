namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // A rectangular measuring cup pivots about its lip. The free surface stays
    // horizontal. Water leaving the lip falls under gravity to the receiving
    // mark; only the portion that has landed raises the water level.
    private const string WaterPourScript = """
  waterFrame(from,seconds){
    const tilt=.36,gravity=3000,speed=184;
    const angleAt=t=>Math.min(1,Math.max(0,t/tilt))*Math.PI/2;
    const poolAt=t=>{
      const slope=Math.tan(angleAt(t)),width=slope>0?Math.min(80,68/slope):80;
      const rise=Math.min(68,width*slope);
      return {width,rise,fraction:width*(68-rise/2)/(80*68)};
    };
    const angle=angleAt(Math.min(seconds,.82-seconds));
    const {width,rise}=poolAt(seconds);
    // Solve impact within the active bottle. The 1 L shortcut adds a
    // separate full bottle, so a pour is always just one measuring cup.
    const fall=dl=>Math.sqrt(2*(238-10*dl-117)/gravity);
    const landed=dl=>from+1-poolAt(seconds-fall(dl)).fraction;
    const bottom=10*Math.floor(from/10);
    let lo=from-bottom,hi=lo+1;
    // Stop a falling parcel at the surface. The boundary values handle
    // the initial free fall and the final settling exactly.
    if(landed(lo)<=bottom+lo)hi=lo;
    else if(landed(hi)>=bottom+hi)lo=hi;
    else for(let i=0;i<12;i++){
      const mid=(lo+hi)/2;
      if(landed(mid)>bottom+mid)lo=mid;
      else hi=mid;
    }
    const level=bottom+lo,tail=Math.max(0,seconds-tilt),head=Math.min(seconds,fall(lo));
    const point=t=>[128+speed*t,117+gravity*t*t/2];
    const stream=head>tail?'M'+point(tail)+' Q'+[128+speed*(tail+head)/2,117+gravity*tail*head/2]+' '+point(head):'';
    const since=seconds-fall(lo),amp=Math.min(6,lo*9);
    return {level,angle:angle*180/Math.PI,stream,
      wave:since>0?amp*Math.sin(32*since)*Math.exp(-9*Math.max(0,since-tilt)):0,
      pool:'M0 0V68H-'+width+'V'+rise+'Z'};
  }
  WaterBoard({app,model,step,go}){
    // Keep frames local to this board. Only whole measures change the
    // activity cursor; neither rendering nor cancelling can submit an answer.
    const [running,run]=React.useState(false),[frame,draw]=React.useState(null);
    const prior=React.useRef(step),latest=React.useRef(go);
    const plan=model.water,full=plan.base+step>plan.goal;
    React.useLayoutEffect(()=>{latest.current=go;});
    React.useLayoutEffect(()=>{
      const from=prior.current;
      prior.current=step;
      if(step!==from+1)run(false);
      if(step!==from+1||window.matchMedia('(prefers-reduced-motion: reduce)').matches){
        draw(null);
        return;
      }
      let id;
      const start=performance.now();
      const tick=now=>{
        const t=Math.max(0,(now-start)/1000);
        if(t>=.82){draw(null);return;}
        draw(app.waterFrame(plan.base+from,t));
        id=requestAnimationFrame(tick);
      };
      tick(start);
      return ()=>cancelAnimationFrame(id);
    },[step]);
    React.useEffect(()=>{
      if(!running)return;
      if(full||step===0){run(false);return;}
      const stop=()=>run(false);
      const timer=setTimeout(()=>{if(document.hidden)stop();else latest.current(step+1);},900);
      window.addEventListener('blur',stop);
      document.addEventListener('visibilitychange',stop);
      return ()=>{
        clearTimeout(timer);
        window.removeEventListener('blur',stop);
        document.removeEventListener('visibilitychange',stop);
      };
    },[step,running,full]);
    const toggle=()=>{
      if(!running&&!full)go(step+1);
      run(!running);
    };
    return React.createElement(React.Fragment,null,
      frame?app.waterDrawing(plan,step,frame):model.visual,
      React.createElement('button',{type:'button',className:'kt-pour','aria-pressed':running,
        disabled:full,onClick:toggle},running?'とめる':'そそぐ'));
  }
""";
}
