namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildEnglishQuestionScript()
    {
        return """
  pickEigo(p){
    const stage=this.topicStage(p,'eigo'),Q=[];
    const pick=items=>items[this.rand(0,items.length-1)];
    // Lists that mix kinds give the kind that a lesson example or a similar question asks for.
    const pickKind=items=>{const wanted=this.practiceCandidates(p,items,([skill])=>({topic:'eigo',skill}));return pick(wanted.length?wanted:items);};
    const mc=(skill,pr,ans,pool,ex,speak,activity)=>({
      topic:'eigo',mode:'choices',skill,prompt:pr,answer:ans,choices:this.pick4(ans,pool),
      explanation:ex,speakChoices:!!speak,activityPrompt:activity||''
    });
    const wq=(skill,words,activity)=>{
      const [english,japanese]=pick(words),others=this.shuffle(words.filter(x=>x[0]!==english)).slice(0,3);
      if(Math.random()<0.5)return mc(skill,'英語「'+english+'」の いみは？',japanese,others.map(x=>x[1]),'「'+english+'」は 「'+japanese+'」だよ。',false,activity);
      return mc(skill,'「'+japanese+'」を 英語で いうと？',english,others.map(x=>x[0]),'「'+japanese+'」は 英語で 「'+english+'」。',true,activity);
    };
    const C=[['red','あか'],['blue','あお'],['yellow','きいろ'],['green','みどり'],['black','くろ'],['white','しろ'],['pink','ピンク'],['orange','オレンジいろ'],['purple','むらさき'],['brown','ちゃいろ']];
    const NUM=[['one','1'],['two','2'],['three','3'],['four','4'],['five','5'],['six','6'],['seven','7'],['eight','8'],['nine','9'],['ten','10']];
    Q.push(()=>wq('color-word',C,'活動：まわりの ものを 1つ えらび、色を 英語で 言おう。'));
    Q.push(()=>wq('number-word',NUM,'活動：ゆびを おりながら、英語で 1から 10まで 数えよう。'));
    if(stage>=2){
      const groups=[
        ['animal-word',[['dog','いぬ'],['cat','ねこ'],['bird','とり'],['fish','さかな'],['rabbit','うさぎ'],['monkey','さる'],['bear','くま'],['horse','うま']]],
        ['food-word',[['apple','りんご'],['banana','バナナ'],['milk','ぎゅうにゅう'],['egg','たまご'],['rice','ごはん']]],
        ['item-word',[['book','本'],['pen','ペン'],['bag','かばん'],['cap','ぼうし'],['ball','ボール'],['pencil','えんぴつ']]],
        ['body-word',[['hand','て'],['eye','め'],['ear','みみ'],['mouth','くち'],['nose','はな'],['foot','あし']]]
      ];
      Q.push(()=>wq(...pickKind(groups),'活動：ことばの 絵を かいて、英語で 言おう。'));
      Q.push(()=>wq(...pickKind(groups),'活動：えらんだ ことばと べつの ことばを 1つずつ 英語で 言おう。'));
    }
    if(stage>=3){
      const greetings=[
        ['greet-scene','あさ 会ったときの あいさつは？','Good morning.',['Good night.','Thank you.','Goodbye.'],'あさの あいさつは Good morning. だよ。'],
        ['greet-scene','ねる まえの あいさつは？','Good night.',['Good morning.','Hello.','Thank you.'],'ねる まえは Good night. だよ。'],
        ['courtesy','「ありがとう」を 英語で いうと？','Thank you.',['Sorry.','Hello.','Goodbye.'],'ありがとうは Thank you. だよ。'],
        ['greet-scene','わかれる ときの あいさつは？','Goodbye.',['Hello.','Good morning.','Thank you.'],'わかれる ときは Goodbye. だよ。'],
        ['greet-scene','「こんにちは」に あたる あいさつは？','Hello.',['Goodbye.','Good night.','Sorry.'],'こんにちはは Hello. だよ。'],
        ['ask-profile','なまえを きく いいかたは？','What is your name?',['How are you?','How old are you?','What color do you like?'],'なまえを きくときは What is your name? だよ。'],
        ['ask-profile','「げんきですか」と きく いいかたは？','How are you?',['What is your name?','Good night.','See you.'],'げんきかどうかは How are you? と きくよ。'],
        ['greet-scene','夕方、いっしょに 遊んだ 友だちに「またね」と いうには？','See you.',['Hello.','Good morning.','Thank you.'],'See you. は また 会いたい 友だちと わかれる ときの あいさつだよ。'],
        ['courtesy','「ごめんなさい」を 英語で いうと？','Sorry.',['Hello.','Thank you.','See you.'],'あやまる ときは Sorry. だね。おれいを いう ときと つかいわけよう。'],
        ['ask-profile','「なんさいですか」と きく いいかたは？','How old are you?',['How are you?','What is your name?','What color do you like?'],'年を きく ときは How old で はじめるよ。How are you? は げんきか どうかを きくよ。']
      ];
      Q.push(()=>mc(...pickKind(greetings),true,'活動：家の人と役を交代しながら、あいさつと名前をたずねる会話をしよう。'));
    }
    if(stage>=4){
      const phrases=[
        ['say-like',[['I like apples.','わたしは りんごが すきです。'],['I like bananas.','わたしは バナナが すきです。'],['I like cats.','わたしは ねこが すきです。'],['I like blue.','わたしは あおが すきです。']]],
        ['say-have',[['I have a dog.','わたしは いぬを かっています。'],['I have a cat.','わたしは ねこを かっています。'],['I have a ball.','わたしは ボールを もっています。'],['I have a pen.','わたしは ペンを もっています。']]],
        ['say-mine',[['This is my book.','これは わたしの 本です。'],['This is my cap.','これは わたしの ぼうしです。'],['This is my pencil.','これは わたしの えんぴつです。'],['This is my ball.','これは わたしの ボールです。']]],
        ['say-can',[['I can swim.','わたしは およげます。'],['I can jump.','わたしは ジャンプできます。'],['I can sing.','わたしは うたえます。'],['I can dance.','わたしは おどれます。']]]
      ];
      Q.push(()=>wq(...pickKind(phrases),'活動：ものを 見せたり、うごきを まねたり しながら、自分のことを 英語で 言おう。'));
    }
    if(stage>=5){
      const replies=[
        ['How are you?','I am fine.',['Good night.','My name is Ken.','Thank you.'],'元気か きかれたら、今の ちょうしを こたえるよ。'],
        ['What is your name?','My name is Ken.',['I am ten.','Good morning.','I like blue.'],'name は 名まえ。自分の 名まえを 言おう。'],
        ['What color do you like?','I like blue.',['I am fine.','See you.','It is a dog.'],'color は 色。すきな 色を 言おう。'],
        ['What animal do you like?','I like cats.',['I like apples.','I am nine.','My name is Ken.'],'animal は どうぶつ。すきな どうぶつを 言おう。'],
        ['What fruit do you like?','I like bananas.',['I like dogs.','I like green.','I can swim.'],'fruit は くだもの。すきな くだものを 言おう。']
      ];
      Q.push(()=>{
        const [ask,reply,others,why]=pick(replies);
        return mc('reply-detail','しつもん「'+ask+'」に あう こたえは？',reply,others,why+ask+' には '+reply+' と こたえるよ。',true,'活動：質問する人と答える人に分かれ、3往復の会話をしてから役を交代しよう。');
      });
    }
    // Keep the chance of practising a skill independent of how many scenes it has.
    if(!this._eigoScenes)this._eigoScenes=[
      {
        'request-color':[
          ['あおい 色えんぴつを かりたいよ。「□, please.」の □は？','Blue',['Red','Black','White'],'Blue は あお。Blue, please. で あおを おねがい できるよ。','ほしい 色を かえて、さいごに please を つけよう。'],
          ['きいろの クレヨンを かりたいよ。「□, please.」の □は？','Yellow',['Green','White','Brown'],'Yellow は きいろ。おねがい するときは 色の あとに please を つけるよ。','すきな 色の クレヨンを かりる まねを しよう。'],
          ['みどりの カードが ほしいよ。「□, please.」の □は？','Green',['Blue','Red','Black'],'Green は みどり。Green, please. で みどりを おねがい できるよ。','べつの 色の カードも おねがい してみよう。']
        ],
        'request-number':[
          ['カードは 何まい ほしい？ 3まい ほしい ときは？','Three, please.',['Two, please.','Five, please.','Ten, please.'],'Three は 3。ほしい 数を はじめに 言おう。','ゆびを 3本 出して、数を 言おう。'],
          ['シールを 何まい にする？ 5まい おねがい するには？','Five, please.',['Four, please.','Six, please.','Nine, please.'],'Five は 5。ほしい 数を 言ってから please を つけよう。','シールを 4まいに かえて 言おう。'],
          ['色えんぴつが 8本 ほしい ときは、何と 言う？','Eight, please.',['Two, please.','Seven, please.','Ten, please.'],'Eight は 8。何本 ほしいかを はじめに 言うよ。','ほしい 数を 指で 見せながら おねがい しよう。']
        ],
        'count-forward':[
          ['one, two, three と かぞえたよ。つぎは？','four',['one','five','six'],'three は 3。その つぎの 4は four だよ。','one から five まで リズムに のって 言おう。'],
          ['four, five, six と かぞえたよ。つぎは？','seven',['five','six','eight'],'six は 6。ひとつ ふえた 7は seven だよ。','four から eight まで ゆびで かぞえよう。'],
          ['seven, eight, nine と かぞえたよ。つぎは？','ten',['six','eight','nine'],'nine は 9。もう 1本 ゆびを ひらくと 10。英語で ten だよ。','ゆびを 1本ずつ ひらいて、さいごまで かぞえよう。']
        ]
      },
      {
        'color-and-item':[
          ['あかい りんごの カードを えらびます。どの ことばが ぴったり？','red apple',['red pen','green apple','green pen'],'red は あか、apple は りんご。色を 先に 言うよ。','りんごの 色を かえて 言おう。'],
          ['あおい かばんの カードを さがそう。どの ことばが ぴったり？','blue bag',['black bag','blue cap','black cap'],'blue は あお、bag は かばん。色と ものの 両方を 合わせよう。','かばんを ぼうしに かえて 英語で 言おう。'],
          ['しろい うさぎの 絵に 合う ことばは？','white rabbit',['white cat','brown rabbit','brown cat'],'white は しろ、rabbit は うさぎ。色を 先に、どうぶつを あとに 言うよ。','ちゃいろの うさぎなら 何と 言うか 試そう。']
        ],
        'number-and-item':[
          ['いぬが 2ひき いる 絵です。どの ことばが ぴったり？','two dogs',['three dogs','two cats','three cats'],'two は 2。dog は いぬ。2ひきなので dogs と 言うよ。','dogs と cats の さいごの 音を よく きこう。'],
          ['ねこが 3びき いる 絵に 合う ことばは？','three cats',['two cats','three dogs','two dogs'],'three は 3、cat は ねこ。3びき いるので cats と 言うよ。','ねこの 数を かえて 言ってみよう。'],
          ['机に ペンが 4本 あるよ。数と ものが 合うのは？','four pens',['five pens','four books','five books'],'four は 4、pen は ペン。4本 あるので pens と 言うよ。','手もとに ある ペンを かぞえて 英語で 言おう。']
        ],
        'request-food':[
          ['朝ごはんで、ぎゅうにゅうを おねがい したい。何と 言う？','Milk, please.',['Rice, please.','A banana, please.','An egg, please.'],'ぎゅうにゅうは milk。ほしい ものの あとに please を つけよう。','べつの 食べものでも おねがい してみよう。'],
          ['おやつに りんごを ひとつ おねがい するには？','An apple, please.',['A banana, please.','Milk, please.','An egg, please.'],'りんごは apple。ひとつの りんごは an apple と 言うよ。','べつの くだものを ひとつ おねがい しよう。'],
          ['おひるに ごはんを おねがい したい。何と 言う？','Rice, please.',['An egg, please.','A banana, please.','Milk, please.'],'ごはんは rice。Rice, please. で ごはんを おねがい できるよ。','食べたい ものを かえて 言ってみよう。']
        ]
      },
      {
        'courtesy':[
          ['友だちに ぶつかって しまったよ。「ごめんね」と 言うには？','Sorry.',['Hello.','Thank you.','Goodbye.'],'あやまりたい ときは Sorry. と 言うよ。','あやまる ときと おれいを 言う ときの ことばを 言い分けよう。'],
          ['おとした ペンを 友だちが ひろって くれたよ。おれいを 言うには？','Thank you.',['Good morning.','Sorry.','See you.'],'手つだって もらったら、おれいの Thank you. を つかおう。','ペンを わたす 人と もらう 人を 交代しよう。']
        ],
        'greet-and-ask':[
          ['「おはよう」と 言ってから 名まえを きこう。どの じゅん？','Good morning. What is your name?',['Good morning. How are you?','Good night. What is your name?','Hello. How old are you?'],'朝の あいさつは Good morning. だね。name が 入ると 名まえを きけるよ。','あいさつと しつもんの あいだで、ひといき おこう。'],
          ['「こんにちは」と 言ってから、げんきか きこう。どの じゅん？','Hello. How are you?',['Hello. How old are you?','Good night. How are you?','Hello. What is your name?'],'Hello. で あいさつした あと、How are you? で ちょうしを きくよ。','あさ 会った ときの あいさつに かえてみよう。'],
          ['あさ「おはよう」と 言ってから、年を きこう。どの じゅん？','Good morning. How old are you?',['Good morning. How are you?','Good night. How old are you?','Hello. What is your name?'],'あさの あいさつの あと、How old で 年を きくよ。','年の かわりに 名まえを きいてみよう。']
        ],
        'ask-profile':[
          ['友だちの 年を ききたいよ。どの しつもん？','How old are you?',['How are you?','What is your name?','What color do you like?'],'How are you? は げんきか どうか。old を 入れると 年を きけるよ。','old が ある ときと ない ときを ききくらべよう。'],
          ['はじめて 会った 友だちの 名まえを 知りたいな。どの しつもん？','What is your name?',['How old are you?','How are you?','What color do you like?'],'name は 名まえ。What is your name? で 相手の 名まえを きけるよ。','名まえを きいたら、自分の 名まえも 言ってみよう。']
        ]
      },
      {
        'say-like':[
          ['「すきな 色は みどりです」と つたえるには？','I like green.',['I like blue.','I like apples.','I have a green pen.'],'すきな ものは I like の あと。みどりは green だね。','green を 自分の すきな 色に かえよう。'],
          ['「わたしは いぬが すきです」と つたえるには？','I like dogs.',['I like cats.','I have a dog.','I have a cat.'],'すきな ものを 言う ときは I like。いぬの ことを dogs と 言うよ。','すきな どうぶつに かえて 言おう。']
        ],
        'say-have':[
          ['かばんの 中に 本が 1さつ。もっている ものを つたえるには？','I have a book.',['I like books.','I have a pen.','I like pens.'],'I have で もっている ものを つたえるよ。すきな ものなら I like だね。','本を ペンに かえて 言おう。'],
          ['手に ボールが ひとつ。もっていることを つたえるには？','I have a ball.',['I like balls.','I have a cap.','I like caps.'],'ボールを もっている ときは I have a ball. だよ。すきか どうかとは わけて 言おう。','もっている ものを 見せながら 言おう。']
        ],
        'say-can':[
          ['「わたしは 走れます」と できる ことを 言うには？','I can run.',['I can swim.','I like dogs.','I have a ball.'],'できる ことは I can の あと。走るは run、およぐは swim だよ。','走る まねを しながら 言おう。'],
          ['「わたしは うたえます」と できる ことを 言うには？','I can sing.',['I can swim.','I like songs.','I can run.'],'できる ことは I can の あと。うたうは sing と 言うよ。','できる ことを 身ぶりと いっしょに 言おう。']
        ],
        'say-mine':[
          ['自分の かばんを さして「これは わたしの かばんです」と 言うには？','This is my bag.',['This is my cap.','This is my book.','This is your bag.'],'my は「わたしの」、bag は「かばん」。だれの ものかにも 気を つけよう。','自分の ものを さして、This is my に つづけよう。'],
          ['自分の ぼうしを さして「これは わたしの ぼうしです」と 言うには？','This is my cap.',['This is your cap.','This is my bag.','This is your bag.'],'わたしの ものには my を つかうよ。ぼうしは cap。二つを つなげて みよう。','ぼうしを 本に かえて 言ってみよう。']
        ]
      },
      {
        'reply-age':[
          ['How old are you? と きかれたよ。8さいの 子に なって こたえよう。','I am eight.',['I am nine.','I am fine.','My name is Ken.'],'How old で 年を きいているね。8は eight だよ。','9さいの 子なら 何と こたえるか 言おう。'],
          ['How old are you? と きかれたよ。10さいの 子に なって こたえよう。','I am ten.',['I am nine.','I am fine.','I like ten.'],'How old は 年を きく ことば。10さいなら I am ten. だよ。','自分の 年に かえて こたえよう。']
        ],
        'reply-preference':[
          ['Do you like apples? と きかれたよ。りんごが すきなら？','Yes, I do.',['No, I do not.','Yes, I can.','No, I cannot.'],'Do you like で すきか きかれたら、すきな ときは Yes, I do. と こたえるよ。','apples を bananas に かえて、きく 人と こたえる 人の りょうほうを やってみよう。'],
          ['Do you like milk? と きかれたよ。ぎゅうにゅうが すきでは ない ときは？','No, I do not.',['Yes, I do.','No, I cannot.','Yes, I can.'],'Do で すきか きかれたら、すきでは ない ときは No, I do not. で こたえるよ。','すきな ときの こたえも 言おう。']
        ],
        'reply-ability':[
          ['Can you swim? と きかれたよ。およげない と こたえるには？','No, I cannot.',['Yes, I can.','Yes, I do.','No, I do not.'],'Can you で できるかを きいているね。できない ときは No, I cannot. だよ。','できる ときの こたえも 言おう。'],
          ['Can you dance? と きかれたよ。おどれる と こたえるには？','Yes, I can.',['No, I cannot.','Yes, I do.','No, I do not.'],'Can で できるか きかれたら、できる ときは Yes, I can. だね。','おどれない ときは 何と こたえるか 言ってみよう。']
        ],
        'ask-from-answer':[
          ['友だちが I like red. と こたえました。すきな 色を きいたのは どれ？','What color do you like?',['What is your name?','How old are you?','How are you?'],'red は 色の ことば。color と like の 両方が 入った しつもんを さがそう。','すきな 色を きいて、こたえる れんしゅうを しよう。'],
          ['友だちが My name is Ken. と こたえたよ。名まえを きいたのは どれ？','What is your name?',['How old are you?','How are you?','What color do you like?'],'Ken は 人の 名まえ。name が 入った しつもんと つながるよ。','名まえを かえて、しつもんと こたえを つなげよう。'],
          ['友だちが I am nine. と こたえたよ。年を きいたのは どれ？','How old are you?',['How are you?','What is your name?','What animal do you like?'],'nine は 9。9さいと こたえたので、年を たずねる How old が 合うよ。','年を かえて、きく 人と こたえる 人を 交代しよう。']
        ]
      }
    ];
    for(const [skill,scenes] of Object.entries(this._eigoScenes[stage-1])){
      Q.push(()=>{
        const [pr,ans,pool,ex,activity]=pick(scenes);
        return mc(skill,pr,ans,pool,ex,true,'活動：'+activity);
      });
    }
    const q=this.practiceVariant(p,Q);q.difficulty=stage;return q;}
""";
    }
}
