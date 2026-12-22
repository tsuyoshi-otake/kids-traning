namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string UnitDiagramScript = """
  measureExpression(q){
    // Shared by the static unit diagrams and the hands-on measuring games.
    // Do not treat unit selection or word problems as bare quantities.
    const expr=/^(\d+[a-zA-Z]+(?:\d+[a-zA-Z]+)?)(?: ([+-]) (\d+[a-zA-Z]+(?:\d+[a-zA-Z]+)?))? は ?((?:何[a-zA-Z]+)*)？$/.exec(q.prompt);
    if(!expr)return null;
    const [,left,op,right,target]=expr;
    return {left,op,right,target};
  }
  measurePrompt(q){
    // Keep the original expression for the diagram, records and review
    // matching. The question, its reader and the game share one story.
    if(q?.topic!=='measure'||![2,3].includes(q.grade)||q.display)return null;
    const expr=this.measureExpression(q);
    if(!expr)return null;
    const {left,op,right,target}=expr;
    if(left.endsWith('km'))return 'いえから こうえんまで '+left+'。'+target+'？';
    const water=left.endsWith('L'),fruit=left.endsWith('g');
    const what=water?'えんそくの 水':fruit?'みかん':'プレゼントの リボン';
    if(!op)return what+' '+left+'は '+target+'？';
    if(op==='+')return what+' '+left+'と '+right+'。あわせて'+(target?' '+target:'')+'？';
    if(water)return '水が '+left+' いるよ。いま '+right+'。あと どれだけ？';
    return 'リボン '+left+'から '+right+' きると、のこりは？';
  }
  // SVG text cannot use HTML ruby. Reserve a row above the measurement
  // and space adjacent quantities far enough apart for their readings.
  measureLabel(label,x,y,text,fill,size=19){
    const parts=Array.from(text.matchAll(/([0-9]+|？)([A-Za-z]+)/g));
    if(!parts.length||parts.map(m=>m[0]).join('')!==text)return label(x,y,text,fill,size);
    const units=this.measurementUnits(),small=8;
    const widths=parts.map(([value,,unit])=>Math.max(value.length*size*.61,(units[unit]?.length||0)*small)+4);
    let left=x-widths.reduce((sum,width)=>sum+width,0)/2;
    for(const [index,[value,,symbol]] of parts.entries()){
      const center=left+widths[index]/2;
      label(center,y,value,fill,size);
      if(units[symbol])label(center,y-size,units[symbol],fill,small);
      left+=widths[index];
    }
  }
  unitDiagram(q,worked){
    // A resumed ruler question from before the endpoints were saved.
    if(q.subtype==='ruler-span'){
      const old=/^ものさしの (\d+)cmから (\d+)cmまで、長さは 何cm？$/.exec(q.prompt);
      return old?this.earlyMathDiagram({...q,visual:{start:+old[1],end:+old[2]}},worked):null;
    }
    const expr=this.measureExpression(q);
    if(!expr)return null;
    const {left,op,right,target}=expr,items=op?[left,right]:[left],water=q.prompt.includes('L');
    const [large,small,base]=water?(/^\d+dL$/.test(left)&&target==='何mL'?
      ['dL','mL',100]:['L','dL',10]):q.prompt.includes('kg')?['kg','g',1000]:
      q.prompt.includes('km')?['km','m',1000]:q.prompt.includes('mm')?['cm','mm',10]:['m','cm',100];
    const parts=items.map(text=>{
      let total=0;
      for(const [,n,unit] of text.matchAll(/(\d+)([a-zA-Z]+)/g))
        total+=Number(n)*(unit===large?base:unit===small?1:unit==='mL'&&large==='L'?.01:NaN);
      return total/base;
    });
    if(!parts.every(n=>n>0&&n<=10))return null;
    const {box,label,line,draw,ink,blue,teal}=this.diagramCanvas(water?'capacity-units':'measure-units');
    const max=Math.ceil(Math.max(...parts)),tick=water&&large==='L'&&target==='何mL'?'100mL':(base/10)+small;
    const result=worked?q.answer:target.replaceAll('何','？')||'？';
    const expression=items.join(op==='+'?' ＋ ':' − ')+' ＝ '+result;
    if(water){
      // A large measure is ten equal levels. Show one level separately at
      // the same scale, even when only a fraction of a cup is filled.
      const h=op?60:100,w=Math.min(82,Math.floor(224/max)-4);
      const cup=(x,y,amount)=>{
        box(x,y,w,h,'#f4fbff',ink,3);
        const level=h*amount;
        box(x,y+h-level,w,level,'#9cdbfa',blue);
        for(let i=1;i<10;i++)line(x,y+h*i/10,x+(i===5?.65:.35)*w,y+h*i/10,ink,1.4);
      };
      parts.forEach((amount,row)=>{
        const n=Math.ceil(amount),y=7+row*72;
        for(let i=0;i<n;i++)cup(122+(i-n/2)*(w+4),y,Math.min(1,amount-i));
      });
      const bottom=op?139:107;
      label(296,bottom-64,'1めもり',ink,17);
      this.measureLabel(label,296,bottom-30,tick,blue);
      box(296-w/2,bottom-h/10,w,h/10,'#9cdbfa',blue);
      if(op)label(12,78,op==='+'?'＋':'−',teal);
      label(180,bottom+30,expression,teal,op?17:22);
      return draw(bottom+40,'1めもり '+tick+'の ます。'+items.join(op==='+'?' たす ':' ひく ')+' は '+result+'。');
    }
    const scale=312/max;
    parts.forEach((amount,row)=>{
      const y=12+row*42;
      box(30,y,312,28,'#fff4d6');
      box(30,y,scale*amount,28,row?'#ffdb98':'#aae8dc',teal);
      for(let i=1;i<max*10;i++){
        const x=30+i*scale/10;
        line(x,y,x,y+(i%10?8:28),ink,i%10?1:2);
      }
    });
    if(op)label(13,59,op==='+'?'＋':'−',teal);
    const y=op?117:75;
    label(150,y,'1めもり',blue,18);
    this.measureLabel(label,220,y,tick,blue,18);
    label(180,y+31,expression,teal,op?18:22);
    return draw(y+41,'1めもり '+tick+'。'+items.join(op==='+'?' たす ':' ひく ')+' は '+result+'。');
  }
""";
}
