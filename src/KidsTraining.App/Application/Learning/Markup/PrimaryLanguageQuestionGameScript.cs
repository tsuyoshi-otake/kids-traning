namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string PrimaryLanguageQuestionGameScript = """
  primaryLanguageQuestionGame(q,step){
    if(!Number.isSafeInteger(step)||step<0)return null;
    if(q.subtype==='particle-blank')return this.particleCardGame(q,step);
    const target=/^([1-3])(.+)$/.exec(q.readingTarget);
    if(!target||step>7)return null;
    const goal=Number(target[1]),unit=target[2];
    const row=this.japaneseCounters().find(([what,suffix])=>unit===suffix&&q.prompt.startsWith(what+'を'));
    if(!row)return null;
    const [what,,sounds]=row,check=step>=4,n=step%4,done=check&&n===goal;
    const e=React.createElement,picture=this.counterSymbol(unit);
    const icons=Array.from({length:3},(_,i)=>e('span',{key:i,'aria-hidden':true,style:{
      display:'inline-block',fontSize:'clamp(24px, 7vw, 38px)',margin:'0 2px',minWidth:'1.6em',
      borderRadius:12,background:i<n?'#fff1c2':'#e9f0f6'}},i<n?picture:'・'));
    const visual=this.questionGameBoard('いくつ あるかな？',[
      e('div',null,this.withFurigana(what),e('div',null,...icons)),
      n?n+unit+'　'+sounds[n-1]:'まだ ないよ'
    ]);
    const actions=done?[{label:'もう いちど',step:0}]:[
      {label:'＋ 1',step:n+1,disabled:n===3},{label:'− 1',step:n-1,disabled:n===0},
      {label:'かずを たしかめる',step:4+n,disabled:!n||check}];
    const guide=done?'ぴったり！ 「'+sounds[n-1]+'」と こえに だして みよう。':
      check?(n<goal?'もう すこし ふやそう。':'おおいよ。へらして みよう。'):
      'ひとつずつ ふやして、もんだいと おなじ かずに しよう。';
    return {title:'かぞえて みよう',launcher:'かぞえかたゲーム',visual,guide,actions};
  }
  particleCardGame(q,step){
    const [sentence,request]=q.prompt.split('\n');
    const match=/^(.+)（　）\s*(.+)$/.exec(sentence),sound=/「([わおえ])」/.exec(request)?.[1];
    const role={わ:'だれの おはなし？',お:'なにを？',え:'どこへ？'}[sound];
    if(!match||!role||step>2+q.choices.length)return null;
    const [,word,rest]=match,letter=q.choices[step-3],done=letter===q.answer;
    const e=React.createElement;
    const line=e('div',null,this.withFurigana(step===0?'□':word),'　',
      e('mark',null,letter||'？'),'　',this.withFurigana(rest));
    const start=step<=1;
    const actions=start?[word,rest].map((label,i)=>({label,step:i===0?2:1,disabled:i===1&&step===1})):
      done?[{label:'もう いちど',step:0}]:q.choices.map((label,i)=>({label,step:i+3,selected:label===letter,disabled:label===letter}));
    const guide=start?(step?'その ことばは うしろに あるね。':'')+role+'　□に おく ことばを えらぼう。':
      done?'つながった！ ぶんを こえに だして よもう。':
      (letter?'べつの じも ためそう。':'')+'「'+sound+'」と よむ じょしで つなごう。';
    return {title:'ことばを つなごう',launcher:'じょしゲーム',guide,actions,
      visual:this.questionGameBoard(start?'ことばの カード':'つなぐ じの カード',[line])};
  }
""";
}
