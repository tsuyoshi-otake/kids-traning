namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // The question model describes hit regions in the same coordinates as the drawing.
    // Only the dialog binds handlers, so closing it invalidates every old selection.
    private const string PolygonActivityScript = """
  polygonBoard(model,go){
    const h=React.createElement;
    const buttons=model.targets.map(({a,b,label,step,selected,radius},index)=>{
      const props={key:index,className:'kt-shape-target',tabIndex:0,role:'button',
        'aria-label':label,'aria-pressed':selected,stroke:'transparent',
        onClick:()=>go(step),onKeyDown:event=>{
          if(event.key==='Enter'||event.key===' '){
            event.preventDefault();
            if(!event.repeat)go(step);
          }
        }};
      return b?h('line',{...props,x1:a[0],y1:a[1],x2:b[0],y2:b[1],strokeWidth:radius*2}):
        h('circle',{...props,cx:a[0],cy:a[1],r:radius*.65,strokeWidth:radius*.7,fill:'transparent'});
    });
    return h('div',{className:'kt-shape-board'},model.visual,
      h('svg',{viewBox:'0 0 440 240',role:'group','aria-label':'ずの へんや かどを えらぶ'},...buttons));
  }

  polygonTargets(points,side,corner){
    // Vertices are painted last so the junction between two broad edges remains selectable.
    // Leave the middle of even the shortest edge open for side selection on a scaled drawing.
    const radius=Math.min(19,...points.map(([x,y],i)=>{
      const [u,v]=points[(i+1)%points.length];
      return Math.hypot(u-x,v-y)*.28;
    }));
    return [
      ...points.map((a,i)=>({a,b:points[(i+1)%points.length],radius,...side(i)})),
      ...points.map((a,i)=>({a,radius,...corner(i)}))
    ];
  }

  // The first sixteen phases belong to the original tracing and folding controls.
  // Extra phases encode one edge, one vertex, or an ordered pair of different edges.
  polygonSelection(points,phase,orientation,degrees,grade){
    const n=points.length,base=orientation*64;
    const pair=phase>=32&&phase<32+n*n;
    const edge=pair?Math.floor((phase-32)/n):phase>=16&&phase<16+n?phase-16:-1;
    const other=pair?(phase-32)%n:-1,vertex=phase>=24&&phase<24+n?phase-24:-1;
    const rad=degrees*Math.PI/180,cos=Math.cos(rad),sin=Math.sin(rad);
    const turned=points.map(([x,y])=>[220+(x-220)*cos-(y-120)*sin,120+(x-220)*sin+(y-120)*cos]);
    const targets=this.polygonTargets(turned,
      i=>({label:(i+1)+'ばんの へん',selected:i===edge||i===other,
        step:base+(edge>=0&&other<0&&edge!==i?32+edge*n+i:16+i)}),
      i=>({label:(i+1)+'ばんの '+(grade===1?'かど':'ちょうてん'),selected:i===vertex,step:base+24+i}));
    const vector=i=>points[(i+1)%n].map((value,k)=>value-points[i][k]);
    const length=i=>Math.hypot(...vector(i));
    const same=(a,b)=>Math.abs(a-b)<1e-6;
    if(vertex>=0){
      const [x,y]=vector(vertex),[u,v]=vector((vertex+n-1)%n),right=same(x*u+y*v,0);
      const guide=grade===1?'えらんだ かどで、ふたつの へんが つながって いるね。':
        right?'紙の すみが ふたつの へんに ぴったり。ここは 直角だよ。':
          '紙の すみと へんが ずれるね。ほかの ちょう点も おして みよう。';
      return {targets,vertex,edge,other,guide};
    }
    if(other<0)return {targets,vertex,edge,other,guide:edge<0?'':'オレンジの せんが えらんだ へん。もう ひとつ おして、ながさを くらべよう。'};

    const [x,y]=vector(edge),[u,v]=vector(other);
    const one=length(edge),two=length(other),equal=same(one,two);
    const parallel=grade===4?(same(x*v-y*u,0)?' この2辺は平行だよ。':' この2辺は平行ではないよ。'):'';
    const guide=(equal?'はしを そろえると ぴったり。ながさは おなじだよ。':
      (one>two?'オレンジ':'みどり')+'の へんが はみでるね。こちらが ながいよ。')+parallel;
    const h=React.createElement,k=358/Math.max(...points.map((_,i)=>length(i)));
    const strip=(size,color,width)=>h('line',{x1:41,y1:25,x2:41+size*k,y2:25,stroke:color,strokeWidth:width});
    const comparison=h('svg',{className:'kt-shape-compare',viewBox:'0 0 440 50',role:'img','aria-label':'へんの はしを そろえた ず',
      'data-length-match':String(equal)},
      strip(one,'#ce5512',21),strip(two,'#007c74',10),
      h('path',{d:'M41 5 V45',stroke:'#285273',strokeWidth:4}));
    return {targets,vertex,edge,other,guide,comparison};
  }
""";
}
