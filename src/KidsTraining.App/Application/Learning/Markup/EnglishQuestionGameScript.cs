namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string EnglishQuestionGameScript = """
  englishQuestionGame(q,step){
    if(!Number.isSafeInteger(step)||step<0||q.topic!=='eigo')return null;
    switch(q.skill){
      case 'number-word':case 'number-and-item':case 'request-number':case 'count-and-name':
        return this.englishCountingGame(q,step);
      case 'color-word':case 'food-word':case 'request-food':case 'request-color':
        return this.englishPairGame(q,step);
      case 'directions':return this.englishCommandGame(q,step);
      case 'arrival-time':return this.englishArrivalGame(q,step);
      case 'summarize-evidence':case 'compare-metrics':return this.englishReportGame(q,step);
      default:return this.englishPhraseGame(q,step);
    }
  }
  englishCountingGame(q,step){
    // Every counter represents the object named in the question. For a bare number use dots.
    const n=step%11,checked=step>=11,goal=Number(q.prompt.match(/[0-9]+/)?.[0]||q.answer);
    if(step>21||!Number.isInteger(goal)||goal<1||goal>10)return null;
    const {h,rect,dot,text,ink}=this.readingArt(),cards=this.englishPictureCards();
    const name=q.prompt.match(/いぬ|ねこ|ペン|色えんぴつ|えんぴつ|りんご|シール|カード/)?.[0];
    const noun=({いぬ:'dog',ねこ:'cat',ペン:'pen',えんぴつ:'pencil',りんご:'apple'})[name];
    const art=noun?cards.get(noun).art:
      name==='色えんぴつ'?cards.get('red').art:
      name==='カード'?[rect(13,24,74,52,'#b3e4ff',ink,3,6)]:
      name==='シール'?[dot(50,50,37,'#f9c651',ink,3),text(50,65,'★',ink,44)]:
      [dot(50,50,26,'#108e87',ink,2)];
    const numeral='zero one two three four five six seven eight nine ten'.split(' ')[n];
    const phrase=noun?numeral+' '+noun+(n===1?'':'s'):numeral;
    const speech=!n?'':n===goal&&this.isEnglishChoice(q.answer)?q.answer:phrase;
    const slots=Array.from({length:10},(_,i)=>h('g',{transform:'translate('+(8+69*(i%5))+' '+(6+65*Math.floor(i/5))+')'},
      rect(0,0,64,60,i<n?'#e1f6ee':'#f4f7fb',i<n?'#107668':'#a0b6c2',2,10),
      i<n?h('g',{transform:'translate(3 1) scale(.58)'},...art):null));
    const visual=h('svg',{viewBox:'0 0 360 170',role:'img','data-diagram':'english-count',
      'aria-label':(name||'●')+' '+n+' '+speech},...slots,text(180,158,speech||'0',ink,21));
    const actions=[{label:'＋ 1',step:n+1,disabled:n===10},{label:'− 1',step:Math.max(0,n-1),disabled:n===0},
      {label:'たしかめる',step:11+n,disabled:checked||n===0}];
    return {title:'えいごで かぞえよう',launcher:'かずの えいごゲーム',visual,speech,actions,
      guide:!checked?'ひとつずつ ふやして、もんだいと おなじ かずに しよう。':
        n===goal?'ぴったり！ えいごで いってみよう。':n<goal?'もう すこし ふやそう。':'おおすぎたよ。へらしてみよう。'};
  }
  englishPairGame(q,step){
    // Pick any picture, then find its English label. The card order stays stable on retries.
    const cards=this.englishPictureCards(),request=q.skill==='request-color';
    const item=q.prompt.match(/色えんぴつ|クレヨン|カード/)?.[0];
    const deck=q.choices.map(choice=>{
      const word=choice.toLowerCase().replace(/^an? /,'').replace(/, please\.$/,'');
      let card=cards.get(word)||this._englishMeanings.get(choice);
      if(request&&card&&(item==='クレヨン'||item==='カード')){
        const {rect,path,ink}=this.readingArt();
        const art=item==='カード'?[rect(7,22,86,56,word,ink,3,8)]:
          [path('M15 38H75L94 50L75 62H15Z',word,ink,3),rect(25,38,40,24,'#fffd',ink,2,2),
            path('M29 44H61M29 56H61','none',word,3)];
        card={...card,art};
      }
      return {card,phrase:request?choice+', please.':q.skill==='request-food'?choice:card?.en};
    });
    const size=deck.length;
    if(size!==4||deck.some(d=>!d.card)||step>3*size)return null;
    const selected=step?(step-1)%size:-1,done=step>size&&step<=size*2,retry=step>size*2;
    const speech=done?deck[selected].phrase:'',goal=done&&q.choices[selected]===q.answer;
    const visual=this.englishCardRow(deck.map(d=>d.card),speech,selected);
    const actions=step===0||done?deck.map(({card},i)=>({label:(i+1)+'　'+card.ja,step:i+1})):
      deck.map(({phrase},i)=>({label:phrase,step:1+selected+size*(i===selected?1:2)})).sort((a,b)=>a.label.localeCompare(b.label,'en'));
    return {title:'えと えいごの ペア',launcher:'えあわせゲーム',visual,speech,actions,
      guide:goal?'もんだいの ペアが できたよ！ こえに だして いってみよう。':
        done?'ペアが できたね。つぎは もんだいの ペアを さがそう。':!step?(request?item+'の いろを えらぼう。':'もんだいの えを さがそう。'):
        retry?'もう いちど。きいろい わくの えに あうのは？':'えに あう えいごを えらぼう。'};
  }
  englishCommandGame(q,step){
    if(step>q.choices.length)return null;
    const speech=step?q.choices[step-1]:'';
    const pose={'Turn left.':'←','Turn right.':'→','Go straight.':'↑','Stop.':'✋','Sit down.':'🪑','Stand up.':'🧍'};
    const visual=this.questionGameBoard('うごきを ためそう',[speech||'？',React.createElement('span',{style:{fontSize:42}},pose[speech]||'👣')]);
    return {title:'えいごで うごこう',launcher:'うごきの えいごゲーム',visual,speech,
      actions:q.choices.map((label,i)=>({label,step:i+1,selected:i+1===step})),
      guide:speech===q.answer?'ぴったり！ おなじ うごきを してみよう。':'ことばを おして、どんな うごきか みてみよう。'};
  }
  englishArrivalGame(q,step){
    // Move back in five-minute ticks from the printed departure/start time.
    const speech=this.englishReading(q)?.text;
    const clock=speech?.match(/at (\d+|[a-z]+)(?:[: ](\d+|[a-z]+))?\./i);
    const hour=clock&&(/^[0-9]+$/.test(clock[1])?Number(clock[1]):
      'one two three four five six seven eight nine ten eleven twelve'.split(' ').indexOf(clock[1])+1);
    const minute=clock&&(!clock[2]?0:({ten:10,thirty:30})[clock[2]]??Number(clock[2]));
    const delta=speech?.match(/(fifteen|twenty|thirty) minutes|half an hour/)?.[0];
    if(!hour||!Number.isInteger(minute)||!delta||step>25)return null;
    const ticks=step%13,checked=step>=13,at=hour*60+minute-5*ticks;
    const goal=delta.startsWith('fifteen')?3:delta.startsWith('twenty')?4:6;
    const visual=this.questionGameBoard('集合時刻の時計',[speech,Math.floor(at/60)+'時'+String(at%60).padStart(2,'0')+'分　（'+(5*ticks)+'分前）']);
    return {title:'案内を聞いて時計を合わせよう',launcher:'集合時刻ゲーム',visual,speech,
      guide:!checked?'案内にある時刻から、指定された分だけ時計を戻そう。':
        ticks===goal?'集合時刻に合ったよ。':'「'+delta+'」が何分か確かめよう。',
      actions:[{label:'5分戻す',step:ticks+1,disabled:ticks===12},{label:'5分進める',step:Math.max(0,ticks-1),disabled:ticks===0},
        {label:'時刻を確認',step:13+ticks,disabled:checked}]};
  }
  englishReportGame(q,step){
    // Compare the source figures before building the English conclusion.
    const source=this.englishReading(q)?.text||'';
    const [a,b,c,d]=Array.from(q.prompt.matchAll(/\d+/g),m=>Number(m[0]));
    const share=(n,total)=>n+' ÷ '+total+' ＝ '+Number((100*n/total).toFixed(2))+'%';
    const rows=source.includes('walked')?['May　'+share(a,b),'June　'+share(c,d)]:
      source.includes('tickets')?['Monday → Tuesday　'+a+' → '+b,'減少した割合　'+share(a-b,a)]:
      /\btea\b/.test(source)?['Tea　'+a+'　Coffee　'+b+'　Water　'+c,'Tea の割合　'+share(a,a+b+c)]:
      source.includes('waste')?['Before　'+a+' ÷ '+c+' ＝ '+a/c+' t／人','After　'+b+' ÷ '+d+' ＝ '+b/d+' t／人']:
      source.includes('games')?['Last year　'+share(a,b),'This year　'+share(c,d)]:
      source.includes('percent')?[a+'% → '+b+'%','差　'+b+' − '+a+' ＝ '+(b-a)+' ポイント']:null;
    if(!rows||!source)return null;
    if(step<2)return {title:'英文の数字を比べよう',launcher:'英文レポートゲーム',speech:source,
      visual:this.questionGameBoard('資料を読む',step?rows:[source]),
      guide:step?'数と割合を区別して、結果を英語で伝えよう。':'英文にある数字と、それぞれが表すものを探そう。',
      actions:[{label:step?'結果を英語にする':'数字を比べる',step:step+1}]};
    const model=this.englishPhraseGame(q,step-2);
    if(!model)return null;
    return {...model,actions:model.actions.map(a=>({...a,step:a.step+2})).concat({label:'数字に戻る',step:1})};
  }
  englishPhraseGame(q,step){
    // Build a reply or a caption. When the quiz asks for Japanese comprehension,
    // reconstruct the actual spoken message instead of displaying its translation.
    const repeat=!this.isEnglishChoice(q.answer)||q.skill==='find-past-verb';
    const source=this.englishReading(q)?.text||'';
    const gap=q.prompt.match(/([A-Za-z]+) と ([a-zA-Z ]+) の間に入る語/);
    const line=repeat?source:gap?[gap[1],q.answer,gap[2]].join(' ')+'.':q.answer;
    if(!line)return null;
    const words=line.split(/\s+/),width=Math.ceil(words.length/6),parts=[];
    for(let i=0;i<words.length;i+=width)parts.push(words.slice(i,i+width).join(' '));
    const count=parts.length,index=step%(count+1),done=index===count,retry=step>count;
    if(step>count*2)return null;
    const fragment=parts.slice(0,index).join(' '),speech=fragment||(/^[A-Z].*[.!?]$/.test(source)?source:'');
    const picture=q.skill==='color-and-item'?this.englishSceneDiagram(q,false):null;
    const visual=this.questionGameBoard(index+' / '+count,
      [picture,speech,!done&&'▢ '.repeat(count-index).trim()].filter(Boolean));
    const available=new Set(parts.slice(index));
    if(q.skill==='color-and-item')for(const choice of q.choices)available.add(choice.split(' ')[index]);
    const cards=[...available].sort();
    // A repeated render must keep the order, but alphabetical order can
    // itself spell the entire solution (e.g. More wins / but a / lower win / rate.).
    if(cards.length>1&&cards.join(' ')===parts.slice(index).join(' '))cards.push(cards.shift());
    const actions=done?[{label:'もう一度',step:0}]:
      cards.map(label=>({label,step:label===parts[index]?index+1:count+1+index}));
    const older=q.grade>=7;
    return {title:q.grade>=7?'英文を組み立てよう':'えいごを つなごう',launcher:q.grade>=7?'英文組み立てゲーム':'えいごつなぎゲーム',visual,speech,actions,
      guide:older?(done?'完成！ つないだ英文を声に出して読もう。':retry?'もう一度、前後の言葉を確かめよう。':
        repeat?'元の英文と同じ順に並べよう。':'問題に合う英文になるように、順に選ぼう。'):
        done?'できた！ つなげた えいごを よんでみよう。':retry?'もう いちど。まえの ことばに つづくのは？':
        repeat?'もんだいの えいごを きいて、おなじ じゅんに ならべよう。':
        'もんだいに あうように、ことばを じゅんに つなごう。'};
  }
""";
}
