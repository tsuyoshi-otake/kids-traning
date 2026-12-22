namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string LengthActivityScript = """
  ribbonPlan(q){
    // The two ends are positions on the ruler. The ribbon starts at the
    // first mark, including when a piece has already been cut away.
    const v=q.visual||{};
    if(q.subtype==='ruler-span'){
      const old=!q.visual&&/^ものさしの (\d+)cmから (\d+)cmまで/.exec(q.prompt);
      const start=old?+old[1]:v.start,end=old?+old[2]:v.end;
      return Number.isInteger(start)&&Number.isInteger(end)&&start>=0&&start<end&&end<=14?
        {start,end,unit:'cm',guide:start+'cmから '+end+'cmまで リボンを のばそう。'}:null;
    }
    if(q.subtype==='length-compare-mm'){
      const {cm,mm}=v;
      return Number.isInteger(cm)&&Number.isInteger(mm)&&cm>=1&&cm<=9&&mm>=1&&mm<=9?
        {start:cm*10+mm,end:(cm+1)*10,unit:'mm',compare:true,guide:'あおい ひもの さきから、あかい ひもの さきまで のばそう。'}:null;
    }
    const expr=q.subtype==='length-story'&&v.second?
      {left:v.first,op:'+',right:v.second}:
      q.subtype==='length-to-meter'||q.subtype==='length-story'?
      {left:v.whole,op:'-',right:v.first}:this.measureExpression(q);
    if(!expr)return null;
    const {left,op,right,target=''}=expr;
    const unit=[left,right,target].some(t=>typeof t==='string'&&t.includes('mm'))?'mm':'cm';
    const read=t=>{
      const m=/^(?:(\d+)m)?(?:(\d+)cm)?(?:(\d+)mm)?$/.exec(t);
      return m?((+m[1]||0)*1000+(+m[2]||0)*10+(+m[3]||0))/(unit==='mm'?1:10):NaN;
    };
    const a=read(left),b=op?read(right):0;
    if(!Number.isInteger(a)||a<=0||!Number.isInteger(b)||op&&b<=0)return null;
    const start=op==='-'?b:0,end=op==='+'?a+b:a;
    if(end<=start||end>900)return null;
    const guide=op==='-'?'はいいろは きった ぶん。のこりの ながさに あわせよう。':
      op==='+'?'ふたつ つないだ ながさに あわせよう。':'おてほんと おなじ ながさの リボンを つくろう。';
    return {start,end,unit,join:op==='+'?a:0,guide};
  }
  lengthActivity(q,step){
    const plan=this.ribbonPlan(q);
    if(!plan)return null;
    const {start,end,unit,join,compare}=plan,span=end-start;
    const tape=q.subtype==='length-story'||q.subtype==='length-to-meter';
    const item=compare?'ひもの さ':tape?'テープ':'リボン';
    // Keep the slider evenly spaced. On long, fine-grained orders, lay
    // out whole hundreds first so even the last millimetre is reachable.
    const stride=span>100&&span%10===0?10:1;
    const laid=Math.floor((span-1)/(100*stride))*100*stride;
    const max=Math.min(100,Math.ceil(((span-laid)/stride+1)/10)*10);
    if(!Number.isInteger(step)||step<0||step>max)return null;
    const length=laid+step*stride,tip=start+length,exact=tip===end;
    const fit=exact?'exact':tip<end?'short':'long';
    const {box,label,line,put,draw,ink,orange,teal,blue}=this.diagramCanvas('ribbon');
    const extent=start+laid+max*stride,x=n=>24+312*n/extent;
    const status=exact?'ぴったり！':tip<end?'みじかい':'ながい';
    const color=exact?teal:orange;
    if(compare){
      line(12,21,56,21,'#d34058',6);
      line(12,35,39,35,'#357ec3',6);
    }else if(tape){
      put('circle',{cx:32,cy:27,r:15,stroke:'#3979bf',strokeWidth:8,fill:'white'});
      line(32,42,60,42,'#3979bf',7);
    }else{
      box(16,17,37,28,'#ffcf62','#aa5b32',4);
      box(13,13,43,10,'#ffe693','#aa5b32',3);
      if(exact){
        box(30,13,9,32,'#ee557b','#b42f59',1);
        put('path',{d:'M34 14C8 16 22 -10 34 14C46 -10 60 16 34 14Z',fill:'#ff91ac',stroke:'#b42f59',strokeWidth:2});
      }
    }
    label(104,35,item,teal,17);
    this.measureLabel(label,188,35,length+unit,teal,20);
    box(237,9,114,36,exact?'#c6f4dc':'#fff0d6',color,18);
    label(294,34,status,color,19);
    const band=(from,to,y,fill)=>put('rect',{x:x(from),y,width:x(to)-x(from),height:16,fill});
    if(compare){
      band(0,end,54,'#d34058');
      band(0,start,74,'#357ec3');
    }else{
      if(start&&q.subtype!=='ruler-span')band(0,start,64,'#a9b9c2');
      band(start,join||end,64,'#3979bf');
      if(join)band(join,end,64,'#9757b1');
    }
    line(x(start),90,x(start),141,ink,2);
    put('line',{x1:x(end),y1:53,x2:x(end),y2:141,stroke:color,strokeWidth:2,strokeDasharray:'5 3'});
    band(start,tip,108,exact?'#159274':'#df4a73');
    line(x(start),116,x(tip),116,'#ffced9',3);
    put('path',{'data-ribbon-fit':fit,'data-ribbon-length':length,'data-ribbon-unit':unit,
      transform:'translate('+x(tip)+' 116)',d:'M0 0L-8 21M0 0L8 21M0 0L-6 -12M0 0L6 -12',
      stroke:ink,strokeWidth:3,fill:'none'});
    for(const dx of [-7,7])put('circle',{cx:x(tip)+dx,cy:101,r:5,fill:'#ffe28c',stroke:ink,strokeWidth:3});
    box(6,141,348,48,'#ffedb2','#b7793a',6);
    const tick=extent<=110?1:10,major=extent<=16?1:tick*10;
    for(let i=0;i<=extent;i+=tick){
      const big=i%major===0;
      line(x(i),141,x(i),big?163:155,ink,big?2:1);
      if(big)label(x(i),182,String(i),ink,14);
    }
    label(150,220,'1めもり',blue,18);
    this.measureLabel(label,220,220,tick+unit,blue,18);
    const grouped=unit==='mm'&&length>=10?Math.floor(length/10)+'cm'+(length%10?length%10+'mm':''):
      unit==='cm'&&length>=100?Math.floor(length/100)+'m'+(length%100?length%100+'cm':''):'';
    const guide=exact?'ぴったり！ '+length+unit+(grouped?' ＝ '+grouped:'')+' だよ。':
      tip>end?'ながすぎたね。すこし もどそう。':laid&&step===0?laid+unit+'まで はかったよ。つづきを のばそう。':plan.guide;
    const actions=[{label:'− '+stride+unit,step:step-1,disabled:step===0},
      {label:'＋ '+stride+unit,step:step+1,disabled:step===max}];
    if(max>=10)actions.push({label:'＋ '+(stride*10)+unit,step:step+10,disabled:step+10>max});
    const description=plan.guide+' '+item+'は '+length+unit+'。'+status;
    const title=compare?'ひもの ながさを くらべよう':tape?'テープを はかろう':'プレゼントの リボンやさん';
    return {title,launcher:'ものさしゲーム',guide,
      visual:draw(230,description),actions,slider:{max,label:compare?item:item+'の ながさ'}};
  }
""";
}
