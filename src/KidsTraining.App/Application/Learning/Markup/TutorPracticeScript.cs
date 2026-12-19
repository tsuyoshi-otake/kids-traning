namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string TutorPracticeScript = """
  tutorPractice(q,excluded=[]){
    const lesson=this.tutorPracticePlan(q);
    if(!lesson)return null;
    const unit=this.curriculumUnit(q.unitId);
    if(!unit||unit.grade!==q.grade||unit.topicId!==q.topic)return null;
    if(q.isClock){
      const check=this.tutorClockCheck(q,excluded.length+1);
      return check?{lesson,check}:null;
    }
    const key=text=>String(text).normalize('NFKC').replace(/\s+/g,'');
    const used=new Set([q.prompt,...excluded].map(key)),skill=this.practiceSkill(q);
    // Generate a sibling without allocating a session question, recording a
    // fingerprint or normalizing the learner's live progress in place.
    const profile=this.ensureLearningProfile({grade:q.grade,mastery:{}});
    const learner=this.state.profiles?.[this.state.profileIdx];
    for(const [id,stat] of Object.entries(learner?.unitStats||{})){
      if(profile.unitStats[id]&&(stat.masteredAt||stat.retentionStartedAt)){
        profile.unitStats[id].masteredAt=stat.masteredAt||stat.retentionStartedAt;
      }
    }
    const focus=this.practiceCode(q),bank=unit.generatorKey==='curriculum-bank'
      ?this.shuffle(this.curriculumBankPool(unit,q.difficulty)):null;
    for(let i=0;i<(bank?bank.length:24);i++){
      const other=this.genFor(q.unitId,profile,q.difficulty,bank?.[i],focus);
      if(other.grade!==q.grade||other.unitId!==q.unitId||other.difficulty!==q.difficulty||
        other.mode!==q.mode||this.practiceSkill(other)!==skill||used.has(key(other.prompt))||
        key(other.answer)===key(q.answer))continue;
      const check=this.tutorPracticePlan(other);
      if(check)return {lesson,check};
    }
    // A sparse bank can still teach the original. Without a fresh problem
    // the session finishes in review, never as an independent success.
    return {lesson,check:null};
  }
  tutorPracticePlan(q){
    if(!q?.prompt||!q.unitId||q.answer==null||q.diagram||q.figure||q.display||q.readingTarget||
      q.punctuation||q.isTape||q.isChart||q.speakChoices)return null;
    if(q.isClock)return this.tutorClockPlan(q);
    if(!['story','dokkai','goi','bun'].includes(q.topic))return null;
    const answer=String(q.answer),choices=q.mode==='choices'?q.choices?.map(String):undefined;
    if(q.mode!=='num'&&!choices?.includes(answer))return null;
    const skill=this.practiceSkill(q);
    if(!skill)return null;
    const path=q.topic==='story'?this.tutorStoryPath(q,skill):this.tutorLanguagePath(q,skill);
    if(!path)return null;
    const [first,last]=path;
    return {prompt:q.prompt,answer,choices,original:q,steps:[first,{...last,expected:answer,choices}]};
  }
  tutorClockCheck(q,variant){
    // The dial, not the printed prompt, distinguishes clock questions.
    // Keep half hours and individual ticks at the same level of precision.
    if(variant>3)return null;
    const h=(q.h-1+variant*3)%12+1;
    let m=q.m;
    if(m%5)m=5+(m-5+variant*10)%55;
    else if(m&&m!==30){
      const minutes=this.clockMinutes(q.ask);
      m=minutes[(minutes.indexOf(m)+variant)%minutes.length];
    }
    return this.tutorClockPlan({...this.clockReadingQuestion(h,m,q.ask),
      grade:q.grade,unitId:q.unitId,difficulty:q.difficulty});
  }
  tutorClockPlan(q){
    const {h,m,ask,prompt,answer,choices}=q;
    if(q.topic!=='clock'||q.mode!=='choices'||!Array.isArray(choices)||!choices.includes(answer)||
       !Number.isInteger(h)||h<1||h>12||!Number.isInteger(m)||m<0||m>59||
       !['hour','minute','both'].includes(ask)||(ask==='hour')!==(m===0)||
       answer!==this.clockReadingAnswer(h,m,ask))return null;
    const visual=React.createElement('div',{className:'kt-tutor-clock',role:'img',
      'aria-label':this.clockHandDescription(q)},this.clockDiagram(q,false));
    const steps=[];
    if(ask==='both'){
      const next=h%12+1;
      steps.push({say:'みじかい はりを みよう。「じ」は いくつかな？',
        help:'ふたつの すうじの あいだなら、もう すぎた ほうを よむよ。',
        expected:h+'じ',choices:(h%2?[h,next]:[next,h]).map(n=>n+'じ'),visual});
    }else{
      const hour=ask==='hour';
      steps.push({say:(hour?'「じ」':'「ふん」')+'を よむのは どちらの はり？',
        help:'みじかい はりは「じ」、ながい はりは「ふん」を あらわすよ。',
        expected:hour?'みじかい はり':'ながい はり',choices:['みじかい はり','ながい はり'],visual});
    }
    steps.push({say:ask==='hour'?'みじかい はりは どの すうじを さしているかな？':
      'ながい はりを みよう。12から みぎまわりに かぞえてみよう。'+prompt,
      help:ask==='hour'?'ながい はりが 12なら、ちょうどの じこくだよ。':
        'すうじ ひとつぶんで 5ふんだよ。'+(m%5?'その あとの ちいさい めもりは 1ぷんずつ たそう。':'12を 0として、5ふんずつ かぞえてみよう。'),
      expected:answer,choices,visual});
    return {prompt,original:q,answer,choices,steps,questionVisual:visual,practiceKey:h+':'+m};
  }
  tutorClueMap(...cards){
    const e=React.createElement;
    return e('div',{style:{display:'flex',alignItems:'center',gap:6,width:'100%',maxWidth:550,margin:'auto'}},
      ...cards.map(([label,value],i)=>e('div',{key:i,style:{flex:'1 1 0',minWidth:0,
        background:i===cards.length-1?'#fff2ce':'#e2f2fc',color:'#163c55',
        borderRadius:14,padding:'9px 5px',textAlign:'center',overflowWrap:'anywhere',lineHeight:1.5}},
        e('div',{style:{fontSize:16}},label),
        e('strong',{style:{fontSize:22}},String(value)))));
  }
  tutorStoryPath(q,skill){
    const numbers=(q.prompt.normalize('NFKC').match(/\d+/g)||[]).map(Number);
    const [a,b,c]=numbers,result=Number(q.answer),map=(...cards)=>this.tutorClueMap(...cards);
    if(numbers.length<2)return null;
    if(skill==='type-story-change-money'&&numbers.length===3){
      const [x,y,paid]=numbers.sort((x,y)=>x-y);
      if(paid-x-y!==result)return null;
      return [
        {say:'ふたつの ねだんを あわせると、なんえん？',expected:String(x+y),
          help:'かった ものの ねだんを ふたつ たそう。',visual:map(['ねだん',x+'円'],['ねだん',y+'円'],['あわせて','？円'])},
        {say:'はらった おかねから、あわせた ねだんを ひこう。いくら のこる？',
          help:'はらった おかねは、ねだんと おつりに わかれるよ。',visual:map(['はらった',paid+'円'],['ねだん',x+y+'円'],['のこり','？円'])}
      ];
    }
    if(numbers.length===3&&((skill==='type-story-two-changes'&&a-b+c===result)||
      (skill==='remaining'&&a+b-c===result))){
      const add=skill==='remaining',middle=add?a+b:a-b;
      return [
        {say:'はじめに '+(add?'ふえた':'へった')+' あとは いくつ？',expected:String(middle),
          help:'さいごの できごとは あとで かんがえよう。',visual:map(['はじめ',a],[add?'ふえた':'へった',b],['ここまで','？'])},
        {say:'つぎに '+(add?'へった':'ふえた')+' ぶんも かんがえると、いくつ？',
          help:add?'さっきの かずから つかった ぶんを ひこう。':'さっきの かずに きた ぶんを たそう。',
          visual:map(['さっき',middle],[add?'へった':'ふえた',c],['さいご','？'])}
      ];
    }
    if(skill==='type-story-reverse-changes'&&numbers.length===3&&c-b+a===result){
      return [
        {say:'さいごから もどろう。のる すぐ まえは なんにん？',expected:String(c-b),
          help:'いまの にんずうから のった ひとを ひこう。',visual:map(['のる まえ','？人'],['のった',b+'人'],['いま',c+'人'])},
        {say:'もう ひとつ もどろう。おりる まえは なんにん？',
          help:'おりた ひとを もういちど のせよう。',visual:map(['はじめ','？人'],['おりた',a+'人'],['おりた あと',c-b+'人'])}
      ];
    }
    if(skill==='type-story-share-after'&&(numbers.length===3||numbers.length===4&&numbers[3]===1)&&(a-b)/c===result){
      return [
        {say:'みんなに わける ぶんだけで、いくつ？',expected:String(a-b),
          help:'ぜんぶから、わけない ぶんを ひこう。',visual:map(['ぜんぶ',a],['わけない',b],['わける','？'])},
        {say:'おなじ かずずつ わけると、ひとりぶんは いくつ？',
          help:'わける かずを にんずうで わろう。',visual:map(['わける',a-b],['にんずう',c+'人'],['ひとりぶん','？'])}
      ];
    }
    if(skill==='type-story-product-left'){
      const [x,y,taken]=numbers.length===4&&a===1?numbers.slice(1):numbers;
      if(x*y-taken!==result)return null;
      return [
        {say:'ひとつぶんと いくつぶんを みつけよう。ぜんぶで いくつ？',expected:String(x*y),
          help:'おなじ かずずつ ある ときは かけざんを つかおう。',visual:map(['かず',x],['かず',y],['ぜんぶ','？'])},
        {say:'ぜんぶから、つかわない ぶんを ひくと いくつ？',
          help:'さっき もとめた ぜんぶの かずから ひこう。',visual:map(['ぜんぶ',x*y],['ひく',taken],['のこり','？'])}
      ];
    }
    if(skill==='multiply-expression'&&a===1&&q.answer===b+'×'+c){
      return [
        {say:'ひとさらに いくつずつ ある？',expected:String(b),
          help:'「ずつ」の まえの かずを みよう。',visual:map(['ひとさら','？'],['さらの かず',c])},
        {say:'ひとさらの かずが なんさらぶん？ あう しきを えらぼう。',
          help:'ひとさらの かずに、さらの かずを かけよう。',visual:map(['ひとさら',b],['さらの かず',c],['しき','？'])}
      ];
    }
    if(numbers.length!==2||a<=0||b<=0)return null;
    if(skill==='add-expression'||skill==='subtract-expression'){
      const add=skill==='add-expression';
      if(q.answer!==a+(add?'＋':'−')+b)return null;
      return [
        {say:'はじめの かずは どう かわる？',expected:add?'ふえる':'へる',choices:['ふえる','へる'],
          help:'さいごは はじめより おおくなるかな、すくなくなるかな？',
          visual:map(['はじめ',a],['かわる ぶん',b],['さいご','？'])},
        {say:'この おはなしに あう しきは どれ？',
          help:add?'ふえる ときは たしざんだよ。':'へる ときは ひきざんだよ。',
          visual:map(['はじめ',a],[add?'ふえる':'へる',b],['しき','？'])}
      ];
    }
    if((skill==='missing-factor'&&b/a===result)||(skill==='missing-addend'&&b-a===result)){
      const factor=skill==='missing-factor';
      return [
        {say:'しかくを もとめるには、どの けいさんで もどせば いい？',
          expected:factor?'わりざん':'ひきざん',choices:['ひきざん','わりざん'],
          help:'さいしょに した けいさんの ぎゃくを かんがえよう。',
          visual:map(['はじめ','□'],['した こと',(factor?'× ':'＋ ')+a],['けっか',b])},
        {say:'けっかの かずから もどろう。しかくは いくつ？',
          help:'もとの しきに いれて、たしかめよう。',visual:map(['けっか',b],['もどす',(factor?'÷ ':'− ')+a],['はじめ','□'])}
      ];
    }
    const plus=a+b===result,minus=Math.abs(a-b)===result;
    if(!(plus||minus)||!['total','remaining','difference','type-story-join','type-story-combine',
      'type-story-tens','type-story-shortage','type-story-compare','type-story-inverse-compare'].includes(skill))return null;
    const x=plus?a:Math.max(a,b),y=plus?b:Math.min(a,b);
    const e=React.createElement,bar=(value,size,color)=>e('strong',{style:{flex:size+' 1 0',minWidth:36,
      padding:'6px 0',background:color,borderRadius:8,textAlign:'center'}},value);
    const visual=e('div',{style:{width:'100%',maxWidth:460,margin:'auto',color:'#163c55',fontSize:22}},
      e('div',{style:{display:'flex',marginBottom:4}},bar(plus?'？':x,1,'#dbe8ff')),
      e('div',{style:{display:'flex',gap:3}},bar(y,y,'#cff4df'),bar(plus?x:'？',plus?x:result,'#ffedc0')));
    return [
      {say:'ずの はてなを だすには、どの けいさんを つかう？',
        expected:plus?'たしざん':'ひきざん',choices:['たしざん','ひきざん'],
        help:'うえは ぜんぶの かず。したは ふたつに わけた かずだよ。',visual},
      {say:plus?'ふたつを あわせると いくつ？':'ぜんぶから わかっている ぶんを ひくと いくつ？',
        help:'ずの はてなを もとめよう。',visual:map(['しき',x+(plus?' ＋ ':' − ')+y],['こたえ','？'])}
    ];
  }
  tutorLanguagePath(q,skill){
    const map=(...cards)=>this.tutorClueMap(...cards);
    if(q.topic==='dokkai'){
      const parts=q.prompt.split('もんだい：');
      if(parts.length!==2||!parts[0].trim())return null;
      const passage=parts[0].trim(),task=parts[1].trim();
      const word=task.match(/^([ぁ-んァ-ン一-龠]{2,8}?)(?:は|が|の|を|に|や)/)?.[1];
      const stops=this.readingPunctuation(passage)?.stops||[];
      if(skill==='read-details'&&word&&word!==q.answer&&stops.length>=2&&stops.length<=4&&
        stops.at(-1)===passage.length&&passage.length<=84){
        const sentences=stops.map((end,i)=>passage.slice(stops[i-1]||0,end).trim());
        const matches=sentences.filter(s=>s.includes(word));
        if(matches.length===1){
          const e=React.createElement,index=sentences.indexOf(matches[0]);
          const lines=highlight=>e('div',{style:{maxWidth:540,margin:'auto',fontSize:17,lineHeight:1.55,textAlign:'left'}},
            ...sentences.map((s,i)=>e('div',{key:i,style:{padding:'3px 6px',marginBottom:3,borderRadius:8,
              background:highlight&&i===index?'#ffedc0':'#e2f2fc',color:'#163c55'}},(i+1)+'　'+s)));
          return [
            {say:'「'+word+'」が でてくるのは なんばんめの ぶん？',expected:String(index+1),
              choices:sentences.map((s,i)=>String(i+1)),help:'おなじ ことばを うえから さがしてみよう。',visual:lines(false)},
            {say:'みつけた ぶんを よんで、こたえを えらぼう。',help:'「'+word+'」の まわりの ことばを みよう。',visual:lines(true)}
          ];
        }
      }
      // Work from the question alone. The passage can mention unrelated
      // locations, people or feelings, all valid distractors.
      const clues=[
        [/どうして|なぜ|わけ|理由/,'わけ','ばしょ','できごとの まえに なにが あったかな？'],
        [/きもち|気もち|気持ち/,'こころ','じかん','いった ことばや、かおの ようすに ちゅうもくしよう。'],
        [/どこ|どちらの 場所/,'ばしょ','じかん','「で」や「に」の まえに、ばしょを あらわす ことばが あるかな？'],
        [/いつ|なんじ|何時/,'じかん','ひと','ときを あらわす ことばを さがそう。'],
        [/だれ|誰/,'ひと','じかん','だれが その ことを したのかな？'],
        [/なんこ|いくつ|なんまい|何個|何人/,'かず','ばしょ','かぞえる ことばの まえを みよう。'],
        [/さきに|はじめに|つぎに|さいごに/,'じゅんばん','ばしょ','おきた ことを じゅんばんに いってみよう。']
      ];
      const row=clues.find(([pattern])=>pattern.test(task));
      if(!row)return null;
      const [pattern,target,other,hint]=row,cue=task.match(pattern)[0];
      const choices=[target,other].sort();
      return [
        {say:'「'+cue+'」と きかれたら、なにを さがす？',expected:target,choices,
          help:'こたえの かわりに、ふたつの ことばを いれて よんでみよう。',
          visual:map(['きかれた ことば',cue],['さがす もの','？'])},
        {say:'おはなしに もどって、こたえを えらぼう。',help:hint,
          visual:map(['きかれた ことば',cue],['さがす もの',target],['こたえ','？'])}
      ];
    }
    if(skill==='主語'||skill==='述語'){
      const subject=skill==='主語';
      const [who,what]=q.prompt.includes('ねこ')||['ねこが','ねむる'].includes(q.answer)
        ?['とりが','とぶ']:['ねこが','ねむる'];
      if([who,what].includes(q.answer))return null;
      const focus=subject?'なにが':'どうする';
      return [
        {say:'れいを みよう。'+who+' '+what+'。「'+focus+'」に あたるのは どっち？',
          expected:subject?who:what,choices:[who,what],help:'ふたつに わけて、こえに だしてみよう。',
          visual:map(['まえ',who],['うしろ',what],['さがす ところ',focus])},
        {say:'もとの ぶんでも、さがしてみよう。',
          help:subject?'だれが、なにが、に あたる ところを みよう。':'どうする、どんなだ、なんだ、に あたる ところを みよう。',
          visual:map(['さっきの れい',subject?who:what],[subject?'しゅご':'じゅつご','？'])}
      ];
    }
    if(skill==='はんたい'){
      const [word,opposite,other]=/おおきい|ちいさい|大きい|小さい/.test(q.prompt)
        ?['ながい','みじかい','ほそい']:['おおきい','ちいさい','あかい'];
      if([word,opposite,other].includes(q.answer))return null;
      return [
        {say:'れいを みよう。「'+word+'」の はんたいは どっち？',expected:opposite,choices:[other,opposite],
          help:'おなじ ものの おなじ ところを くらべよう。',visual:map(['ことば',word],['はんたい','？'])},
        {say:'もとの ことばの はんたいは どれ？',help:'おなじ ところを くらべて、ぎゃくの いみの ことばを えらぼう。',
          visual:map(['れい',word],['はんたい',opposite])}
      ];
    }
    return null;
  }
""";
}
