namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // A step changes the drawing only. The original question still owns grading.
    private const string FractionActivityScript = """
  fractionActivity(q,step,worked=false){
    if(!q)return null;
    const kind=q.diagram?.kind,lower=q.topic==='frac'&&!kind;
    if(!['equivalent','sum','difference','product','quotient'].includes(kind)&&
       !(lower&&(q.isFracViz||q.subtype==='frac-quantity')))return null;
    const e=React.createElement,parts=[],ink='#204665',teal='#08736c',blue='#286da2',orange='#aa4317';
    const mint='#90dfcf',gold='#ffcd73',pale='#eff6fb',rose='#e694b9',pink='#95315f';
    const add=(tag,props,child)=>parts.push(e(tag,props,child));
    const rect=(x,y,width,height,fill,stroke='none',rx=0)=>add('rect',{x,y,width,height,fill,stroke,rx,strokeWidth:2.5});
    const line=(x1,y1,x2,y2,stroke=ink,strokeWidth=2,dash)=>add('line',{x1,y1,x2,y2,stroke,strokeWidth,strokeDasharray:dash});
    const dot=(cx,cy,r,fill,stroke='none')=>add('circle',{cx,cy,r,fill,stroke,strokeWidth:2});
    const text=(x,y,value,fill=ink)=>add('text',{x,y,textAnchor:'middle',fontSize:22,fontWeight:800,fill},value);
    const fraction=(x,y,n,d,color)=>{
      text(x,y-5,n,color);line(x-17,y+1,x+17,y+1,color,2.5);text(x,y+24,d,color);
    };
    const finish=(title,guide,description,actions)=>({title,guide,actions,
      visual:e('svg',{viewBox:'0 0 440 240',role:'img','aria-label':description,focusable:'false',
        strokeLinecap:'round',strokeLinejoin:'round','data-diagram':worked?(kind||'fraction'):undefined},...parts)});
    const phase=last=>worked?last:Number.isInteger(step)?Math.max(0,Math.min(last,step)):0;
    const tabs=(current,labels)=>labels.map((label,i)=>({label,step:i,selected:i===current}));
    const move=(current,last,label)=>[
      {label:'ひとつ もどす',step:Math.max(0,current-1),disabled:current===0},
      {label,step:Math.min(last,current+1),disabled:current===last}
    ];

    // Distribute one counter to each tray per turn, preserving the total.
    if(lower&&q.subtype==='frac-quantity'){
      const groups=q.groupCount,each=q.groupSize;
      if(!Number.isInteger(groups)||groups<2||groups>4||!Number.isInteger(each)||each<1||each>6)return null;
      const round=phase(each),done=round===each,total=groups*each,span=408/groups;
      for(let i=0;i<total;i++){
        const row=Math.floor(i/12),cols=Math.min(12,total-row*12);
        const x=220+(i%12-(cols-1)/2)*32,y=23+row*31;
        dot(x,y,11,i<round*groups?pale:mint,i<round*groups?'#c3d4e0':teal);
      }
      for(let j=0;j<groups;j++){
        const x=16+(j+.5)*span,focus=done&&j===0;
        line(x,80,x,98,blue,3);line(x-6,92,x,98,blue,3);line(x+6,92,x,98,blue,3);
        rect(x-span/2+5,110,span-10,116,focus?'#fff0cb':'#eff9fa',focus?orange:teal,14);
        for(let i=0;i<round;i++)dot(x+(i%2-.5)*33,135+Math.floor(i/2)*33,12,focus?gold:mint,focus?orange:teal);
      }
      return finish('おなじ かずずつ わけよう',done?'いろの ちがう はこを 見よう。ひとつの はこに いくつ 入ったかな？':
        'うえの まるを、どの はこにも ひとつずつ 入れてみよう。',
        worked?total+'こを '+groups+'つに わけたよ。いろの ちがう はこに '+each+'こ。':
          'まるを '+groups+'この はこに わけるところ。のこりは '+(total-round*groups)+'こ。',move(round,each,'ひとつずつ 入れる'));
    }

    // All tapes use the same origin and scale. Thin lines show subdivisions.
    const left=80,width=340,height=52;
    const tape=(y,units,colorAt,original=units)=>{
      const w=width/units;
      for(let i=0;i<units;i++)rect(left+i*w,y,w,height,colorAt(i));
      for(let i=1;i<units;i++){
        const major=i*original%units===0;
        line(left+i*w,y,left+i*w,y+height,major?ink:'#51758e',major?2.5:1.6,major?undefined:'4 4');
      }
      rect(left,y,width,height,'none',ink);
    };
    const align=(n,den)=>{
      const x=left+width*n/den;
      line(x,97,x,151,pink,2.5,'5 6');dot(x,97,4,pink);dot(x,151,4,pink);
    };
    if(lower){
      const units=q.fd,count=q.fn,start=q.firstColored??0;
      if(![units,count,start].every(Number.isInteger)||units<2||units>12||count<1||start<0||start+count>units)return null;
      const whole=q.grade===2&&q.difficulty===5,last=whole?units:count,filled=phase(last);
      text(250,30,'もとの かみ',pink);
      tape(45,units,i=>i>=start&&i<start+count?rose:pale);
      text(250,136,worked?(whole?'1/'+units+' が '+units+'こで 1':'1/'+units+' が '+count+'こ') :
        whole?'もとの 大きさに もどそう':'いろの ぶんを ならべよう',teal);
      tape(151,units,i=>i<filled?mint:pale);
      if(filled&&!worked)dot(left+(filled-.5)*width/units,177,6,teal);
      return finish('かみを ならべよう',whole?(filled===last?'もとの 大きさに もどったね。なんまい ならべたか かぞえよう。':'いろの ついた ひとつ分を ならべて、下の わくを いっぱいに しよう。'):
        filled===last?'上と 下で いろの ついた 大きさは おなじだね。ぜんぶの ますと くらべよう。':
        '上の かみの いろが ついた ぶんだけ、下にも ならべてみよう。',
        (worked?'上の かみを '+units+'とうぶん。':'')+'上の かみと おなじ 大きさの ますを、下に '+filled+'こ ならべたよ。',move(filled,last,'ひとつ ならべる'));
    }

    const values=q.diagram.values;
    if(!Array.isArray(values)||values.length>5||!values.every(n=>Number.isInteger(n)&&n>=1&&n<=24))return null;
    const [a,b,c,d,unit]=values;
    if(!b||a>=b)return null;
    if(kind==='equivalent'){
      if(b>8)return null;
      const current=phase(2),factor=current+1;
      text(250,31,'もとのテープ',teal);
      fraction(41,71,a,b,teal);
      tape(45,b,i=>i<a?mint:pale);
      text(41,185,'？',orange);
      tape(151,b*factor,i=>i<a*factor?gold:pale,b);
      align(a,b);
      text(250,232,current?'点線が新しい区切り':'上下は同じ長さ',orange);
      return finish('長さを変えずに分け直そう',current?
        '下のテープで、全体のますと色のついたますを数えよう。分ける前の何倍になったかな？':
        '下のテープのひとますを、さらに同じ大きさに分けてみよう。',
        '上は'+b+'等分。'+(current?'下はひとますを'+factor+'つに分けたテープ。':'下も同じ分け方。')+'色の終わりは同じ位置。',
        tabs(current,['もとの線','2つずつ','3つずつ']));
    }
    if(!d||c>=d)return null;

    if(kind==='product'){
      if(b>10||d>10)return null;
      const current=phase(3),x=83,y=59,w=325/b,h=(worked?139:159)/d;
      text(x+a*w/2,28,'横 '+a+'/'+b,teal);
      line(x,42,x+a*w,42,teal,4);
      line(x,36,x,48,teal,3);line(x+a*w,36,x+a*w,48,teal,3);
      if(current>=2){
        fraction(34,y+c*h/2,c,d,orange);
        line(65,y,65,y+c*h,orange,4);
        line(59,y,71,y,orange,3);line(59,y+c*h,71,y+c*h,orange,3);
      }
      const rows=current?d:1,dy=h*d/rows;
      for(let row=0;row<rows;row++)for(let col=0;col<b;col++){
        const horizontal=col<a,vertical=current>=2&&row<c,both=horizontal&&vertical;
        const fill=both?gold:current===3?pale:horizontal?mint:vertical?'#ffead1':pale;
        rect(x+col*w,y+row*dy,w,dy,fill,ink);
        if(current===3&&both)dot(x+(col+.5)*w,y+(row+.5)*dy,Math.min(6,dy*.22),orange);
      }
      if(current>=2)rect(x,y,a*w,c*h,'none',orange);
      const guides=['横を'+b+'等分したうちの'+a+'列に色がついているよ。次は、たてにも分けよう。',
        'たてを'+d+'等分したよ。色のついた部分の上から'+c+'段を取ってみよう。',
        '横とたての色が重なるところが、もとの色のついた部分に'+c+'/'+d+'をかけた大きさだよ。',
        '点のあるますは全体の何ます分かな？ 分子と分母を同じ数でわれるかも考えよう。'];
      const result=worked?'重なりは '+this.workedFractionLabel(a*c,b*d,true):'';
      if(worked)text(244,228,result,orange);
      return finish('分数をかけるときの広さ',guides[current],
        '横に'+b+'列。'+(current?'たてに'+d+'段。':'')+(current>=2?'左の'+a+'列と上の'+c+'段の重なりを囲んだ図。':'左の'+a+'列に色。')+result,
        tabs(current,['横に分ける','段を作る','重ねる','重なりだけ']));
    }

    // Compare the dividend to repeated copies of one divisor on a common scale.
    if(kind==='quotient'){
      let u=b,v=d;
      while(v){const r=u%v;u=v;v=r;}
      const scale=b*d/u,length=a*scale/b,group=c*scale/d,copies=Math.ceil(length/group);
      if(scale>24||copies*group>scale||copies>8)return null;
      const current=phase(copies),w=width/scale;
      text(250,31,'わられる数',teal);
      fraction(41,71,a,b,teal);
      tape(45,current?scale:b,i=>i<(current?length:a)?mint:pale,b);
      fraction(41,177,c,d,orange);
      tape(151,current?scale:d,i=>i<(current?current*group:c)?gold:pale,d);
      if(current){
        for(let i=0;i<current;i++){
          rect(left+i*group*w+1,152,group*w-2,height-2,'none',orange,5);
          line(left+i*group*w,112,left+(i+1)*group*w,112,orange,3);
          dot(left+i*group*w,112,4,orange);
        }
        dot(left+current*group*w,112,4,orange);
        if(current*group>length)for(let i=length;i<current*group;i++)
          line(left+(i+.2)*w,193,left+(i+.8)*w,161,orange,3);
        align(length,scale);
      }
      const result=worked?group+'ますで 1つ分 → '+this.workedFractionLabel(length,group,true):'';
      text(250,231,result||(current?'ひとわくが、わる数の大きさ':'わる数'),orange);
      const guide=current===0?'下の色の長さをひとまとまりと考えよう。上下の目もりをそろえてみよう。':
        current<copies?'下のひとまとまりをもう一つならべよう。上の色の終わりにとどくかな？':
        length%group?'最後のわくでは、ななめ線の手前までが入るよ。ひとわくの何分のいくつかな？':'ぴったり重なったね。下のわくがいくつ入ったかな？';
      return finish('わる数がいくつ入るかな',guide,
        '上は'+a+'/'+b+'。下は'+c+'/'+d+'を'+(current||1)+'つならべた図。'+(current*group>length?'最後のわくのはみ出した部分にななめ線。':'')+result,
        move(current,copies,current?'ひとわく足す':'目もりをそろえる'));
    }

    if(!unit||unit%b||unit%d)return null;
    const plus=kind==='sum',start=a*unit/b,amount=c*unit/d;
    if(plus?start+amount>unit:start<amount)return null;
    const split=b!==unit||d!==unit,first=split?1:0,last=first+amount,current=phase(last);
    const moved=Math.max(0,current-first),ready=current>=first;
    text(250,31,moved?(plus?'合わせた長さ':'ななめ線の分をひく'):'はじめの長さ',teal);
    if(!moved)fraction(41,71,a,b,teal);
    else text(41,79,'？',teal);
    tape(45,ready?unit:b,i=>{
      if(!ready)return i<a?mint:pale;
      if(plus)return i<start?mint:i<start+moved?gold:pale;
      return i<start-moved?mint:i<start?'#ffead1':pale;
    },b);
    if(!plus)for(let i=start-moved;i<start;i++)
      line(left+(i+.2)*width/unit,87,left+(i+.8)*width/unit,55,orange,3);
    text(41,131,plus?'＋':'−');
    fraction(41,177,c,d,orange);
    tape(151,ready?unit:d,i=>i<(ready?amount:c)?(i<moved?'#ffead1':gold):pale,d);
    for(let i=0;i<moved;i++)dot(left+(i+.5)*width/unit,177,5,orange);
    if(moved){
      const x=left+(plus?start+moved-.5:start-moved+.5)*width/unit;
      line(left+(moved-.5)*width/unit,148,x,103,orange,2.5,'5 6');
      dot(x,103,4,orange);
    }
    text(250,231,moved?'点はもう使ったます':plus?'たす長さ':'ひく長さ',orange);
    const guide=!ready?'分母がちがうね。上下を同じ大きさのますに分け直してみよう。':
      !moved?(split?'どちらも'+unit+'等分になったよ。':'ひとますの大きさは同じだね。')+(plus?'下の色を上につなげよう。':'下の色の分だけ上から取ろう。'):
      moved<amount?'下のこい色のますがなくなるまで続けよう。':
      plus?'上の2色を合わせて数えよう。全体をいくつに分けたかな？':'上のななめ線がない色のますを数えよう。全体をいくつに分けたかな？';
    return finish(plus?'分数をつなげよう':'分数をひいてみよう',guide,
      '上は'+a+'/'+b+'から始め、下は'+c+'/'+d+'。'+(ready?'上下を'+unit+'等分。':'')+(moved?'下の'+moved+'ますを使ったところ。':''),
      move(current,last,!ready?'分母をそろえる':plus?'1ますたす':'1ますひく'));
  }
""";
}
