namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // The tutor is a temporary overlay. Only the fact that assistance was
    // shown belongs to the scored quiz; never serialize a turn or a recording.
    private const string TutorSessionScript = """
  tutorAvailable(q){
    // Only check the current prompt on render. Drawing a sibling consumes
    // randomness and is reserved for an explicit click.
    if(this._tutorOffer?.q!==q)this._tutorOffer={q,available:!!(this.tutorArithmetic(q)||this.tutorPracticePlan(q))};
    return this._tutorOffer.available;
  }
  startTutor(q){
    if(this._tutor||!this.aiHintBridge()||!this.aiHintCurrent(q)||this.state.learningTool||this._aiHint?.status==='waiting')return;
    this.retireAiHint();
    this.stopPrimaryVoice();
    this.stopEnglishSpeech();
    const math=this.tutorArithmetic(q);
    const pair=math?{lesson:math,check:this.tutorArithmetic(q,1)}:this.tutorPractice(q);
    const t=this._tutor={q,math:!!math,phase:'guide',index:0,draft:'',tried:[],misses:0,
      plan:pair?.lesson,peer:pair?.check,turn:0,notice:'',sound:!this.state.muted};
    if(!t.plan){
      this._tutorOffer={q,available:false};
      t.phase='unsupported';
      t.line='この もんだいは「AI ヒント」で いっしょに かんがえよう。';
      this.setState({});
      return;
    }
    t.guidance=this.tutorGuidance(q,t.plan);
    this.tutorGuideStep(t);
  }
  tutorCurrent(t){
    return this._tutor===t&&this.aiHintCurrent(t.q)&&!this.state.learningTool;
  }
  stopTutorVoice(t){
    if(!t.voice)return;
    clearTimeout(t.voice.timer);
    t.voice=null;
    this.stopDrillSpeech();
  }
  stopTutor(){
    const t=this._tutor;
    if(!t)return;
    this._tutor=null;
    this.stopTutorVoice(t);
    t.request?.disconnect(true);
    t.request=null;
  }
  syncTutor(q,visible){
    const t=this._tutor;
    if(t.q!==q||!this.tutorCurrent(t)){this.stopTutor();return;}
    if(visible||(!t.voice&&!t.request))return;
    this.stopTutorVoice(t);
    t.request?.disconnect(true);
    t.request=null;
    t.notice='いったん とめたよ。つづきから どうぞ。';
    this.setState({});
  }
  tutorRead(t){
    if(!this.tutorCurrent(t)||t.request||this.state.muted)return;
    if(t.voice){this.stopTutorVoice(t);this.setState({});return;}
    const voice=t.voice={};
    const finish=ok=>{
      if(this._tutor!==t||t.voice!==voice)return;
      clearTimeout(voice.timer);
      t.voice=null;
      if(ok===false)t.notice='おとが でないよ。もじを みてね。';
      this.setState({});
    };
    voice.timer=setTimeout(()=>{
      if(t.voice!==voice)return;
      this.stopTutorVoice(t);
      t.notice='もういちど きく ことも できるよ。';
      this.setState({});
    },45000);
    if(!this.drillSpeak(t.reading,finish,false,false,'lesson'))finish(false);
    this.setState({});
  }
  tutorTell(t,line,reading=line,source=null){
    if(!this.tutorCurrent(t))return;
    this.stopTutorVoice(t);
    t.turn++;
    t.line=line;
    t.source=source;
    t.reading=reading;
    t.notice='';
    t.draft='';
    const turn=t.turn;
    this.setState({usedAiHint:true},()=>{
      if(t.turn===turn&&t.sound&&this.tutorCurrent(t))this.tutorRead(t);
    });
  }
  tutorListen(t,numbersOnly=false){
    if(!this.tutorCurrent(t)||t.request||!window.__kidsTrainingHost?.voiceQuestions)return;
    this.stopTutorVoice(t);
    t.notice='';
    this.tutorRequest(t,numbersOnly?{Listen:true,NumbersOnly:true}:{Listen:true},data=>{
      if(data.status==='confirm'&&data.notice){
        t.draft=data.notice;
        t.notice='あっているかな？ もじを なおしても いいよ。';
      }else t.notice=data.status==='long'?'すこし みじかく いってみよう。':
        'ききとれなかったよ。もういちど はなすか、もじで かいてね。';
      this.setState({});
    });
  }
  tutorRequest(t,payload,done){
    const request=t.request={listening:!!payload.Listen,numbersOnly:!!payload.NumbersOnly};
    Object.assign(request,this.hintRequest(this.aiHintBridge(),payload,data=>{
      if(this._tutor!==t||t.request!==request)return;
      t.request=null;
      if(this.tutorCurrent(t))done(data);
    }));
    this.setState({});
  }
  // Match a complete spoken answer. A number inside a follow-up question
  // ("また 12 から？") is not an attempt and must never advance the step.
  tutorAnswer(text,choices,clock=false){
    const value=String(text).normalize('NFKC').trim();
    if(/[?？]/.test(value))return null;
    const compact=value.replace(/[\s、。!]/g,'').toLowerCase();
    const kana={'ぜろ':0,'れい':0,'ゼロ':0,'いち':1,'ひとつ':1,'に':2,'ふたつ':2,'さん':3,'みっつ':3,
      'よん':4,'よっつ':4,'し':4,'ご':5,'いつつ':5,'ろく':6,'むっつ':6,'なな':7,'しち':7,'ななつ':7,
      'はち':8,'やっつ':8,'きゅう':9,'ここのつ':9,'じゅう':10,'とお':10};
    const clean=compact.replace(/^(?:のこり|残り|こたえ|答え)(?:は|が)?/,'').replace(/(?:だとおもう|だと思う|だよ|です|でした|だ)$/,'');
    if(clock){
      const time=this.clockReadingText(clean);
      if(/^(?:\d{1,2}じ(?:\d{1,2}[ふぷ]ん)?|\d{1,2}[ふぷ]ん)$/.test(time))return time;
    }
    const number=part=>{
      if(/^\d+$/.test(part))return String(Number(part));
      if(Object.hasOwn(kana,part))return String(kana[part]);
      const digits=part.replace(/[零一二三四五六七八九]/g,c=>String('零一二三四五六七八九'.indexOf(c)));
      if(/^\d$/.test(digits))return digits;
      const tens=digits.match(/^([1-9]?)十(\d?)$/);
      return tens?String(Number(tens[1]||1)*10+Number(tens[2])):null;
    };
    if(choices?.length){
      const spoken=clean.replace(/^(?:足し|たし)算$/,'たしざん').replace(/^(?:引き|ひき)算$/,'ひきざん')
        .replace(/^(?:割り|わり)算$/,'わりざん');
      const option=choices.find(x=>[compact,spoken].includes(String(x).normalize('NFKC').replace(/[\s、。!]/g,'').toLowerCase()));
      if(option!=null)return String(option);
      const ordinal=clean.match(/^(.+?)(?:ばん|番)(?:め|目)?$/);
      if(ordinal)return choices[Number(number(ordinal[1]))-1]??null;
    }
    const counts={'いっこ':'1','ろっこ':'6','はっこ':'8','じっこ':'10','じゅっこ':'10'};
    if(Object.hasOwn(counts,clean))return counts[clean];
    return number(clean.replace(/(?:こ|個|つぶ|本|ほん|人|にん|枚|まい|円|えん|匹|ひき)$/,''));
  }
  tutorStep(t){
    if(t.phase==='check')return {expected:t.plan.answer,choices:t.plan.choices};
    return t.split?.[0]||t.plan.steps[t.index];
  }
  tutorReply(t,text,turn,choice=false){
    if(!this.tutorCurrent(t)||t.request||turn!==t.turn||!['guide','check'].includes(t.phase))return;
    const reply=String(text??'').trim();
    if(!reply||reply.length>400)return;
    this.stopTutorVoice(t);
    const task=this.tutorStep(t),expected=String(task.expected);
    const fold=s=>String(s).normalize('NFKC').replace(/\s/g,'').toLowerCase();
    const clock=t.plan.original?.isClock;
    let answer=choice?reply:this.tutorAnswer(reply,task.choices,clock);
    // A bare number suffices only when the teacher asked for a single unit.
    if(clock&&/^\d+$/.test(answer)&&/^\d+(じ|[ふぷ]ん)$/.test(expected)){
      answer=expected.endsWith('じ')?answer+'じ':this.minuteText(Number(answer));
    }
    const matches=value=>fold(value)===fold(reply)||(answer!=null&&fold(answer)===fold(value));
    const originalSolved=t.split&&matches(t.plan.steps[t.index].expected);
    if(originalSolved||matches(expected)){
      if(!originalSolved&&t.split?.length===2){
        t.split.shift();
        t.misses=0;
        this.tutorTell(t,t.split[0].say);
        return;
      }
      t.split=null;
      if(t.phase==='check'){
        t.phase='done';
        this.tutorTell(t,'せいかい！ にた もんだいを ひとりで とけたね。');
      }else if(t.index+1<t.plan.steps.length){
        t.index++;
        t.misses=0;
        this.tutorGuideStep(t,'そうだね！ ');
      }else this.tutorCheck(t);
      return;
    }

    // A helped check becomes another lesson. Only a fresh check solved
    // independently can reach the success state.
    const attempt=choice||answer!=null;
    if(t.phase==='check'){
      t.phase='guide';
      t.index=0;
      t.misses=0;
      if(attempt){
        this.tutorTell(t,'もう いちど、いっしょに やろう。'+t.plan.steps[0].say);
        return;
      }
    }
    const step=this.tutorStep(t);
    const local=t.math&&!t.split?this.tutorMathReply(t.plan,t.index,answer??reply):null;
    if(attempt||/^(?:わからない|わかんない|分からない|ヒント|たすけて|むずかしい)[。！!]*$/.test(reply)){
      t.misses++;
      if(t.guidance?.[t.index]==='brief')t.guidance[t.index]=t.math?'concrete':'clue';
      if(step.split&&(!attempt||t.misses>=2)){
        t.split=step.split();
        t.misses=0;
        this.tutorTell(t,'すこしずつ やろう。'+t.split[0].say);
        return;
      }
      const tip=t.misses%2?(local||step.help):step.say;
      this.tutorTell(t,(attempt?'おしいね。':'だいじょうぶ。')+tip);
      return;
    }
    if(!window.__kidsTrainingHost?.voiceQuestions){
      this.tutorTell(t,local||step.help);
      return;
    }
    t.notice='';
    const prompt=clock?this.clockHandDescription(t.plan.original)+t.plan.prompt:t.plan.prompt;
    const payload={Grade:t.q.grade,Prompt:prompt,Question:reply,
      Tutor:{Index:t.index+1,Count:t.plan.steps.length,Task:step.say,Previous:t.line}};
    const approach=t.guidance?.[t.index];
    if(approach)payload.Tutor.Approach=approach;
    this.tutorRequest(t,payload,data=>{
      if(data.status==='private'||data.status==='long'||data.status==='settings'){
        t.notice=data.status==='private'?'なまえや じゅうしょを けしてね。':data.status==='long'?
          'もう すこし みじかく かいてね。':'おうちの ひとに せっていを みてもらおう。';
        this.setState({});
        return;
      }
      const safe=data.status==='ok'&&[step.expected,t.plan.answer].every(answer=>
        this.usableAiHint({prompt,answer,isClock:clock},data));
      if(safe)this.tutorTell(t,data.notice+' '+data.step,undefined,data.source);
      else{
        this.tutorTell(t,local||step.help);
        t.notice='いまは きょうざいの ヒントを だしているよ。';
        this.setState({});
      }
    });
  }
  tutorCheck(t){
    const next=t.peer;
    if(!next){
      t.phase='review';
      this.tutorTell(t,'いっしょに とけたね。こんどは ひとりで ためしてみよう。');
      return;
    }
    t.tried.push(next.practiceKey||next.prompt);
    t.guidance=null;
    t.guideCue=null;
    t.plan=next;
    t.phase='check';
    t.index=0;
    t.misses=0;
    t.peer=null;
    if(t.tried.length<3){
      t.peer=t.math?this.tutorArithmetic(t.q,t.tried.length+1):this.tutorPractice(t.q,t.tried)?.check;
      const key=t.peer?.practiceKey||t.peer?.prompt;
      if(key===t.q.prompt||t.tried.includes(key))t.peer=null;
    }
    const line='いっしょに とけたね！ つぎは ひとりで やってみよう。';
    const prompt=next.spoken||this.primaryPromptText(next.original)||'もんだいを よんでね。';
    this.tutorTell(t,line,line+prompt);
  }
""";
}
