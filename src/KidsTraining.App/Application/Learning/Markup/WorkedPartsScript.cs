namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string WorkedPartsScript = """
  workedPartsDiagram(q){
    // Use the hands-on net for faces, retaining the transparent assembled
    // view for questions about parallel planes.
    const kind=q.diagram?.kind;
    if((q.grade>=2&&(q.figureKind==='box'||q.figureKind==='cube'))||
       (kind==='box'&&Array.isArray(q.diagram.values)&&q.diagram.values.length===0)){
      return this.solidActivity(q,0,true)?.visual||null;
    }
    if(kind==='sum'||kind==='difference')return this.workedFractionTape(q);
    if(kind==='product'||kind==='quotient'||q.topic==='frac'&&(q.isFracViz||q.subtype==='frac-quantity')){
      return this.fractionActivity(q,0,true)?.visual||null;
    }
    return null;
  }
  workedFractionLabel(n,d,reduce){
    if(d===1)return String(n);
    const original=n+'/'+d;
    if(!reduce)return original;
    let u=n,v=d;
    while(v){const r=u%v;u=v;v=r;}
    return u>1?original+' ＝ '+(d===u?n/u:(n/u)+'/'+(d/u)):original;
  }
  workedFractionTape(q){
    const {kind,values}=q.diagram;
    if(!Array.isArray(values)||values.length!==5||!values.every(n=>Number.isInteger(n)&&n>=1&&n<=24))return null;
    const [a,b,c,d,unit]=values;
    if(!a||!b||!c||!d||!unit||a>=b||c>=d||unit%b||unit%d)return null;
    const plus=kind==='sum',start=a*unit/b,change=c*unit/d,result=plus?start+change:start-change;
    if(result<0||result>unit)return null;
    const {put,label,line,draw,ink,orange,teal}=this.diagramCanvas(kind);
    const first=start+'/'+unit,second=change+'/'+unit,answer=this.workedFractionLabel(result,unit,q.grade>=5);
    const lhs=b===unit?first:a+'/'+b+' ＝ '+first,rhs=d===unit?second:c+'/'+d+' ＝ '+second;
    const wide=lhs!==first||rhs!==second||answer.includes('＝');
    const left=wide?158:95,w=(352-left)/unit;
    const row=(y,sign,name,color,part)=>{
      label(15,y+23,sign,ink,23);
      label((left+19)/2,y+23,name,color,wide?18:21);
      for(let i=0;i<unit;i++){
        const x=left+i*w,mark=part(i);
        const fill=mark==='first'?'#a2e3d8':mark==='second'?'#ffcf79':mark==='removed'?'#ffead1':'#fff';
        put('rect',{x,y,width:w,height:33,fill,stroke:ink,strokeWidth:1.8,'data-tape-part':mark});
        if(mark==='removed')line(x+w*.2,y+28,x+w*.8,y+5,orange,3);
      }
    };
    row(8,'',lhs,teal,i=>i<start?'first':'empty');
    row(54,plus?'＋':'−',rhs,orange,i=>i<change?'second':'empty');
    line(7,99,353,99,ink,2);
    row(111,'＝',answer,ink,i=>i<Math.min(start,result)?'first':i<result?'second':i<start?'removed':'empty');
    return draw(153,'1ますは 1/'+unit+'。'+first+(plus?' に '+second+' を つなげると ':' から '+second+' の ぶんに ななめ線を ひくと、のこりは ')+answer+'。');
  }
""";
}
