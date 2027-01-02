namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Learning questions for grades 7 to 12. SkillCheckScript describes the rows.
    private const string SecondaryCheckScript = """
  secondaryChecks(){
    return {
      'secondary|kanji-compound-reading':[['音読みと訓読み','「登校」を「とうこう」と読むのは？','音読み','訓読み','熟語は音読みが多い。同じ漢字を使う別の熟語の読みも思い出そう。']],
      'secondary|passage-detail':[['条件を読む','「平日は正午に閉まる。ただし土曜は三時まで開く。」平日に開いているのは？','正午まで','三時まで','「ただし」の後には、ちがう場合が書かれる。問われた場合がどちらに当たるかを確かめよう。']],
      'secondary|passage-order':[['出来事の順','「門を見た。昨日、鍵をかけたことを思い出した。」先にあったのは？','鍵をかけた','門を見た','「昨日」「以前」などの言葉から、文の順ではなく時間の順に並べよう。']],
      'secondary|passage-reference':[['指示語','「兄が予定を変えた。それが母を困らせた。」「それ」は？','兄が予定を変えたこと','母','指示語は、前の文全体の内容を指すことがあるよ。']],
      'secondary|passage-reason':[['理由を読む','「窓を閉めた。紙が風で飛びそうだったのだ。」閉めた理由は？','紙が飛ぶのを防ぐため','部屋を暗くするため','「のだ」は、前の行動の理由を説明することが多いよ。']],
      'secondary|passage-feeling':[['心情を読む','「出発の前に、何度もかばんの中を確かめた。」読み取れる心情は？','忘れ物への不安','準備を終えた満足','心情の言葉がないときは、行動をくり返す理由を考えよう。']],
      'secondary|passage-summary':[['筆者の主張','「商品が増えて便利になった。しかし、選ぶ時間も増えた。」筆者が強調するのは？','選ぶ時間が増えたこと','便利になったこと','「しかし」の後に、筆者の言いたいことがよく書かれるよ。']],

      'japanese.g9.language-classics|passive-voice':[['受け身','「犬が弟に呼ばれる。」呼んでいるのは？','弟','犬','「れる・られる」の文では、動作をする人に「に」が付くよ。']],
      'japanese.g9.language-classics|verse-pause':[['切れ字','「夏草や」の「や」の働きは？','そこで切って感動を示す','場所を並べて示す','切れ字は「や・かな・けり」。その直後で意味が切れるよ。']],
      'japanese.g9.communication-reading-writing|alternative-cause':[['ほかの原因','大雨の週に傘の宣伝をして、傘が売れた。売れたのは宣伝のおかげ？','それだけとは決められない','宣伝のおかげと決まる','同じ時期に起きた別の出来事も、原因かもしれないよ。']],

      'math.g7.proportion-functions|figure-line-1':[['比例のグラフ','y=axのグラフが点(3,9)を通る。aの求め方は？','9÷3','3÷9','通る点のyの値を、xの値でわるよ。']],
      'math.g7.proportion-functions|figure-line-5':[['比例のグラフ','y=axのグラフが点(3,9)を通る。aの求め方は？','9÷3','3÷9','読みやすい点を1つ選び、x座標とy座標をグラフから正しく読もう。']],
      'math.g7.plane-solid-data|outlier-resistant-center':[['極端な値','1、2、3、4、90。多くの値に近い代表値は？','中央値の3','平均値の20','平均値は、1つの極端な値に大きくえいきょうされるよ。']],
      'math.g8.linear-functions|figure-line-1':[['切片','直線がy軸と点(0,3)で交わる。切片は？','3','0','切片は、x=0のときのyの値だよ。'],
        ['切片','直線がy軸と点(0,7)で交わる。切片は？','7','0','切片は、x=0のときのyの値だよ。']],
      'math.g8.linear-functions|figure-line-3':[['傾き','点(1,2)と点(2,5)を通る。傾きを求める式は？','(5−2)÷(2−1)','(2−1)÷(5−2)','傾きは、yの増加量をxの増加量でわるよ。']],
      'math.g8.probability-distribution|box-quartiles':[['箱の両端','箱ひげ図の箱の左端が表すのは？','第1四分位数','最小値','箱は、真ん中のおよそ半分のデータが入る範囲だよ。']],
      'math.g8.probability-distribution|data-range':[['範囲','最小値3、最大値8。範囲を求める式は？','8−3','8＋3','範囲は、データのちらばりの幅だよ。']],
      'math.g8.probability-distribution|figure-box-3':[['四分位範囲','第1四分位数4、第3四分位数9。四分位範囲の式は？','9−4','9＋4','箱の右端と左端の値を読んで、差を求めるよ。']],
      'math.g8.probability-distribution|figure-box-5':[['図の範囲','箱ひげ図で、データの範囲を求めるのに使うのは？','ひげの両端','箱の両端','ひげの両端が、最小値と最大値を表すよ。']],
      'math.g9.quadratic-functions|figure-quadratic-1':[['2乗の計算','x=−3のとき、x²の値は？','9','−9','負の数を2乗すると正になる。係数は2乗した後にかけるよ。'],
        ['2乗の計算','x=−5のとき、x²の値は？','25','−25','負の数を2乗すると正になる。係数は2乗した後にかけるよ。']],
      'math.g9.quadratic-functions|figure-quadratic-3':[['変化の割合','xが2増え、yが6増えた。変化の割合の式は？','6÷2','6×2','2つの点の座標を読んで、yの増加量をxの増加量でわるよ。']],

      'science.g8.weather|pressure-map':[['気圧と空気','地表付近の空気は、どちらへ動く？','気圧の低い所へ','気圧の高い所へ','高気圧からふき出し、低気圧へふきこむよ。']],
      'science.g8.weather|isobar-spacing':[['等圧線の間隔','等圧線の間隔がせまい所の風は？','強い','弱い','せまいほど、短い距離で気圧が大きく変わるよ。']],
      'social.g7.geography-foundations|ocean-directions':[['海の位置','日本の東側に広がる海は？','太平洋','大西洋','世界地図で、大陸と海の並びを順にたどろう。']],
      'social.g7.geography-foundations|landlocked-countries':[['内陸国','内陸国の国境の外側にあるのは？','ほかの国の陸地','広い海','国の一部でも海に面していれば、内陸国ではないよ。']],
      'social.g7.geography-foundations|climate-graph':[['雨温図','雨温図の棒グラフが表すのは？','降水量','気温','折れ線と棒を分けて読み、季節ごとの特徴を見つけよう。']],

      'english.g9.five-domains-integration|survey-summary':[['割合の表現','20人中10人が選んだ。英語では？','half of the students','all of the students','数を割合の言葉に直すと、結果を短くまとめられるよ。']],
      'english.g10.communication-1|combine-updates':[['変更を読む','At first: 3:00. The new time is one hour later. 新しい時刻は？','4:00','2:00','最初の情報に、後から来た変更を重ねて読もう。']],
      'english.g11.communication-2|reading-purpose':[['書き手の目的','Please bring an umbrella. この文の目的は？','準備を頼む','感想を伝える','Pleaseや命令文から、相手にしてほしいことを読み取ろう。']],
      'english.g12.communication-3|implicit-message':[['行間を読む','When I looked up, it was already dark. 分かることは？','時間がたっていた','朝になっていた','直接書かれていないことは、場面の変化から考えるよ。']],
      'english.g12.communication-3|trace-argument':[['論の転換','It is cheap. Yet it breaks easily. 筆者が注意を促すのは？','壊れやすさ','安さ','Yetの後で、前の文と反対の点が示されるよ。']],
      'english.g12.communication-3|evaluate-dialogue':[['別の原因','A: Sales rose after the ad. B: It was also a holiday. Bの発言は？','別の原因を示す','完全に賛成する','also以下で、ほかの説明ができることを示しているよ。']],
      'english.g12.communication-3|weigh-evidence':[['根拠の強さ','The new road is faster. 確かめるのに役立つのは？','実際にかかった時間','道路の色','主張の言葉と、直接つながる証拠を選ぼう。']],
      'english.g12.communication-3|synthesize-sources':[['情報を重ねる','A: Night buses run only on Friday. B: I need a night bus. Bが乗れるのは？','金曜の夜','月曜の夜','2つの情報の両方に合うものだけが残るよ。']],
      'english.g12.logic-expression-3|source-attribution':[['事実と推測','調べて分かった事実を示す書き出しは？','The survey found ...','This may mean ...','だれの情報か、自分の考えかを、書き出しで区別するよ。']],
      'english.g12.logic-expression-3|design-test':[['条件をそろえる','2つの勉強法を比べる。両方の組でそろえるのは？','テストの内容','生徒の感想','比べたいもの以外の条件を、同じにするよ。']],
      'english.g12.logic-expression-3|concluding-synthesis':[['結論のまとめ','It is fast but noisy. 両方の点をふまえた結論は？','速さを生かし、音を減らす','速さだけを勧める','よい点と問題点の両方に答える結論を選ぼう。']]
    };
  }
""";
}
