namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Only the question's authored skill selects a strategy. A distractor may change
    // the first cue, but never the recorded evidence or the text of the next cue.
    private const string MathCoachScript = """
  mathCoachHint(q,answer,miss){
    if(!q||q.mode!=='choices'||!Number.isInteger(q.grade)||q.grade<4||q.grade>9||
       (!q.skill&&!q.figure)||q.diagram||q.figureKind||(miss!==1&&miss!==2))return '';
    if(q.unitId&&!String(q.unitId).startsWith('math.g'+q.grade+'.'))return '';
    const selected=String(answer??'').trim().replace(/−/g,'-'),correct=String(q.answer??'').trim().replace(/−/g,'-');
    if(!selected||!correct||selected===correct)return '';
    const prompt=String(q.prompt||''),cue=(first,second)=>(miss===1?first:second)+'　';
    const numeric=/^-?\d+(?:\.\d+)?$/;
    const numbers=numeric.test(selected)&&numeric.test(correct);
    const opposite=numbers&&Number(correct)!==0&&Number(selected)===-Number(correct);
    const digits=s=>s.replace('.','').replace(/^0+|0+$/g,'');
    const shifted=numbers&&Number(selected)!==Number(correct)&&digits(selected)===digits(correct);
    if(q.figure){
      if(q.topic!=='chart'||q.grade<7)return '';
      switch(this.practiceSkill(q)){
        case 'figure-line-1':
          if(q.grade===8)return cue('直線とたての軸が交わる点を探そう。','その点では x は 0 だね。表の同じ列で y を確かめよう。');
          return cue('横の軸で、指定された x の位置を探そう。','その位置から上下にたどり、直線上の点と同じ高さの y を読もう。');
        case 'figure-line-5':
          return cue('原点以外で、座標が読める点を選ぼう。','比例の式にその点の x と y を入れ、両辺を x でわってみよう。');
        case 'figure-line-3':
          return cue('はじめと終わりの y をそれぞれ読もう。','後の値から前の値を引こう。右下がりだと符号はどうなるかな？');
        case 'figure-box-3':
          return cue('箱の左と右の端に注目しよう。','第3四分位数から第1四分位数を引こう。ひげの先と区別しよう。');
        case 'figure-box-5':
          return cue('ひげの両端が表す値を読もう。','箱だけでなく資料全体を見て、最大値と最小値の差を求めよう。');
        case 'figure-quadratic-1':
          return cue('横の軸で負の数は原点のどちら側かな？','指定された x からたてに進み、曲線と交わる点の y を読もう。');
        case 'figure-quadratic-3':
          return cue('はじめと終わりで、x と y がそれぞれいくつ増えたかな？','y の増加量を x の増加量でわろう。');
        default:return '';
      }
    }
    switch(q.grade+'-'+q.topic+'-'+q.skill){
      case '4-kazu-large-unit-count':
        return cue('どの大きさをひとまとまりにするのかな？','大きい数と小さい数の単位をそろえて、何こ分か考えよう。');
      case '4-kazu-large-unit-compose':
        return cue('万のまとまりを数えてみよう。','億があったら、万がいくつ分かに直して考えよう。');
      case '4-kazu-divide-two-digit':
        return cue('わる数をおよその数にして、商の見当をつけよう。','選んだ商にわる数をかけて、もとの数にもどるかな？');
      case '4-kazu-decimal-times-integer':
      case '5-kazu-decimal-times-decimal':
        return cue(shifted?'小数点の位置を確かめよう。積はどのくらいの大きさかな？':'小数点をいったん取って、整数としてかけてみよう。',
          'かける数とかけられる数の小数点より右のけた数を合わせよう。');
      case '4-kazu-decimal-add':
      case '4-kazu-decimal-subtract':
        return cue('小数点がたてにそろうように書こう。','右の空いている位にゼロを入れて、右から計算しよう。');
      case '4-kazu-decimal-by-integer':
        return cue('わられる数の小数点を見つけよう。','商の小数点は、わられる数の小数点の真上に打とう。');
      case '5-kazu-decimal-by-decimal':
        return cue(shifted?'わる数とわられる数で、小数点を動かしたけた数は同じかな？':'わる数を整数にするには、小数点をどう動かす？',
          '両方の小数点を同じだけ右に動かしてからわろう。');
      case '4-kazu-round-place':
        return cue('どの位まで残すか、指でおさえよう。','残す位のすぐ右を見て、四捨五入しよう。');
      case '4-chart-line-chart-purpose':
        return cue('同じものを時こくを追って調べているね。','点を順につないだとき、線のかたむきから何が分かるかな？');
      case '4-chart-line-chart-axes':
        return cue('聞かれているのは、たてじくと横じくのどちらかな？','左から右へ順に進むものと、上下に変わる量を分けよう。');
      case '4-chart-line-chart-scale':
        return cue('目もりの線と線の間が、ひとますだよ。',prompt.includes('何度')?
          '上と下の目もりの差を、間のますの数でわろう。':'ひとます分をますの数だけ、もとの目もりにたそう。');
      case '4-chart-count-time-points':
        return cue('はじめと終わりの時こくにもしるしをつけよう。','時こくを順に書こう。間の数と点の数は同じかな？');
      case '4-chart-product-expression':
      case '6-frac-product-expression':
        return cue('ひとつ分の量と、いくつ分かを見つけよう。','同じ量を何回もたすときに使う計算を考えよう。');
      case '4-chart-remainder-expression':
      case '6-frac-remainder-expression':
        return cue('はじめの量はどれかな？ そこから何がへった？','のこりに使った分をたすと、はじめの量にもどるね。');
      case '4-chart-share-expression':
      case '6-frac-share-expression':
        return cue('全部の量を、いくつに分けるのかな？','1つ分に、分けた数をかけて全部に戻るか確かめよう。');
      case '4-chart-multiple-and-offset':
      case '6-frac-multiple-and-offset':
        return cue('まず、同じ量がいくつ分あるかを式にしよう。',
          prompt.includes('おつり')?'代金が出たら、出したお金からひこう。':'同じ量をまとめた分に、ほかの分をたそう。');
      case '4-chart-classify-two-ways':
        return cue('分け方がいくつあるか数えよう。','たてと横に別々の条件を書くと、交わるますは何を表す？');
      case '4-chart-table-missing-part':
        return cue('全体と、その中で分かっている人数を見つけよう。','分かっている分を全体から順にひこう。何人のこるかな？');
      case '4-chart-table-group-total':
        return cue('どの組や、どんな人の合計を聞かれているかな？','聞かれた人だけにしるしをつけ、重ならないようにたそう。');
      case '4-chart-line-chart-direction':
        return cue('線を左から右へ指でたどろう。','となり合う点で、高さは上がる、下がる、それとも同じ？');
      case '4-chart-line-chart-change':
        return cue('どこからどこまでの変化を調べるのかな？','それぞれの区間で、はじめと終わりの値の差を見よう。');
      case '4-chart-table-check-totals':
        return cue('全員をひとりずつ数えたときの合計を考えよう。','合計をくらべて、数えもれや重なりがないか確かめよう。');
      case '4-chart-table-purpose':
        return cue('人ごとに書いた答えを、なかまに分けてみよう。','同じ答えをまとめると、何と何をくらべやすいかな？');

      case '5-kazu-find-divisors':
        return cue(prompt.includes('ではない')?'あまりが出る数をさがす問題だね。':'わり切れる数をさがしてみよう。',
          'かけてその数になる組を、小さい方から順に書こう。');
      case '5-kazu-common-divisors':
        return cue('両方の数をあまりなくわれる数をさがそう。','それぞれの約数を書き、両方にある数にしるしをつけよう。');
      case '5-kazu-least-common-multiple':
        return cue('それぞれの数の倍数を小さい順に書こう。','ゼロより大きい数で、最初に両方の列に出るのはどれ？');
      case '5-chart-mean-value':
      case '6-chart-mean-value':
        return cue('全部を合わせて同じ大きさにならすと考えよう。','合計をいくつ分に分けるかな？ ゼロの記録も数えるよ。');
      case '5-chart-mean-to-total':
        return cue('平均が回数分集まると、全部の合計になるね。',prompt.includes('3日目')?
          '全体の合計から、分かっている日の道のりをひこう。':'同じ点数を毎回取ったと考えて、回数分をまとめよう。');
      case '5-chart-direct-proportion':
      case '6-chart-direct-proportion':
        return cue('もとの量を倍にすると、もう一方はどう変わるかな？','ひとつ分の量が変わらないか、いくつかの組で調べよう。');
      case '5-chart-speed-distance':
        return cue(prompt.includes('分速')?'分速は、1分で進む道のりだね。':'時速は、1時間で進む道のりだね。','同じ道のりを何回分進むのかな？ 速さと時間の単位をそろえよう。');
      case '5-chart-speed-time':
        return cue('速さの単位を見よう。分速かな？ 時速かな？',prompt.includes('分速')?'全体の道のりに、1分間に進む分がいくつ入るかな？':'全体の道のりに、1時間分がいくつ入るか調べよう。');
      case '5-chart-percent-chart-type':
        return cue('全体をひとつの形で表すと考えよう。','部分ごとに色を分けたとき、形や大きさをどう読むかな？');
      case '5-chart-pie-chart-angle':
        return cue('全体は円をひと回りした角だよ。','ひと回りの角度に、百分率を小数に直してかけよう。');
      case '5-chart-band-chart-part':
        return cue('その色は、帯のどこからどこまでかな？','終わりの目もりから、はじまりの目もりをひこう。');
      case '5-chart-percent-part':
        return cue('全体をもとにして、どれだけの分を求めるのかな？',prompt.includes('引き')?
          '値引きの分を求めてから、もとの代金からひこう。':'もとの量をいくつ分にするか、割合を小数で考えよう。');
      case '5-chart-percent-rate':
        return cue('何をもとにしてくらべるかを見つけよう。','もとの量の何倍かを求めよう。百分率なら最後に直そう。');
      case '5-chart-percent-whole':
        return cue('分かっているのは全体かな、それとも一部分かな？','全体に割合をかけると分かっている量になるよ。逆に考えよう。');

      case '6-frac-square-area-expression':
        return cue('正方形のたてと横を、それぞれ文字で書こう。','まわりの長さと面積では、使う計算は同じかな？');
      case '6-frac-divide-by-reciprocal':
        return cue('かけ算に直すとき、形を変えるのはどちらの数かな？','わる数にかけると、積がちょうど一になる数をさがそう。');
      case '6-frac-whole-to-fraction':
        return cue('分数の横線をわり算のしるしと見てみよう。','分子を分母でわったとき、もとの整数にもどるかな？');
      case '6-frac-find-reciprocal':
        return cue('まず、もとの数を分数の形で書こう。','分子と分母を入れかえ、もとの数とかけて確かめよう。');
      case '6-frac-fraction-price':
        return cue('長さや重さが、単位あたりのどれだけの分かを見よう。','単位あたりの代金を分母で割り、分子の数だけ集めよう。');
      case '6-frac-fraction-unit-price':
        return cue('代金が分かっているのは、何分のいくつの長さかな？','分子の数で代金をわり、分母の数だけ集めるともとにもどるよ。');
      case '6-frac-fraction-remaining':
        return cue('全体を同じ大きさに分けて、使った分をぬってみよう。','ぬっていない部分は全体のどれだけ？ その分を式にしよう。');
      case '6-chart-mode-value':
        return cue('同じ値ごとに、出てくる回数を数えよう。','いちばん多い回数と、その回数だけ出た値を分けて考えよう。');
      case '6-chart-median-value':
        return cue('値を小さい順に並べ、両はしから同じ数ずつ消そう。','まん中に値がふたつ残ったら、その平均を考えよう。');
      case '6-chart-inverse-proportion':
        return cue('片方が倍になると、もう片方はどうなるかな？','各組を長方形のたてと横だと考えて、面積をくらべよう。');
      case '6-chart-unordered-pairs':
        return cue('最初に選んだ人をひとり決め、組む人を書き出そう。','選ぶ順番だけがちがう同じ組は、重ならないようにしよう。');
      case '6-chart-independent-choices':
        return cue('一方を1つ決めると、もう一方は何通り選べるかな？','最初に選ぶものを変えて、できる組を全部数えよう。');

      case '7-kazu-signed-translation':
        return cue(opposite?'数直線のどちら側に着くかな？ 符号に注目しよう。':'数直線で、最初の負の数に印をつけよう。',
          '正の数をたすと右、正の数を引くと左。進む向きを確かめよう。');
      case '7-kazu-signed-product':{
        const factors=prompt.match(/^\(-(\d+)\)×\(-(\d+)\)/);
        const sum=factors&&numbers&&Math.abs(Number(selected))===Number(factors[1])+Number(factors[2]);
        return cue(sum?'真ん中の記号を見よう。数の大きさは、たすのかな、かけるのかな？':
          opposite?'積の符号はどう決まるかな？ 負の数をいくつかけている？':'符号と数の大きさを分けて考えよう。',
          '同じ符号の数どうしの積になるね。絶対値をかけ、符号を決めよう。');
      }
      case '7-kazu-combine-like-terms':
        return cue('文字の部分が同じ項に印をつけよう。','文字のない数は残したまま、同類項の係数だけをまとめよう。');
      case '7-kazu-write-change-expression':
        return cue('ペンの代金と、出したお金を分けて考えよう。','ペン全部の代金を文字で表してから、おつりを考えよう。');
      case '7-kazu-substitute-negative-square':
        return cue('負の数を文字の場所に入れるとき、かっこで囲もう。','二乗するのはどの部分かな？ 先にかっこの中の数を二乗しよう。');
      case '7-kazu-distribute-negative-factor':
        return cue('かっこの前の数は、符号もいっしょに見よう。','中の両方の項にかけよう。後ろの項の符号はどうなるかな？');
      case '7-order-linear-offset':
        return cue('xのとなりにある数を消すには、どんな計算をする？','左辺がxだけになるよう、両辺に同じ数をたすか引こう。');
      case '7-order-linear-divide':
        return cue('xがいくつ分集まっている式かな？','両辺をxの係数で割り、左辺をxだけにしよう。');
      case '7-order-linear-two-step':
        return cue('左辺で、xの項から何を引いているかな？','引いた数を両辺にたしてから、xの係数で両辺を割ろう。');
      case '7-order-linear-fraction-offset':
        return cue('左辺に分数だけ残すには、両辺から何を引く？','分数だけが残ったら、両辺に分母と同じ数をかけよう。');
      case '7-order-linear-both-sides':
        return cue(opposite?'項を移す前と後で、符号はどう変わるかな？':
          numbers&&Number(selected)===2*Number(correct)?'いま出た数はxの値かな？ xがいくつ分か見よう。':'右辺のxの項を消すには、両辺から何を引けばいいかな？',
          'xの項は左、数だけの項は右に集め、最後に係数で割ろう。');
      case '7-order-linear-parentheses':
        return cue('かっこ全体にかかる数を見つけよう。','まず両辺をかっこの前の数で割ろう。次に何を引けばいい？');
      case '7-order-linear-common-denominator':
        return cue('ふたつの分母の最小公倍数を考えよう。','両辺のすべての項に最小公倍数をかけて、分母をなくそう。');
      case '7-order-linear-unit-price':
        return cue('ノートだけの代金を出すには、合計から何を引く？','ノート全部の代金を、買った冊数で割ってみよう。');
      case '7-chart-direct-proportion-value':
        return cue(opposite?'xの前の係数の符号をもう一度見よう。':'式のxを、問題のxの値に置きかえよう。',
          '比例定数とxの積を求めよう。積の符号も確かめてね。');
      case '7-chart-direct-proportion-input':
        return cue('分かっているのはxとyのどちらの値かな？','yの値を入れ、両辺をxの係数で割ろう。');
      case '7-chart-inverse-proportion-value':
        return cue(opposite?'わる数が負のとき、商の符号はどうなる？':'反比例では、どの組でもxとyの積が同じだね。',
          '分かっている積をxの値で割り、yを求めよう。');
      case '7-chart-inverse-proportion-constant':
        return cue('分母のxを消すため、両辺に何をかければいい？','aだけの辺ができたら、反対の辺にxとyの値を入れよう。');
      case '7-chart-direct-proportion-constant':
        return cue('点の座標を順にx、yとして、比例の式に入れよう。',
          'yをxで割って比例定数を求めよう。最後に何を聞かれたかな？');
      case '7-chart-inverse-proportion-scaling':
        return cue('xがはじめの何倍になったか調べよう。','xとyの積を変えないためには、yを何で割るとよいかな？');
      case '7-shape-straight-angle':
        return cue('左右の角を合わせたら、どんな角になる？','一直線になる角度から、分かっている角度を引こう。');
      case '7-shape-perpendicular-bisector':
        return cue('線分を折って、両端をぴったり重ねてみよう。','折り目の上の点から、両端までの長さをくらべよう。');
      case '7-shape-outlier-resistant-center':
        return cue('とびはなれた値をさらに大きくすると、合計はどうなる？','値を小さい順に並べて、まん中の位置に注目しよう。');
      case '7-shape-cube-edges':
        return cue('上の面と下の面にある辺を別々に数えよう。','上下をつなぐ辺も数えて、辺の長さと本数をかけよう。');
      case '7-shape-base-area-times-height':
        return cue('底面の形を確かめよう。底面積はすでに分かっているかな？','底面と同じ広さのまま、高さの分だけ重ねて考えよう。');
      case '7-shape-sector-area':
        return cue('中心角は円をひと回りした角度のどれだけかな？','円全体の面積に、中心角がひと回りにしめる割合をかけよう。');
      case '7-shape-median-even-count':
        return cue('小さい順で中央にある値をふたつ探そう。','そのふたつをたした後、平均にするにはどうする？');
      case '7-shape-frequency-percent':
        return cue('階級の人数と全体の人数は、それぞれどれかな？','階級の人数を全体の人数で割ってから、百分率で表そう。');

      case '8-kazu-combine-like-terms':
        return cue('同じ文字をひとまとまりと見てみよう。','文字の前の数だけをたそう。文字は何個分になった？');
      case '8-kazu-distribute-two-groups':
        return cue('後ろのかっこの前にある数を、符号といっしょに見よう。','両方のかっこを外してから、文字の項と数の項を別々にまとめよう。');
      case '8-kazu-subtract-polynomials':
        return cue('後ろのかっこの前の符号に注目しよう。','後ろのかっこの中の符号をすべて変え、文字のない項を集めよう。');
      case '8-kazu-multiply-monomials':
        return cue('係数の計算と文字の計算を分けよう。','係数の積はどんな符号かな？ 文字は何が何回かけられた？');
      case '8-kazu-eliminate-by-addition':{
        const system=prompt.match(/^x\+y=(\d+)、x-y=(\d+)/);
        const picks=selected.match(/^x=(\d+),\s*y=(\d+)$/);
        const swapped=system&&(picks?Number(picks[2])-Number(picks[1])===Number(system[2]):
          numbers&&Number(selected)*2===Number(system[1])-Number(system[2]));
        return cue(swapped?'xとyを入れる場所を確かめよう。下の式はどちらから引く？':
          '上下の式で、yの係数はどんな符号になっている？',
          '式どうしをたしてyを消そう。右辺も同じようにたしてね。');
      }
      case '8-kazu-substitution':
        return cue(numbers&&2*Number(selected)===Number(correct)?
          '求めたいのはxかな、yかな？ 最初の式に入れてみよう。':'最初の式では、yをxのどんな式で表している？',
          '下の式のyを置きかえてxを求め、最初の式にもどそう。');
      case '8-kazu-scale-and-eliminate':{
        const system=prompt.match(/^2x\+3y=(\d+)、x\+2y=(\d+)/);
        return cue(system&&numbers&&Number(selected)===2*Number(system[1])-3*Number(system[2])?
          '求めるのはどちらの文字の値かな？ もう一方の文字を消そう。':'ふたつの式で、xの係数をそろえるにはどうする？',
          '2つ目の式の両辺を何倍かしてから、1つ目の式を引いてxを消そう。');
      }
      case '8-kazu-mixed-price-count':
        return cue('全部を安い方のパンとして、合計を計算しよう。','高い方にひとつ変えたときの差が、何個分あるかな？');
      case '8-chart-read-intercept':
        return cue('切片は直線がy軸と交わるところで読むよ。','y軸上の点のx座標は何かな？ その値を式に入れよう。');
      case '8-chart-line-from-parameters':
        return cue('一次関数をy=ax+bと書くと、傾きはどの文字？','xにかける数と、あとからたす数を符号ごとに入れよう。');
      case '8-chart-identify-slope':
        return cue(opposite?'xの前の符号は、係数の一部だね。':'式をy=ax+bの形と見くらべよう。',
          'xが増えたときにyが増えるか減るか、xにかけた数を見よう。');
      case '8-chart-linear-substitution':
        return cue('xが表す数を式に入れると、どこがかけ算になる？','先にかけ算をしよう。文字のない項の符号も確かめてね。');
      case '8-chart-slope-from-points':
        return cue(opposite?'xとyで、座標を引く順番をそろえたかな？':'ふたつの点で、横とたてにどれだけ進むかを求めよう。',
          'yの増加量をxの増加量で割ろう。引く向きはそろえてね。');
      case '8-chart-linear-change':
        return cue(opposite?'傾きの符号を見ると、右へ進むとき線は上がるかな？':'聞かれているのはyの値と、yの変化した量のどちら？',
          'xの増加量に傾きをかけよう。切片は前後で同じだよ。');
      case '8-chart-intercept-from-point':
        return cue('傾きを入れて、切片だけを文字で残した式を作ろう。','点の座標を式に入れ、両辺から同じ数を引いて切片を残そう。');
      case '8-chart-line-intersection':
        return cue('交点では、ふたつの直線のxとyがそれぞれ同じだね。','yを表す式どうしを等号で結び、xの方程式を解こう。');
      case '8-shape-proof-reason':
        return cue('図の見た目が変わっても、同じことがいえるかな？','仮定や図形の性質のどれを使ったか、説明してみよう。');
      case '8-shape-vertical-angles':
        return cue('交わる直線をかいて、向かい合う角に印をつけよう。','同じとなりの角を、一直線の角から引くとどうなる？');
      case '8-shape-triangle-angle-sum':
        return cue('三角形の角を切り取って、すきまなく並べてみよう。','三つの角を合わせると一直線になることを使おう。');
      case '8-shape-congruent-sides':
        return cue('対応する頂点を上下にそろえて書こう。','辺の両端をたどって、ぴったり重なる辺を探そう。');
      case '8-shape-isosceles-base-angles':
        return cue('二等辺三角形の頂角から底辺の真ん中へ折ってみよう。','重なる角を見つけよう。頂角を除いた分はどう分かれるかな？');
      case '8-shape-parallelogram-adjacent-angles':
        return cue('向かい合う角と、となりの角を区別しよう。','平行な辺を長くのばし、となりの角と合わせた大きさを考えよう。');
      case '8-shape-congruence-included-angle':
        return cue('問題文で等しいとされた辺と角に印をつけよう。','印のある角が、印のある辺とどこで接しているか見よう。');
      case '8-shape-isosceles-exterior-angle':
        return cue('分かっている角は三角形の内側かな、外側かな？','角Bの内角を求め、等しい底角を使って角Aを考えよう。');
      case '8-chart-equiprobable-outcomes':
        return cue('起こり方を重なりなく、全部書き出してみよう。','そのうち条件に合うものに印をつけ、全体に対する割合を考えよう。');
      case '8-chart-count-die-outcomes':
        return cue('さいころの目を小さい順に書いてみよう。','「より大きい」に、その数と同じ目も入るかな？');
      case '8-chart-box-quartiles':
        return cue('箱とひげのどの部分に注目する問題かな？','小さい順に四つに分けたとき、中央の半分が箱の部分だよ。');
      case '8-chart-relative-frequency-sum':
        return cue('すべての階級を合わせると、どれだけの割合になる？','それぞれの度数をたすと全体の人数だね。全体の人数で割ろう。');
      case '8-chart-interquartile-range':
        return cue('箱ひげ図で、箱の両端に当たる値を探そう。','箱の横の長さはどれだけかな？ 右の値と左の値をくらべよう。');
      case '8-chart-data-range':
        return cue('箱の両端と、ひげの両端を区別しよう。','いちばん大きい値といちばん小さい値がどれだけ離れている？');
      case '8-chart-dice-sum-outcomes':
        return cue('赤い目を決めると、青い目はいくつならその和になる？','赤い目を順に変えよう。色を入れかえた組も忘れずに。');
      case '8-chart-frequency-from-ratio':
        return cue('全体の人数をもとにした割合が相対度数だね。','全体の人数に相対度数をかけて、階級の人数にもどそう。');

      case '9-kazu-expand-binomials':
        return cue('前のかっこの各項を、後ろの両方の項にかけよう。','xの項を集め、文字のない項には数どうしの積を書こう。');
      case '9-kazu-factor-square-difference':
        return cue('引いている数を、ある整数の二乗で表してみよう。','同じ数をたした式と引いた式をかけると、真ん中の項はどうなる？');
      case '9-kazu-expand-binomial-square':
        return cue('二乗を、同じかっこをふたつかけた式に直そう。','xと数をかける組は何回出てくるかな？ 同類項を集めよう。');
      case '9-kazu-product-constant-term':
        return cue(opposite?'それぞれのかっこの中で、文字のない項の符号を見よう。':'どの項とどの項をかけたら、文字が残らないかな？',
          'かっこの中の数どうしをかけよう。符号もいっしょに考えてね。');
      case '9-kazu-factor-by-sum-product':
        return cue('積が、文字のない項の数になる組を書き出そう。','その中で、和がxの係数になる組を探そう。');
      case '9-kazu-factor-common-monomial':
        return cue('どちらの項にもふくまれる数と文字を見つけよう。','くくり出す数と文字で、それぞれの項を割ってみよう。');
      case '9-kazu-simplify-square-root':
        return cue('根号の中に、同じ整数をふたつかけた部分を探そう。','二乗の部分を根号の外に出すとき、どの数になるかな？');
      case '9-kazu-multiply-square-roots':
        return cue('根号どうしのかけ算を、ひとつの根号にまとめよう。','中の数の積が、どの正の整数の二乗になるか調べよう。');
      case '9-order-quadratic-square-roots':
        return cue('二乗すると右辺になる数を、数直線で探そう。','正と負の両方を式に入れて、解がすべてあるか確かめよう。');
      case '9-order-zero-product':
        return cue('かっこの前のxも、積を作るひとつの因数だよ。','積がゼロになるとき、どちらの因数がゼロでもよいね。');
      case '9-order-shifted-square-roots':
        return cue('かっこの中をひとつの数と見て、平方根を考えよう。','かっこの中が正の場合と負の場合を解き、大きい方を選ぼう。');
      case '9-order-quadratic-factorization':
        return cue('積が文字のない項、和がxの係数になる数の組を探そう。','因数分解したら、各かっこの中がゼロになるxを求めよう。');
      case '9-order-quadratic-rectangle':
        return cue('横の長さもxを使って表し、面積の式を立てよう。','右辺をゼロにして因数分解しよう。長さに使える解はどちら？');
      case '9-order-complete-square':
        return cue('二乗の式にするには、xの係数を半分にしてみよう。','その半分の数を二乗して、両辺に同じだけたそう。');
      case '9-chart-parabola-opening':
        return cue('xを二乗した数にかかる係数の符号に注目しよう。','原点から左右に少し動いたときのyの符号を調べよう。');
      case '9-chart-quadratic-substitution':
        return cue(opposite?'二乗の部分と、その前の係数の符号を分けて見よう。':'xの場所に、値をかっこで囲んで入れよう。',
          'かっこの中だけを先に二乗してから、係数をかけよう。');
      case '9-chart-quadratic-increase':
        return cue('はじめと終わりのxをそれぞれ式に入れよう。','求めたいのはyの増えた分。終わりの値から何を引く？');
      case '9-chart-quadratic-coefficient':
        return cue(opposite?'xが負のときも、xを二乗した数の符号を確かめよう。':'点の座標を式に入れて、どの数を二乗するか確かめよう。',
          'xを二乗した数で両辺を割って、aだけを残そう。');
      case '9-chart-quadratic-rate':
        return cue('区間の両端でyの値をそれぞれ求めよう。','yの増加量を求めたら、xの増加量で割ろう。');
      case '9-chart-quadratic-minimum':
        return cue('放物線が開く向きを見て、低い場所を探そう。','区間の両端と原点でyをくらべよう。符号にも注意しよう。');
      case '9-chart-parabola-line-intersection':
        return cue('交点では直線と放物線のyが等しくなるよ。','ふたつの式を等しくおき、因数分解しよう。原点以外の解は？');
      case '9-shape-similar-area-ratio':
        return cue('相似比は長さの比だね。面積では何が変わるかな？','底辺だけでなく高さも同じ比で変わる。両方の分をかけよう。');
      case '9-shape-representative-sample':
        return cue('調べたい全体の中で、選ばれにくい人はいないかな？','特定の人だけに聞くと、全体の様子とずれることがあるよ。');
      case '9-shape-similar-side-length':
        return cue('相似比で、小さい方と大きい方はどちらの数かな？','対応する辺の長さも同じ比になるよ。何倍かを使おう。');
      case '9-shape-inscribed-angle':
        return cue('中心角と円周角は、どちらも同じ弧を見ているね。','同じ弧の中心角は、円周角をふたつ合わせた大きさだよ。');
      case '9-shape-pythagorean-leg':
        return cue('いちばん長い辺を見つけよう。求めるのは斜辺かな？','斜辺の二乗から、もう一方の辺の二乗を引いて平方根を考えよう。');
      case '9-shape-similar-volume-ratio':
        return cue('たて、横、高さはそれぞれ何倍になる？','それぞれの倍率をかけ合わせて、体積が何倍か求めよう。');
      case '9-shape-estimate-population':
        return cue('調べた人の中で、歩いて通学する人の割合を考えよう。','標本で求めた割合が全体でも同じと考え、人数にもどそう。');
      case '9-shape-pythagorean-hypotenuse':
        return cue('直角をはさむ辺の長さをそれぞれ二乗してみよう。',prompt.includes('広場')?
          '二乗の和の正の平方根が対角線だね。辺を通る長さとの差は？':'二乗の和を求めたら、その正の平方根を探そう。');
      default:return '';
    }
  }
""";
}
