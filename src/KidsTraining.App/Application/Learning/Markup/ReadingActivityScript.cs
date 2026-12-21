namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ReadingActivityScript = """
  readingPunctuation(text){
    // Only punctuation outside a matched pair separates the narrator's sentences.
    // Keep nested dialogue, including the final 。 before 」 or 』, in one span.
    const stack=[],quotes=[],stops=[],pauses=[];
    for(let i=0;i<text.length;i++){
      const ch=text[i];
      if(ch==='「'||ch==='『')stack.push(i);
      else if(ch==='」'||ch==='』'){
        const open=stack.pop();
        if(open===undefined||text[open]!== (ch==='」'?'「':'『'))return null;
        if(!stack.length)quotes.push({open,close:i});
      }else if(!stack.length){
        if(ch==='。')stops.push(i+1);
        if(ch==='、')pauses.push(i+1);
      }
    }
    return stack.length?null:{quotes,stops,pauses};
  }
  readingTaskSkill(task){
    // Use only the question, never a time or feeling word in the passage.
    if(/なぜ|わけ|どうして|ため/.test(task))return 'reason';
    if(/気もち|きもち|ねがって/.test(task))return 'feeling';
    if(/さき|まえ|つぎ|あと|さいご|はじめ|じゅん/.test(task))return 'sequence';
    if(/「そ|「こ[れの]/.test(task))return 'reference';
    return 'read-details';
  }
  readingVoiceOpen(){
    const voice=this._readingVoice;
    return !!voice&&this.state.screen==='quiz'&&!this.state.muted&&
      this.state.learningTool===voice.tool&&this.state.session&&this.cur()===voice.tool.question;
  }
  stopReadingVoice(){
    const voice=this._readingVoice;
    if(!voice)return;
    this._readingVoice=null;
    clearTimeout(voice.timer);
    // Retire our cursor before stopping the shared engine, which can finish synchronously.
    this.stopDrillSpeech();
  }
  playReadingVoice(q,parts,index,continuous){
    if(this.state.screen!=='quiz'||!this.state.session||this.cur()!==q||
       this.state.learningTool?.question!==q||!parts[index])return;
    this.stopReadingVoice();
    const tool={question:q,step:index+1};
    if(this.state.muted){
      this.setState({learningTool:{...tool,notice:'おとが オフだよ。おとを オンに してね。'}});
      return;
    }
    const voice=this._readingVoice={tool};
    this.setState({learningTool:tool},()=>{
      if(this._readingVoice!==voice)return;
      if(!this.readingVoiceOpen()){this.stopReadingVoice();return;}
      const finish=success=>{
        if(this._readingVoice!==voice)return;
        const current=this.readingVoiceOpen();
        this.stopReadingVoice();
        if(!current)return;
        if(success&&continuous&&index+1<parts.length){
          this.playReadingVoice(q,parts,index+1,true);
          return;
        }
        const notice=success===false?'おとが でないよ。いろの ついた ところを よんでみよう。':'';
        this.setState({learningTool:{...tool,notice}});
      };
      // Bound missing completion notifications on both the device bridge and web voices.
      voice.timer=setTimeout(()=>finish(false),30000);
      if(!this.drillSpeak(parts[index],finish,false,false))finish(false);
    });
  }
  passageHint(reading,miss){
    if(reading.early){
      if(miss===2)return '「'+reading.first+'」と「'+reading.second+'」の ところを よみかえそう。';
      return {detail:'だれが なにを したかな。ことばを さがそう。',
        order:'はじめに した ことと、あとで した ことを ならべよう。',
        reason:'なにが あったから、そうしたのかな。まえの ところも よもう。',
        reference:'きかれた ことばを、まえに でてきた ことばに かえてみよう。',
        feeling:'なにを いったかな。どんな ことを したかな。',
        summary:'はじめと おわりで、かわった ことは あるかな。'}[reading.focus];
    }
    if(miss===2)return '「'+reading.first+'」と「'+reading.second+'」の前後を読み直そう。両方に合うのはどれかな。';
    return {
      detail:'問いの中の人や物を探し、その前後の条件も確かめよう。',
      order:'書いてある順と、実際に起きた順が同じか確かめよう。',
      reference:'指していると思う言葉に置きかえて、前後の文がつながるか確かめよう。',
      reason:'きっかけと結果に分けて、別の段落にも理由を示す言葉がないか探そう。',
      feeling:'言葉や行動が変わったところを探し、その直前に起きたことを確かめよう。',
      summary:'この段落を一言でまとめて、ほかの段落とのつながりを考えよう。'
    }[reading.focus];
  }
  readingActivity(q,step){
    if(!q||typeof q.prompt!=='string'||q.readingTarget||q.display)return null;
    const grade=q.passageGrade||q.grade,early=grade>=1&&grade<=3,upper=grade>=4&&grade<=6;
    let passage,task;
    if(q.reading?.scene){
      const split=q.prompt.lastIndexOf('\n');
      if(split<=0)return null;
      passage=q.prompt.slice(0,split);task=q.prompt.slice(split+1);
    }else if((early||upper)&&q.topic==='dokkai'){
      const match=q.prompt.match(/^([\s\S]+?)(?:\n|　)もんだい：\s*(.+)$/);
      if(!match)return null;
      passage=match[1];task=match[2];
    }else if(upper&&(q.topic==='bun'||q.topic==='goi')){
      const punctuation=this.readingPunctuation(q.prompt);
      if(!punctuation||!punctuation.quotes.length)return null;
      const first=punctuation.quotes[0],end=punctuation.stops[punctuation.stops.length-1];
      if(end>first.close&&end<q.prompt.length){
        // Speakers and their words are part of the same passage.
        passage=q.prompt.slice(0,end);task=q.prompt.slice(end).trim();
      }else if(first.open===0&&/。[」』]*$/.test(q.prompt.slice(1,first.close))){
        // The outer pair frames the whole passage. Keep the pairs within it.
        passage=q.prompt.slice(1,first.close);
        task=q.prompt.slice(first.close+1).trim().replace(/^(?=[のを])/,'この文');
      }else return null;
      if(!task)return null;
    }else return null;
    const punctuation=this.readingPunctuation(passage);
    if(!punctuation)return null;
    const stops=punctuation.stops.filter(end=>end<passage.length);
    const cuts=early||stops.length?stops:punctuation.pauses.filter(end=>end<passage.length);
    const parts=q.reading?.scene?passage.split('\n\n'):
      [...cuts,passage.length].map((end,i)=>passage.slice(cuts[i-1]||0,end));
    const hasQuotes=punctuation.quotes.length>0,quoteStep=parts.length+1;
    const focus=Number.isInteger(step)&&step>0&&step<=(hasQuotes?quoteStep:parts.length)?step:0;
    const showQuotes=focus===quoteStep;
    const e=React.createElement,rich=text=>this.questionRich(q,'prompt',text);
    const renderPart=part=>{
      if(!showQuotes)return rich(part);
      const spans=[];
      let start=0;
      for(const {open,close} of this.readingPunctuation(part).quotes){
        spans.push(rich(part.slice(start,open+1)),e('mark',{key:open,
          style:{color:'#213c50',background:'#ffe49a',borderBottom:'3px solid #aa6209'}},rich(part.slice(open+1,close))));
        start=close;
      }
      return e(React.Fragment,null,...spans,rich(part.slice(start)));
    };
    const title=q.longReading&&early?'だんらくごとに よむ':q.reading?.scene?'段落ごとに読む':early?'てがかり さがし':'手がかりを探そう';
    let guide;
    if(!focus){
      guide=early?'もんだいを よんで、くわしく よみたい ところを えらぼう。':'問いを読んで、くわしく読みたいところを選ぼう。';
    }else if(showQuotes){
      guide=early?'いろの ついた ことばを よもう。だれが いったのかな？':
        '色のついたところは、だれの言葉かな。かっこの外の説明から、話した人や書いた人を探そう。';
    }else if(q.reading?.scene){
      guide=this.passageHint(q.reading,1);
    }else if(early){
      const skill=this.readingTaskSkill(task);
      if(skill==='reason')guide='どうして そうなったのかな。できごとと わけを つなげて みよう。';
      else if(skill==='sequence')guide='なにが さきかな。おきた じゅんに おはなしを いって みよう。';
      else if(skill==='reference')guide='「それ」や「これ」の ところを、ほかの ことばに かえて よめるかな。';
      else if(skill==='feeling')guide='どんな ことを いったかな。どんな かおを していたかな。';
      else guide='もんだいと おなじ ことばは あるかな。その まわりも よんで みよう。';
    }else if(/常体|敬体|丁寧|文末|否定/.test(task)){
      guide='文の終わりに注目しよう。いつのことか、言い方はそろっているか、確かめよう。';
    }else if(q.topic==='goi'){
      guide='動作をするのはだれかな。話している人と相手を入れかえずに読み直そう。';
    }else if(passage.includes('□')||/働き|つなぐ/.test(task)){
      guide='前と後の文はどうつながるかな。声に出して続けて読んでみよう。';
    }else{
      guide='選んだところは、問いとどうつながるかな。手がかりになる言葉を自分で見つけよう。';
    }
    const active=early&&this.state.learningTool?.question===q?this.state.learningTool:null;
    const playing=active&&this._readingVoice?.tool===active;
    const stop=()=>{
      if(!playing||this.state.learningTool!==active)return;
      this.stopReadingVoice();
      this.setState({learningTool:{question:q,step:focus}});
    };
    const visual=e('div',{className:'kt-reading-activity',style:{width:'100%',display:'grid',gap:8,textAlign:'left',
      fontSize:'clamp(18px, 2.1vw, 22px)',lineHeight:1.85,fontWeight:700,color:'#253e52',overflowWrap:'anywhere'}},
      e('div',{style:{padding:'8px 12px',background:'#eef6ff',borderRadius:12,color:'#194e77'}},
        e('strong',{style:{marginRight:'0.7em',fontSize:'0.85em'}},early?'もんだい':'問い'),rich(task)),
      active?e('div',{style:{display:'flex',alignItems:'center',flexWrap:'wrap',gap:8}},
        e('button',{type:'button','data-reading-voice':'all',onClick:playing?stop:()=>this.playReadingVoice(q,parts,0,true)},
          playing?'■ とめる':'▶ つづけて きく'),
        e('span',{role:'status',style:{fontSize:'0.85em',color:'#235c87'}},
          playing?focus+'ばんを よんで いるよ':active?.notice||'ひとつずつでも きけるよ。')):null,
      ...parts.map((part,i)=>{
        const chosen=focus===i+1;
        const speaking=playing&&chosen;
        return e('div',{key:i,'aria-current':speaking?'step':null,style:{display:'grid',
          gridTemplateColumns:'1.65em minmax(0,1fr)'+(active?' auto':''),gap:10,
          background:chosen?'#fff2c9':'#fff',border:'2px solid '+(chosen?'#bd730a':'#d3e3e9'),borderRadius:12,padding:'8px 12px'}},
          e('span',{style:{borderRadius:'50%',height:'1.65em',lineHeight:'1.65em',textAlign:'center',
            color:chosen?'#fff':'#285471',background:chosen?'#945400':'#e5f1fa'}},i+1),
          e('div',null,renderPart(part)),
          active?e('button',{type:'button','data-reading-voice':i+1,style:{alignSelf:'center',padding:'6px 9px'},
            'aria-label':(i+1)+'ばんを '+(speaking?'とめる':'きく'),
            onClick:speaking?stop:()=>this.playReadingVoice(q,parts,i,false)},speaking?'■':'きく'):null);
      }));
    const actions=[{label:early?'ぜんぶ':'全体',step:0,selected:focus===0},
      ...parts.map((_,i)=>({label:(i+1)+(q.reading?.early?'だんらく':q.reading?.scene?'段落':early?'ばん':'番'),step:i+1,selected:focus===i+1}))];
    if(hasQuotes)actions.push({label:early?'かぎかっこの なか':'かぎかっこの中',step:quoteStep,selected:showQuotes});
    return{title,guide,visual,actions};
  }
""";
}
