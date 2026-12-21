namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ReadingSceneScript = """
  // Each frame is [setting, caption, ...pictures]. Only an actual sequence
  // gets arrows. Comparisons (e.g. two speakers) have no implied time order.
  readingSceneDiagram(q,worked){
    const scene=this.readingSceneFor(q);
    if(!scene)return null;
    const frames=worked?scene.review:scene.quiz;
    const art=this.readingArt(),{h,rect,path,text,stamp}=art;
    const count=frames.length,sequence=worked&&!scene.parallel&&count>1;
    const gap=sequence?14:7,width=(354-gap*(count-1))/count;
    const height=[0,126,112,94,86][count],bottom=height+33;
    const drawings=[],description=[];
    for(const [index,[place,caption,...pictures]] of frames.entries()){
      const x=3+index*(width+gap),cx=x+width/2;
      const layer=this.readingSetting(art,place,width,height);
      const step=Math.min((width-4)/Math.max(pictures.length,1),height*.89);
      const center=width/2;
      for(const [i,key] of pictures.entries()){
        const person=art.isPerson(key);
        const size=Math.min(height*(person?.88:.83),step);
        const mid=center+(i-(pictures.length-1)/2)*step;
        const floor=height*.90;
        const y=person?floor-size*.46:floor-size*.46-Math.max(0,(height-size)*.27);
        const mirror=i>0&&person&&!key.endsWith('.run')&&!key.endsWith('.walk');
        layer.push(stamp(key,mid,y,size,mirror));
      }
      drawings.push(h('svg',{x,y:3,width,height,viewBox:'0 0 '+width+' '+height,overflow:'hidden',
        'data-setting':place,'aria-hidden':true},...layer));
      drawings.push(rect(x,3,width,bottom,'none','#96b6c3',1.6,7));
      drawings.push(rect(x+1,3+height,width-2,32,worked?'#e3f6ef':'#f0f7ff','none',0,5));
      const labelSize=Math.min(count===1?20:18,(width-8)/(caption.length-.55*(caption.match(/ /g)||[]).length));
      drawings.push(text(cx,height+26,caption,worked?'#116451':'#1f4f74',labelSize));
      const details=pictures.map(key=>art.names[key]).filter((name,i,names)=>
        name&&(!caption.replaceAll(' ','').includes(name)||names.indexOf(name)!==names.lastIndexOf(name)));
      description.push(caption+(details.length?'（'+details.join('、')+'）':''));
      if(sequence&&index){
        drawings.push(path('M'+(x-18)+' '+(height*.57)+'h18m-7 -7l7 7 -7 7','none','#fff',8));
        drawings.push(path('M'+(x-18)+' '+(height*.57)+'h18m-7 -7l7 7 -7 7','none','#c45623',3.4));
      }
    }
    let accessible=description.join(sequence?' → ':'。'),viewHeight=bottom+7;
    // Keep the words and actions above the interpretation. Never expose a
    // character's inferred feelings in the question or its accessible name.
    if(worked&&scene.feelings){
      const [before,after]=scene.feelings;
      const y=viewHeight;
      drawings.push(h('g',{'data-feelings':true},
        rect(3,y,153,32,'#e7efff','#9cb2d3',1,12),text(79,y+22,before,'#25436f',17),
        path('M164 '+(y+16)+'h31m-8 -7l8 7 -8 7','none','#b4471a',3),
        rect(204,y,153,32,'#fff0c9','#ddae61',1,12),text(281,y+22,after,'#823e16',17)));
      viewHeight+=36;
      accessible+='。'+before+' → '+after;
    }
    return h('svg',{viewBox:'0 0 360 '+viewHeight,role:'img',focusable:'false','data-diagram':'reading-scene',
      'aria-label':accessible,strokeLinejoin:'round',strokeLinecap:'round'},...drawings);
  }
  readingArt(){
    if(this._readingArt)return this._readingArt;
    const {h,path,dot,oval,rect,text}=this.sceneShapes();
    const ink='#304456',leaf='#319766',water='#53b5e1',red='#ee554f',cream='#fff9ec',gold='#ffbf43',tan='#d99450';
    const names={},drawers={},cache=new Map();
    const add=(id,name,render)=>{names[id]=name;drawers[id]=render;};
    const stamp=(id,x=50,y=50,size=100,mirror=false,turn=0)=>{
      // Cache only the immutable artwork, never question data or the answer.
      if(!cache.has(id)&&Object.hasOwn(drawers,id))cache.set(id,drawers[id]());
      const transform='translate('+x+' '+y+') rotate('+turn+') scale('+(mirror?-size:size)/100+' '+size/100+') translate(-50 -50)';
      return h('g',{transform,'data-picture':id},...(cache.get(id)||[]));
    };
    const art={h,path,dot,oval,rect,text,stamp,add,names,ink,leaf,water,red,cream,gold,tan};
    this.readingCharacters(art);
    this.readingProps(art);
    return this._readingArt=art;
  }
""";
}
