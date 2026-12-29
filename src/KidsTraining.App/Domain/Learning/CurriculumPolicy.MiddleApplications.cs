namespace KidsTraining.App.Domain.Learning;

internal static partial class CurriculumPolicy
{
    private static IEnumerable<(string UnitId, CurriculumQuestion Question)> MiddleApplications()
    {
        yield return ("math.g7.proportion-functions", Q(5, "同じ道のりを進むとき、速さを毎分x m、かかる時間をy分とする。毎分60mなら18分の道を毎分90mで進むと何分？", "12分", ["9分", "15分", "27分"], "速さは90÷60＝1.5倍。道のりxyは同じなので、時間は18÷1.5＝12分になる。", skill: "inverse-proportion-scaling"));
        yield return ("math.g7.proportion-functions", Q(5, "水そうに一定の量の水をためる。毎分y Lずつ入れるとx分かかる。毎分6Lでは15分かかった。10分でためるには毎分どれだけ入れる？", "9L", ["5L", "10L", "20L"], "水の量は6×15＝90Lで一定。10分で入れるには、90÷10＝9Lずつ毎分入れる。", skill: "inverse-proportion-scaling"));
        yield return ("math.g7.proportion-functions", Q(5, "同じ枚数のカードをx人に同じ数ずつ配る。1人分をy枚とする。6人なら20枚ずつになる。参加者が9人増えると、1人何枚？", "8枚", ["6枚", "10枚", "11枚"], "全部で6×20＝120枚。配る相手は6＋9＝15人になるので、120÷15＝8枚だ。", skill: "inverse-proportion-scaling"));

        yield return ("math.g7.plane-solid-data", Q(3, "内側の底面が縦20cm、横15cmの直方体の水そうに、水が深さ8cmまで入っている。水の体積は？", "2400cm³", ["300cm³", "1200cm³", "4800cm³"], "底面積は20×15＝300cm²。水の部分だけを見ると高さは8cmだから、体積は300×8＝2400cm³だ。", skill: "base-area-times-height"));
        yield return ("math.g7.plane-solid-data", Q(3, "直角三角形を底面とする三角柱の積み木がある。直角をはさむ辺は6cmと4cmで、二つの底面の間は10cm。体積は？", "120cm³", ["24cm³", "60cm³", "240cm³"], "底面の三角形の面積は6×4÷2＝12cm²。これに柱の高さ10cmをかけて120cm³となる。", "底面に色を付けて、柱の高さとは別に示してみよう。", skill: "base-area-times-height"));
        yield return ("math.g7.plane-solid-data", Q(3, "底面積が45cm²の角柱の形をしたねん土を、底面からの高さが3cmの所で底面と平行に切った。下の部分の体積は？", "135cm³", ["15cm³", "48cm³", "405cm³"], "切り取った部分も底面積45cm²の角柱。高さが3cmなので45×3＝135cm³だ。", skill: "base-area-times-height"));

        yield return ("japanese.g7.communication-reading-writing", Q(3, "【実験の記録】温度を同じにしてもう一度調べた。（　）、二つの班の結果は一致した。実験の結果を示すつなぎ言葉は？", "その結果", ["それとも", "例えば", "一方"], "前の文に実験の手順、後の文にその手順で得た結果がある。二つを「その結果」でつなごう。", skill: "choose-connective"));
        yield return ("japanese.g7.communication-reading-writing", Q(3, "【案内】教室では音を出さずに楽しめる遊びを用意します。（　）、カードを使った遊びがあります。具体例を挙げる言葉は？", "例えば", ["ところが", "なぜなら", "つまり"], "「音を出さずに楽しめる遊び」の一つがカードを使った遊び。広い内容から具体例へ進むので「例えば」が合う。", skill: "choose-connective"));
        yield return ("japanese.g7.communication-reading-writing", Q(3, "【部活動の連絡】練習は体育館で行います。（　）、校庭が雨でぬれているからです。場所を変えた理由を導く言葉は？", "なぜなら", ["または", "その後", "ところで"], "「なぜなら」と文末の「からです」が対応する。先に述べた内容について理由を示す形だ。", skill: "choose-connective"));

        yield return ("japanese.g7.communication-reading-writing", Q(5, "【話合い】班で地域の店を紹介すると決めた。甲「店の人に話を聞こう。」乙「店で配る資料を調べよう。」次に比べる点は？", "情報の集め方", ["紹介する地域", "発表する日の天気", "参加する班の人数"], "店を紹介する目的は共通している。聞き取りと資料の調査のどちらで何が分かるかを話し合おう。", skill: "focus-discussion"));
        yield return ("japanese.g7.communication-reading-writing", Q(5, "【話合い】甲「全員で毎日5分ずつ練習しよう。」乙「全員で週に1回まとめて練習しよう。」二人が決める必要のある点は？", "練習の回数と時間の使い方", ["練習に参加する人の学年と人数", "練習をするかしないか", "発表の日に着る服の色"], "全員で練習する点は一致している。短く分けるか、まとめて行うかが違いだ。", skill: "focus-discussion"));
        yield return ("japanese.g7.communication-reading-writing", Q(5, "【新聞作り】遠足の記録を学級新聞に載せる。甲「写真を中心にしよう。」乙「参加者の感想を中心にしよう。」意見が分かれている点は？", "記事で何を中心に伝えるか", ["どの行事を取り上げるか", "学級新聞を作るかどうか", "遠足をどこで行うか"], "遠足を新聞に載せる点は決まっている。様子を写真で見せるか、体験を言葉で伝えるかが話合いの中心だ。", skill: "focus-discussion"));

        yield return ("science.g7.classification", Q(5, "学校の池の生物を記録する。観察で確かめた事実に当たる文は？", "葉の裏に白いたまごが6個あった", ["白いたまごは同じ虫のものだろう", "葉の裏は鳥に見つかりにくいようだ", "来週には6個とも育つと思う"], "葉の裏という場所、色、個数はその場で記録できる。親の特定や今後の変化には別の観察が必要だ。", skill: "observation-evidence"));
        yield return ("science.g7.classification", Q(5, "花に来る昆虫を10分にわたって数えた。チョウが来た回数は3回だが、同じチョウかどうかは分からない。記録に書けるのは？", "チョウが花に3回来た", ["別々のチョウが3匹いた", "同じチョウが3回来た", "毎日3匹のチョウが来る"], "数えたのは来た回数。見分ける印がないので、何びきだったかまでは決められない。", "回数と個体の数を分ける理由を説明してみよう。", skill: "observation-evidence"));
        yield return ("science.g7.classification", Q(5, "昨日と今日で同じ芽を観察した。昨日は2cm、今日は3cmだった。記録から直接言えることは？", "芽の長さが1cm増えた", ["日光だけで1cm伸びた", "明日の長さは必ず4cmだ", "同じ種類の芽は毎日1cm伸びる"], "長さの差は3−2＝1cm。何が原因か、明日も同じように伸びるかは、この2回の記録だけでは分からない。", skill: "observation-evidence"));

        yield return ("science.g7.light-sound-force", Q(3, "楽器の音を記録すると、0.5秒間に220回振動していた。この音の振動数は？", "440Hz", ["110Hz", "220Hz", "880Hz"], "振動数は1秒間の振動の回数。1秒は0.5秒の2倍なので、220×2＝440Hzだ。", skill: "sound-frequency"));
        yield return ("science.g7.light-sound-force", Q(3, "音アは0.2秒間に60回、音イは0.5秒間に100回振動した。どちらが高い音？", "音ア", ["音イ", "同じ高さ", "振幅が分からないと決まらない"], "1秒間にそろえるとアは60÷0.2＝300回、イは100÷0.5＝200回。振動数の大きいアが高い音だ。", skill: "sound-frequency"));
        yield return ("science.g7.light-sound-force", Q(3, "音の波形を記録した。最初の山から五つ目の山までの時間が0.02秒だった。振動数は？", "200Hz", ["50Hz", "100Hz", "250Hz"], "最初の山から次の山までが1回の振動。山が5個なら間は4つなので、4÷0.02＝200Hz。", "山を五つかき、山と山の間に印を付けて数えよう。", skill: "sound-frequency"));

        yield return ("social.g7.geography-foundations", Q(3, "縮尺2万5000分の1の地図で、駅から公園までの道をたどると6cmだった。実際の道のりは？", "1.5km", ["0.15km", "15km", "150km"], "地図の1cmは実際の25000cm、つまり250m。6cm分で250×6＝1500m＝1.5kmになる。", skill: "map-distances"));
        yield return ("social.g7.geography-foundations", Q(3, "縮尺5万分の1の地図に、実際の長さが3kmの直線道路を記入したい。地図では何cmにする？", "6cm", ["1.5cm", "15cm", "60cm"], "地図の1cmが実際の500mを表す。3kmは3000mだから、3000÷500＝6cmだ。", skill: "map-distances"));
        yield return ("social.g7.geography-foundations", Q(3, "地図アは縮尺1万分の1で道が7cm、地図イは縮尺2万分の1で別の道が4cm。実際の道のりを比べると？", "イの道が100m長い", ["アの道が300m長い", "アの道が100m長い", "同じ長さ"], "アは100mの7倍で700m、イは200mの4倍で800m。縮尺を使って実際の距離に直してから比べよう。", skill: "map-distances"));

        yield return ("english.g7.five-domains-foundation", Q(5, "交流会のメモは Meet at the school gate at nine. Bring a pen.　集合する場所と時刻は？", "校門に9時", ["教室に9時", "校門に7時", "駅に7時"], "the school gate は校門、at nine は9時に。Bring a pen. は持ち物の指示だ。", skill: "meeting-details"));
        yield return ("english.g7.five-domains-foundation", Q(5, "放課後の連絡は Meet in the music room at four. Bring your book.　どこへ何時に行く？", "音楽室に4時", ["図書館に4時", "音楽室に5時", "図書館に5時"], "in the music room は音楽室で、at four は4時に。本を持っていく場所も音楽室だ。", skill: "meeting-details"));
        yield return ("english.g7.five-domains-foundation", Q(5, "連絡には Meet at the station at eight. The game starts at ten.　試合の前に、どこで何時に会う？", "駅で8時", ["駅で10時", "学校で8時", "会場で10時"], "Meet で始まる文が集合の指示。駅で会うのは8時で、10時は試合が始まる時刻だ。", skill: "meeting-details"));

        yield return ("technology.g7.materials-biological-foundation", Q(3, "幅60cmの板から、同じ幅の仕切りを3枚作る。切るときに減る分を合計3cmとすると、仕切り1枚の幅は最大で何cm？", "19cm", ["17cm", "20cm", "21cm"], "使える幅は60−3＝57cm。3枚に等しく分けるので57÷3＝19cmだ。", skill: "design-dimensions"));
        yield return ("technology.g7.materials-biological-foundation", Q(3, "内側の幅が40cmの棚に、同じ幅の箱を2個並べる。箱と箱の間に2cm、左右の端に各1cm空ける。箱1個の幅は最大で何cm？", "18cm", ["19cm", "20cm", "21cm"], "空ける幅は1＋2＋1＝4cm。箱2個に使える36cmを半分にして18cmにする。", skill: "design-dimensions"));
        yield return ("technology.g7.materials-biological-foundation", Q(3, "縦24cmの写真に、上下それぞれ3cmの余白を付けて紙にはる。紙の縦の長さは何cm必要？", "30cm", ["18cm", "24cm", "27cm"], "写真の上と下の両方に余白が必要。3＋24＋3＝30cmの紙を用意しよう。", skill: "design-dimensions"));

        yield return ("integrated.g7.inquiry-project", Q(3, "校内調査で60人から1枚ずつ回答を集めた。うち18人が朝も図書室を使いたいと答えた。回答者に占める割合は？", "30％", ["18％", "42％", "70％"], "希望した18人を回答者60人で割る。18÷60＝0.3なので30％だ。", skill: "part-and-whole"));
        yield return ("integrated.g7.inquiry-project", Q(3, "ごみ拾いで紙くずを12個、かんを8個、その他を5個集めた。全体に占めるかんの個数の割合は？", "32％", ["8％", "40％", "48％"], "全体は12＋8＋5＝25個。かんは8個なので8÷25×100＝32％になる。", skill: "part-and-whole"));
        yield return ("integrated.g7.inquiry-project", Q(3, "文化祭の来場者120人のうち90人が調査に回答した。回答しなかった人は来場者の何％？", "25％", ["30％", "75％", "90％"], "回答しなかった人は120−90＝30人。来場者120人を基準に30÷120×100＝25％だ。", skill: "part-and-whole"));

        yield return ("math.g8.linear-functions", Q(3, "水そうから水を抜く。開始からx分後の残りの水の量はy＝80−3x（L）。2分後から7分後までのyの増加量は？", "−15L", ["15L", "−21L", "59L"], "1分ごとに3L減る。5分間の増加量は−3×（7−2）＝−15L。残りの量と増加量を分けよう。", skill: "linear-change"));
        yield return ("math.g8.linear-functions", Q(3, "基本料金を含む印刷料金は、x枚のときy＝12x＋100（円）。印刷する枚数を15枚から25枚に変えると、料金は何円増える？", "120円", ["220円", "300円", "400円"], "増える枚数は10枚。基本料金の100円は変わらないので、差は12×10＝120円。", skill: "linear-change"));
        yield return ("math.g8.linear-functions", Q(3, "長さ60cmのひもに結び目を作る。結び目がx個のときの長さはy＝60−2x（cm）。結び目を3個ほどくと、長さはどう変わる？", "6cm長くなる", ["6cm短くなる", "3cm長くなる", "2cm短くなる"], "結び目が3個減るので、xの増加量は−3。yの増加量は−2×（−3）＝6で、6cm長くなる。", skill: "linear-change"));

        yield return ("math.g8.probability-distribution", Q(5, "80人の通学時間を調べた。10分以上20分未満の階級の相対度数は0.35。この階級の人数は？", "28人", ["35人", "52人", "8人"], "相対度数は全体に占める割合。80人に0.35をかけると28人になる。", skill: "frequency-from-ratio"));
        yield return ("math.g8.probability-distribution", Q(5, "50人の読書時間を調べた。10分未満の相対度数は0.2、10分以上20分未満は0.5。20分以上読んだ人は何人？", "15人", ["10人", "25人", "35人"], "20分未満の割合は0.2＋0.5＝0.7。残りの割合は0.3だから、50×0.3＝15人。", skill: "frequency-from-ratio"));
        yield return ("math.g8.probability-distribution", Q(5, "昼休みの図書室に来た人は月曜が40人、火曜が60人。滞在が15分以上の相対度数は月曜が0.5、火曜が0.4。15分以上いた人が多いのは？", "火曜が4人多い", ["月曜が4人多い", "月曜が10人多い", "両日とも同じ人数"], "月曜は40×0.5＝20人、火曜は60×0.4＝24人。全体の人数が違うので、割合だけで決めない。", skill: "frequency-from-ratio"));

        yield return ("japanese.g8.communication-reading-writing", Q(4, "【図書委員の報告】「昼休みに図書室にいた20人中16人が、図書室を使える時間を延ばしてほしいと答えた。」この報告だけでは言えないことは？", "全校生徒の8割が延長を望んでいる", ["昼休みに調べた", "図書室にいた人に聞いた", "回答者のうち16人が延長を望んだ"], "調べたのは図書室にいた20人。16人はその8割だが、全校生徒にも同じ割合が当てはまるとは限らない。", skill: "limits-of-evidence"));
        yield return ("japanese.g8.communication-reading-writing", Q(4, "【活動記録】「案内板を立てた。来場者は昨年の80人から今年の100人に増えた。」根拠が足りないのに原因まで決めつけた文は？", "案内板だけの効果で20人増えた", ["昨年の来場者は80人だ", "今年は昨年より20人多い", "今年の来場者は100人だ"], "増えた人数は分かる。天気や日程など他の条件は示されず、案内板だけが原因とは言えない。", skill: "limits-of-evidence"));
        yield return ("japanese.g8.communication-reading-writing", Q(4, "【地域新聞】「駅前の通りでは、昨年に比べて空き地が2かしょ減った。」記事の範囲を広げすぎた見出しは？", "市内のすべての通りで空き地が減少", ["駅前の通りで空き地が減少", "駅前の空き地は昨年より2かしょ少ない", "駅前の通りを昨年と比較"], "記事にあるのは駅前の一つの通りの変化。市内の他の通りでも空き地が減ったかは分からない。", skill: "limits-of-evidence"));

        yield return ("japanese.g8.communication-reading-writing", Q(3, "【実験ノート】ア「その水を二つの容器に分けた。」イ「川で水をくんだ。」ウ「片方の容器だけを日なたに置いた。」手順が分かる順は？", "イ→ア→ウ", ["ア→イ→ウ", "ウ→イ→ア", "イ→ウ→ア"], "「その水」が指すのは川でくんだ水。「片方」と言えるのは、二つの容器に分けた後だ。", skill: "order-by-reference"));
        yield return ("japanese.g8.communication-reading-writing", Q(3, "【校内放送】ア「二つの曲のうち一つを投票で決めた。」イ「その曲を昼の放送で流した。」ウ「各学級から集めた候補を二つにしぼった。」自然な順は？", "ウ→ア→イ", ["ア→ウ→イ", "イ→ウ→ア", "ウ→イ→ア"], "ウで二つにしぼり、アで一つを選ぶ。イの「その曲」は選ばれた曲を指す。", skill: "order-by-reference"));
        yield return ("japanese.g8.communication-reading-writing", Q(3, "【取材メモ】ア「店の人に人気の品を聞いた。」イ「その理由を記事の見出しに使った。」ウ「教えてもらった品が人気の理由も聞いた。」自然な順は？", "ア→ウ→イ", ["ア→イ→ウ", "ウ→ア→イ", "イ→ア→ウ"], "アで品を知り、ウでその品が人気の理由を聞く。イの「その理由」はウを受けている。", skill: "order-by-reference"));

        yield return ("science.g8.electricity", Q(3, "二つの電球を並列につなぐ。枝分かれする前の電流は0.7Aで、一方の枝には0.2A流れる。もう一方の電流は？", "0.5A", ["0.9A", "0.35A", "0.2A"], "枝分かれする前の電流は二つの枝の電流の和。0.7−0.2＝0.5Aになる。", skill: "parallel-circuit"));
        yield return ("science.g8.electricity", Q(3, "模型のモーターと電球を並列につなぐ。枝分かれした道の電流はそれぞれ300mAと0.1A。二つの道が一つに戻った所の電流は？", "0.4A", ["0.2A", "3.1A", "300.1A"], "300mA＝0.3Aと単位をそろえる。一つに戻ると0.3＋0.1＝0.4A。", skill: "parallel-circuit"));
        yield return ("science.g8.electricity", Q(3, "同じ電源に並列につないだ二つの抵抗がある。一方の抵抗にかかる電圧が3Vのとき、もう一方にかかる電圧は？", "3V", ["1.5V", "6V", "0V"], "並列につないだ抵抗の両端はそれぞれ電源の同じ二つの点につながる。抵抗の大きさが違っても電圧は等しい。", skill: "parallel-circuit"));

        yield return ("science.g8.weather", Q(1, "教室の空気1m³に水蒸気が12gある。この温度での飽和水蒸気量が1m³あたり20gのとき、湿度は？", "60％", ["8％", "40％", "12％"], "実際の水蒸気量を飽和水蒸気量で割る。12÷20×100＝60％になる。", skill: "relative-humidity"));
        yield return ("science.g8.weather", Q(1, "空気1m³の水蒸気量は9gのまま、温度が下がり、飽和水蒸気量が1m³あたり18gから12gになった。温度が下がった後の湿度は？", "75％", ["50％", "25％", "90％"], "温度が下がった後の12gを使う。9÷12×100＝75％。水蒸気量が同じでも湿度は上がる。", skill: "relative-humidity"));
        yield return ("science.g8.weather", Q(1, "温室の湿度は80％。この温度の飽和水蒸気量が1m³あたり15gなら、空気1m³に含まれる水蒸気は何g？", "12g", ["3g", "8g", "18.75g"], "湿度80％とは、実際の水蒸気量が飽和水蒸気量の0.8倍ということ。15×0.8＝12g。", skill: "relative-humidity"));

        yield return ("social.g8.japan-regions", Q(5, "住宅の多い町で、通勤・通学で町の外へ出る人は900人、町の外から来る人は300人。この移動だけで考えると、昼間人口は夜間人口よりどうなる？", "600人少ない", ["600人多い", "1200人少ない", "900人少ない"], "出る人を引き、来る人を足す。−900＋300＝−600で、昼は600人少なくなる。", skill: "population-distribution"));
        yield return ("social.g8.japan-regions", Q(5, "ある市の夜間人口は2万人、昼間人口は2万5000人。通勤・通学による移動だけで説明すると、どの説明が合う？", "市に入る人が出る人より5000人多い", ["市から出る人が入る人より5000人多い", "市から出る人は必ず0人", "市に入る人は必ず5000人"], "人口の差は5000人。分かるのは入る人と出る人の差で、それぞれの人数は決まらない。", skill: "population-distribution"));
        yield return ("social.g8.japan-regions", Q(5, "二つの地区の夜間人口は同じ。昼は甲で人口が増え、乙で減る。通勤・通学によるこの変化に合う土地利用の組み合わせは？", "甲に会社や学校、乙に住宅が多い", ["甲に住宅、乙に会社や学校が多い", "二つの地区とも住民全員が自分の地区で働く", "二つの地区とも出入りする人数が等しい"], "会社や学校が集まる地区では昼に人が集まりやすい。住宅の多い地区から通う人がいると考えられる。", skill: "population-distribution"));

        yield return ("english.g8.five-domains-development", Q(4, "試合の案内には The game starts at ten. Be here fifteen minutes early.　集合は何時？", "9時45分", ["10時15分", "10時", "9時15分"], "early は「早く」。開始の10時から15分戻ると、集合は9時45分。", skill: "arrival-time"));
        yield return ("english.g8.five-domains-development", Q(4, "ショーの案内には The show starts at two thirty. Please arrive half an hour early.　何時に着くように伝えている？", "2時", ["2時30分", "3時", "1時30分"], "half an hour は30分。2時30分より30分早いので、2時に着く。", skill: "arrival-time"));
        yield return ("english.g8.five-domains-development", Q(4, "見学のメモは The bus leaves at eight ten. Meet at the gate twenty minutes before it leaves.　門に集まる時刻は？", "7時50分", ["8時10分", "8時30分", "7時40分"], "before は「〜より前に」。8時10分から10分戻ると8時、さらに10分戻ると7時50分。", skill: "arrival-time"));

        yield return ("technology.g8.energy-information", Q(3, "図書室の表示を「空席が5つ未満なら『残りわずか』、それ以外は『空席あり』」とした。空席がちょうど5つの表示は？", "空席あり", ["残りわずか", "両方を表示する", "何も表示しない"], "「5つ未満」に5つは含まれない。5つなら「それ以外」の処理を行う。", skill: "condition-boundary"));
        yield return ("technology.g8.energy-information", Q(3, "学習アプリは、得点が8以上なら星、5以上8未満なら丸、それ以外は三角を出す。得点がちょうど8のときは？", "星", ["丸", "三角", "星と丸"], "「8以上」は8を含む。「8未満」は8を含まないため、星だけを出す。", skill: "condition-boundary"));
        yield return ("technology.g8.energy-information", Q(3, "模型の車は「距離が10cm以下なら停止、それ以外は進む」という動きをする。ちょうど10cmでも進ませ、10cmより近いときだけ止める条件は？", "距離が10cm未満", ["距離が10cm以上", "距離が10cm以下", "距離が10cmより長い"], "止めたい範囲は10cmより小さい値だけ。「未満」にすれば10cmは停止条件から外れる。", skill: "condition-boundary"));

        yield return ("integrated.g8.inquiry-project", Q(3, "見学先へ行くバスは9時45分、10時05分、10時25分に出る。最初と次の便の間かくは？", "20分", ["40分", "60分", "15分"], "9時45分から10時まで15分、そこから5分。合わせて20分になる。", skill: "read-timetable"));
        yield return ("integrated.g8.inquiry-project", Q(3, "図書館へ行く電車は13時10分、13時25分、13時55分に出る。後の間かくは前の間かくより何分長い？", "15分", ["30分", "45分", "同じ長さ"], "前は25−10＝15分、後は55−25＝30分。差は30−15＝15分。", skill: "read-timetable"));
        yield return ("integrated.g8.inquiry-project", Q(3, "駅から会場までのバスは8時40分、9時05分、9時30分と同じ間かくで続く。9時30分の次の出発は？", "9時55分", ["9時45分", "10時00分", "10時05分"], "8時40分から9時05分は25分。間かくが同じなので、9時30分に25分を足す。", skill: "read-timetable"));

        yield return ("math.g9.quadratic-equations", Q(5, "長方形の花だんの面積を40m²にしたい。横をたてより3m長くするとき、たての長さは？", "5m", ["8m", "4m", "−8m"], "たてをx mとするとx（x＋3）＝40。整理すると（x−5）（x＋8）＝0。長さは正なので5m。", skill: "quadratic-rectangle"));
        yield return ("math.g9.quadratic-equations", Q(5, "面積が84cm²の長方形の写真を、横がたてより5cm長い形にする。横の長さは？", "12cm", ["7cm", "14cm", "−12cm"], "たてをx cmとするとx（x＋5）＝84。（x−7）（x＋12）＝0より、たては7cm。求める横は7＋5＝12cm。", skill: "quadratic-rectangle"));
        yield return ("math.g9.quadratic-equations", Q(5, "長方形の広場の周りは26mで、面積は36m²。横の方がたてより長い。たての長さは？", "4m", ["9m", "13m", "6m"], "たてと横の和は26÷2＝13m。たてをx mとするとx（13−x）＝36。（x−4）（x−9）＝0だから、短い方の4mを選ぶ。", skill: "quadratic-rectangle"));

        yield return ("math.g9.quadratic-functions", Q(3, "正方形の一辺をx cm、面積をy cm²とする。辺を3cmから7cmに伸ばしたとき、yの変化の割合は？", "10", ["40", "4", "16"], "y＝x²なので面積の増加量は49−9＝40。一辺の増加量は7−3＝4。変化の割合は40÷4＝10。", skill: "quadratic-rate"));
        yield return ("math.g9.quadratic-functions", Q(3, "模型の車が出発してからx秒で進む道のりがy＝2x²（m）で表される。xが2から5まで増える間の平均の速さは？", "14m/s", ["42m/s", "10m/s", "6m/s"], "道のりは8mから50mに増える。3秒間に42m進んだので、変化の割合は42÷3＝14。平均の速さは14m/s。", skill: "quadratic-rate"));
        yield return ("math.g9.quadratic-functions", Q(3, "ボールが通る道をy＝−x²のグラフで表した。xが−2から2まで増えるときのyの変化の割合は？", "0", ["−4", "4", "−1"], "初めのyも終わりのyも−4。途中で高さが変わっても、両端の差は0。変化の割合は0÷4＝0。", skill: "quadratic-rate"));

        yield return ("japanese.g9.communication-reading-writing", Q(2, "【図書室だより】甲「本を分野ごとに置けば、調べたい本がすぐ見つかる。」乙「毎月テーマを変えて並べれば、知らない分野にも出会える。」重視する点の違いは？", "目的の本の探しやすさと、新しい本との出会い", ["本を借りられる日数と、一度に借りられる冊数", "図書室の広さと、机に座れる人数", "読書をする時間と、感想を書く時間"], "甲は目的が決まった人の便利さを、乙は今まで知らなかった分野に関心を持つ機会を考えている。", skill: "compare-perspectives"));
        yield return ("japanese.g9.communication-reading-writing", Q(2, "【地域の案内】甲「初めて来る人のため、駅からの道を大きく示そう。」乙「昔の写真を使い、町の変化を伝えよう。」甲と乙のねらいは順にどれ？", "道に迷わないことと、町の歴史を知ること", ["町の歴史を知ることと、道に迷わないこと", "写真の取り方と、駅の使い方を学ぶこと", "どちらも昔の道を調べること"], "甲は道に迷わずに着くための情報、乙は昔と今を比べるおもしろさに目を向けている。", skill: "compare-perspectives"));
        yield return ("japanese.g9.communication-reading-writing", Q(2, "【学校新聞】甲「試合の結果を当日に知らせたい。」乙「選手に取材して、工夫したことを詳しく伝えたい。」二人の意見をどちらも生かす案は？", "当日に結果を知らせ、後で取材した記事を出す", ["当日に結果を知らせ、取材はしないでおく", "取材が終わるまで待ち、結果も来月に知らせる", "結果はのせず、選手の話を後でくわしく伝える"], "甲は早さ、乙は内容の深さを大切にしている。二回に分ければ両方の目的を満たせる。", skill: "compare-perspectives"));

        yield return ("japanese.g9.communication-reading-writing", Q(5, "【討論】甲「紙の地図よりアプリの方が早く着ける。」乙「道を知っていたからでは？」道に慣れているかどうかの影響を小さくする比べ方は？", "初めての人を二組にくじで分け、同じ道で比べる", ["道を知る人にアプリ、初めての人に地図を使わせる", "初めての人を二組に分け、別々の道で比べる", "同じ人が地図で歩いた後、同じ道をアプリで歩く"], "同じ道を知らない人でそろえ、くじで組を決める。道の知識による差がつきにくくなる。", "地図の種類以外に、同じにしたい条件を一つ挙げよう。", skill: "compare-conditions"));
        yield return ("japanese.g9.communication-reading-writing", Q(5, "【委員会】甲「今年は来場者が多いから、案内を見た人の割合も高いはず。」乙「行事の規模が違うよ。」何を比べればよい？", "その年に案内を見た来場者の人数を来場者全体の人数で割った値", ["その年の来場者全体の人数を昨年の来場者の人数で割った値", "その年に案内を見た人数から昨年に案内を見た人数を引いた値", "その年に配った案内の枚数を会場の広さで割った値"], "来場者が多くても、見た人の割合が高いとは限らない。それぞれの年の来場者全体をもとにして比べる。", skill: "compare-conditions"));
        yield return ("japanese.g9.communication-reading-writing", Q(5, "【討論】甲「朝の放送を短くすれば内容が伝わる。」乙「話題が身近だったからでは？」長さの効果を調べる方法は？", "同じ話題で長さを変え、二組に同じ問いを出す", ["話題も長さも変え、二組に同じ問いを出す", "同じ話題で同じ長さの放送を、二組に聞かせる", "長い放送は難しい話題にし、二組の感想を比べる"], "話題をそろえて長さだけを変えれば、話題による差を小さくできる。どこまで理解したかは同じ問いで調べよう。", skill: "compare-conditions"));

        yield return ("science.g9.motion-energy", Q(5, "摩擦と空気の抵抗を無視する。坂の上で静止した台車の位置エネルギーは30J。坂の途中で位置エネルギーが12Jのとき、運動エネルギーは？", "18J", ["42J", "12J", "30J"], "静止していたので初めの運動エネルギーは0J。二つのエネルギーの和は30Jのままで、30−12＝18J。", skill: "mechanical-energy"));
        yield return ("science.g9.motion-energy", Q(5, "同じ高さから同じ台車を静かに放す。短く急な坂と長くゆるい坂で、同じ高さのゴールに着いたときの速さを比べる。摩擦と空気の抵抗を無視するとどうなる？", "同じ速さになる", ["急な坂の方が速い", "ゆるい坂の方が速い", "坂の長さがないと比べられない"], "下がる高さが同じなら減る位置エネルギーも同じ。運動エネルギーが等しく、台車の質量も同じだから速さは等しい。", skill: "mechanical-energy"));
        yield return ("science.g9.motion-energy", Q(5, "振り子が最も低い所を通るときの運動エネルギーは6J。次に最も高い所に来るまでに、空気の抵抗などで力学的エネルギーが1J減った。この間に位置エネルギーはどれだけ増えた？", "5J", ["7J", "6J", "1J"], "最も高い所では一度止まる。運動エネルギーは6J減り、そのうち1Jは力学的エネルギーから失われた。残りの5Jだけ位置エネルギーが増える。", skill: "mechanical-energy"));

        yield return ("science.g9.astronomy-environment", Q(5, "学校で使う紙が月800枚から600枚に減った。もとの枚数を基準にした減少の割合は？", "25％", ["75％", "20％", "33％"], "減ったのは200枚。もとの800枚で割ると200÷800＝0.25で、25％になる。", skill: "resource-reduction"));
        yield return ("science.g9.astronomy-environment", Q(5, "昨年の水の使用量は500m³。今年は昨年より12％減らす目標を立てた。目標どおりなら今年の使用量は？", "440m³", ["60m³", "488m³", "560m³"], "減らす量は500×0.12＝60m³。使う量は500−60＝440m³になる。", skill: "resource-reduction"));
        yield return ("science.g9.astronomy-environment", Q(5, "容器の材料を見直した。甲では50kgから40kgに、乙では80kgから68kgに減った。もとの量に対する減少の割合が大きいのは？", "甲の20％", ["乙の15％", "甲の10％", "乙の12％"], "甲は10÷50＝0.2、乙は12÷80＝0.15。減った重さは乙の方が大きいが、減少の割合は甲の方が大きい。", skill: "resource-reduction"));

        yield return ("social.g9.civics", Q(5, "市の予算は月30万円。利用者が少ない地域にも毎日バスを走らせたい。月の費用と走る日を比べて、両方の条件に合う案は？", "月28万円ですべての地域を毎日回る", ["月20万円で駅の周りだけ毎日回る", "月32万円ですべての地域を毎日回る", "月25万円ですべての地域を週に3日回る"], "費用が30万円以内で、すべての地域を毎日回る案を探す。費用だけで決めると、利用できない地域が出る。", skill: "compare-policy-options"));
        yield return ("social.g9.civics", Q(5, "市が開く二つの教室は、甲が費用6万円で30人、乙が費用8万円で50人参加。参加者1人あたりの費用を比べると？", "乙が400円安い", ["甲が400円安い", "乙が2000円安い", "どちらも同じ"], "甲は60000÷30＝2000円、乙は80000÷50＝1600円。1人にかかる費用は乙が400円安い。", skill: "compare-policy-options"));
        yield return ("social.g9.civics", Q(5, "市の窓口で待ち時間を短くしたいが、ネットを使えない人もいる。便利さと利用する機会の両方に配慮した案は？", "ネットと電話で希望の時間を聞き、分けて案内する", ["ネットで希望の時間を聞き、順番に案内する", "電話の受付をやめ、窓口の人を増やす", "同じ時刻に集まってもらい、まとめて案内する"], "希望を聞いて、人が集まる時間を分けられる。電話でも受け付ければ、ネットを使えない人にも利用の機会を残せる。", skill: "compare-policy-options"));

        yield return ("english.g9.five-domains-integration", Q(5, "最初の案内は Meet in Room A at one.　新しい連絡は We will meet in Room B at the same time.　友達に伝える内容は？", "Room B at one.", ["Room A at one.", "Room B at two.", "Room A at two."], "at the same time は「同じ時刻に」。1時のままで、場所だけがBの部屋に変わった。", skill: "updated-schedule"));
        yield return ("english.g9.five-domains-integration", Q(5, "予定表は Soccer practice on Friday at four.　最新の連絡は Practice is now on Saturday at four.　練習はいつ？", "Saturday at four.", ["Friday at four.", "Saturday at five.", "Friday at five."], "Friday は金曜日、Saturday は土曜日。新しい連絡では土曜日に変わり、時刻は4時のまま。", skill: "updated-schedule"));
        yield return ("english.g9.five-domains-integration", Q(5, "最初のメモは Lunch at twelve in the park.　新しい連絡は Lunch will start thirty minutes later. The place is the same.　新しい予定は？", "In the park at twelve thirty.", ["In the park at eleven thirty.", "At school at twelve thirty.", "In the park at twelve."], "thirty minutes later は「30分後」。12時の30分後は12時30分。場所は公園のままだ。", skill: "updated-schedule"));

        yield return ("technology.g9.integrated-problem-solving", Q(3, "模型の車が同じ道を進む時間を3回測ると、8.2秒、8.6秒、8.4秒だった。平均は？", "8.4秒", ["25.2秒", "8.6秒", "8.3秒"], "3回の合計は25.2秒。回数の3で割ると、平均は8.4秒になる。", skill: "mean-time"));
        yield return ("technology.g9.integrated-problem-solving", Q(3, "作品の画面が開くまでの時間を平均4秒以内にしたい。直す前の記録は6秒、7秒、5秒。目標の4秒と今の平均の差は何秒？", "2秒", ["4秒", "5秒", "6秒"], "今の平均は（6＋7＋5）÷3＝6秒。目標の4秒まで、あと6−4＝2秒短くすればよい。", skill: "mean-time"));
        yield return ("technology.g9.integrated-problem-solving", Q(3, "同じ作業をする装置を比べる。甲は3回で合わせて27秒、乙は4回で合わせて32秒。平均で1回にかかる時間は？", "乙が1秒短い", ["甲が1秒短い", "甲が5秒短い", "どちらも同じ"], "甲の平均は27÷3＝9秒、乙の平均は32÷4＝8秒。試した回数が違うので合計だけで比べない。", skill: "mean-time"));

        yield return ("integrated.g9.inquiry-project", Q(3, "分別の方法を正しく答えた人の割合が、発表を聞く前の52％から聞いた後の70％に上がった。何ポイント上がった？", "18ポイント", ["22ポイント", "52ポイント", "70ポイント"], "二つの割合の差は70−52＝18ポイント。もとの割合で割る必要はない。", skill: "point-difference"));
        yield return ("integrated.g9.inquiry-project", Q(3, "校内調査の回答した人の割合を比べる。甲は50人中35人、乙は40人中24人が回答した。回答した人の割合の差は？", "10ポイント", ["11ポイント", "5ポイント", "25ポイント"], "甲は35÷50＝70％、乙は24÷40＝60％。回答者の人数の差ではなく、割合の差を求める。", skill: "point-difference"));
        yield return ("integrated.g9.inquiry-project", Q(3, "見学会で「説明が分かりにくい」と答えた人は昨年が32％。今年は昨年より7ポイント下がった。今年は何％？", "25％", ["39％", "29.76％", "7％"], "7ポイント下がるとは、割合の数値から7を引くこと。32−7＝25で、今回は25％。", skill: "point-difference"));
    }
}
