namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Both the daily quiz and unit practice use these controls. Only speak visible
    // English, never a completed cloze answer or a Japanese translation.
    private const string EnglishQuestionVoiceScript = """
  englishSpeechAvailable(){return !!this.drillSpeechEngine();}
  stopEnglishSpeech(){
    const playing=this._englishRequest;
    if(playing){
      this._englishRequest=null;
      clearTimeout(playing.timer);
      this.stopDrillSpeech();
    }
    if(this.state&&(this.state.speakingEnglish||this.state.englishReadError))
      this.setState({speakingEnglish:'',englishReadError:false});
  }
  speakEnglish(text){
    if(this.state.muted||!text)return;
    const stop=this.state.speakingEnglish===text;
    this.stopEnglishSpeech();
    if(stop)return;
    const request={};
    this._englishRequest=request;
    this.setState({speakingEnglish:text});
    const done=ok=>{
      if(this._englishRequest!==request)return;
      this._englishRequest=null;
      clearTimeout(request.timer);
      this.setState({speakingEnglish:'',englishReadError:ok===false});
    };
    request.timer=setTimeout(()=>{
      if(this._englishRequest!==request)return;
      done(false);
      this.stopDrillSpeech();
    },30000);
    // For game dialogue use the web question reader's check for a silent,
    // immediate end event without a preceding start.
    const checkStart=!!this.state.learningTool?.game;
    if(!this.drillSpeak(text,done,true,false,checkStart))done(false);
  }
  isEnglishChoice(value){
    return /[a-z]/i.test(value)&&!/[^ -~’‘–—]/.test(value);
  }
  englishReading(q){
    if(q?.topic!=='eigo')return null;
    const prompt=String(q.prompt||'');
    if(!/[A-Za-z]/.test(prompt)){
      if(q.speakChoices)return null;
      const sample={'build-introduction':'Nice to meet you.','main-topic':'This is my town.',
        'opinion-support':'I enjoy reading because I can explore new places. For example, I visited the moon in a story.',
        'proposal-from-sources':'Both surveys show we need more trees. Let us plant some together.',
        'sentence-conventions':'I like cats.'}[q.skill];
      return sample?{text:sample,sample:true}:null;
    }
    // The speaker labels and Japanese questions are not part of the dialogue.
    if(q.speakChoices&&/[□＿_（）]/.test(prompt))return null;
    const source=prompt.replace(/\b[AB]:\s*/g,'').replace(/’/g,"'");
    const parts=(source.match(/[A-Za-z][A-Za-z0-9 .,'!?:–-]*/g)||[])
      .map(part=>part.trim()).filter(part=>part&&!/^[AB]$/.test(part));
    return parts.length?{text:parts.join(' '),sample:false}:null;
  }
  englishActivityCue(q){
    if(!this.state.muted&&!this.state.englishReadError&&this.englishSpeechAvailable()&&(q.speakChoices||this.englishReading(q)))
      return '補助活動：音声を聞き、声に出してまねしてから答えよう。';
    return '英語のことばを自分の声で読んでみよう。';
  }
  englishGameReader(text,current,secondary){
    // Games are also playable from the unit picker, with no current quiz.
    // Use the dialogue on the board, never the quiz prompt or its choices.
    const h=React.createElement,playing=this.state.speakingEnglish===text;
    if(this.state.muted||!this.englishSpeechAvailable())
      return h('small',null,secondary?'音声なしで、画面の英文を読んで進めます。':'おとが でないよ。えいごを よんでみよう。');
    return h('div',null,h('button',{type:'button',onClick:()=>{if(current())this.speakEnglish(text);}},
        secondary?(playing?'■ 停止':'🔊 英語を聞く'):(playing?'■ とめる':'🔊 えいごを きく')),
      this.state.englishReadError?h('small',{role:'status'},secondary?' 音声を再生できませんでした。':' おとが でなかったよ。'):null);
  }
  englishQuestionReader(q){
    if(q.topic!=='eigo')return null;
    const read=this.englishReading(q),h=React.createElement;
    const note=this.state.muted?'おとは オフだよ。もじを みて よんでみよう。':
      this.state.englishReadError||!this.englishSpeechAvailable()?'おとが でないときは、もじを みて よんでみよう。':'';
    if(!read&&!note)return null;
    const playing=read&&this.state.speakingEnglish===read.text;
    return h('div',{style:{display:'flex',gap:8,flexWrap:'wrap',alignItems:'center',marginTop:8}},
      read?.sample?h('span',{lang:'en'},read.text):null,
      read?h('button',{type:'button',className:'kt-speech-button',disabled:this.state.muted||!this.englishSpeechAvailable(),
        style:{minHeight:44,borderRadius:14,padding:'6px 14px',fontSize:17,fontWeight:700,color:'#174887',background:'#eef5ff',border:'2px solid #9bb7ef'},
        onClick:()=>this.speakEnglish(read.text)},playing?'■ とめる':read.sample?'🔊 れいを きく':'🔊 えいごを きく'):null,
      note?h('span',{role:'status',style:{fontSize:16,color:'#47444d'}},note):null);
  }
""";
}
