namespace KidsTraining.App.Domain.Learning;

internal static partial class CurriculumPolicy
{
    // Keep each new context in the original stage and skill so a retry can
    // ask the learner to apply the same reasoning in a different setting.
    private static IEnumerable<(string UnitId, CurriculumQuestion Question)> HighApplications()
    {
        // 高校1年

        yield return ("math.g10.algebra-sets", Q(4, "文化祭で映像を見た人が46人、展示を見た人が39人、両方を見た人が17人いた。少なくとも一方を見たのは何人？",
            "68", ["85", "102", "51"],
            "46人と39人を足すと、両方を見た17人を2回数える。重複を1回引いて46＋39－17＝68人。", skill: "union-count"));
        yield return ("math.g10.algebra-sets", Q(4, "欠席連絡を受けた児童は計36人。電話での連絡が23人、アプリでの連絡が19人で、連絡手段はこの二つだけだった。両方で連絡があったのは何人？",
            "6", ["13", "17", "4"],
            "電話とアプリの人数の合計は42人。実人数36人より多い6人分が、両方に数えた人数に当たる。", skill: "union-count"));
        yield return ("math.g10.algebra-sets", Q(4, "60枚の写真を分類した。海が写るのは28枚、人が写るのは25枚、海も人も写るのは9枚。海も人も写らない写真は何枚？",
            "16", ["7", "9", "44"],
            "海か人の少なくとも一方が写るのは28＋25－9＝44枚。全体の60枚から引いて16枚。", "海と人を二つの円で表し、円の外にも枚数を書き込もう。", skill: "union-count"));

        yield return ("math.g10.quadratic-models", Q(4, "噴水の高さをh(x) m、水平距離をx mとすると、h(x)＝－(x－3)²＋9 と近似できる。0≦x≦2の区間だけを見ると、最大の高さは何m？",
            "8", ["9", "5", "0"],
            "頂点のx＝3は区間の外。0から2までは頂点に近づくほど高くなるので、h(2)＝－1＋9＝8。", skill: "closed-interval-max"));
        yield return ("math.g10.quadratic-models", Q(4, "正午からx時間後の保管庫の温度をT(x)℃とする。T(x)＝(x－2)²＋4 のとき、正午から午後5時までの最高温度は何℃？",
            "13", ["4", "8", "29"],
            "下に凸で、頂点では最小になる。両端のT(0)＝8とT(5)＝13を比べ、午後5時の13℃が最高。", skill: "closed-interval-max"));
        yield return ("math.g10.quadratic-models", Q(4, "冊子の価格を基準からx百円上げるとき、予想利益をP(x)千円とする。P(x)＝－2x²＋12x＋21 で0≦x≦4のとき、利益は最大で何千円？",
            "39", ["21", "37", "33"],
            "平方完成するとP(x)＝－2(x－3)²＋39。頂点のx＝3は範囲に入るので、予想利益の最大値は39千円。", skill: "closed-interval-max"));

        yield return ("science.g10.physics-foundations", Q(5, "映写機は上映中に120W、待機中に5Wを消費する。上映10分と待機20分を合わせた電力量は？",
            "78000J", ["72000J", "1300J", "90000J"],
            "1Wは1秒あたり1J。上映中は120×600＝72000J、待機中は5×1200＝6000J。合わせて78000J。", skill: "electrical-energy-forward"));
        yield return ("science.g10.physics-foundations", Q(5, "温室に15Wの照明が4灯ある。全灯を毎日3時間ずつ5日間つけたとき、照明が消費する電力量は？",
            "0.90kWh", ["0.18kWh", "0.225kWh", "9.0kWh"],
            "4灯の合計は60W＝0.060kW。点灯時間は3×5＝15時間なので、0.060×15＝0.90kWh。", skill: "electrical-energy-forward"));
        yield return ("science.g10.physics-foundations", Q(5, "同じ明るさの照明を、40Wのものから12Wのものに替えた。1日5時間、30日間使うと節約できる電力量は？",
            "4.2kWh", ["1.8kWh", "6.0kWh", "7.8kWh"],
            "消費電力の差は28W＝0.028kW。使う時間は150時間だから、差は0.028×150＝4.2kWh。", skill: "electrical-energy-forward"));

        yield return ("science.g10.biology-foundations", Q(5, "草地1m²で1年間に光合成で作られた有機物は乾燥質量で1400g。植物の呼吸で480gが消費され、動物が160gを食べた。この草地の年あたりの純生産量は？",
            "920g", ["760g", "1240g", "1080g"],
            "純生産量は総生産量から植物自身の呼吸量だけを引く。1400－480＝920gで、動物が食べた分も純生産量に含む。", skill: "gross-production-forward"));
        yield return ("science.g10.biology-foundations", Q(5, "同面積の池AとBで、1日あたりの藻類の総生産量と呼吸量を比べた。Aは順に90g、55g。Bは75g、30g。純生産量が多い池とその差は？",
            "Bが10g多い", ["Aが15g多い", "Bが25g多い", "Aが10g多い"],
            "Aの純生産量は90－55＝35g、Bは75－30＝45g。総生産量が少ないBの方が純生産量は10g多い。", skill: "gross-production-forward"));
        yield return ("science.g10.biology-foundations", Q(5, "森林の年間総生産量をエネルギーで表すと1m²あたり32000kJだった。植物がその35％を呼吸で消費したとき、1m²あたりの年間純生産量は？",
            "20800kJ", ["11200kJ", "28800kJ", "32000kJ"],
            "純生産量に当たる割合は100－35＝65％。32000×0.65＝20800kJとなる。", skill: "gross-production-forward"));

        yield return ("social.g10.geography-foundations", Q(5, "駅前の空き店舗が、通りによってどの程度偏っているか調べたい。通りごとの店舗数には大きな差がある。比較に適した地図は？",
            "各通りの全店舗に占める空き店舗の割合を示す地図", ["各通りにある空き店舗の総数を示す地図", "地区全体の空き店舗の割合を示す地図", "各通りで営業中の店の売上の順位を示す地図"],
            "店舗数の多い通りは、空き店舗の数も多くなりやすい。全店舗に対する割合にそろえれば規模の差を調整できる。", skill: "local-inquiry"));
        yield return ("social.g10.geography-foundations", Q(5, "丘の上の集落から診療所まで、徒歩で実際に通れる経路と所要時間を調べたい。直線距離の地図に何を加えるとよい？",
            "歩道と階段の位置、経路を歩いた時間の記録", ["診療所から半径500mごとの同心円", "集落の平均所得と、地区ごとの人口の記録", "診療所の建物の高さと、診察の時間の記録"],
            "直線距離では坂や行き止まりを捉えられない。通行できる道をたどり、経路ごとの時間を記録すると実態が分かる。", skill: "local-inquiry"));
        yield return ("social.g10.geography-foundations", Q(5, "川沿いの畑が住宅地に変わった時期を、過去30年間の資料から絞り込みたい。最も役立つ調べ方は？",
            "複数年の空中写真で同じ区画の用途を比べる", ["現在の空中写真で住宅の数を数える", "市全体の30年間の人口増加率を調べる", "川の上流と下流の今の水量を比べる"],
            "同じ区画で畑が最後に確認できた年と、住宅が最初に見えた年を調べれば、変化した期間を絞り込める。", skill: "local-inquiry"));

        yield return ("technology.g10.information-basics", Q(3, "図書室の貸出上限は5冊。返却処理の後で「貸出中の冊数＋希望冊数」が5以下なら全冊貸す。4冊借りていた人が1冊返し、2冊を希望した。判定は？",
            "2冊とも貸せる", ["1冊だけ貸せる", "5冊ちょうどなので貸せない", "返却前の冊数で判定して貸せない"],
            "返却後は3冊。希望の2冊を足すと5冊で、「5以下」は5を含むので全冊貸せる。", skill: "branch-boundary"));
        yield return ("technology.g10.information-basics", Q(3, "植物園の入園料は、年齢が6歳未満なら無料、そうでなく18歳未満なら300円、それ以外は500円。18歳の来園者に表示される金額は？",
            "500円", ["無料", "300円", "800円"],
            "18歳は6歳未満にも18歳未満にも入らない。最後の「それ以外」の料金が選ばれる。", skill: "branch-boundary"));
        yield return ("technology.g10.information-basics", Q(3, "会議室の表示は、点検中ならまず「停止」として判定を終える。点検中でないときだけ、予約数が定員未満なら「空き」、ほかは「満員」とする。点検中で予約数と定員がともに12なら？",
            "停止", ["空き", "満員", "停止と満員の両方"],
            "最初の条件に当てはまった時点で判定が終わる。定員との比較には進まない。", skill: "branch-boundary"));

        yield return ("technology.g10.information-basics", Q(4, "展示会の申込記録は、甲が午前・入金済、乙が午後・入金済、丙が午前・未入金。「午前かつ未入金」で抽出されるのは？",
            "丙のみ", ["甲のみ", "甲と丙", "乙と丙"],
            "午前の候補は甲と丙。その中で未入金なのは丙だけなので、二つの条件をともに満たす。", skill: "record-filter"));
        yield return ("technology.g10.information-basics", Q(4, "備品表で「使用年数が5年以上、または故障あり」を点検対象とする。Aは5年・故障なし、Bは2年・故障あり、Cは4年・故障なし。対象は？",
            "AとB", ["Aだけ", "Bだけ", "AとBとC"],
            "「または」は片方だけでも満たせばよい。Aは年数、Bは故障の条件を満たす。Cはどちらにも当たらない。", skill: "record-filter"));
        yield return ("technology.g10.information-basics", Q(4, "放送用の曲を、長さが3分以上4分未満のものに絞り、短い順に並べる。春は4分、夏は3分20秒、秋は3分、冬は2分50秒。表示順は？",
            "秋、夏", ["冬、秋、夏", "秋、夏、春", "夏、秋"],
            "3分は含み、4分は含まない。残る秋と夏を秒に直すと180秒と200秒なので、秋が先になる。", skill: "record-filter"));

        yield return ("japanese.g10.modern-information-expression", Q(4, "案内の「雨天時は別会場に移動」を、初めて来る保護者向けに直す。雨の場合は正門から右手の体育館に直接集合する。どの表現が正確？",
            "雨の場合は正門を入って右手の体育館へ直接お越しください。", ["雨の場合は校庭に集合し、そろってから体育館へ移動します。", "雨の場合は、いつもの別会場へ直接お越しください。", "雨の場合は実施場所が変わることがありますので、ご注意ください。"],
            "初めて来る人には、目印と進む方向が必要になる。「直接」で、校庭などに立ち寄る必要もないと分かる。", skill: "audience-revision"));
        yield return ("japanese.g10.modern-information-expression", Q(4, "給食の案内に「残食の削減にご協力を」とある。低学年向けに、食べ始める前に量を相談できることを伝える文は？",
            "食べきれないときは、食べる前に先生に量を相談してね。", ["食べ始めたら、残さずに最後までがんばって食べようね。", "残食の削減のため、量の調整にご協力ください。", "食べ終わって残ったら、先生に残した量を教えてね。"],
            "「食べる前に」「先生に」「量を相談」と、いつ、誰に、何を伝えるかを具体的にすると行動に移しやすい。", skill: "audience-revision"));
        yield return ("japanese.g10.modern-information-expression", Q(4, "図書室の入口に「返却は当面、臨時運用」と掲示した。6月中だけ返却場所が職員室前の箱に変わる。利用者が迷わない書き直しは？",
            "6月1日から30日まで、本は職員室前の箱に返してください。", ["6月中は、図書室の入口にある箱に本を返してください。", "当面の間、本の返却場所が変わりますのでご注意ください。", "6月1日からは、今後ずっと職員室で本を返してください。"],
            "「当面」では期間が、「臨時運用」では返す場所が分からない。日付と具体的な場所を両方示すとよい。", skill: "audience-revision"));

        yield return ("english.g10.communication-1", Q(5, "The rooftop tour ends at noon. The garden tour ends at eleven. Both start at ten. You must leave by eleven thirty.　最後まで参加できるのは？",
            "Only the garden tour.", ["Only the rooftop tour.", "Both tours.", "Neither tour."],
            "by eleven thirty は11時半までに、という期限。庭園の見学は11時に終わるが、屋上見学が終わる正午には出発時刻を過ぎている。", skill: "compare-plans"));
        yield return ("english.g10.communication-1", Q(5, "Room A seats eight and has a screen. Room B seats twelve but has no screen. Room C seats ten and has a screen.　10人全員が座れて、スクリーンを使えるのは？",
            "Room C.", ["Room A.", "Room B.", "Rooms A and B."],
            "seats は座れる人数を示す。Aは席が足りず、Bにはスクリーンがない。二つの条件を満たすのはC。", skill: "compare-plans"));
        yield return ("english.g10.communication-1", Q(5, "A single ride costs three dollars. A day pass costs eight dollars and covers all rides today.　今日3回乗るとき、一番安い買い方と節約額は？",
            "A day pass saves one dollar.", ["Single tickets save one dollar.", "A day pass saves five dollars.", "Both options cost the same."],
            "1回券3枚なら3×3＝9ドル。全ての乗車を含む1日券は8ドルなので、差は1ドル。", skill: "compare-plans"));

        yield return ("integrated.g10.inquiry-process", Q(4, "中庭にベンチを置いた翌週、昼休みの利用者が増えた。前週は雨続きで、翌週は晴天だった。ベンチの影響を確かめるため、まず何をそろえて比べる？",
            "設置前後の晴れた日の昼休み", ["設置前の雨の日と設置後の晴れた日", "設置後の午前と午後だけ", "異なる学校の在籍人数だけ"],
            "晴れた日は屋外に出る人が増える可能性がある。天気と時間帯をそろえると、天気の影響を小さくできる。", skill: "other-causes"));
        yield return ("integrated.g10.inquiry-process", Q(4, "動画教材を自分で選んで使った生徒の試験平均点が、使わなかった生徒より高かった。利用前からの学力差を調べるために必要な記録は？",
            "両グループの利用前の共通テスト得点", ["動画を使った生徒の利用後の感想", "両グループの今回の試験の受験者数", "動画を使った生徒が再生した回数と時間"],
            "もともと得点の高い人が動画を選んだ可能性がある。利用前の得点をグループ別に比べれば、その差を調べられる。", skill: "other-causes"));
        yield return ("integrated.g10.inquiry-process", Q(4, "売店がパンの包装を変えた月に、販売数が増えた。同じ日に値下げもした。包装だけの影響と決められない理由は？",
            "価格が下がったために買う人が増えた可能性がある", ["販売数は価格では変わらず、包装で決まるから", "値下げをすると販売数は減りやすいから", "包装を変えた月は販売数を正しく数えられないから"],
            "包装と価格が同時に変わったので、販売数だけでは二つの効果を分けられない。同じ価格で包装を比べる方法が考えられる。", skill: "other-causes"));

        // 高校2年

        yield return ("math.g11.sequences-inference", Q(4, "登校時、信号待ちがない確率は0.5、2分待つ確率は0.3、5分待つ確率は0.2。信号待ちの時間の期待値は何分？",
            "1.6", ["1", "2.8", "3.5"],
            "待ち時間にそれぞれの確率を掛けて足す。0×0.5＋2×0.3＋5×0.2＝1.6分。", skill: "expected-value"));
        yield return ("math.g11.sequences-inference", Q(4, "文化祭で1回100円のゲームを行う。参加者は確率1/5で300円分、残りは50円分の景品を受け取る。参加者の受け取る額から参加費を引いた値の期待値は何円？",
            "0", ["100", "60", "－50"],
            "景品の期待額は300×1/5＋50×4/5＝100円。参加費は毎回100円なので、差の期待値は0円。", skill: "expected-value"));
        yield return ("math.g11.sequences-inference", Q(4, "荷物1個が通常便なら翌日届く確率は0.7で、残りは3日後に届く。速達便なら必ず翌日届く。速達便に替えると、到着までの日数の期待値は何日短くなる？",
            "0.6", ["0.3", "1.6", "2"],
            "通常便の期待日数は1×0.7＋3×0.3＝1.6日。速達便は1日なので、差は0.6日。", skill: "expected-value"));

        yield return ("math.g11.sequences-inference", Q(3, "水槽には最初80Lの水がある。毎日、朝に半分を抜き、夕方に10Lを足す。ほかに出入りがないとき、2日目の夕方に足し終えた水量は何L？",
            "35", ["30", "40", "50"],
            "1日目の夕方は80÷2＋10＝50L。2日目も残った量をもとにして、50÷2＋10＝35L。", skill: "affine-recurrence"));
        yield return ("math.g11.sequences-inference", Q(3, "樹形図の先端は初め4個。各段階で全ての先端から新しい先端が3個ずつでき、その後、新しい先端のうち全体で2個を除く。3段階後の先端は何個？",
            "82", ["28", "54", "102"],
            "先端がa個なら次は3a－2個。4→10→28→82と、各段階で2個を除く。", skill: "affine-recurrence"));
        yield return ("math.g11.sequences-inference", Q(3, "図書室に未整理の本が50冊ある。毎朝25冊届き、その日の終わりまでに未整理の本の全体の20％を整理する。2日目の終了時点で未整理なのは何冊？",
            "68", ["60", "64", "72"],
            "先に25冊を足し、その80％が残る。1日目は(50＋25)×0.8＝60冊、2日目は(60＋25)×0.8＝68冊。", skill: "affine-recurrence"));

        yield return ("science.g11.physics-motion-waves", Q(3, "氷上で東向きに3m/sで滑る質量40kgの人が、静止している質量20kgのそりに乗った。水平の外力を無視すると、一体になった直後の速度は？",
            "東向きに2m/s", ["東向きに3m/s", "東向きに6m/s", "西向きに2m/s"],
            "東を正にとる。乗る前の運動量は40×3＝120kg・m/s。全質量60kgで割ると、東向きに2m/s。", skill: "collision-momentum-forward"));
        yield return ("science.g11.physics-motion-waves", Q(3, "東へ2m/sの貨車Aは3t、西へ1m/sの貨車Bは2t。一直線上で衝突して連結した。衝突中に外から受ける力積を無視すると、連結直後の速度は？",
            "東向きに0.8m/s", ["東向きに1.6m/s", "西向きに0.8m/s", "東向きに1m/s"],
            "東を正とすると西向きの速度は負。連結後は(3×2－2×1)÷(3＋2)＝0.8m/sで、正だから東向き。", skill: "collision-momentum-forward"));
        yield return ("science.g11.physics-motion-waves", Q(3, "水平に4m/sで走る質量2kgの模型車に、真上から質量0.5kgの砂が一度に落ちて全部残った。砂の初めの水平速度は0で、外からの水平の力積を無視する。直後の速さは？",
            "3.2m/s", ["4.0m/s", "5.0m/s", "1.6m/s"],
            "水平方向だけの運動量を比べる。落ちる前は2×4＝8kg・m/s。砂を含む質量2.5kgで割って3.2m/s。", skill: "collision-momentum-forward"));

        yield return ("science.g11.chemistry-dynamics", Q(4, "反応開始10秒後の物質Aの濃度は0.62mol/L、40秒後は0.50mol/Lだった。この区間におけるAの平均の減少速度は？",
            "0.004mol/(L・s)", ["0.003mol/(L・s)", "0.012mol/(L・s)", "0.12mol/(L・s)"],
            "濃度の減少は0.62－0.50＝0.12mol/L。経過時間は40－10＝30秒なので、0.12÷30＝0.004mol/(L・s)。", skill: "reaction-rate-forward"));
        yield return ("science.g11.chemistry-dynamics", Q(4, "一定体積の溶液で、反応物の濃度が2分間に1.20mol/Lから0.48mol/Lに下がった。秒を単位にした平均の減少速度は？",
            "0.006mol/(L・s)", ["0.36mol/(L・s)", "0.010mol/(L・s)", "0.004mol/(L・s)"],
            "濃度の差は0.72mol/L、2分は120秒。1秒あたりに直すと0.72÷120＝0.006mol/(L・s)。", skill: "reaction-rate-forward"));
        yield return ("science.g11.chemistry-dynamics", Q(4, "反応物の濃度は開始時が0.90mol/L、10秒後が0.78mol/L、30秒後が0.66mol/Lだった。最初の10秒間の平均の減少速度は、その後の20秒間の何倍？",
            "2倍", ["0.5倍", "1倍", "3倍"],
            "どちらも濃度は0.12mol/L減った。時間で割ると前半は0.012、後半は0.006mol/(L・s)で、前半は後半の2倍。", skill: "reaction-rate-forward"));

        yield return ("social.g11.geographic-inquiry", Q(5, "甲市の人口は20万人で公園面積は120万m²、乙市は8万人で64万m²。住民1人あたりの公園面積が広い市と、その差は？",
            "乙市が2m²広い", ["甲市が2m²広い", "甲市が56万m²広い", "乙市が8m²広い"],
            "人口で割ると甲市は6m²、乙市は8m²。全体の面積が小さい乙市の方が、1人あたりでは2m²広い。", skill: "regional-data"));
        yield return ("social.g11.geographic-inquiry", Q(5, "ある港の貨物量は基準年に200万t、翌年に250万t、その翌年に220万tだった。基準年を100とした最後の年の指数は？",
            "110", ["88", "120", "125"],
            "基準は直前の年ではなく200万tの年。220÷200×100＝110となり、基準年より10％多い。", skill: "regional-data"));
        yield return ("social.g11.geographic-inquiry", Q(5, "果樹の収穫量が全国の12％、栽培面積が全国の8％を占める地域がある。この地域の単位面積あたりの収穫量は全国平均の何倍？",
            "1.5倍", ["0.67倍", "4倍", "0.96倍"],
            "単位面積あたりの収穫量は収穫量を面積で割った値。全国平均に対する比は0.12÷0.08＝1.5。", skill: "regional-data"));

        yield return ("technology.g11.information-design-data", Q(5, "レンタル品の利用期間は整数で3日以上14日以下。下限と上限それぞれの直前、ちょうど、直後を全て試す組は？",
            "2、3、4、13、14、15日", ["1、2、3、14、15、16日", "3、4、5、12、13、14日", "2、3、7、10、14、15日"],
            "下限3日では2、3、4日、上限14日では13、14、15日。範囲の内側と外側の両方を試す。", skill: "boundary-tests"));
        yield return ("technology.g11.information-design-data", Q(5, "送信可能なのは容量が500KB未満のファイルだけ。誤って「500KB以下」としたプログラムと正しいものの違いが出る入力は？",
            "500KB", ["499KB", "501KB", "1000KB"],
            "500KB未満なら境界値の500KBは送れない。500KB以下なら送れるため、ここでだけ判定が変わる。", skill: "boundary-tests"));
        yield return ("technology.g11.information-design-data", Q(5, "駐車料金は60分まで無料、超過分は30分ごとに100円で、端数は切り上げる。90分と91分の試験で期待する表示は順にどれ？",
            "100円、200円", ["0円、100円", "100円、100円", "200円、200円"],
            "超過時間は30分と31分。30分ちょうどは1区分、31分は端数を切り上げて2区分になる。", skill: "boundary-tests"));

        yield return ("technology.g11.information-design-data", Q(4, "迷惑メール判定で、迷惑と表示した50通のうち5通は通常のメールだった。迷惑メールの適合率は？",
            "90％", ["10％", "45％", "95％"],
            "適合率の分母は迷惑と判定した50通。正しく判定できたのは50－5＝45通で、45÷50＝0.9。", skill: "classification-metric"));
        yield return ("technology.g11.information-design-data", Q(4, "欠陥のある部品が実際に60個あり、検査装置はそのうち18個を見逃した。欠陥部品の再現率は？",
            "70％", ["30％", "42％", "60％"],
            "再現率は実際の欠陥部品のうち検出できた割合。検出数42個を実際の60個で割ると70％。", skill: "classification-metric"));
        yield return ("technology.g11.information-design-data", Q(4, "音声分類の試験で200件中、音楽を会話と誤ったものが8件、会話を音楽と誤ったものが16件だった。ほかに誤りはない。全体の正解率は？",
            "88％", ["12％", "92％", "96％"],
            "誤分類は両方向を合計して24件。正解数は200－24＝176件なので、176÷200＝0.88。", skill: "classification-metric"));

        yield return ("japanese.g11.logical-argument-dialogue", Q(2, "「全校生徒に連絡メールを送った。だから全員が集合時刻を知っている。」この推論で、送信と理解の間をつなぐ前提は？",
            "全員が該当箇所を読み、時刻を正しく理解した", ["送信者が集合時刻を決めた", "メールの件名が短かった", "去年も同じ方法で連絡した"],
            "送ったことと内容が伝わったことは別の段階。全員が読んで理解したと仮定して、初めて結論につながる。", skill: "implicit-assumption"));
        yield return ("japanese.g11.logical-argument-dialogue", Q(2, "「駅前の店は来客数が2倍になった。だから売上も2倍になった。」売上を来客数と来客1人あたりの平均購入額の積とすると、省かれた前提は？",
            "来客1人あたりの平均購入額が変わらない", ["客の年齢層が前と変わらない", "売っている商品の種類が2倍になる", "店の営業時間が前より長くなる"],
            "来客数だけが2倍でも平均購入額が下がれば、売上は2倍にならない。もう一方の要素が一定という前提が必要。", skill: "implicit-assumption"));
        yield return ("japanese.g11.logical-argument-dialogue", Q(2, "「部員全員が午前か午後のどちらかに参加できる。だから全員で一緒に練習できる。」午前と午後のどちらか1回だけ練習するとき、不足する前提は？",
            "全員に共通して参加できる時間帯がある", ["練習は必ず屋外で行う", "各自が別々の時間帯を希望する", "部員の半数以上が午前に参加できる"],
            "一人ずつ都合のよい時間があっても、全員の時間が重なるとは限らない。全員に共通の枠が必要になる。", skill: "implicit-assumption"));

        yield return ("english.g11.communication-2", Q(4, "A: We must keep the hall quiet. B: Visitors still need to hear the guide.　両方の希望を満たす提案は？",
            "Let visitors listen through headphones.", ["Ask the guide to speak much louder.", "Cancel the guided tours for visitors.", "Put larger loudspeakers in the hall."],
            "会場の静けさと音声の案内を両立させるには、聞きたい人だけがヘッドホンを使える方法が合う。", skill: "discuss-tradeoff"));
        yield return ("english.g11.communication-2", Q(4, "A: We need feedback from every class. B: We have only ten minutes at the meeting.　全クラスの意見を集め、会議を短く保つ案は？",
            "Collect comments beforehand and share a brief summary.", ["Ask each class to speak for twenty minutes.", "Invite comments from just one class at the meeting.", "Skip the feedback and end the meeting early."],
            "beforehand は「前もって」。先に全クラスから意見を集め、会議では要点だけを伝えれば時間を節約できる。", skill: "discuss-tradeoff"));
        yield return ("english.g11.communication-2", Q(4, "A: Some members have no internet at home. B: We want to stop printing a copy for everyone.　紙の節約と情報の共有を両立する案は？",
            "Post the news online and print copies for those who need them.", ["Send the news by email and stop printing any copies.", "Print two copies for each member and close the website.", "Share the news only with members who have internet."],
            "for those who need them は「必要とする人に」。紙の配布を必要な人に絞れば、情報を届けながら印刷を減らせる。", skill: "discuss-tradeoff"));

        yield return ("integrated.g11.inquiry-evidence", Q(4, "文化祭の来場者に任意のアンケートを行い、回答者100人のうち82人が満足と答えた。結果として言えるのは？",
            "回答者の82％が満足と答えた", ["来場者の82％が満足と答えた", "来場者の18％が不満と答えた", "翌年の来場者も82％が満足する"],
            "82％の分母は回答した100人。回答しなかった人や翌年の来場者の意見までは、この結果から分からない。", skill: "limit-conclusion"));
        yield return ("integrated.g11.inquiry-evidence", Q(4, "ある教室で1日だけ、窓側の席の方が廊下側より午後の照度が高かった。報告書にそのまま書ける結論は？",
            "測定した日の午後は、この教室の窓側が明るかった", ["窓側の席は、季節が変わっても廊下側より明るい", "この教室の窓側は、午前中も廊下側より明るい", "窓側の席の生徒は、廊下側の生徒より成績が高い"],
            "記録は一つの教室の限られた時間のもの。対象の場所と日時を添えれば観察の範囲を正確に示せる。", skill: "limit-conclusion"));
        yield return ("integrated.g11.inquiry-evidence", Q(4, "自習会を始めた月に平均点が上がったが、前月とは試験問題も受験者も異なる。自習会の効果について適切な判断は？",
            "平均点は上がったが、自習会の効果の大きさは特定できない", ["平均点が上がった分は、自習会の効果だと判断できる", "受験者が異なるので、自習会に効果はなかったと判断できる", "平均点が上がったので、参加者の得点はそれぞれ上がった"],
            "問題の難しさや受験者の違いでも平均点は変わる。効果を見積もるには、条件をそろえた比較が必要。", skill: "limit-conclusion"));

        // 高校3年

        yield return ("math.g12.vectors-complex-curves", Q(2, "床面上で荷物に一定の力F＝(4,2) Nを加え、荷物がd＝(5,－2) mだけ移動した。この力のした仕事を内積F・dで求めると何J？",
            "16", ["24", "20", "－4"],
            "対応する成分を掛けて足す。横方向は4×5＝20、縦方向は2×(－2)＝－4なので、仕事は16J。", skill: "vector-dot"));
        yield return ("math.g12.vectors-complex-curves", Q(2, "地図上の交差点から延びる2本の道の方向をa＝(3,1)、b＝(－2,4)で表す。内積a・bと、それで判定した2本の道のなす角の組は？",
            "－2で鈍角", ["－2で鋭角", "2で鋭角", "0で直角"],
            "内積は3×(－2)＋1×4＝－2。なす角を0度から180度までで考えると、内積が負なので90度より大きい。", skill: "vector-dot"));
        yield return ("math.g12.vectors-complex-curves", Q(2, "画面上で右上に進む単位ベクトルをu＝(0.6,0.8)とする。ポインターの変位d＝(10,15)のうち、u方向の成分を内積d・uで求めると？",
            "18", ["6", "12", "25"],
            "単位ベクトルとの内積がその方向の成分になる。10×0.6＋15×0.8＝6＋12＝18。", skill: "vector-dot"));

        yield return ("math.g12.integration-applications", Q(5, "円形の断面をもつ花瓶の内側をモデル化する。底から高さx cmでの内半径は√(x＋1) cm。底から8cmまでの容量がkπ cm³のとき、kは？",
            "40", ["36", "64", "72"],
            "断面積はπ(x＋1)。πで割った部分を0から8まで積分すると、原始関数はx²/2＋xなので、8²/2＋8＝40。", skill: "disk-volume"));
        yield return ("math.g12.integration-applications", Q(5, "旋盤で作る回転体の半径は、軸に沿って左端からx cmの位置で(1＋x/2) cm。長さ4cmの中身の詰まった立体の体積をV cm³とする。3V/πの値は？",
            "52", ["16", "36", "48"],
            "断面積をπで割ると(1＋x/2)²＝1＋x＋x²/4。0から4まで積分すると4＋8＋64/12＝52/3。3倍して52。", skill: "disk-volume"));
        yield return ("math.g12.integration-applications", Q(5, "直径10cmの球を水平に切り、頂点から下に1cmの部分だけを取り出す。中心から上にx cmでの断面積はπ(25－x²) cm²。この部分の体積をV cm³とすると3V/πは？",
            "14", ["9", "25", "27"],
            "上端1cmは中心からの高さが4から5の区間。25－x²を積分し、3倍すると75×(5－4)－(5³－4³)＝14。", skill: "disk-volume"));

        yield return ("science.g12.physics-fields", Q(2, "断熱した容器のピストンを押し、外部が気体に90Jの仕事をした。内部エネルギーの変化は？",
            "90J増加", ["90J減少", "変化しない", "180J増加"],
            "断熱なので熱の出入りはない。気体が外部から仕事として受け取った90Jだけ、内部エネルギーが増える。", skill: "first-law-forward"));
        yield return ("science.g12.physics-fields", Q(2, "気体を圧縮し、外部が気体に120Jの仕事をした。その間に気体から外へ45Jの熱が逃げた。内部エネルギーの変化は？",
            "75J増加", ["165J増加", "75J減少", "165J減少"],
            "外部から仕事で120J受け取り、熱として45Jを失う。受け取った分から失った分を引いて120－45＝75Jの増加。", skill: "first-law-forward"));
        yield return ("science.g12.physics-fields", Q(2, "気体が150Jの熱を受け取りながら膨張し、外部に210Jの仕事をした。内部エネルギーの変化は？",
            "60J減少", ["60J増加", "360J増加", "360J減少"],
            "気体が得た熱から外部にした仕事を引く。150－210＝－60Jとなり、不足する60Jは内部エネルギーから出た。", skill: "first-law-forward"));

        yield return ("science.g12.biology-evolution", Q(5, "湖の同じ範囲で、動物プランクトンの年間生産量が900kJ、それだけを食べる小魚の年間生産量が54kJだった。この段階のエネルギー移行効率は？",
            "6%", ["0.06%", "16.7%", "54%"],
            "受け取る側の小魚の生産量を、食べられる側の動物プランクトンの生産量で割る。54÷900×100＝6％。", skill: "trophic-transfer-forward"));
        yield return ("science.g12.biology-evolution", Q(5, "草地で同じ1年間の植物の総生産量は8000kJ、呼吸量は3000kJだった。草食動物の生産量が500kJのとき、植物の純生産量を基準にした移行効率は？",
            "10%", ["6.25%", "16.7%", "37.5%"],
            "分母は総生産量から呼吸量を引いた5000kJ。草食動物の生産量との比は500÷5000×100＝10％。", skill: "trophic-transfer-forward"));
        yield return ("science.g12.biology-evolution", Q(5, "同じ面積、同じ期間で比較した。海域Aの生産者の純生産量と一次消費者の生産量は順に6000kJと360kJ、海域Bは3000kJと270kJ。移行効率の高い海域と差は？",
            "Bが3ポイント高い", ["Aが3ポイント高い", "Bが9ポイント高い", "Aが6ポイント高い"],
            "Aは360÷6000＝0.06で6％、Bは270÷3000＝0.09で9％。一次消費者の生産量が小さいBの方が、移行効率は3ポイント高い。", skill: "trophic-transfer-forward"));

        yield return ("social.g12.political-economy", Q(5, "国内の工房が輸出する製品の円建て価格を12000円に固定した。為替相場が1ドル120円から150円に変わると、海外の購入者が払うドル建て価格はどう変わる？　手数料は考えない。",
            "20ドル下がる", ["20ドル上がる", "30ドル下がる", "変わらない"],
            "初めは12000÷120＝100ドル、変化後は12000÷150＝80ドル。円建て価格が同じなら、必要なドルは20ドル減る。", skill: "global-economy"));
        yield return ("social.g12.political-economy", Q(5, "ある国の財の輸出は70兆円、輸入は76兆円。サービスの輸出は18兆円、輸入は12兆円だった。財とサービスを合わせた収支は？",
            "差し引き0円", ["6兆円の黒字", "6兆円の赤字", "12兆円の赤字"],
            "財は70－76＝－6兆円、サービスは18－12＝6兆円。合算すると黒字と赤字が相殺される。", skill: "global-economy"));
        yield return ("social.g12.political-economy", Q(5, "甲国は1日で布6枚か茶3袋、乙国は布8枚か茶8袋を生産できる。生産量は投入時間に比例する。布1枚のために諦める茶が少ない国と、その量は？",
            "甲国で0.5袋", ["乙国で1袋", "甲国で2袋", "乙国で0.5袋"],
            "布1枚の機会費用は甲国が3÷6＝0.5袋、乙国が8÷8＝1袋。布に比較優位があるのは甲国。", skill: "global-economy"));

        yield return ("technology.g12.information-applications", Q(4, "部品検査で、欠陥の見逃し1件を10点、誤警報1件を1点の損失とする。方式Aは見逃し2件、誤警報12件。方式Bは見逃し3件、誤警報5件。総損失が小さい方式と差は？",
            "Aが3点小さい", ["Bが6点小さい", "Aが10点小さい", "Bが7点小さい"],
            "Aは2×10＋12＝32点、Bは3×10＋5＝35点。件数を単純に足すと、見逃しの重みを反映できない。", skill: "evaluation-metric"));
        yield return ("technology.g12.information-applications", Q(4, "動画配信の改善目標は「再生開始まで5秒を超えた利用の割合を下げる」。利用件数の違う2か月を比べる指標は？",
            "5秒を超えた件数を全利用件数で割った値", ["5秒を超えた件数を二か月で合計した値", "待ち時間の合計を日数で割った値", "最も長い待ち時間から最も短い待ち時間を引いた値"],
            "目標は割合なので全利用件数を分母にする。「超えた」に5秒ちょうどは含まれない。", skill: "evaluation-metric"));
        yield return ("technology.g12.information-applications", Q(4, "故障検知装置を評価する。正常な機器が全体の99％を占める。故障の見逃しを減らすことを最優先するなら、どの値を低くすべき？",
            "実際の故障のうち正常と判定した割合", ["全機器のうち正常だった割合", "警報のうち誤警報だった割合", "正常な機器を正しく判定した割合"],
            "見逃しとは実際に故障した機器を正常と判定すること。全体の正解率だけでは、少数の故障を見逃しても気づきにくい。", skill: "evaluation-metric"));

        yield return ("technology.g12.information-applications", Q(3, "空き容量は2GB。予備として400MBを空けておき、1本90MBの動画を保存する。1GB＝1000MBとして、最大何本保存できる？",
            "17本", ["18本", "22本", "16本"],
            "動画に使えるのは2000－400＝1600MB。17本なら1530MBで収まるが、18本では1620MBになり上限を超える。", skill: "resource-limit"));
        yield return ("technology.g12.information-applications", Q(3, "会場で受付を同時に開く。1窓口で1人の処理に40秒かかり、全員が開始時点で並んでいる。10分以内に62人を処理する最小の窓口数は？",
            "5窓口", ["3窓口", "4窓口", "6窓口"],
            "1窓口で処理できるのは600÷40＝15人。4窓口は60人までなので、残る2人のためにもう1窓口必要。", skill: "resource-limit"));
        yield return ("technology.g12.information-applications", Q(3, "送信速度が一定の24Mbpsの回線で、合計180MBの画像を送る。1MB＝8メガビットとし、ほかの通信や追加データがなければ何秒かかる？",
            "60秒", ["7.5秒", "24秒", "480秒"],
            "180MBをビットにそろえると1440メガビット。1秒に24メガビット送れるので1440÷24＝60秒。", skill: "resource-limit"));

        yield return ("japanese.g12.expression-criticism-proposal", Q(5, "相手「案に反対ではないけれど、準備を一人で担うのは難しい」。相手の懸念を確かめて分担の相談につなげる返答は？",
            "一人に負担が集中する点が心配なのですね。作業を分けてみませんか。", ["案そのものに反対なのですね。今回は提案を取り下げます。", "案には賛成なのですね。それでは準備をお願いします。", "準備の話は後にして、先に当日の日程を決めませんか。"],
            "懸念は案そのものより準備の負担にある。相手の言葉を確かめ、作業を分ける提案につなげている。", skill: "dialogue-revision"));
        yield return ("japanese.g12.expression-criticism-proposal", Q(5, "委員「参加者から、掲示が見えにくいと言われた」。直す前に、どこが問題かを決めつけずに聞き出す返答は？",
            "どの場所で、どの部分が見えにくかったのでしょうか。", ["字が小さいのが原因ですね。大きく書き直します。", "参加者の方は不満なのですね。おわびを掲示します。", "掲示をやめて、放送で知らせれば解決しますね。"],
            "見えにくさには位置、文字の大きさ、光の反射など複数の原因が考えられる。具体的な場面を尋ねると、原因を絞り込める。", skill: "dialogue-revision"));
        yield return ("japanese.g12.expression-criticism-proposal", Q(5, "甲「練習日を増やしたい」。乙「今の勉強時間は減らせない」。両者の希望を残したまま、次の検討につなげる発言は？",
            "練習の合計時間は変えず、短い練習に分けて日数を増やす案はどうですか。", ["勉強時間を少し削って、その分を練習日に回すのはどうですか。", "練習日は今のまま変えず、一日の練習を長くするのはどうですか。", "意見が違うので、多数決で練習日を決めるのはどうですか。"],
            "甲が求めるのは日数、乙が守りたいのは勉強時間。日数と合計時間を分けて考えると、両立する案を検討できる。", skill: "dialogue-revision"));

        yield return ("english.g12.communication-3", Q(4, "A town says its new signs help first-time visitors find the museum faster.　この主張を検討するのに最も適した資料は？",
            "Travel times for new visitors on the same route before and after the signs went up.", ["Opinions from museum guides who know the route well about the new signs.", "The total cost of printing the signs and putting them up in the town.", "The number of visitors to the museum in the year after the signs went up."],
            "first-time visitors と faster が手がかり。初めて来る人が同じ経路で要した時間を設置前後で比べると、主張に直接対応する。", skill: "weigh-evidence"));
        yield return ("english.g12.communication-3", Q(4, "A store claims its new packaging keeps fruit fresh longer.　包装の違いに注目して検証する資料は？",
            "Days until spoilage for equally ripe fruit stored at the same temperature in each package.", ["The price of the fruit in several cities before and after the new package.", "Photos of fruit in the new package taken on the day the store opened it.", "Days until spoilage for different kinds of fruit stored in different rooms."],
            "longer を確かめるには傷むまでの日数を比べる。equally ripe と the same temperature は熟し具合と保存温度をそろえる条件。", skill: "weigh-evidence"));
        yield return ("english.g12.communication-3", Q(4, "A team argues that its translation tool makes fewer errors than the previous version.　新旧の性能を公平に比べられる資料は？",
            "Error counts for both versions on the same texts under one scoring rule.", ["Error counts for the new version on texts chosen by the team.", "The number of languages that each version can translate.", "Ratings of the new version by people who have never used the old one."],
            "fewer errors は誤りの数の比較。原文と採点基準の両方をそろえれば、新旧で課題の難しさや評価方法が変わらない。", skill: "weigh-evidence"));

        yield return ("integrated.g12.inquiry-practice", Q(4, "学習会は参加者45人全員が座れ、駅から徒歩10分以内であることが条件。条件に合う中で最も安い会場は？",
            "50席、徒歩8分、6000円", ["40席、徒歩5分、4000円", "60席、徒歩12分、5000円", "45席、徒歩10分、7000円"],
            "40席は定員不足、徒歩12分は遠すぎる。残る二つの会場の費用を比べると、6000円が安い。", skill: "proposal-constraints"));
        yield return ("integrated.g12.inquiry-practice", Q(4, "地域広報の予算は3万円。紙の案内を100部以上配ることが必須で、同じ人への重複を除いた到達人数を最大にしたい。採用する案は？",
            "紙120部、総額3万円、実人数480人", ["紙80部、総額2万円、実人数550人", "紙150部、総額4万円、実人数600人", "紙100部、総額2万円、実人数430人"],
            "紙80部の案と予算を超える案は条件から外れる。残る案は実人数480人と430人なので、480人に届く案を選ぶ。", skill: "proposal-constraints"));
        yield return ("integrated.g12.inquiry-practice", Q(4, "行事の受付を改善する。担当者を2人以内、待ち時間の最長を5分以内に保ちたい。条件を満たし、準備時間が最も短い案は？",
            "担当2人、最長5分、準備20分", ["担当3人、最長3分、準備10分", "担当1人、最長6分、準備15分", "担当2人、最長4分、準備30分"],
            "人数と最長時間の両方を確認する。5分ちょうどは条件に入るので、準備が30分の案より20分の案がよい。", skill: "proposal-constraints"));
    }
}
