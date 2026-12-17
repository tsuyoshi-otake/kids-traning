namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // A cue and a response form one conversation. Slashes mark sense groups
    // for shadowing and are never sent to the speech engine.
    private const string EnglishSpeakingLessons = """
  englishSpeakingLessons(grade){
    if(!this._speakingLessons)this._speakingLessons=[
      [
        ['Hello!','こんにちは！','Hi!','こんにちは！','Hi の はじめに、くちから ふっと いきを だそう。'],
        ['What color is it?','なにいろ？','Red.','あかだよ。','Red の はじめは くちびるを すこし まるく。したの さきは うえに つけないよ。'],
        ['Is it a cat?','ねこかな？','Yes!','そうだよ！','Yes の さいごは「ス」と いわず、いきだけを すっと だそう。'],
        ['An apple?','りんご、いる？','Yes, please.','うん、おねがい。','please は くちびるを とじて ひらき、すぐ したの さきを うえの はの うしろに つけよう。']
      ],
      [
        ['Thank you!','ありがとう！',"You're welcome.",'どういたしまして。','welcome の はじめは くちを まるく すぼめてから ひらくよ。'],
        ['How many?','いくつ？','Three.','みっつ。','Three の はじめは、したの さきを すこし はの あいだに だして、いきを ふこう。'],
        ['Big or small?','おおきい？ ちいさい？','Big!','おおきい！','Big の はじめは、くちびるを とじて こえと いっしょに ひらこう。'],
        ['Milk or juice?','ミルク？ ジュース？','Milk, please.','ミルクを おねがい。','Milk は くちを とじて「ん」と ひびかせてから ひらこう。']
      ],
      [
        ["What's your name?",'なまえは？',"I'm Emi.",'えみです。',"I'm の おわりで くちびるを とじて、Emi で ひらこう。"],
        ['How are you?','げんき？',"I'm fine, thanks.",'げんきだよ、ありがとう。','fine の f は、うえの はを したくちびるに そえて、いきを ふこう。'],
        ['What do you like?','なにが すき？','I like cats.','ねこが すき。','cats の さいごは、みじかく「ツ」の いきを だそう。'],
        ['What color do you like?','なにいろが すき？','I like blue.','あおが すき。','blue の b と l の あいだに「ウ」を いれずに つなごう。']
      ],
      [
        ["How's the weather?",'てんきは どう？',"It's sunny.",'はれているよ。','sunny の はじめを つよく、うしろを かるく よもう。'],
        ['What time is it?','なんじ？',"It's five o'clock.",'5じだよ。','five の v は、うえの はを したくちびるに そえて こえを だそう。'],
        ['Where is the library?','としょしつは どこ？','Go straight / and turn left.','まっすぐ いって、ひだりに まがってね。','left の l は、したの さきを うえの はの うしろに つけよう。'],
        ['What do you want?','なにが ほしい？','Two pencils, please.','えんぴつを 2ほん、おねがい。','pencils の さいごは、のどを ふるわせて z の おとを だそう。']
      ],
      [
        ['Can you swim?','泳げますか。','Yes, I can. / I can swim fast.','はい。速く泳げます。','答えの最初の can は強く、次の can は短くして swim を強く言おう。'],
        ['What do you study on Tuesday?','火曜日に何を勉強しますか。','We study math / and music.','算数と音楽を勉強します。','math の最後は、舌先を歯の間に軽く出して、息を通そう。'],
        ['What would you like?','何にしますか。',"I'd like / a rice ball, please.",'おにぎりを一つください。','rice の r は舌先を上につけず、ball の l で上の歯の後ろにつけよう。'],
        ['Do you play baseball?','野球をしますか。',"No, I don't. / I play tennis.",'いいえ。テニスをします。','play は p の後すぐに舌先を上の歯の後ろにつけよう。間に母音を入れないよ。']
      ],
      [
        ['What did you do on Sunday?','日曜日に何をしましたか。','I played soccer / with my friends.','友だちとサッカーをしました。','played の最後は短い d の音。次の soccer とつなごう。'],
        ['What do you want to be?','何になりたいですか。','I want to be a vet / because I love animals.','動物が好きなので獣医になりたいです。','vet の v は、上の歯を下くちびるに軽く当てて声を出そう。'],
        ['What can we do here?','ここでは何ができますか。','You can see the lake / from this park.','この公園から湖が見えます。','lake と park を強く、間の from this は短く言おう。'],
        ['How was your trip?','旅行はどうでしたか。','It was great! / I saw a whale.','最高でした。クジラを見ました。','saw と a の間で息を止めず、ひと続きに言おう。']
      ],
      [
        ['How do you get to school?','どうやって学校に行きますか。','I usually walk, / but today I took the bus.','ふだんは歩きますが、今日はバスに乗りました。','walk と bus の対比を強く。but の前で一拍おこう。'],
        ['Whose notebook is this?','これはだれのノートですか。',"It's mine. / Thanks for finding it.",'私のです。見つけてくれてありがとう。','finding の最後と it の最初を、息を切らずに続けよう。'],
        ['What is your brother doing?','お兄さんは何をしていますか。',"He's reading a book / in his room.",'自分の部屋で本を読んでいます。','reading の最後は舌の奥で鼻に響かせよう。g の後に母音を足さないよ。'],
        ['Can you help me after school?','放課後に手伝ってくれますか。',"Sure. / Where should we meet?",'いいですよ。どこで会いましょうか。','Where を強く始め、疑問詞で始まる質問の最後の meet で声を下げよう。']
      ],
      [
        ['Which bag do you prefer?','どちらのかばんが好きですか。','I prefer the blue one / because it is lighter.','軽いので青い方が好きです。','prefer は後半に強勢を置き、lighter は最初を強く読もう。'],
        ['What were you doing when I called?','私が電話したとき何をしていましたか。','I was cooking dinner / with my sister.','姉と夕食を作っていました。','was を短く、動作を伝える cooking の最初を強く言おう。'],
        ['What if it rains tomorrow?','明日雨ならどうしますか。',"If it rains, / we'll practice indoors.",'雨なら屋内で練習します。','If の最後の f から it の i へ、息を切らさずにつなごう。'],
        ['Would you like to join us?','一緒に参加しませんか。',"I'd love to, / but I have to study.",'ぜひ参加したいのですが、勉強しなければなりません。','have to の v は、後ろの t につられて f に近い音になるのを聞いてみよう。']
      ],
      [
        ['Have you ever made bread?','パンを作ったことはありますか。','Yes, I have. / I made some last weekend.','はい。先週末に作りました。','最初の have は短くせずはっきり。後半は last weekend を目立たせよう。'],
        ['Has the train left yet?','列車はもう出ましたか。',"No, it hasn't. / We still have five minutes.",'いいえ。まだ5分あります。',"hasn't の z は声を響かせて、否定を表す最後の nt まで言おう。"],
        ['Who made this bowl?','この器を作ったのはだれですか。','It was made / by a local artist.','地元の芸術家が作りました。','by a は一息に。artist の最初の音に強勢を置こう。'],
        ['What would you do in my place?','私の立場ならどうしますか。','If I were you, / I would ask for advice.','私なら助言を求めます。','If I をつなぎ、advice の後半を強く読もう。最後は息だけの s だよ。']
      ],
      [
        ['When should we arrive?','何時に到着すべきですか。','The tour starts at nine, / so we should arrive / ten minutes early.','見学は9時開始なので、10分前には着くべきです。','starts at は語末の ts に at をつなげ、時刻の nine と余裕の ten を強調しよう。'],
        ['Why did you choose this course?','この講座を選んだ理由は何ですか。','I chose it / because I wanted to learn / how to tell stories.','物語の伝え方を学びたくて選びました。','chose の語末は声のある z。続く it と切らずに発音しよう。'],
        ['Could you explain that again?','もう一度説明してもらえますか。','Of course. / Let me give you / a simple example.','もちろんです。簡単な例を挙げましょう。','example は第2音節を強く。最初の母音を短くして強弱を作ろう。'],
        ['Is the library open on Sundays?','図書館は日曜日に開いていますか。','It used to be, / but now it closes / every Sunday.','以前は開いていましたが、今は毎週日曜に閉まります。','used to の s は息だけで短く発音し、今との対比を示す now を強調しよう。']
      ],
      [
        ['How can we reduce waste?','ごみを減らすにはどうすればよいですか。','Instead of buying bottles, / we could install / a water fountain.','ボトルを買う代わりに、給水機を設置するのはどうでしょう。','Instead of の d と弱い of をつなぎ、提案の中心の water fountain を際立たせよう。'],
        ['What did the survey reveal?','調査から何が分かりましたか。','Although most students agreed, / a few raised concerns / about the cost.','大半の生徒は賛成しましたが、費用を心配する声も少しありました。','most と a few の対比を音で示し、concerns は後半を強く発音しよう。'],
        ['Can you meet the deadline?','締め切りに間に合いますか。','I should be able to / if I get the figures / by Friday.','金曜までに数値が届けば間に合うはずです。','able to の to は弱く、条件の期限を示す Friday の最初を強調しよう。'],
        ['How would you summarize the story?','物語をどう要約しますか。',"It's about a girl / who learns to trust others / after a difficult journey.",'困難な旅を経て人を信頼することを学ぶ少女の話です。','trust others の t と母音をつなぎ、journey の最初に強勢を置こう。']
      ],
      [
        ['Is that enough evidence?','その根拠だけで十分ですか。','The results look promising, / but we need a larger sample / before drawing conclusions.','結果は有望ですが、結論を出すにはより大きな標本が必要です。','but の前で一拍おき、必要条件の larger sample を強く。conclusions は第2音節が中心。'],
        ['How would you respond to that objection?','その反論にはどう応じますか。','I see your point, / but the long-term benefits / may outweigh the initial cost.','ご指摘は分かりますが、長期の利益が初期費用を上回るかもしれません。','前半はやわらかく区切り、outweigh の後半を強く読んで主張を示そう。'],
        ['What might have changed the outcome?','何があれば結果が変わったでしょうか。','Had we shared the data earlier, / we might have avoided / the delay.','もっと早くデータを共有していれば、遅れを防げたかもしれません。','might have の have は短く弱め、avoided の第2音節を強く発音しよう。'],
        ['What should the committee do next?','委員会は次に何をすべきですか。','Before reaching a decision, / the committee should consult / those most affected.','決定する前に、最も影響を受ける人たちの意見を聞くべきです。','committee と consult はそれぞれ第2音節を強く。最後の affected も真ん中に強勢を置こう。']
      ]
    ];
    return this._speakingLessons[grade-1]||this._speakingLessons[0];
  }
""";
}
