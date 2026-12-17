namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Each paper shares sources across questions. Links identify the actual
    // course and level for practice, including prerequisite material.
    private const string ExamPapersScript = """
  examPapers(grade){
    const paper=(title,minutes,sources,items)=>({title,minutes,sources,items});
    const source=(title,body,table)=>({title,body,table});
    const q=(unitId,stage,skill,focus,prompt,choices,why)=>({unitId,stage,skill,focus,prompt,answer:choices[0],choices,why});
    switch(grade){
      case 7:return [
        paper('科学館の見学を計画する',6,[
          source('班ごとの申込人数','生徒の入館料は全員同じで、人数に比例する。引率の先生は入館無料。',[
            ['班','生徒','先生'],['青','6人','1人'],['緑','8人','2人'],['白','10人','1人']]),
          source('案内係のメモ','青班の生徒6人分の入館料は1,800円。駅から館までは縮尺1万分の1の地図で7cm。音の展示では、弦をはじく強さを変えず、振動数を変えて音の高さを比べる。'),
          source('Meet at the museum','Meet at the front gate at ten. We can enter the hall fifteen minutes later.')
        ],[
          q('math.g7.proportion-functions',5,'direct-proportion-constant','比例定数','資料A・Bから、生徒の人数をx人、入館料をy円としたときの式は？',
            ['y＝300x','y＝1800x','y＝6x','y＝300＋x'],'青班は有料の生徒が6人。比例定数は1800÷6＝300で、1人増えると300円増える。'),
          q('social.g7.geography-foundations',3,'map-distances','縮尺と単位','資料Bの道のりは実際には何m？',
            ['700m','70m','7000m','70000m'],'7cmを1万倍すると70000cm。100cmが1mなので、700mになる。'),
          q('science.g7.light-sound-force',3,'sound-frequency','音と振動数','音の展示で1秒間の振動回数を多くすると、音の高さはどうなる？',
            ['高くなる','低くなる','必ず同じ高さ','音が出なくなる'],'1秒間に振動する回数が振動数。振動数が大きいほど高い音になる。音の大きさに関係するのは振幅だ。'),
          q('english.g7.five-domains-foundation',5,'meeting-details','集合の時刻と場所','資料Cが指定する集合は？',
            ['10時に正門','10時15分に正門','10時にホール','10時15分に駅'],'Meet at the front gate が正門に集合する指示。15分後なのはホールに入れる時刻だ。'),
          q('japanese.g7.communication-reading-writing',4,'clarify-reference','指示語の明確化','「そこに集合してから入ります」の「そこ」を、資料Cに沿って初参加者にも分かる言葉に直すと？',
            ['科学館の正門','音の展示室','駅の改札','班ごとの教室'],'指示語が何を指すかを確認する。集合場所は科学館の正門で、見学先の部屋とは違う。')
        ]),
        paper('池の生き物を記録する',6,[
          source('観察班の記録','同じ大きさの区画で見つけた水草の株数。北の5区画は、2、3、3、4、18株だった。南ではまだ調べていない。'),
          source('観察ノート','透明な容器1個と同じ値段の観察用ルーペ3個を合わせて980円で購入した。容器は230円。池では、水中でえらを使って呼吸し、ひれで泳ぐ背骨のある動物も見つけた。'),
          source('An invitation','Can you help us count plants on the south side this Saturday? Please bring a pencil.')
        ],[
          q('math.g7.plane-solid-data',5,'outlier-resistant-center','外れ値と中央値','資料Aで18株の影響を受けにくい代表値として、中央値を求めると？',
            ['3株','4株','6株','18株'],'小さい順に並べた5個の中央は3番目の3株。全体を足して5で割った6株は平均値だ。'),
          q('math.g7.linear-equations',3,'linear-two-step','一次方程式','資料Bでルーペ1個はいくら？',
            ['250円','750円','230円','480円'],'1個をx円とおけば3x＋230＝980。先に容器代を引き、残る750円を3で割る。'),
          q('science.g7.classification',1,'animal-features','脊椎動物の特徴','資料Bの動物に最もよく合う仲間は？',
            ['魚類','鳥類','哺乳類','爬虫類'],'背骨があり、えらで呼吸し、ひれで泳ぐという特徴を合わせて魚類と考える。'),
          q('english.g7.five-domains-foundation',5,'invitation-response','誘いへの返答','資料Cに対して、参加することと持ち物を伝える返事は？',
            ['Sure. I will bring a pencil.','Sorry, I cannot come.','I can only come on Sunday.','I have no time on Saturday.'],'Can you help us は手伝いの依頼。Sure で引き受け、bring a pencil で鉛筆を持っていくと伝えている。'),
          q('japanese.g7.communication-reading-writing',2,'summarize-main-point','要点をまとめる','資料AとCをまとめた報告として正確なのは？',
            ['北側を調べ、次は南側での調査を呼びかけている。','南北どちらも調査が終わった。','池のどの区画にも18株あった。','南側の水草の方が多いと判明した。'],'調査済みの北側と、協力者を募っている南側を区別する。南側の株数はまだ分からない。')
        ])
      ];
      case 8:return [
        paper('図書室の開館時間を見直す',7,[
          source('閉館前の記録','各日の最後の30分に入室した人数と、そのうち本を借りた人数。木曜から閉館を30分遅らせた。',[
            ['曜日','入室','貸出利用'],['火','20人','12人'],['水','30人','15人'],['木','40人','20人'],['金','10人','8人']]),
          source('当番の記録','木曜と金曜には読書週間の展示も行った。受付用の表示灯には6Vの電圧を加えると0.3Aの電流が流れた。'),
          source('Reader survey','I like the later closing time because I can visit the library after tennis practice.')
        ],[
          q('math.g8.probability-distribution',5,'relative-frequency-sum','相対度数','資料Aの4日間の入室者を延べ人数で数える。本を借りた人の相対度数は？',
            ['0.55','0.45','0.60','0.80'],'入室は合計100人、貸出利用は12＋15＋20＋8＝55人。55÷100＝0.55で、日別の割合の単純平均とは異なる。'),
          q('science.g8.electricity',1,'ohm-law','オームの法則','資料Bの表示灯の抵抗は？',
            ['20Ω','1.8Ω','0.05Ω','2Ω'],'抵抗は電圧を電流で割る。6÷0.3＝20Ω。電圧と電流を掛けると電力になる。'),
          q('english.g8.five-domains-development',4,'because-reason','理由を読む','資料Cの生徒が閉館の変更に賛成する理由は？',
            ['テニスの練習後に利用できる','練習が図書室でできる','開館時刻が早まる','練習時間が長くなる'],'because の後が理由。after tennis practice はテニスの練習が終わった後を指す。'),
          q('japanese.g8.communication-reading-writing',2,'alternative-cause','別の原因を考える','資料Aの木曜に入室者が多い理由を、閉館の変更だけに絞れないのはなぜ？',
            ['同時に読書週間の展示が始まった','全ての曜日で入室者が同じだった','火曜にも同じ展示があった','木曜に本を借りた人はいなかった'],'資料Bでは展示も同時に始まった。二つの変化が重なるので、展示だけが目当ての人もいた可能性がある。'),
          q('math.g7.proportion-functions',5,'direct-proportion-constant','比例による見積もり','資料Aの水曜と同じ割合で本を借りると仮定する。入室者が46人なら何人が借りる？',
            ['23人','15人','31人','38人'],'水曜の割合は15÷30＝0.5。人数が変わっても割合を同じと仮定したので46×0.5＝23人。')
        ]),
        paper('港町を歩く調査',7,[
          source('貸し自転車','料金は利用時間の一次関数。次の2件が記録されている。',[
            ['時間','料金'],['2時間','700円'],['5時間','1300円']]),
          source('気象と経路','東の港の飽和水蒸気量は1m³あたり20g、実際の水蒸気量は14g。地図の縮尺は2万5000分の1で、港から駅までの道は地図上で8cm。'),
          source('Tour update','The ship leaves at 2:40 p.m. Please reach the pier at least twenty minutes before departure. The ticket office is next to the pier.')
        ],[
          q('math.g8.linear-functions',3,'slope-from-points','変化の割合','資料Aで利用時間が1時間増えるごとに何円増える？',
            ['200円','260円','350円','600円'],'時間は3時間、料金は600円増えた。料金の増加量を時間の増加量で割ると、600÷3＝200円。'),
          q('math.g8.linear-functions',1,'read-intercept','切片の意味','資料Aの料金を時間に比例する部分と固定料金に分けると、固定料金はいくら？',
            ['300円','200円','400円','700円'],'2時間から5時間の間で1時間あたり200円増える。700円から2時間分の400円を引いた300円が切片だ。'),
          q('science.g8.weather',1,'relative-humidity','湿度','資料Bの港の湿度は？',
            ['70％','30％','14％','6％'],'実際の水蒸気量をその温度の飽和水蒸気量で割る。14÷20×100＝70％。'),
          q('social.g7.geography-foundations',3,'map-distances','地図の距離','資料Bで港から駅まで道に沿って進むと、実際の距離は？',
            ['2km','0.2km','20km','200km'],'8×25000＝200000cm。100で割ると2000m、さらに1000で割って2km。'),
          q('english.g8.five-domains-development',4,'arrival-time','到着の期限','資料Cで指定された、桟橋に着く最も遅い時刻は？',
            ['午後2時20分','午後2時40分','午後3時','午後2時'],'at least twenty minutes before は少なくとも20分前。午後2時40分から20分戻すと午後2時20分。')
        ])
      ];
      case 9:return [
        paper('地域の交通を考える',9,[
          source('試走の記録','水平な道で、静止した模型車を走らせた。出発後の時間x秒と進んだ距離y mは y＝ax² の関係にある。',[
            ['時間','1秒','2秒','3秒'],['距離','0.5m','2m','4.5m']]),
          source('市の調査','市は駅前の交通を見直す。駅の利用者だけに増便案を尋ね、100人中72人が賛成した。市議会で予算案を審議し、住民の意見も募集する。今週金曜の説明会は市役所で午前9時30分に始まる。'),
          source('A notice at the station','The bus to the town hall usually leaves at 9:15. This Friday only, it will leave ten minutes earlier. The ride takes twenty minutes.')
        ],[
          q('math.g9.quadratic-functions',3,'quadratic-coefficient','二乗に比例する関数','資料Aの比例定数aは？',
            ['0.5','1','1.5','2'],'2秒後は2m。y＝ax²に代入すると2＝4aなのでa＝0.5。時間を2乗してから割る。'),
          q('science.g9.motion-energy',1,'speed-distance-time','区間の平均の速さ','資料Aの1秒後から3秒後までの平均の速さは？',
            ['2m/s','1.5m/s','4m/s','2.25m/s'],'この区間で進んだ距離は4.5－0.5＝4m。経過した2秒で割って2m/s。出発時からの平均と区別する。'),
          q('social.g9.civics',3,'popular-participation','住民参加','資料Bで選挙権を持たない中学生も利用できる、市に考えを伝える方法は？',
            ['市の意見募集に提案を出す','市議会で議員として採決する','市長選挙で投票する','自分で予算案を可決する'],'資料Bで市は住民の意見を募集している。議決や選挙への投票を行わなくても、住民として提案を伝えられる。'),
          q('japanese.g9.communication-reading-writing',3,'confirm-sample','調査の範囲','「住民の72％が増便に賛成」と報道する前に必要な修正は？',
            ['調査に答えた駅の利用者の72％とする','住民全員が賛成とする','駅を利用しない住民の72％とする','市議会議員の72％とする'],'調査したのは駅の利用者100人。母集団を住民全体に広げず、回答者を明示する。'),
          q('english.g9.five-domains-integration',5,'updated-schedule','変更された時刻表','資料B・Cから、今週金曜にバスが予定通り市役所に着くのは説明会の開始と比べていつ？',
            ['5分前','5分後','25分前','15分後'],'ten minutes earlier なので9時05分発。乗車時間20分を足すと到着は9時25分。説明会の開始は9時30分で、5分の余裕がある。'),
          q('math.g8.linear-functions',5,'line-from-parameters','一次関数の式','別のバスの運賃は基本料金160円と、1区間ごとに加算する30円の合計。x区間の運賃y円を表す式は？',
            ['y＝30x＋160','y＝160x＋30','y＝190x','y＝30(x＋160)'],'区間数に応じて増える30円が傾き。区間数にかかわらず払う160円が切片になる。')
        ]),
        paper('学校祭の運営と環境',9,[
          source('会場案','長方形の展示台は、横が縦より2m長く、面積が15m²。展示の照明は、抵抗がそれぞれ6Ωと3Ωの二つの器具を並列につないだ模型で考える。'),
          source('貸出食器の計画','昨年は使い捨て容器を800個使用。今年は来場者数も食事数も同じ見込みで、容器の半分を洗って再利用できる食器に替える。',[
            ['案','初期費用','洗浄係'],['甲','2万円','6人'],['乙','3万円','4人'],['丙','4万円','3人']]),
          source('A message from the team','We have four volunteers for washing dishes. Our budget is thirty thousand yen. Please choose a plan that meets both limits.')
        ],[
          q('math.g9.quadratic-equations',5,'quadratic-factorization','二次方程式と解の吟味','資料Aの展示台の縦は何m？',
            ['3m','5m','7.5m','15m'],'縦をxとするとx(x＋2)＝15。(x＋5)(x－3)＝0の解のうち、長さなので正の3を選ぶ。'),
          q('science.g8.electricity',3,'parallel-circuit','並列回路','資料Aの模型全体の合成抵抗は？',
            ['2Ω','9Ω','3Ω','4.5Ω'],'並列なので合成抵抗の逆数は1/6＋1/3＝1/2。逆数を取り直すと2Ωで、どちらの器具よりも小さい。'),
          q('science.g9.astronomy-environment',5,'resource-reduction','資源利用の評価','資料Bを実行したとき、資料だけから確実に計算できる削減量は？',
            ['使い捨て容器400個','水の使用量400L','二酸化炭素400kg','全費用の半分'],'使い捨て容器は800個の半分を置き換える。洗浄用の水や排出量、費用の総額は別の情報が必要。'),
          q('english.g9.five-domains-integration',5,'proposal-from-sources','複数資料からの提案','資料BとCの両方に合う提案は？',
            ['Choose plan 乙.','Choose plan 甲.','Choose plan 丙.','None of the plans will work.'],'four volunteers は4人、thirty thousand yen は3万円。甲は人手、丙は費用が上限を超え、乙だけが残る。'),
          q('japanese.g9.communication-reading-writing',5,'compare-conditions','条件を変えて比較','資料Cから洗浄係だけが2人増え、予算は変わらない。条件を満たすうち最も安い案と根拠は？',
            ['甲。必要な6人を確保でき、費用は2万円。','乙。6人では甲を選べない。','丙。人数が増えると予算も増える。','選べる案はない。必要人数が全て6人を超える。'],'新しい上限は6人、3万円。甲と乙が条件を満たし、その中で費用が低いのは甲。'),
          q('social.g9.civics',5,'compare-policy-options','政策を比べる基準','市が地域の行事に食器を貸す制度を検討する。ごみ削減と財政負担の両方を比較するために集める資料は？',
            ['行事ごとの廃棄物の減少量と市の運営費','来場者の年齢だけ','食器の色の人気順位だけ','会場までの移動時間だけ'],'目的はごみの削減、制約は公費の負担。削減量と必要経費を同じ行事ごとにそろえると、効果と費用を比較できる。')
        ])
      ];
      case 10:return [
        paper('公演チケットと来場調査',7,[
          source('価格の試算','基準からx百円値上げしたときの予想利益は、千円単位で P(x)＝－x²＋6x＋16。0≦x≦5で考える。'),
          source('来場経路','入場者120人から回答が得られた。駅の掲示を見た人は70人、ウェブ広告を見た人は65人、どちらも見た人は30人。'),
          source('Tickets','A ticket costs 1,200 yen online and 1,500 yen at the door. Online orders close at noon on Friday. Doors open on Saturday.')
        ],[
          q('math.g10.quadratic-models',4,'closed-interval-max','二次関数の最大値','資料Aの範囲で、予想利益が最大になる値上げ額は？',
            ['300円','500円','250円','600円'],'平方完成するとP(x)＝－(x－3)²＋25。頂点のx＝3は範囲内で、単位は百円なので300円。'),
          q('math.g10.algebra-sets',4,'union-count','集合の重なり','資料Bでどちらの広告も見なかった回答者は？',
            ['15人','30人','45人','105人'],'少なくとも一方を見たのは70＋65－30＝105人。全体の120人から引く。'),
          q('technology.g10.information-basics',5,'sample-limits','データの対象範囲','資料Bから直接割合を求められるのは？',
            ['回答者のうち駅の掲示を見た人','全市民のうち来場した人','ウェブ閲覧者全体のうち来場した人','駅利用者全体のうち来場しなかった人'],'回答した120人を分母にできる。全市民や駅利用者、広告を見た全員の人数は示されていない。'),
          q('english.g10.communication-1',5,'compare-plans','購入条件の比較','資料Cで金曜午前に2枚購入する。会場で買う場合よりいくら安い？',
            ['600円','300円','2400円','3000円'],'金曜正午までオンライン購入が可能。1枚あたり1500－1200＝300円安く、2枚で600円。'),
          q('japanese.g10.modern-information-expression',3,'evidence-boundary','主張と根拠','「駅の掲示を見た70人は全員、掲示が決め手で来場した」という結論の問題は？',
            ['見たことと来場を決めた理由を混同している','広告を見た人数が記録されていない','回答者数が70人未満だった','駅の掲示を見た人は誰もいない'],'資料Bが記録したのは広告を見たかどうか。来場した理由まで述べるには別の質問が必要になる。')
        ]),
        paper('校内の電力を比較する',7,[
          source('照明の記録','使用中は全灯を点灯し、待機時の消費はない。',[
            ['教室','1灯の電力','灯数','点灯時間'],['東','15W','12','6時間'],['西','30W','8','4時間']]),
          source('記録方法','東は授業日、西は休日に測定した。別の日の記録を調べる際は、1灯が20W以上で点灯時間が5時間未満の行を抽出する。'),
          source('An offer','Replacing the lights is expensive. However, using less energy could lower future costs.')
        ],[
          q('science.g10.physics-foundations',5,'electrical-energy-forward','電力量と単位','資料Aの東教室で記録された電力量は？',
            ['1.08kWh','0.18kWh','0.09kWh','10.8kWh'],'全灯で15×12＝180W。6時間で1080Whとなり、1000で割って1.08kWh。'),
          q('technology.g10.information-basics',4,'record-filter','複数条件の抽出','資料Bの抽出条件を資料Aに使うと、残る行は？',
            ['西のみ','東のみ','東と西','どちらも残らない'],'1灯20W以上であり、かつ5時間未満となるのは30Wで4時間使った西だけ。'),
          q('integrated.g10.inquiry-process',4,'other-causes','比較条件の統一','教室による使い方の違いを調べるには、まず何を改める？',
            ['授業日同士で同じ時間帯を比べる','休日と授業日の比較だけを続ける','測定した曜日を消去する','東教室の記録だけを増やす'],'休日かどうかが点灯時間に影響する。曜日や利用時間帯をそろえると利用条件の差を小さくできる。'),
          q('english.g10.communication-1',3,'read-contrast','逆接の読み取り','資料Cで However の後に示される内容は？',
            ['将来の費用を減らせる可能性','交換が無料になるという保証','将来の費用が必ず増える理由','灯数と消費電力の記録'],'前半の高い交換費用に対し、後半は将来の利点。could はここで可能性を示している。'),
          q('math.g7.proportion-functions',5,'direct-proportion-constant','比例による換算','資料Aの西教室で全灯の点灯時間だけを6時間に延ばすと、電力量は元の何倍？',
            ['1.5倍','2倍','0.5倍','3倍'],'電力が一定なら電力量は時間に比例する。新しい6時間を元の4時間で割る。')
        ])
      ];
      case 11:return [
        paper('展示解説の効果を検証する',8,[
          source('来館者の小テスト','解説方法を自分で選んだ来館者の結果。',[
            ['方法','参加者','平均点'],['音声','30人','80点'],['冊子','70人','60点']]),
          source('自動採点の検証','別の答案100件のうち、実際の正答は60件。機械が正答と判定した50件のうち、本当に正答だったのは45件。'),
          source('A visitor suggests','The audio guide is useful, but some visitors prefer reading. We can afford to keep both options.')
        ],[
          q('integrated.g11.inquiry-evidence',3,'weighted-comparison','人数で重みを付けた平均','資料Aの参加者全体の平均点は？',
            ['66点','70点','74点','60点'],'各平均に人数を掛けて総得点を求め、(80×30＋60×70)÷100＝66点。'),
          q('japanese.g11.logical-argument-dialogue',2,'implicit-assumption','暗黙の前提','資料Aから「得点差は解説方法だけの効果」と結論づける際に、確認していない前提は？',
            ['もとの知識など、方法以外の得点に影響する条件が同程度だった','人数がどちらも0人だった','全員が両方を選んだ','小テストを行わなかった'],'方法を自分で選んだ人たちなので、もとの知識にも差があるかもしれない。平均点の差だけでは確認できない。'),
          q('technology.g11.information-design-data',4,'classification-metric','適合率','資料Bで「正答」と判定された中の正答の割合は？',
            ['90％','75％','60％','45％'],'正答と判定した50件を分母にすると45÷50＝0.9。実際の正答60件を分母にするのは再現率。'),
          q('technology.g11.information-design-data',4,'classification-metric','再現率','資料Bで実際の正答のうち、機械が正答と判定できた割合は？',
            ['75％','90％','50％','15％'],'実際の正答60件が分母。45÷60＝0.75で、見逃した15件も分母に含める。'),
          q('english.g11.communication-2',4,'discuss-tradeoff','複数の希望を満たす','資料Cの見方を最もよく反映した提案は？',
            ['Keep the audio guide and the booklet.','Remove both options.','Offer only the audio guide.','Stop providing the audio guide.'],'読む方がよい人もいる。can afford to keep both は両方を維持できるという判断だ。')
        ]),
        paper('商店街の来訪を予測する',8,[
          source('運営会議','抽選の景品は1回につき、確率0.1で500円分、確率0.3で100円分、残りは0円。基準の週の参加者は240人。その翌週から毎週、前週の参加者の半分が再び参加し、新たに80人が加わると見積もった。'),
          source('周辺の状況','昨年と今年の同じ月を比べた。',[
            ['年','商店街の来訪者','地区人口'],['昨年','4000人','2万人'],['今年','4600人','2万人']]),
          source('An email','Some shops were closed last year. We should compare stores that were open in both years before drawing conclusions.')
        ],[
          q('math.g11.sequences-inference',4,'expected-value','期待値','資料Aの抽選100回分の景品額の期待値は？',
            ['8000円','6000円','800円','30000円'],'1回分は500×0.1＋100×0.3＝80円。100回の合計の期待値は100倍の8000円。'),
          q('math.g11.sequences-inference',3,'affine-recurrence','漸化式','資料Aで240人を出発点に、見積もりを2回適用した人数は？',
            ['180人','200人','140人','160人'],'初回は240÷2＋80＝200人。2回目は200人をもとにして200÷2＋80＝180人。'),
          q('social.g11.geographic-inquiry',5,'regional-data','基準年と指数','資料Bの来訪者を昨年＝100の指数で表すと、今年はいくつ？',
            ['115','15','87','160'],'今年を昨年で割り、100を掛ける。4600÷4000×100＝115。15は増えた割合を百分率で示した値。'),
          q('english.g11.communication-2',2,'paraphrase-action','提案の言い換え','資料Cで比較対象にするよう提案している店は？',
            ['昨年も今年も営業していた店','今年新しく開いた店だけ','昨年だけ営業していた店','2年間休業していた店'],'open in both years は両年に営業していたという意味。営業状況の違いを減らそうとしている。'),
          q('integrated.g11.inquiry-evidence',4,'limit-conclusion','結論の限界','資料B・Cを踏まえ、今年の来訪者が増えた原因について最も慎重な結論は？',
            ['人数は増えたが、営業状況の違いもあり原因は特定できない','全員が抽選のために訪れた','人口増加が唯一の原因だ','昨年より必ず全店舗の売上が増えた'],'地区人口は同じでも、営業していた店が異なる。来訪者の動機や各店の売上は示されていない。')
        ])
      ];
      case 12:return [
        paper('公共交通の改善案を評価する',10,[
          source('通学バスの実証期間','利用者の待ち時間を停留所別に集計した。変更前と後で利用者の構成が異なる。',[
            ['地点','変更前','変更後'],['駅前','80人・平均6分','20人・平均5分'],['病院前','20人・平均12分','80人・平均10分']]),
          source('運行会社の報告','「どちらの停留所でも平均が短くなった。したがって利用者全体でも短くなった」。追加運行は1台につき1回24人まで。車両を増やす以外の条件は変えない。'),
          source('Project memo','We can add up to three buses. Each costs 80 dollars per trip. Our budget is 30,000 yen per trip. We want seats for 65 additional passengers. Use 130 yen per dollar.')
        ],[
          q('integrated.g11.inquiry-evidence',3,'weighted-comparison','重み付けと集団構成','資料Aで、両地点の利用者を合わせた待ち時間の平均はどのように変化した？',
            ['7.2分から9分に増えた','9分から7.5分に減った','7.2分から7.5分に増えた','9分から9分で変わらない'],'変更前は(80×6＋20×12)÷100、変更後は(20×5＋80×10)÷100。待ち時間の長い病院前の人数が増えている。'),
          q('japanese.g12.expression-criticism-proposal',3,'critical-criteria','判断基準の検討','資料Bの結論を検証する際、特に確かめる必要がある点は？',
            ['各地点が全利用者に占める割合の変化','停留所の名前の長さ','車両の色の種類','集計表の列の並べ方だけ'],'地点ごとの平均を全体に広げるには、各地点の人数で重み付けする。資料Aではその割合が逆転した。'),
          q('technology.g12.information-applications',3,'resource-limit','容量と台数','資料B・Cから、追加の乗客を1回で全員運ぶための最小台数は？',
            ['3台','2台','4台','5台'],'2台では48人まで、3台なら72人。65人を下回らない最小の整数を選ぶ。'),
          q('social.g12.political-economy',5,'global-economy','為替換算','資料Cの条件で3台を1回追加運行すると、予算との差は？',
            ['1200円不足','1200円余る','9600円不足','400円不足'],'3台で80×3＝240ドル。1ドル130円なので31200円となり、30000円より1200円多い。'),
          q('english.g12.communication-3',5,'synthesize-sources','複数の資料を統合','資料B・Cで人数、台数、予算をすべて考えた場合、現状を正しく伝える英文は？',
            ['Three buses have enough seats but cost too much.','Two buses can carry everyone.','Three buses are within the budget.','We need more than three buses for the seats alone.'],'1台24人なので3台で座席は足りる。費用は予算を超えるため、座席と費用で結論が分かれる。'),
          q('integrated.g12.inquiry-practice',4,'proposal-constraints','制約が変わる場合','資料Cで予算と人数を変えず、為替だけが変わる。3台分がちょうど予算に収まるのは1ドル何円？',
            ['125円','120円','128円','135円'],'支払うのは240ドルで一定。3万円を240で割って125円。120円でも収まるが予算と同額にはならない。')
        ]),
        paper('太陽光発電と地域の調査',10,[
          source('正午の測定','各地点で地表に届いた光と反射した光を測った。単位はどちらもW/m²。センサーの検証用に、別に発電量の予測値と実測値も記録した。',[
            ['地点','入射','反射','予測','実測'],['校庭','800','160','22kWh','20kWh'],['屋上','600','180','14kWh','18kWh'],['広場','500','100','16kWh','16kWh']]),
          source('パネルの試算','パネルの横幅をx m、1日の発電量をE(x) kWhとする。設置可能な0≦x≦3の範囲で E(x)＝－x²＋8x＋4 と近似できる。年間の効果を知るため、天気のよい夏の3日間だけ追加測定した。'),
          source('An editor’s note','The report claims the panels will save energy all year. Check data from other seasons and include cloudy days before publishing that claim.')
        ],[
          q('science.g12.earth-climate-space',1,'surface-albedo-compare','反射率の比較','資料Aで、入射した光のうち反射した割合が最も高いのは？',
            ['屋上','校庭','広場','3地点で同じ'],'反射量を入射量で割る。校庭は20％、屋上は30％、広場は20％。入射量が最大の場所を選ぶのではない。'),
          q('technology.g12.information-applications',4,'forecast-errors','平均絶対誤差','資料Aの3地点の発電量について、予測と実測の差の絶対値の平均は？',
            ['2kWh','6kWh','4kWh','0kWh'],'差の絶対値は順に2、4、0。合計6を3地点で割る。正負の誤差をそのまま足すと打ち消し合う。'),
          q('math.g10.quadratic-models',4,'closed-interval-max','定義域と最大値','資料Bの範囲内でモデルが予想する最大の発電量は？',
            ['19kWh','20kWh','16kWh','4kWh'],'E(x)＝－(x－4)²＋20。頂点は範囲外なので、4に最も近い右端のx＝3を代入すると19となる。'),
          q('english.g12.communication-3',4,'weigh-evidence','主張を支える証拠','資料Cで編集者が追加を求めている資料は？',
            ['他の季節と曇天時も含めた記録','夏の晴れた日だけの記録','設置業者の広告','年平均の予測値だけ'],'other seasons と include cloudy days の二つを確認する。年間の主張を支えるには観測条件を広げる必要がある。'),
          q('japanese.g12.expression-criticism-proposal',2,'accurate-attribution','出典と発言の区別','資料B・Cを、測定側と編集者の役割を区別して要約するなら？',
            ['測定側は夏の晴天時に調べ、編集者は条件を広げるよう求めた。','編集者が冬の観測を終え、測定側が公表を拒んだ。','測定側は全季節を調べ、編集者も結果を承認した。','編集者が夏の3日間で十分だと結論づけた。'],'資料Bには実施した測定、資料Cには今後への要求が書かれている。提案を実施済みの事実として扱わない。'),
          q('integrated.g12.inquiry-practice',2,'reproducible-study','再現できる調査設計','資料A〜Cを踏まえ、年間の変動を比較できる調査方法は？',
            ['測定位置と手順を固定し、各季節で天候と発電量を記録する','最もよく発電した日だけ残す','天候によって発電量の単位を変えて集計する','季節ごとに違う場所を選び、設置条件は記録しない'],'位置や手順が変わると、その影響まで季節の差に混ざる。測定条件をそろえ、天候ごとの結果を比較する。')
        ])
      ];
      default:return [];
    }
  }
""";
}
