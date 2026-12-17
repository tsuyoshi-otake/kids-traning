namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string WritingStudioScript = """
  writingStudioLessons(grade){
    if(this._writingLessons)return this._writingLessons[grade]||[];
    const lesson=(title,genre,min,max,text,task,check,example,comment)=>
      ({title,genre,min,max,text,task,check,example,comment});
    this._writingLessons={
      1:[
        lesson('あさの したく','じゅんばん',10,30,
          'あさ、くつを はきました。つぎに、ぼうしを かぶりました。',
          'さきに した ことを、ひとつの ぶんで かこう。',
          'さきに したのは どっち？',
          'わたしは くつを はきました。',
          '「つぎに」の まえに ある ことを かいたよ。おわりの「。」も みてね。'),
        lesson('うさぎと かめ','だれが どうした',10,30,
          'うさぎが くさを たべたよ。かめは いしに のったよ。',
          'かめが した ことを、「かめは」で はじめて かこう。',
          'なにに のったのかな？',
          'かめは いしに のりました。',
          'はじめに「かめは」、その あとに「いしに のりました」と かくと、ようすが わかるね。')
      ],
      2:[
        lesson('あさがおの め','かんさつ さくぶん',20,55,
          '月曜日の メモ。土から 小さな めが 出た。\n木曜日の メモ。みどりの はが 二まい。ハートの ような 形。',
          '二つの 日の えを 見て、あさがおの かわり方を 二つの 文で 書こう。',
          'いつ、何が かわったかな？ 色や 形も つたわるかな？',
          '月曜日に 小さな めが 出ました。木曜日には ハートの ような みどりの はが 二まい ありました。',
          '日を さきに 書くと、めが 出た あとの ようすが わかるね。「ハートの ような」で 形も うかぶよ。'),
        lesson('こおりの 大きさ','かんさつ さくぶん',20,55,
          '白い おさらの 上に こおりを おいたよ。\nはじめは 大きな 四角。まわりに 水は ない。\nしばらく すると、小さな 四角。まわりに 水が ある。',
          'はじめと あとの ようすを くらべて、見えた ことを 書こう。',
          'こおりの 大きさと、まわりに ある ものを 書いたかな？',
          'はじめは 大きな 四角の こおりでした。しばらく すると、小さく なって、まわりに 水が できました。',
          '「しばらく すると」で 二つの ときを つないだよ。目で 見た ことだけを くわしく 書いたね。')
      ],
      3:[
        lesson('二つの かさ','くらべて 書く',30,70,
          '赤い かさは 軽く、たたむと かばんに 入ります。青い かさは 重いけれど、開くと 二人で 入れます。',
          '友だちと 一本の かさで 帰ります。どちらを 選ぶか、わけも 書こう。',
          '一人で 使う ときと 何が ちがうかな？',
          '青い かさを 選びます。赤い かさより 重いけれど、友だちと 二人で 入れるからです。',
          '重さと 大きさの 両方を くらべて、二人で 帰る ことに 合う わけを 書いたよ。'),
        lesson('やさいの お店','会話を 書く',30,75,
          '店の 人は トマトを 一つ おまけして くれました。ゆいは えがおで おれいを 言いました。',
          '店の 人と ゆいの ことばを 考えて、「 」を 使い、二人の 会話を 書こう。',
          'だれが 話したのか、かぎかっこの 外を 読んで わかるかな？',
          '店の 人が「これは おまけだよ」と 言いました。ゆいは「ありがとう」と えがおで こたえました。',
          '話した ことばだけを「 」で かこんだよ。ゆいの ようすも 書くと、気もちが つたわるね。')
      ],
      4:[
        lesson('図書室の お知らせ','大事な 情報',35,85,
          '図書室は 木曜日に 本だなの そうじを します。その 日だけ、昼休みに 本を 返す 場所が かわります。教室の 前の 箱に 入れて ください。本を 借りる ことは できません。',
          '木曜日に 本を 返したい 友だちに、いつ、どこで、どうするかを 知らせよう。',
          '友だちが この 文だけで 本を 返せるかな？',
          '木曜日は 図書室を そうじします。本を 返す 人は、昼休みに 教室の 前の 箱に 本を 入れて ください。',
          'そうじの 理由よりも、相手が 知りたい 時間・場所・返し方を くわしく 書いたよ。'),
        lesson('走り出す 前に','気持ちを 読む',40,85,
          '走る 番を 待つ りんは、何度も くつの ひもを 結び直した。「いっしょに 練習したね」と 友だちが 言った。りんは うなずくと、手を ひざから はなし、前を まっすぐ 見た。',
          'りんの 気持ちが どう かわったと 思う？ はじめと おわりの 動きを もとに 書こう。',
          'どの 動きから、そう 考えたのかな？',
          '何度も ひもを 結び直す りんは、心配だったと 思います。友だちの 声を 聞いて 前を 見たので、走る 元気が 出たと 思います。',
          '「何度も」と「まっすぐ」を くらべたよ。気持ちは 文に そのまま 書いて いないので、そう 思った わけも 書こう。')
      ],
      5:[
        lesson('花だんの 水やり','二つの 意見',50,105,
          '園芸係の 相談です。あきは「朝の うちに 水を やれば、昼休みに 忘れずに すむよ」と 言いました。ゆうは「朝は 集合時間に 間に合わない 人も いるよ。昼なら 全員で できる」と 言いました。係の 仕事は 一日一回です。',
          '二人が 大切に したいことを 一つずつ 取り入れ、水やりの 方法を 提案しよう。',
          '水やりを 忘れず、朝に 来られない 人も 参加できるかな？',
          '昼休みに 当番が 水を やります。朝の 会で 当番の 名前と 時間を 知らせ、黒板にも 書いて おけば、朝に 来られない 人も 参加でき、忘れにくく なります。',
          '一日一回という 条件を 守り、昼に 参加できることと 忘れにくい 工夫の 両方を 入れたよ。'),
        lesson('町の 音を 集める','要約',45,95,
          'わたしたちは 町の 音を 地図に しました。たとえば、駅では 電車の 音が しました。川では 水の 音に まじって 鳥の 声が 聞こえました。同じ 川でも 夕方には 鳥の 声が 減りました。場所だけでなく 時間によっても 町の 音は 変わると 分かりました。',
          '調べた 方法と 分かったことを 残して、短く まとめよう。',
          '例を 一つ 消しても、発見が つたわるかな？',
          '町で 聞いた 音を 地図に まとめました。同じ 川でも 鳥の 声が 減るなど、音は 場所や 時間によって 変わると 分かりました。',
          '駅と 川の 例を 全部 並べず、時間の 変化が 分かる 例を 一つ 残したよ。')
      ],
      6:[
        lesson('公園の ベンチ','資料を 読む',65,120,
          '公園で 土曜日の 昼に ベンチを 調べました。日なたは 10席中 2席、木かげは 10席中 9席が 使われていました。\n係の 提案は「いつでも 木かげの 席が 足りないので、日なたの ベンチを 全部 移そう」です。',
          '数から 言えることと、提案の 前に さらに 調べたいことを 書こう。',
          '一回の 記録だけで「いつでも」と 言えるかな？',
          '土曜日の 昼は、10席の うち 木かげで 9席、日なたで 2席が 使われていました。別の 曜日や 朝の 利用の 様子も 調べてから、動かす 数を 決めたいです。',
          '席の 数を 比べるときに 時間も 書いたよ。まだ 調べていない 条件を 出して、次の 調査に つないでいるね。'),
        lesson('手紙の 結び','読み手に 伝える',60,120,
          '商店街の 花屋さんが、花を 長持ちさせる 方法を 教えてくれました。毎日 花びんの 水を かえ、水に つかる 葉を 取ると よいそうです。教室で 試すと、水が 前より にごりにくく なりました。',
          '花屋さんへの お礼の 手紙の 本文を 書こう。教わったことと 試した 結果を 入れよう。',
          '相手に 合う 言葉と、具体的な 結果が 入っているかな？',
          '花を 長持ちさせる 方法を 教えてくださり、ありがとうございました。教室でも 毎日 水を かえ、水に つかる 葉を 取りました。前より 水が にごりにくく なりました。',
          '何に 感謝しているかを 先に 伝え、試したことと その 結果を 分けて 書いたよ。')
      ],
      7:[
        lesson('最後の一席','物語の読解',75,140,
          '窓ぎわの席が一つだけ空いていた。窓の外には、春から育ててきた花が見える。毎日ここで昼ご飯を食べるのが、私の楽しみだった。\n「どこに座ればいいかな」。転校してきたばかりの子が、お弁当をかかえて立っている。私はいつもの席に置いたかばんを持ち上げた。「ここ、花がよく見えるんだよ」。向かいにいすを引くと、二人分の影が机に並んだ。',
          '「私」が大切にするものの変化を、前半と後半の行動を根拠に書こう。',
          '「いつもの席」と「二人分の影」は、どんな違いを見せているか。',
          '初めは一人で花を楽しむ時間を大切にしていた。しかし、かばんを持ち上げて転校生に席をすすめ、向かいに座った。自分の楽しみを相手と分け合うことにも価値を見いだしたと読める。',
          '座る場所の変化を先に示し、そこから読み取れる心情を結んでいる。別の解釈でも、行動と結び付くか確かめよう。'),
        lesson('読み方を選ぶ','説明文の要約',70,130,
          '地図を読むとき、いつもすべての道をたどるだろうか。駅に急ぐ人は、今いる場所から駅までの道を探す。散歩を楽しみたい人なら、小さな公園や川にも目を向けるだろう。\n文章を読むときも、これと似ている。予定表で集合時刻を確かめるなら、必要な数字を探す。物語の気持ちの変化を追うなら、何気ない言葉を読み返すこともある。読み方は目的によって選べばよい。',
          '筆者の主張と、地図を例にした理由が伝わるように要約しよう。',
          '地図の例と、文章の読み方の共通点は何か。',
          '地図で駅への道を探す人と散歩を楽しむ人では、見る所が異なる。同じように文章でも、時刻の確認と心情の理解では注目する所が異なるため、目的に合う読み方を選ぶとよい。',
          '例の細部を省いて共通点を残し、最後を筆者の主張で結んだ。自分の感想と区別しよう。')
      ],
      8:[
        lesson('本の紹介を見直す','引用と意見',90,160,
          '読書会の記録を読むと、作品の主人公は町を去る前に「帰る場所は、これから作るよ」と語っている。場面の終わりには、主人公が古い家の鍵をポケットにしまう様子が描かれている。\n紹介文の下書きには「主人公は『もう二度と町に帰らない』と言い、過去を完全に捨てた」とある。下書きの書き手は、新しい場所で暮らす主人公の決意を伝えたいという。',
          '記録と合わない引用を直し、鍵の描写にも触れた紹介文を書こう。',
          '作品にある言葉と、自分が読み取った意味とを区別できているか。',
          '主人公は「帰る場所は、これから作るよ」と言う。新しい場所で自分の居場所を作る決意が伝わる。一方、古い家の鍵はポケットにしまっている。以前の暮らしとのつながりも残したいのではないか。',
          '引用は一字ずつ記録と照合する。「二度と帰らない」とまでは言い切らず、鍵から読み取ったことを自分の解釈として示した。'),
        lesson('貸し出しの記録','根拠を確かめる',90,165,
          '図書委員会は五月から、本の表紙を見せて並べる棚を作った。四月に図書室が開いたのは十日間で、貸し出しは百冊だった。五月は二十日間開き、貸し出しは百六十冊だった。\n委員長は「貸し出しが六十冊増えた。新しい棚のおかげだ」と報告したいと話す。別の委員は「今の数字だけで、棚の効果と言えるかな」と首をかしげた。',
          '月の合計と一日当たりの数を比べ、報告にどんな注意が必要か書こう。',
          '開いた日数の差をどう扱ったか。効果を判断するために何を調べたいか。',
          '月の合計は百冊から百六十冊に増えたが、一日当たりでは四月の十冊から五月の八冊に減った。開いた日数が違うので合計だけで棚の効果は決められない。棚に置いた本の貸し出しの変化も調べたい。',
          '合計と一日当たりで増減の向きが逆になる。数字の意味を区別し、減少まで棚のせいだと決めつけないようにした。')
      ],
      9:[
        lesson('声のない放送','表現の効果',110,185,
          '卒業式の日、放送室で最後の仕事をした。マイクを切るたび、機械の中から小さな音がした。三年間、その音は昼休みの終わりを知らせる合図だった。\n式のあと、後輩に部屋の鍵を渡した。後輩はいつもと同じようにマイクの音量を確かめ、原稿をそろえた。私は廊下で足を止めた。扉の向こうで、かちり、と音がした。もう私が合図を出す必要はない。\n窓を開けると、中庭から笑い声が上がった。今度は、あの音のあともそこにいていいのだ。',
          '「音」が前半と結末で果たす役割の違いを、語り手の立場の変化と結び付けて論じよう。',
          '前半の合図と、後半の「そこにいていい」という言葉に着目できたか。',
          '前半の音は、放送を担当する私にとって、昼休みを終わらせる責任と結び付いていた。鍵を渡した後、扉の外で同じ音を聞く私は、その責任を後輩に託したことを実感する。音の後にも笑い声を聞いていられる結末は、役目を離れた解放感を伝える。',
          '同じ音を別の場所で聞く構成に注目した。さびしさを中心に読む場合も、足を止める動作や結末との関係を説明しよう。'),
        lesson('朝の十分間','意見文',110,200,
          '学校では、朝の十分間を全校で読書に使う案が出ている。賛成の生徒は、家では落ち着いて読む時間がとれず、教室なら本を用意しやすいと言う。反対の生徒は、その時間に一日の予定を整理すると授業に集中できるので、使い方を選びたいと話す。\n図書委員は、試しに一週間、教室に本を置いた。何人かは毎日手に取ったが、机の上で予定表を開く人もいた。委員会は翌月に案を決める。',
          '朝の時間の使い方を提案しよう。反対の立場にも答え、試した後の確かめ方を入れること。',
          '異なる希望をどう受け止め、何をもとに提案を見直すか。',
          '朝の十分間は、読書か予定の整理を選べる静かな時間にしたい。家で読めない人には教室に本を用意し、授業の準備をしたい人には予定表を使えるようにする。一か月後に読書の機会が増えたか、授業の準備ができたかを別々に聞き、続け方を考えたい。',
          '二つの立場が求める利益を整理し、それぞれを確認する質問を考えた。全員読書を支持する場合も、準備時間への配慮を入れよう。')
      ],
      10:[
        lesson('案内文の責任','情報の編集',125,220,
          '文化祭の実行委員が、来場者向けの記事を作っている。下書きには「今年は待ち時間なし。どの会場にもすぐ入れます」とある。\n委員会の記録によると、昨年は午前中に講堂の入口で約二十分の列ができた。今年は入口を一か所から二か所に増やす。ただし、講堂内の座席数は変わらず、満席の場合は次の公演まで待つことになる。展示室は自由に見学できるが、混雑した場合に人数を制限することもある。\n初めて来場する人からは「公演を見たい。待つ必要があるなら、その時間に別の展示を回りたい」という希望が届いた。',
          '事実と見込みを区別し、来場者が予定を立てられる案内文に書き換えよう。',
          '昨年の事実を今年の確約に変えていないか。満席時に取れる行動が伝わるか。',
          '昨年は午前中、講堂の入口で約二十分の列ができました。今年は入口を二か所に増やしますが、座席数は昨年と同じです。満席の場合は次の公演をお待ちください。それまでの時間には、自由に見学できる展示室もご利用いただけます。ただし、混雑時には入室人数を制限する場合があります。',
          '増やしたのは入口で、座席数ではない。改善策の説明と、来場者に約束できることを分けた。'),
        lesson('消した一行','文学的な文章',135,225,
          '「あの橋を渡ったことがありますか」。私は手紙の最初にそう書いて、すぐに消した。祖父と私は、夏の夕方、何度もその橋を渡っている。知らないはずがない。\n先週、祖父から届いた葉書には、まっすぐな道路の写真が印刷されていた。橋のあった場所に道ができた、と短く書いてあった。写真の右端に、かすかに川が見えた。\n私はもう一度、同じ一行を書いた。今度は消さなかった。その下に、橋の真ん中で祖父がいつも立ち止まったこと、下をのぞき込むふりをして私の歩く速さに合わせてくれたことを書いた。封をする前に、私は葉書の川を指でたどった。',
          '同じ問いを初めは消し、後で残した理由を、葉書の描写と後に続く文から説明しよう。',
          '事実を尋ねる問いと、思い出を共有する呼びかけの違いを説明できるか。',
          '初めの私は、何度も一緒に渡った祖父に経験の有無を聞くのは不自然だと考えた。しかし葉書には、橋に代わる道とわずかな川しか写っていない。問いの後に、歩く速さを合わせてくれた祖父の姿を書き足すことで、その一行は、写真に残らない二人の時間を思い出してほしいという呼びかけになった。',
          '消した時と残した時の問いの働きを対比した。葉書に写るものと書き手が言葉で補うものをつなげた点に注目しよう。')
      ],
      11:[
        lesson('空いている椅子','論理的な文章',180,280,
          '市の学習室で、入口に近い十席だけが空いている。そこを通り過ぎるたびに私は、使われない机が場所を取っていると思っていた。奥の席を待つ列ができる日にも、この十席には誰も座ろうとしない。机を奥に移せば、待つ人を減らせる。そう考えるのは、当然のように思われた。\nところが、受付の人の話を聞いて、私は自分がいつも同じ時刻にここを訪れていたことに気付いた。夕方五時には、迎えを待つ子どもたちが入口の机に集まる。外から姿を確認できることが、子どもにも迎えに来る人にも都合がよいという。私が見た昼の空席は、夕方には選ばれる席だった。\nでは、時間ごとの利用者数を集めさえすれば、机の置き場所を決められるのか。数日間の記録では、入口の十席が使われる時間は、奥の十席の半分にも満たなかった。長く使われる席を増やすことを目的とするなら、私の最初の案には今も理由がある。けれども、短い時間でも迎えを安全に待てる場所を残すことを目的とするなら、同じ記録の重みは変わる。\n数字を集める前にも、集めた後にも、問う必要のあることがある。誰が、いつ、そこで何をできるようにするのか。その答えを言葉にして初めて、いま数えているものが目的に合うか、ほかに何を数えるべきかを検討できる。\n空席を数えるのは簡単だ。その席を失った人が代わりにどこへ行くかを知るには、実際に席を使う人の話に耳を傾けなければならない。',
          '筆者の考えが二段階で変化する過程を説明し、最後に「話に耳を傾ける」必要を述べた理由を論じよう。',
          '観察の時刻を広げることと、評価の目的を問い直すことの違いを説明できたか。',
          '筆者は初め、昼の空席を根拠に机を奥へ移そうと考える。夕方には迎えを待つ子どもが利用すると知り、限られた時間の観察を一日全体に当てはめていたと気付く。さらに、時間を広げて集計しても、長時間の利用と安全な待ち合わせのどちらを重視するかで判断が分かれると考える。利用時間だけでは、その席がなくなったときに代わりの場所があるかまでは分からない。そのため、使う人に直接事情を聞く必要がある。',
          '第二段落は観察の偏り、第三段落は評価の基準を扱う。二つを区別し、聞き取りでしか補えない情報を結論に置いた。'),
        lesson('書き込まれた地図','文学的な文章',180,285,
          '父が店を閉める日、壁からはがした地図を私に差し出した。「おまえの字、まだ読めるか」。青い線の脇に、細い鉛筆で「犬」と書いてあった。私は地図を裏返し、折り目に沿って小さく畳んだ。\n子どものころ、配達の車の助手席は私の指定席だった。右へ曲がる家、左へ曲がる家。父の言う通りに線を引き、目印を書き込んだ。ある角では白い犬が毎朝、塀に前足をかけていた。犬がいなくなった年、私は消しゴムを持って車に乗った。父は「そこはまだ曲がるから」と言って、文字を消させなかった。\nそれから父は一人で車を走らせるようになった。町には大きな道が通り、店の配達先も変わった。久しぶりに戻った私には、地図にある細い道のいくつかが、今も残っているのかさえ分からない。\n「もう使わないだろう」。私が地図をごみ袋の上に置くと、父は「ああ」と言って、店先の看板を外しに出ていった。袋の口を結ぼうとして、私は青い線の端に何かが書き足されていることに気付いた。父の太い字で「犬の先、二つ目」とある。その下には、さらに新しいらしい黒い字で「犬の先、三つ目」。\n外から、ねじを落としたと父が私を呼んだ。私は地図を広げてから、今度は「犬」の字が表に出るように畳み直した。両手を空けるために、それを上着の内側にしまい、店先へ出た。',
          '冒頭と結末で地図の畳み方が変わる意味を、父が書き加えた言葉に即して論じよう。父の心情を断定しすぎないこと。',
          '消えた犬と、残り続けた目印の違いを、語り手の行動の変化につなげたか。',
          '初めに地図を裏返した私は、鉛筆で書いた古い文字をすでに役目を終えたものとして扱っていた。だが、犬がいなくなり、私が同乗しなくなっても、父は「犬の先」と書き加えていた。目印が現実の町から消えても、二人で道をたどったときの言葉は父の配達を支えていたのだろう。最後にその字を表にして地図をしまう動作は、私が古い地図に、今も持ち帰りたい父とのつながりを見いだしたことを示す。',
          '父の言葉の反復と、語り手の二つの動作を結んだ。「両手を空けるため」という表向きの理由だけでは説明しにくい畳み直しに注目しよう。')
      ],
      12:[
        lesson('開館時間をどう決めるか','資料型小論文',290,450,
          '【提案】町の図書館は、追加の人件費をかけずに利用しやすい時間を増やそうとしている。現在の平日の開館時間は午前九時から午後六時までである。来年度から全ての平日を午前十一時から午後八時までに変更する案が出た。土日の時間は変えない。\n【試行記録】六月の火曜日四回だけ、提案どおりに時間をずらした。五月の通常の火曜日四回は、一日平均で午前九時から十一時までに三十人、午前十一時から午後六時までに百二十人が入館した。六月の試行日には、午前十一時から午後六時までに百十人、午後六時から八時までに五十人が入館した。いずれも入館した延べ人数で、同じ人が複数回来ればその都度数えている。六月には近くの高校で定期試験があった。\n【利用者の声】仕事帰りに立ち寄れるようになったという声が、試行日の夜に集まった。一方、午前中に子どもと本を選んでいた利用者からは、昼前には帰宅するため、変更後は来られないという意見が寄せられた。\n【運営条件】職員の勤務時間は増やせないが、曜日ごとに異なる時間を設定することはできる。次の試行に使える期間は三か月である。\n委員の一人は、夜の五十人は朝の三十人より多いから、すぐに全ての平日を変更してよいと主張した。別の委員は、来館できなかった人の希望は入館記録に残らないと指摘した。あなたは次の会合で、どの利用機会を重視するかも含めて提案することになった。',
          '全平日の変更に対する立場を示し、記録の数字と限界、異なる立場への応答を含めて次の三か月の試行方法を提案しよう。',
          '一日全体の数を比較したか。記録に表れない不利益と、試行後の判断基準も示したか。',
          '私は全ての平日の変更を保留し、三か月は火曜と木曜だけ開館を二時間遅らせる案を提案する。来館の総数を増やすことに加え、時間の都合で図書館を使えない人を減らしたいからだ。\n朝の三十人に対して夜は五十人だが、昼の入館者は十人減り、一日平均の合計は百五十人から百六十人への増加にとどまる。しかも火曜日だけの比較であり、試験前の需要や同じ人の再入館の影響を区別できない。\n夜の利用を望む人には週二日の機会を確保し、残る平日は親子が朝に利用できるようにする。期間の後半には遅く開ける曜日を入れ替え、同じ曜日の通常日と変更日を比べる。館外でも利用できなかった時間を尋ね、朝と夜それぞれの利用困難が減ったかを、入館者数とともに判断したい。',
          '朝と夜の差だけで決めず、一日の合計を出した。試験時期や延べ人数という限界に触れ、立場の違いを試行の設計に反映させている。'),
        lesson('記録に残らないもの','論説と反論',275,430,
          '【文章Ａ】ある町が、古い商店街の写真を公開した。撮影された年と位置をそろえて並べると、細い路地が広がり、川沿いに建物が増えていく様子がよく分かる。けれども、ひときわ人の多い写真を「いつもの町」と紹介してよいかは分からない。通りに旗が並び、店の前には特別な台が出ている。祭りの日を選んで撮った一枚かもしれない。\n撮影者は、レンズを向ける方向も、シャッターを切る瞬間も選ぶ。写真に写ったものを丹念に見ることは大切だが、その外側を想像し、撮影の事情を確かめることも同じくらい大切だ。記録は過去への入口であって、過去そのものではない。\n【文章Ｂ】町の展示を作るとき、私は写真の横に、通りで暮らした人の言葉を添えたいと提案した。ところが聞き取りをすると、ある人は「毎日ここで遊んだ」と話し、別の人は「荷車が危なくて、子どもは近づかなかった」と話す。二人が子どもだった年は近い。どちらか一方を選べば、展示はすっきりするだろう。\nしかし、店が開く前の朝と荷物の届く昼では、同じ道でも様子が違ったかもしれない。言葉の食い違いは、聞き手が時間帯を尋ねていなかったことに気付かせてくれた。私は二人にもう一度会う約束をした。\n【編集会議】展示の担当者は、解説欄が狭いため、説明が一つに定まる写真だけを選び、互いに異なる証言は載せない方が来場者に親切だと考えている。',
          '担当者の考えを評価し、文章Ａ・Ｂから具体例を一つずつ取り上げ、限られた展示スペースで採用できる編集方針を論じよう。',
          '相手の利点を認めた上で、確かめた事実と未確認の推測を分ける方法を示したか。',
          '説明を絞れば短時間で読みやすくなる点には賛成だ。しかし、解釈が一つに定まらないという理由だけで資料を外すと、町の多様な姿を見落とす。\n文章Ａでは、人通りの多い写真に旗や特別な台が写る。にぎわいは見て取れるが、それが日常だったか、祭りの日だったかは写真だけでは決まらない。文章Ｂでは、子どもが道で遊んだかどうかについての異なる証言が、時間帯を改めて尋ねるきっかけになった。違いを残すことで新しい問いが生まれたのだ。\nそこで写真の下には、写っている事物と確認済みの年代だけを記す。その横に短い二つの証言を並べ、時間帯は調査中だと明記する。詳しい聞き取りは別紙にまとめれば、読みやすさを保ちながら、何がまだ分からないかも伝えられる。',
          '資料の内容を並べるだけでなく、違いを残す利点を編集方針に結び付けた。祭りや時間帯の説明は仮説として扱っている。')
      ]
    };
    return this._writingLessons[grade]||[];
  }
  writingLength(text){
    return Array.from(text.replace(/\s/g,'')).length;
  }
  writingFeedback(grade,lesson,value){
    const young=grade<=3,n=this.writingLength(value),notes=[];
    if(!value.trim())return notes;
    if(n<lesson.min)notes.push(young?'もう ひとつ、ようすを くわしく かけるかな？':
      '目安より短めです。考えを支える具体例や、理由を補えるか読み返そう。');
    if(n>lesson.max)notes.push(young?'おなじ ことを くりかえして いないかな？':
      '目安より長めです。繰り返しや、問いに関係のない説明がないか確かめよう。');
    const marks=this.readingPunctuation(value);
    if(!marks)notes.push(young?'かぎかっこを ひらいたら、さいごに とじよう。':
      'かぎかっこの向きや、閉じ忘れがないか確かめよう。');
    else if(!/[。！？!?」』]$/u.test(value.trim()))notes.push(young?'ぶんの おわりに「。」を つけたかな？':
      '文の終わりに句点などが必要か確かめよう。');
    if(grade===2&&marks&&marks.stops.length<2)notes.push('はじめと あとを、べつの ぶんに わけて みよう。');
    if(grade===2&&/(はじめ|あさがお|こおり|木曜日に|月曜日に)\s*わ(?=\s|、|小さ|大き)/u.test(value))
      notes.push('「わ」と よむ じょしを 書いた ところを みよう。どの じを つかうかな？');
    if(grade===3&&lesson.genre==='会話を 書く'&&marks&&marks.quotes.length<2)
      notes.push('ふたりの ことばを ひとつずつ「 」で かこんだかな？');
    if(grade>=7&&marks?.quotes.length){
      const source=lesson.text.replace(/\s/g,'');
      if(marks.quotes.some(({open,close})=>!source.includes(value.slice(open+1,close).replace(/\s/g,''))))
        notes.push('本文と同じ形で見つからない「 」があります。引用なら、原文と一字ずつ照らし合わせよう。');
    }
    return notes;
  }
  observationPicture(plant,later){
    const e=React.createElement;
    const label=plant?(later?'木曜日。みどりの はが 二まい ひらいたよ。':'月曜日。土から 小さな めが 出たよ。'):
      (later?'小さく なった こおりの まわりに 水が あるよ。':'白い おさらの 上に 大きな 四角の こおりが あるよ。');
    const path=(d,fill,stroke='none',width=2)=>e('path',{d,fill,stroke,strokeWidth:width,strokeLinecap:'round',strokeLinejoin:'round'});
    const leaf=direction=>e('g',{transform:'translate(120 84) scale('+direction+' 1)'},
      path('M0 0 C-15 -15 4 -41 22 -28 C28 -51 62 -47 74 -41 C70 -9 43 18 17 9 Q8 7 0 0Z','#64bb58','#22663b'),
      path('M0 0 Q28 -6 67 -37 M23 -8 L21 -22 M31 -13 L46 -10 M45 -22 L45 -34','none','#277547'));
    const stem=plant?e('g',null,
      path('M0 125 Q44 115 106 122 Q183 130 240 117 V180 H0Z','#976044'),
      path('M0 147 Q58 144 111 155 Q163 168 240 141 V180 H0Z','#704630'),
      ...[29,66,99,137,178,215].map((x,i)=>e('ellipse',{key:x,cx:x,cy:i%2?157:136,rx:6,ry:3,fill:'#dbab77'})),
      later?e('g',null,path('M120 125 Q113 103 120 84','none','#31793b',7),leaf(-1),leaf(1)):
        e('g',null,path('M120 125 Q116 110 125 105','none','#357744',5),
          path('M124 106 Q109 80 145 90 Q140 108 124 106Z','#9dcc5b','#357744'))):null;
    const ice=plant?null:e('g',null,
      e('ellipse',{cx:120,cy:132,rx:109,ry:32,fill:'#c5d8e5'}),
      e('ellipse',{cx:120,cy:125,rx:109,ry:34,fill:'#fff',stroke:'#96b2cb',strokeWidth:2}),
      e('ellipse',{cx:120,cy:125,rx:88,ry:22,fill:'#f6f8fb',stroke:'#d4e1ee',strokeWidth:2}),
      later?path('M45 128 Q40 118 79 116 Q102 102 138 113 Q174 109 194 124 Q195 135 161 133 Q140 148 99 135 Q53 140 45 128Z','#99dffc','#3396b9'):null,
      e('g',{transform:'translate(120 131) scale('+(later?0.48:1)+')'},
        path('M-57 0 V-87 L-28 -106 H55 V-19 L28 0Z','#bcf3ff','#3d90af'),
        path('M28 0 V-87 L55 -106 V-19Z','#66c2ec','#3d90af'),
        path('M-57 -87 H28 L55 -106 H-28Z','#edfcff','#3d90af'),
        path('M-44 -64 V-75 H-25 M-36 -15 L8 -63 M-10 -17 L12 -41','none','#fff',5)));
    return e('svg',{viewBox:'0 0 240 180',role:'img','aria-label':label,'data-observation':later?'after':'before',
      style:{display:'block',width:'100%',maxWidth:290,margin:'auto',background:plant?'#e4f7ff':'#e9f2fc',borderRadius:14}},
      stem,ice);
  }
  observationNotebook(index,draft,save,rich,button){
    const e=React.createElement,plant=index===0,times=plant?['月曜日','木曜日']:['はじめ','しばらく して'];
    const facts=plant?[
      ['いろ','土は ちゃいろ','はの いろは みどり'],
      ['かたち','小さな め','ハートの ような は'],
      ['かわり方','くきが のびた','はが 二まい ひらいた']
    ]:[
      ['いろ','おさらは 白い','えの こおりは うすい あお'],
      ['かたち','四角の こおり','ひろがった 水'],
      ['かわり方','こおりが 小さく なった','まわりに 水が できた']
    ];
    const selected=draft.observed||[];
    return e('div',{style:{display:'grid',gap:10}},
      e('strong',null,'えを くらべて、みつけた ことを えらぼう。'),
      e('div',{style:{display:'grid',gridTemplateColumns:'repeat(2,minmax(0,1fr))',gap:10}},
        ...times.map((time,i)=>e('div',{key:i,style:{textAlign:'center'}},rich(time),this.observationPicture(plant,i===1)))),
      ...facts.map(([group,...terms],row)=>e('div',{key:row,className:'kt-study-actions'},
        e('strong',null,rich(group)),...terms.map((term,col)=>{
          const chosen=selected.includes(term);
          return button((chosen?'✓ ':'')+term,()=>save({observed:chosen?selected.filter(t=>t!==term):[...selected,term]}),
            {key:col,className:chosen?'kt-study-main':'','aria-pressed':chosen,'data-observation-choice':2*row+col});
        }))),
      e('div',{role:'status','data-observation-notes':true,style:{background:'#fff5ca',padding:12,borderRadius:12}},
        e('strong',null,'かんさつ メモ　'),selected.length?rich(selected.join(' ／ ')):'えらんだ ことばが ここに でるよ。'),
      e('label',{style:{display:'grid',gap:5}},'ほかに みつけた こと',
        e('input',{type:'text',value:draft.memo,maxLength:100,'data-writing-memo':true,onChange:event=>save({memo:event.currentTarget.value})})));
  }
  observationRepair(index,draft,save,rich,button){
    const e=React.createElement;
    const first=index===0?' 小さな めでした':' 大きな こおりでした';
    const next=index===0?'木曜日に はが ひらきました。':'あとで 水が できました。';
    const particle=draft.particle||'わ',mark=draft.mark||'、';
    const sentence=(a,b)=>'はじめ'+a+first+b+next;
    return e('section',{className:'kt-study-panel'},
      e('h2',null,'れんしゅう　じょしと しるしを なおそう'),
      e('p',null,rich('「わ」と よむ じょしを えらぼう。二つの 文に わけよう。')),
      e('p',null,'なおす まえ　',rich(sentence('わ','、'))),
      e('div',{className:'kt-study-actions'},
        ...['は','わ','、','。'].map((choice,i)=>{
          const selected=choice===(i<2?particle:mark);
          return button(choice,()=>save(i<2?{particle:choice}:{mark:choice}),{key:i,
            'aria-pressed':selected,'data-writing-repair':choice,className:selected?'kt-study-main':''});
        })),
      e('p',{role:'status','data-writing-comparison':true},'いま　',rich(sentence(particle,mark))),
      e('p',null,rich(particle==='わ'?'「わ」と よんでも、じょしは ちがう じで 書くよ。':
        mark==='、'?'「、」では 文が つづくよ。ひとつめの 文を おわらせよう。':
          '「は」は「わ」と よむね。「。」で 文が おわるよ。まえと いまを こえに 出して くらべよう。')));
  }
  writingInterview(index,draft,save,button){
    const e=React.createElement,questions=index===0?[
      '学習室の入口の席を残しますか。重視することを一つ挙げ、30秒を目安に立場を説明してください。',
      '別の委員は、利用時間の長さを最優先にすべきだと言います。この意見の利点と限界をどう考えますか。',
      '当事者に一問だけ質問できます。何を誰に聞き、その答えで自分の提案をどう見直しますか。'
    ]:[
      '「私」が地図を畳み直した理由を、本文の言葉を一つ引用して30秒で説明してください。',
      '「ただ両手を空けたかっただけ」という読み方に対して、あなたはどの描写からどう答えますか。',
      '父が書き足した言葉がなかったら、結末の受け取り方はどう変わりますか。'
    ];
    const answers=draft.answers||[],step=draft.interviewStep??-1;
    const field=(key,label,example)=>e('label',{style:{display:'grid',gap:4},key},label,
      e('textarea',{rows:2,maxLength:600,placeholder:example,value:draft[key]||'',['data-writing-'+key]:true,
        onChange:event=>save({[key]:event.currentTarget.value})}));
    const change=to=>save({interviewStep:to});
    return e(React.Fragment,null,
      e('strong',null,'考えを整理するメモ（任意）'),
      e('div',{className:'kt-study-config'},
        field('claim','主張','自分の考えを一文で'),
        field('memo','根拠','何段落のどの表現からそう考えたか'),
        field('counter','反論','別の立場からの疑問や解釈'),
        field('reply','反論への応答','相手の指摘を認めた上で何を言えるか')),
      e('div',{style:{display:'grid',gap:10,background:'#f1f7fc',borderRadius:12,padding:14}},
        e('strong',null,'面接練習　本文について答える'),
        step<0?e(React.Fragment,null,
          e('p',null,'面接官の質問に声に出して答え、話した要点を記録します。録音はしません。'),
          button('面接練習を始める',()=>change(0),{'data-writing-interview':'start'})):
        step<questions.length?e(React.Fragment,null,
          e('strong',{role:'status'},'質問 '+(step+1)+' / '+questions.length+'　'+questions[step]),
          step>0?e('p',null,'前の回答　'+answers[step-1]):null,
          e('label',{style:{display:'grid',gap:4}},'話した要点',
            e('textarea',{rows:3,maxLength:600,value:answers[step]||'','data-writing-response':step,
              onChange:event=>{const next=answers.slice();next[step]=event.currentTarget.value;save({answers:next});}})),
          e('div',{className:'kt-study-actions'},
            button(step===0?'練習を閉じる':'前の質問',()=>change(step-1),{'data-writing-interview':'back'}),
            button(step+1===questions.length?'回答を振り返る':'次の質問',()=>change(step+1),
              {'data-writing-interview':'next',disabled:!answers[step]?.trim(),className:'kt-study-main'}))):
        e(React.Fragment,null,...questions.map((question,i)=>e('div',{key:i},
          e('strong',null,question),e('p',{style:{whiteSpace:'pre-wrap'}},answers[i]))),
          e('p',null,'一問目の主張と二問目の応答に矛盾はありますか。三問目で気付いた点を原稿にも反映しましょう。'),
          button('もう一度答える',()=>change(0),{'data-writing-interview':'again'}))));
  }
  writingStudioView(grade){
    const e=React.createElement,lessons=this.writingStudioLessons(grade);
    if(!lessons.length)return null;
    const young=grade<=3,rich=text=>this.gradeText(grade,text),raw=this.state.studioData;
    const data=raw?.writingGrade===grade?raw:{writingGrade:grade,index:0,drafts:{}};
    const index=data.index,lesson=lessons[index];
    const draft=data.drafts[index]||{value:'',memo:'',first:'',phase:'draft',marked:[]};
    const update=patch=>{
      if(this.state.screen==='studio'&&this.state.studioMode==='writing'&&this.state.studioData===raw)
        this.setStudioData({...data,...patch});
    };
    const save=patch=>update({drafts:{...data.drafts,[index]:{...draft,...patch}}});
    const button=(label,fn,props={})=>e('button',{type:'button',onClick:fn,...props},rich(label));
    const panel={className:'kt-study-panel'},textStyle={whiteSpace:'pre-wrap',lineHeight:1.95,overflowWrap:'anywhere'};
    const tabs=e('div',{className:'kt-study-actions'},...lessons.map((item,i)=>
      button((i+1)+'　'+item.title,()=>update({index:i}),{key:i,'aria-pressed':i===index,
        className:i===index?'kt-study-main':'','data-writing-topic':i})));
    const paragraphs=lesson.text.split('\n');
    const reading=e('section',panel,
      e('h2',null,rich(lesson.genre+'　'+lesson.title)),
      grade>=7?e('small',null,rich('練習用の創作です。段落の番号を選ぶと、根拠の目印を付けたり外したりできます。')):null,
      grade===2?this.observationNotebook(index,draft,save,rich,button):null,
      grade===2?e('details',null,e('summary',null,'えを ことばでも みる'),
        ...paragraphs.map((t,i)=>e('p',{key:i},rich(t)))):null,
      ...(grade===2?[]:paragraphs).map((paragraph,i)=>{
        if(grade<7)return e('p',{key:i,style:textStyle},rich(paragraph));
        const marked=draft.marked.includes(i);
        return e('div',{key:i,style:{display:'grid',gridTemplateColumns:'auto minmax(0,1fr)',gap:10,
          alignItems:'start',background:marked?'#fff3cf':'#fff',borderRadius:10,padding:6}},
          button(String(i+1),()=>save({marked:marked?draft.marked.filter(k=>k!==i):[...draft.marked,i]}),
            {'aria-pressed':marked,'aria-label':(i+1)+'段落目の目印',className:marked?'kt-study-main':'','data-writing-mark':i}),
          e('p',{style:textStyle},rich(paragraph)));
      }),
      e('strong',{style:{background:'#e9f4fa',color:'#154e6d',padding:12,borderRadius:10}},rich(lesson.task)),
      grade===11?this.writingInterview(index,draft,save,button):grade>=7?e('label',{style:{display:'grid',gap:6}},
        rich('根拠のメモ（任意）'),e('textarea',{rows:2,maxLength:600,value:draft.memo,
          'data-writing-memo':true,placeholder:'本文のどこから、何を読み取ったか',
          onChange:event=>save({memo:event.currentTarget.value})})):null);
    const compared=draft.phase!=='draft',final=draft.phase==='finished';
    const piece=(title,value)=>e('div',null,e('strong',null,rich(title)),
      e('p',{style:{...textStyle,padding:12,background:'#f1f6fa',borderRadius:10}},value));
    const model=compared?e('section',{...panel,'data-writing-example':true},
      e('h2',null,rich(young?'おてほんと くらべよう':'見本と比べよう')),
      piece(young?'さいしょの ぶん':'初稿',draft.first),
      piece(young?'おてほん':'解答例',rich(lesson.example)),
      e('p',null,rich(lesson.comment)),
      e('strong',null,rich(lesson.check))):null;
    const n=this.writingLength(draft.value);
    const ready=/[\p{L}\p{N}]/u.test(draft.value);
    const notes=this.writingFeedback(grade,lesson,draft.value);
    const caption=young?(compared?'もういちど かこう':'じぶんで かこう'):(compared?'表現を見直す':'自分の言葉で書く');
    const edit=e('section',panel,
      e('h2',null,rich(caption)),
      !compared?e('p',null,rich(lesson.check)):null,
      e('label',{style:{display:'grid',gap:6}},
        rich(young?'きみの ぶん':'解答欄'),
        e('textarea',{'data-writing-input':true,value:draft.value,rows:grade>=10?9:young?3:5,
          style:{width:'100%',lineHeight:1.8,resize:'vertical'},maxLength:2000,
          placeholder:young?'ここに かこう':'本文と問いを読み、自分の言葉で書こう',
          onChange:event=>save({value:event.currentTarget.value})})),
      e('div',{'data-writing-count':n},rich(n+(young?'じ　めやす ':'字　目安 ')+lesson.min+'〜'+lesson.max+
        (young?'じ（あきは かぞえないよ）':'字（空白・改行を除く）'))),
      e('small',null,rich(young?'この がめんを でると、ぶんは きえるよ。':'この画面を離れると、書いた文とメモは消えます。')),
      ...notes.map((note,i)=>e('p',{key:i,style:{color:'#794500'}},rich(note))),
      e('div',{className:'kt-study-actions'},
        button(compared?(young?'ふたつの ぶんを みる':'書き直す前後を比べる'):(young?'おてほんと くらべる':'見本と比べて推敲する'),
          ()=>{if(ready)save(compared?{phase:'finished'}:{first:draft.value,phase:'revise'});},
          {disabled:!ready,className:'kt-study-main','data-writing-advance':true})));
    const finish=final?e('section',{...panel,'data-writing-finished':true},
      e('h2',null,rich(young?'ふたつの ぶんを くらべよう':'推敲の振り返り')),
      e('div',{className:'kt-study-config'},piece(young?'さいしょの ぶん':'初稿',draft.first),
        piece(young?'いまの ぶん':'今の原稿',draft.value)),
      e('p',null,rich(draft.first===draft.value?
        (young?'かえずに のこしたい ことばは どれかな？':'残したい表現を一つ選んで、その理由を説明しよう。'):
        (young?'どこを かえると、わかりやすく なったかな？':'どの表現を変えたことで、読み手に何が伝わりやすくなったか考えよう。'))),
      e('strong',null,rich(lesson.check)),
      button(young?'もういちど なおす':'もう一度見直す',()=>save({phase:'revise'}),{'data-writing-edit':true})):null;
    return e(React.Fragment,null,tabs,reading,final?finish:model,
      grade===2&&compared&&!final?this.observationRepair(index,draft,save,rich,button):null,final?null:edit);
  }
""";
}
