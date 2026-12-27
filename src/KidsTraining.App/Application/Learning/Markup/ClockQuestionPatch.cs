namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildClockQuestionScript()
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
""";
    }
}
