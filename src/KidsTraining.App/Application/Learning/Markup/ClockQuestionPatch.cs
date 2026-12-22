namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildPickClockScript()
    {
        return """
// 1・3・4・6・8・10 で おわる 分は「ぷん」、それ以外は「ふん」と よむ。
  minuteWord(m){return [0,1,3,4,6,8].indexOf(m%10)>=0?'ぷん':'ふん';}
  minuteText(m){return m+this.minuteWord(m);}
  // Compare typed clock readings and AI replies with the kana on the buttons.
  clockReadingText(text){
    return String(text).normalize('NFKC').replace(/\s/g,'')
      .replace(/(\d{1,2}):(\d{2})(?!\d)/g,'$1時$2分')
      .replace(/(\d+)(?:時|じ)(?:半|はん)/g,'$1時30分')
      .replace(/(\d+)(?:時|じ)/g,(_,h)=>Number(h)+'じ')
      .replace(/(\d+)(?:分|[ふぷ]ん)/g,(_,m)=>this.minuteText(Number(m)))
      .replace(/じ0ぷん/g,'じ');
  }
  clockExplain(h,m,ask,a){
    if(ask==='hour')return 'ながい はりが 12 に あるね。みじかい はりは '+h+' を さすから、'+a+' ちょうど。';
    const fives=Math.floor(m/5),extra=m%5;
    const count=Array.from({length:fives},(_,i)=>(i+1)*5).join('、');
    const hour=ask==='minute'?'':'みじかい はりは '+h+' と '+(h%12+1)+' の あいだ。まだ '+h+'じ だよ。';
    const reading=extra?'12 から '+fives+' までで '+this.minuteText(fives*5)+'。あと '+extra+'めもりで '+fives*5+'＋'+extra+'＝'+this.minuteText(m)+'。':
      '12 から ながい はりまで、5ふんずつ かぞえると '+count+'。';
    return hour+reading+'だから '+a+'。';
  }
  pickTimeUnits(g,p){const eh=this.rand(1,10),em=[5,10,15,20][this.rand(0,3)],ed=[10,20,30][this.rand(0,2)];const elapsed=[eh+'時'+em+'分 の '+ed+'分後は？',eh+'時'+(em+ed)+'分',[eh+'時'+em+'分',(eh+1)+'時'+em+'分',eh+'時'+(em+ed-5)+'分'],em+'分に '+ed+'分を たすと '+(em+ed)+'分。'];
    // No.7-8: なん分まえ・経過時間・午前と午後。
    const bh=this.rand(1,10),bm=[25,30,40,50][this.rand(0,3)],bd=[10,15,20][this.rand(0,2)];
    const before=[bh+'時'+bm+'分 の '+bd+'分前は？',bh+'時'+(bm-bd)+'分',[bh+'時'+bm+'分',(bh+1)+'時'+(bm-bd)+'分',bh+'時'+(bm-bd+5)+'分'],'まえに もどるから、'+bm+'−'+bd+'='+(bm-bd)+'分。だから '+bh+'時'+(bm-bd)+'分。','minutes-before'];
    const h1=this.rand(8,10),h2=this.rand(1,8),hours=h2+12-h1;
    const hoursElapsed=['午前'+h1+'時 から 午後'+h2+'時 まで 何時間？',hours+'時間',[(hours-1)+'時間',(hours+1)+'時間',(hours+2)+'時間'],'おひるの 12時まで '+(12-h1)+'時間。そこから 午後'+h2+'時まで '+h2+'時間。'+(12-h1)+'＋'+h2+'＝'+hours+'時間。','elapsed-hours',{start:h1,end:h2}];
    const mh=this.rand(1,10),mm=[5,10,15,20][this.rand(0,3)],md=[10,20,30][this.rand(0,2)];
    const minsElapsed=[mh+'時'+mm+'分 から '+mh+'時'+(mm+md)+'分 まで 何分？',md+'分',[(md+5)+'分',(md-5)+'分',(md+10)+'分'],(mm+md)+'−'+mm+'='+md+'分。','elapsed-minutes',{hour:mh,start:mm,end:mm+md}];
    // 時こくと 時間: ちょうどの 時こくを またぐ 時間（9時40分 から 10時20分 まで 何分？）。
    const xh=this.rand(1,10),xm=[30,35,40,45,50][this.rand(0,4)],xd=this.rand(Math.ceil((65-xm)/5),9)*5,xe=xm+xd-60;
    const crossHour=[xh+'時'+xm+'分 から '+(xh+1)+'時'+xe+'分 まで 何分？',xd+'分',[(xd+10)+'分',(xd-5)+'分',xe+'分',(60-xm)+'分'],(xh+1)+'時までが '+(60-xm)+'分、そこから '+xe+'分。'+(60-xm)+'+'+xe+'='+xd+'分。','elapsed-cross-hour',{hour:xh,start:xm,end:xe}];
    // 1時間 = 60分 を つかった かえ方（1時間20分 = 80分、90分 = 1時間30分）。
    const vh=this.rand(1,2),vm=[10,15,20,30,40,45,50][this.rand(0,6)],vt=vh*60+vm,vn=vm>=50?vm-10:vm+10;
    const convert=Math.random()<.5?[vh+'時間'+vm+'分 は 何分？',vt+'分',[(vh*100+vm)+'分',(vt+10)+'分',(vt-10)+'分'],'1時間 = 60分。'+vh+'時間 = '+(vh*60)+'分。'+(vh*60)+'+'+vm+'='+vt+'分。','hour-minute-convert']:[vt+'分 は 何時間何分？',vh+'時間'+vm+'分',[(vh+1)+'時間'+vm+'分',vh+'時間'+vn+'分',(vh+1)+'時間'+vn+'分'],'60分 = 1時間。'+vt+'分 = '+(vh*60)+'分 + '+vm+'分 = '+vh+'時間'+vm+'分。','hour-minute-convert'];
    // 1時間 あと・まえの 時こく（3時20分の 1時間あと → 4時20分）。
    const sh=this.rand(2,10),sm=[10,15,20,25,35,40,45][this.rand(0,6)],later=Math.random()<.5,st=later?sh+1:sh-1;
    const hourShift=[sh+'時'+sm+'分 の 1時間'+(later?'あと':'まえ')+'の 時こくは？',st+'時'+sm+'分',[(later?sh-1:sh+1)+'時'+sm+'分',sh+'時'+(sm+10)+'分',st+'時'+(sm+10)+'分'],'1時間'+(later?'あと':'まえ')+'は 「時」だけが 1 '+(later?'ふえる':'へる')+'。'+st+'時'+sm+'分。','hour-shift'];
    const minutes=this.rand(1,3),seconds=this.rand(1,5)*10,total=minutes*60+seconds;
    const toSeconds=[minutes+'分'+seconds+'秒 は 何秒？',total+'秒',[minutes*100+seconds,total-10,total+10].map(n=>n+'秒'),
      '1分は 60秒。'+minutes+'分は '+60*minutes+'秒。'+minutes*60+'＋'+seconds+'＝'+total+'秒。','minute-second-convert'];
    const L=g>=3?[
    ['1分 は 何秒？','60秒',['30秒','100秒','10秒'],'1分 = 60秒。'],
    ['2分 は 何秒？','120秒',['60秒','100秒','200秒'],'1分=60秒 だから 2分=120秒。'],
    ['1時間 は 何分？','60分',['30分','100分','10分'],'1時間 = 60分。'],
    ['1日 は 何時間？','24時間',['12時間','20時間','10時間'],'1日 = 24時間。'],
    elapsed,before,crossHour,convert,toSeconds
  ]:[
    ['1時間 は 何分？','60分',['30分','100分','10分'],'1時間 = 60分。'],
    ['1日 は 何時間？','24時間',['12時間','20時間','10時間'],'1日 = 24時間。'],
    ['ごぜん は 何時間？','12時間',['10時間','24時間','6時間'],'ごぜんは 12時間、ごごも 12時間。'],
    elapsed,
    ...(g>=2?[before,hoursElapsed,minsElapsed,crossHour,convert,hourShift]:[])
  ];
  const matches=this.practiceCandidates(p,L,row=>({topic:'clock',prompt:row[0],subtype:row[4],interval:row[5]}));
  if(p?._practiceFocus&&!matches.length)return null;
  const eligible=matches.length?matches:L,it=eligible[this.rand(0,eligible.length-1)];
  const visual=it===elapsed?{h:eh,m:em,delta:ed}:it===before?{h:bh,m:bm,delta:-bd}:
    it===hourShift?{h:sh,m:sm,delta:later?60:-60}:it===convert?{total:vt,unit:'分'}:
    it===toSeconds?{total,unit:'秒'}:undefined;
  return{topic:'clock',mode:'choices',subtype:it[4],interval:it[5],visual,prompt:it[0],answer:it[1],choices:this.pick4(it[1],it[2]),explanation:it[3]};}
  pickWeekday(stage){const days=['月曜日','火曜日','水曜日','木曜日','金曜日','土曜日','日曜日'],short=['月','火','水','木','金','土','日'],base=this.rand(0,6),direction=stage===2&&Math.random()<.5?-1:1,steps=stage<=2?1:(stage<=4?this.rand(2,3):[4,5,6,8,9,10][this.rand(0,5)]),answerIndex=(base+direction*steps%7+7)%7,answer=days[answerIndex],pool=days.filter(x=>x!==answer);let prompt,explanation;if(stage<=1){prompt=days[base]+' の つぎの ようびは？';explanation=days[base]+' の つぎは '+answer+'。';}else if(stage===2&&direction<0){prompt=days[base]+' の まえの ようびは？';explanation=days[base]+' の まえは '+answer+'。';}else{prompt=days[base]+' の '+steps+'日'+(direction<0?'まえ':'あと')+'は 何曜日？';explanation=days[base]+' から '+steps+'日 すすもう。'+Array.from({length:steps+1},(_,i)=>short[(base+i)%7]).join('→')+'。だから '+answer+'。';}return{topic:'clock',mode:'choices',subtype:'weekday',prompt:prompt,answer:answer,choices:this.pick4(answer,pool),explanation:explanation};}
  pickClock(p){
    const g=this.effectiveGrade(p),stage=this.topicStage(p,'clock');
    const timeChance=stage>=5?.7:stage===4?.35:g>=3&&stage===3?.2:0;
    if(p._practiceFocus){
      if(this.practiceCode({topic:'clock',subtype:'weekday'})===p._practiceFocus)return this.pickWeekday(stage);
      if(g>=2&&timeChance){
        const focused=this.pickTimeUnits(g,p);
        if(focused)return focused;
      }
    }
    if(Math.random()<(stage>=3?.3:.2))return this.pickWeekday(stage);
    if(g>=2&&timeChance&&Math.random()<timeChance)return this.pickTimeUnits(g);
    const kinds=stage<=1?(g===1?['hour']:['hour','half']):stage===2?['hour','half','half']:
      stage===3?['hour','half','minute']:g===1?['half','minute']:['both','minute','ticks'];
    const k=kinds[this.rand(0,kinds.length-1)],h=this.rand(1,12);
    const mins=this.clockMinutes(k);
    const m=k==='hour'?0:k==='half'?30:k==='ticks'?this.rand(1,11)*5+this.rand(1,4):mins[this.rand(0,mins.length-1)];
    return this.clockReadingQuestion(h,m,k==='hour'||k==='minute'?k:'both');
  }
  clockMinutes(kind){return kind==='minute'?[5,10,15,20,25,35,40,45,50,55]:[10,15,20,40,45,50];}
  clockReadingAnswer(h,m,ask){
    return (ask==='minute'?'':h+'じ')+(ask==='hour'?'':this.minuteText(m));
  }
  clockReadingQuestion(h,m,ask){
    const hourStr=x=>((x-1+12)%12+1)+'じ';
    const prompt=ask==='hour'?'なんじ？':ask==='minute'?'なんぷん？':'なんじ なんぷん？';
    const a=this.clockReadingAnswer(h,m,ask);
    let pool;
    if(ask==='hour')pool=[hourStr(h+1),hourStr(h-1),hourStr(h+2),hourStr(h+3)];
    else if(ask==='minute')pool=[5,10,15,20,25,30,35,40,45,50,55].filter(x=>x!==m).map(x=>this.minuteText(x));
    else if(m===30)pool=[hourStr(h+1)+'30ぷん',h+'じ',hourStr(h-1)+'30ぷん',hourStr(h+2)+'30ぷん'];
    else if(m%5){
      pool=[m-1,m===59?m-2:m+1,m-5].map(x=>h+'じ'+this.minuteText(x));
      pool.push(hourStr(h+1)+this.minuteText(m));
    }
    else pool=[hourStr(h+1)+this.minuteText(m),h+'じ'+this.minuteText(m===15?45:15),hourStr(h-1)+this.minuteText(m),h+'じ'];
    return {topic:'clock',mode:'choices',isClock:true,h,m,ask,prompt,answer:a,choices:this.pick4(a,pool),explanation:this.clockExplain(h,m,ask,a)};
  }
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
  pickKazu(p){
    const g=this.effectiveGrade(p),stage=this.topicStage(p,'kazu');
    // A distractor is a number the child has to read, too.
    const limit=(g===1?[10,10,20,120,120]:g===2?[999,999,1000,9999,10000]:
      [99999,99999,99999,99999,100000000])[stage-1];
    const choices=(n,pool)=>this.pick4(String(n),
      [...pool,n-1,n+1,n-2,n+2,n-3,n+3].filter(v=>v>=0&&v<=limit).map(String));
    const mc=(prompt,n,pool,explanation)=>({topic:'kazu',mode:'choices',prompt,answer:String(n),choices:choices(n,pool),explanation});
    const cmp=(min,max)=>{
      // Select four distinct numbers without retrying near a boundary.
      const values=[];
      for(let i=0;i<4;i++){
        let value=this.rand(min,max-i);
        for(const used of values)if(value>=used)value++;
        values.push(value);
        values.sort((a,b)=>a-b);
      }
      const ans=values[3],shown=this.shuffle(values);
      return {topic:'kazu',mode:'choices',prompt:'いちばん 大きい かずは？ '+shown.join('・'),answer:String(ans),
        choices:shown.map(String),explanation:'くらべると '+ans+' が いちばん 大きい。'};
    };
    const count=(n,pr)=>({...mc(pr||'まるは いくつ？',n,[n+1,n-1,n+2],'1つずつ かぞえると '+n+'こ。'),isCount:true,count:n});
    if(g<=1){const buckets=[
    [()=>count(this.rand(1,10)),()=>{const n=this.rand(4,8),pos=this.rand(1,n),dir=Math.random()<0.5?'ひだり':'みぎ';const pool=[pos-1,pos+1,n-pos+1,pos+2,pos-2,n,1].filter(v=>v>=1&&v<=n&&v!==pos).map(v=>v+'ばんめ');return{topic:'kazu',mode:'choices',isOrder:true,oc:n,op:pos,od:dir,prompt:'オレンジの ますは '+dir+'から なんばんめ？',answer:pos+'ばんめ',choices:this.pick4(pos+'ばんめ',pool),explanation:dir+'から かぞえて '+pos+'ばんめ。'};},()=>{const start=this.rand(0,5),answer=start+2;return{...mc(start+'、'+(start+1)+'、□、'+(start+3)+'　□は？',answer,[answer-1,answer+1,answer+2],'1ずつ ふえる ならび。□は '+answer+'。'),subtype:'number-sequence'};}],
    [()=>{const total=this.rand(3,10),a=this.rand(1,total-1),b=total-a;return mc(total+'は '+a+'と いくつ？',b,[a,total,b+1,Math.max(0,b-1),total+1],a+'と '+b+'で '+total+'。');},()=>{const a=this.rand(1,8),b=this.rand(1,10-a);return count(a+b,a+'こと '+b+'こを あわせると？');},()=>{const a=this.rand(1,8),b=this.rand(1,10-a),total=a+b;return{...mc(a+'と '+b+'で いくつ？',total,[Math.abs(a-b),total+1,Math.max(0,total-1)],a+'と '+b+'を あわせて '+total+'。'),subtype:'number-compose'};}],
    [()=>{const n=this.rand(11,20);return mc(n+' の 1つ まえは？',n-1,[n+1,n-2,n+10],n+' の 1つ まえは '+(n-1)+'。');},()=>cmp(1,limit),()=>{const step=Math.random()<.5?1:2,start=this.rand(10,20-3*step),answer=start+step*2;return{...mc(start+'、'+(start+step)+'、□、'+(start+step*3)+'　□は？',answer,[answer-step,answer+step,answer+1,answer-1,answer+2*step],step+'ずつ ふえる ならび。□は '+answer+'。'),subtype:'number-sequence'};}],
    [()=>{const t=this.rand(1,9),o=this.rand(0,9),n=t*10+o;return mc('10が '+t+'こ と 1が '+o+'こで？',n,[n+10,n-1,t+o],'10が '+t+'こで '+(t*10)+'。あわせて '+n+'。');},()=>{const n=this.rand(21,119);return mc(n+' の つぎの 数は？',n+1,[n-1,n+10,n+100],n+' の つぎは '+(n+1)+'。');}],
    [()=>{const n=this.rand(2,12)*10;return mc('10を '+(n/10)+'こ あつめた 数は？',n,[n/10,n+1,n-10],'10が '+(n/10)+'こで '+n+'。');},()=>cmp(21,limit)]
  ];return this.pickStage(stage,buckets,0);}if(g===2){const kj=n=>{const k='一二三四五六七八九',part=(d,u)=>d?(d>1?k[d-1]:'')+u:'',th=Math.floor(n/1000),h=Math.floor(n%1000/100),t=Math.floor(n%100/10),o=n%10;return part(th,'千')+part(h,'百')+part(t,'十')+(o?k[o-1]:'');};
    // 0の くらいを ふくむ 四けたの 数（3052、7008）。
    const fourDigit=()=>{const z=()=>Math.random()<.35?0:this.rand(1,9);return this.rand(1,9)*1000+z()*100+z()*10+z();};const buckets=[
    [()=>{const h=this.rand(1,9),t=this.rand(0,9),o=this.rand(0,9),n=h*100+t*10+o;return mc('100が '+h+'こ、10が '+t+'こ、1が '+o+'こで？',n,[n+100,n+10,h+t+o],'くらいを あわせると '+n+'。');},
    // No.26: 漢字の 数を 数字に おきかえる。
    ()=>{const h=this.rand(1,9),t=this.rand(0,9),o=this.rand(0,9),n=h*100+t*10+o,w=kj(n),q=mc('「'+w+'」を すうじで かくと？',n,[n+100,Math.max(1,n-100),h*10+t],'百・十・一の くらいを あわせると '+n+'。');q.subtype='kanji-num';q.readingTarget=w;return q;}],
    [()=>{const n=this.rand(101,998);return mc(n+' の つぎの 数は？',n+1,[n-1,n+10,n+100],n+' の つぎは '+(n+1)+'。');},()=>cmp(100,limit),
    // No.27: 数直線に そった ならび（10・100 きざみ）。
    ()=>{const step=Math.random()<.5?10:100,start=Math.random()<.5?this.rand(2,6)*step:this.rand(11,60)*10,miss=start+step*2,q=mc('数直線の ならび '+start+'、'+(start+step)+'、□、'+(start+step*3)+'　□は？',miss,[miss+step,miss-step,miss+1],step+'ずつ ふえる ならび。□は '+miss+'。');q.subtype='number-line';q.visual={start,step};return q;}],
    [()=>{const t=this.rand(11,99);return mc('10を '+t+'こ あつめた 数は？',t*10,[t*100,t+10,t*10+10],'10が '+t+'こで '+(t*10)+'。');},
    // No.26: 1000の でき方（100を 10こ、999の つぎ、900+100）。
    ()=>{const q=mc('100を 10こ あつめた 数は？',1000,[100,10000,110],'100が 10こで 1000。');q.subtype='make-1000';return q;},
    ()=>{const q=mc('999 の つぎの 数は？',1000,[998,1099,909],'999 の つぎは 1000。');q.subtype='make-1000';return q;},
    ()=>{const h=this.rand(1,9)*100,q=mc(h+' と '+(1000-h)+' で？',1000,[1000-h-100,1000-h+100,h],'1000 に あと '+(1000-h)+'。あわせて 1000。');q.subtype='make-1000';return q;}],
    [()=>{const th=this.rand(1,9),h=this.rand(0,9),n=th*1000+h*100;return mc('1000が '+th+'こ と 100が '+h+'こで？',n,[n+1000,n+100,th*100+h],'あわせて '+n+'。');},
    // 1000より 大きい 数: 千・百・十・一の くらいを あわせる（0の くらいは 0を かく）。
    ()=>{const n=fourDigit(),d=String(n).split('').map(Number),q=mc('1000が '+d[0]+'こ、100が '+d[1]+'こ、10が '+d[2]+'こ、1が '+d[3]+'こで？',n,[n+1000,n+100,n+10,Number(String(n).replace(/0/g,''))],'千・百・十・一の くらいに '+d.join('・')+' を ならべて '+n+'。0の くらいには 0を かく。');q.subtype='place-4digit';return q;},
    // くらいの 数字を よむ（4618の 百の くらいは 6）。
    ()=>{const n=fourDigit(),d=String(n).split('').map(Number),names=['千','百','十','一'],i=this.rand(0,3),q=mc(n+' の '+names[i]+'の くらいの 数字は？',d[i],d.filter(v=>v!==d[i]).concat([1,9,2,8].map(k=>(d[i]+k)%10)),n+' は 千の くらいが '+d[0]+'、百の くらいが '+d[1]+'、十の くらいが '+d[2]+'、一の くらいが '+d[3]+'。');q.subtype='digit-place';return q;},
    // 漢字で かいた 四けたの 数（三千五十二 → 3052）。
    ()=>{const n=fourDigit(),w=kj(n),q=mc('「'+w+'」を すうじで かくと？',n,[n+1000,n+10,Number(String(n).replace(/0/g,'')),n*10>9999?n-1000:n*10],'千・百・十・一の くらいを あわせると '+n+'。ない くらいには 0を かく。');q.subtype='kanji-num-4';q.readingTarget=w;return q;},
    // 100を いくつ あつめた 数（100を 23こ → 2300、3600は 100を 36こ）。
    ()=>{const k=this.rand(11,99),q=Math.random()<.5?mc('100を '+k+'こ あつめた 数は？',k*100,[k*10,k*1000,k*100+100],'100が 10こで 1000。100が '+k+'こで '+(k*100)+'。'):mc((k*100)+' は 100を 何こ あつめた 数？',k,[k*10,Math.floor(k/10),k+1],'100が 10こで 1000。'+(k*100)+' は 100が '+k+'こ。');q.subtype='hundreds-count';return q;}],
    [()=>{const n=this.rand(1001,9998);return mc(n+' の つぎの 数は？',n+1,[n-1,n+10,n+100],n+' の つぎは '+(n+1)+'。');},
    // 10000の でき方（1000を 10こ、10000より 1 小さい 数、あと いくつで 10000、100を 何こ）。
    ()=>{const forms=[()=>mc('1000を 10こ あつめた 数は？',10000,[1000,100000,1010],'1000が 10こで 10000。'),()=>mc('10000より 1 小さい 数は？',9999,[9000,10001,999],'10000の 1つ まえの 数は 9999。'),()=>{const h=[this.rand(1,9)*1000,9000+this.rand(1,9)*100,9900+this.rand(1,9)*10][this.rand(0,2)],ans=10000-h,unit=ans>=1000?1000:ans>=100?100:10;return mc(h+' と あと いくつで 10000？',ans,[ans+unit,ans+2*unit,ans>unit?ans-unit:ans*10],h+' に '+ans+' を たすと 10000。');},()=>mc('10000は 100を 何こ あつめた 数？',100,[10,1000,1100],'100が 10こで 1000、1000が 10こで 10000。だから 100が 100こ。')],q=forms[this.rand(0,forms.length-1)]();q.subtype='make-10000';return q;},
    // 数直線（100・1000 きざみの 四けたの 数）。
    ()=>{const step=Math.random()<.5?100:1000,start=step===100?this.rand(10,95)*100:this.rand(1,6)*1000,miss=start+step*2,q=mc('数直線の ならび '+start+'、'+(start+step)+'、□、'+(start+step*3)+'　□は？',miss,[miss+step,miss-step,miss+10],step+'ずつ ふえる ならび。□は '+miss+'。');q.subtype='number-line-big';q.visual={start,step};return q;},
    // 四けたの 数の 大小（千の くらいが 同じ 数を くらべる）。
    ()=>{const t=this.rand(1,9),q=cmp(t*1000,t*1000+999);
      return {...q,subtype:'compare-4digit',explanation:'千の くらいは みんな '+t+'。百の くらいから じゅんに くらべると '+q.answer+' が いちばん 大きい。'};}]
  ];return this.pickStage(stage,buckets,0);}const buckets=[
    [()=>{const m=this.rand(1,9),s=this.rand(0,9),n=m*10000+s*1000;return mc('一万を '+m+'こ、千を '+s+'こで？',n,[n+10000,n+1000,m*1000+s*100],'あわせて '+n+'。');}],
    [()=>{const n=this.rand(10001,99999);return mc(n+' の 1つ まえは？',n-1,[n+1,n-10,n-100],n+' の 1つ まえは '+(n-1)+'。');}],
    [()=>{const n=this.rand(2,9)*10;return mc(n+' を 10ばいすると？',n*10,[n,n*100,n+10],n+'×10='+(n*10)+'。');},()=>{const n=this.rand(2,9);return mc(n+' を 100ばいすると？',n*100,[n*10,n*1000,n+100],n+'×100='+(n*100)+'。');},()=>{const n=this.rand(2,9);return mc(n+' を 1000ばいすると？',n*1000,[n*100,n*10000,n+1000],n+'×1000='+(n*1000)+'。');},()=>{const n=this.rand(2,9)*100;return mc(n+' を 10で わると？',n/10,[n,n/100,n*10],n+'÷10='+(n/10)+'。10分の1に なる。');}],
    [()=>cmp(10000,limit)],
    [()=>mc('1000万を 10こ あつめた 数は？',100000000,[10000000,1000000,1000000000],'1000万が 10こで 1億。'),
     ()=>{const n=this.rand(2,9);return mc('1000万を '+n+'こ あつめた 数は？',n*10000000,
       [n*1000000,(n-1)*10000000,(n+1)*10000000],'1000万が '+n+'こで '+(n*1000)+'万。すうじで かくと '+(n*10000000)+'。');},
     ()=>{const n=this.rand(1,9);return mc((n*1000)+'万に あと 1000万を いくつ たすと 1億？',10-n,
       [11-n,9-n,12-n],'1億は 1000万が 10こ。いま '+n+'こ あるので、10−'+n+'＝'+(10-n)+'。');}]
  ];return this.pickStage(stage,buckets,0);}
  pickShape(p){
    const g=this.effectiveGrade(p),stage=this.topicStage(p,'shape'),Q=[];
    const sq=(prompt,answer,pool,explanation,figureKind,details={})=>{
      const rotate=g>=2&&stage>=2&&['square','rectangle','rightTriangle','triangle'].includes(figureKind)
        &&details.subtype!=='shape-cut'&&details.subtype!=='rect-perimeter';
      const turnDegrees=rotate?[0,0,-20,20,90][this.rand(0,figureKind==='square'?3:4)]:0;
      return {topic:'shape',mode:'choices',prompt,answer,choices:this.pick4(answer,pool),explanation,
        isShape:!!figureKind&&figureKind!=='join',figureKind,turnDegrees,...details};
    };
    if(g===1&&stage===1){
      Q.push(()=>sq('この かたちの なまえは？','まる',['さんかく','しかく','ほし'],'ふちを ゆびで なぞろう。かどが なくて、ぐるっと まるいね。','circle'));
      Q.push(()=>sq('この かたちの なまえは？','さんかく',['まる','しかく','ほし'],'かどが 3つ ある かたちは「さんかく」。','triangle'));
      Q.push(()=>sq('この かたちの なまえは？','しかく',['まる','さんかく','ほし'],'ながさが ちがう ところが あっても、かどが 4つ あるね。','rectangle'));
      Q.push(()=>sq('この かたちの なまえは？','しかく',['まる','さんかく','ほし'],'かどが 4つ ある かたちは「しかく」。','square'));
      Q.push(()=>sq('さんかくの かどは いくつ？','3つ',['4つ','2つ','5つ'],'かどを ひとつずつ ゆびで さそう。1、2、3。ぜんぶで 3つ。','triangle'));
    }
    if(g===1&&stage>=2){
      Q.push(()=>sq('この かたちに にて いる ものは？','ボール',['ティッシュの はこ','ジュースの かん','ほん'],'ボールは うえから みても よこから みても まるいね。','sphere'));
      Q.push(()=>sq('この かたちに にて いる ものは？','ティッシュの はこ',['ボール','ジュースの かん','ビーだま'],'はこを くるっと まわしても、しかくい めんが みえるよ。','box'));
      Q.push(()=>sq('この かたちに にて いる ものは？','ジュースの かん',['ボール','ティッシュの はこ','ほん'],'つつの かたちだね。うえと したが まるくて、よこが まがって いるよ。','cylinder'));
      Q.push(()=>sq('かんの そこを かみに うつすと、どんな かたち？','まる',['さんかく','しかく','ほし'],'かんの そこの ふちを ぐるっと なぞると、まるに なるよ。','cylinder',{subtype:'shape-trace'}));
    }
    if(g===1&&stage>=3){
      Q.push(()=>sq('この はこの そこを かみに うつすと、どんな かたち？','しかく',['まる','さんかく','ほし'],'はこの そこも たいらな めんだね。ふちを なぞると、かどが 4つ できるよ。','box',{subtype:'shape-trace'}));
      Q.push(()=>sq('この かんを よこに たおすと、どうして ころがるの？','よこが まるく まがって いる',['そこが しかくい','かどが 4つ ある','どこも たいら'],'まるく まがった ところが、つぎつぎに ゆかに つくから ころがるよ。','cylinder',{subtype:'shape-roll'}));
      Q.push(()=>sq('この ボールを よこから みると、どんな かたち？','まる',['さんかく','しかく','ほし'],'ボールは どこから みても まるいね。だから どちらにも ころがるよ。','sphere'));
      Q.push(()=>sq('この はこを つみやすいのは どうして？','うえと したが たいら',['かどが ない','どこも まるい','めんが 1つだけ'],'たいらな めん どうしが ぴったり かさなるよ。','box'));
    }
    if(g===1&&stage>=4){
      Q.push(()=>sq('おなじ さんかくを 2まい あわせて つくれる かたちは？','しかく',['まる','ボールの かたち','つつの かたち'],'ながい へん どうしを くっつけよう。そとの かどが 4つに なるよ。','join'));
      Q.push(()=>sq('はこの たいらな ところを なんという？','めん',['へん','かど','まる'],'はこの たいらな ところが「めん」。いろの こい ところを ゆびで なぞろう。','box'));
    }
    if(g>=2&&stage<=3){
      const round=g===2?'まる':'円';
      if(g===2&&stage===1){
        Q.push(()=>sq('この 形の なまえは？','三角形',['四角形','正方形',round],'まっすぐな 3本の へんで かこまれた 形は 三角形だよ。','triangle'));
        Q.push(()=>sq('この 形の なまえは？','四角形',['三角形','正方形',round],'まっすぐな 4本の へんで かこまれた 形は 四角形だよ。','quadrilateral'));
      }
      Q.push(()=>sq('この 形の なまえは？','正方形',['三角形','直角三角形',round],'4つの かどが みんな 直角で、4つの へんの 長さも みんな 同じ。だから 正方形だよ。','square'));
      Q.push(()=>sq('この 形の なまえは？','長方形',['正方形','直角三角形',round],'4つの かどが みんな 直角の 四角形は 長方形。この 図では、となりあう へんの 長さが ちがうね。','rectangle'));
      if(g>=3||stage>=2)Q.push(()=>sq('この 形の なまえは？','直角三角形',['正方形','長方形',round],'小さな しかくの しるしは 直角。直角が 1つ ある 三角形は 直角三角形だよ。','rightTriangle'));
      Q.push(()=>sq('三角形の へんの 数は？','3',['4','2','6'],'三角形を かこむ まっすぐな 線が へん。ぐるっと たどると 3本 あるよ。','triangle',{partTask:'count-sides'}));
      Q.push(()=>sq('四角形の ちょう点の 数は？','4',['3','2','6'],'へんと へんが つながる ところが ちょう点。ぐるっと かぞえると 4つ。','quadrilateral',{partTask:'count-vertices'}));
      if(g>=3||stage>=3)Q.push(()=>sq('はこの形の 面の 数は？','6',['4','8','12'],'上と下、前とうしろ、右と左。2つずつ あるから 2＋2＋2＝6つ。','box'));
    }
    if((g===2&&stage>=3)||(g>=3&&stage>=2)){
      Q.push(()=>sq('はこの形の ちょう点の 数は？','8',['6','4','12'],'手前に 4つ、おくに 4つ。4＋4＝8つ。','vertices'));
      Q.push(()=>sq('はこの形の へんの 数は？','12',['6','8','10'],'たて、よこ、高さの むきに 4本ずつ。4＋4＋4＝12本。','edges'));
    }
    if(g===2&&stage>=2){
      // Naming a shape and comparing its properties are separate tasks.
      Q.push(()=>sq('この 三角形を かこむ まっすぐな 線の 1つを 何と いう？','へん',['ちょう点','面','直角'],'ちょう点から つぎの ちょう点までの まっすぐな 線が へんだよ。','triangle',{subtype:'shape-parts',partTask:'name-side'}));
      Q.push(()=>sq('この 四角形で、となりあう 2つの へんが つながる 点の 名前は？','ちょう点',['へん','面','直角'],'へんと へんが つながる 点を、ちょう点と いうよ。図には 4つ あるね。','quadrilateral',{subtype:'shape-parts',partTask:'name-vertex'}));
      Q.push(()=>{
        const kind=['square','rectangle','rightTriangle','triangle'][this.rand(0,3)];
        const count=kind==='triangle'?0:kind==='rightTriangle'?1:4;
        const reason=count===0?'三角じょうぎの 直角に ぴったり あう かどが ないね。':
          count===1?'小さな しかくの しるしが ある かどだけが 直角だよ。':
          '三角じょうぎの 直角を あてると、4つの かどに ぴったり あうよ。';
        return sq('この 形の 直角は いくつ？',count?count+'つ':'なし',['なし','1つ','2つ','4つ'],reason,kind,{subtype:'shape-right-angles'});
      });
      Q.push(()=>{
        const square=Math.random()<.5,all='4つとも 同じ',pairs='長い 2つと みじかい 2つ';
        return sq('この 四角形の へんの 長さは？',square?all:pairs,[square?pairs:all,'3つだけ 同じ','4つとも ちがう'],
          square?'どの へんを かさねても ぴったり あうよ。4つとも 同じ 長さだね。':
          'むかいあう へんを くらべよう。長い へんが 2つ、みじかい へんが 2つ あるね。',
          square?'square':'rectangle',{subtype:'shape-side-lengths'});
      });
    }
    if(g===2&&stage>=3){
      Q.push(()=>{
        const forms=[
          ['3本の 直線で かこまれた 形を 何と いう？','三角形',['四角形','まる','長方形'],'3本の 直線で かこまれた 形が 三角形。','triangle'],
          ['4本の 直線で かこまれた 形を 何と いう？','四角形',['三角形','まる','直角三角形'],'4本の 直線で かこまれた 形が 四角形。','quadrilateral'],
          ['三角形の ちょう点の 数は？','3つ',['2つ','4つ','6つ'],'2つの へんが つながる ところを かぞえよう。3つ あるね。','triangle','count-vertices'],
          ['四角形の へんの 数は？','4本',['2本','3本','6本'],'ちょう点から つぎの ちょう点までが 1つの へん。1しゅう すると 4本だよ。','quadrilateral','count-sides'],
          ['長方形には 直角の かどが いくつ ある？','4つ',['1つ','2つ','3つ'],'長方形は 4つの かどが みんな 直角。','rectangle'],
          ['正方形には 直角の かどが いくつ ある？','4つ',['1つ','2つ','3つ'],'正方形の 4つの かどは、どれも 紙の すみと 同じ 直角だよ。','square'],
          ['直角三角形には 直角の かどが いくつ ある？','1つ',['2つ','3つ','4つ'],'しるしの ある かどを 見よう。直角が 1つ ある 三角形だね。','rightTriangle'],
          ['正方形の 4つの へんの 長さは どう なって いる？','4つとも 同じ',['長い 2つと みじかい 2つ','みんな ちがう','3つだけ 同じ'],'正方形は 4つの へんの 長さが みんな 同じ。','square'],
          ['長方形の むかいあう へんの 長さは どう なって いる？','同じ',['ちがう','たての へんが いつも 長い','よこの へんが いつも 長い'],'むかいあう へんを ぴったり かさねられるよ。どちらの くみも 同じ 長さだね。','rectangle']
        ];
        const [prompt,answer,pool,explanation,kind,partTask]=forms[this.rand(0,forms.length-1)];
        return sq(prompt,answer,pool,explanation,kind,{subtype:'shape-define',partTask});
      });
    // 四角形を 切る: むかいあう ちょう点を むすぶ 直線で 切ると 直角三角形が 2つ。
    Q.push(()=>{const square=Math.random()<.5;return sq('この '+(square?'正方形':'長方形')+'を、むかいあう ちょう点を むすぶ 直線で 切ると、どんな 形が 2つ できる？','直角三角形',['正方形','長方形','まる'],'直角の かどが 1つずつ 三角形に のこるので、直角三角形が 2つ できる。',square?'square':'rectangle',{subtype:'shape-cut'});});
    // 長方形・正方形の まわりの 長さ。
    Q.push(()=>{const square=Math.random()<.5,a=this.rand(2,9);let b=square?a:this.rand(2,9);if(!square&&b===a)b=a===9?2:a+1;const total=2*(a+b),answer=total+'cm';return sq(square?'1つの へんが '+a+'cmの 正方形。まわりの 長さは？':'たて '+a+'cm、よこ '+b+'cmの 長方形。まわりの 長さは？',answer,(square?[a*2,a*3,total+4]:[a+b,a*2+b,total+2]).map(v=>v+'cm'),square?'正方形は 4つの へんが 同じ 長さ。'+[a,a,a,a].join('+')+'='+total+'cm。':'長方形は むかいあう へんが 同じ 長さ。'+[a,b,a,b].join('+')+'='+total+'cm。',square?'square':'rectangle',{subtype:'rect-perimeter',sides:[a,b]});});
    }
    if(g===2&&stage>=4){
    // はこの形: 同じ 形の 面・さいころの形・ひごと ねんどだまで つくる。
    Q.push(()=>{
      const forms=[
        ['たて 3cm、よこ 5cm、高さ 4cmの はこ。同じ 形で 同じ 大きさの 面は いくつずつ ある？','2つずつ',['3つずつ','4つずつ','6つずつ'],'上と下、前とうしろ、右と左。むかいあう 2つずつが 同じ 形で 同じ 大きさだよ。','box',{edgeLengths:[3,5,4]}],
        ['さいころの形の 面は、どんな 形？','正方形',['直角三角形','三角形','まる'],'さいころの形は 6つの 面が みんな 同じ 大きさの 正方形。どの 面も 4つの へんが 同じ 長さで、4つの かどが 直角。','cube'],
        ['ひごと ねんどだまで はこの形を つくる。ねんどだまは 何こ いる？','8こ',['6こ','12こ','4こ'],'ちょう点に ねんどだまを おくよ。手前に 4こ、おくに 4こで 8こ。','vertices'],
        ['ひごと ねんどだまで はこの形を つくる。ひごは 何本 いる？','12本',['8本','6本','10本'],'ひごは へんに なるよ。たて、よこ、高さに 4本ずつで 12本。','edges']
      ];
      return {...sq(...forms[this.rand(0,forms.length-1)]),subtype:'box-build'};
    });
    // はこの形の へん: 同じ 長さの へんは 4本ずつ。
    Q.push(()=>{const dims=this.shuffle([3,4,5,6,7,8]).slice(0,3),ask=dims[this.rand(0,2)];return{...sq('たて '+dims[0]+'cm、よこ '+dims[1]+'cm、高さ '+dims[2]+'cmの はこの形を ひごで つくる。'+ask+'cmの ひごは 何本 いる？','4本',['2本','3本','6本','8本'],'同じ 長さの へんは 4本ずつ ある。'+ask+'cmの ひごは 4本。','edges'),subtype:'box-edges',edgeLengths:dims,edgeLength:ask};});
    }
    if(g>=3&&stage>=2){
    if(g===3&&stage>=3)Q.push(()=>{
      const a=this.rand(2,9);
      return sq('1つの へんが '+a+'cmの 正三角形。まわりの 長さは？',3*a+'cm',[a+'cm',2*a+'cm',4*a+'cm'],
        '3つの へんが みんな '+a+'cmだね。'+a+' × 3 = '+3*a+'cm。','equilateral',{subtype:'triangle-perimeter'});
    });
    if(g===3&&stage>=4)Q.push(()=>{
      const k=this.rand(1,4),side=7*k,base=5*k,total=side*2+base;
      return sq('二等辺三角形の まわりは '+total+'cm。しるしの ある へんは 1つ '+side+'cm。下の へんは？',base+'cm',
        [side+'cm',(total-side)+'cm',2*side+'cm'],'しるしの ある 2つで '+side+' × 2 = '+2*side+'cm。のこりは '+total+' − '+2*side+' = '+base+'cm。',
        'isosceles',{subtype:'triangle-missing-side'});
    });
    const trianglePrompt='同じ しるしは 同じ 長さです。へんの 長さで 分けると、この 三角形は？';
    Q.push(()=>sq(trianglePrompt,'正三角形',['2つだけ 同じ 長さの 三角形','3つとも 長さが ちがう 三角形','正方形'],'3つの へんに 同じ しるしが あるね。3つとも 同じ 長さの 三角形は 正三角形。','equilateral'));
    Q.push(()=>sq(trianglePrompt,'二等辺三角形',['正三角形','3つとも 長さが ちがう 三角形','正方形'],'左と右の へんに 同じ しるしが あるね。下の へんは みじかいよ。2つの へんの 長さが 同じ 三角形は 二等辺三角形。','isosceles'));
    Q.push(()=>{
      const equal=Math.random()<.5;
      return sq('同じ しるしは 同じ 長さです。この 三角形の へんの 長さは 何しゅるい？',equal?'1しゅるい':'2しゅるい',
        ['1しゅるい','2しゅるい','3しゅるい','4しゅるい'],
        equal?'3つとも 同じ しるしだね。どの へんも 同じ 長さだから 1しゅるい。':
        'しるしの ある 2つは 同じ 長さ。下の へんは みじかいので、長さは 2しゅるいだよ。',
        equal?'equilateral':'isosceles',{subtype:'triangle-lengths'});
    });
    Q.push(()=>{const r=this.rand(2,9);return sq('半径 '+r+'cm の 円の 直径は？',(r*2)+'cm',[r+'cm',(r*4)+'cm',(r*2+2)+'cm',(r+2)+'cm'],'中心から 右と左に 半径を 1本ずつ。直径は 半径の 2ばい。'+r+'×2='+(r*2)+'cm。','circle',{radius:r});});
    Q.push(()=>{const d=this.rand(2,8)*2;return sq('直径 '+d+'cm の 円の 半径は？',(d/2)+'cm',[d+'cm',(d/2+1)+'cm',(d*2)+'cm'],'中心で 直径を 2つに 分けると、半分が 半径。'+d+'÷2='+(d/2)+'cm。','circle',{diameter:d});});
    Q.push(()=>sq('どこから 見ても 円に 見える 形は？','球',['円','正方形','はこの形'],'ボールを 上から 見ても、よこから 見ても 円に 見えるよ。','sphere'));
    Q.push(()=>sq('コンパスで 円を かくとき、はりを おく 点は？','中心',['半径','直径','角'],'コンパスの はりを おく 点が 円の 中心。','center'));
    Q.push(()=>sq('コンパスの ひらきは 円の 何を あらわす？','半径',['直径','中心','角'],'中心から 円までの コンパスの ひらきが 半径。','compass'));
    Q.push(()=>sq('1つの 点から まっすぐ のびる 2本の 線が つくる 形を なんと いう？','角',['円','へん','ちょう点'],'2本の 線の 間に できる 形が 角。','angle'));
    }
    if(stage>=2&&(g>=3||g===2&&stage<=3)){
      Q.push(()=>sq('紙を おり、おり目を ぴったり かさねて もう 1かい おると、できる かどを なんと いう？','直角',['へん','直線','三角形'],'おり目と おり目が 作る かどは 直角。三角じょうぎの 直角と かさなるよ。','rightAngle'));
    }
    return this.practiceVariant(p,Q);}
  pickDiv(p){const stage=this.topicStage(p,'div'),exact=(d,q0)=>{const n=d*q0;return{topic:'div',mode:'choices',op:'div',d:d,q0:q0,n:n,prompt:n+' ÷ '+d,answer:''+q0,choices:this.pick4(''+q0,[q0+1,Math.max(1,q0-1),q0+2,q0+3,d,d+1].map(String)),explanation:d+'×'+q0+'='+n+' だから '+n+'÷'+d+'='+q0+'。'};},share=()=>{const people=this.rand(2,5),each=this.rand(2,6),n=people*each;return{topic:'div',mode:'choices',op:'div',d:people,q0:each,n:n,prompt:n+'この あめを '+people+'人に おなじかずずつ わけると、1人ぶんは？',answer:''+each,choices:this.pick4(''+each,[each+1,Math.max(1,each-1),people,n].map(String)),explanation:'1人に '+each+'こずつ わけると '+each+'×'+people+'='+n+'。だから '+n+'÷'+people+'='+each+' で、1人ぶんは '+each+'こ。'};},group=()=>{const groups=this.rand(2,5),each=this.rand(2,6),n=groups*each;return{topic:'div',mode:'choices',op:'div',d:each,q0:groups,byGroup:true,n:n,prompt:n+'この あめを '+each+'こずつ ふくろに いれると、何ふくろ？',answer:''+groups,choices:this.pick4(''+groups,[groups+1,Math.max(1,groups-1),each,n].map(String)),explanation:'1ふくろ '+each+'こ。'+each+'×'+groups+'='+n+' だから、'+n+'÷'+each+'='+groups+'。'+groups+'ふくろに なるよ。'};};const buckets=[
    [share,group],
    [()=>exact([2,3,4][this.rand(0,2)],this.rand(1,5)),()=>{const people=this.rand(2,5),each=this.rand(2,6),n=people*each,split=Math.random()<.5,ans=split?'1人ぶんの こすう':'わけられる 人数';return{topic:'div',mode:'choices',prompt:(split?(n+'この あめを '+people+'人に おなじかずずつ わけます。'):(n+'この あめを 1人に '+each+'こずつ わけます。'))+'もとめるのは どれ？',answer:ans,choices:this.pick4(ans,['1人ぶんの こすう','わけられる 人数','ぜんぶの こすう','のこりの こすう'].filter(x=>x!==ans)),explanation:split?('人数で わけるから '+n+'÷'+people+'。1人ぶんの こすうが わかるよ。'):('1人ぶんの こすうで わけるから '+n+'÷'+each+'。なん人に わけられるかが わかるよ。')};}],
    [()=>exact(this.rand(2,9),this.rand(1,9)),share,group],
    [()=>{const base=this.rand(2,9),times=this.rand(2,6),total=base*times;return{topic:'div',mode:'choices',prompt:total+'は '+base+'の 何ばい？',answer:''+times,choices:this.pick4(''+times,[times+1,Math.max(1,times-1),base,total].map(String)),explanation:total+'÷'+base+'='+times+'だから '+times+'ばい。'};},()=>{const used=this.rand(2,6),people=this.rand(2,5),each=this.rand(2,6),total=used+people*each,ans=each;return{topic:'div',mode:'choices',prompt:total+'この あめから '+used+'こ つかい、のこりを '+people+'人で わけると 1人ぶんは？',answer:''+ans,choices:this.pick4(''+ans,[ans+1,Math.max(1,ans-1),people,total-used].map(String)),explanation:total+'−'+used+'='+(total-used)+'、'+(total-used)+'÷'+people+'='+ans+'。'};}],
    [()=>{const d=this.rand(2,9),q0=this.rand(3,19),r=this.rand(1,d-1),n=d*q0+r,ans=q0+' あまり '+r;return{topic:'div',mode:'choices',op:'div',d:d,q0:q0,n:n,prompt:n+' ÷ '+d,answer:ans,choices:this.pick4(ans,[q0+' あまり '+(r===1?2:r-1),(q0+1)+' あまり '+r,(q0-1)+' あまり '+r]),explanation:d+'×'+q0+'='+(d*q0)+'。'+n+'−'+(d*q0)+'='+r+' だから '+ans+'。'};},()=>{const d=this.rand(2,6),q0=this.rand(15,29);return exact(d,q0);}]
  ];return this.pickStage(stage,buckets,0);}
  pickFrac(p){const g=this.effectiveGrade(p),stage=this.topicStage(p,'frac'),unit=()=>{const d=[2,4][this.rand(0,1)];return{topic:'frac',mode:'choices',isFracViz:true,fd:d,fn:1,firstColored:this.rand(0,d-1),prompt:'いろの ついた ところは もとの 大きさの どれだけ？',answer:'1/'+d,choices:this.pick4('1/'+d,['1/'+(d===2?4:2),'1/3',d+'/1']),explanation:'同じ 大きさに '+d+'つに 分けた 1つ分は 1/'+d+'。'};},visual=()=>{const d=this.rand(3,8),k=this.rand(1,d-1);return{topic:'frac',mode:'choices',isFracViz:true,fd:d,fn:k,prompt:'いろの ついた ところは ぜんたいの どれだけ？',answer:k+'/'+d,choices:this.pick4(k+'/'+d,[(d-k)+'/'+d,k+'/'+(d+1),d+'/'+d,(k+1)+'/'+d]),explanation:'ぜんたいを '+d+'つに 分けた '+k+'つ分で '+k+'/'+d+'。'};};if(g<=2){
    // 分数: ものの 数の 1/2・1/3・1/4（12この 1/3 は 4こ）と、もとの 大きさは 何ばいか。
    if(g===2&&stage>=4&&Math.random()<.25){const d=[2,3,4][this.rand(0,2)],each=this.rand(2,6),n=d*each,answer=each+'こ';return{topic:'frac',mode:'choices',subtype:'frac-quantity',isGroups:true,groupCount:d,groupSize:each,prompt:n+'この 1/'+d+' は 何こ？',answer:answer,choices:this.pick4(answer,[n,each+1,each-1,d,each*2].filter(v=>v>0&&v!==each).map(v=>v+'こ')),explanation:n+'こを 同じ 数ずつ '+d+'つに 分けた 1つ分が 1/'+d+'。'+n+'この 1/'+d+' は '+each+'こ。'};}
    const denominators=stage===1?[2,4]:stage===2?[2,3,4]:[2,3,4,8],d=denominators[this.rand(0,denominators.length-1)],answer='1/'+d;
    const q={topic:'frac',mode:'choices',isFracViz:true,fd:d,fn:1,firstColored:stage<=3?this.rand(0,d-1):0,answer:answer,choices:this.pick4(answer,[2,3,4,8].filter(n=>n!==d).map(n=>'1/'+n)),prompt:'1まいの 紙を 同じ 大きさに 分けました。色の ついた 1つ分は、もとの 紙の どれだけ？',explanation:'もとの 紙を 同じ 大きさに '+d+'つに 分けた 1つ分なので、1/'+d+'。'};
    if(stage===1)q.prompt='紙を 同じ 大きさに 分けたよ。色の ついた ところは どれだけ？';
    if(stage===4){q.prompt='図の 紙を 同じ 大きさに 分けています。色の ついた 1つ分を「1/'+d+'」と いうのは なぜ？';q.answer='同じ 大きさの '+d+'つに 分けた 1つ分だから';q.choices=this.pick4(q.answer,['色の ついた ところが '+d+'つ あるから','同じ 大きさに 分けなくても よいから','もとの 紙が '+d+'まい あるから']);}
    if(stage===5){q.prompt='図の 色の ついた 1つ分と 同じ 大きさの 紙を すきまなく ならべて、もとの 大きさに もどします。いくつ 必要？';q.answer=String(d);q.choices=this.pick4(q.answer,[d-1,d+1,d+2].map(String));q.explanation='もとの 紙を 同じ 大きさに '+d+'つに 分けたので、1/'+d+' の 紙を '+d+'つ ならべると もとに もどるよ。';}
    return q;
  }const buckets=[
    [unit],
    [visual],
    [()=>({topic:'frac',mode:'choices',prompt:'1を 10こに 分けた 1こ分を 小数で あらわすと？',answer:'0.1',choices:this.pick4('0.1',['0.01','1.0','10']),explanation:'1の 1/10 は 0.1。'}),()=>{const k=this.rand(2,9);return{topic:'frac',mode:'choices',prompt:'0.1を '+k+'こ あつめた 数は？',answer:'0.'+k,choices:this.pick4('0.'+k,[''+k,'0.'+(k-1),k===9?'1.0':'0.'+(k+1)]),explanation:'0.1が '+k+'こで 0.'+k+'。'};}],
    [()=>{const d=this.rand(4,9),a=this.rand(1,d-2),b=this.rand(1,d-1-a);return{topic:'frac',mode:'choices',diagram:{kind:'sum',values:[a,d,b,d,d]},prompt:a+'/'+d+' + '+b+'/'+d+' は？',answer:(a+b)+'/'+d,choices:this.pick4((a+b)+'/'+d,[(a+b-1)+'/'+d,(a+b+1)+'/'+d,(a+b)+'/'+(d+1)]),explanation:'1/'+d+' が '+(a+b)+'こ分で '+(a+b)+'/'+d+'。'};}],
    [()=>{const d=this.rand(5,9),a=this.rand(3,d-1);let b=this.rand(1,a-1);if(a===2*b)b-=1;return{topic:'frac',mode:'choices',diagram:{kind:'difference',values:[a,d,b,d,d]},prompt:a+'/'+d+' − '+b+'/'+d+' は？',answer:(a-b)+'/'+d,choices:this.pick4((a-b)+'/'+d,[(a+b)+'/'+d,Math.max(1,a-b-1)+'/'+d,(a-b)+'/'+(d+1),(a-b+1)+'/'+d]),explanation:'1/'+d+' が '+(a-b)+'こ分 のこるので '+(a-b)+'/'+d+'。'};},()=>{const a=this.rand(1,7),b=this.rand(1,9-a);return{topic:'frac',mode:'choices',prompt:'0.'+a+' + 0.'+b+' は？',answer:'0.'+(a+b),choices:this.pick4('0.'+(a+b),['0.'+Math.max(1,a+b-1),(a+b)+'','0.'+Math.min(9,a+b+1),'1.0']),explanation:'0.1が '+(a+b)+'こ分で 0.'+(a+b)+'。'};},()=>{const a=this.rand(5,9);let b=this.rand(1,a-1);if(a===2*b)b-=1;return{topic:'frac',mode:'choices',prompt:'0.'+a+' − 0.'+b+' は？',answer:'0.'+(a-b),choices:this.pick4('0.'+(a-b),['0.'+(a-b+1),(a-b)+'','0.'+Math.min(9,a-b+2),'0.'+Math.max(1,a-b-1)]),explanation:'0.1が '+(a-b)+'こ分で 0.'+(a-b)+'。'};}]
  ];return this.pickStage(stage,buckets,0);}
  pickChart(p){
    const g=this.effectiveGrade(p),stage=this.topicStage(p,'chart');
    const items=this.shuffle([['りんご','#e05a4e','#b8443a'],['みかん','#f2a03d','#d18426'],['ばなな','#d4c22f','#b0a020'],['ぶどう','#9a4fd6','#7a3aad']]);
    const counts=this.shuffle([2,3,4,5,6,7,8,9]).slice(0,4),scale=g>=3&&stage>=4?5:g>=3&&stage>=3?2:1,unit=scale>1?'人':'こ';
    const rows=items.map((it,i)=>({label:it[0],color:it[1],border:it[2],count:counts[i]})),maxI=counts.indexOf(Math.max(...counts)),minI=counts.indexOf(Math.min(...counts));
    const mission=stage>=3?'活動：身の回りのものを4つの種類に分け、正の字で数えて表やグラフにしよう。':'';
    const chart=(prompt,answer,pool,explanation,extra={})=>({topic:'chart',mode:'choices',isChart:true,rows:rows,chartScale:scale,chartUnit:unit,prompt:'1ますは '+scale+unit+'。'+prompt,answer:String(answer),choices:this.pick4(String(answer),pool.map(String)),explanation:explanation,...extra});
    if(stage>=4&&Math.random()<.25)return{topic:'chart',mode:'choices',prompt:'「すきな遊び」の記録を グラフにする前に、まず することは？',answer:'同じ なかまごとに 分けて 数える',choices:this.pick4('同じ なかまごとに 分けて 数える',['色を でたらめに ぬる','いちばん多いものだけ 書く','数を かえずに ふやす']),explanation:'何について調べるかを決め、同じなかまに分類して数えると、表やグラフにできる。',activityPrompt:mission};
    if(g>=2&&stage<=2&&Math.random()<.5){
      const hidden=this.rand(0,3),answer=counts[hidden]*scale,tableRows=items.map((it,i)=>({label:it[0],value:i===hidden?'□':counts[i]*scale+unit}));
      return chart('グラフを みて、表の □ に はいる 数は？',answer,[answer+scale,Math.max(scale,answer-scale),answer+2*scale],'グラフの ますを 数えると '+items[hidden][0]+'は '+answer+unit+'。表の □ は '+answer+'。',{isTable:true,tableRows:tableRows,activityPrompt:mission});
    }
    if(stage>=5){
      const diff=(counts[maxI]-counts[minI])*scale;
      return chart(items[maxI][0]+' は '+items[minI][0]+' より いくつ 多い？',diff,[diff+scale,Math.max(scale,diff-scale),diff+2*scale],counts[maxI]*scale+'−'+counts[minI]*scale+'='+diff+unit+'。',{activityPrompt:mission});
    }
    const kind=this.rand(0,2);
    if(kind<2){const index=kind===0?maxI:minI;return chart('いちばん '+(kind===0?'多い':'少ない')+'のは どれ？',items[index][0],items.map(it=>it[0]),items[index][0]+' が '+counts[index]*scale+unit+' で いちばん '+(kind===0?'多い':'少ない')+'。');}
    if(stage>=3&&Math.random()<.2){
      const total=counts.reduce((a,b)=>a+b,0)*scale;
      return chart('表の 数を ぜんぶ あわせると？',total,[total+scale,Math.max(scale,total-scale),total-2*scale],counts.map((c,i)=>items[i][0]+' '+c*scale).join('＋')+'='+total+unit+'。',{isTable:true,tableRows:items.map((it,i)=>({label:it[0],value:counts[i]*scale+unit})),activityPrompt:mission,subtype:'chart-total'});
    }
    const t=this.rand(0,3),answer=counts[t]*scale;
    return chart(items[t][0]+' は いくつ？',answer,[answer+scale,Math.max(1,answer-scale),answer+2*scale],'ますを 数えると '+counts[t]+'こ。1ます '+scale+unit+' だから '+answer+unit+'。');
  }
  storyEquationChoices(a,b,op){
    // Use only addition and subtraction for early stories. Every expression has
    // a different value and can be solved without negative numbers.
    const correct=a+op+b,near=op==='＋'?b-1:b+1;
    const wrong=op==='＋'?[Math.max(a,b)+'−'+Math.min(a,b),a+'＋'+near,a+'＋'+(b+1)]:
      [a+'＋'+b,a+'−'+near,a+'−'+(b-1)];
    return this.pick4(correct,wrong);
  }
  pickStory(p){const g=this.effectiveGrade(p),stage=this.topicStage(p,'story');const items=[['りんご','こ'],['えんぴつ','本'],['シール','まい'],['おはじき','こ'],['どんぐり','こ'],['カード','まい'],['ノート','さつ'],['あめ','こ'],['花','本'],['ボール','こ'],['クッキー','まい'],['色紙','まい']];const it=items[this.rand(0,items.length-1)];
    const story=(prompt,answer,explanation,visual)=>({topic:'story',mode:'num',prompt,answer:String(answer),explanation,visual});
    // A stage can offer more story formats than the session's search budget.
    // Match the skill before drawing numbers, without running any rejected builder.
    const formats=[],matching=[];
    const offer=(tag,generate)=>{
      const build=()=>Object.assign(generate(),tag);
      formats.push(build);
      if(p._practiceFocus&&this.practiceCode({topic:'story',...tag})===p._practiceFocus)matching.push(build);
    };
    if(g===1){
      offer({subtype:'story-join'},()=>{
        const a=this.rand(2,7),b=this.rand(1,10-a);
        return story('おさらに あかい あめが '+a+'こ、しろい あめが '+b+'こ。あわせて なんこ？',a+b,
          'あかと しろを いっしょに かぞえよう。'+a+' + '+b+' = '+(a+b)+'。',{a,b,unit:'こ'});
      });
      if(stage>=2)offer({subtype:'story-shortage'},()=>{
        const a=this.rand(3,9);
        return story('はこに ボールが 10こ はいります。いま '+a+'こ。いっぱいまで あと なんこ？',10-a,
          '10この ばしょから、もう はいった '+a+'この ぶんを ひくよ。10 − '+a+' = '+(10-a)+'。',{a:10,b:a,unit:'こ'});
      });
      if(stage>=3)offer({subtype:'story-shortage'},()=>{
        const a=this.rand(7,15),b=this.rand(2,a-2);
        return story('こどもが '+a+'にん。いすは '+b+'こ。みんなが すわるには、いすが あと なんこ いる？',a-b,
          'ひとりに いすを 1こずつ あわせよう。いすが ないのは '+a+' − '+b+' = '+(a-b)+'にん。',{a,b,unit:'こ'});
      });
      if(stage>=4)offer({subtype:'story-in-line'},()=>{
        const a=this.rand(1,7),b=this.rand(1,7);
        return story('わたしの まえに '+a+'にん、うしろに '+b+'にん います。わたしも いれて ぜんぶで なんにん？',a+b+1,
          'まえと うしろで '+a+' + '+b+' = '+(a+b)+'。わたしの ぶんも たして '+(a+b)+' + 1 = '+(a+b+1)+'。',
          {front:a,back:b,ordinal:false});
      });
      if(stage>=5)offer({subtype:'story-two-changes'},()=>{
        const a=this.rand(8,14),b=this.rand(2,6),c=this.rand(1,6);
        return story('きに とりが '+a+'わ。'+b+'わ とんで いき、'+c+'わ きました。いま なんわ？',a-b+c,
          'とんで いくと '+a+' − '+b+' = '+(a-b)+'。きた ぶんを たして '+(a-b)+' + '+c+' = '+(a-b+c)+'。',{start:a,off:b,on:c,unit:'わ'});
      });
    }
    if(g===2&&stage>=3){
      offer({subtype:'story-shortage'},()=>{
        const people=this.rand(21,38),missing=this.rand(3,9);
        return story('クラスは '+people+'人。カードを 1人に 1まい くばります。'+(people-missing)+'まい あるとき、あと 何まい いる？',missing,
          'いるのは '+people+'まい。ある ぶんを ひいて、'+people+' − '+(people-missing)+' = '+missing+'。',{a:people,b:people-missing,unit:'まい'});
      });
      offer({subtype:'story-change-money'},()=>{
        const a=this.rand(2,7)*10,b=this.rand(1,9-a/10)*10;
        return story('100円で '+a+'円の えんぴつと '+b+'円の けしゴムを かうと、おつりは 何円？',100-a-b,
          'まず 代金を まとめて '+a+' + '+b+' = '+(a+b)+'円。おつりは 100 − '+(a+b)+' = '+(100-a-b)+'円。',{a,b,total:100});
      });
      offer({subtype:'story-inverse-compare'},()=>{
        const a=this.rand(15,35),b=this.rand(3,12);
        return story('赤い 花は '+a+'本です。赤い 花は 白い 花より '+b+'本 多いです。白い 花は 何本？',a-b,
          '白い 花は 赤い 花より '+b+'本 少ないよ。'+a+' − '+b+' = '+(a-b)+'。',{base:a,diff:b,more:false,unit:'本',names:['赤い花','白い花']});
      });
      if(stage>=4)offer({subtype:'story-in-line'},()=>{
        const a=this.rand(8,18),b=this.rand(5,16);
        return story('れつの 前から '+a+'ばんめ、うしろから '+b+'ばんめに います。ぜんぶで 何人 ならんで いる？',a+b-1,
          '前と うしろから たすと '+a+' + '+b+' = '+(a+b)+'。じぶんを 2回 かぞえたので 1人 ひくよ。'+(a+b)+' − 1 = '+(a+b-1)+'。',
          {front:a,back:b,ordinal:true});
      });
      if(stage>=5)offer({subtype:'story-reverse-changes'},()=>{
        const end=this.rand(18,33),off=this.rand(5,12),on=this.rand(2,9);
        return story('バスから '+off+'人 おり、'+on+'人 のって、いま '+end+'人です。はじめは 何人？',end-on+off,
          'さいごから もどそう。のる 前は '+end+' − '+on+' = '+(end-on)+'人。おりる 前は '+(end-on)+' + '+off+' = '+(end-on+off)+'人。',{end,off,on,unit:'人'});
      });
    }
    if(g===3){
      offer({subtype:'story-inverse-compare'},()=>{
        const a=this.rand(11,38)*10,b=this.rand(4,10)*10;
        return story('赤い 本は '+a+'円。赤い 本は 青い 本より '+b+'円 やすいよ。青い 本は 何円？',a+b,
          '青い 本の ほうが '+b+'円 高いよ。'+a+' + '+b+' = '+(a+b)+'円。',{base:a,diff:b,more:true,unit:'円',names:['赤い本','青い本']});
      });
      if(stage>=2&&this.topicComplete(p,'mul'))offer({subtype:'story-product-left'},()=>{
        const a=this.rand(4,9),b=this.rand(3,8),empty=this.rand(1,a-1);
        return story('いすが 1れつに '+a+'こずつ、'+b+'れつ あります。'+empty+'こ あいて います。すわって いるのは 何人？',a*b-empty,
          'いすは '+a+' × '+b+' = '+(a*b)+'こ。あいた ぶんを ひいて '+(a*b)+' − '+empty+' = '+(a*b-empty)+'人。',{a,b,c:empty});
      });
      if(stage>=3)offer({subtype:'story-change-money'},()=>{
        const total=this.rand(30,55)*10,a=this.rand(5,11)*10,b=this.rand(6,14)*10;
        return story(total+'円から '+a+'円の パンと '+b+'円の ぎゅうにゅうを かいます。のこりは 何円？',total-a-b,
          '代金は '+a+' + '+b+' = '+(a+b)+'円。のこりは '+total+' − '+(a+b)+' = '+(total-a-b)+'円。',{a,b,total});
      });
      if(stage>=4&&this.topicComplete(p,'div')){
        offer({subtype:'story-share-after'},()=>{
          const each=this.rand(3,8),people=this.rand(3,8),extra=this.rand(1,7);
          return story('シール '+(each*people+extra)+'まいから '+extra+'まいを のこし、あとは '+people+'人で 同じ 数ずつ 分けます。1人分は 何まい？',each,
            '分けるのは '+(each*people+extra)+' − '+extra+' = '+each*people+'まい。'+each*people+' ÷ '+people+' = '+each+'まい。',{a:each*people+extra,b:extra,c:people});
        });
        offer({subtype:'story-remainder-round-up'},()=>{
          const seats=this.rand(3,7),full=this.rand(2,8),left=this.rand(1,seats-1),people=full*seats+left;
          return story(people+'人が ボートに のります。1そうに '+seats+'人まで のれます。みんなが のるには、すくなくとも 何そう いる？',full+1,
            people+' ÷ '+seats+' = '+full+' あまり '+left+'。のこった '+left+'人にも 1そう いるので、'+full+' + 1 = '+(full+1)+'。',{a:people,b:seats});
        });
      }
    }
    const withinTen=g===1&&stage<3,entry=g===2&&stage<=2;
    if(!withinTen&&!entry){
      offer({skill:'total'},()=>({topic:'story',visual:{a:7,b:9,people:true},mode:'num',prompt:'大人が 7人、子供が 9人 います。あわせて 何人 いますか？',answer:'16',explanation:'大人 7人と 子供 9人を あわせるので、7+9=16。16人 います。'}));
      offer({skill:'difference'},()=>({topic:'story',visual:{a:6,b:15},mode:'choices',prompt:'切手が 6枚、封筒が 15枚 あります。どちらが 何枚 おおいですか？',answer:'封筒が 9枚 おおい',choices:this.pick4('封筒が 9枚 おおい',['切手が 9枚 おおい','封筒が 21枚 おおい','切手が 21枚 おおい']),explanation:'封筒の 15枚から 切手の 6枚を ひくと、15−6=9。封筒が 9枚 おおいです。'}));
    }
    // Keep the first two grade-2 stages to one operation. The same operands
    // also have to work with the opposite sign in an equation choice.
    const direct=(skill,generate)=>{
      offer({skill},()=>{
        if(entry){
          const ones=this.rand(3,7),a=(stage===1?0:10)+ones,b=this.rand(2,Math.min(ones-1,9-ones));
          return generate(a,b);
        }
        if(skill==='total'||skill==='add-expression'){
          const limit=skill==='total'?10:9,a=this.rand(3,withinTen?limit-2:9);
          return generate(a,this.rand(2,withinTen?limit-a:9));
        }
        const expression=skill==='subtract-expression',limit=expression?8:10;
        const a=this.rand(5,withinTen?limit:12);
        const max=expression&&g===1?Math.min(a-1,(withinTen?10:20)-a):a-1;
        return generate(a,this.rand(2,max));
      });
    };
    direct('total',(a,b)=>story(it[0]+'が '+a+it[1]+'。あと '+b+it[1]+' もらうと ぜんぶで なん'+it[1]+'？',a+b,
      'あわせる ときは たしざん。'+a+'+'+b+'='+(a+b)+'。',{a,b}));
    direct('remaining',(a,b)=>story(it[0]+'が '+a+it[1]+'。'+b+it[1]+' つかうと のこりは なん'+it[1]+'？',a-b,
      'のこりを もとめる ときは ひきざん。'+a+'−'+b+'='+(a-b)+'。',{a,b}));
    direct('add-expression',(a,b)=>({topic:'story',visual:{a,b},mode:'choices',prompt:it[0]+'が '+a+it[1]+'。あと '+b+it[1]+' ふえた。あう しきは？',answer:a+'＋'+b,choices:this.storyEquationChoices(a,b,'＋'),explanation:'ふえる ときは たしざん。しきは '+a+'＋'+b+'。'}));
    direct('subtract-expression',(a,b)=>({topic:'story',visual:{a,b},mode:'choices',prompt:it[0]+'が '+a+it[1]+'。'+b+it[1]+' あげた。あう しきは？',answer:a+'−'+b,choices:this.storyEquationChoices(a,b,'−'),explanation:'へる ときは ひきざん。しきは '+a+'−'+b+'。'}));
    if(g>=2&&stage>=2){
    if(!entry){
    offer({skill:'tape'},()=>{const known=this.rand(8,24),hidden=this.rand(3,16),total=known+hidden;return{topic:'story',visual:{total},mode:'choices',isTape:true,tapeParts:[known+'','□'],prompt:'テープ図の ぜんぶが '+total+'。□は いくつ？',answer:''+hidden,choices:this.pick4(''+hidden,[hidden+1,Math.max(1,hidden-1),known,total].map(String)),explanation:total+'−'+known+'='+hidden+'。'};});
    offer({skill:'tape'},()=>{const total=this.rand(18,40),used=this.rand(3,total-5),left=total-used;return{topic:'story',visual:{total},mode:'choices',isTape:true,tapeParts:[used+'','□'],prompt:'ぜんぶで '+total+'。はじめの ぶぶんが '+used+'なら、のこりは？',answer:''+left,choices:this.pick4(''+left,[left+1,Math.max(1,left-1),used,total].map(String)),explanation:total+'−'+used+'='+left+'。'};});
    }
    // No.3/42: 二けたと 十の まとまりの ぶんしょうもんだい。
    offer({subtype:'story-tens'},()=>{const a=this.rand(21,69),b=this.rand(1,entry?9-Math.floor(a/10):7)*10;return{topic:'story',visual:{a,b},mode:'num',prompt:it[0]+'が '+a+it[1]+'。あと '+b+it[1]+' かいました。ぜんぶで なん'+it[1]+'？',answer:''+(a+b),explanation:'あわせる ときは たしざん。'+a+'+'+b+'='+(a+b)+'。'};});
    offer({subtype:'story-tens'},()=>{const a=this.rand(41,99),b=this.rand(1,Math.floor((a-1)/10))*10;return{topic:'story',visual:{a,b,subtract:true},mode:'num',prompt:it[0]+'が '+a+it[1]+'。'+b+it[1]+' つかいました。のこりは なん'+it[1]+'？',answer:''+(a-b),explanation:'のこりを もとめる ときは ひきざん。'+a+'−'+b+'='+(a-b)+'。'};});
    // No.43: 二けたどうしを あわせる ぶんしょうもんだい。
    offer({subtype:'story-combine'},()=>{
      const a=this.rand(11,entry?39:49),b=entry?this.rand(1,3)*10+this.rand(0,9-a%10):this.rand(11,49);
      return story('1くみが '+a+'人、2くみが '+b+'人。あわせて 何人？',a+b,
        'あわせる ときは たしざん。'+a+'+'+b+'='+(a+b)+'。',{a,b});
    });
    // No.42: まとめて ふえる ぶんしょうもんだい（バスに 10人、つぎに 4人と 2人）。
    if(!entry)offer({subtype:'story-group'},()=>{const a=this.rand(8,30),b=this.rand(2,9),c=this.rand(2,9);return{topic:'story',visual:{a,b,c},mode:'num',prompt:'バスに '+a+'人 のっていました。つぎの バスていで '+b+'人と '+c+'人が のりました。ぜんぶで 何人？',answer:''+(a+b+c),explanation:'ふえた ぶんを まとめて たす。'+a+'+'+b+'+'+c+'='+(a+b+c)+'。'};});
    }
    if(g>=2&&stage>=3){
    // No.22-25: はじめの かずを さかのぼって もとめる 逆思考（テープ図）。
    offer({subtype:'story-reverse'},()=>{const used=this.rand(4,18),left=this.rand(6,30),total=used+left;return{topic:'story',mode:'choices',isTape:true,tapeParts:[used+'',left+''],prompt:'テープ図の ぜんぶが □。'+used+it[1]+' つかうと のこりが '+left+it[1]+'。ぜんぶは なん'+it[1]+'？',answer:''+total,choices:this.pick4(''+total,[total+1,Math.max(1,total-1),total+10,Math.max(1,left-used)].map(String)),explanation:'つかった 分と のこりを あわせると ぜんぶ。'+used+'+'+left+'='+total+'。'};});
    // ふえた 数を もとめる（25こ → いくつか もらって 41こ）。
    offer({subtype:'story-find-change'},()=>{const start=this.rand(12,45),change=this.rand(6,30),end=start+change;return{topic:'story',visual:{total:end},mode:'choices',isTape:true,tapeParts:[start+'','□'],prompt:it[0]+'が '+start+it[1]+' ありました。いくつか もらったので '+end+it[1]+'に なりました。もらったのは なん'+it[1]+'？',answer:''+change,choices:this.pick4(''+change,[change+1,change-1,change+10,end,start+end].filter(v=>v>0&&v!==change).map(String)),explanation:'ふえた あとの '+end+it[1]+'から はじめの '+start+it[1]+'を ひく。'+end+'−'+start+'='+change+'。'};});
    // つかった 数を もとめる（43こ → いくつか つかって のこり 18こ）。
    offer({subtype:'story-find-used'},()=>{const left=this.rand(8,30),used=this.rand(5,25),start=left+used;return{topic:'story',visual:{total:start},mode:'choices',isTape:true,tapeParts:['□',left+''],prompt:it[0]+'が '+start+it[1]+' ありました。いくつか つかったので のこりが '+left+it[1]+'に なりました。つかったのは なん'+it[1]+'？',answer:''+used,choices:this.pick4(''+used,[used+1,used-1,used+10,left,start+left].filter(v=>v>0&&v!==used).map(String)),explanation:'はじめの '+start+it[1]+'から のこりの '+left+it[1]+'を ひく。'+start+'−'+left+'='+used+'。'};});
    // ふえる 前の はじめの 数を もとめる（いくつか → 12こ もらって 35こ）。
    offer({subtype:'story-find-start'},()=>{const start=this.rand(10,40),change=this.rand(5,25),end=start+change;return{topic:'story',visual:{total:end},mode:'choices',isTape:true,tapeParts:['□',change+''],prompt:it[0]+'を いくつか もっていました。'+change+it[1]+' もらったので '+end+it[1]+'に なりました。はじめは なん'+it[1]+'？',answer:''+start,choices:this.pick4(''+start,[start+1,start-1,start+10,end+change,change].filter(v=>v>0&&v!==start).map(String)),explanation:'ふえた あとの '+end+it[1]+'から もらった '+change+it[1]+'を ひく。'+end+'−'+change+'='+start+'。'};});
    // 多い・少ないの くらべ（あおいさんより 9こ 少ない）。
    offer({subtype:'story-compare'},()=>{
      const base=this.rand(15,45),diff=this.rand(4,14),more=Math.random()<.5,ans=more?base+diff:base-diff;
      return story('あおいさんは '+it[0]+'を '+base+it[1]+' もっています。けんさんは あおいさんより '+diff+it[1]+' '+(more?'多く':'少なく')+' もっています。けんさんは なん'+it[1]+'？',ans,
        (more?'多い ほうは たし算。'+base+'+'+diff:'少ない ほうは ひき算。'+base+'−'+diff)+'='+ans+'。',
        {base,diff,more,unit:it[1],names:['あおいさん','けんさん']});
    });
    }
    if(g>=2&&stage>=3&&this.topicComplete(p,'mul'))offer({skill:'multiply-expression'},()=>{const a=this.rand(2,9),b=this.rand(2,9);return{topic:'story',mode:'choices',prompt:'1さらに '+it[0]+'が '+a+it[1]+'ずつ、'+b+'さら分。あう しきは？',answer:a+'×'+b,choices:this.pick4(a+'×'+b,[a+'×'+(b-1),a+'×'+(b+1),Math.max(a,b)+'−'+Math.min(a,b)]),explanation:'同じ数ずつ あるときは かけざん。しきは '+a+'×'+b+'。'};});
    if(g>=3&&stage>=4){
    offer({skill:'missing-addend'},()=>{const b=this.rand(2,9),ans=this.rand(2,9);return{topic:'story',visual:{a:ans+b,b},mode:'num',prompt:'□ + '+b+' = '+(ans+b)+'　□に あてはまる 数は？',answer:''+ans,explanation:(ans+b)+' から '+b+' を ひくと '+ans+'。'};});
    offer({skill:'missing-factor'},()=>{const b=this.rand(2,9),ans=this.rand(2,9);return{topic:'story',visual:{a:ans*b,b},mode:'num',prompt:'□ × '+b+' = '+(ans*b)+'　□に あてはまる 数は？',answer:''+ans,explanation:(ans*b)+' ÷ '+b+' = '+ans+'。'};});
    if(this.topicComplete(p,'div'))offer({skill:'share-equally'},()=>{const d=this.rand(2,9),q0=this.rand(2,9);return{topic:'story',visual:{a:d*q0,b:d},mode:'num',prompt:(d*q0)+it[1]+'の '+it[0]+'を '+d+'人で 同じ数ずつ 分けると 1人分は なん'+it[1]+'？',answer:''+q0,explanation:'分ける ときは わりざん。'+(d*q0)+'÷'+d+'='+q0+'。'};});
    }
    if(stage>=5)offer({skill:'remaining'},()=>{const a=this.rand(8,g===1?17:18),b=this.rand(3,g===1?Math.min(9,20-a):9),c=this.rand(2,Math.min(8,a+b-1)),ans=a+b-c;return{topic:'story',visual:{a,b,c},mode:'num',prompt:it[0]+'が '+a+it[1]+'。'+b+it[1]+' もらって、'+c+it[1]+' つかった。のこりは？',answer:''+ans,explanation:a+'+'+b+'='+(a+b)+'、'+(a+b)+'−'+c+'='+ans+'。'};});
    const pool=matching.length?matching:formats;
    if(g>=1&&g<=3)this.addEarlyStoryApplications(p,g,stage,story,pool);
    return this.practiceVariant(p,pool);}
""" + EarlyMathApplicationsScript + BuildSupplementalMathScript();
    }

}
