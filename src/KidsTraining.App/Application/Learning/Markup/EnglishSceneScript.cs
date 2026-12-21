namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string EnglishSceneScript = """
  englishPictureCards(){
    if(this._englishCards)return this._englishCards;
    const {h,path:p,dot:c,oval:o,rect:r,stamp,ink,red,cream,leaf}=this.readingArt();
    const cards=new Map(),add=(en,ja,art)=>cards.set(en,{en,ja,art});
    const colors={red:['あか','#e23b39'],blue:['あお','#1879d1'],yellow:['きいろ','#ffdb37'],green:['みどり','#22a164'],
      black:['くろ','#222a32'],white:['しろ','#ffffff'],pink:['ピンク','#ff8eb7'],orange:['オレンジいろ','#fc872e'],
      purple:['むらさき','#8642bb'],brown:['ちゃいろ','#995b37']};
    for(const [en,[ja,color]] of Object.entries(colors))add(en,ja,[
      p('M16 72L63 14Q69 8 75 13L88 24Q94 30 87 36L40 91 10 96Z',color,ink),
      p('M16 72L40 91 10 96Z','#ffe2b9',ink),p('M13 85L22 93 10 96Z',color,ink,1.5),
      p('M57 22L80 42M52 28L75 48','none',ink,3),p('M36 56L51 38','none','#fff9',4)
    ]);
    'one two three four five six seven eight nine ten'.split(' ').forEach((word,i)=>{
      const n=i+1;
      add(word,String(n),Array.from({length:n},(_,j)=>c(50+19*(j%5-(Math.min(n,5)-1)/2),n<=5?50:j<5?37:63,8,
        j<5?'#079786':'#f39737',ink,1.3)));
    });
    for(const [en,ja,id] of [['cat','ねこ'],['dog','いぬ'],['bird','とり','sparrow'],['fish','さかな'],['bear','くま'],
      ['book','本'],['pen','ペン','marker'],['pencil','えんぴつ'],['ball','ボール'],['milk','ぎゅうにゅう'],
      ['banana','バナナ','🍌'],['rice','ごはん','🍚'],['run','走る','child.run'],['sing','うたう','child.sing'],
      ['dance','おどる','child.dance'],['jump','ジャンプ','child.jump'],['sun','たいよう'],['moon','つき'],
      ['tree','き'],['car','くるま','redCar'],['frog','かえる'],['chair','いす']])add(en,ja,[stamp(id||en)]);
    add('apple','りんご',[p('M49 32Q48 19 41 8','none','#7d462d',6),p('M50 23Q51 5 78 7Q71 27 50 23Z',leaf,ink,2),
      p('M50 31C-4 4 2 89 33 93Q50 89 65 93C98 89 106 6 50 31Z',red,'#9e2630',3),o(27,44,5,9,'#ffc1ad')]);
    add('bag','かばん',[r(33,8,34,25,'none',ink,6,9),r(13,20,74,73,'#287aca',ink,3,14),
      r(23,56,54,29,'#8ad5ff',ink,2.6,6),p('M24 39H76M24 66H76','none',ink),r(61,65,6,11,'#ffca42',ink)]);
    add('rabbit','うさぎ',[...[35,65].flatMap(x=>[o(x,32,11,29,'white',ink),o(x,29,5,17,'#ffb2bd')]),
      o(50,66,38,29,'white',ink),c(34,63,4,ink),c(66,63,4,ink),p('M45 69H55L50 75Z','#dc6782'),
      p('M39 78Q44 82 50 75Q56 82 61 78','none',ink,2.4)]);
    add('cap','ぼうし',[p('M10 66Q8 16 44 16Q80 16 81 66Z','#f36f46',ink),p('M44 16Q60 38 56 66','none',ink),
      p('M10 66H81Q115 88 73 84Z','#ffbd51',ink),c(44,15,5,ink)]);
    add('swim','およぐ',[p('M13 66L44 51 22 31 45 18','none',ink,11),c(69,49,14,'#ffdbb1',ink),
      p('M55 48Q61 22 81 40Z','#e66059',ink),...[63,78].map(y=>p('M5 '+y+'q11 14 22 0t22 0t22 0t22 0','none','#187ead',6))]);
    const glyph=(icon)=>h('text',{x:50,y:75,textAnchor:'middle',fontFamily:'Segoe UI Emoji, Apple Color Emoji, Noto Color Emoji, sans-serif',fontSize:72},icon);
    for(const [en,ja,icon] of this.drillEnglishWords())if(!cards.has(en))add(en,ja,[glyph(icon)]);
    for(const [en,ja,icon] of [['hand','て','✋'],['foot','あし','🦶'],['eye','め','👁️'],['mouth','くち','👄'],['nose','はな','👃']])add(en,ja,[glyph(icon)]);
    this._englishMeanings=new Map(Array.from(cards.values(),card=>[card.ja,card]));
    return this._englishCards=cards;
  }
  englishCardRow(cards,heading,active=-1){
    if(!cards.length||cards.length>4||!cards.every(Boolean))return null;
    const {h,rect,text,ink}=this.readingArt(),step=Math.min(112,350/cards.length),size=step-8;
    const art=cards.map(({art},i)=>{
      const cx=180+(i-(cards.length-1)/2)*step,focus=i===active;
      return h('g',{'data-card':i,transform:'translate('+(cx-size/2)+' 5) scale('+size/100+')'},
        rect(0,0,100,100,focus?'#fff0bb':'#f3faff',focus?'#ad5317':'#8eb7ce',focus?4:2,14),
        h('g',{transform:'translate(6 5) scale(.88)'},...art));
    });
    const title=heading||cards.map(card=>card.ja).join('、');
    if(heading)art.push(text(180,size+30,heading,ink,Math.min(21,332/(heading.length-.39*(heading.match(/[A-Za-z ]/g)||[]).length))));
    return h('svg',{viewBox:'0 0 360 '+(size+(heading?40:10)),role:'img','data-diagram':'english-cards',
      'aria-label':title+(active>=0?'。'+(active+1)+'まいめ':''),strokeLinejoin:'round',strokeLinecap:'round',focusable:'false'},...art);
  }
  englishWordScene(q,worked,active=-1){
    const cards=this.englishPictureCards(),p=q.prompt;
    // English-to-Japanese quizzes show ALL options in their existing shuffled order.
    // A lone picture or a correct-choice highlight would solve the question.
    const fromEnglish=p.startsWith('英語「'),word=p.match(/「([^」]+)」/)?.[1];
    const byJapanese=value=>this._englishMeanings.get(value);
    if(!worked&&fromEnglish){
      if(!Array.isArray(q.choices)||q.choices.length!==4)return null;
      return this.englishCardRow(q.choices.map(byJapanese),'',active);
    }
    const card=fromEnglish?cards.get(word):byJapanese(word);
    if(!card)return null;
    return this.englishCardRow([card],worked?card.en+'　'+card.ja:'');
  }
  englishSceneDiagram(q,worked,focus=0){
    if(q.topic!=='eigo'||typeof q.prompt!=='string'||q.skill==='read-location')return null;
    const p=q.prompt,skill=q.skill;
    if(['animal-word','item-word','body-word','color-word','number-word','food-word'].includes(skill))
      return this.englishWordScene(q,worked);
    if(['color-and-item','number-and-item','count-and-name'].includes(skill)){
      const en=/りんご/.test(p)?'apple':/かばん/.test(p)?'bag':/うさぎ/.test(p)?'rabbit':/いぬ/.test(p)?'dog':
        /ねこ/.test(p)?'cat':/えんぴつ/.test(p)?'pencil':/ペン/.test(p)?'pen':null;
      const n=+(p.match(/([1-4])(?:ひき|びき|本|こ)/)?.[1]||1);
      return en?this.englishCardRow(Array(n).fill(this.englishPictureCards().get(en)),worked?q.answer:''):null;
    }
    if(skill==='request-number'){
      const n=p.match(/(\d+)(まい|本)/)?.[1];
      const card=Array.from(this.englishPictureCards().values()).find(card=>card.ja===n);
      return card?this.englishCardRow([card],worked?q.answer:''):null;
    }
    const exchange=/^A: (.+?)\s+B: ([^　]+)/.exec(p);
    if(exchange&&exchange.slice(1).every(line=>line.length<=58)){
      const [left,right]=exchange.slice(1).map(line=>line==='□'?(worked?q.answer:'？'):line);
      return this.englishConversation(p,left,right,focus);
    }
    const dialogue=['greet-scene','greet-and-ask','courtesy','ask-profile','ask-from-answer','request-color','request-food',
      'say-like','say-have','say-mine','say-can','reply-age','reply-preference','reply-ability','reply-detail',
      'time-greeting','polite-response','meet-and-part','ask-preference','ask-and-tell-time','how-are-you','ask-for-number',
      'weather','do-you-like','state-preference','directions','can-question','question-word','birthday','how-many',
      'follow-up-question','ask-why','ask-when','ask-to-clarify','show-interest'];
    if(!dialogue.includes(skill)||p.includes('手紙'))return null;
    const quoted=p.startsWith('英語「');
    // In a translation task the illustration of the referent belongs in feedback.
    if(quoted&&!worked)return null;
    const given=quoted?p.match(/「([^」]+)」/)?.[1]:p.match(/[A-Z][A-Za-z ',’-]*[?!.]/)?.[0];
    const answer=worked?q.answer:'？';
    if(quoted)return this.englishConversation(p,'',given,focus);
    const reverse=skill==='ask-from-answer';
    const first=reverse?answer:given||'',second=reverse?given:answer;
    return this.englishConversation(p,first,second,focus);
  }
  englishConversation(prompt,first,second,focus){
    if(typeof prompt!=='string'||typeof second!=='string'||!second||first?.length>65||second.length>65)return null;
    const {h,rect,text,path,stamp,dot,ink}=this.readingArt();
    // Fit each utterance independently. Longer lines wrap at word boundaries.
    const wrap=(s,n)=>{
      const lines=[];
      for(const word of s.split(' ')){
        if(!lines.length||lines.at(-1).length+1+word.length>n)lines.push(word);
        else lines[lines.length-1]+=' '+word;
      }
      return lines;
    };
    const a=first?wrap(first,16):[],b=wrap(second,first?16:32);
    const top=Math.max(a.length,b.length)*19+15,lower=top+118;
    const night=/ねる|おやすみ|[Gg]ood night|[Gg]ood evening/.test(prompt),evening=/夕方|学校の帰り/.test(prompt);
    const layers=[rect(2,2,356,lower-4,night?'#364b75':evening?'#ffe1b3':'#e7f6ff','none',0,14),
      rect(2,lower-32,356,30,night?'#899598':'#cde9c2','none',0,12)];
    const description=[];
    const part=(key,x,y,size)=>{
      layers.push(stamp(key,x,y,size));
      description.push(this.readingArt().names[key]);
    };
    const words=this.englishPictureCards();
    const item=(en,x,y,size)=>{
      const card=words.get(en);
      if(!card)return;
      description.push(card.ja);
      layers.push(h('g',{transform:'translate('+(x-size/2)+' '+(y-size/2)+') scale('+size/100+')'},...card.art));
    };
    const y=top+59;
    if(night){
      part('moon',180,y,64);part('star',218,y-22,29);part('star',138,y+15,19);
    }else{
      const clue=[
        [/朝ごはんで、ぎゅうにゅう|牛乳|milk/i,'milk'],[/犬|いぬ|\bdogs?\b/i,'dog'],[/ねこ|\bcats?\b/i,'cat'],
        [/バナナ|\bbananas?\b/i,'banana'],[/りんご|\bapples?\b/i,'apple'],[/かばん|\bbag\b/i,'bag'],
        [/おひるに ごはん/,'rice'],[/本を|本が|の 本|\bbooks?\b/i,'book'],[/ぼうし/,'cap'],
        [/あおい 色|あおが|青が|\bblue\b/i,'blue'],[/きいろ/,'yellow'],[/みどり/,'green'],[/ペン|\bpen\b/i,'pen'],
        [/サッカー|ボール|soccer/i,'ball'],[/誕生日|\bbirthday\b/i,'cake'],
        [/あさ|朝|晴れ|morning/i,'sun'],[/夕方|午後/,'sun'],[/うさぎ|\brabbit\b/i,'rabbit'],
        [/およげ|\bswim\b/i,'swim'],[/うたえ|\bsing\b/i,'sing'],[/おどれ|\bdance\b/i,'dance'],
        [/走れ/,'run'],[/ジャンプ|\bjump\b/i,'jump'],[/\bball\b/i,'ball'],[/\bcap\b/i,'cap'],[/えんぴつ|\bpencils?\b/i,'pencil']
      ].find(([pattern])=>pattern.test(prompt))?.[1];
      if(/7時です|9時です/.test(prompt)){
        description.push(/7時です/.test(prompt)?'7時':'9時');
        layers.push(dot(180,y,36,'white',ink,3),path('M180 '+(y-28)+'V'+y+(/7時です/.test(prompt)?'l-10 17':'h-20'),'none',ink,5));
      }else if(/まっすぐ進|右を向/.test(prompt)){
        description.push(/まっすぐ進/.test(prompt)?'まっすぐ':'右へ');
        layers.push(path(/まっすぐ進/.test(prompt)?'M180 '+(y+25)+'v-50l-15 15m15 -15l15 15':
          'M156 '+(y+25)+'v-30h50l-15 -15m15 15l-15 15','none','#147984',8));
      }else if(/How many (books|pencils)/i.test(prompt)&&/2本です|five books/.test(prompt+' '+second)){
        const count=/2本です/.test(prompt)?2:5;
        for(let i=0;i<count;i++)item(count===2?'pencil':'book',180+(i-(count-1)/2)*27,y,27);
      }else if(clue&&words.has(clue))item(clue,180,y,72);
      else if(/好きな色|color/i.test(prompt))['red','blue','yellow'].forEach((id,i)=>item(id,141+39*i,y,41));
      else if(/おなか/.test(prompt))part('plate',180,y,76);
      else if(/何時|時計|時こく|what time/i.test(prompt)){
        layers.push(dot(180,y,34,'#fff',ink,3),text(180,y+10,'？',ink,30));
        description.push('時こくを きく');
      }
      else if(/なまえ|名まえ|name/i.test(prompt)){
        layers.push(rect(145,y-22,70,48,'white',ink,3,6),rect(146,y-21,68,13,'#2a8298'),text(180,y+17,'？',ink,25));
        description.push('なふだ');
      }
      else if(/何さい|なんさい|年を|old are you/i.test(prompt))item('cake',180,y,68);
      else if(/ねむい/.test(prompt))layers.push(text(180,y+8,'Z z z',ink,25));
      else if(/天気/.test(prompt)){part('sun',160,y-6,55);part('cloud',199,y+9,65);}
      else if(/テニス|tennis/i.test(prompt))layers.push(dot(180,y,27,'#c9e85d',ink),path('M155 '+(y-8)+'q40 0 34 32','none','white',5));
      else if(/友だち|学校|はじめて|school|あいさつ/.test(prompt))part('schoolHouse',180,y,83);
      else part('tree',180,y,83);
    }
    const wave=/おはよう|あいさつ|またね|(^|\b)(Hello|Good morning|Goodbye|See you)/i.test(prompt);
    const apology=/ごめん|sorry/i.test(prompt);
    const bubble=(lines,cx,tail,w,color)=>{
      if(!lines.length)return;
      layers.push(rect(cx-w/2,5,w,top-5,'white',color,2.4,12),
        path('M'+(tail-8)+' '+(top-2)+'l8 14 10 -14','white',color,2),
        rect(tail-6,top-4,14,4,'white'));
      lines.forEach((line,i)=>layers.push(text(cx,top/2+8+19*(i-(lines.length-1)/2),line,color,line==='？'?22:16)));
    };
    for(const [i,x] of [74,286].entries()){
      if(focus===i+1)layers.push(dot(x,y+4,50,'#fff2ba','#cf7e14',3));
      const pose=apology&&i===1?'worry':wave?'wave':i===0&&first||i===1&&second!=='？'?'talk':'smile';
      layers.push(stamp((i?'friend.':'child.')+pose,x,y+5,99,!!i));
    }
    bubble(a,91,74,168,'#245987');
    bubble(b,first?269:180,286,first?168:344,'#086956');
    description.push((first?'ひだりの こ「'+first+'」。':'')+'みぎの こ「'+second+'」');
    if(focus)description.push(focus===1?'ひだりの こに ちゅうもく':'みぎの こに ちゅうもく');
    return h('svg',{viewBox:'0 0 360 '+lower,role:'img',focusable:'false','aria-label':description.join('。'),
      'data-diagram':'english-talk',strokeLinejoin:'round',strokeLinecap:'round'},...layers);
  }
  englishSceneActivity(q,step){
    if(q.topic!=='eigo'||typeof q.prompt!=='string'||!Number.isInteger(step)||step<0)return null;
    if(/^(animal|item|body|color|number|food)-word$/.test(q.skill)&&q.prompt.startsWith('英語「')){
      if(step>3)return null;
      const visual=this.englishWordScene(q,false,step);
      return visual?{title:'えを みくらべよう',visual,guide:'ひとつずつ ゆびで さして、えいごで いってみよう。',
        actions:[0,1,2,3].map(i=>({label:(i+1)+'まいめ',step:i,selected:i===step}))}:null;
    }
    if(step>1)return null;
    const visual=this.englishSceneDiagram(q,false,step+1);
    if(visual?.props?.['data-diagram']!=='english-talk')return null;
    return {title:'ふたりで はなそう',visual,guide:step?'みぎの こに なって、えいごで はなそう。':'ひだりの こに なって、あいてに こえを かけよう。',
      actions:[{label:'ひだりの こ',step:0,selected:step===0},{label:'みぎの こ',step:1,selected:step===1}]};
  }
  drillEnglishScene(d,q,reflection){
    if(!q||!reflection&&(d.echo||!d.hint&&!d.revealed))return null;
    const worked=reflection||d.revealed;
    if(d.id==='talk'){
      const diagram=this.englishConversation(q.text,q.text,worked?q.ans:'？',0);
      return diagram?{diagram}:null;
    }
    if(!['picture','spell','listen'].includes(d.id)||!worked)return null;
    const card=this.englishPictureCards().get(q.speech);
    if(!card)return null;
    // The elementary vocabulary card for orange teaches the colour. The
    // standalone word bank instead uses orange for the fruit.
    const picture=q.speech==='orange'?{...card,ja:q.sub,art:[this.readingArt().stamp('orange')]}:card;
    return {diagram:this.englishCardRow([picture],q.speech+'　'+q.sub)};
  }
""";
}
