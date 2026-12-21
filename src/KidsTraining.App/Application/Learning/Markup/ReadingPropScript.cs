namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ReadingPropScript = """
  readingProps(art){
    const {h,path:p,dot:c,oval:o,rect:r,stamp:s,text,add,ink,leaf,water,red,cream,gold,tan}=art;
    this.readingNature(art);
    this.readingAnimals(art);
    this.readingBuildings(art);
    this.primaryActionScenes(art);
    const symbols={
      '🍌':'バナナ','🍞':'パン','🍙':'おにぎり','🍑':'もも','🍚':'朝ごはん',
      ant:'🐜アリ',ball:'⚽まり',bamboo:'🎋竹',bell:'🔔鈴',beetle:'🪲カブトムシ',
      book:'📘本',broom:'🧹ほうき',brush:'🪥はブラシ',brushPaint:'🖌️ふで',
      bus:'🚌バス',butter:'🧈バター',candle:'🕯️ろうそく',car:'🚗車',carrot:'🥕にんじん',
      cheese:'🧀チーズ',chestnut:'🌰くり',clap:'👏はくしゅ',compass:'🧭方角',drum:'🥁太鼓',
      fox:'🦊きつね',grasshopper:'🦗ばった',hall:'🏛️市役所',ice:'🧊氷',key:'🔑鍵',lamp:'💡電灯',
      leaf:'🍂落ち葉',letter:'✉️手紙',marker:'🖊️ペン',memo:'📝メモ',milk:'🥛牛にゅう',moon:'🌙月',
      notebook:'📓ノート',openBook:'📖本',paint:'🎨絵の具',pencil:'✏️えんぴつ',penguin:'🐧ペンギン',
      phone:'☎️電話',piano:'🎹ピアノ',play:'🎭劇',sandwich:'🥪サンドイッチ',scissors:'✂️はさみ',
      shop:'🏪店',shrine:'⛩️じんじゃ',sing:'🎵歌',snowflake:'❄️雪',squirrel:'🐿️りす',
      star:'⭐星',steps:'👣足あと',sunflower:'🌻ひまわり',tea:'🍵お茶',thermometer:'🌡️温度計',
      ticket:'🎫けん',train:'🚃電車',tulip:'🌷チューリップ',turtle:'🐢かめ',wash:'🧼手あらい'
    };
    for(const [id,value] of Object.entries(symbols)){
      const glyph=value.match(/^\p{Extended_Pictographic}\uFE0F?/u)?.[0]||id;
      add(id,value.slice(glyph===id?0:glyph.length),()=>[h('text',{x:50,y:74,fontSize:66,textAnchor:'middle',
        fontFamily:'Segoe UI Emoji, Apple Color Emoji, Noto Color Emoji, sans-serif'},glyph)]);
    }
    add('ask','',()=>[c(50,50,34,cream,'#c88939',3),text(50,70,'？','#9c4d1f',56)]);
    add('shell','貝',()=>[
      p('M7 48Q3 37 16 32Q15 19 29 19Q36 6 50 14Q62 5 71 19Q85 16 85 32Q100 38 92 51L61 84H39Z','#ffaf8d','#8e4333',4),
      p('M17 33L43 76M30 19L46 75M50 14V74M71 19L54 75M85 32L57 76','none','#fff2ca',5),
      p('M26 87Q50 61 74 87Q53 94 26 87Z','#ee7a62','#8e4333',4)]);
    add('quiz','クイズ',()=>[s('ask')]);
    add('plate','おさら',()=>[o(50,68,46,19,'#fff',ink),o(50,66,34,11,'#e3f6ff',water)]);
    add('peachPlate','おさらにもも',()=>[s('plate'),s('🍑',50,45,62)]);
    add('ballPlate','おさらに白い玉',()=>[s('plate'),s('whiteBall',50,48,58)]);
    add('cup','水の入ったコップ',()=>[s('emptyCup'),p('M23 42H77L72 83H28Z',water)]);
    add('emptyCup','空のコップ',()=>[p('M15 12H85L76 88H24Z','#fcffff',ink,4)]);
    add('iceCup','氷を入れる',()=>[s('cup'),s('ice',47,36,44)]);
    add('crumb','えさ',()=>[c(41,57,21,tan),c(63,40,15,gold)]);
    add('feed','えさ',()=>[s('plate'),s('crumb',51,53,56)]);
    add('breadSlice','パン',()=>[s('🍞',50,50,65)]);
    add('flour','小麦こ',()=>[s('plate'),p('M18 64L50 22 82 64Z',cream,'#d2ab80')]);
    add('bean','まめ',()=>[o(50,48,27,20,cream,'#b38a53',3)]);
    add('plump','ふくらんだまめ',()=>[o(50,48,44,35,cream,'#b38a53',3)]);
    add('wrinkle','しわのあるまめ',()=>[s('bean'),p('M38 35q10 5 2 13t4 12M54 34q12 3 3 14t3 12','none',tan,3)]);
    add('bag','ふくろ',()=>[p('M24 7H76L68 26C98 57 99 92 51 92S3 58 32 26Z','#fed08b','#7e5536'),r(27,22,46,7,red)]);
    add('bagAcorn','ふくろのどんぐり',()=>[s('bag'),s('acorn',50,60,53)]);
    add('tornBag','あなのあいたふくろ',()=>[s('bag'),o(62,76,14,10,'#765131')]);
    for(const [id,name,color] of [['box','箱','#e3ac64'],['redBox','赤いはこ',red],['blueBox','青いはこ','#429bd6']])
      add(id,name,()=>[r(11,30,78,57,color,ink,3,4),r(5,16,90,21,color,ink,3,3),r(22,21,50,4,'#ffffff99')]);
    add('whiteBall','白い玉',()=>[c(50,50,36,'#fff',ink)]);
    add('redShapes','まるとほし',()=>[s('redBox'),c(33,60,13,cream),s('star',65,60,43)]);
    add('blueStar','ほし',()=>[s('blueBox'),s('star',50,60,46)]);
    add('blueBlocks','つみき',()=>[s('blueBox'),p('M28 58L50 39 72 58Z',gold),r(31,60,19,19,red),r(51,60,19,19,cream)]);
    add('redCar','くるま',()=>[s('redBox'),s('car',50,60,56)]);
    add('redToyCar','赤い車のおもちゃ',()=>[
      p('M6 68V46L21 43L35 22H63L76 43L94 51V68Z','#e43830',ink,3),
      p('M30 42L39 28H47V42ZM53 28H60L69 42H53Z','#b3e5ff',ink,2),
      c(26,69,12,ink),c(75,69,12,ink),c(26,69,5,cream),c(75,69,5,cream)]);
    add('redMarbleBox','赤い玉',()=>[s('box'),c(50,61,18,red,ink)]);
    add('whiteMarbleBox','白い玉',()=>[s('box'),c(50,61,18,'#fff',ink)]);
    add('bothBalls','大小の玉',()=>[s('redBox'),c(36,61,18,gold,ink),c(69,66,9,gold,ink)]);
    add('bigBall','大きな玉',()=>[s('blueBox'),c(50,61,18,gold,ink)]);
    add('carry','二人で運ぶ',()=>[s('child',25,53,69),s('peer',75,53,69,true),s('box',50,61,46)]);
    add('wrapped','白いひもでしばった箱',()=>[s('box'),p('M50 17V86M12 55H89','none','white',7)]);
    for(const id of ['cords','lengths'])add(id,'赤、青、白のひも',()=>[r(2,7,96,86,'#d5b78a'),...[red,'#2365bb','white'].map((color,i)=>
      id==='lengths'?r(8,21+25*i,[54,31,82][i],8,color):o(50,23+25*i,31,9,'none',color,6))]);
    add('paper','紙',()=>[r(15,6,70,88,'white',ink,3,5)]);
    add('ruled','線を引いた紙',()=>[s('paper'),p('M20 50H80','none',ink,3)]);
    add('outline','下がき',()=>[s('paper'),p('M25 75V46L51 23 75 46V75ZM25 46H75','none',ink,2)]);
    add('picture','絵',()=>[s('paper'),s('house',50,52,68)]);
    add('pictureWords','ことばをつけた絵',()=>[s('picture'),p('M25 84H71','none',ink,4)]);
    add('wallArt','かべの絵',()=>[s('picture'),r(37,3,26,9,gold),r(37,87,26,9,gold)]);
    add('portrait','妹の写真',()=>[s('paper'),s('little',50,49,70)]);
    for(const [id,item,name] of [['catPaper','cat','ねこの絵'],['starPaper','star','ほしの絵'],['moonPaper','moon','つきの絵'],['flowerPhoto','flower','花の写真']])
      add(id,name,()=>[s('paper'),s(item,51,51,67)]);
    add('blueRibbon','青いリボン',()=>[
      p('M43 42L19 83L34 78L40 88L51 56L62 88L68 78L83 83L58 42Z','#166bde',ink,3),
      p('M49 39C17 13 5 8 7 42S16 71 49 53C83 71 95 76 93 42S83 13 49 39Z','#348aff',ink,3),
      p('M23 38L47 46L25 50M77 38L53 46L75 50','#1658af'),
      r(40,34,20,24,'#61b9ff',ink,3,6)]);
    add('catRibbon','青いリボンをかきたしたねこの絵',()=>[s('catPaper'),s('blueRibbon',50,70,36)]);
    add('lunchBox','おべんとうのはこ',()=>[
      r(7,34,86,45,'#ffe3aa',ink,3,13),r(5,24,90,28,'#ef7766',ink,3,13),
      r(42,24,16,55,'#69c3b3',ink,2,4),p('M18 34H34M66 34H82','none',cream,3)]);
    add('moonBunny','つきとうさぎの絵',()=>[s('moonPaper'),s('whiteRabbit',60,67,37)]);
    add('windPaper','とんでいくかみ',()=>[s('wind',29,55,54),s('paper',70,35,58,false,28)]);
    add('weightedPaper','かみの上のいし',()=>[s('paper'),s('stone',50,45,58)]);
    add('wax','白くうかぶ絵',()=>[r(10,9,80,82,'#4084cf',ink),p('M22 72V44L50 21 78 44V72ZM22 44H78','none','white',5)]);
    for(const [id,name,color] of [['redPaper','赤い紙',red],['bluePaper','青い紙',water],['colorPaper','色紙','#f894ad']])
      add(id,name,()=>[r(8,8,84,84,color,ink,3)]);
    add('redCut','切った赤い紙',()=>[p('M9 10H91L9 72ZM91 26V91H9Z',red,ink)]);
    add('blueFold','おった青い紙',()=>[p('M8 9H92L8 91Z',water,ink)]);
    add('fold','半分におる',()=>[s('paper'),p('M15 48H85L15 92Z','#ffadc1',ink)]);
    add('quarter','四つにおる',()=>[s('colorPaper'),p('M8 50H92M50 8V92','none',ink,2)]);
    add('roundCut','かどを丸く切る',()=>[r(6,11,58,67,'#f894ad',ink,2,13),s('scissors',76,64,53)]);
    add('cutout','ひらく',()=>[r(8,8,84,84,'#f894ad',ink,2,19),p('M8 50H92M50 8V92','none',ink,1)]);
    add('strips','ほそく切った紙',()=>[r(10,21,80,13,gold,ink),r(10,46,80,13,gold,ink),r(10,71,80,13,gold,ink)]);
    add('ring','紙のわ',()=>[c(50,50,32,'none','#a44e2a',17),c(50,50,32,'none',gold,12)]);
    for(const [i,id] of ['circle','eyes','face'].entries())add(id,['まる','め','くち'][i],()=>[c(50,50,43,'white',ink,5),
      ...(i?[c(32,42,5,ink),c(68,42,5,ink)]:[]),...(i>1?[p('M28 62Q50 92 72 62','none',ink,5)]:[])]);
    for(const [id,item,name] of [['birdBook','sparrow','鳥'],['fishBook','fish','魚'],['animalBook','bear','動物'],['starBook','star','星']])
      add(id,name+'の本',()=>[r(13,8,76,85,'#187796',ink,3,7),r(25,17,55,58,cream),s(item,52,45,52),r(20,82,67,7,cream)]);
    add('darkBook','暗い部屋の絵本',()=>[s('openBook'),r(2,2,96,96,'#253958cf')]);
    add('bookBox','箱と本',()=>[s('box'),s('book',50,40,62)]);
    add('boardBox','箱の底の板',()=>[s('bookBox'),r(8,82,84,11,'#8b5a31',ink)]);
    add('card','カード',()=>[r(5,21,90,58,'white',ink,3,5),c(24,48,13,water),p('M47 41H79M47 58H71','none',ink,5)]);
    add('cards','かるた',()=>[s('card',31,45,58,false,14),s('card',70,60,53,false,-25)]);
    add('checked','丸をつけた表',()=>[s('paper'),p('M16 30H84M16 57H84M50 6V94','none',ink,2),c(32,43,11,'none',red,4)]);
    add('packet','まいた日をかいたふくろ',()=>[s('paper'),s('flower',50,35,49),text(50,82,'月 日',ink,17)]);
    add('plantTag','花とふだ',()=>[s('flower',33,53,90),r(73,47,5,43,tan),r(53,31,45,27,cream,ink),p('M62 44H89','none',ink,3)]);
    add('flowerNote','花の写真と記録',()=>[s('flowerPhoto'),p('M24 82H75','none',ink,4)]);
    add('calendar','カレンダー',()=>[s('paper'),r(16,7,68,22,red),p('M33 4v13M66 4v13','none',ink,6)]);
    for(const [id,day] of [['calendarMon','月'],['calendarTue','火']])add(id,day+'ようび',()=>[s('calendar'),text(50,76,day,ink,46)]);
    add('closed','休み',()=>[s('calendar'),text(50,76,'休',red,46)]);
    for(const [id,label,sz,color] of [['notice','大きな字',48,ink],['tinyText','小さな字',16,ink],['faintText','うすい字',30,'#aaa']])
      add(id,label,()=>[s('paper'),text(50,51+sz*.34,'字',color,sz)]);
    for(const [id,label,color,width] of [['news','新聞',ink,4],['boldNews','太い題の新聞',ink,12],['redNews','赤い題の新聞',red,4]])
      add(id,label,()=>[s('paper'),p('M24 25H76','none',color,width),p('M25 44H76M25 57H76M25 70H63','none',ink,4)]);
    add('shaky','細く震えた文字',()=>[s('paper'),p('M23 34l8-3 8 4 10-6 5 4 9-3 12 2M23 52l12 3 3-5 11 2 16-3','none',ink,1.5)]);
    add('drawerLetters','引き出しの手紙',()=>[r(3,9,94,81,tan,ink),...Array.from({length:10},(_,i)=>s('letter',30+40*(i%2),21+14*Math.floor(i/2),32))]);
    add('roadMap','道の地図',()=>[r(4,9,92,82,'#a3d591',ink),p('M5 54H94M48 10V90','none',cream,12)]);
    add('parkMap','木と花だんの地図',()=>[s('roadMap'),s('tree',23,32,39),s('flower',73,72,37)]);
    add('northMap','方角のある地図',()=>[s('parkMap'),p('M72 43V16m-8 10 8-10 8 10','none',ink,4)]);
    add('shopMap','魚と花の地図',()=>[s('roadMap'),s('fish',24,30,40),s('flower',75,69,39)]);
  }
""";
}
