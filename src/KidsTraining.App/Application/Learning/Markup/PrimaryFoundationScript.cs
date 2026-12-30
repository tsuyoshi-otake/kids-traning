namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string PrimaryFoundationScript = """
  primaryFoundation(q,skill,reason){
    const grade=Number(q?.grade),topic=q?.topic;
    if(!Number.isInteger(grade)||grade<1||grade>6||!skill)return null;
    // Ask about one prerequisite with a different example. Unit selection,
    // answer order and scoring are owned by the shared recovery flow.
    if(grade<=3){
      const answer=String(q.answer??'');
      if((topic==='add'||topic==='sub')&&skill==='two-steps')return topic==='add'?
        ['まえから じゅんに','2 ＋ 1 ＋ 4を まえから けいさんするよ。はじめに するのは？','2 ＋ 1','1 ＋ 4',
          'ひだりの 2つが さきだよ。2 ＋ 1 ＝ 3。つぎに、その 3に 4を たそう。']:
        ['まえから じゅんに','9 − 4 − 1を まえから けいさんするよ。はじめに するのは？','9 − 4','4 − 1',
          'ひだりの 2つが さきだよ。9 − 4 ＝ 5。つぎに、のこった 5から 1を ひこう。'];
      if((topic==='add'||topic==='sub')&&(skill==='regroup'||skill==='plain')){
        if(skill==='regroup'){
          if(topic==='add'){
            const n=Number(q.n1)===8?7:8;
            return ['10を つくる',n+'に あと いくつ たすと 10？',String(10-n),String(9-n),
              n+'から 10まで、あと '+(10-n)+'こ。たす かずを わけて、さきに 10を つくろう。'];
          }
          const take=Number(q.b)===7?6:7;
          return ['10から ひく','10の まとまりから '+take+'こ とると、のこりは？',String(10-take),String(take),
            '10は '+take+'と '+(10-take)+'。10から ひいて、のこった かずに ばらの ぶんを たそう。'];
        }
        const add=topic==='add',n=answer===(add?'5':'3')?4:3;
        return add?['あわせる','あかい たまが '+n+'こ。あおい たまが 2こ。あわせて？',(n+2)+'こ',n+'こ',
          n+'から 2つ すすむよ。'+(n+1)+'、'+(n+2)+'と かぞえよう。']:
          ['とりのぞく','たまが '+(n+2)+'こ。2こ とると、のこりは？',n+'こ','2こ',
          (n+2)+'から 2つ もどるよ。'+(n+1)+'、'+n+'と かぞえよう。'];
      }
      if(topic==='story'){
        if(skill==='total'||skill==='add-expression')return ['ふえる おはなし','すずめが 3わ。あとから 2わ きたよ。いまの かずを もとめる しきは？','3 ＋ 2','3 − 2',
          'あとから きた ぶんだけ ふえるね。はじめの 3わに 2わを たそう。'];
        if(skill==='remaining'||skill==='subtract-expression')return ['へる おはなし','ふうせんが 6こ。2こ とんで いったよ。のこりを もとめる しきは？','6 − 2','6 ＋ 2',
          'とんで いった ぶんだけ へるね。はじめの 6こから 2こを ひこう。'];
      }
      if(grade>=2&&topic==='mul'&&/^table-[1-9]x[1-9]$/.test(skill)){
        const each=Number(skill[6]),groups=skill[8]==='2'?3:2;
        const sum=Array(groups).fill(each).join(' ＋ ');
        return ['ひとつぶんと いくつぶん','1さらに '+each+'こずつ、'+groups+'さら。たしざんに なおすと？',sum,sum+' ＋ '+each,
          'さらの かずだけ '+each+'を ならべて たすよ。'+each+' × '+groups+'と おなじだね。'];
      }
      if(grade>=2&&topic==='shape'&&(skill==='type-shape-right-angles'||skill==='shape-rightTriangle'))
        return ['ちょっかくを さがす','かみの すみが かどに ぴったり。2つの へんも かさなったよ。この かどは？','ちょっかく','ちょっかくより せまい',
          'かみの すみの ひらきが ちょっかくだよ。むきを かえても ひらきは かわらないよ。'];
      if(grade===3&&topic==='div'){
        const n=Number(q.n)===6||Number(q.n)===7?4:3,total=n*2;
        if(skill==='share')return ['ひとりぶん','シール '+total+'まいを 2人で おなじ かずに わけると、ひとり なんまい？',n+'まい','2まい',
          'ひとりに 1まいずつ、'+n+'かい くばろう。'+n+' × 2 ＝ '+total+'で たしかめられるよ。'];
        if(skill==='group')return ['いくつぶん','シール '+total+'まいを 2まいずつ ふくろに いれると、ふくろは いくつ？',n+'ふくろ','2ふくろ',
          '2まいで ひとくみ。'+total+'まいを 2まいずつ かこむと、'+n+'くみ できるよ。'];
        if(skill==='remainder')return ['あまり','シール '+(total+1)+'まいを 2まいずつ わけると、あまりは？','1まい',n+'まい',
          '2まいの くみが '+n+'こで '+total+'まい。くみに はいらない 1まいが あまりだよ。'];
      }
      if(topic==='bun'){
        switch(skill){
          case 'particle-は':return ['はなしの はじめ','「くま（　）おおきい。」くまの ことを はなすよ。','は','わ',
            '「くまは」と つなぐ ときは「わ」と よんでも「は」と かくよ。'];
          case 'particle-を':return ['なにを する？','「くつ（　）はく。」なにを はくのかな？','を','お',
            'はく ものは くつ。「くつを」と つなぐ ときは「を」だよ。'];
          case 'particle-へ':return ['いきさき','「うみ（　）むかう。」いきさきを あらわす もじは？','へ','え',
            'むかう さきを しめす ときは「え」と よんでも「へ」と かくよ。'];
          case 'sign-stop':
          case 'sign-comma':{
            const stop=skill==='sign-stop';
            return ['まると てん',stop?'「ひが でた□ とりが ないた。」ぶんを 2つに わけよう。':'「いぬ□ ねこ、うさぎ」3つを ならべよう。',
              stop?'。 まる':'、 てん',stop?'、 てん':'。 まる',
              stop?'ひとつの ぶんが おわった しるしは「。」だよ。':'ならべた ことばの あいだは「、」で くぎるよ。'];
          }
          case 'sign-speech':
          case 'sign-range':return ['はなした ことば','ねこが「まって」と いった。ねこが はなしたのは どこ？','まって','まってと いった',
            'かぎかっこの なかを よもう。「と いった」は ねこが はなした ことばの そとだよ。'];
          case '主語':
          case '述語':{
            const subject=skill==='主語';
            return ['なにが どうする','「かぜが ふく。」'+(subject?'なにが？':'どうする？'),subject?'かぜが':'ふく',subject?'ふく':'かぜが',
              '「なにが」に あたるのは「かぜが」。「どうする」に あたるのは「ふく」だよ。'];
          }
        }
      }
      if(topic==='dokkai'){
        if(skill==='reason')return ['わけを さがす','あついので、ぼうしを かぶった。なぜ かぶったの？','あついから','さむいから',
          '「ので」の まえを よんでみよう。「あつい」が かぶった わけだね。'];
        if(skill==='sequence')return ['できごとの じゅん','たねを まいた。そのあと、みずを やった。さきに したのは？','たねを まいた','みずを やった',
          '「そのあと」は つぎの できごとの しるし。さきに した ことは その まえに あるよ。'];
      }
      return null;
    }

    if(grade===4&&topic==='kazu'){
      if(skill==='large-unit-count'||skill==='large-unit-compose')
        return ['万をひとまとまりにする','1万のまとまりが6こ。合わせていくつ？','6万','6000',
          'まず、まとまりの数を数えるよ。1万が6こだから、6に「万」をつけるよ。'];
      if(skill==='divide-two-digit')return ['商の見当','46の中に、12は最大で何回入る？','3回','4回',
        '12 × 3 ＝ 36、12 × 4 ＝ 48。46をこえないのは36だから、3回入るよ。'];
      if(skill==='round-place')return ['四捨五入する位','362を十の位までのがい数にするとき、四捨五入する数字は？','一の位の2','十の位の6',
        '残すのは十の位までだよ。一つ右の2は5より小さいので、360になるよ。'];
    }
    if(grade===5&&topic==='kazu'&&(skill==='find-divisors'||skill==='common-divisors'))
      return ['わり切れる数','14まいのカードを同じ数ずつ、あまりなく分けられるのは？','7人','4人',
        '14 ÷ 7 ＝ 2。あまりが0になる7は、14の約数だよ。'];
    if(grade===5&&topic==='shape'&&skill==='triangle-area')
      return ['三角形の面積','長方形を対角線で二つに分けたよ。三角形一つの面積を長方形と比べると？','半分','2倍',
        '同じ形、同じ大きさの三角形が二つできるよ。だから底辺と高さをかけた後、2でわるよ。'];
    if(grade===5&&topic==='chart'&&skill==='percent-part'){
      if(reason==='conditions')return ['もとにする量','本が40冊あり、そのうち25％が物語です。100％にあたるのは？','全部の40冊','物語の本だけ',
        '「そのうち」の前にある40冊が全体だよ。全体を100％として、物語の割合を考えるよ。'];
      return ['割合を小数にする','30％を小数で表すと？','0.3','3',
        '100％が1だから、30％は30を100でわるよ。もとの量に0.3をかけると、その30％を求められるよ。'];
    }
    if(grade>=5&&topic==='chart'&&skill==='mean-value')
      return ['平均の分け方','3人が取った点は2点、4点、6点。合計12点を同じ点に分ける式は？','12 ÷ 3','12 ÷ 6',
        '平均は合計を人数でわって求めるよ。3人なので、12 ÷ 3 で1人分は4点だよ。'];
    if(grade===6&&topic==='frac'&&(skill==='divide-by-reciprocal'||skill==='find-reciprocal'))
      return ['逆数','4/7 にかけると1になる数は？','7/4','4/7',
        '分子と分母を入れかえるよ。4/7 × 7/4 は分子も分母も28になるので、答えは1だよ。'];
    if(grade===6&&topic==='chart'){
      if(skill==='inverse-proportion')return ['反比例','同じ12まいの紙を等しく分けるよ。人数が2倍になると、1人分は？','半分','2倍',
        '2人なら6まいずつ、4人なら3まいずつ。人数と1人分をかけた数は12のままだよ。'];
      if(skill==='median-value')return ['中央値','9、1、5の三つの数。小さい順に並べたときの真ん中は？','5','1',
        'まず1、5、9と並べかえるよ。前と後ろに一つずつ数がある5が中央値だよ。'];
    }
    if(topic==='bun'){
      if(grade===4&&skill==='connect-cause-effect')return ['原因と結果','「風が強まった。だから、旗がゆれた。」原因はどちら？','風が強まったこと','旗がゆれたこと',
        '「だから」の前が原因、後ろが結果だよ。「なぜ旗がゆれたか」と聞いてみよう。'];
      if(grade===4&&skill==='choose-connective')return ['話の流れ','「空は晴れた。□、風はまだ強い。」予想とちがう話へ移る言葉は？','しかし','だから',
        '晴れても風は強いままだね。前から予想したこととちがう内容には「しかし」を使うよ。'];
      if(grade<=5&&['identify-fact','identify-opinion','fact-versus-opinion'].includes(skill))
        return ['事実と意見','実際に数えて確かめられる文はどちら？','花が七つさいた。','花は美しい。',
          '花の数はだれでも確かめられる事実だよ。「美しい」は見た人の感じ方だね。'];
      if(grade>=5&&skill==='quote-exactly')return ['言葉を引用する','資料には「朝だけ門を開く」とあるよ。そのまま引用したのは？','「朝だけ門を開く」','「朝に門を開く」',
        '「だけ」がないと、ほかの時間も開くかもしれないね。引用では、もとの言葉を変えずに写すよ。'];
      if(grade>=5&&skill==='support-claim')return ['主張を支える理由','「水道をもう一つ増やしたい。」この考えを支える事実は？','毎日、十人が水をくむ順番を待つ。','水道の近くに花がさいている。',
        '順番を待つ人の多さは、水道を増やしたい理由になるね。主張に結びつく事実を選ぼう。'];
      if(grade===6&&skill==='subject-predicate-agreement')return ['文の初めと終わり','「私の目標は、毎日1ページずつ□」どう結ぶと自然？','読むことです。','読みます。',
        '「目標は何ですか」とたずねよう。「読むことです」と結ぶと、何が目標か伝わるよ。'];
    }
    if(grade>=5&&topic==='goi'&&['identify-keigo-actor','honorific-verbs','humble-verbs','match-keigo-actors'].includes(skill))
      return ['敬語と動作の主','「私が校長先生にお話をうかがう。」話を聞くのはだれ？','私','校長先生',
        '「うかがう」は、自分の側が「聞く」ことをへりくだって表す言葉だよ。まず動作をする人を見つけよう。'];
    return null;
  }
""";
}
