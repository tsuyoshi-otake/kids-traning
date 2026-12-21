namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string DialogueSceneScript = """
  dialogueSceneFor(q){
    if(!q?.prompt?.includes('「')||q.grade<4||q.readingTarget)return null;
    // These are individual utterances, not every pair of quoted words in a text.
    // The quote itself always comes from the prompt. Each row supplies the speaker,
    // setting, illustration, the two parts to connect only after answering,
    // and (for longer quotes) a phrase boundary for the line break.
    if(!this._dialogueScenes)this._dialogueScenes=new Map([
      ['「昼は暑いから朝 走ろう」「朝は道が混むから夕方走ろう」。それぞれが気にしているのは？',[
        ['一人目','sun','heat','昼は暑い','朝に走る','から'],
        ['二人目','path','crowd','朝は道が混む','夕方に走る','から']]],
      ['「歩いて行くと町の様子が分かる」「バスなら早く着く」。二人の意見を比べたメモは？',[
        ['一人目','path','child.walk','歩く','町をよく見られる','行くと'],
        ['二人目','path','bus','バスに乗る','早く着く']]],
      ['「木を植えると夏に日かげができる」「落ち葉のそうじも考えよう」。二つ目の意見で加わった見方は？',[
        ['一人目','grass','treeChild','木を植える','夏に日かげができる','植えると'],
        ['二人目','path','sweep','葉が落ちる','そうじが必要','そうじも']]],
      ['「花を育てよう」「野菜を育てよう」。二つの意見に共通する考えは？',[
        ['一人目','garden','flower','花','植物を育てる'],
        ['二人目','garden','carrot','野菜','植物を育てる']]],
      ['「絵をかこう」とあきが言った。ゆうは「絵に言葉もつけよう」と言った。ゆうがつけ加えたのは？',[
        ['あき','table','picture','かくもの','絵'],
        ['ゆう','table','pictureWords','絵に足すもの','言葉']]],
      ['「お昼に集まろう」とけいが言った。まいは「何時にする？」と聞いた。まいが確かめたいのは？',[
        ['けい','school','child.talk','お昼','時間に幅がある'],
        ['まい','school','ask','何時？','時刻を確かめる']]],
      ['ゆいは「校庭でおにごっこ」、けんは「校庭でなわとび」と言った。二人が同じなのは？',[
        ['ゆい','school','child.run','おにごっこ','場所は校庭'],
        ['けん','school','friend.jump','なわとび','場所は校庭']]],
      ['あやは「朝に本を読もう」、りくは「昼休みに本を読もう」と言った。意見が分かれた点は？',[
        ['あや','sun','child.book','本を読む','時間は朝'],
        ['りく','classroom','friend.book','本を読む','時間は昼休み']]],
      ['「雨でも遊べる場所がいい」「広い場所がいい」。両方の希望に合うのは？',[
        ['一人目','rain','umbrella','雨でも遊びたい','屋根がある','遊べる'],
        ['二人目','grass','space','広い場所がいい','広さも必要']]],
      ['「みんなで体を動かしたい」「ボールを使わない遊びにしよう」。二人の考えに合う遊びは？',[
        ['一人目','grass','child.run','体を動かす','走って遊ぶ','体を'],
        ['二人目','plain','noBall','ボールを使わない','手でタッチする','使わない']]],
      ['お話の会で「小さな子にも絵を見せたい」「両手でにんぎょうを動かしたい」。両方に合う工夫は？',[
        ['希望１','room','picture','絵を見せる','大きくしてはる','子にも'],
        ['希望２','room','play','にんぎょうを動かす','両手をあける','にんぎょうを']]],
      ['「休み時間に遊びたい」「次の授業の前に5分はかたづけたい」。休み時間は15分。両方の希望をかなえる案は？',[
        ['一人目','school','child.run','遊べる時間','15分 − 5分 ＝ 10分'],
        ['二人目','room','broom','かたづけ','最後の5分をとる','前に']]],
      ['【話合い】甲「朝に練習しよう。」乙「朝は電車が少なくて間に合わない。」乙の心配を確かめる質問は？',[
        ['甲','sun','child.run','朝の練習','開始時刻を決めたい'],
        ['乙','path','train','電車が少ない','着ける時刻を確認','少なくて']]],
      ['【話合い】「校庭で花を育てたい」「中庭で花を育てたい」。次に話し合う点は？',[
        ['一人目','school','flower','花を育てる','校庭で'],
        ['二人目','garden','flower','花を育てる','中庭で']]],
      ['【話合い】甲「教室で本を読みたい。」乙「教室で友人と話したい。」二人の希望をともに生かす案は？',[
        ['甲','classroom','child.book','読書','静かな時間をとる'],
        ['乙','classroom','friend.talk','会話','別の時間をとる','友人と']]],
      ['【話合い】甲「学級新聞に全員の作品をのせたい。」乙「一人ずつ作品の説明もつけたい。」一度に使える紙面が限られるとき、両方の希望を生かす案は？',[
        ['甲','table','picture','全員の作品','何号かに分ける','全員の'],
        ['乙','table','pictureWords','作品の説明','毎号の人数を減らす','一人ずつ']]],
      ['【話合い】甲「校庭に木を植えたい。日陰で休めるから。」乙「走る場所が狭くなる。」両者の条件を踏まえた案は？',[
        ['甲','grass','treeChild','日陰で休みたい','木を植える','植えたい。'],
        ['乙','school','friend.run','走る場所が必要','植える範囲をしぼる']]],
      ['【話合い】甲「文化祭で作品を多く見せたい。」乙「通路の広さも残そう。」両立する案は？',[
        ['甲','room','picture','多く見せたい','壁も使う','作品を'],
        ['乙','room','space','通路を広く','床に置きすぎない']]],
      ['【話合い】甲「発表の時間を増やしたい。」乙「質問の時間も必要だ。」話合いを進めるためにまず確かめることは？',[
        ['甲','classroom','child.paper','発表の時間','全体の何分？','時間を'],
        ['乙','classroom','friend.talk','質問の時間','残りは何分？']]],
      ['【話合い】甲「全員の意見を聞きたい。」乙「時間が少ない。」両方の条件に合う方法は？',[
        ['甲','classroom','child.talk','全員から聞く','一人ずつ書く','意見を'],
        ['乙','table','clock','短い時間内','一度に集める']]],
      ['【話合い】甲「雨でもできる行事にしたい。」乙「体を動かす活動がよい。」両者の希望を満たす案は？',[
        ['甲','rain','umbrella','雨でもできる','体育館を使う','できる'],
        ['乙','grass','friend.run','体を動かす','運動会を開く','動かす']]],
      ['【話合い】甲「学校新聞に写真を多く入れたい。」乙「くわしい説明も残したい。」二人の希望を生かす方法は？',[
        ['甲','table','picture','写真を増やす','小さく並べる','写真を'],
        ['乙','table','ruled','説明も残す','文章の場所をとる','説明も']]],
      ['【話合い】甲「文化祭に机を並べ、作品を展示しよう。」乙「発表を聞く席も作りたい。」両方を実現できるか確かめるため、まず必要な情報は？',[
        ['甲','room','picture','作品を置く机','必要な広さを調べる','並べ、'],
        ['乙','room','chair','発表を聞く席','残る広さと比べる','席も']]]
    ]);
    return this._dialogueScenes.get(q.prompt);
  }
  dialogueSceneDiagram(q,worked,focus=0){
    const rows=this.dialogueSceneFor(q);
    if(!rows)return null;
    const art=this.readingArt(),{h,stamp,rect,path,dot,text,ink}=art;
    const speech=[...q.prompt.matchAll(/「([^」]+)」/g)].map(m=>m[1]);
    const content=[],description=[];
    for(const [i,[speaker,place,icon,clue,point,breakAfter]] of rows.entries()){
      const y=3+i*79,color=i?'#934022':'#125683',selected=focus===i+1;
      const scene=this.readingSetting(art,place,87,67);
      if(icon==='heat'){
        scene.push(stamp('child.shade',35,38,57),stamp('drop',54,26,15));
      }else if(icon==='crowd'){
        for(const [n,id] of ['peer','older','fourth','child','friend'].entries())
          scene.push(stamp(id+'.walk',15+n%3*27+(n>2?12:0),n<3?28:46,n<3?32:42));
      }else if(icon==='space'){
        scene.push(path('M11 38H76M21 28L11 38 21 48M66 28L76 38 66 48','none',ink,4));
      }else if(icon==='sweep'){
        scene.push(stamp('broom',46,31,58),stamp('leaf',25,51,27));
      }else if(icon==='noBall'){
        scene.push(stamp('ball',43,34,41),dot(43,34,25,'none','#bc3825',4),path('M26 17L60 51','none','#bc3825',4));
      }else scene.push(stamp(icon,43,37,56));
      const bubble=[rect(2,2,352,71,selected?'#fff2be':i?'#fff1e5':'#e9f6ff',selected?'#a35c00':'none',3,10),
        stamp(i?'friend.talk':'child.talk',33,27,49),
        path('M75 9H247Q257 9 257 19V56Q257 66 247 66H75Q65 66 65 56V42L54 34 65 32V19Q65 9 75 9Z','#fff',color,1.8),
        h('svg',{x:263,y:4,width:87,height:67,viewBox:'0 0 87 67',overflow:'hidden'},...scene)];
      const words=speech[i];
      const split=breakAfter&&words.indexOf(breakAfter)+breakAfter.length;
      const lines=worked?[clue,'→ '+point]:split?[words.slice(0,split),words.slice(split)]:[words];
      for(const [j,line] of lines.entries()){
        const size=Math.min(18,178/line.length);
        bubble.push(text(161,lines.length===1?44:32+j*23,line,worked&&j===1?color:ink,size));
      }
      content.push(h('svg',{x:2,y,width:356,height:75,viewBox:'0 0 356 75','aria-hidden':true,
        'data-setting':place,'data-speaker':speaker},...bubble),text(35,y+68,speaker,color,15));
      description.push(speaker+(worked?'、'+clue+' → '+point:'「'+words+'」'));
    }
    return h('svg',{viewBox:'0 0 360 160',role:'img','aria-label':description.join('。'),focusable:'false',
      'data-diagram':'reading-scene','data-dialogue':true,strokeLinejoin:'round',strokeLinecap:'round'},...content);
  }
  dialogueSceneActivity(q,step){
    const rows=this.dialogueSceneFor(q);
    if(!rows)return null;
    const base=this.readingActivity(q,step);
    if(!base)return null;
    const first=base.actions.length;
    const focus=step===first||step===first+1?step-first+1:0;
    const actions=base.actions.map(a=>({...a,selected:!focus&&a.selected}));
    rows.forEach(([speaker],i)=>actions.push({label:speaker,step:first+i,selected:focus===i+1}));
    const visual=React.createElement('div',{style:{width:'100%',display:'grid',gap:8}},
      this.dialogueSceneDiagram(q,false,focus),base.visual);
    const guide=focus?'色のついたふきだしを読もう。もう一つのふきだしと、同じところやちがうところはどこかな？':base.guide;
    return {...base,visual,actions,guide};
  }
""";
}
