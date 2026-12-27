namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildShapeQuestionScript()
    {
        return """
  pickShape(p){
    const g=this.effectiveGrade(p),stage=this.topicStage(p,'shape'),Q=[];
    const sq=(prompt,answer,pool,explanation,figureKind,details={})=>{
      const rotate=g>=2&&stage>=2&&['square','rectangle','rightTriangle','triangle'].includes(figureKind)
        &&details.subtype!=='shape-cut'&&details.subtype!=='rect-perimeter';
      const turnDegrees=rotate?[0,0,-20,20,90][this.rand(0,figureKind==='square'?3:4)]:0;
      return {topic:'shape',mode:'choices',prompt,answer,choices:this.pick4(answer,pool),explanation,
        isShape:!!figureKind&&figureKind!=='join',figureKind,turnDegrees,...details};
    };
    if(g===1&&stage===1){
      Q.push(()=>sq('この かたちの なまえは？','まる',['さんかく','しかく','ほし'],'ふちを ゆびで なぞろう。かどが なくて、ぐるっと まるいね。','circle'));
      Q.push(()=>sq('この かたちの なまえは？','さんかく',['まる','しかく','ほし'],'かどが 3つ ある かたちは「さんかく」。','triangle'));
      Q.push(()=>sq('この かたちの なまえは？','しかく',['まる','さんかく','ほし'],'ながさが ちがう ところが あっても、かどが 4つ あるね。','rectangle'));
      Q.push(()=>sq('この かたちの なまえは？','しかく',['まる','さんかく','ほし'],'かどが 4つ ある かたちは「しかく」。','square'));
      Q.push(()=>sq('さんかくの かどは いくつ？','3つ',['4つ','2つ','5つ'],'かどを ひとつずつ ゆびで さそう。1、2、3。ぜんぶで 3つ。','triangle'));
    }
    if(g===1&&stage>=2){
      Q.push(()=>sq('この かたちに にて いる ものは？','ボール',['ティッシュの はこ','ジュースの かん','ほん'],'ボールは うえから みても よこから みても まるいね。','sphere'));
      Q.push(()=>sq('この かたちに にて いる ものは？','ティッシュの はこ',['ボール','ジュースの かん','ビーだま'],'はこを くるっと まわしても、しかくい めんが みえるよ。','box'));
      Q.push(()=>sq('この かたちに にて いる ものは？','ジュースの かん',['ボール','ティッシュの はこ','ほん'],'つつの かたちだね。うえと したが まるくて、よこが まがって いるよ。','cylinder'));
      Q.push(()=>sq('かんの そこを かみに うつすと、どんな かたち？','まる',['さんかく','しかく','ほし'],'かんの そこの ふちを ぐるっと なぞると、まるに なるよ。','cylinder',{subtype:'shape-trace'}));
    }
    if(g===1&&stage>=3){
      Q.push(()=>sq('この はこの そこを かみに うつすと、どんな かたち？','しかく',['まる','さんかく','ほし'],'はこの そこも たいらな めんだね。ふちを なぞると、かどが 4つ できるよ。','box',{subtype:'shape-trace'}));
      Q.push(()=>sq('この かんを よこに たおすと、どうして ころがるの？','よこが まるく まがって いる',['そこが しかくい','かどが 4つ ある','どこも たいら'],'まるく まがった ところが、つぎつぎに ゆかに つくから ころがるよ。','cylinder',{subtype:'shape-roll'}));
      Q.push(()=>sq('この ボールを よこから みると、どんな かたち？','まる',['さんかく','しかく','ほし'],'ボールは どこから みても まるいね。だから どちらにも ころがるよ。','sphere'));
      Q.push(()=>sq('この はこを つみやすいのは どうして？','うえと したが たいら',['かどが ない','どこも まるい','めんが 1つだけ'],'たいらな めん どうしが ぴったり かさなるよ。','box'));
    }
    if(g===1&&stage>=4){
      Q.push(()=>sq('おなじ さんかくを 2まい あわせて つくれる かたちは？','しかく',['まる','ボールの かたち','つつの かたち'],'ながい へん どうしを くっつけよう。そとの かどが 4つに なるよ。','join'));
      Q.push(()=>sq('はこの たいらな ところを なんという？','めん',['へん','かど','まる'],'はこの たいらな ところが「めん」。いろの こい ところを ゆびで なぞろう。','box'));
    }
    if(g>=2&&stage<=3){
      const round=g===2?'まる':'円';
      if(g===2&&stage===1){
        Q.push(()=>sq('この 形の なまえは？','三角形',['四角形','正方形',round],'まっすぐな 3本の へんで かこまれた 形は 三角形だよ。','triangle'));
        Q.push(()=>sq('この 形の なまえは？','四角形',['三角形','正方形',round],'まっすぐな 4本の へんで かこまれた 形は 四角形だよ。','quadrilateral'));
      }
      Q.push(()=>sq('この 形の なまえは？','正方形',['三角形','直角三角形',round],'4つの かどが みんな 直角で、4つの へんの 長さも みんな 同じ。だから 正方形だよ。','square'));
      Q.push(()=>sq('この 形の なまえは？','長方形',['正方形','直角三角形',round],'4つの かどが みんな 直角の 四角形は 長方形。この 図では、となりあう へんの 長さが ちがうね。','rectangle'));
      if(g>=3||stage>=2)Q.push(()=>sq('この 形の なまえは？','直角三角形',['正方形','長方形',round],'小さな しかくの しるしは 直角。直角が 1つ ある 三角形は 直角三角形だよ。','rightTriangle'));
      Q.push(()=>sq('三角形の へんの 数は？','3',['4','2','6'],'三角形を かこむ まっすぐな 線が へん。ぐるっと たどると 3本 あるよ。','triangle',{partTask:'count-sides'}));
      Q.push(()=>sq('四角形の ちょう点の 数は？','4',['3','2','6'],'へんと へんが つながる ところが ちょう点。ぐるっと かぞえると 4つ。','quadrilateral',{partTask:'count-vertices'}));
      if(g>=3||stage>=3)Q.push(()=>sq('はこの形の 面の 数は？','6',['4','8','12'],'上と下、前とうしろ、右と左。2つずつ あるから 2＋2＋2＝6つ。','box'));
    }
    if((g===2&&stage>=3)||(g>=3&&stage>=2)){
      Q.push(()=>sq('はこの形の ちょう点の 数は？','8',['6','4','12'],'手前に 4つ、おくに 4つ。4＋4＝8つ。','vertices'));
      Q.push(()=>sq('はこの形の へんの 数は？','12',['6','8','10'],'たて、よこ、高さの むきに 4本ずつ。4＋4＋4＝12本。','edges'));
    }
    if(g===2&&stage>=2){
      // Naming a shape and comparing its properties are separate tasks.
      Q.push(()=>sq('この 三角形を かこむ まっすぐな 線の 1つを 何と いう？','へん',['ちょう点','面','直角'],'ちょう点から つぎの ちょう点までの まっすぐな 線が へんだよ。','triangle',{subtype:'shape-parts',partTask:'name-side'}));
      Q.push(()=>sq('この 四角形で、となりあう 2つの へんが つながる 点の 名前は？','ちょう点',['へん','面','直角'],'へんと へんが つながる 点を、ちょう点と いうよ。図には 4つ あるね。','quadrilateral',{subtype:'shape-parts',partTask:'name-vertex'}));
      Q.push(()=>{
        const kind=['square','rectangle','rightTriangle','triangle'][this.rand(0,3)];
        const count=kind==='triangle'?0:kind==='rightTriangle'?1:4;
        const reason=count===0?'三角じょうぎの 直角に ぴったり あう かどが ないね。':
          count===1?'小さな しかくの しるしが ある かどだけが 直角だよ。':
          '三角じょうぎの 直角を あてると、4つの かどに ぴったり あうよ。';
        return sq('この 形の 直角は いくつ？',count?count+'つ':'なし',['なし','1つ','2つ','4つ'],reason,kind,{subtype:'shape-right-angles'});
      });
      Q.push(()=>{
        const square=Math.random()<.5,all='4つとも 同じ',pairs='長い 2つと みじかい 2つ';
        return sq('この 四角形の へんの 長さは？',square?all:pairs,[square?pairs:all,'3つだけ 同じ','4つとも ちがう'],
          square?'どの へんを かさねても ぴったり あうよ。4つとも 同じ 長さだね。':
          'むかいあう へんを くらべよう。長い へんが 2つ、みじかい へんが 2つ あるね。',
          square?'square':'rectangle',{subtype:'shape-side-lengths'});
      });
    }
    if(g===2&&stage>=3){
      Q.push(()=>{
        const forms=[
          ['3本の 直線で かこまれた 形を 何と いう？','三角形',['四角形','まる','長方形'],'3本の 直線で かこまれた 形が 三角形。','triangle'],
          ['4本の 直線で かこまれた 形を 何と いう？','四角形',['三角形','まる','直角三角形'],'4本の 直線で かこまれた 形が 四角形。','quadrilateral'],
          ['三角形の ちょう点の 数は？','3つ',['2つ','4つ','6つ'],'2つの へんが つながる ところを かぞえよう。3つ あるね。','triangle','count-vertices'],
          ['四角形の へんの 数は？','4本',['2本','3本','6本'],'ちょう点から つぎの ちょう点までが 1つの へん。1しゅう すると 4本だよ。','quadrilateral','count-sides'],
          ['長方形には 直角の かどが いくつ ある？','4つ',['1つ','2つ','3つ'],'長方形は 4つの かどが みんな 直角。','rectangle'],
          ['正方形には 直角の かどが いくつ ある？','4つ',['1つ','2つ','3つ'],'正方形の 4つの かどは、どれも 紙の すみと 同じ 直角だよ。','square'],
          ['直角三角形には 直角の かどが いくつ ある？','1つ',['2つ','3つ','4つ'],'しるしの ある かどを 見よう。直角が 1つ ある 三角形だね。','rightTriangle'],
          ['正方形の 4つの へんの 長さは どう なって いる？','4つとも 同じ',['長い 2つと みじかい 2つ','みんな ちがう','3つだけ 同じ'],'正方形は 4つの へんの 長さが みんな 同じ。','square'],
          ['長方形の むかいあう へんの 長さは どう なって いる？','同じ',['ちがう','たての へんが いつも 長い','よこの へんが いつも 長い'],'むかいあう へんを ぴったり かさねられるよ。どちらの くみも 同じ 長さだね。','rectangle']
        ];
        const [prompt,answer,pool,explanation,kind,partTask]=forms[this.rand(0,forms.length-1)];
        return sq(prompt,answer,pool,explanation,kind,{subtype:'shape-define',partTask});
      });
    // 四角形を 切る: むかいあう ちょう点を むすぶ 直線で 切ると 直角三角形が 2つ。
    Q.push(()=>{const square=Math.random()<.5;return sq('この '+(square?'正方形':'長方形')+'を、むかいあう ちょう点を むすぶ 直線で 切ると、どんな 形が 2つ できる？','直角三角形',['正方形','長方形','まる'],'直角の かどが 1つずつ 三角形に のこるので、直角三角形が 2つ できる。',square?'square':'rectangle',{subtype:'shape-cut'});});
    // 長方形・正方形の まわりの 長さ。
    Q.push(()=>{const square=Math.random()<.5,a=this.rand(2,9);let b=square?a:this.rand(2,9);if(!square&&b===a)b=a===9?2:a+1;const total=2*(a+b),answer=total+'cm';return sq(square?'1つの へんが '+a+'cmの 正方形。まわりの 長さは？':'たて '+a+'cm、よこ '+b+'cmの 長方形。まわりの 長さは？',answer,(square?[a*2,a*3,total+4]:[a+b,a*2+b,total+2]).map(v=>v+'cm'),square?'正方形は 4つの へんが 同じ 長さ。'+[a,a,a,a].join('+')+'='+total+'cm。':'長方形は むかいあう へんが 同じ 長さ。'+[a,b,a,b].join('+')+'='+total+'cm。',square?'square':'rectangle',{subtype:'rect-perimeter',sides:[a,b]});});
    }
    if(g===2&&stage>=4){
    // はこの形: 同じ 形の 面・さいころの形・ひごと ねんどだまで つくる。
    Q.push(()=>{
      const forms=[
        ['たて 3cm、よこ 5cm、高さ 4cmの はこ。同じ 形で 同じ 大きさの 面は いくつずつ ある？','2つずつ',['3つずつ','4つずつ','6つずつ'],'上と下、前とうしろ、右と左。むかいあう 2つずつが 同じ 形で 同じ 大きさだよ。','box',{edgeLengths:[3,5,4]}],
        ['さいころの形の 面は、どんな 形？','正方形',['直角三角形','三角形','まる'],'さいころの形は 6つの 面が みんな 同じ 大きさの 正方形。どの 面も 4つの へんが 同じ 長さで、4つの かどが 直角。','cube'],
        ['ひごと ねんどだまで はこの形を つくる。ねんどだまは 何こ いる？','8こ',['6こ','12こ','4こ'],'ちょう点に ねんどだまを おくよ。手前に 4こ、おくに 4こで 8こ。','vertices'],
        ['ひごと ねんどだまで はこの形を つくる。ひごは 何本 いる？','12本',['8本','6本','10本'],'ひごは へんに なるよ。たて、よこ、高さに 4本ずつで 12本。','edges']
      ];
      return {...sq(...forms[this.rand(0,forms.length-1)]),subtype:'box-build'};
    });
    // はこの形の へん: 同じ 長さの へんは 4本ずつ。
    Q.push(()=>{const dims=this.shuffle([3,4,5,6,7,8]).slice(0,3),ask=dims[this.rand(0,2)];return{...sq('たて '+dims[0]+'cm、よこ '+dims[1]+'cm、高さ '+dims[2]+'cmの はこの形を ひごで つくる。'+ask+'cmの ひごは 何本 いる？','4本',['2本','3本','6本','8本'],'同じ 長さの へんは 4本ずつ ある。'+ask+'cmの ひごは 4本。','edges'),subtype:'box-edges',edgeLengths:dims,edgeLength:ask};});
    }
    if(g>=3&&stage>=2){
    if(g===3&&stage>=3)Q.push(()=>{
      const a=this.rand(2,9);
      return sq('1つの へんが '+a+'cmの 正三角形。まわりの 長さは？',3*a+'cm',[a+'cm',2*a+'cm',4*a+'cm'],
        '3つの へんが みんな '+a+'cmだね。'+a+' × 3 = '+3*a+'cm。','equilateral',{subtype:'triangle-perimeter'});
    });
    if(g===3&&stage>=4)Q.push(()=>{
      const k=this.rand(1,4),side=7*k,base=5*k,total=side*2+base;
      return sq('二等辺三角形の まわりは '+total+'cm。しるしの ある へんは 1つ '+side+'cm。下の へんは？',base+'cm',
        [side+'cm',(total-side)+'cm',2*side+'cm'],'しるしの ある 2つで '+side+' × 2 = '+2*side+'cm。のこりは '+total+' − '+2*side+' = '+base+'cm。',
        'isosceles',{subtype:'triangle-missing-side'});
    });
    const trianglePrompt='同じ しるしは 同じ 長さです。へんの 長さで 分けると、この 三角形は？';
    Q.push(()=>sq(trianglePrompt,'正三角形',['2つだけ 同じ 長さの 三角形','3つとも 長さが ちがう 三角形','正方形'],'3つの へんに 同じ しるしが あるね。3つとも 同じ 長さの 三角形は 正三角形。','equilateral'));
    Q.push(()=>sq(trianglePrompt,'二等辺三角形',['正三角形','3つとも 長さが ちがう 三角形','正方形'],'左と右の へんに 同じ しるしが あるね。下の へんは みじかいよ。2つの へんの 長さが 同じ 三角形は 二等辺三角形。','isosceles'));
    Q.push(()=>{
      const equal=Math.random()<.5;
      return sq('同じ しるしは 同じ 長さです。この 三角形の へんの 長さは 何しゅるい？',equal?'1しゅるい':'2しゅるい',
        ['1しゅるい','2しゅるい','3しゅるい','4しゅるい'],
        equal?'3つとも 同じ しるしだね。どの へんも 同じ 長さだから 1しゅるい。':
        'しるしの ある 2つは 同じ 長さ。下の へんは みじかいので、長さは 2しゅるいだよ。',
        equal?'equilateral':'isosceles',{subtype:'triangle-lengths'});
    });
    Q.push(()=>{const r=this.rand(2,9);return sq('半径 '+r+'cm の 円の 直径は？',(r*2)+'cm',[r+'cm',(r*4)+'cm',(r*2+2)+'cm',(r+2)+'cm'],'中心から 右と左に 半径を 1本ずつ。直径は 半径の 2ばい。'+r+'×2='+(r*2)+'cm。','circle',{radius:r});});
    Q.push(()=>{const d=this.rand(2,8)*2;return sq('直径 '+d+'cm の 円の 半径は？',(d/2)+'cm',[d+'cm',(d/2+1)+'cm',(d*2)+'cm'],'中心で 直径を 2つに 分けると、半分が 半径。'+d+'÷2='+(d/2)+'cm。','circle',{diameter:d});});
    Q.push(()=>sq('どこから 見ても 円に 見える 形は？','球',['円','正方形','はこの形'],'ボールを 上から 見ても、よこから 見ても 円に 見えるよ。','sphere'));
    Q.push(()=>sq('コンパスで 円を かくとき、はりを おく 点は？','中心',['半径','直径','角'],'コンパスの はりを おく 点が 円の 中心。','center'));
    Q.push(()=>sq('コンパスの ひらきは 円の 何を あらわす？','半径',['直径','中心','角'],'中心から 円までの コンパスの ひらきが 半径。','compass'));
    Q.push(()=>sq('1つの 点から まっすぐ のびる 2本の 線が つくる 形を なんと いう？','角',['円','へん','ちょう点'],'2本の 線の 間に できる 形が 角。','angle'));
    }
    if(stage>=2&&(g>=3||g===2&&stage<=3)){
      Q.push(()=>sq('紙を おり、おり目を ぴったり かさねて もう 1かい おると、できる かどを なんと いう？','直角',['へん','直線','三角形'],'おり目と おり目が 作る かどは 直角。三角じょうぎの 直角と かさなるよ。','rightAngle'));
    }
    return this.practiceVariant(p,Q);}
""";
    }
}
