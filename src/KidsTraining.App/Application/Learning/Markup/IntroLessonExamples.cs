namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Standalone examples use separate numbers and scenes from the exercise.
    // For authored banks, the existing diagram and explanation stay together.
    private const string IntroLessonExamples = """

  introLessonExample(unit,q){
    // Some examples are generated. Keep one per question, so that a redraw or
    // the example button never swaps it.
    const kept=this._lessonExamples||(this._lessonExamples=new WeakMap());
    if(!kept.has(q))kept.set(q,this.chooseLessonExample(unit,q));
    return kept.get(q);
  }
  // `kind` names what the example teaches. It is absent when only a general
  // introduction to the unit is available.
  chooseLessonExample(unit,q){
    const grade=unit.grade,topic=unit.topicId;
    const norm=value=>String(value??'').normalize('NFKC').replace(/[\s。?]/g,'').toLowerCase();
    const answer=norm(q.answer),prompt=norm(q.prompt);
    const card=(prompt,flow,why,result,diagram=null,voice='')=>({prompt,flow,why,result,diagram,voice});
    if(unit.generatorKey==='curriculum-bank'){
      // No genFor, randomness, or question registration here. In particular,
      // opening the same model twice must not consume another quiz question.
      const skill=this.practiceSkill(q);
      let best=null,bestScore=-1;
      for(const item of unit.questions){
        if(item.stage!==q.difficulty||norm(item.prompt)===prompt||norm(item.answer)===answer)continue;
        const sameSkill=this.practiceSkill({...item,topic,grade,difficulty:item.stage})===skill;
        const score=(sameSkill?6:0)+(item.figure||item.diagram?3:0)+(item.prompt.length<=80?1:0);
        if(score>bestScore){bestScore=score;best=item;}
      }
      if(bestScore<6){
        const worked=this.lessonBySkill(skill,card);
        if(worked)return {...worked,kind:skill};
      }
      if(best){
        const kind=bestScore<6?'':skill;
        if(grade>=10){
          const diagram=this.workedDiagram({...best,grade,unitId:unit.id,topic});
          return {...card(best.prompt,this.highSchoolFocus(unit),best.explanation,'例題の答え　'+best.answer,diagram),kind};
        }
        const focus=this.lessonFocus(unit);
        const diagram=this.workedDiagram({...best,grade,topic});
        return {...card(best.prompt,focus,best.explanation,'この れいの こたえは「'+best.answer+'」。',diagram),kind};
      }
    }
    const kind=this.lessonKind(q);
    if(this.lessonTeaches(grade,topic,kind))return {...this.lessonByTopic(unit,q,card),kind};
    const worked=this.lessonByKind(q,kind,card)||this.lessonBySibling(q,kind,card);
    return worked?{...worked,kind}:this.lessonByTopic(unit,q,card);
  }
  lessonTeaches(grade,topic,kind){
    // Kinds that the examples in lessonByTopic really demonstrate.
    switch(topic){
      case 'story':case 'measure':case 'groups':case 'mul':case 'div':case 'order':case 'frac':case 'keyboard':return true;
      case 'kazu':return /^type-(left-right|number-line(-big)?)$/.test(kind)||(grade===1?kind==='count':['place-value','type-place-4digit'].includes(kind));
      case 'add':case 'sub':return kind==='plain'||kind==='regroup';
      case 'shape':return !['solid','type-shape-side-lengths','type-shape-right-angles'].includes(kind);
      case 'clock':return !['type-weekday','time-units','minute'].includes(kind);
      case 'money':return kind==='coin-total';
      case 'chart':return kind==='chart-extreme';
      case 'soroban':return kind==='type-soroban-read';
      case 'moji':return ['hiragana','katakana','type-kotoba'].includes(kind);
      case 'bun':return kind==='particle'||kind.startsWith('sign-');
      case 'kokugo':return kind==='kanji-reading';
      case 'goi':return kind===[null,'type-counter','なかま','じてん'][grade];
      case 'dokkai':return kind==='read-details';
      default:return false;
    }
  }
  lessonBySibling(q,kind,card){
    const text=value=>String(value).normalize('NFKC').replace(/\s+/g,'');
    // The same words are fine when the picture asks for something else.
    const other=this.siblingQuestion(q,item=>this.lessonKind(item)===kind&&
      (text(item.prompt)!==text(q.prompt)||!!this.unitReviewVisual(item)),kind===this.practiceSkill(q)?this.practiceCode(q):'',1000);
    if(!other)return null;
    const choices=other.mode==='choices'?other.choices.map(String):[];
    return card(other.prompt,choices.join(choices.some(choice=>choice.length>8)?'\n':'　'),other.explanation,
      'この れいの こたえは「'+other.answer+'」。',other.soroban?this.lessonSoroban(Number(other.answer)):this.unitReviewVisual(other));
  }
  lessonByTopic(unit,q,card){
    const grade=unit.grade,topic=unit.topicId;
    const norm=value=>String(value??'').normalize('NFKC').replace(/[\s。?]/g,'').toLowerCase();
    const answer=norm(q.answer),prompt=norm(q.prompt);
    switch(topic){
      case 'kazu':{
        if(q.subtype==='number-line'||q.subtype==='number-line-big'){
          const step=q.subtype==='number-line'?10:1000,start=answer===String(step*4)?step*3:step*2;
          const missing=start+2*step;
          return card('すうちょくせんの □に はいる かずは？',start+' → '+(start+step)+' → □ → '+(start+3*step),
            'めもりの はばは おなじ。'+step+'ずつ ふえて いるね。','□は '+missing+'だよ。',
            this.earlyMathDiagram({subtype:q.subtype,visual:{start,step},answer:String(missing)},true));
        }
        if(q.subtype==='left-right'){
          const names=this.leftRightNames(),things=Object.keys(names).filter(id=>names[id]!==q.answer).slice(0,5);
          const visual={things,from:q.visual.from<0?-1:2,side:'ひだり'},result=names[things[this.leftRightTarget(visual)]];
          const place=(visual.from<0?'いちばん ':names[things[2]]+'の すぐ ')+'ひだりに あるのは ',ask=place+'どれ？';
          return card(ask,'← ひだり　　みぎ →','えに むかって、← の ほうが ひだり、→ の ほうが みぎだよ。',place+result+'だね。',
            this.earlyMathDiagram({subtype:'left-right',visual,answer:result},true),
            ask+'えに むかって、こちらが ひだり、はんたいが みぎだよ。'+place+result+'だね。');
        }
        if(grade===1){
          const n=answer==='5'?4:5;
          return card('いくつ あるかな？','●'.repeat(n-2)+'　●●','ひだりから ひとつずつ ゆびで さそう。','さいごに いった '+n+'が ぜんぶの かずだよ。',
            null,'まるは いくつ あるかな？ ひだりから ゆびで さして、'+(n===5?'いち、に、さん、し、ご。':'いち、に、さん、し。')+'さいごに いった '+n+'が ぜんぶの かずだよ。');
        }
        const step=grade===2?100:10000,groups=answer===String(3*step+4)?5:3;
        return card('まとまりと ばらを あわせよう。',step+'が '+groups+'こ|'+step*groups+' ＋ 4',
          step+'ずつ '+groups+'かい かぞえると '+step*groups+'。','ばらの 4こを たすと '+(step*groups+4)+'だよ。');
      }
      case 'story':return this.lessonStory(q,card);
      case 'add':case 'sub':case 'hissan':{
        const take=topic==='sub'||/[-−引]|のこり|のこった|つか[いうっ]|あげ[たま]|へった|ひく/.test(prompt);
        if(this.practiceSkill(q)==='regroup'){
          if(take){
            const b=answer==='7'?6:5;
            return card('12 から '+b+'を ひこう。','12 は 10 と 2|10 − '+b+' ＝ '+(10-b),
              '2からは ひけないね。10の ほうから ひいて、のこした 2を たそう。',(10-b)+' ＋ 2 ＝ '+(12-b)+' だよ。');
          }
          const b=answer==='13'?4:5;
          return card('8 に '+b+'を たそう。','8 ＋ 2 ＝ 10|のこりは '+(b-2),
            b+'を 2と '+(b-2)+'に わけて、さきに 10を つくろう。','10 ＋ '+(b-2)+' ＝ '+(8+b)+' だね。');
        }
        const tens=grade===1?0:grade===2?20:130;
        const start=tens+(take?7:2),other=answer===String(start+(take?-3:3))?2:3,result=start+(take?-other:other);
        const sum=start+(take?' − ':' ＋ ')+other;
        const question=sum+' は いくつ？';
        const flow=tens?sum+'|'+tens+' と '+(result-tens):take?'●'.repeat(result)+'　×'.repeat(other):'●●　＋　'+'●'.repeat(other);
        return card(question,flow,tens?'くらいを そろえるよ。まず いちの くらいから '+(take?'ひく':'たす')+'よ。':
          take?'とった ぶんに ばつを つけよう。のこりを かぞえるよ。':'ふえる ときは たしざん。まとめて かぞえるよ。',
          sum+' ＝ '+result+' だね。');
      }
      case 'clock':{
        if(q.visual?.delta){
          const forward=q.visual.delta>0,hour=Math.abs(q.visual.delta)===60;
          const h=q.visual.h===3?4:3,m=30,delta=(forward?1:-1)*(hour?60:10);
          const example=h+'時30分の '+(hour?'1時間':'10分')+(forward?'あと':'まえ')+'は？';
          const result=(hour?h+delta/60:h)+'時'+(hour?m:m+delta)+'分';
          return card(example,(hour?h:m)+(forward?' ＋ ':' − ')+(hour?'1':'10'),
            hour?'みじかい はりを ひとつ うごかそう。':'ながい はりを 5ふんずつ ふたつ うごかそう。',
            result+'に なるよ。',this.timeUnitDiagram({visual:{h,m,delta},prompt:example,answer:result},true));
        }
        if(q.visual?.total){
          const seconds=q.visual.unit==='秒',large=seconds?'分':'時間',small=seconds?'秒':'分';
          const rest=q.visual.total===80?30:20,total=60+rest;
          const reverse=prompt.includes('何時間'),parts='1'+large+rest+small;
          const example=reverse?total+small+' は 何時間何分？':parts+' は 何'+small+'？';
          const result=reverse?parts:total+small;
          return card(example,'60 ＋ '+rest+' ＝ '+total,'1'+large+'は 60'+small+'。60ずつ まとめよう。',
            result+'だね。',this.timeUnitDiagram({visual:{total,unit:small},prompt:example,answer:result},true));
        }
        if(q.interval){
          const same=q.subtype==='elapsed-minutes',hours=q.subtype==='elapsed-hours';
          const example=hours?'ごぜん 9じから ごご 1じまで なんじかん？':same?'2じ10ぷんから 2じ30ぷんまで なんぷん？':'2じ40ぷんから 3じ10ぷんまで なんぷん？';
          const interval=hours?{start:9,end:1}:same?{hour:2,start:10,end:30}:{hour:2,start:40,end:10};
          const result=hours?'4時間':same?'20分':'30分';
          return card(example,hours?'3 ＋ 1 ＝ 4':same?'30 − 10 ＝ 20':'20 ＋ 10 ＝ 30',
            hours?'おひるの 12じで わけよう。':same?'おわりの ふんから はじめの ふんを ひこう。':'3じ ちょうどで わけよう。',
            'あいだの じかんは '+result+'だよ。',this.intervalDiagram({interval,subtype:q.subtype,prompt:example,answer:result},true));
        }
        if(/分後|ふんご/.test(prompt)){
          const step=answer.includes('25')?10:15;
          return card('2じ10ぷんから '+step+(step===10?'ぷん':'ふん')+' たつと？','10 ＋ '+step+' ＝ '+(10+step),'ながい はりを 5ふんずつ すすめよう。',
            '2じ'+(10+step)+(step===10?'ぷん':'ふん')+'に なるね。',this.clockDiagram({h:2,m:10},true));
        }
        if(q.isClock&&q.m){
          const minute=answer.includes('20')?10:20;
          return card('ながい はりを よんでみよう。','12から 5ふんずつ|'+(minute===10?'5、10':'5、10、15、20'),
            'ながい はりは '+(minute/5)+'。12から '+(minute/5)+'つ すすんだよ。','みじかい はりは 4を すぎたので、4じ'+minute+'ぷんだよ。',this.clockDiagram({h:4,m:minute},true));
        }
        const hour=answer.includes('3')||prompt.includes('3じ')?5:3;
        return card('はりの ながさを みよう。','ながい はりは 12|みじかい はりは '+hour,
          'ながい はりが 12なら ちょうどの じこく。','みじかい はりが '+hour+'を さすので '+hour+'じ だよ。',this.clockDiagram({h:hour,m:0},true));
      }
      case 'shape':return this.lessonShape(q,grade,card);
      case 'measure':return this.lessonMeasure(q,grade,card);
      case 'money':
        return answer.includes('30')?card('10えんだまが 2まい。','⑩ ⑩|10 ＋ 10','10ずつ かぞえるよ。','あわせて 20えんだね。'):
          card('10えんだまが 3まい。','⑩ ⑩ ⑩|10 ＋ 10 ＋ 10','10ずつ かぞえるよ。','あわせて 30えんだね。');
      case 'groups':case 'mul':case 'div':return this.lessonGroups(q,card);
      case 'chart':return card('おおいのは どちら？','いぬ　■■■\nねこ　■■','いちばん ひだりを そろえて、ひとつずつ くらべるよ。','いぬの ほうが 1つ おおいね。');
      case 'order':return this.lessonOrder(q,card);
      case 'frac':return this.lessonFraction(q,card);
      case 'soroban':return card('そろばんで 6を つくろう。','上の たまは 5|下の たまは 1','まんなかの はりに よせた たまを かぞえるよ。','上を 1こ、下を 1こ よせると 5 ＋ 1 ＝ 6 だね。');
      case 'moji':
        if(prompt.includes('カタカナ'))return /あ|ア/.test(answer)?
          card('おなじ おとの もじだよ。','い　↔　イ','「いぬ」の はじめの おとは「い」だね。','カタカナで かくと「イ」だよ。'):
          card('おなじ おとの もじだよ。','あ　↔　ア','「あめ」の はじめの おとは「あ」だね。','カタカナで かくと「ア」だよ。');
        return card('ちいさい もじを みよう。','やま|おもちゃ','「やま」の「や」は おおきいね。','「ちゃ」の「ゃ」は ちいさく かいて、いっしょに よむよ。');
      case 'bun':
        if(q.punctuation?.kind==='range'||q.punctuation?.kind==='speech')
          return card('くまが「やった」と いいました。','くまが|「やった」|と いいました。','くまの こえで よむのは「やった」の ところだよ。','はなした ことばだけを かぎかっこで かこもう。');
        if(q.punctuation?.kind==='comma')
          return card('くだものを 3つ ならべて かこう。','なし、|みかん、|ぶどう','ひとつずつの あいだに「、」を いれるよ。','「なし、みかん、ぶどう」と かくと よみやすいね。');
        if(q.punctuation?.kind==='stop')
          return card('ふたつの ぶんに わけよう。','あさです。|おきました。','ひとつの ぶんの おわりに「。」を うつよ。','「あさです。」で ひとやすみ。つぎの ぶんに すすもう。');
        if(q.subtype==='particle-blank')
          return card('うみ（　） いく。「え」と よむ もじを いれよう。','わ → は\nお → を\nえ → へ','ことばの うしろに つく「わ」「お」「え」は、「は」「を」「へ」と かくよ。','「え」と よむから「へ」。「うみへ いく。」だよ。');
        return card('ことばの きれめを みよう。','きょう、|そらが はれた。','「きょう」の あとで すこし やすむと、よみやすいね。','ぶんの おわりに「。」を つけるよ。');
      case 'kokugo':{
        const pair=[null,['山','やま','山に のぼる。'],['道','みち','道を わたる。'],['橋','はし','橋を わたる。'],
          ['季節','きせつ','季節が かわる。'],['観察','かんさつ','花を 観察する。'],['展開','てんかい','物語が 展開する。']][grade];
        const [word,kana,sentence]=prompt.includes(pair[0])||prompt.includes(pair[1])||[pair[0],pair[1]].includes(answer)?['雨','あめ','雨が ふる。']:pair;
        return card('ぶんの なかで よんでみよう。',word+'|'+sentence,'まえや うしろの ことばと つなげるよ。','ここでの「'+word+'」の よみは「'+kana+'」だね。');
      }
      case 'goi':
        if(grade===1)return card('なにを かぞえるかな？','いぬ　🐕🐕|にひき','どうぶつには「ひき」を つかうことが あるよ。','いぬが 2ひき。にひき と よむよ。');
        if(grade===3)return card('じてんの じゅんに ならべよう。','いし　いえ|いえ　いし','さいしょが どちらも「い」なら 2もじめを くらべるよ。','「え」は「し」より まえ。「いえ」が さきだね。');
        return card('なかまを さがそう。','きゅうり・にんじん・なす|やさい','3つに おなじ ところは あるかな。','どれも やさいの なかまだね。');
      case 'dokkai':return card('だれが どこへ いったかな？','りすが もりへ いきました。','「だれ」は「が」の まえ、「どこ」は「へ」の まえを みてね。','りすが、もりへ いったね。');
      case 'shakai':return card('まちの ようすを しらべよう。','見た もの|見た ばしょ|地図','店を 見つけたら 地図に しるしを つけるよ。','しるしが ならぶ ところは、店が あつまる ところだね。');
      case 'rika':return card('しょくぶつの そだち方を くらべよう。','月よう日　5cm|金よう日　7cm','おなじ くきを おなじ ばしょから はかるよ。','7 − 5 ＝ 2。2cm のびたと わかるね。');
      case 'eigo':return card('すきな ものを つたえよう。','I like|apples.','すきな ものを、アイ ライクの あとに つけるよ。','I like apples. りんごが すきだよ。');
      case 'sougou':return card('ぎもんを しらべる じゅんばん。','どうして？|しらべる|まとめる','「こうえんに どんな とりが くる？」と きめるよ。','見た とりを ひょうに すると、しゅるいを くらべられるね。');
      case 'keyboard':return answer==='f'?card('みぎの ひとさしゆびは どこ？','H　J　K|J','ぽっちが ある みぎの キーを さがそう。','そこが J だよ。うったら ゆびを ここへ もどすよ。'):
        card('ひだりの ひとさしゆびは どこ？','D　F　G|F','ぽっちが ある ひだりの キーを さがそう。','そこが F だよ。うったら ゆびを ここへ もどすよ。');
      default:return card('くらべる ところを きめよう。','はじめ|あと','あさと ひるの ようすを ひょうに するよ。','かわった ところと おなじ ところを わけると いいね。');
    }
  }

  // These number pictures use independent, small examples. Keep the requested
  // quantity visible: items per group and number of groups are different tasks.
  lessonGroups(q,card){
    const text=q.prompt||'',answer=String(q.answer||''),dots=n=>'●'.repeat(n);
    if(q.subtype==='times-of'||/何ばい/.test(text)){
      const n=answer.startsWith('3')?4:3,whole=2*n,division=q.topic==='div';
      return card(whole+'cmは 2cmの なんばい？',Array(n).fill('■■').join('　')+'|'+(division?whole+' ÷ 2':'2 × □ ＝ '+whole),
        '2cmずつ しるしを つけて、いくつぶんか かぞえよう。','2cmが '+n+'つぶん。だから '+n+'ばいだね。',
        this.earlyMathDiagram({subtype:'times-of',visual:{size:2,count:n,findLength:false},answer:n+'ばい'},true));
    }
    if(q.topic==='div'){
      const size=answer.startsWith('3')?4:3,total=2*size;
      if(/もとめるのは/.test(text))return /1人に/.test(text)?
        card('8この あめを ひとりに 2こずつ くばるよ。','●●　●●　●●　●●|2 × □ ＝ 8',
          'ひとりぶんは もう わかって いるよ。2こずつ かこもう。','かこんだ まとまりを かぞえると、なんにんに くばれるか わかるね。'):
        card('8この あめを 2にんで おなじ かずずつ わけるよ。','●●●●　●●●●|□ × 2 ＝ 8',
          'なんにんで わけるかは わかって いるね。ひとつずつ じゅんに くばろう。','ひとつの まとまりを みると、ひとりに なんこずつか わかるね。');
      if(q.byGroup||/ふくろ|1人に.*ずつ/.test(text))return card(total+'こを 2こずつ ふくろに いれよう。',Array(size).fill('●●').join('　')+'|2 × □ ＝ '+total,
        'ひとつの ふくろに 2こ。2こずつ かこんで、まとまりを かぞえよう。',total+' ÷ 2 ＝ '+size+'。ふくろは '+size+'つ いるね。');
      if(/つかい/.test(text))return card((total+2)+'この あめから 2こ つかい、のこりを 2人で わけるよ。',
        (total+2)+' − 2 ＝ '+total+'|'+dots(size)+'　'+dots(size),
        'さきに つかった 2こを ひくよ。のこりを ひとつずつ 2人に くばろう。',total+' ÷ 2 ＝ '+size+'。ひとり '+size+'こだよ。');
      if(answer.includes('あまり')||q.n%q.d>0){
        const n=answer.startsWith('3')?2:3,remainder=n*3+1;
        return card(remainder+'こを 3こずつ ふくろに いれよう。',Array(n).fill('●●●').join('　')+'　○|3 × '+n+' ＝ '+(remainder-1),
          '3こずつ かこむと、あと 1こ。もう ひとふくろは つくれないね。',remainder+' ÷ 3 ＝ '+n+' あまり 1。あまりは 3より ちいさいよ。');
      }
      // わる数を かえて、れいの とちゅうの しき（40 ÷ 2）が 出題の こたえに ならないように する。
      if(q.q0>=10&&q.d===2)return card('63 ÷ 3 を まとまりに わけて とこう。','60 ÷ 3 ＝ 20|3 ÷ 3 ＝ 1',
        '63を 60と 3に わけて、それぞれを 3人で わけよう。','20 ＋ 1 ＝ 21。21 × 3 ＝ 63に もどるね。');
      if(q.q0>=10)return card('48 ÷ 2 を まとまりに わけて とこう。','40 ÷ 2 ＝ 20|8 ÷ 2 ＝ 4',
        '48を 40と 8に わけて、それぞれを 2人で わけよう。','20 ＋ 4 ＝ 24。24 × 2 ＝ 48に もどるね。');
      if(/÷/.test(text))return card(total+' ÷ 2 を 九九で たしかめよう。','2 × □ ＝ '+total+'|'+Array(size).fill('●●').join('　'),
        '2の だんで、こたえが '+total+'に なる しきを さがすよ。','2 × '+size+' ＝ '+total+'。だから '+total+' ÷ 2 ＝ '+size+' だね。');
      return card(total+'こを 2人に おなじ かずずつ。',dots(size)+'　'+dots(size)+'|'+total+' ÷ 2',
        'ひとりに 1こずつ、なくなるまで くばるよ。','ひとりぶんは '+size+'こ。'+size+' × 2 ＝ '+total+'で たしかめよう。');
    }
    if(q.subtype==='kuku-rule-step'){
      const n=answer==='3'?4:3;
      return card(n+' × 2 から '+n+' × 3に すると？',dots(n)+'　'+dots(n)+'|もう ひとさら '+dots(n),
        'おさらが 1まい ふえると、ひとさらぶんだけ ふえるね。',n+' × 3 ＝ '+(2*n)+' ＋ '+n+'。'+n+'こ ふえたよ。');
    }
    if(q.subtype==='kuku-same-product')return card('こたえが 8に なる 九九を さがそう。','●●　●●　●●　●●|●●●●　●●●●',
      '2こずつに わけると 4つぶん。4こずつなら 2つぶん。','2 × 4 も 4 × 2 も 8だね。');
    if(q.subtype==='kuku-swap-blank'||/おなじ しき/.test(text))return card('たてと よこで かぞえよう。','●●●\n●●●|3 × 2 ＝ 2 × 3',
      'よこに みると 3こずつ 2れつ。たてに みると 2こずつ 3れつ。','かける かずと かけられる かずを いれかえても、ぜんぶで 6こだね。');
    const n=q.topic==='mul'&&q.a>=1&&q.a<=9?q.a:3;
    const groups=Number(answer)===n*2?3:2;
    const repeated=Array(groups).fill(n).join(' ＋ '),formula=q.topic==='mul'?n+' × '+groups:repeated;
    return card('ひとさらに '+n+'こずつ。'+groups+'さらで いくつ？',Array(groups).fill(dots(n)).join('　')+'|'+repeated,
      'ひとつぶんが '+n+'こ。それが '+groups+'つ あるから、'+n+'を '+groups+'かい たそう。',formula+' ＝ '+n*groups+'。あわせて '+n*groups+'こだよ。',
      q.topic==='mul'?this.multiplicationDiagram(n,groups,true):null);
  }
  lessonOrder(q,card){
    const text=String(q.prompt||'').normalize('NFKC'),answer=String(q.answer);
    if(q.subtype==='paren-story')return card('60えんの パンと、20えんと 30えんの あめ。あめを さきに まとめよう。',
      'あめ （20 ＋ 30）|パン 60','さきに たしたい 2つを （　）で かこむよ。','60 ＋（20 ＋ 30）で、60 ＋ 50 ＝ 110えんだよ。');
    if(text.includes('(')){
      const subtract=/[-−]/.test(text),first=text.startsWith('('),outside=subtract?(answer==='8'?17:18):(answer==='13'?4:3);
      const inner='（6 ＋ 4）',op=subtract?' − ':' ＋ ';
      const expression=first?inner+op+outside:outside+op+inner,after=first?'10'+op+outside:outside+op+'10';
      return card(expression+' は いくつ？',inner+' ＝ 10|'+after,
        '（　）の なかを さきに たそう。6と 4を まとめて、10に おきかえるよ。',after+' ＝ '+(outside+(subtract?-10:10))+'。'+(subtract?'まとめてから ひくよ。':'のこりも たせたね。'));
    }
    if(/[+−-].*□.*[+−-]/.test(text))return card('6 ＋ 2 と 3 ＋ 5 を くらべよう。','6 ＋ 2 ＝ 8|3 ＋ 5 ＝ 8',
      'ひだりも みぎも けいさんして、こたえを くらべよう。','どちらも 8だから、6 ＋ 2 ＝ 3 ＋ 5 と かけるね。');
    const expression=q.subtype==='expr-cmp'||/[+−-]/.test(text),left=expression?(/[-−]/.test(text)?'80 − 30':'20 ＋ 30'):'42';
    const value=expression?50:42,bigger=answer!=='＞',right=bigger?value-3:value+3,sign=bigger?'＞':'＜';
    return card(left+' □ '+right+' を くらべよう。',left+(expression?' ＝ '+value:'')+'|'+value+' '+sign+' '+right,
      (expression?'まず ひだりの しきを けいさんしよう。':'おおきい くらいから くらべよう。')+'おおきい ほうに しるしの くちを ひらくよ。',
      value+' '+sign+' '+right+' だね。おなじ かずなら ＝ を つかうよ。');
  }
  lessonFraction(q,card){
    const text=String(q.prompt||''),answer=String(q.answer),take=/[-−]/.test(text);
    if(q.subtype==='frac-quantity'){
      const n=answer==='3こ'?4:3;
      return card(n*3+'この 1/3 は なんこ？',Array(3).fill('●'.repeat(n)).join('　')+'|3つに わけた 1つぶん',
        'おなじ かずずつ 3つに わけよう。ひとつの まとまりに ちゅうもく。',n*3+'この 1/3は '+n+'こだよ。');
    }
    if(/小数|0\./.test(text)){
      const n=answer==='0.4'?3:4;
      if(/[＋+−-]/.test(text)){
        const left=take?n+2:n-2,op=take?' − ':' ＋ ';
        return card('0.'+left+op+'0.2 を 0.1の いくつぶんかで みよう。',left+op+'2 ＝ '+n+'|0.1が '+n+'こ',
          '0.'+left+'は 0.1が '+left+'こ。0.2は 0.1が 2こ。こすうを '+(take?'ひこう。':'たそう。'),
          '0.1が '+n+'こで、0.'+n+' だね。');
      }
      return card('1を 10こに おなじ おおきさで わけよう。','■'.repeat(n)+'□'.repeat(10-n)+'|0.1が '+n+'こ',
        '1ますは 0.1。ぬった ますを かぞえよう。','0.1が '+n+'こで、0.'+n+' だね。');
    }
    if(['sum','difference'].includes(q.diagram?.kind)){
      const d=answer==='3/5'?6:5,a=take?4:2,op=take?' − ':' ＋ ';
      return card(a+'/'+d+op+'1/'+d+' を かんがえよう。',a+op+'1 ＝ 3|1/'+d+'が 3つ',
        '1ますは 1/'+d+'。ますの おおきさは かえず、ますの かずだけを '+(take?'ひくよ。':'たすよ。'),
        '1/'+d+'が 3つで 3/'+d+' だよ。',this.workedDiagram({grade:3,diagram:{kind:q.diagram.kind,values:[a,d,1,d,d]}}));
    }
    const d=q.fd===4||answer==='1/4'||answer==='4'?2:4;
    if(/もどし|いくつ 必要/.test(text))return card('1/'+d+'の かみを ならべるよ。','■'+'□'.repeat(d-1)+'|'+'■'.repeat(d),
      'すきまなく ならべて、もとの かみが いっぱいに なるまで かぞえよう。',d+'まいで もとの おおきさに なるね。');
    if(q.fn>1){
      const n=answer==='3/5'?2:3;
      return card('ぬった ところは ぜんたいの どれだけ？','■'.repeat(n)+'□'.repeat(5-n)+'|1/5 が '+n+'つ',
        'おなじ おおきさに 5つに わけたので、ひとつぶんは 1/5だね。',n+'つ ぬったから、'+n+'/5 だよ。');
    }
    return card('おなじ おおきさに '+d+'つに わけたよ。','■'+'□'.repeat(d-1)+'|1/'+d,
      'わけた かずを したに、ぬった かずを うえに かくよ。',(d===2?'に':'よん')+'ぶんの いち と よむよ。');
  }

  lessonStory(q,card){
    const text=q.prompt||'';
    switch(q.subtype){
      case 'story-in-line':return text.includes('ばんめ')?
        card('まえから 3ばんめ、うしろから 4ばんめの わたし。ぜんぶで？','○○●○○○|3 ＋ 4 − 1',
          '●の わたしが、まえからも うしろからも かぞえられて いるね。','2かい かぞえた ぶんを 1ひくと、ぜんぶで 6にん。'):
        card('まえに 2にん、うしろに 3にん。わたしも いれると？','○○ ● ○○○|2 ＋ 1 ＋ 3',
          '●は わたし。まえにも うしろにも はいって いないよ。','わたしの 1も たして、ぜんぶで 6にんだよ。');
      case 'story-shortage':return card('7にんに おかしを 1こずつ。4こ あるよ。あと いくつ？','●●●●○○○|4 ＋ □ ＝ 7',
        'ある ぶんを ぬると、しろい ところが たりない ぶんだね。','7 − 4 ＝ 3。あと 3こで ぴったりだね。');
      case 'story-two-changes':return card('とりが 6わ。2わ とびたち、3わ きたよ。','6 − 2 ＝ 4|4 ＋ 3 ＝ 7',
        'まず とびたつと へるから 2を ひこう。','のこった 4わに、きた 3わを たすと 7わだね。');
      case 'story-find-start':case 'story-find-change':{
        const start=q.subtype==='story-find-start';
        return card(start?'あめを 5こ もらうと 18こ。はじめは？':'あめが 13こ。もらったら 18こ。いくつ もらった？',
          start?'□ ＋ 5 ＝ 18|18 − 5':'13 ＋ □ ＝ 18|18 − 13',
          'いまの かずは、はじめの かずと もらった かずを あわせた もの。わかる ほうを ひこう。',
          start?'はじめは 13こだね。13 ＋ 5 ＝ 18で たしかめよう。':'もらったのは 5こだね。13 ＋ 5 ＝ 18で たしかめよう。');
      }
      case 'story-find-used':return card('20こから いくつか つかって、のこりが 12こ。','つかった □ ＋ のこり 12|ぜんぶで 20',
        'つかった かずに のこりを たすと、はじめの かずだね。','20 − 12 ＝ 8。つかったのは 8こだよ。');
      case 'story-reverse':return card('4こ つかって、まだ 12こ あるよ。はじめは いくつ？','つかった 4 と のこり 12|□ − 4 ＝ 12',
        '「つかった」と かいて あっても、もとめるのは はじめの かずだよ。','つかった ぶんを もどそう。12 ＋ 4 ＝ 16こ。');
      case 'story-reverse-changes':return card('バスで 3にん おりて 5にん のると 14にん。はじめは？','14 − 5 ＝ 9|9 ＋ 3 ＝ 12',
        'さいごから さかのぼろう。のった 5にんを ひいて、ひとつ まえに もどすよ。','おりた 3にんを もどすと、はじめは 12にん。');
      case 'story-change-money':return card('100えんで 30えんと 20えんの あめを かうよ。','30 ＋ 20 ＝ 50|100 − 50 ＝ 50',
        'まず はらう おかねを まとめてから、もって いた おかねから ひくよ。','おつりは 50えん。つかった ぶんと あわせると 100えんに もどるね。');
      case 'story-group':return card('8にんの バスに 4にんと 2にん のるよ。','4 ＋ 2 ＝ 6|8 ＋ 6 ＝ 14',
        'のった ひとを まとめると 6にん。','はじめの 8にんに たして、ぜんぶで 14にんだよ。');
      case 'story-compare':case 'story-inverse-compare':{
        const inverse=q.subtype==='story-inverse-compare',smaller=/やすい|少なく|すくな/.test(text),add=inverse===smaller;
        return card(inverse?(smaller?'あかは 6こ。しろより 2こ すくない。しろは？':'あかは 6こ。しろより 2こ おおい。しろは？'):
          (smaller?'あかは 6こ。しろは あかより 2こ すくない。しろは？':'あかは 6こ。しろは あかより 2こ おおい。しろは？'),
          'あか　●●●●●●\nしろ　'+(add?'○○○○○○○○':'○○○○'),
          'きかれた しろの ほうが、あかより 2こ '+(add?'おおいね。':'すくないね。'),
          add?'6 ＋ 2 ＝ 8。しろは 8こだよ。':'6 − 2 ＝ 4。しろは 4こだよ。');
      }
      case 'story-product-left':return card('いすが 4こずつ 3れつ。2こ あいて いるよ。','4 × 3 ＝ 12|12 − 2 ＝ 10',
        'まず いす ぜんぶの かずを もとめよう。','あいて いる ぶんを ひくと、すわって いるのは 10にんだね。');
      case 'story-share-after':return card('11この あめから 2こ のこし、あとは 3にんで わけよう。','11 − 2 ＝ 9|9 ÷ 3 ＝ 3',
        'のこす ぶんを よけて、わける かずを きめるよ。','9こを 3にんで おなじ かずずつ わけると、ひとり 3こ。');
      case 'story-remainder-round-up':return card('7にんが 3にんのりの ふねに のるよ。','●●●　●●●　●|7 ÷ 3 ＝ 2 あまり 1',
        '2そうでは 1にんが のれないね。あまりの ひとも のせよう。','もう 1そう いるよ。2 ＋ 1 ＝ 3そうだね。');
      case 'story-tens':case 'story-combine':return text.includes('のこり')?
        card('カードが 46まい。20まい くばったよ。','46 − 20|40 − 20 ＝ 20','10まいの たばを 2つ とろう。ばらの 6まいは そのまま。','20 ＋ 6 ＝ 26。のこりは 26まいだね。'):
        card('カードが 23まいと 14まい。あわせると？','20 ＋ 10 ＝ 30|3 ＋ 4 ＝ 7','10まいの たばどうし、ばらどうしを あわせよう。','30 ＋ 7 ＝ 37。あわせて 37まいだね。');
    }
    if(q.isTape)return card('ぜんぶで 16こ。はじめの ぶぶんが 5こ。のこりは？','5 ＋ □ ＝ 16|16 − 5 ＝ 11',
      'テープの ぜんぶから、わかって いる ぶぶんを ひくよ。','のこりは 11こ。5 ＋ 11 ＝ 16で たしかめよう。');
    if(/どちら|ちがい/.test(text))return card('いぬが 5ひき、ねこが 3びき。どちらが なんびき おおい？',
      'いぬ　●●●●●\nねこ　●●●','1ぴきずつ くみに して、あまる ほうを みよう。','5 − 3 ＝ 2。いぬが 2ひき おおいね。');
    if(/^□/.test(text))return text.includes('×')?
      card('□ × 3 ＝ 12 の □は？','●●●●　●●●●　●●●●|3つぶんで 12','3つの まとまりに おなじ かずずつ くばろう。','ひとつぶんは 4こ。4 × 3 ＝ 12だね。'):
      card('□ ＋ 3 ＝ 11 の □は？','11 − 3 ＝ 8|8 ＋ 3 ＝ 11','ぜんぶから わかっている 3を ひくよ。','□に 8を いれると 11に もどるね。');
    if(/分けると|わけると/.test(text))return this.lessonGroups({...q,topic:'div'},card);
    if(/ずつ/.test(text))return this.lessonGroups({...q,topic:'mul'},card);
    if(/もらって.*つかった/.test(text))return card('あめが 6こ。4こ もらって、3こ つかったよ。','6 ＋ 4 ＝ 10|10 − 3 ＝ 7',
      'おはなしの じゅんに かんがえよう。もらったら ふえるから、まず 4を たすよ。','つかった 3こを ひくと、のこりは 7こだね。');
    const take=/あげ|つか|のこり/.test(text),a=take?7:3;
    const b=Number(q.answer)===5?3:2,expr=a+(take?' − ':' ＋ ')+b;
    return card(a+'この あめが '+b+'こ '+(take?'へったよ。のこりは？':'ふえたよ。ぜんぶで？'),
      take?'●'.repeat(a-b)+'　×'.repeat(b):'●●●　'+'●'.repeat(b),
      take?'あげた ぶんは へるよ。「のこり」は ひきざん。':'「あわせて」「ふえる」ときは たしざんだよ。',
      expr+' ＝ '+(take?a-b:a+b)+'。'+(/しき/.test(text)?'しきは '+expr+' だね。':'まるで たしかめよう。'));
  }

  lessonMeasure(q,grade,card){
    const text=String(q.prompt||'').normalize('NFKC'),sub=q.subtype||'';
    const art=(subtype,visual,answer)=>this.earlyMathDiagram({subtype,visual,answer},true);
    const units=(prompt,answer)=>this.unitDiagram({prompt:prompt+'？',answer},true);
    if(grade===1){
      const capacity=sub==='compare-volume'||/コップ|はい[るり]/.test(text),area=sub==='compare-area'||/ひろ|せま/.test(text);
      const action=capacity?'おなじ コップで なんばい はいるか':area?'おなじ ますが いくつ あるか':'はしを そろえて ますの かずを';
      if(sub==='compare-gap')return card('「い」を あと なんます ふやせば、「あ」と おなじ？','あ　■■■■■\nい　■■■□□',
        'ひだりを そろえて くらべるよ。あいて いる しろい ますを かぞえよう。','5 − 3 ＝ 2。あと 2ますで おなじだね。');
      const attr=capacity?'たくさん はいる':area?'ひろい':'ながい',middle=/ばんめ/.test(text),least=/みじか|せま|すくない/.test(text);
      return card('あ・い・うで、'+(middle?'2ばんめに '+attr+'のは どれ？':least?'いちばん ますが すくないのは どれ？':'いちばん '+attr+'のは どれ？'),
        'あ　■■■■\nい　■■\nう　■■■',action+' しらべよう。あは 4、いは 2、うは 3だね。',
        middle?'おおい じゅんに あ、う、い。2ばんめは「う」だよ。':least?'2ますの「い」が いちばん すくないね。':'4ますの「あ」が いちばん '+attr+'ね。');
    }
    if(/たんい/.test(text))return /かさ/.test(text)?
      card('みずの かさを はかるよ。','ちいさな さじは mL|おおきな バケツは L','すこしの かさには mLを つかうよ。','たくさん はいるなら Lで はかると いいね。'):
      card('ながさに あう たんいを さがそう。','あつみは mm|ノートは cm|へやは m','ものさしの ちいさい めもりは mm、10こで 1cm。','へやの ように ながい ものは、1mずつ はかると いいね。');
    switch(sub){
      case 'ruler-span':{
        const end=q.answer==='5cm'?7:8;
        return card('ものさしの 3cmから '+end+'cmまでの ながさは？',end+' − 3 ＝ '+(end-3),
          'めもりの あいだを かぞえよう。0から 3までの ぶんは はいらないよ。',
          'おわりから はじめを ひいて、'+(end-3)+'cmだよ。',art(sub,{start:3,end},(end-3)+'cm'));
      }
      case 'length-to-meter':return card('1mの ひもから 35cm つかったよ。','1m ＝ 100cm|100 − 35 ＝ 65',
        '1mは 100cm。ひく まえに cmに そろえよう。','のこりは 65cm。35cmと あわせて 1mだね。',art(sub,{whole:'1m',first:'35cm',fraction:.35},'65cm'));
      case 'length-compare-mm':return card('6cmは 5cm2mmより どれだけ ながい？','6cm ＝ 60mm|5cm2mm ＝ 52mm',
        '1cmは 10mm。ともに mmで あらわそう。','60 − 52 ＝ 8。6cmの ほうが 8mm ながいね。',art(sub,{cm:5,mm:2},'8mm'));
      case 'length-story':case 'cmmm-sub':case 'cmmm-add':{
        const minus=/[-−切]/.test(text);
        return minus?card('5cmから 2cm3mmを きりとるよ。','5cm ＝ 50mm|2cm3mm ＝ 23mm',
          '1cmは 10mm。どちらも mmに そろえると、50 − 23 ＝ 27。',
          '27mmは 10mmが 2つと 7mm。のこりは 2cm7mmだね。',art('length-story',{whole:'5cm',first:'2cm3mm',fraction:23/50},'2cm7mm')):
          card('3cm8mmと 2cm4mmを つなごう。','3cm ＋ 2cm ＝ 5cm|8mm ＋ 4mm ＝ 12mm',
            'おなじ たんいどうしを たそう。12mmの うち 10mmで 1cmになるよ。','5cmと 1cm2mmを あわせると、6cm2mmだね。',
            art('length-story',{first:'3cm8mm',second:'2cm4mm',fraction:38/62},'6cm2mm'));
      }
      case 'mcm-sub':case 'mcm-add':return sub==='mcm-add'?
        card('1m80cmと 30cmを たそう。','80 ＋ 30 ＝ 110|110cm ＝ 1m10cm','cmどうしを たして、100cmを 1mに まとめよう。','もとの 1mと あわせると、2m10cmだよ。',units('1m80cm + 30cm は','2m10cm')):
        card('1m20cmから 30cmを ひこう。','1m20cm ＝ 120cm|120 − 30 ＝ 90','1mの ぶんを 100cmに かえるよ。','120cmから 30cmを ひいて 90cmだね。',units('1m20cm - 30cm は','90cm'));
      case 'mass-net':return card('はこと おかしで 750g。はこは 120g。おかしだけは？','はこ ＋ おかし ＝ 750g|750 − 120 ＝ 630',
        'ぜんぶの おもさから、はこだけの おもさを ひこう。','おかしは 630g。120gを たすと 750gに もどるね。',art(sub,{whole:'750g',first:'はこ 120g',fraction:120/750},'630g'));
      case 'mass-room':return card('2kgまでの はこに 300gと 500g。あと なんg？','2kg ＝ 2000g|300 ＋ 500 ＝ 800',
        'まず gに そろえるよ。もう はいっている おもさを あわせよう。','2000 − 800 ＝ 1200。あと 1200g はいるね。',art(sub,{whole:'2kg',first:'300g ＋ 500g',fraction:.4},'1200g'));
      case 'distance-return':return card('1km200mの みちを いって もどるよ。','1km ＝ 1000m|1000 ＋ 200 ＝ 1200',
        'かたみちは 1200m。いきと かえりの 2つぶんだね。','1200 ＋ 1200 ＝ 2400。あわせて 2400mだよ。',art(sub,{distance:'1km200m'},'2400m'));
      case 'distance-left':return card('1kmの みちを 350m あるいたよ。','1km ＝ 1000m|1000 − 350 ＝ 650',
        'ぜんぶの ながさを mに なおして、あるいた ぶんを ひこう。','あと 650m。350mと あわせると 1000mだね。',art(sub,{whole:'1km',first:'350m',fraction:.35},'650m'));
      case 'capacity-fill':case 'dl-sub':return card('2Lまで はいる はこに 6dL。あと なんdL？','1L ＝ 10dL|2L ＝ 20dL',
        'はいる かさを dLに なおして、もう はいっている ぶんを ひくよ。','20 − 6 ＝ 14。あと 14dLで いっぱいだね。',
        art('capacity-fill',{full:2,inside:6},'14dL'));
      case 'dl-cups':return card('1dLますで 12かい はかったよ。','10dL と 2dL','10かいで 1Lに なるよ。','のこりは 2dL。あわせて 1L2dLだね。',
        art(sub,{cups:12},'1L2dL'));
      case 'ldl-mixed':case 'dl-add':return /[-−]/.test(text)?
        card('2L3dLから 8dLを ひこう。','2L3dL ＝ 23dL|23 − 8 ＝ 15','1Lは 10dL。はじめに dLだけに そろえよう。','15dLは 10dLと 5dL。1L5dLだね。',units('2L3dL - 8dL は','1L5dL')):
        card('7dLと 6dLを たそう。','7 ＋ 6 ＝ 13|10dL と 3dL','10dLを 1Lに まとめるよ。','13dLは 1L3dLだね。',units('7dL + 6dL は','1L3dL'));
      case 'ml-ldl':return card('2300mLは なんL なんdL？','2000mL と 300mL|2L と 3dL',
        '1000mLで 1L。のこった ぶんは 100mLずつで 1dLだよ。','あわせると 2L3dLだね。',units('2300mL は 何L何dL','2L3dL'));
    }
    if(/g/.test(text))return /何kg/.test(text)?
      card('600gと 400gを あわせよう。','600 ＋ 400 ＝ 1000|1000g ＝ 1kg','gどうしを たしてから、1000gを ひとつに まとめよう。','1kgと かけるね。',units('600g + 400g は 何kg','1kg')):
      card('1kgと 300gを あわせて みよう。','1kg|1000g','1kgは 1000g。おなじ たんいに そろえよう。','1000 ＋ 300 ＝ 1300。あわせて 1300gだよ。',units('1kg300g は 何g','1300g'));
    if(/cm.*[+＋]/.test(text))return card('20cmと 40cmを あわせよう。','20 ＋ 40 ＝ 60',
      'どちらも cm。かずを たして、たんいは そのままだよ。','ぜんぶで 60cmだね。',units('20cm + 40cm は','60cm'));
    // Match both units, including direction. Converting 34mm to cm and mm
    // needs grouping, while 3cm4mm to mm needs unpacking.
    const [large,small,base]=/km/.test(text)?['km','m',1000]:/mL/.test(text)?
      (/dL/.test(text)?['dL','mL',100]:['L','mL',1000]):/dL/.test(text)?['L','dL',10]:
      /mm/.test(text)?['cm','mm',10]:['m','cm',100];
    const back=/^\d+mm|^\d+dL.*何L|^\d+cm.*何m(?!m)/.test(text);
    const mixed=/何cm何mm|何m何cm|何L何dL|\d+cm\d+mm|\d+L\d+dL|\d+m\d+cm/.test(text);
    const count=String(q.answer).startsWith('3')?2:3,tail=mixed?4:0,total=count*base+tail;
    const combined=count+large+(tail?tail+small:'');
    const rule='1'+large+' ＝ '+base+small;
    return back?card(total+small+'を '+large+'に なおそう。',rule+'|'+base+small+'が '+count+'つ',
      base+small+'ずつ まとめよう。'+(tail?'のこりは '+tail+small+'だね。':''),total+small+'は '+combined+'だよ。',
      units(total+small+' は 何'+large,combined)):
      card(combined+'を '+small+'に なおそう。',rule+'|'+Array(count).fill(base).join(' ＋ ')+(tail?' ＋ '+tail:''),
        'ひとつぶんは '+base+small+'。'+count+'つぶんを たそう。'+(tail?'ばらの '+tail+small+'も たすよ。':''),
        combined+'は '+total+small+'だね。',units(combined+' は 何'+small,total+small));
  }

  lessonShape(q,grade,card){
    const kind=q.figureKind,sub=q.subtype,text=String(q.prompt||''),answer=String(q.answer||'');
    const draw=(figureKind,model={})=>this.shapeDiagram({figureKind,grade,...model},true);
    if(grade===1){
      if(sub==='shape-trace'){
        const box=kind==='cylinder';
        return card('そこを かみに うつすと どうなるかな？',box?'はこの そこ|しかく':'かんの そこ|まる',
          'そこを かみに ぴったり つけて、まわりを なぞってみよう。',
          box?'まっすぐな せんが 4つ つながるね。':'かどの ない せんが ぐるっと つながるね。',draw(box?'box':'cylinder'));
      }
      if(sub==='shape-roll'||kind==='sphere'||kind==='cylinder'||kind==='box'){
        const round=kind==='box'||sub==='shape-roll';
        return round?card('ボールは どうして ころがるのかな？','かどが ない|まるく まがる',
          'ゆかに つく ところを ゆびで なぞってみよう。','どちらを むいても まるいので、ころころ ころがるね。',draw('sphere')):
          card('つみかさね やすいのは どんな かたち？','はこの うえ|たいら','はこの うえに、もう ひとつ はこを おいてみよう。','うえも そこも たいらだから、ぐらぐら しないね。',draw('box'));
      }
      if(kind==='join')return card('かみを ななめに きって、くっつけよう。','さんかく 2まい|ながい ところを あわせる',
        'いろの ちがう さんかくを ひとつずつ みつけよう。','くっつけたら、そとの かどを かぞえよう。なかの せんは かぞえないよ。',draw('join'));
      if(kind==='circle')return card('しかくの まわりを なぞってみよう。','まっすぐ|かどで まがる',
        'むきが かわる ところが かどだよ。','つぎは かどが あるか、ないかを くらべよう。',draw('square'));
      return /さんかく|三角|3/.test(answer)?
        card('しかくい かたちを みよう。','かどを さがす|ひとまわり','かどを ゆびで ひとつずつ おってね。','かどが 4つ あるね。',draw('square')):
        card('さんかくの かたちを みよう。','かどを さがす|ひとまわり','いちばん うえから じゅんに かぞえるよ。','かどが 3つ あるね。',draw('triangle'));
    }
    if(sub==='shape-cut'){
      const figure=kind==='square'?'rectangle':'square';
      return card('むかいあう ちょうてんを むすんで きろう。','てんせんで きる|かどと へんを みる',
        'きいろい ほうの そとがわを なぞると、へんが 3つ あるね。','ちいさな しかくの しるしは ちょっかく。もう かたほうにも あるね。',draw(figure,{subtype:sub}));
    }
    if(sub==='rect-perimeter'){
      const width=answer==='16cm'?6:5;
      return card('たて 3cm、よこ '+width+'cmの ちょうほうけいを ひとまわり。','3 ＋ '+width+' ＋ 3 ＋ '+width,
        'ゆびで なぞって、たてと よこを 2ほんずつ たすよ。','まわりの ながさは '+(6+width*2)+'cmだね。',draw('rectangle',{sides:[3,width]}));
    }
    if(sub==='triangle-perimeter'||sub==='triangle-missing-side'){
      if(sub==='triangle-perimeter')return card('3つの へんが どれも 5cm。まわりは？','5 ＋ 5 ＋ 5|5 × 3',
        'おなじ しるしは おなじ ながさ。3つの へんを あわせるよ。','5cmが 3つで 15cmだね。',draw('equilateral'));
      return card('まわりが 16cm。しるしの ある へんは 6cmずつ。したの へんは？','6 ＋ 6 ＝ 12|16 − 12 ＝ 4',
        'ながさが わかって いる へんを 2ほんとも たそう。','ぜんぶから ひくと、したの へんは 4cmだね。',draw('isosceles'));
    }
    if(sub==='box-edges')return card('はこの たかさと おなじ ひごを さがそう。','まえの 2ほん|うしろの 2ほん',
      'たかさの ほうこうに のびる ひごだけを おうよ。','てんせんの ところも わすれずに たすよ。',draw('edges',{edgeLengths:[3,6,4],edgeLength:4}));
    if(kind==='vertices'||kind==='edges')return kind==='vertices'?
      card('はこの かどに ねんどだまを おこう。','まえの かど|うしろの かど',
        'へんが あつまる ところが ちょうてん。あかい てんを さがそう。','まえの 4こと うしろの 4こを たすよ。かくれた かども かぞえてね。',draw('vertices')):
      card('はこの へんを むきで わけよう。','よこ　4ほん|たて　4ほん|たかさ　4ほん',
        'いろごとに かぞえると、おなじ へんを 2かい かぞえずに すむよ。','3つの いろの ほんすうを たそう。みえない へんは てんせんだよ。',draw('edges'));
    if(kind==='box'||kind==='cube')return card('はこの めんを むかいあわせに みよう。','うえ と した|まえ と うしろ|みぎ と ひだり',
      'みえている めんと、うらがわの めんを くみに しよう。',
      kind==='cube'?'さいころなら、どの めんも へんの ながさが みんな おなじだよ。':'3つの くみが あるね。みえない めんも かぞえよう。',draw(kind));
    if(kind==='center'||kind==='compass')return card('コンパスで えんを かこう。','はりを とめる|ひらきを かえずに まわす',
      'はりは まんなかの てんに おくよ。','えんぴつが とおる ところは、まんなかから いつも おなじ きょりだね。',draw('compass'));
    if(kind==='sphere')return card('ボールを いろいろな むきから みよう。','まえから　○|うえから　○',
      'ボールを まわしても、みえる わくの かたちは おなじだね。','どこから みても まるく みえるかが てがかりだよ。',draw('sphere'));
    if(kind==='circle'){
      const r=/^(3|6)cm$/.test(answer)?4:3,half=text.includes('直径')&&/半径.*は/.test(text)&&text.indexOf('直径')<text.indexOf('半径');
      return card(half?'ちょっけい '+r*2+'cm。はんけいは？':'はんけい '+r+'cm。ちょっけいは？',
        half?r*2+' ÷ 2':r+' ＋ '+r,'まんなかを とおり、はしから はしまで むすぶと、はんけい 2ほんぶんだよ。',
        half?'2つに わけると、はんけいは '+r+'cmだね。':'2ほん あわせると、ちょっけいは '+r*2+'cmだね。',draw('circle',{radius:r}));
    }
    if(kind==='rightAngle'||kind==='angle')return card('かみの すみを かどに あてて みよう。','かどを あわせる|2つの へんを くらべる',
      'かみの すみと 2つの へんが ぴったり かさなるかを みよう。','ぴったり かさなる かどには、ちいさな しかくの しるしを つけるよ。',draw('rightAngle'));
    if(kind==='triangle'||kind==='quadrilateral'||/ちょう点|へんの 数/.test(text)){
      const triangle=kind==='quadrilateral',n=triangle?3:4;
      return card('ちょうてんと へんを わけて かぞえよう。','かどの てん|てんを むすぶ せん',
        'てんは ちょうてん。となりの てんまでの まっすぐな せんは へんだよ。','ひとまわり すると、ちょうてんは '+n+'こ、へんは '+n+'ほん。',draw(triangle?'triangle':'quadrilateral'));
    }
    if(kind==='rightTriangle')return card('さんかくの かどに かみを あててみよう。',
      'へんが 3ほん|かみの すみと くらべる','ぴったり あう かどに、ちいさな しかくの しるしが あるよ。','ちょっかくを もつ さんかくけいを、ちょっかくさんかくけいと よぶよ。',draw('rightTriangle'));
    if(kind==='isosceles'||kind==='equilateral')return kind==='isosceles'?
      card('同じ長さの辺はどれ？','3本に 同じしるし|3本が 同じ長さ','三角形の辺についた しるしを 見くらべよう。','3本とも 同じ長さなら 正三角形だよ。',draw('equilateral')):
      card('同じ長さの辺はどれ？','しるしを 見る|長さを くらべる','この三角形では 2本の辺に 同じしるしが あるよ。','2本の辺が 同じ長さの 三角形を 二等辺三角形と いうよ。',draw('isosceles'));
    return answer.includes('長方形')||answer.includes('ちょうほうけい')?
      card('おなじ ながさの へんを さがそう。','4つの へん|4つの ちょっかく','しるしの ある へんが ぜんぶ おなじ ながさだね。','かどが ぜんぶ ちょっかく。これは せいほうけいだよ。',draw('square')):
      card('かどに かみの すみを あてよう。','ぴったり|ちょっかく','かみの すみに ぴったり あう かどが 4つだね。','この かたちは ちょうほうけいだよ。',draw('rectangle'));
  }
  // Some peer questions all share the same answer. Give a separate example
  // of the method, so neither a different skill nor the answer is substituted.
  lessonBySkill(skill,card){
    switch(skill){
      case 'decimal-by-integer':
        return card('8.4Lを 4人で 同じ量ずつ分けよう。','8.4 ÷ 4|84 ÷ 4 ＝ 21','0.1Lが 84こ。4人で分けると、1人分は 0.1Lが 21こだよ。','1人分は 2.1L。4倍すると 8.4Lに もどるね。');
      case 'diagram-rhombus':
        return card('4本の同じ長さの棒で囲んだ形を、ななめに押すと？','辺の長さ|角の大きさ','角の大きさは変わるけれど、棒はのびたり縮んだりしないよ。','傾いても、4つの辺は同じ長さだね。',this.workedDiagram({grade:4,diagram:{kind:'rhombus',values:[0,0]}}));
      case 'height-edges':
        return card('三角形の屋根を3本の柱で支えるよ。柱を立てる場所は？','屋根の三角形の頂点|1つずつ下へ','屋根の頂点から、まっすぐ下に柱を1本ずつ立てるよ。','三角形の頂点は3つ。高さを表す線は、頂点の数だけあるね。');
      case 'table-missing-part':
        return card('12人が赤か青の組に入るよ。赤が4人。青は？','全部 12人|赤 4人 ＋ 青 □人','全部から、分かっている組の人数をひこう。','12 − 4 ＝ 8。青は8人だよ。');
      case 'direct-proportion':
        return card('1本40円の鉛筆を4本買うと、代金は？','1本 40円|4本 40 × 4 円','1本あたりの値段が同じなら、本数と代金は比例するよ。','本数が4倍だから、代金も4倍で160円だね。');
      case 'band-chart-part':
        return card('帯グラフで20%から50%までの部分の割合は？','左はし 20%|右はし 50%','右はしの目もりから、左はしの目もりをひくよ。','50 − 20 ＝ 30。この部分は30%だね。');
      case 'ordered-choices':
        return card('4人から、1番と2番に走る人を1人ずつ選ぼう。','1番は4通り|2番は残りの3通り','走る順が入れかわると、別の選び方になるよ。','4 × 3 ＝ 12通りだよ。');
      case 'identify-keigo-actor':
        return card('「部長が資料をご覧になります。」見るのはだれ？','ご覧になる|見る','ふつうの表現になおして、動作をする人を探そう。','「部長が資料を見る」となるので、見る人は部長だね。');
      case 'popular-sovereignty':
        return card('国会議員を選ぶ選挙で、投票するのはだれ？','投票する人|選ばれた代表|話し合い','代表を選ぶことは、国の政治に自分の考えを届ける方法の一つだよ。','選挙権を持つ国民が、投票で代表を選ぶよ。');
      case 'group-comments':
        return card('「色がすき」「色がきれい」「明るい色」「軽い」を分けよう。','色のこと|重さのこと','言い方がちがっても、何について話しているかに注目しよう。','色についての感想は3つ、重さについては1つだよ。');
      case 'outlier-resistant-center':
        return card('2、3、4、5、20の最後を100に変えると？','順に並べる|真ん中は4','平均は6.8から22.8に変わるけれど、真ん中の数の位置は変わらないね。','極端な値があっても、この例では真ん中の値は4のままだよ。');
      case 'congruence-included-angle':
        return card('三角形PQRの辺PQと辺PRの間にある角を探そう。','PQ と PR|共通の点 P','辺を指でたどると、両方が集まる頂点を見つけられるよ。','間の角は角QPR。合同を調べるときは角の位置も確かめよう。');
      case 'passive-voice':
        return card('「兄が私を呼んだ」を「私」から始めよう。','兄が私を呼んだ|私は兄に…','動作をした人から、動作を受けた人へ視点を移すよ。','「私は兄に呼ばれた」となるね。');
      case 'verse-pause':
        return card('「校庭に　最後の雪の　ひかりかな」の余韻を味わおう。','ひかり|かな','最後の二音を強めて読み、そこでひと息ついてみよう。','句末の「かな」が、光への感動を強めているね。');
      case 'charged-particles':
        return card('電気的に中性な原子から、電子が1個離れたら？','正と負が同じ|負の電気が1個分減る','電子は負の電気を帯びているよ。出入りの前後で電気のつり合いを比べよう。','残った粒子は正の電気を帯びるよ。');
      case 'ocean-directions':
        return card('北が上の地図で、海から西へ進んで陸地に着いた。どの海岸？','西 ← 陸地 ← 船','進む方角と、陸地から見た海の方角は反対だよ。','船は陸地の東から近づくので、東側の海岸に着くね。');
      case 'landlocked-countries':
        return card('地図で、海に面している国を探そう。','国境をたどる|海岸線を探す','海に面しているところがあるか、国のまわりを一周してみよう。','たとえば日本は海に面しているので、海の港を作れるね。');
      case 'perfect-completion':
        return card('「宿題はもう終わったよ」と伝えよう。','I have|already|finished my homework.','完了を表す文では have のあとに過去分詞を置くよ。肯定文の「もう」は already。','I have already finished my homework.');
      default:return null;
    }
  }
  lessonFocus(unit){
    switch(unit.subjectId){
      case 'math':return unit.topicId==='shape'?'形の条件に注目|図で確認':'分かっている数|求め方|計算の確認';
      case 'japanese':return '大切な言葉|前後のつながり|意味を確かめる';
      case 'science':return '条件|起きたこと|その理由';
      case 'social':return '場所と時代|人々の動き|くらしの変化';
      case 'english':return '使う場面|ことばの順番|伝わる意味';
      case 'technology':return '解決したいこと|仕組み|工夫';
      default:return '問い|調べる方法|分かったこと';
    }
  }
""";
}
