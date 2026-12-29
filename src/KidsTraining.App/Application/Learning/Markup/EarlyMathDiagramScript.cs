namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // A generated question keeps its subtype (and thus its review skill).
    // visual carries the givens, while diagram is reserved for authored banks.
    private const string EarlyMathDiagramScript = """
  earlyMathDiagram(q,worked){
    const v=q.visual,{put,line,box,label,draw,ink,blue,teal,orange}=this.diagramCanvas(q.subtype);
    const unknown=unit=>worked?q.answer:'？'+unit;

    switch(q.subtype){
      case 'story-join':case 'story-shortage':{
        const {a,b,unit}=v,join=q.subtype==='story-join',n=join?a+b:a,first=join?a:b;
        const result=(worked?q.answer:'？')+unit;
        if(n<=20){
          // Groups of five give first graders a place to resume counting.
          const row=Math.min(10,n),left=180-(row-1)*16;
          for(let i=0;i<n;i++){
            const x=left+i%10*32,y=25+Math.floor(i/10)*32;
            put('circle',{cx:x,cy:y,r:12,fill:i<first?blue:join||worked?'#ffda87':'#fff',stroke:i<first?blue:orange,strokeWidth:2});
          }
          if(n>5)line(left+144,6,left+144,n>10?74:44,ink,1.5);
          const y=n>10?102:70;
          label(180,y,join?'あわせて '+result:'あと '+result,teal,19);
          return draw(y+10,q.prompt+(worked?' '+result:''));
        }
        const x=16+328*first/n;
        label(180,23,'ぜんぶ '+(join?result:a+unit),ink,18);
        box(16,34,x-16,28,'#bce5ff',blue);
        box(x,34,344-x,28,'#ffe4ac',orange);
        line((x+16)/2,62,84,79,blue);
        line((x+344)/2,62,262,79,orange);
        label(84,101,first+unit,blue,18);
        label(262,101,join?b+unit:'あと '+result,orange,18);
        return draw(111,q.prompt+(worked?' '+result:''));
      }
      case 'story-compare':case 'story-inverse-compare':{
        const {base,diff,more,names,unit}=v,second=base+(more?diff:-diff);
        const ratio=244/Math.max(base,second),split=101+ratio*Math.min(base,second);
        for(const i of [0,1]){
          const y=29+60*i,color=i?teal:blue;
          label(49,y+18,names[i],color,16);
          box(101,y,(i?second:base)*ratio,23,i?'#a9e6d8':'#bce5ff',color);
          label(160,y-7,(i?(worked?q.answer:'？'):base)+unit,color,18);
        }
        const y=more?89:29;
        box(split,y,345-split,23,'#ffdd93',orange);
        line((split+345)/2,y+(more?0:23),295,70,orange);
        label(284,76,'さ '+diff+unit,orange,17);
        return draw(122,q.prompt+(worked?' '+q.answer+unit:''));
      }
      case 'story-two-changes':case 'story-reverse-changes':{
        const {start,end,off,on,unit}=v,find=worked?q.answer:'？';
        const mid=worked?(start?start-off:end-on):'？';
        for(const [x,value] of [[42,start||find],[180,mid],[318,end||find]]){
          box(x-38,36,76,40,'#e3f9f3',teal,6);
          label(x,62,value+unit,teal,18);
        }
        for(const [x,text] of [[111,'−'+off+unit],[249,'＋'+on+unit]]){
          line(x-26,55,x+25,55,ink,3);
          for(const h of [47,63])line(x+25,55,x+15,h,ink,3);
          label(x,26,text,orange,17);
        }
        label(42,102,'はじめ',ink,17);label(318,102,'いま',ink,17);
        return draw(112,q.prompt+(worked?' '+q.answer+unit:''));
      }
      case 'story-change-money':{
        const {a,b,total}=v;
        label(180,23,total+'円',ink,19);
        let x=15;
        for(const [n,to,fill,color,text] of [[a,58,'#bce5ff',blue,a],[b,180,'#a9e6d8',teal,b],
          [total-a-b,302,'#ffe4ac',orange,worked?q.answer:'？']]){
          const width=n/total*330;
          box(x,34,width,26,fill,color);
          line(x+width/2,60,to,81,color);
          label(to,104,text+'円',color,19);
          x+=width;
        }
        return draw(114,q.prompt+(worked?' '+q.answer+'円':''));
      }
      case 'story-in-line':{
        const {front,back,ordinal}=v;
        if(![front,back].every(n=>Number.isInteger(n)&&n>0&&n<=18))return null;
        const before=ordinal?front-1:front,total=front+back+(ordinal?-1:1),step=328/total;
        const x=i=>16+(i+.5)*step,mid=x(before);
        for(let i=0;i<total;i++)put('circle',{cx:x(i),cy:64,r:Math.min(9,step*.39),fill:i===before?orange:i<before?blue:teal});
        const a=ordinal?mid:x(before-1),b=ordinal?mid:x(before+1);
        line(x(0),42,a,42,blue,3);line(a,42,a,54,blue,3);
        line(x(total-1),87,b,87,teal,3);line(b,87,b,75,teal,3);
        label(105,27,ordinal?'まえから '+front+'ばんめ':'まえに '+front+'にん',blue,17);
        label(245,111,ordinal?'うしろから '+back+'ばんめ':'うしろに '+back+'にん',teal,17);
        label(180,138,worked?'ぜんぶで '+q.answer+'にん':'オレンジの まるが わたし',orange,17);
        return draw(147,q.prompt+' オレンジの まるが わたし。');
      }
      case 'ruler-span':{
        const {start,end}=v;
        if(!Number.isInteger(start)||!Number.isInteger(end)||start<0||end<=start||end>14)return null;
        const last=Math.max(10,end+1),step=332/last,x=cm=>14+cm*step;
        const left=x(start),right=x(end);
        box(2,66,356,62,'#fff2c9','#967643',6);
        // Combine the millimetre ticks in one path. Each fifth tick is longer.
        let ticks='';
        for(let i=1;i<last*10;i++)if(i%10)ticks+='M'+x(i/10)+' 67v'+(i%5?9:17);
        put('path',{d:ticks,stroke:'#806843',strokeWidth:1});
        for(let i=0;i<=last;i++){
          const active=i===start||i===end;
          line(x(i),66,x(i),94,active?orange:ink,active?3:2);
          if(active)put('circle',{cx:x(i),cy:110,r:13,fill:orange});
          label(x(i),116,i,active?'white':ink,17);
        }
        this.measureLabel(label,(left+right)/2,25,unknown('cm'),teal,17);
        box(left,31,right-left,26,teal,teal);
        if(worked){
          for(let i=start;i<end;i++){
            if(i>start)line(x(i),31,x(i),57,'white');
            label(x(i+.5),50,i-start+1,'white',17);
          }
        }
        for(const cx of [left,right]){
          line(cx,27,cx,66,orange,3);
          put('circle',{cx,cy:66,r:4,fill:orange});
        }
        return draw(132,'ものさしの '+start+'cmから '+end+'cmまでの みどりの せん。'+
          (worked?'1cmずつ '+(end-start)+'つで '+q.answer+'。':''));
      }
      case 'length-compare-mm':{
        const {cm,mm}=v,step=234/((cm+1)*10),end=342-(10-mm)*step;
        this.measureLabel(label,52,32,(cm+1)+'cm',orange);
        this.measureLabel(label,52,72,cm+'cm'+mm+'mm',blue,16);
        line(108,25,342,25,'#cb4728',12);
        line(108,65,end,65,blue,12);
        line(108,13,108,78);
        line(end,58,end,94,blue);
        line(342,18,342,94,orange);
        line(end,91,342,91,teal,5);
        line((end+342)/2,91,278,113,teal);
        this.measureLabel(label,227,121,unknown('mm'),teal);
        return draw(132,'ひだりを そろえた あかい ひも '+(cm+1)+'cmと あおい ひも '+cm+'cm'+mm+'mm。さは '+unknown('mm'));
      }
      case 'length-to-meter':case 'length-story':case 'distance-left':case 'mass-net':case 'mass-room':{
        const {whole,first,second,fraction}=v;
        if(typeof first!=='string'||!(fraction>0&&fraction<1))return null;
        const split=16+328*fraction,total=whole||unknown(''),rest=second||unknown(v.unit||'');
        this.measureLabel(label,180,27,total,whole?ink:teal,18);
        put('path',{d:'M16 46 V35 H344 V46',stroke:ink,strokeWidth:2,fill:'none'});
        box(16,52,split-16,26,'#ffdb98');
        box(split,52,344-split,26,'#aae8dc');
        line((16+split)/2,78,90,99,orange);
        line((344+split)/2,78,270,99,teal);
        this.measureLabel(label,90,130,first,orange,first.length>10?17:19);
        this.measureLabel(label,270,130,rest,teal);
        return draw(140,'ぜんぶで '+total+'。ひだりが '+first+'、みぎが '+rest+'。');
      }
      case 'distance-return':{
        for(const dir of [1,-1]){
          const x=180+dir*103,y=dir===1?51:85;
          line(77,y,283,y,teal,4);
          for(const dy of [-9,9])line(x,y,x-dir*13,y+dy,teal,4);
          label(180,dir===1?26:122,v.distance,teal);
        }
        label(36,74,'いえ',ink,18);label(321,74,'こうえん',ink,16);
        return draw(134,'いきも かえりも '+v.distance+'。');
      }
      case 'times-of':{
        const {size,count,findLength}=v;
        if(!Number.isInteger(count)||count<2||count>5)return null;
        const width=232/count,total=findLength?unknown('cm'):size*count+'cm',times=findLength?count+'ばい':unknown('ばい');
        label(51,35,size+'cm',blue);
        box(110,12,width,32,'#c6e6fc',blue);
        label(51,87,total,teal);
        box(110,64,232,32,'#aae8dc',teal);
        if(findLength||worked)for(let i=1;i<count;i++)line(110+width*i,64,110+width*i,96,teal);
        label(226,124,times,teal);
        return draw(135,size+'cmの テープの '+times+'が '+total+'。');
      }
      case 'capacity-fill':{
        const {full,inside}=v;
        if(!Number.isInteger(full)||full<1||full>3||!(inside>0&&inside<full*10))return null;
        const step=126/(full*10),surface=145-inside*step;
        box(97,19,128,126,'#fff7e5');
        box(97,surface,128,145-surface,'#8bd5f5',blue);
        for(let i=1;i<full*10;i++)line(98,145-i*step,i%10?108:125,145-i*step,ink,i%10?1:3);
        label(46,25,full+'L');
        line(76,19,97,19);
        line(225,(19+surface)/2,258,41,orange);
        label(302,24,'あと',orange,18);
        label(302,57,unknown('dL'),orange);
        line(225,(surface+145)/2,258,114,blue);
        label(302,97,'いま',blue,18);
        label(302,130,inside+'dL',blue);
        return draw(155,'いっぱいで '+full+'L。みずが '+inside+'dL。あと '+unknown('dL'));
      }
      case 'dl-cups':{
        const {cups}=v;
        if(!Number.isInteger(cups)||cups<11||cups>29)return null;
        const rows=Math.ceil(cups/10);
        for(let i=0;i<cups;i++){
          const x=12+(i%10)*28,y=8+Math.floor(i/10)*38;
          put('path',{d:'M'+x+' '+y+'h21l-2 26h-17z',fill:'#8bd5f5',stroke:blue,strokeWidth:2});
          if(worked&&i%10===9)label(323,y+20,'1L',teal);
        }
        if(worked)label(323,(rows-1)*38+28,cups%10+'dL',blue,18);
        label(180,rows*38+24,'1dL × '+cups+(worked?' ＝ '+q.answer:''),ink);
        return draw(rows*38+34,'1dLの ますが '+cups+'こ。'+(worked?'あわせて '+q.answer:''));
      }
      case 'left-right':{
        const {things,from}=v,target=this.leftRightTarget(v),names=things.map(id=>this.leftRightNames()[id]);
        const {stamp}=this.readingArt(),center=i=>36+72*i,top=worked?66:0;
        if(worked){
          // Both ends are named, so one answered question shows both words.
          label(42,24,'ひだり',blue,20);
          label(326,24,'みぎ',teal,20);
          put('path',{d:'M170 17H84m9 -8l-9 8 9 8',fill:'none',stroke:blue,strokeWidth:4});
          put('path',{d:'M190 17H292m-9 -8l9 8 -9 8',fill:'none',stroke:teal,strokeWidth:4});
          if(from>=0){
            const a=center(from),b=center(target),d=Math.sign(b-a);
            put('path',{d:'M'+a+' 60q'+(b-a)/2+' -26 '+(b-a)+' 0m'+-10*d+' -9l'+10*d+' 9 '+-13*d+' 2',fill:'none',stroke:orange,strokeWidth:3});
          }
          box(center(target)-34,top,68,92,'#fff2c9',orange,10);
        }
        things.forEach((id,i)=>{
          put('g',null,stamp(id,center(i),top+34,58));
          label(center(i),top+84,names[i],ink,18);
        });
        return draw(top+94,'ひだりから じゅんに '+names.join('、')+'。'+(worked?'こたえは '+q.answer+'。':''));
      }
      case 'number-line':case 'number-line-big':{
        const {start,step}=v,values=[start,start+step,worked?q.answer:'□',start+step*3];
        line(6,50,353,50);
        put('path',{d:'M343 43 L356 50 L343 57Z',fill:ink});
        for(let i=0;i<4;i++){
          const x=36+96*i;
          line(x,38,x,62,i===2?orange:ink,3);
          if(i===2)box(x-34,68,68,32,'#fff2c9',orange,5);
          label(x,92,values[i],i===2?orange:ink,22);
          if(i===3)continue;
          put('path',{d:'M'+(x+4)+' 36q44 -26 88 0',stroke:teal,strokeWidth:2,fill:'none'});
          if(worked)label(x+48,18,'+'+step,teal,18);
        }
        return draw(106,'おなじ はばの めもり。ひだりから '+values.join('、'));
      }
      default:return null;
    }
  }
""";
}
