namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildMeasureQuestionScript()
    {
        return """
  // 3本を くらべる。ときどき ぜんぶ同じにして「どれも おなじ」も 正解になるようにし、
  // 2たくの あてずっぽう（せいかい率50%）を なくす。
  measureCompare(){
    const [kind,word]=[['length','ながい'],['volume','たくさん はいる'],['area','ひろい']][this.rand(0,2)];
    const names=['あか','あお','きいろ'],same=this.rand(1,5)===1;
    const vals=same?Array(3).fill(this.rand(3,9)):this.shuffle([3,4,5,6,7,8,9]).slice(0,3);
    const win=same?'どれも おなじ':names[vals.indexOf(Math.max(...vals))];
    const amount=n=>kind!=='volume'?'ます '+n+'こぶん':
      'コップ '+n+(n===3?'ばいぶん':n===6||n===8?'ぱいぶん':'はいぶん');
    return {topic:'measure',mode:'choices',isMeasure:true,mkind:kind,m1:vals[0],m2:vals[1],m3:vals[2],
      prompt:'いちばん '+word+'のは どれ？',answer:win,choices:this.shuffle([...names,'どれも おなじ']),
      explanation:names.map((nm,i)=>nm+'は '+amount(vals[i])).join('、')+'。'+(same?'どれも おなじだね。':win+'が いちばん '+word+'。')};
  }
  pickMeasure(p){
    const g=this.effectiveGrade(p),stage=this.topicStage(p,'measure');
    if(g===1){
      const q=this.measureCompare(),kind=q.mkind;
      q.subtype='compare-'+kind;
      const names=['あか','あお','きいろ'],counts=[q.m1,q.m2,q.m3];
      const [least,middle,most]=[0,1,2].sort((i,j)=>counts[i]-counts[j]);
      const form=stage===1||q.m1===q.m2?0:this.rand(0,stage===2?1:stage===3?2:3);
      if(form===1){
        const word={length:'みじかい',volume:'はいる かさが すくない',area:'せまい'}[kind];
        q.prompt='いちばん '+word+'のは どれ？';
        q.answer=names[least];
        q.explanation='いろごとに ますを かぞえよう。'+q.answer+'は '+counts[least]+'ますで、いちばん すくないね。';
      }else if(form===2){
        const word={length:'ながい',volume:'たくさん はいる',area:'ひろい'}[kind];
        q.prompt='2ばんめに '+word+'のは どれ？';
        q.answer=names[middle];
        q.explanation='ますの おおい じゅんに '+[most,middle,least].map(i=>names[i]+'が '+counts[i]+'ます').join('、')+'。まんなかは '+q.answer+'だね。';
      }else if(form===3){
        const gap=counts[most]-counts[least];
        q.subtype='compare-gap';
        q.prompt=names[least]+'を '+names[most]+'と おなじに するには、あと なんます いる？';
        q.answer=gap+'ます';
        q.choices=this.pick4(q.answer,[gap+1,gap+2,Math.max(0,gap-1),counts[most]].map(v=>v+'ます'));
        q.explanation='ひだりを そろえて、はみだした ますを かぞえよう。'+counts[most]+' − '+counts[least]+' = '+gap+'。';
      }
      if(kind==='volume')q.prompt='1ますは コップ 1ぱいぶん。'+q.prompt;
      return q;
    }
    const mc=(pr,ans,pool,ex)=>({topic:'measure',mode:'choices',prompt:pr,answer:ans,choices:this.pick4(ans,pool),explanation:ex});
    const amount=(subtype,prompt,n,unit,why,visual)=>({
      ...mc(prompt,n+unit,(subtype==='ruler-span'?[n+1,n-1,n-2]:[n+1,n-1,n+10,n+100]).map(v=>v+unit),why),subtype,visual
    });
    const Q=[];
    if(g===2){
      Q.push(()=>{
        const start=stage===1?0:this.rand(1,5),end=start+this.rand(3,stage===2?10-start:9);
        return amount('ruler-span','ものさしの '+start+'cmから '+end+'cmまで、長さは 何cm？',end-start,'cm',
          start===0?'0から はじまるよ。おわりの めもりを よむと '+end+'cm。':
            'めもりの あいだ 1つが 1cmだよ。おわりの '+end+'cmから はじめの '+start+'cmを ひくと、'+end+' − '+start+' = '+(end-start)+'cm。',{start,end});
      });
      if(stage>=3)Q.push(()=>{
        const cm=this.rand(2,8)*10;
        return amount('length-to-meter','テープを '+cm+'cm つかいました。1mの テープの のこりは 何cm？',100-cm,'cm',
          '1mを 100cmに なおそう。100 − '+cm+' = '+(100-cm)+'。',{whole:'1m',first:cm+'cm',fraction:cm/100,unit:'cm'});
      });
      if(stage>=3)Q.push(()=>{
        const full=this.rand(1,3),inside=this.rand(2,9);
        return amount('capacity-fill',full+'L はいる はこに 水が '+inside+'dL。いっぱいに するには あと 何dL？',full*10-inside,'dL',
          full+'Lは '+full*10+'dL。もう 入って いる 水の ぶんを ひくよ。'+full*10+' − '+inside+' = '+(full*10-inside)+'。',{full,inside});
      });
      if(stage>=4)Q.push(()=>{
        const a=this.rand(2,8),b=this.rand(1,9);
        return amount('length-compare-mm','あかい ひもは '+(a+1)+'cm、あおい ひもは '+a+'cm'+b+'mm。あかい ひもは 何mm 長い？',10-b,'mm',
          a+'cmずつ そろえると、のこりは 1cmと '+b+'mm。10 − '+b+' = '+(10-b)+'。',{cm:a,mm:b});
      });
    }
    if(g===3){
      if(stage>=2)Q.push(()=>{
        const bag=this.rand(1,4)*100,total=1000+this.rand(1,8)*100;
        return amount('mass-net','かごと みかんで '+total+'g。かごだけで '+bag+'g。みかんだけでは 何g？',total-bag,'g',
          'あわせた おもさから、かごの おもさを ひこう。'+total+' − '+bag+' = '+(total-bag)+'。',
          {whole:total+'g',first:'かご '+bag+'g',fraction:bag/total,unit:'g'});
      });
      if(stage>=2)Q.push(()=>{
        const distance=this.rand(2,9)*100;
        return amount('distance-left','学校まで 1km。'+distance+'m あるくと、あと 何m？',1000-distance,'m',
          '1kmは 1000m。あるいた きょりを ひくよ。1000 − '+distance+' = '+(1000-distance)+'。',
          {whole:'1km',first:distance+'m',fraction:distance/1000,unit:'m'});
      });
      if(stage>=3)Q.push(()=>{
        const a=this.rand(1,3),b=this.rand(1,8)*100;
        return amount('distance-return','家から 公園まで '+a+'km'+b+'m。同じ 道を 行って もどると 何m？',(a*1000+b)*2,'m',
          '行きは '+(a*1000+b)+'m。かえりも 同じ 長さだから、'+(a*1000+b)+' + '+(a*1000+b)+' = '+((a*1000+b)*2)+'。',
          {distance:a+'km'+b+'m'});
      });
      if(stage>=4)Q.push(()=>{
        const cap=this.rand(2,5),a=this.rand(1,7)*100,b=this.rand(2,8)*100;
        return amount('mass-room',cap+'kgまで はいる はこに '+a+'gと '+b+'gの 本を 入れたよ。あと 何g 入る？',cap*1000-a-b,'g',
          '本は '+a+' + '+b+' = '+(a+b)+'g。'+cap+'kgは '+cap*1000+'gだから、'+cap*1000+' − '+(a+b)+' = '+(cap*1000-a-b)+'。',
          {whole:cap+'kg',first:a+'g ＋ '+b+'g',fraction:(a+b)/(1000*cap),unit:'g'});
      });
    }
    Q.push(()=>mc('1cm は 何mm？','10mm',['1mm','100mm','5mm'],'1cm = 10mm。'));
    Q.push(()=>mc('1L は 何dL？','10dL',['100dL','1dL','5dL'],'1L = 10dL。'));
    Q.push(()=>{
      const its=[['えんぴつの ながさ','cm',['mm','m','L']],['プールの たての ながさ','m',['cm','mm','dL']],
        ['ありの おおきさ','mm',['cm','m','L']],['ぎゅうにゅうパックの かさ','L',['cm','m','mm']]];
      const [thing,unit,others]=its[this.rand(0,its.length-1)];
      return mc(thing+' に あう たんいは？',unit,others,thing+' は '+unit+' が ぴったり。');
    });
    if(g===2&&stage===1)return this.practiceVariant(p,Q);
    Q.push(()=>{const k=this.rand(2,9);return mc(k+'cm は 何mm？',(k*10)+'mm',[k+'mm',(k*100)+'mm',(k*10+5)+'mm'],'1cm = 10mm。'+k+'cm = '+(k*10)+'mm。');});
    Q.push(()=>{const k=this.rand(2,9);return mc((k*10)+'mm は 何cm？',k+'cm',[(k*10)+'cm',(k+1)+'cm',(k*100)+'cm'],'10mm = 1cm。'+(k*10)+'mm = '+k+'cm。');});
    Q.push(()=>{const k=this.rand(1,9);return mc(k+'m は 何cm？',(k*100)+'cm',[(k*10)+'cm',(k*1000)+'cm',(k*100+10)+'cm'],'1m = 100cm。'+k+'m = '+(k*100)+'cm。');});
    Q.push(()=>{const k=this.rand(2,9);return mc(k+'L は 何dL？',(k*10)+'dL',[k+'dL',(k*100)+'dL',(k*10+5)+'dL'],'1L = 10dL。'+k+'L = '+(k*10)+'dL。'); });
    if(g===2&&stage===2)return this.practiceVariant(p,Q);
    Q.push(()=>mc('1L は 何mL？','1000mL',['100mL','10mL','500mL'],'1L = 1000mL。'));
    Q.push(()=>mc('1dL は 何mL？','100mL',['10mL','1000mL','50mL'],'1dL = 100mL。'));
    if(stage>=3){
    Q.push(()=>{const x=this.rand(1,6)*10,y=this.rand(1,Math.min(6,Math.floor((90-x)/10)))*10;return mc(x+'cm + '+y+'cm は？',(x+y)+'cm',[(x+y-10)+'cm',(x+y+10)+'cm',(x+y)+'mm'],x+'cm + '+y+'cm = '+(x+y)+'cm。');});
    Q.push(()=>{const a2=this.rand(2,4),b2=this.rand(1,5);return mc(a2+'L'+b2+'dL は 何dL？',(a2*10+b2)+'dL',[(a2+b2)+'dL',(a2*10)+'dL',(a2*100+b2)+'dL'],a2+'L = '+(a2*10)+'dL。あわせて '+(a2*10+b2)+'dL。');});
    Q.push(()=>{const c=this.rand(2,8),d=this.rand(1,9);return mc(c+'cm'+d+'mm は 何mm？',(c*10+d)+'mm',[(c+d)+'mm',(c*10)+'mm',(c*100+d)+'mm'],c+'cm = '+(c*10)+'mm。あわせて '+(c*10+d)+'mm。');});
    }
    if(stage>=5){
    Q.push(()=>{const m=this.rand(2,8),cm=this.rand(1,9)*10,total=m*100+cm;return mc(m+'m'+cm+'cm は 何cm？',total+'cm',[(m*10+cm)+'cm',(total+10)+'cm',(total-10)+'cm'],m+'m = '+(m*100)+'cm。あわせて '+total+'cm。');});
    Q.push(()=>{const l=this.rand(2,8),dl=this.rand(1,9),total=l*10+dl;return mc(l+'L'+dl+'dL は 何dL？',total+'dL',[(l+dl)+'dL',(l*100+dl)+'dL',(total-1)+'dL'],l+'L = '+(l*10)+'dL。あわせて '+total+'dL。');});
    }
    if(g===2&&stage>=3){const cmmm=t=>t%10===0?(t/10)+'cm':Math.floor(t/10)+'cm'+(t%10)+'mm';
    // No.9-10: mm を cm・mm に かえて よむ（46mm = 4cm6mm）。
    Q.push(()=>{const c=this.rand(1,9),d=this.rand(1,9),t=c*10+d,q=mc(t+'mm は 何cm何mm？',c+'cm'+d+'mm',[(c+1)+'cm'+d+'mm',c+'cm',t+'cm'],'10mm で 1cm。'+t+'mm = '+c+'cm'+d+'mm。');q.subtype='mm-cmmm';return q;});
    // No.10: cm・mm の たしざん・ひきざん。
    // First combine cm and mm separately. Trade 10 mm for 1 cm from stage 4.
    Q.push(()=>{
      const t1=this.rand(11,59),t2=stage===3?this.rand(1,4)*10+this.rand(0,9-t1%10):this.rand(11,Math.min(59,99-t1));
      const t=t1+t2,q=mc(cmmm(t1)+' + '+cmmm(t2)+' は？',cmmm(t),[cmmm(t+10),cmmm(t+20),cmmm(t+1)],
        cmmm(t1)+' と '+cmmm(t2)+' を あわせて '+cmmm(t)+'。');
      return {...q,subtype:'cmmm-add'};
    });
    Q.push(()=>{
      const t1=this.rand(22,99),t2=stage===3?this.rand(1,Math.floor(t1/10)-1)*10+this.rand(0,t1%10):this.rand(11,t1-11);
      const t=t1-t2,q=mc(cmmm(t1)+' - '+cmmm(t2)+' は？',cmmm(t),[cmmm(t+10),cmmm(t+20),cmmm(t+1)],
        'mm に なおして ひくと '+t+'mm = '+cmmm(t)+'。');
      return {...q,subtype:'cmmm-sub'};
    });
    // 長さの ぶんしょうもんだい: テープを つなぐ・切りとる（12cm と 8cm5mm）。
    Q.push(()=>{
      const t1=this.rand(6,15)*10,t2=this.rand(2,t1/10-2)*10+this.rand(1,9),join=stage===3||Math.random()<.5,t=join?t1+t2:t1-t2;
      const q=mc(join?'長さ '+cmmm(t1)+' の テープと '+cmmm(t2)+' の テープを つなぐと、ぜんぶで 何cm何mm？':
        '長さ '+cmmm(t1)+' の テープから '+cmmm(t2)+' 切りとると、のこりは 何cm何mm？',
        cmmm(t),[cmmm(t+10),cmmm(t>20?t-10:t+20),cmmm(join?t1-t2:t1+t2)],
        'mm に なおすと '+t1+'mm '+(join?'+':'−')+' '+t2+'mm = '+t+'mm = '+cmmm(t)+'。');
      q.subtype='length-story';
      q.visual=join?{first:cmmm(t1),second:cmmm(t2),fraction:t1/t}:{whole:cmmm(t1),first:cmmm(t2),fraction:t2/t1};
      return q;
    });
    }
    if(g===2&&stage>=5){
    // No.30: dL を L・dL に かえる（15dL = 1L5dL）。
    Q.push(()=>{const l=this.rand(1,8),d=this.rand(1,9),t=l*10+d,q=mc(t+'dL は 何L何dL？',l+'L'+d+'dL',[(l+1)+'L'+d+'dL',l+'L',t+'L'],'10dL で 1L。'+t+'dL = '+l+'L'+d+'dL。');q.subtype='dl-ldl';return q;});
    // No.31: L・dL の たしざん・ひきざん。
    Q.push(()=>{const a=this.rand(2,9),b=this.rand(11-a,9),t=a+b,q=mc(a+'dL + '+b+'dL は？','1L'+(t-10)+'dL',[ldl(t+1),ldl(t+10),ldl(t-1)],'10dL で 1L。'+t+'dL = 1L'+(t-10)+'dL。');q.subtype='dl-add';return q;});
    Q.push(()=>{
      const d=this.rand(1,9),left=10-d;
      // Counting one extra dL, converting dL as tens of mL, and adding instead of subtracting.
      return {...mc('1L - '+d+'dL は？',left+'dL',[(left+1)+'dL',left*10+'mL','1L'+d+'dL'],
        '1L = 10dL。10−'+d+'='+left+'dL。1dLは 100mLだから、'+left+'dLは '+left*100+'mLだよ。'),subtype:'dl-sub'};
    });
    // No.31: L・dL の まじった たしざん・ひきざん（4L2dL + 1L3dL、2L5dL + 5dL = 3L、9L5dL - 7L2dL、1L3dL - 3dL = 1L、5L6dL - 1L）。
    const ldl=t=>t<10?t+'dL':t%10===0?(t/10)+'L':Math.floor(t/10)+'L'+(t%10)+'dL';
    Q.push(()=>{const aL=this.rand(1,7),aD=this.rand(1,9),bL=Math.random()<.5?this.rand(1,7-aL):0,bD=Math.random()<.4?10-aD:this.rand(1,9),a=aL*10+aD,b=bL*10+bD,t=a+b,q=mc(ldl(a)+' + '+ldl(b)+' は？',ldl(t),[ldl(t+10),ldl(t>=21?t-10:t+20),ldl(t+1),ldl(t-1),bL?ldl(aL*10+aD+bD):ldl(t+2)],'dL に なおすと '+a+'dL + '+b+'dL = '+t+'dL = '+ldl(t)+'。');q.subtype='ldl-mixed';return q;});
    Q.push(()=>{const aL=this.rand(2,9),aD=this.rand(1,9),a=aL*10+aD,form=this.rand(0,2);let b;
      if(form===0){const bD=this.rand(0,9),maxL=bD>aD?aL-2:aL-1,bL=maxL>=1?this.rand(1,maxL):0;b=bL*10+bD;}
      else if(form===1)b=aD;
      else b=this.rand(1,aL-1)*10;
      const t=a-b,q=mc(ldl(a)+' - '+ldl(b)+' は？',ldl(t),[ldl(t+10),ldl(t>=21?t-10:t+20),ldl(t+1),ldl(t-1),ldl(t+2)],'dL に なおして ひくと '+a+'dL - '+b+'dL = '+t+'dL = '+ldl(t)+'。');q.subtype='ldl-mixed';return q;});
    // No.30: mL と L・dL の かえ算（2L = 2000mL、3dL = 300mL、1500mL = 1L5dL）。
    Q.push(()=>{const k=this.rand(2,9),q=mc(k+'L は 何mL？',(k*1000)+'mL',[(k*100)+'mL',(k*10)+'mL',(k*1000+100)+'mL'],'1L = 1000mL。'+k+'L = '+(k*1000)+'mL。');q.subtype='l-ml';return q;});
    Q.push(()=>{const k=this.rand(2,9),q=mc(k+'dL は 何mL？',(k*100)+'mL',[(k*10)+'mL',(k*1000)+'mL',(k*100+10)+'mL'],'1dL = 100mL。'+k+'dL = '+(k*100)+'mL。');q.subtype='dl-ml';return q;});
    Q.push(()=>{const l=this.rand(1,8),d=this.rand(1,9),t=l*10+d,q=mc((t*100)+'mL は 何L何dL？',l+'L'+d+'dL',[ldl(t+10),ldl(t+1),ldl(t-1)],'100mL で 1dL、10dL で 1L。'+(t*100)+'mL = '+l+'L'+d+'dL。');q.subtype='ml-ldl';return q;});
    // 1dLますで はかった かさ（13かい → 1L3dL）。
    Q.push(()=>{let n=this.rand(11,29);if(n%10===0)n++;const q=mc('1dLますで '+n+'かい はかった 水の かさは 何L何dL？',ldl(n),[ldl(n+10),n+'L',ldl(n+1)],'1dLますで '+n+'かい 分は '+n+'dL。10dL で 1L だから '+ldl(n)+'。');q.subtype='dl-cups';q.visual={cups:n};return q;});
    // cm を m・cm に かえる（135cm = 1m35cm、300cm = 3m）。
    const mcm=t=>t%100===0?(t/100)+'m':(t>=100?Math.floor(t/100)+'m':'')+(t%100)+'cm',mcmPool=t=>[t+100,t+10,t>=200?t-100:t+200,t>20?t-10:t+20].map(mcm);
    Q.push(()=>{const m=this.rand(1,5),cm=Math.random()<.25?0:this.rand(1,99),t=m*100+cm,q=mc(t+'cm は 何m'+(cm?'何cm':'')+'？',mcm(t),mcmPool(t),'100cm で 1m。'+t+'cm = '+mcm(t)+'。');q.subtype='cm-mcm';return q;});
    // m・cm の たし算・ひき算（1m70cm + 40cm = 2m10cm、2m50cm - 80cm = 1m70cm）。
    Q.push(()=>{const a=this.rand(1,3)*100+this.rand(1,9)*10,b=this.rand(1,9)*10,t=a+b,q=mc(mcm(a)+' + '+mcm(b)+' は？',mcm(t),mcmPool(t),'cm に なおすと '+a+'cm + '+b+'cm = '+t+'cm = '+mcm(t)+'。');q.subtype='mcm-add';return q;});
    Q.push(()=>{const a=this.rand(1,4)*100+this.rand(0,9)*10,b=this.rand(1,9)*10,t=a-b,q=mc(mcm(a)+' - '+mcm(b)+' は？',mcm(t),mcmPool(t),'cm に なおして ひくと '+a+'cm - '+b+'cm = '+t+'cm = '+mcm(t)+'。');q.subtype='mcm-sub';return q;});
    }
    if(g>=3){
    Q.push(()=>mc('1km は 何m？','1000m',['100m','10m','10000m'],'1km = 1000m。'));
    Q.push(()=>{const k=this.rand(2,9);return mc(k+'km は 何m？',(k*1000)+'m',[(k*100)+'m',(k*10)+'m',(k*10000)+'m'],'1km = 1000m。'+k+'km = '+(k*1000)+'m。');});
    Q.push(()=>mc('1kg は 何g？','1000g',['100g','10g','10000g'],'1kg = 1000g。'));
    Q.push(()=>{const k=this.rand(2,9);return mc(k+'kg は 何g？',(k*1000)+'g',[(k*100)+'g',(k*10)+'g',k+'g'],'1kg = 1000g。'+k+'kg = '+(k*1000)+'g。');});
    if(stage>=2){
      Q.push(()=>{const k=this.rand(1,9);return mc('1kg'+(k*100)+'g は 何g？',(1000+k*100)+'g',[(100+k*100)+'g',(k*100)+'g',(1000+k*10)+'g'],'1kg = 1000g。あわせて '+(1000+k*100)+'g。');});
      Q.push(()=>{const x=this.rand(2,7)*100,y=1000-x;return mc(x+'g + '+y+'g は 何kg？','1kg',['2kg','10kg','100g'],x+'g + '+y+'g = 1000g = 1kg。');});
    }
    }
    return this.practiceVariant(p,Q);}
""";
    }
}
