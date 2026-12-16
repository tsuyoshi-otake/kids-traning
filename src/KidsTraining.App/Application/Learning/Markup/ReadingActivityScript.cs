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
  readingActivity(q,step){
    if(!q||typeof q.prompt!=='string'||q.readingTarget||q.display)return null;
    const grade=q.passageGrade||q.grade,early=grade>=1&&grade<=3,upper=grade>=4&&grade<=6;
    let passage,task;
    if((early||upper)&&q.topic==='dokkai'){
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
    const cuts=stops.length?stops:punctuation.pauses.filter(end=>end<passage.length);
    const parts=[...cuts,passage.length].map((end,i)=>passage.slice(cuts[i-1]||0,end));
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
    const title=early?'てがかり さがし':'手がかりを探そう';
    let guide;
    if(!focus){
      guide=early?'もんだいを よんで、くわしく よみたい ところを えらぼう。':'問いを読んで、くわしく読みたいところを選ぼう。';
    }else if(showQuotes){
      guide=early?'いろの ついた ことばを よもう。だれが いったのかな？':
        '色のついたところは、だれの言葉かな。かっこの外の説明から、話した人や書いた人を探そう。';
    }else if(early){
      if(/わけ|なぜ|ため/.test(task))guide='どうして そうなったのかな。できごとと わけを つなげて みよう。';
      else if(/さき|まえ|つぎ|あと|じゅん/.test(task))guide='なにが さきかな。おきた じゅんに おはなしを いって みよう。';
      else if(/「そ/.test(task))guide='「そ」で はじまる ことばを、ほかの ことばに かえて よめるかな。';
      else if(/気もち|ねがって/.test(task))guide='どんな ことを いったかな。どんな かおを していたかな。';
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
    const visual=e('div',{className:'kt-reading-activity',style:{width:'100%',display:'grid',gap:8,textAlign:'left',
      fontSize:'clamp(18px, 2.1vw, 22px)',lineHeight:1.85,fontWeight:700,color:'#253e52',overflowWrap:'anywhere'}},
      e('div',{style:{padding:'8px 12px',background:'#eef6ff',borderRadius:12,color:'#194e77'}},
        e('strong',{style:{marginRight:'0.7em',fontSize:'0.85em'}},early?'もんだい':'問い'),rich(task)),
      ...parts.map((part,i)=>{
        const chosen=focus===i+1;
        return e('div',{key:i,style:{display:'grid',gridTemplateColumns:'1.65em minmax(0,1fr)',gap:10,
          background:chosen?'#fff2c9':'#fff',border:'2px solid '+(chosen?'#bd730a':'#d3e3e9'),borderRadius:12,padding:'8px 12px'}},
          e('span',{style:{borderRadius:'50%',height:'1.65em',lineHeight:'1.65em',textAlign:'center',
            color:chosen?'#fff':'#285471',background:chosen?'#945400':'#e5f1fa'}},i+1),
          e('div',null,renderPart(part)));
      }));
    const actions=[{label:early?'ぜんぶ':'全体',step:0,selected:focus===0},
      ...parts.map((_,i)=>({label:(i+1)+(early?'ばん':'番'),step:i+1,selected:focus===i+1}))];
    if(hasQuotes)actions.push({label:early?'かぎかっこの なか':'かぎかっこの中',step:quoteStep,selected:showQuotes});
    return{title,guide,visual,actions};
  }
""";
}
