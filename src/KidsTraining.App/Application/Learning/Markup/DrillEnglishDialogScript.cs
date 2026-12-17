namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildDrillEnglishDialogScript()
    {
        return """
  drillEnglishDialogs(){
    return [
      // 1. Greetings and short replies
      ["Good morning!", "Morning!", "Three bananas.", "It's a fish.", "おはよう！", "おはよう！"],
      ["Good afternoon!", "Good afternoon, Sam!", "In my bag.", "It's a pen.", "こんにちは！", "こんにちは、サム！"],
      ["Good evening!", "Good evening, Mia!", "It's green.", "Two books.", "こんばんは！", "こんばんは、ミア！"],
      ["Good night!", "Sleep well!", "It's a car.", "Five apples.", "おやすみなさい！", "ぐっすり ねてね！"],
      ["Hello!", "Hi there!", "On the desk.", "It's a ball.", "こんにちは！", "やあ！"],

      ["How are you?", "I'm fine, thanks.", "It's a bag.", "At the bus stop.", "げんきですか？", "げんきだよ。ありがとう。"],
      ["Nice to meet you.", "Nice to meet you, too.", "It's red.", "Under the chair.", "はじめまして。", "こちらこそ、はじめまして。"],
      ["Goodbye!", "Bye!", "Seven pencils.", "It's a rabbit.", "さようなら！", "じゃあね！"],
      ["See you tomorrow.", "See you then.", "It's a shoe.", "I like rice.", "また あしたね。", "じゃあ、またね。"],
      ["Have a nice day!", "You too!", "Two eggs.", "It's a clock.", "よい いちにちを！", "あなたもね！"],

      ["Thank you!", "You're welcome.", "It's purple.", "In the box.", "ありがとう！", "どういたしまして。"],
      ["I'm sorry.", "That's OK.", "It's a banana.", "Four birds.", "ごめんなさい。", "だいじょうぶだよ。"],
      ["I'm home!", "Welcome back!", "It's a spoon.", "On the tree.", "ただいま！", "おかえり！"],
      ["Happy birthday!", "Thank you!", "It's a bus.", "Under the bed.", "おたんじょうび おめでとう！", "ありがとう！"],
      ["Happy New Year!", "Happy New Year to you, too!", "Two chairs.", "It's a mouse.", "あけまして おめでとう！", "こちらこそ、あけまして おめでとう！"],

      ["Are you ready?", "Yes, I'm ready!", "It's yellow.", "Three cats.", "よういは いい？", "うん、できたよ！"],
      ["Can you hear me?", "Yes, I can hear you.", "It's a cup.", "I like apples.", "わたしの こえが きこえる？", "うん、きこえるよ。"],
      ["Are you all right?", "I'm OK.", "It's a window.", "Six balloons.", "だいじょうぶ？", "だいじょうぶだよ。"],
      ["How was your day?", "It was fun!", "It's a fork.", "My name is Tom.", "きょうは どんな いちにちだった？", "たのしかったよ！"],
      ["Is everyone here?", "Yes, we're all here.", "It's orange.", "I like milk.", "みんな いるかな？", "はい、みんな います。"],

      ["Let's play!", "OK, let's play!", "It's a sock.", "I'm seven years old.", "あそぼう！", "いいよ、あそぼう！"],
      ["Do you need help?", "Yes, please.", "It's a star.", "I like blue.", "てつだおうか？", "うん、おねがい。"],
      ["May I come in?", "Come on in.", "It's a crayon.", "I like dogs.", "はいっても いいですか？", "どうぞ、はいって。"],
      ["Are you sleepy?", "Yes, I am sleepy.", "On the shelf.", "It's a pencil.", "ねむいの？", "うん、ねむいよ。"],
      ["Can we be friends?", "Of course!", "Five cups.", "It's a map.", "ともだちに なってくれる？", "もちろん！"],

      // 2. Talking about ourselves and the things we like
      ["What's your name?", "I'm Ken.", "I'm eight.", "I'm fine.", "なまえは なんですか？", "ケンです。"],
      ["How old are you?", "I'm eight years old.", "My name is Emi.", "I live in Tokyo.", "なんさいですか？", "はっさいです。"],
      ["Where are you from?", "I'm from Japan.", "I'm nine.", "I like tennis.", "どこから きたの？", "にほんから きました。"],
      ["Where do you live?", "I live in Osaka.", "I can run.", "My name is Anna.", "どこに すんでいるの？", "おおさかに すんでいるよ。"],
      ["Do you have a sister?", "Yes, I have one sister.", "It's Sunday.", "My bag is blue.", "おねえさんか いもうとは いる？", "うん、ひとり いるよ。"],

      ["Are you a student?", "Yes, I am.", "It's a desk.", "I like pizza.", "がっこうに かよっているの？", "はい、そうです。"],
      ["Do you have a pet?", "Yes, I have a dog.", "I'm from Canada.", "It's three o'clock.", "ペットを かっているの？", "うん、いぬを かっているよ。"],
      ["What's your dog's name?", "His name is Max.", "He's two years old.", "He's in the park.", "きみの いぬの なまえは？", "マックスだよ。"],
      ["Can you swim?", "Yes, I can.", "My name is Lily.", "It's on the table.", "およげる？", "うん、およげるよ。"],
      ["What can you do?", "I can dance.", "My name is Joe.", "It's a pencil.", "なにが できるの？", "おどれるよ。"],

      ["What color do you like?", "I like blue.", "I like dogs.", "I like apples.", "なにいろが すき？", "あおが すきだよ。"],
      ["What's your favorite food?", "I love pizza.", "I love soccer.", "I love music.", "いちばん すきな たべものは？", "ピザが だいすき！"],
      ["What fruit do you like?", "I like grapes.", "I like fish.", "I like bread.", "どんな くだものが すき？", "ぶどうが すきだよ。"],
      ["What's your favorite animal?", "I love rabbits.", "I love cake.", "I love baseball.", "いちばん すきな どうぶつは？", "うさぎが だいすき！"],
      ["What sport do you like?", "I like soccer.", "I like bananas.", "I like cats.", "どんな スポーツが すき？", "サッカーが すきだよ。"],

      ["Do you like books?", "Yes, I love reading.", "It's raining.", "My shoes are red.", "ほんは すき？", "うん、よむのが だいすき。"],
      ["What do you like to draw?", "I like to draw flowers.", "I'm ten.", "It's Friday.", "なにを かくのが すき？", "はなを かくのが すき。"],
      ["Do you play the piano?", "Yes, I play every day.", "It's a hat.", "I live in Japan.", "ピアノを ひくの？", "うん、まいにち ひくよ。"],
      ["What do you do for fun?", "I play with my friends.", "It's my pencil.", "I am from Australia.", "なにを して あそぶの？", "ともだちと あそぶよ。"],
      ["What season do you like?", "I like spring.", "I like cheese.", "I like trains.", "どの きせつが すき？", "はるが すきだよ。"],

      ["What's your favorite drink?", "I love apple juice.", "I love cookies.", "I love rice.", "いちばん すきな のみものは？", "りんごジュースが だいすき！"],
      ["What songs do you like?", "I like happy songs.", "I like horses.", "I like carrots.", "どんな うたが すき？", "たのしい うたが すきだよ。"],
      ["Cats or dogs?", "I like cats better.", "I can sing.", "My bag is here.", "ねこと いぬ、どっちが すき？", "ねこの ほうが すき。"],
      ["Are you good at math?", "Yes, I'm good at it.", "I'm from London.", "It's a bike.", "さんすうは とくい？", "うん、とくいだよ。"],
      ["When is your birthday?", "It's in May.", "I'm fine, thank you.", "My name is Yui.", "おたんじょうびは いつ？", "ごがつだよ。"],

      // 3. At school and at home
      ["Where's my book?", "It's on the chair.", "I'm nine.", "It's sunny.", "わたしの ほんは どこ？", "いすの うえだよ。"],
      ["Is this your pencil?", "Yes, it's mine.", "It's Monday.", "I like baseball.", "これは きみの えんぴつ？", "うん、わたしのだよ。"],
      ["Whose bag is that?", "It's Tom's bag.", "It's seven o'clock.", "It's snowing.", "あれは だれの かばん？", "トムの かばんだよ。"],
      ["Can I borrow your eraser?", "Sure. Here you go.", "I can dance.", "It's winter.", "けしゴムを かりても いい？", "いいよ。はい、どうぞ。"],
      ["How many crayons are there?", "There are six.", "It's a fish.", "I'm hungry.", "クレヨンは なんぼん ある？", "ろっぽん あるよ。"],

      ["What day is it today?", "It's Monday.", "It's a ruler.", "It's my bag.", "きょうは なんようび？", "げつようびだよ。"],
      ["What time is it?", "It's eight o'clock.", "It's Friday.", "It's a door.", "いま なんじ？", "はちじだよ。"],
      ["What class is next?", "Music.", "Under the bed.", "I have a dog.", "つぎは なんの じゅぎょう？", "おんがくだよ。"],
      ["Please open your book.", "OK, I'll open it.", "I like bananas.", "It's a train.", "ほんを ひらいて ください。", "はい、ひらきます。"],
      ["What do we write with?", "A pencil.", "A shoe.", "A banana.", "なにを つかって じを かくの？", "えんぴつだよ。"],

      ["What's this?", "It's a ruler.", "At noon.", "I'm sleepy.", "これは なに？", "ものさしだよ。"],
      ["Can I sit here?", "Yes, this seat is free.", "My name is Aya.", "It's a lemon.", "ここに すわっても いい？", "うん、この せきは あいているよ。"],
      ["Let's eat lunch.", "Great! I'm hungry.", "It's a shoe.", "My dog is brown.", "おひるごはんを たべよう。", "いいね！ おなかが すいたよ。"],
      ["What's for lunch?", "Rice and chicken.", "A pencil and a pen.", "At the station.", "おひるごはんは なに？", "ごはんと とりにくだよ。"],
      ["Please close the door.", "OK, I'll close it.", "I'm seven.", "It's my birthday.", "ドアを しめて ください。", "はい、しめます。"],

      ["Where's Dad?", "He's in the kitchen.", "It's a doll.", "It's Tuesday.", "おとうさんは どこ？", "だいどころに いるよ。"],
      ["What are you doing?", "I'm reading a book.", "It's a peach.", "My name is Ben.", "なにを しているの？", "ほんを よんでいるよ。"],
      ["Is the baby asleep?", "Yes, she's sleeping.", "It's a notebook.", "I can jump.", "あかちゃんは ねている？", "うん、ねているよ。"],
      ["Can you set the table?", "Sure. I'll get the plates.", "It's a bird.", "My shoes are new.", "テーブルに おさらを ならべてくれる？", "うん。おさらを もってくるね。"],
      ["Do you want some soup?", "Yes, I'd like some.", "My name is Leo.", "The sky is blue.", "スープは いる？", "うん、すこし ほしいな。"],

      ["Who made this cake?", "My mom did.", "It's cold today.", "At seven.", "この ケーキは だれが つくったの？", "おかあさんだよ。"],
      ["What time is dinner?", "At six.", "It's a bike.", "In my pocket.", "よるごはんは なんじ？", "ろくじだよ。"],
      ["Did you brush your teeth?", "Yes, I did.", "Two oranges.", "It's a box.", "はを みがいた？", "うん、みがいたよ。"],
      ["It's time for bed.", "OK, good night.", "It's my pen.", "Three chairs.", "もう ねる じかんだよ。", "うん、おやすみなさい。"],
      ["Where are my socks?", "They're under the bed.", "It's Thursday.", "I'm from Japan.", "わたしの くつしたは どこ？", "ベッドの しただよ。"],

      // 4. Shopping and going out
      ["How much is this?", "It's two dollars.", "It's Tuesday.", "It's raining.", "これは いくらですか？", "にドルです。"],
      ["Can I help you?", "A red hat, please.", "I can swim.", "It's six o'clock.", "なにを おさがしですか？", "あかい ぼうしを ください。"],
      ["What size do you need?", "Small, please.", "I like music.", "At the zoo.", "どの おおきさが いいですか？", "ちいさいのを おねがいします。"],
      ["What color would you like?", "Green, please.", "Three, please.", "Small, please.", "なにいろが いいですか？", "みどりを おねがいします。"],
      ["How many apples do you want?", "Three, please.", "It's Friday.", "I can sing.", "りんごは いくつ ほしいですか？", "みっつ ください。"],

      ["Anything else?", "No, that's all.", "I'm eight.", "My dog can run.", "ほかにも いりますか？", "いいえ、これで ぜんぶです。"],
      ["Do you need a bag?", "Yes, one bag, please.", "It's a flower.", "I like tennis.", "ふくろは いりますか？", "はい、ひとつ おねがいします。"],
      ["Can I try this on?", "Yes, go ahead.", "It's a sandwich.", "My name is Sam.", "これを きてみても いいですか？", "はい、どうぞ。"],
      ["Cash or card?", "Cash, please.", "It's summer.", "Two eggs.", "げんきんですか？ カードですか？", "げんきんで おねがいします。"],
      ["Here's your change.", "Thanks a lot.", "I'm from Osaka.", "It's a bird.", "はい、おつりです。", "どうも ありがとう。"],

      ["What would you like to eat?", "A sandwich, please.", "A pencil, please.", "A ticket, please.", "なにを たべたいですか？", "サンドイッチを ください。"],
      ["What would you like to drink?", "Water, please.", "A hat, please.", "A book, please.", "なにを のみたいですか？", "おみずを ください。"],
      ["For here or to go?", "For here, please.", "It's pink.", "I'm a student.", "ここで たべる？ もって かえる？", "ここで たべます。"],
      ["What flavor do you want?", "Chocolate, please.", "At five.", "By train.", "どんな あじが いい？", "チョコレートあじを おねがい。"],
      ["May I see the menu?", "Here it is.", "It's Monday.", "I can play soccer.", "メニューを みせて ください。", "はい、こちらです。"],

      ["How's the weather?", "It's sunny.", "It's my book.", "I'm nine.", "おてんきは どう？", "はれているよ。"],
      ["Where are we going?", "To the zoo.", "It's red.", "At eight o'clock.", "どこに いくの？", "どうぶつえんだよ。"],
      ["How do we get there?", "By bus.", "It's a carrot.", "I'm seven.", "そこへは どうやって いくの？", "バスで いくよ。"],
      ["Where's the bus stop?", "It's by the park.", "It's ten o'clock.", "It's cloudy.", "バスていは どこですか？", "こうえんの そばです。"],
      ["Which way is the station?", "Turn left.", "It's a cap.", "I like pears.", "えきは どちらですか？", "ひだりに まがって ください。"],

      ["Is it far?", "No, it's close.", "My name is Tim.", "It's a cookie.", "とおいの？", "ううん、ちかいよ。"],
      ["What time does it open?", "At nine.", "It's a cat.", "I like spring.", "なんじに あきますか？", "くじです。"],
      ["May I see your ticket?", "Here you are.", "My name is Alex.", "I can skate.", "きっぷを みせて ください。", "はい、どうぞ。"],
      ["What can you see?", "I can see a lion.", "At ten.", "I'm six years old.", "なにが みえる？", "ライオンが みえるよ。"],
      ["Did you have fun?", "Yes, I loved it!", "It's a fork.", "I'm from Tokyo.", "たのしかった？", "うん、とっても たのしかったよ！"]
    ];
  }
""".TrimEnd('\r', '\n');
    }
}
