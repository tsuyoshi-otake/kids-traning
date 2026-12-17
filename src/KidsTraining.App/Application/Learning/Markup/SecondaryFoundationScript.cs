namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // These checks isolate one step before the learner tries another full problem.
    // A skill name may recur in a later grade with a different learning goal.
    private const string SecondaryFoundationScript = """
  secondaryFoundation(q,skill,reason){
    switch(Number(q?.unitGrade||q?.grade)+'/'+skill){
      // 中学1年
      case '7/combine-like-terms':
        return ['同じ文字の項','2a＋4a＋1 をまとめると？','6a＋1','7a',
          'a がある項だけをまとめると、a が 2＋4 で6個。文字のない 1 はそのまま残そう。'];
      case '7/linear-two-step':
        return ['両辺に同じ操作','2x＋3＝9 の両辺から 3 を引くと？','2x＝6','2x＝12',
          '左辺の ＋3 を消すには、右辺からも 3 を引くよ。9−3＝6 だね。'];
      case '7/inverse-proportion-value':
        return ['反比例の積','xy＝12 で、x＝3 のときの y は？','4','36',
          reason==='conditions'?'反比例では x と y の積が一定だよ。3 と何をかけると 12 になるかな。':'3y＝12 だから、12 を 3 で割ると y＝4 だよ。'];
      case '7/base-area-times-height':
        return ['柱の体積','底面積が 4 cm²、高さが 3 cm の四角柱の体積は？','12 cm³','7 cm³',
          '高さ 1 cm 分の体積は 4 cm³。それが3段あるので 4×3＝12 だよ。'];
      case '7/third-person-present':
        return ['三人称単数','「彼は毎日料理をします」 He □ every day.','cooks','cook',
          '今の習慣を表す文だよ。主語が He なので、cook に s を付けよう。'];
      case '7/does-base-verb':
        return ['Does と動詞の原形','「この鳥は歌いますか」 Does this bird □?','sing','sings',
          '疑問文の先頭の Does が三人称単数を表すよ。後ろの動詞は原形の sing を使おう。'];

      // 中学2年
      case '8/eliminate-by-addition':
        return ['加減法で文字を消す','x＋y＝8 と x−y＝2 の左辺どうし、右辺どうしを足すと？','2x＝10','2x＋2y＝10',
          '＋y と −y の和は 0 になるよ。左辺には x＋x が残り、右辺は 8＋2 だね。'];
      case '8/slope-from-points':
        return ['傾きの求め方','直線上で x が 2 増えると y が 6 増えた。傾きは？','3','1/3',
          'x が 1 増えるときの y の増加量を求めよう。6÷2＝3 だよ。'];
      case '8/triangle-angle-sum':
        return ['三角形の内角','三角形の内角が 90° と 55°。残りの角は？','35°','125°',
          '三つの内角の和は 180°。90° と 55° の両方を引こう。'];
      case '8/count-die-outcomes':
        return ['条件に合う目','1から6の目があるさいころで、5以上の目は何通り？','2通り','1通り',
          '「5以上」には 5 も入るよ。条件に合うのは 5 と 6 だね。'];
      case '8/past-progressive':
        return ['過去の途中の動作','At noon, I was drawing a flower.　正午に何をしていた？','花の絵を描いていた','花の絵を描き終えた',
          'was と動詞の ing 形の組み合わせは、そのとき途中だった動作を表すよ。'];
      case '8/comparative-than':
        return ['比較級と than','The lake is deeper than the pool.　深いのはどちら？','湖','プール',
          'deeper は「より深い」という意味だよ。than の後ろのプールと、主語の湖を比べているね。'];

      // 中学3年
      case '9/simplify-square-root':
        return ['根号の中の平方数','√12＝√(4×3) を簡単にすると？','2√3','4√3',
          '√4 は 2 だよ。√4×√3 と分けて 2√3 にしよう。'];
      case '9/quadratic-square-roots':
        return ['平方根の正負','x²＝9 の解をすべて示しているのは？','3 と −3','3 だけ',
          '3×3 も (−3)×(−3) も 9 だよ。負の数も確かめよう。'];
      case '9/quadratic-substitution':
        return ['負の数の代入','y＝3x² に x＝−1 を代入したときの y は？','3','−3',
          '負の数をかっこに入れ、(−1)²＝1 を先に計算するよ。次に 3 をかけよう。'];
      case '9/pythagorean-hypotenuse':
        return ['斜辺の2乗','直角をはさむ辺が 1 cm と 2 cm。斜辺の長さを c cm とすると c² は？','5','3',
          '三平方の定理で、斜辺の2乗は他の2辺の長さの2乗の和。1²＋2²＝1＋4 だよ。'];
      case '9/passive-form':
        return ['受け身の形','「この歌は毎年歌われます」 This song is □ every year.','sung','sing',
          '歌は歌われる側だね。受け身は be 動詞の後に過去分詞を置くので、sing を sung にしよう。'];

      // 高校1年
      case '10/reverse-inequality':
        return ['負の数で割る','−2x＜−8 の両辺を −2 で割ると？','x＞4','x＜4',
          '負の数で割ると不等号の向きが逆になる。x＝5 を元の式に入れると −10＜−8 が成り立つ。'];
      case '10/complete-square':
        return ['平方完成の準備','x²＋2x に何を足すと (x＋1)² になる？','1','2',
          '(x＋1)² を展開すると x²＋2x＋1。足りないのは定数項の 1。'];
      case '10/area-included-angle':
        return ['正弦で高さを出す','三角形で、底辺と 30° をなす辺が 2 cm。sin 30°＝1/2 のとき、高さは？','1 cm','4 cm',
          '高さを 2 cm で割った値が sin 30°。高さは 2×(1/2)＝1 cm。'];
      case '10/without-replacement':
        return ['取り出した後の個数','赤玉2個と青玉2個から赤玉を1個取り、戻さない。次に無作為に1個取るとき赤の確率は？','1/3','1/2',
          '残ったのは赤1個と青2個。全部で3個になったので、分母も変わる。'];
      case '10/notice-update':
        return ['変更後の予定','The bus usually leaves at two. Today it leaves at three.　今日の出発は？','3時','2時',
          'usually は普段、today は今日を指す。今日の予定は2文目で確認する。'];
      case '10/relative-link':
        return ['先行詞と関係代名詞','The bike □ broke down is mine.　□ に入る関係代名詞は？','which','who',
          '説明されるのは物を表す the bike。続く broke down の主語になる which を選ぶ。'];

      // 高校2年
      case '11/remainder-theorem':
        return ['余りの定理','P(x) を x＋1 で割った余りを求めるには、どちらを計算する？','P(−1)','P(1)',
          '割る式が 0 になる x を探すと、x＝−1。P(x)＝(x＋1)Q(x)＋余り に代入すれば余りだけが残る。'];
      case '11/coordinate-distance':
        return ['座標の差','点 A(−2, 1) と B(1, 5) の横方向の距離は？','3','1',
          '横方向は x 座標だけを見る。1−(−2)＝3 なので、横の長さは 3。'];
      case '11/polynomial-derivative':
        return ['べきの微分','x³ を x で微分すると？','3x²','3x³',
          '指数の 3 を係数にして、指数を 1 減らす。3−1＝2 だから 3x² になる。'];
      case '11/geometric-term':
        return ['等比数列の公比','初項が 2、公比が 3 の等比数列の第2項は？','6','5',
          '公比は次の項に進むときにかける数。最初の 2 に 3 を1回かける。'];
      case '11/read-qualification':
        return ['例外を示す語','The pool is open every day except Monday.　月曜日は利用できる？','利用できない','利用できる',
          'except は「〜を除いて」。every day に続く例外まで読んで、月曜日を除く。'];
      case '11/hypothetical-present':
        return ['現在の仮定','今は海辺に住んでいない。「もし海辺に住んでいたら」 If I □ by the sea, I could swim daily.','lived','live',
          '現在の事実に反する想像を表すとき、if 節では動詞を過去形にする。ここでは lived が合う。'];

      // 高校3年
      case '12/removable-quadratic':
        return ['極限の前の約分','x≠1 のとき、(x²−1)/(x−1) を簡単にすると？','x＋1','x−1',
          '分子は (x＋1)(x−1) と因数分解できる。x≠1 なので x−1 を約分できる。'];
      case '12/derivative-composition':
        return ['合成関数の微分','u＝7x−1 のとき、u² を x で微分すると？','14u','2u',
          'u² を u で微分した 2u に、内側の u を x で微分した 7 をかける。'];
      case '12/primitive-initial-value':
        return ['積分定数の決定','F(x)＝x²＋C、F(0)＝3 のとき C は？','3','0',
          'x＝0 を代入すると F(0)＝0²＋C。与えられた値 3 と等しくなるように C を決める。'];
      case '12/vector-dot':
        return ['内積と成分','ベクトル (1, 2) と (3, 4) の内積を表す式は？','1×3＋2×4','1×4＋2×3',
          '同じ位置の成分をかけて足す。第1成分同士で 1×3、第2成分同士で 2×4。'];
      case '12/evaluate-sample':
        return ['調査対象の範囲','Only choir members answered the survey.　回答した人について確実に言えるのは？','全員が合唱部員だ','合唱部員全員が回答した',
          'only は回答者を合唱部員に限定する。回答しなかった部員がいる可能性は残る。'];
      case '12/past-counterfactual':
        return ['過去の事実に反する仮定','昨日は知らせを聞かなかった。If I □ the news yesterday, I would have helped.','had heard','hear',
          '過去に実現しなかった条件は、if 節で had と過去分詞を使う。hear の過去分詞は heard。'];
      default:return null;
    }
  }
""";
}
