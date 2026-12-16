namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string PunctuationScript = """
  pickPunctuation(kind,stage){
    // Keep the original sentence in the question so a saved exercise can be
    // reconstructed exactly, even if the example bank changes.
    const sample=items=>items[this.rand(0,items.length-1)];
    const naming=stage<=1||stage===2&&this.rand(0,1)===0;
    const words=['まる（くてん）','てん（とうてん）','かぎかっこ','なかてん'];
    const signs=['。 まる','、 てん','「 ひらく','」 とじる'];
    const make=(example,task,answer,choices,reason,mode)=>({
      topic:'bun',mode:'choices',subtype:'punctuation',punctuation:{kind,mode},
      prompt:example+'\n'+task,answer,choices:this.shuffle(choices),explanation:reason
    });
    if(kind==='range'){
      const word=sample(['ありがとう','ただいま','またね','おはよう','いってきます']);
      const sentence='「'+word+'」と いった。';
      return make('はなした ことばは　'+word,'その ことばだけを かこんだのは？',sentence,
        [sentence,'「'+word+'と」 いった。','「'+word+'と いった。」',word+'「と いった。」'],
        '「 は ことばの まえ、」 は すぐ あと。「と いった」の ぶぶんは せつめいだよ。　'+sentence,'range');
    }
    let before,after,mark,reason,name;
    if(kind==='stop'){
      [before,after]=sample([['あめが やんだ','にじが でた。'],['あさです','おきました。'],['はるが きた','はなが さいた。']]);
      mark=0;name=0;
      reason='ここで ひとつめの ぶんが おわるから、まる（くてん）を つけるよ。';
    }else if(kind==='comma'){
      [before,after]=sample([['りんご','みかん、ぶどうを かった。'],['あか','あお、きいろの はた。'],['いぬ','ねこ、うさぎが いる。']]);
      mark=1;name=1;
      reason='ことばを ならべる ときは、てん（とうてん）で くぎるよ。まだ ぶんは つづくね。';
    }else{
      const speech=sample(['おはよう。','ありがとう。','あそぼう。','おかえり。']);
      mark=this.rand(2,3);name=2;
      before=mark===2?'':'「'+speech;
      after=mark===2?speech+'」':'';
      reason='はなした ことばは、かぎかっこで かこむよ。はじめに ひらいて、おわりに とじよう。';
    }
    const sentence=before+signs[mark][0]+after;
    if(naming)return make(sentence,kind==='speech'?'ことばを かこむ しるしの なまえは？':
      kind==='stop'?'ぶんの おわりの しるしの なまえは？':'ことばの あいだの しるしの なまえは？',
      words[name],words,reason+'　'+sentence,'name');
    const task=kind==='stop'?'2つの ぶんに しよう。':kind==='comma'?'3つ ならべよう。':'ことばを かこもう。';
    return make(before+'□'+after,task+'□に はいるのは？',signs[mark],signs,reason+'　'+sentence,'insert');
  }
  punctuationText(text){
    const e=React.createElement;
    const tokens=String(text).split(/(（　）|[。、「」□])/u).map((part,i)=>i%2?
      e('span',{className:'kt-sign'+(part==='□'||part==='（　）'?' kt-gap':''),key:i},part):this.withFurigana(part));
    return e('span',{className:'kt-sign-text'},...tokens);
  }
  punctuationPrompt(q){
    const e=React.createElement,[sample,task]=q.prompt.split('\n');
    return e('span',{className:'kt-language-example'},
      this.punctuationText(sample),this.punctuationTask(task));
  }
  punctuationTask(task){
    const e=React.createElement;
    return e('span',{className:'kt-language-task'},...task.split(/(?<=。)(?=□)/u).map((part,i)=>e('span',{key:i},part)));
  }
  punctuationActivity(q,step){
    const particle=q.subtype==='particle-blank',mode=particle?'particle':q.punctuation?.mode;
    if(!mode||!Number.isInteger(step)||step<0)return null;
    const e=React.createElement,[source,task]=q.prompt.split('\n');
    const set=mode==='insert'||particle||mode==='range';
    const options=set?q.choices:['しるしを かくす','しるしを みる'];
    if(step>options.length)return null;
    const choice=options[step-1];
    let example=source,guide;
    if(particle){
      guide='（　）は じを いれる ところ。ひとつずつ いれて、こえに だして よもう。';
    }else if(mode==='range'){
      guide=choice?'せんを ひいた ところを よもう。はなした ことばと おなじかな？':'1ばんから 4ばんまで、じゅんに えらんで くらべよう。';
      if(choice)example=choice;
    }else if(mode==='insert'){
      guide=q.punctuation.kind==='stop'?'ひとつめの ぶんを よんだら、いったん とまろう。':
        q.punctuation.kind==='comma'?'ならんだ ものを ひとつずつ よもう。おなじ くぎりに なっているかな？':
        'はなした ことばの まえと あとを みよう。しるしは むかいあうかな？';
      if(choice)example=source.replace('□',choice[0]);
    }else{
      if(step===1)example=source.replace(/[。、「」]/gu,'');
      guide='しるしを かくしたり、もどしたり して よもう。どこで くぎると わかりやすいかな？';
    }
    const sample=particle&&choice?source.split('（　）'):null;
    const parts=mode==='range'&&choice?example.match(/^(.*?「)(.*?)(」.*)$/u):null;
    const line=sample?[this.withFurigana(sample[0]),e('mark',{key:'insert'},choice),this.withFurigana(sample[1])]:
      parts?[this.punctuationText(parts[1]),e('mark',{key:'speech'},parts[2]),this.punctuationText(parts[3])]:this.punctuationText(example);
    const visual=e('div',{className:'kt-language-board','data-language-mode':mode},
      this.punctuationTask(task),
      mode==='range'&&choice?e('div',{className:'kt-speech-target'},source):null,
      e('div',{'aria-live':'polite'},line));
    return {title:particle?'じを いれて よもう':'しるしを くらべよう',visual,guide,
      actions:options.map((label,i)=>({label:mode==='range'?(i+1)+'ばん':label,step:i+1,selected:step===i+1}))};
  }
  punctuationHint(q,miss){
    const kind=q.punctuation?.kind;
    if(q.subtype==='particle-blank')return miss===1?'（　）の あとを よんでみよう。':'「よんでみる」で ひとつずつ ためそう。';
    if(kind==='stop')return miss===1?'どこまでで ひとつの ぶんかな？':'おしまいの しるしを みよう。';
    if(kind==='comma')return miss===1?'ならんだ ものを じゅんに よもう。':'まだ ぶんは つづくよ。くぎりを さがそう。';
    if(kind==='speech'||kind==='range')return miss===1?'はなした ことばは どこから どこまで？':'しるしを 2つ、むかいあわせに しよう。';
    return '';
  }
""";
}
