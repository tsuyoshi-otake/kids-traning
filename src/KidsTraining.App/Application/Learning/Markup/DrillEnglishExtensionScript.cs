namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildDrillEnglishExtensionScript() => """
  drillMoreEnglishCourses(){
    const course=(id,title,sub,names,color,edge,shade)=>({
      id,grade:1,total:100,badge:'1年生から',title,sub,format:'english',
      cuts:names.map((name,i)=>[25*(i+1),name]),color,edge,shade
    });
    return [
      course('sounds','えいごの おと','もじと おとを つなげて、ちがいを きこう',
        ['はじめの おと','もじの くみあわせ','ききわけよう・はじめ','ききわけよう・なかと おわり'],'#387eb5','#165980','#eaf6ff'),
      course('sentences','えいごの ぶん','みじかい ぶんから、ことばの ならべかたまで',
        ['えと みじかい ぶん','ぶんの じゅんばん','ぶんを よみとろう','ながい ぶんの じゅんばん'],'#388b76','#1b604e','#e4f8f0')
    ];
  }
  buildMoreEnglishBank(id){
    const rows=[],course=this.drillCourse(id);
    const add=(stage,q)=>rows.push({
      no:rows.length+1,sec:course.cuts[stage][1],kind:'english',main:q.ans,spokenAnswer:q.ans,...q
    });
    if(id==='sounds')this.addEnglishSounds(add);
    if(id==='sentences')this.addEnglishSentences(add);
    return rows;
  }
  addEnglishSounds(add){
    // Say complete examples. Speech synthesis generally reads isolated graphemes
    // as letter names, which would teach a different sound from the one asked.
    const match=(stage,[word,ans,a,b,focus=word[0],other=ans[0]])=>{
      const clue=stage?'「'+focus+'」の おと':'はじめの おと';
      add(stage,{text:word,speech:word,ans,choices:[a,b],ask:clue+'が おなじ ことばは？',
        hint:'「'+word+'」の「'+focus+'」を きいて、えらぶ ことばの おとも きこう。',
        sub:word+' の '+focus+' と '+ans+' の '+other,
        explanation:word+' の「'+focus+'」と '+ans+' の「'+other+'」は おなじ おとだよ。'});
    };
    [
      ['ball','bus','sun','pen'],['dog','duck','cat','fish'],['fish','fan','hen','cow'],
      ['goat','game','nose','moon'],['hand','hat','map','pig'],
      ['jam','jump','van','leaf'],['kite','key','tree','girl'],['lion','leg','man','bear'],
      ['moon','milk','nose','top'],['net','nose','milk','pot'],
      ['pen','pig','book','cup'],['red','rain','leaf','dog'],['sun','sock','cat','zoo'],
      ['ten','top','dish','bag'],['van','vest','bed','fan'],
      ['win','web','yard','hat'],['yellow','yes','wet','bell'],['zoo','zero','sun','jet'],
      ['cat','kite','sun','goat'],['king','cup','jam','tent'],
      ['city','sea','car','cake'],['giant','juice','goat','game'],
      ['queen','quick','hen','dog','qu','qu'],['sheep','shoe','sock','chip','sh','sh'],
      ['chair','cheese','ship','cake','ch','ch']
    ].forEach(row=>match(0,row));
    [
      ['shop','fish','sock','chin','sh','sh'],['chick','lunch','ship','duck','ch','ch'],
      ['thin','bath','this','tin','th','th'],['that','mother','three','day','th','th'],
      ['phone','fox','pen','van','ph','f'],
      ['duck','key','door','pig','ck','k'],['sing','king','sin','sit','ng','ng'],
      ['back','rock','bag','bed','ck','ck'],['match','chair','cat','shell','tch','ch'],
      ['bridge','jam','goat','dish','dge','j'],
      ['tree','green','ten','sky','ee','ee'],['feet','sea','met','sit','ee','ea'],
      ['leaf','sleep','bread','rain','ea','ee'],['head','bed','team','day','ea','e'],
      ['rain','play','hat','bee','ai','ay'],
      ['day','train','fish','cat','ay','ai'],['boat','snow','now','dog','oa','ow'],
      ['road','coat','foot','red','oa','oa'],['food','blue','book','run','oo','ue'],
      ['good','foot','spoon','cap','oo','oo'],
      ['coin','toy','cow','coat','oi','oy'],['boy','join','bee','bus','oy','oi'],
      ['cloud','cow','slow','shoe','ou','ow'],['light','sky','sit','sleep','igh','y'],
      ['night','high','net','seed','igh','igh']
    ].forEach(row=>match(1,row));

    // The Japanese gloss keeps the question solvable without revealing the
    // matching English spelling when playback is unavailable.
    const listen=(stage,[ans,a,b,meaning,sample])=>{
      const focus=stage===2?'はじめ':'まんなかや おわり';
      add(stage,{audioOnly:true,text:meaning,ans,choices:[a,b],speech:ans,sample,sub:meaning,
        ask:'きこえた えいごは どれ？',fallbackAsk:'ことばに あう えいごは どれ？',
        hint:focus+'の もじと おとを くらべよう。'+(stage===2?'さいごは「'+ans.slice(-1)+'」だよ。':'はじめは「'+ans[0]+'」だよ。'),
        explanation:ans+' は「'+meaning+'」。'+sample});
    };
    [
      ['light','right','night','ひかり','I see a bright light.'],
      ['rice','lice','ice','ごはん','We eat rice for lunch.'],
      ['rock','lock','sock','いわ','A frog is on the rock.'],
      ['lake','rake','cake','みずうみ','We swam in the lake.'],
      ['road','load','toad','どうろ','A bus is on the road.'],
      ['berry','very','cherry','ベリーの み','The berry is sweet.'],
      ['vet','bet','net','どうぶつの おいしゃさん','The vet helps my dog.'],
      ['boat','vote','goat','ボート','This boat is small.'],
      ['van','ban','fan','バンという くるま','The van has four wheels.'],
      ['best','vest','nest','いちばん よい','This is the best cake.'],
      ['ship','sip','tip','ふね','The ship is big.'],
      ['seat','sheet','feet','すわる ばしょ','This seat is free.'],
      ['shell','sell','bell','かいがら','I found a shell.'],
      ['chop','shop','top','きざむ','We chop the carrots.'],
      ['shoe','chew','zoo','くつ','My shoe is wet.'],
      ['thin','sin','tin','うすい','This paper is thin.'],
      ['three','tree','free','みっつ','I have three pens.'],
      ['thank','tank','bank','おれいを いう','I want to thank you.'],
      ['fin','pin','tin','さかなの ひれ','The fish has a red fin.'],
      ['hat','fat','cat','ぼうし','I wear a hat.'],
      ['big','pig','dig','おおきい','This box is big.'],
      ['town','down','brown','まち','We live in a small town.'],
      ['coat','goat','boat','コート','I need a warm coat.'],
      ['west','vest','rest','にし','The sun sets in the west.'],
      ['zip','sip','lip','ファスナーを しめる','I can zip my bag.']
    ].forEach(row=>listen(2,row));
    [
      ['sheep','ship','shop','ひつじ','The sheep eats grass.'],
      ['sit','seat','set','すわる','Please sit next to me.'],
      ['beat','bit','bat','リズムを きざむ おと','Clap to the beat.'],
      ['hill','heel','hall','おか','We ran up a hill.'],
      ['chip','cheap','chop','ポテトチップスの ひとかけ','I ate a potato chip.'],
      ['bed','bad','bud','ベッド','My bed is soft.'],
      ['man','men','moon','おとこの ひと ひとり','The man has a bike.'],
      ['pan','pen','pin','フライパン','The egg is in the pan.'],
      ['cut','cat','cot','きる','I cut the paper.'],
      ['cap','cup','cape','つばの ある ぼうし','My cap is red.'],
      ['full','fool','fall','いっぱいの','My bag is full.'],
      ['pool','pull','pole','プール','We swim in a pool.'],
      ['food','foot','feed','たべもの','The food is hot.'],
      ['bike','bake','book','じてんしゃ','I ride my bike.'],
      ['rain','run','ring','あめ','I like the sound of rain.'],
      ['bag','back','bad','かばん','My bag is heavy.'],
      ['dog','dock','dot','いぬ','Her dog can jump.'],
      ['bus','buzz','bun','バス','We take the bus.'],
      ['rope','robe','rose','ロープ','We need a long rope.'],
      ['pick','pig','pin','えらぶ','Please pick a color.'],
      ['leaf','leave','leak','はっぱ','I found a yellow leaf.'],
      ['fan','fat','fax','せんぷうき','Turn on the fan.'],
      ['desk','deck','den','つくえ','My desk is clean.'],
      ['price','prize','pride','ねだん','What is the price?'],
      ['mouth','mouse','mount','くち','Open your mouth.']
    ].forEach(row=>listen(3,row));
  }
  addEnglishSentences(add){
    // Early readers can use the picture and spoken question together. Each
    // choice is a complete sentence which can also be played on its own.
    [
      ['🐶 いぬ','What is this?','It is a dog.','It is a cat.','It is a bird.','いぬは dog だよ。'],
      ['🐟 さかな','What do you see?','I see a fish.','I see a frog.','I see a duck.','I see は「みえる」だよ。'],
      ['🍎 りんご','What do you have?','I have an apple.','I have a plum.','I have a pear.','I have は「もっている」だよ。'],
      ['🥛 ミルク','What do you drink?','I drink milk.','I drink water.','I drink tea.','drink の あとに のみものが くるよ。'],
      ['🍚 ごはん','What do you eat?','I eat rice.','I eat bread.','I eat soup.','eat の あとに たべものが くるよ。'],
      ['🟥 あか','What color is it?','It is red.','It is blue.','It is pink.','color は「いろ」だよ。'],
      ['🟢 みどり','What color is the circle?','It is green.','It is yellow.','It is black.','circle は「まる」だよ。'],
      ['⭐ ほし','What shape is it?','It is a star.','It is a square.','It is a circle.','shape は「かたち」だよ。'],
      ['🐘 おおきい','How big is it?','It is big.','It is small.','It is tiny.','big は「おおきい」だよ。'],
      ['🧊 つめたい','How does it feel?','It is cold.','It is warm.','It is hot.','てで さわった ときの ことだよ。'],
      ['✏️ えんぴつ 1ぽん','How many pencils?','I have one pencil.','I have two pencils.','I have three pencils.','ひとつの ときは pencil に s を つけないよ。'],
      ['🍌🍌 バナナ 2ほん','How many bananas?','I see two bananas.','I see five bananas.','I see four bananas.','two は「ふたつ」だよ。'],
      ['🐝🐝🐝 はち 3びき','How many bees?','There are three bees.','There are two bees.','There are four bees.','There are は「いる」だよ。'],
      ['🎂 7さい','How old are you?','I am seven.','I am six.','I am eight.','How old で としを きくよ。'],
      ['🕘 9じ','What time is it?', "It is nine o'clock.", "It is ten o'clock.", "It is five o'clock.", "じこくは すうじの あとに o'clock を つけるよ。"],
      ['☀️ はれ','How is the weather?','It is sunny.','It is rainy.','It is snowy.','weather は「てんき」だよ。'],
      ['😊 うれしい','How are you?','I am happy.','I am sad.','I am angry.','きもちを つたえる ぶんだよ。'],
      ['😴 ねむい','How do you feel?','I am sleepy.','I am hungry.','I am thirsty.','sleep は「ねむる」だよ。'],
      ['🏊 およげる','What can you do?','I can swim.','I can sing.','I can jump.','I can は「できる」だよ。'],
      ['🎹 ピアノを ひく','What do you play?','I play the piano.','I play the guitar.','I play the violin.','play の あとに がっきの なまえが あるよ。'],
      ['⚽ サッカーが すき','What sport do you like?','I like soccer.','I like tennis.','I like baseball.','すきな スポーツを つたえるよ。'],
      ['🚌 バスで いく','How do you go to school?','I go by bus.','I go by train.','I walk.','by の あとに のりものが くるよ。'],
      ['🏠 いえに いる','Where are you?','I am at home.','I am at school.','I am at the park.','Where は「どこ」だよ。'],
      ['📚 ほんを よんでいる','What are you doing?','I am reading.','I am running.','I am cooking.','いま している ことは ing で おわるよ。'],
      ['🌸 はるが すき','What season do you like?','I like spring.','I like summer.','I like winter.','season は「きせつ」だよ。']
    ].forEach(([cue,speech,ans,a,b,hint])=>add(0,{
      text:cue,speech,ask:'えと ことばに あう ぶんは？',ans,choices:[a,b],hint,sub:cue,explanation:hint+'「'+ans+'」と いおう。'
    }));

    // Each alternative uses the same chunks and punctuation. The cue order
    // rotates independently of the positions of the answer buttons.
    const simple=[[2,0,1],[1,2,0],[2,1,0]],advanced=[[3,1,0,2],[1,3,2,0],[2,0,3,1]];
    const order=(stage,[meaning,groups,hint],i)=>{
      const parts=groups.split('|'),orders=stage===1?simple:advanced;
      const scramble=orders[i%orders.length].map(at=>parts[at]);
      const sentence=chunks=>{
        const text=chunks.join(' ');
        return text[0].toUpperCase()+text.slice(1)+'.';
      };
      const [a,b,c,d]=parts,ans=sentence(parts);
      const choices=(stage===1?[[a,c,b],[b,a,c]]:[[a,b,d,c],[a,c,b,d]]).map(sentence);
      add(stage,{wordOrder:true,orderParts:parts,text:scramble.join(' / '),speech:scramble.join(', '),
        ask:'「'+meaning+'」の きほんの じゅんばんは？',ans,choices,
        hint,sub:meaning,explanation:hint+'「'+parts.join(' → ')+'」の じゅんだよ。'});
    };
    [
      ['わたしは ねこが すき。','I|like|cats','だれが → すき → なにを、の じゅんだよ。'],
      ['わたしは パンを たべる。','I|eat|bread','「たべる」を「パン」より さきに おこう。'],
      ['わたしは みずを のむ。','I|drink|water','I の つぎに「のむ」を おくよ。'],
      ['わたしは ボールを もっている。','I|have|a ball','「もっている」は have だよ。'],
      ['わたしは ほんを かく。','I|write|books','I の あとに する ことを おこう。'],
      ['あなたは うたを うたう。','you|sing|songs','You から はじめて、うたう ものを さいごに おこう。'],
      ['あなたは えいごを はなす。','you|speak|English','「はなす」を「えいご」より さきに おこう。'],
      ['わたしたちは サッカーを する。','we|play|soccer','We は「わたしたち」。つぎは する ことだよ。'],
      ['わたしたちは いぬが だいすき。','we|love|dogs','「だいすき」を まんなかに おこう。'],
      ['かれらは テニスを する。','they|play|tennis','They から はじめよう。'],
      ['ぼくは げんきです。','I|am|fine','I と am は なかまだよ。'],
      ['あなたは やさしい。','you|are|kind','You の うしろは are だよ。'],
      ['かのじょは しあわせです。','she|is|happy','She の うしろには is を おこう。'],
      ['かれは せんせいです。','he|is|a teacher','「だれ」を さきに いおう。'],
      ['これは りんごです。','this|is|an apple','This は「これ」。つぎは is だよ。'],
      ['あれは わたしの かばんです。','that|is|my bag','That は「あれ」だよ。'],
      ['わたしたちは ともだちです。','we|are|friends','We の あとは are を つかうよ。'],
      ['かれらは がっこうに いる。','they|are|at school','ばしょは さいごに おこう。'],
      ['わたしは はやく はしれる。','I|can|run fast','can の あとに できる ことを おこう。'],
      ['かのじょは およげる。','she|can|swim','だれが → できる → なにを、の じゅんだよ。'],
      ['かれは えが かける。','he|can|draw','can を まんなかに おこう。'],
      ['わたしは あした いく。','I|will|go tomorrow','will の あとは これから する ことだよ。'],
      ['わたしたちは いま おどっている。','we|are|dancing now','いま している ことは are と ing を つなぐよ。'],
      ['わたしの いぬは はしっている。','my dog|is|running','My dog の あとに is を おこう。'],
      ['ミアは ピアノを ひく。','Mia|plays|the piano','なまえの あとに する ことを おくよ。']
    ].forEach((row,i)=>order(1,row,i));

    // Distinguish time, people and places before moving on to inference.
    [
      ['I get up at six and leave home at eight.','なんじに おきる？','At six.','At eight.','At seven.','get up は「おきる」。おきるのは いえを でる まえだよ。'],
      ['Mia likes tea, but Ken likes milk.','ケンが すきなのは？','Milk.','Tea.','Water.','but の あとに ケンの ことが かいてあるよ。'],
      ['We play tennis on Sundays.','なんようびに テニスを する？','On Sundays.','On Saturdays.','On Mondays.','ようびの まえに on が あるよ。'],
      ['My aunt lives in Kyoto. I live in Kobe.','おばさんが すんでいるのは？','Kyoto.','Kobe.','Tokyo.','My aunt は「わたしの おばさん」だよ。'],
      ['The pencil is in the box on the desk.','はこの なかに あるのは？','The pencil.','The desk.','The bag.','in は「なか」、on は「うえ」だよ。'],
      ['My sister has two cats and three dogs.','ペットは あわせて なんびき？','Five.','Two.','Three.','ねこと いぬの かずを たそう。'],
      ['I like apples, but I do not like pears.','すきでは ないのは？','Pears.','Apples.','Both fruits.','do not の あとが「しない」ことだよ。'],
      ['Ben can swim, but he cannot skate.','ベンに できるのは？','Swimming.','Skating.','Both sports.','can は「できる」、cannot は「できない」だよ。'],
      ['The boys are making lunch in the kitchen.','いま なにを している？','Cooking.','Eating.','Cleaning.','making lunch は「おひるを つくっている」だよ。'],
      ['My mother teaches math at a school.','おかあさんの しごとは？','A teacher.','A doctor.','A cook.','teaches は「おしえる」。どこで はたらくかな。'],
      ['I walked to school yesterday, but today I took a bus.','きのうは どうやって がっこうに いった？','On foot.','By bus.','By bike.','yesterday は「きのう」。walked は「あるいた」だよ。'],
      ['Ken lost his pen, so Mia gave him one.','ペンを くれたのは？','Mia.','Ken.','Both of them.','gave は「あげた」。その まえの なまえを みよう。'],
      ['We left at nine and arrived at eleven.','なんじかん かかった？','Two hours.','Nine hours.','Eleven hours.','left は「しゅっぱつした」、arrived は「ついた」だよ。'],
      ['They saw a movie after lunch.','さきに したのは？','Eating lunch.','Watching a movie.','Going home.','after lunch は「おひるの あとに」だよ。'],
      ['I stayed home because it was raining.','いえに いたのは なぜ？','Because of the rain.','Because of the sun.','Because of the heat.','because の あとに わけが あるよ。'],
      ['We will visit Nara next week.','いつ ならに いく？','Next week.','Last week.','This week.','will は これからの こと。next は「つぎの」だよ。'],
      ['The train is faster than the bus.','はやいのは どちら？','The train.','The bus.','They are equally fast.','faster than は「より はやい」だよ。'],
      ['I have three books. Yui has two more than I do.','ユイは なんさつ もっている？','Five books.','One book.','Two books.','two more は「さらに ふたつ」だよ。'],
      ['Tom is the tallest of the three boys.','トムより せが たかいのは なんにん？','None.','One.','Two.','the tallest は「いちばん せが たかい」だよ。'],
      ['I went to the library to find a map.','としょかんに いった もくてきは？','To find a map.','To draw a map.','To meet a friend.','to の あとの うごきを さがそう。'],
      ['This picture was painted by my brother.','えを かいたのは？','My brother.','My father.','My friend.','was painted by は「だれかに かかれた」だよ。'],
      ['I have lived here since I was five. Now I am ten.','ここに すんで なんねん？','Five years.','Ten years.','Fifteen years.','since は「そのときから」。いまの としから ひこう。'],
      ['If it rains, we will play inside.','あめなら どこで あそぶ？','Indoors.','Outdoors.','In the river.','if は「もし」。あめの ときの ばしょを さがそう。'],
      ['The girl who is reading by the window is Emma.','エマが しているのは？','Reading.','Writing.','Dancing.','who の あとは どの おんなのこかを しめしているよ。'],
      ['My bike was broken, so I had to walk to school.','あるいたのは なぜ？','My bike was broken.','I missed my bus.','I lost my shoes.','so は「だから」。その まえが わけだよ。']
    ].forEach(([text,ask,ans,a,b,hint])=>add(2,{
      text,speech:text,ask,ans,choices:[a,b],hint,sub:ask,explanation:hint+'こたえは「'+ans+'」だよ。'
    }));

    [
      ['ケンは まいあさ はしる。','Ken|runs|every|morning','ひとりの なまえの あとは runs。いつかは さいごだよ。'],
      ['わたしの あねは コーヒーを のまない。','my sister|does|not|drink coffee','does not の あとは もとの かたちの drink だよ。'],
      ['わたしは えいがを みていた。','I|was|watching|a movie','そのとき していた ことは was と ing を つなぐよ。'],
      ['わたしたちは きのう こうえんに いった。','we|went|to|the park yesterday','went は go の むかしの かたちだよ。'],
      ['わたしは こんや きみに でんわする つもりだ。','I|am|going to|call you tonight','よていは am going to の あとに おこう。'],
      ['あなたは この ほんを かうべきだ。','you|should|buy|this book','should の あとに すすめる ことを おこう。'],
      ['ここで はしっては いけない。','you|must|not|run here','しては いけない ことは must not の あとだよ。'],
      ['わたしは いつか りょこうしたい。','I|want|to|travel someday','want と to を つなぐと「したい」だよ。'],
      ['わたしたちは うたうことを たのしむ。','we|enjoy|singing|songs','enjoy の あとは ing の かたちだよ。'],
      ['この はこは あの はこより おもい。','this box|is heavier|than|that one','くらべる あいては than の あとに おこう。'],
      ['ここは まちで いちばん ふるい みせだ。','this|is|the oldest|shop in town','the oldest は「いちばん ふるい」だよ。'],
      ['わたしは あなたと おなじくらい せが たかい。','I|am|as tall|as you','おなじ くらいの ときは as で tall を はさむよ。'],
      ['ユイは わたしに はがきを くれた。','Yui|gave|me|a postcard','gave の あとは うけとる ひと、つぎに ものだよ。'],
      ['わたしは かれに まつように たのんだ。','I|asked|him|to wait','asked の あとは ひと、その あとが たのんだ ことだよ。'],
      ['ははは わたしを しあわせに してくれる。','my mother|makes|me|happy','makes me の あとは わたしの きもちだよ。'],
      ['この いえは おじが たてた。','this house|was|built by|my uncle','「たてられた」は was built だよ。'],
      ['この うたは みんなに あいされている。','this song|is|loved by|everyone','あいしている ひとを by の あとに おこう。'],
      ['わたしは もう しゅくだいを おえた。','I|have|already finished|my homework','「もう おえた」は have already finished だよ。'],
      ['かのじょは ここに 3ねん すんでいる。','she|has lived|here for|three years','ずっと つづく ことは has lived。ながさは for で しめすよ。'],
      ['わたしは カナダに 2かい いった ことが ある。','I|have|been to|Canada twice','「いった ことが ある」は have been to だよ。'],
      ['わたしは おとうとが どこに いるか しっている。','I know|where|my brother|is','ぶんの なかの where の あとは my brother、つぎに is だよ。'],
      ['わたしが きのう かった ほんは おもしろい。','the book|I|bought yesterday|is interesting','どの ほんかを しめす ことばは the book の すぐ あとだよ。'],
      ['ピアノを ひく おとこのこは ケンだ。','the boy|who plays|the piano|is Ken','who で はじまる まとまりを the boy に つなげよう。'],
      ['もし あめなら わたしは いえに いる。','I|will|stay home if|it rains','これからの ことでも if の なかは rains を つかうよ。'],
      ['わたしは とりの ように とべたらなあ。','I|wish|I could|fly like a bird','いま できない ことを ねがう ときは I wish と could を つなぐよ。']
    ].forEach((row,i)=>order(3,row,i));
  }
""";
}
