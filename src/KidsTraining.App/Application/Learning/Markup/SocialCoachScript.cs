namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string SocialCoachScript = """
  socialCoachHint(q,answer,miss){
    if(q?.topic!=='shakai'||!(q.grade>=4)||!q.skill)return '';
    const hint=(focus,next)=>(miss>1?next:focus)+'　';
    const text=q.prompt||'';
    switch(q.skill){
      // Places, public services and local records
      case 'prefecture-map':
        return hint('どの 地域を さがすのかな？','海や 市の さかいを 目じるしに、場所を しぼってみよう。');
      case 'prefecture-system':
        if(text.includes('数'))return hint('都・道・府・県の 四つに 分けてみよう。','都、道、府の 数を 先に まとめて、県の 数と 合わせよう。');
        return hint('県の 仕事を する 建物と、町の 名前を 分けよう。','「どこに あるか」を 表す ことばが つくのは どれかな？');
      case 'population-comparison':
      case 'crop-yields':
        return hint('二つの 地域の うち、数が 大きいのは どちらかな？','大きい 数から 小さい 数を 引いて、どちらが いくつ 多いか よもう。');
      case 'water-supply':
        return hint('水は 今、どこから どこへ むかっているかな？','家で 使う 前と あとに 分けて、水の 通り道を たどろう。');
      case 'water-conservation':
        if(text.includes('何L'))return hint('1回で、どれだけ 水を へらせたかな？','1回で へらせた 量を、使った 回数だけ たそう。');
        return hint('水を 送り出してから 家に つくまでを 考えよう。','とちゅうで 水が もれたら、家に とどく 量は どうなるかな？');
      case 'waste-prevention':
        return hint('ものが ごみに なる 前の ことを 考えよう。','使い終わった あとに、何が のこるかを くらべよう。');
      case 'reuse-recycling':
        return hint('もう 一度 使う とき、形は どうなっているかな？','同じ ものを 使うのか、材料に もどすのかで 分けよう。');
      case 'waste-change':
        return hint('はじめの 量と、あとの 量に 注目しよう。','二つの 量の ちがいを 出して、どれだけ へったかを 見よう。');
      case 'hazard-map':
        return hint('何の ために 色や しるしを つけた 地図かな？','色の せつめいを よんで、その 場所で 何が 起こりそうか 考えよう。');
      case 'heritage-sources':
        return hint('知りたいのは、いつの どんな ことかな？','その ころの 人が 何を のこしていたら わかるかな？');
      case 'heritage-transmission':
        return hint('だれから だれへ 伝わるのかな？','今の 子どもが 大人に なった とき、同じ ことが できるかな？');
      case 'disaster-records':
        return hint('町に どんな ことが 起こったのかな？','何が どう 動いたか、きろくの 中から さがそう。');
      case 'compare-past-records':
        return hint('話や きろくが、いつの ものかに 注目しよう。','同じ 年の きろくを さがし、話と 合うか くらべよう。');
      case 'photo-evidence':
        return hint('写真の 中で 見える ものを 言ってみよう。','その ときに 見えた ことと、あとで 考えた ことを 分けよう。');
      case 'local-project-purpose':
        return hint('はじめに 町の 人が こまっていたのは 何かな？','その くふうで、くらしの どこが かわるか 考えよう。');
      case 'local-project-evidence':
      case 'environment-outcomes':
        return hint('取り組みが うまく いくと、何が かわるかな？','同じ 場所で、始める 前と あとの 数や ようすを くらべよう。');
      case 'area-totals':
        return hint('町ぜんたいに 入る 地区を たしかめよう。','地区ごとの 数を 一度ずつ 足して、見出しと 合わせよう。');
      case 'survey-scope':
        return hint('話を 聞いたのは、どこの 何人かな？','聞いた 人の 数と、その 中で 同じ 答えを した 人の 数を 分けよう。');

      // Food, work and the environment
      case 'compare-climates':
        if(text.includes('気温の差'))return hint('二つの 月の 気温に 注目しよう。','低い ほうから 高い ほうまで、何度 はなれているかな？');
        return hint('季節が 同じでも、場所が 変わると どうなるかな？','同じ 月の 暑さや 寒さと、くらしの 様子を 結びつけよう。');
      case 'island-areas':
        return hint('島の 長さと 広さを 分けて 考えよう。','地図や 数を 使って、広い 島から 順に ならべよう。');
      case 'classify-landforms':
        return hint('土地の 形を 上や 横から 思いうかべよう。','海や 川との 位置や、土地の 高さに 合う 地形を さがそう。');
      case 'fishing-production':
        if(/将来|来年|とりすぎ/.test(text))return hint('来年の 海の 中を 思いうかべよう。','今 とらずに 海に 残した 魚が どうなるか 考えよう。');
        return hint('海で 何を、どのように 手に 入れているかな？','人が 魚や 貝に どんな 世話を しているかに 注目しよう。');
      case 'agricultural-adaptation':
      case 'regional-farming':
        return hint('その 土地の 広さや 天気に 注目しよう。','そのまま 農業を すると、何が よくて 何に こまるかな？');
      case 'food-distribution':
        return hint('食べ物が とれた 所と、食べる 所を 見つけよう。','食べ物の 通り道を 矢印で つなぎ、運び方を くらべよう。');
      case 'food-self-sufficiency':
        return hint('食べた 量の 全体を 一本の 帯に してみよう。','帯を、国内で 作った 分と 外国で 作った 分に 分けよう。');
      case 'factory-location':
      case 'industry-location':
        return hint('工場に 入る ものと、出る ものに 注目しよう。','工場の 場所を 変えたら、何を 運ぶ 道のりが 変わるかな？');
      case 'production-inputs':
        return hint('作り始めと できあがりを 見くらべよう。','その ものは、形を 変えるのかな？ 組み立てに 使うのかな？');
      case 'quality-control':
        return hint('作り終わってから 店に 届くまでに 注目しよう。','使う 人が こまらないために、何を たしかめたいかな？');
      case 'information-date':
        return hint('書いた 人の「今」と 読む 人の「今」は 同じかな？','記事を 書いた ときを 出発点に、時間を たどってみよう。');
      case 'choose-transport':
        return hint('どこから どこまで 荷物を 運ぶのかな？','届け先までの 道すじを 描き、時間や 台数を くらべよう。');
      case 'inventory-planning':
        return hint('作る 数と 売れる 数は、いつも 合うかな？','店と 倉庫に、品物が いくつ 出入りするか たどろう。');
      case 'forest-soil':
        return hint('森に 雨が ふったときの 地面を 思いうかべよう。','木の 根が ある 地面と ない 地面で、水や 土の 動きを くらべよう。');
      case 'sustainable-forestry':
        return hint('木を 切った あとの 森に 注目しよう。','何年も 先に 同じ 森で 木を 使えるか 考えよう。');
      case 'forest-habitats':
        return hint('森の 中で 生き物は 何を しているかな？','木が なくなったら、どんな 場所に こまるか 考えよう。');
      case 'river-source':
        return hint('川の 始まりと 終わりを 見分けよう。','山と 海の 間に 川を 描いて、水の 流れる 向きを 入れよう。');
      case 'disaster-support-roles':
        return hint('助ける 側は だれかな？','自分、近所の 人、市や 県で、できる ことを 分けよう。');
      case 'river-records':
        return hint('一つの 場所の 記録だけで 何が わかるかな？','別の 記録を 重ねると、川の どこまで 様子が 見えるかな？');
      case 'compare-policy-options':
        if(/1人あたり|1人当たり/.test(text))return hint('それぞれの 案で 使う 人の 数が ちがうね。','案ごとに 費用を 人数で 分けてから、差を 求めよう。');
        return hint('案を 実行したら、だれの くらしが 変わるかな？','よくなる 点と、新しく かかる お金や 手間を ならべよう。');

      // Government, history and international exchange
      case 'constitutional-principles':
        return hint('国の 政治の 土台になる 考え方に 注目しよう。','決める人、一人一人の くらし、戦争の どれと 関係するかな？');
      case 'popular-sovereignty':
        return hint('政治に 人々の 考えが どう 届くのかな？','意見を 出す人と、代表を 選ぶ人に 注目しよう。');
      case 'constitutional-supremacy':
        return hint('国の 決まりには、もとになる 決まりが あるね。','二つの 決まりが 合わないとき、どちらを 先に 考えるかな？');
      case 'public-services':
        return hint('町に 住む いろいろな 人を 思いうかべよう。','使いたい 人の 中に、使いにくい 人が いないか 考えよう。');
      case 'separation-of-powers':
        return hint('国の 仕事を 分けて 考えよう。','決まりを 作る、実行する、争いを 解決する。どれが 関わるかな？');
      case 'budget-documents':
        return hint('何の ために、いつ 使う お金かな？','これから 必要な 金額か、すでに 使った 金額かを 見分けよう。');
      case 'budget-allocation':
        return hint('予算の 全体と、使い道ごとの 金額を 分けよう。','全体を 帯で 表して、使い道ごとに しきりを 入れてみよう。');
      case 'ancient-farming':
      case 'archaeological-evidence':
        return hint('見つかった ものは、いつ どこで 使われたかな？','その ころの 人が 何を していたら、そこに 残るか 考えよう。');
      case 'people-and-culture':
        return hint('人物の 名前と 活動した 時代に 注目しよう。','その 時代の くらしを 思いうかべ、作品や 建物と 結びつけよう。');
      case 'warrior-government':
        return hint('どの 時代の 幕府の 話かな？','政治の 中心になった 人と、その 人に 従った 人を 分けよう。');
      case 'historical-contribution':
        return hint('その 人が 生きた ころは どんな 世の中かな？','仕事を 終えた あと、何が 変わってほしかったのかな？');
      case 'ino-survey':
        return hint('海岸の 形を 紙に 残す 場面を 思いうかべよう。','曲がり角ごとに 何を 記録すれば、同じ 形を かけるかな？');
      case 'modern-government':
        return hint('政治の しくみが 変わった 時代を 確かめよう。','変わる 前と あとで、だれが どう 政治に 関わったかな？');
      case 'un-cooperation':
        return hint('戦争の あと、国どうしで 何を よくしたかったのかな？','一つの 国では 難しい 仕事と、それに 関わる 組織を 結ぼう。');
      case 'trade-direction':
        return hint('どちらの 国から 見た 言い方かな？','品物が 動く 向きに 矢印を 引き、出発と 到着を 分けよう。');
      case 'world-map':
        return hint('二つの 国を 同時に 見られるかな？','一方の 国から もう一方まで、海や 陸を たどってみよう。');
      case 'exchange-fields':
        return hint('国どうしで 何を いっしょに したかな？','その 活動が 学校の どんな 授業に 近いか 考えよう。');
      case 'cultural-comparison':
        return hint('同じ 話題で、二つの 文化を くらべよう。','片方だけに 合う ことと、両方に 合う ことを 分けよう。');
      case 'aid-needs':
        return hint('支えを 受ける 人の 立場で 考えよう。','その 人の 何が 楽になれば、目的に 合うか 考えよう。');
      case 'time-difference':
        return hint('同じ 瞬間でも、二つの 時計の 針は どこかな？','片方の 時計を 進めるとき、もう片方も 同じだけ 進めよう。');
      case 'cross-border-environment':
      case 'global-environment':
        return hint('原因が ある 所と、影響が 出る 所に 注目しよう。','地図に 国の 境を 引いて、影響が どこまで 届くか 考えよう。');

      // Middle school geography
      case 'latitude-longitude':
        return hint('南北と東西のどちらの位置を示す数字かな？','地球を思い浮かべ、南北を分ける線と両極を結ぶ線を区別しよう。');
      case 'ocean-directions':
        return hint('進む向きと、相手の大陸から見た向きを分けよう。','海を渡る矢印をかいて、着いた岸から出発地をふり返ろう。');
      case 'longitude-difference':
        if(/時刻|何時|時差/.test(text))return hint('二つの都市は経度で何度離れているかな？','地球が24時間で360度回ることから、何時間分か考えよう。');
        return hint('二つの地点は経度0度の線の同じ側かな？','0度を中心に左右に目もりをつけ、二つの地点の間を測ろう。');
      case 'landlocked-countries':
        return hint('その国を一周すると何と接しているかな？','港まで陸路で行くとき、ほかの国を通る必要があるか考えよう。');
      case 'regional-comparison':
        return hint('二つの地域の何を比べたいのかな？','調べたいこと以外に、結果を変えそうな条件を探そう。');
      case 'geographic-rates':
      case 'per-farm-output':
        return hint('「何あたり」か「何のうち」かに注目しよう。','地域ごとに、求めたい量と、割るもとになる数を組にしよう。');
      case 'climate-graph':
        return hint('知りたい数の単位は何かな？','単位に合う目もりを選び、対応する棒か線を月ごとにたどろう。');
      case 'spatial-evidence':
        return hint('どこに、何が集まっているのかな？','場所ごとの違いを説明できる資料を、地図に重ねて考えよう。');
      case 'map-projections':
        return hint('丸い地球を平らに表すと、どこかにひずみが出るね。','比べたいものが、その地図で正しく表されているか確かめよう。');
      case 'regional-division':
        return hint('いくつかの県を一組にする理由を考えよう。','気候や産業の地図を重ね、どこで区切ると特徴が見えるかな？');
      case 'regional-location':
        return hint('地名を手がかりに、日本地図の一部を思い浮かべよう。','海や大きな都市の位置を決めて、そこから周りをたどろう。');
      case 'winter-monsoon':
        return hint('冬の風が山をこえる前と後に注目しよう。','海から山へ風をたどり、雪を降らせると水分がどうなるか考えよう。');
      case 'transport-policy':
        return hint('移動する人は、どこで何に困っているかな？','その案を実行すると、いつ、どこを通る人が助かるか考えよう。');
      case 'population-distribution':
        return hint('人が動くと、出た所と入った所はどう変わるかな？','町の境を線でかき、その線をこえる人の動きを矢印にしよう。');

      // Middle school history
      case 'river-civilizations':
        return hint('その文明が栄えたのは、どの大陸のどの辺りかな？','文明の中心に近い川を、海に出る所からたどってみよう。');
      case 'east-asian-exchange':
        if(/札|正式な船/.test(text))return hint('港で船を受け入れる側になってみよう。','相手が約束した船だと、両方の国でどう確かめられるかな？');
        return hint('交流した時代と、そのころの国名を確かめよう。','どこからどこへ、人や品物が動いたかを矢印で表そう。');
      case 'kamakura-government':
        return hint('武士の政権が始まったころに注目しよう。','京都の朝廷と区別して、東国の拠点と指導者を組にしよう。');
      case 'ritsuryo-registers':
        return hint('政府から見て、どんな人に田を分けたいのかな？','村ごとに何を記録しておくと、対象の人を数えられるかな？');
      case 'regency-government':
        return hint('天皇と藤原氏のつながりに注目しよう。','家族の関係を線で結び、天皇を助けた役職と結びつけよう。');
      case 'warrior-land-ties':
        return hint('将軍と御家人は、相手に何を期待していたかな？','それぞれが相手にしたことを、二本の矢印に分けよう。');
      case 'medieval-society':
        return hint('中世の人々がどこで何をしていたかに注目しよう。','土地を治める人と、村や町で暮らす人の両方から考えよう。');
      case 'edo-foreign-exchange':
        return hint('外国との行き来が許された場所に注目しよう。','相手の国と窓口になった場所を組にして、交流の記録を探そう。');
      case 'edo-transport':
        return hint('江戸時代に、どこからどこへ移動していたのかな？','人と品物に分けて、行き先に集まった理由を考えよう。');
      case 'meiji-administration':
        return hint('明治の初めに、どんな決まりを変えたのかな？','土地を治める人や税の決め方を、改革の前後で比べよう。');
      case 'industrialization':
      case 'modernization-impacts':
        return hint('変化の前後で、だれの暮らしが変わったかな？','仕事を進める側と、そこで働く人や住む人の両方から考えよう。');
      case 'transport-modernization':
        return hint('遠くの町へ人や知らせを送る場面を考えよう。','同じ二つの町を結ぶのに、以前と比べて何が変わるかな？');
      case 'political-participation':
        if(/選挙|議会開設/.test(text))return hint('制度が始まった年と、参加できた人を分けよう。','参加の条件を知るには、当時のどんな決まりが必要かな？');
        return hint('当時の人々は、だれの声を政治に届けたかったのかな？','人々が求めた話し合いの場と、運動の名前を結びつけよう。');
      case 'cold-war':
        return hint('戦後、二つの陣営の関係にどんな変化があったかな？','対立が深まった時期と、やわらいだ時期に出来事を分けよう。');
      case 'decolonization':
        return hint('戦後のアジアやアフリカで、政治の担い手が変わったね。','国のことをだれが決めていたかを、変化の前後で比べよう。');
      case 'rapid-growth':
        return hint('戦後の日本で、生産や暮らしが大きく変わったころだね。','ものを作る量と、家庭で使われるようになった品物を結びつけよう。');
      case 'land-reform':
        return hint('田畑を持つ人と、実際に耕す人に注目しよう。','改革の前後で、二つの役割が同じ人か別の人かを比べよう。');
      case 'oil-crisis':
        return hint('燃料の値段は、工場でのもの作りにどう響くかな？','製品一個に使う燃料の量と、燃料の単価を分けて考えよう。');

      // Civics
      case 'popular-participation':
        if(/調査|回答者/.test(text))return hint('調べたい人 全体と、実際に答えた人を区別しよう。','調べた場所や時間によって、声が届きにくい人はいないかな？');
        return hint('地域の決定で、どんな人が影響を受けるかな？','自分の意見を伝える機会が、立場の違う人にもあるか考えよう。');
      case 'economic-actors':
        return hint('身近な店で買い物をする場面を思い浮かべよう。','働く人、雇う人、税を集める側に分けて考えよう。');
      case 'international-division':
        return hint('一つの製品ができるまで、何か国が関わるかな？','国ごとに、どの作業を引き受けたのか書き出そう。');
      case 'supply-demand':
        return hint('同じ値段で、売りたい量と買いたい量を比べよう。','品物が余る場合と足りない場合に分け、店の立場で考えよう。');
      case 'bank-lending':
        return hint('銀行の前後で、お金はだれの手にあるかな？','お金を預ける人と借りる人を分け、矢印で流れをかこう。');
      case 'exchange-rates':
        return hint('品物のドルでの値段と、1ドル分の円を区別しよう。','変化の前と後で、それぞれ円に直してから差を求めよう。');
      default:return '';
    }
  }
""";
}
