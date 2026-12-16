namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Diagram questions can use the same picture for two different operations.
    // Select the teaching point by skill, then use the given measurements to choose a cue.
    private const string ElementaryMathCoachScript = """
  elementaryMathCoachHint(q,answer,miss){
    if(!q||q.mode!=='choices'||![4,5,6].includes(q.grade)||!['kazu','shape','chart','frac'].includes(q.topic)||
       (!q.diagram&&!q.figure)||(miss!==1&&miss!==2))return '';
    if(q.unitId&&!String(q.unitId).startsWith('math.g'+q.grade+'.'))return '';
    const selected=String(answer??'').trim();
    if(!selected||selected===String(q.answer??'').trim())return '';
    const skill=this.practiceSkill(q),prompt=String(q.prompt||''),kind=q.diagram?.kind;
    const [a,b,c,d]=Array.isArray(q.diagram?.values)?q.diagram.values:[];
    const cue=(first,second)=>(miss===1?first:second)+'　';
    switch(skill){
      case 'diagram-decimalAbacus':
        return cue('はりに近づけたたまだけを見よう。真ん中は何の位かな？',
          '上のたまは5、下のたまは1と数えよう。一の位の右に小数点を打とう。');
      case 'abacus-add':
        return cue('たす数は、0.1がいくつ分かな？',
          '一の位の右のたまを、たす分だけはりに近づけて読もう。');
      case 'diagram-equivalent':
        return cue('上下のテープで、同じ長さまで色をぬるよ。','上の1ますが下の何ます分か見て、色のついたますを数え直そう。');
      case 'diagram-sum':
      case 'diagram-difference':{
        const add=kind==='sum';
        return cue(b===d?'1ますが表す分数を見よう。色のついたますはそれぞれいくつ？':
          '分母がちがうね。両方の分母の公倍数で、ますの大きさをそろえよう。',
          add?'同じ大きさのますで、色のついた数をたそう。分母はどうなるかな？':
          q.grade===4?'上の色から下の色と同じ数のますを取ろう。残ったますは何こかな？':
          '上の色から下の色と同じ数のますを取ろう。残った分数は約分できるかな？');
      }
      case 'diagram-product':
        return cue('横の色と、たてのしるしが重なるところに注目しよう。',
          '全部のますを分母に、重なったますを分子にしよう。約分も確かめよう。');
      case 'diagram-quotient':
        return cue('上の色の長さに、下の色の長さがいくつ分入るかな？',
          'わる数だけ分子と分母を入れかえて、かけ算をしよう。');
      case 'diagram-area':
        return cue('1cm²のますが、横にいくつならんでいるかな？',
          '横のますの数に、たてのますの数をかけてみよう。');
      case 'area-to-small-unit':
        return cue('正方形の1辺を、答えに使う長さの単位に直そう。',
          a===1?'直した長さをたてと横の両方に使って、面積を求めよう。':
          'たてと横をかけて正方形1つの面積を出そう。何こ分あるかな？');
      case 'area-to-large-unit':
        return cue('図の正方形の1辺を、問題にある小さい単位に直そう。',
          '正方形1つの面積を求めて、全体に何こ分入るか調べよう。');
      case 'diagram-turn':
        return cue('直角をもとにすると、図の角はどれだけかな？',
          a===90?'時計のはりがひと回りする角を、同じ大きさに4つに分けよう。':
          a===180?'一直線になるまでに、直角を何回分合わせるかな？':
          '時計の12、3、6、9を通って12にもどろう。直角を何回分たすかな？');
      case 'right-angle-count':
        return cue('直角は時計の長いはりが12から3まで動いた分だよ。',
          'はりを直角ずつ進めて、図と同じだけ回るまでの回数を数えよう。');
      case 'diagram-perpendicular':
        return cue('直線が交わるところの、小さな四角のしるしを見よう。',
          prompt.includes('何度')?'紙のかどと同じ角だよ。1回転の角を4等分してみよう。':
          '紙のかどがぴったり合うように交わる2本の直線。どんな名前で習ったかな？');
      case 'parallel-sides':
        return cue('向かい合う辺を、両方とものばしてみよう。',
          'どこまでのばしてもはばが変わらない組に、同じ色のしるしをつけよう。');
      case 'diagram-rhombus':
        return cue('図のまわりをなぞって、辺の長さに注目しよう。',
          '同じ長さのぼうだけで、図のように少しかたむいた形を作ってみよう。');
      case 'diagram-parallel':
        return cue('上と下のように、向かい合う辺を1組 見つけよう。',
          '図の真ん中を中心に半回転すると、上の辺はどの辺に重なるかな？');
      case 'rhombus-perimeter':
        return cue('ひし形を1周するとき、同じ長さの辺を何本通るかな？',
          '1辺の長さを、通った辺の数だけたしてみよう。');
      case 'diagram-box':
        return cue('手前から見えない面もあるよ。向かい合う面を組にしよう。',
          '箱を回して、上と下の組、前と後ろの組のほかにある面をさがそう。');
      case 'diagram-edges':
        return cue('上の面のまわりにある辺から数えよう。',
          '下の面のまわりと、上下をつなぐ辺もたそう。点線も入れたかな？');
      case 'diagram-vertices':
        return cue('面のかどが集まる点に、しるしをつけよう。',
          '上の面のかどを数えたら、下の面のかども同じように数えて合わせよう。');
      case 'diagram-position':
        return cue('左下の黒い点を出発点にしよう。最初は右へ進むよ。',
          '点と点の間を1ますと数えよう。右に進んだところから、今度は真上だよ。');
      case 'parallel-faces':
        return cue('もとにする面のふちをなぞろう。どの面とくっついているかな？',
          '辺でつながっている面をのぞいて、向かい合う面をさがそう。');
      case 'vertex-edges':
        return cue('しるしのあるかどに指を置こう。',
          'そのかどから出る線だけを、となりのかどまで1本ずつたどろう。');
      case 'height-edges':
        return cue('上の面のかどから下へ向かう線を見よう。',
          '上の面のかど1つに、たて向きの辺は何本つながっているかな？ 点線も見よう。');
      case 'diagram-volume':
        return cue('高さ1cmの1段を作ろう。積み木がたてと横にいくつならぶかな？',
          'たてと横をかけて1段分を出そう。同じものを何段重ねるかな？');
      case 'capacity-to-volume':
        if(a===1||b)return cue('mLとcm³をつなぐには、まず1Lの大きさを考えよう。',
          b?'1LをmLとcm³で表して、1本分を直そう。全部で何本あるかな？':
          '1辺10cmの立方体の体積を求めよう。それを1000等分すると1mL分だよ。');
        return cue('1Lは、1辺が10cmの立方体に入る量だよ。',
          a===1000?'1cm³の積み木が1段に何こあるかな？ 何段分かも考えよう。':
          'たて、横、高さをかけて1L分を出したら、何L分かをかけよう。');
      case 'volume-to-capacity':
        return cue(c?'水の入った部分を直方体と見て、まず体積を出そう。':
          '1Lは1辺10cmの立方体に入る量だね。何cm³になるかな？',
          '水の体積に、1辺10cmの立方体がいくつ分入るか調べよう。');
      case 'diagram-congruent':
        if(prompt.includes('かくため'))return cue('まず1辺をかいたとしよう。残りの頂点の場所は決まるかな？',
          '両はしからの長さをコンパスで取るには、どんな情報がいるかな？');
        return cue('右の図を回して、左の図に重ねてみよう。',
          '同じしるしの辺を合わせよう。両はしの点もぴったり重なるかな？');
      case 'same-angle':
        return cue('向きをそろえて、しるしのついた辺を重ねよう。',
          '2つの角の頂点を合わせよう。回すと角の開き方も変わるかな？');
      case 'diagram-regular':
        return cue('中心から出た線が、ひと回りをいくつに分けているかな？',
          '中心のまわりの角を、同じ大きさに分けた数でわろう。');
      case 'diagram-triangulate':
      case 'angle-sum':
        return cue('しるしのある点から、となり合っていない頂点へ線を引こう。',
          skill==='angle-sum'?'三角形1つの角の和を、できた三角形の数だけたそう。':
          '引いた線で分かれた、三角形の場所に順に番号をつけよう。');
      case 'circle-circumference':
        return cue(b?'円の中心を通る線の長さを見よう。':'中心から円のはしまでの長さを2倍してみよう。',
          '円周率は、円のまわりの長さが直径の何倍かを表す数だよ。');
      case 'parallelogram-area':
        return cue('点線は底辺と直角に交わっているね。高さはどこかな？',
          '左はしの三角形を右へ移そう。できた長方形の面積を考えよう。');
      case 'triangle-area':
      case 'trapezoid-area':
        return cue('底辺と直角に交わる線に注目しよう。高さはどこかな？',
          skill==='triangle-area'?'同じ三角形を2つ合わせ、できた平行四辺形の面積を半分にしよう。':
          '同じ台形を2つ合わせると底辺は上底と下底の和。高さをかけたら1つ分にもどそう。');
      case 'diagram-diamondArea':
        return cue('対角線をたてと横の長さにした長方形をかこう。',
          'ひし形の外にある三角形を中に折ってみよう。長方形のどれだけがひし形かな？');
      case 'diagram-prism':
        return cue('立体を上からまっすぐ見てみよう。','上と下にある同じ形の面をさがして、そのふちをたどろう。');
      case 'prism-face-count':
        return cue('上の面のふちをたどろう。辺ごとにどの面がつながっているかな？',
          b===1?'上の面の辺1本に、横の面は何まいついているかな？':'横の面を数えたら、上と下にある面も合わせよう。');
      case 'diagram-fold':
        return cue('点線で折って、左右の点を重ねよう。',
          prompt.includes('結ぶ')?'左右の点を結ぶ線は、折り目とどんな角を作るかな？':
          '何をもとにして重ねたかな？ 折り目の形に注目しよう。');
      case 'diagram-axes':
        return cue('折り目の両側がぴったり重なるか考えよう。',
          a===1?'かどから向かいのかどへ折り目をつけよう。ほかのかどからも試そう。':
          a===2?'向かい合う辺の真ん中どうしを結んで、折り目をさがそう。':
          '辺の真ん中で折る場合と、向かい合うかどを結んで折る場合を合わせよう。');
      case 'diagram-rotation':
        return cue('真ん中の点を動かさずに、図を半回転してみよう。',
          '1つのかどが反対側のかどに重なるかな？ ほかのかどでも確かめよう。');
      case 'rotation-center':
        return cue('半回転で入れかわる点を結んでみよう。',
          '別の組でも同じように線を引こう。どちらの線でも動かない点はどこかな？');
      case 'symmetry-distance':
        return cue(kind==='fold'?'折り目で重なる2点をまっすぐ結ぼう。':'半回転して重なる2点を、中心を通る線で結ぼう。',
          b===2?'全体の長さが分かっているね。真ん中で分けた片方の長さを求めよう。':
          kind==='rotation'&&a?'中心までの長さと、そこから反対側の点までの長さをたそう。':
          '重ねたとき、真ん中からそれぞれの点までの線はどうなるかな？');
      case 'diagram-circle':
        return cue(b?'図の線は直径だね。中心から円のはしまでの長さに直そう。':
          '図の線を1辺にした正方形を考えてみよう。','半径を1辺とする正方形の面積に、円周率をかけよう。');
      case 'diagram-estimate':
        return cue('池の出ているところを、へこんでいるところに移してみよう。',
          '長方形に近い形にしたら、図のたてと横の長さを使って面積を出そう。');
      case 'diagram-base':
      case 'diagram-cylinderVolume':
        return cue(kind==='base'?'cm²で書かれた数は、どの面の広さかな？':'底面を上から見ると円だよ。半径を使って面積を出そう。',
          '底面積は高さ1cm分の体積と同じ数だよ。その何段分かを考えよう。');
      case 'scale-enlarge':
        return cue('左の正方形の辺に注目しよう。右の辺は長くなるかな？',
          c===1?'もとの1辺の長さを、何倍するのか確かめてかけよう。':
          'もとの長さを分母の数で等分し、分子の数だけ集めよう。');
      case 'scale-reduce':
        return cue('縮図の辺は、もとの辺とくらべて長くなるかな？',
          'もとの辺を分母の数だけ等しく分けよう。何こ分を使うかな？');
      case 'diagram-multiple':
        return cue('赤と青で、もとのひもの長さがちがうね。','長くなった後の長さを、もとの長さでわろう。赤と青を別々に計算しよう。');
      case 'diagram-speed':
        return cue('帯全体が進んだ道のりだよ。全部で何時間かかったかな？',
          '帯を1時間ずつに分けよう。1つ分の道のりはどんな計算で出せるかな？');
      case 'percent-part':
        return cue(kind==='halfPie'?'円全体がクラス全員だよ。色がついた部分はどれだけかな？':
          '帯全体の数と、色がついた部分の割合を見つけよう。',
          kind==='halfPie'?'全員を同じ人数の2組に分けたときの、1組分を求めよう。':
          '全体が100%だね。色がついた割合を小数に直して、全体の数にかけよう。');
      case 'pie-chart-angle':
        return cue('中心から見て、色がついたのは円のどれだけかな？','円をひと回りした角を、同じ大きさの2つの角に分けてみよう。');
      case 'diagram-ratio':
        return cue('上と下のますを、同じ数ずつあまりなく囲めるかな？',
          '両方をわれるいちばん大きな数でわろう。比の左と右の順にも気をつけよう。');
      case 'direct-proportion':
        return cue('表の中で、上下両方の数が分かる列をさがそう。',
          '下の数を上の数でわって、上が1のときの量を出そう。今度はその何倍かな？');
      case 'inverse-proportion':
        return cue('表の上下の数をたてと横の長さと見ると、面積は変わるかな？',
          '分かっている列で上下の数をかけよう。もう一方の列でも同じ積にしよう。');
      case 'ordered-choices':
      case 'unordered-pairs':
        return cue('最初の人を1人決めたら、次に選べる人を図でたどろう。',
          skill==='ordered-choices'?'2人の順を入れかえると役が変わるね。最初の人を変えて、全部の組を数えよう。':
          '同じ2人の組は、順を入れかえても1回だけ数えよう。');
      case 'figure-table-3':
        return cue('聞かれた遊びの名前を表の上でさがそう。','その列を下へたどり、学年ごとの人数をたそう。');
      case 'figure-line-4':
        return cue('横じくではじめと終わりの時こくをさがそう。',
          'それぞれの点の高さをたてじくで読み、高い方から低い方を引こう。');
      case 'figure-pie-3':
        return cue('聞かれた運動の色をさがそう。円の何%をしめているかな？',
          '読み取った割合を小数に直し、全体の人数にかけよう。');
      case 'figure-band-4':
        return cue('聞かれた運動の色を2つさがそう。','その2つの色の割合だけを読み取って、たそう。');
      case 'figure-bar-3':
        return cue('20分ちょうどの人は、どちらの組に入るか考えよう。',
          prompt.includes('未満')?'20分より短い時間を表すぼうだけを選んで、人数をたそう。':
          '20分から始まるぼうと、その右にあるぼうの人数をたそう。');
      case 'figure-bar-4':
        return cue('聞かれた時間のはんいに合うぼうをさがし、人数を読もう。',
          '全部のぼうの人数をたそう。選んだ組の人数を全体でわって、百分率に直そう。');
      default:return '';
    }
  }
""";
}
