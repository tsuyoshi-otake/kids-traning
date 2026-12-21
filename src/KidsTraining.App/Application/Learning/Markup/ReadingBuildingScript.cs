namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ReadingBuildingScript = """
  readingBuildings(art){
    const {path:p,dot:c,oval:o,rect:r,stamp:s,text,add,ink,leaf,water,red,cream,gold,tan}=art;
    add('house','家',()=>[r(16,41,68,48,cream,ink),p('M4 43L50 7 96 43Z',red,ink),r(29,55,17,16,water,ink),r(57,56,17,33,tan,ink)]);
    add('schoolHouse','校舎',()=>[r(5,32,90,55,cream,ink),r(33,8,34,79,'#ffcc98',ink),r(41,65,18,22,water,ink),
      ...[12,74].flatMap(x=>[r(x,43,14,11,water),r(x,63,14,11,water)]),s('clock',50,29,32)]);
    add('bridge','橋',()=>[p('M3 67Q50 17 97 67V80Q50 30 3 80Z',tan,ink),p('M5 66V41Q50 1 95 41V66M50 22V42M25 30V49M75 30V49','none','#bb4d2a',5)]);
    for(const [id,name,shade] of [['bakery','パン屋','#b94530'],['florist','花屋','#227b6a']]){
      add(id,name,()=>[
        r(10,26,80,65,'#ffedbc',ink,3),r(19,51,37,31,'#b8e6ff',ink,2),r(64,49,18,42,'#986744',ink,2),
        r(68,54,10,19,'#bdedfe'),c(69,80,2,gold),r(3,87,94,8,tan,ink,2),
        ...Array.from({length:7},(_,i)=>p('M'+(8+i*12)+' 27h12v12q-6 11 -12 0Z',i%2?cream:shade,ink,1.4)),
        r(9,4,82,22,shade,ink,2,6),text(50,21,id==='bakery'?'パン':'はな',cream,17),
        ...(id==='bakery'?[o(37,69,17,10,'#d78536','#814620',2),
          p('M31 62l-5 7M41 60l-6 8M50 63l-5 7','none',cream,3)]:
          [s('flower',30,66,30),s('whiteFlower',45,63,27)])]);
    }
    add('temple','お寺',()=>[r(22,60,56,32,'#b55339',ink),r(31,32,38,29,'#b55339',ink),p('M9 35Q34 32 50 6Q64 32 91 35ZM2 63L50 35 98 63Z','#456861',ink),r(40,65,20,26,cream)]);
    add('steepHouse','急なやねの家',()=>[r(22,64,56,29,tan,ink),p('M5 72L50 4 95 72Z','#5486a5',ink),
      p('M6 71L50 5 94 71','none','#fff',10),r(41,70,18,23,cream,ink)]);
    add('slidingSnow','すべり落ちる雪',()=>[s('steepHouse',38,60,72),p('M66 16L93 62m-17-7 17 7-1-17','none','#27759f',5)]);
    add('eaves','軒',()=>[p('M3 12L69 12 96 43H3Z','#516a71',ink),r(7,44,57,46,cream,ink),s('drop',86,56,16)]);
    add('window','まど',()=>[r(6,9,88,80,'#b8efff','#925730',6),s('cloud',34,37,46),p('M50 11V89M6 48H94','none','#925730',5)]);
    add('rainWindow','まどの外にふる雨',()=>[
      r(6,9,88,80,'#9ab9d0','#925730',6),s('cloud',32,25,48),s('cloud',71,29,44),
      ...[[25,36],[41,29],[70,35],[82,24],[23,61],[38,69],[65,56],[83,66]].map(
        ([x,y])=>p('M'+x+' '+y+'l-5 11','none','#246da7',4)),
      p('M50 11V89M6 48H94','none','#925730',5)]);
    add('windowSun','あけたカーテンから入る日の光',()=>[s('window'),s('sun',34,30,36),
      p('M7 8H38Q36 32 15 54L27 91H5ZM93 8H62Q64 32 85 54L73 91H95Z','#728dd6',ink,2),
      p('M6 54H17M83 54H94','none',gold,5),p('M22 40L54 98H98L42 33Z','#ffea7dbb'),
      p('M2 6H98','none','#84533b',5)]);
    add('openWindow','あいたまど',()=>[r(6,9,88,80,'#b8efff','#925730',6),s('cloud',70,37,46),
      r(7,10,42,78,'#83c7ec','#925730',5),p('M7 48H49','none','#925730',4),
      p('M17 31L28 20M20 39L36 23','none','#e5faff',3)]);
    add('openWind','風が入る窓',()=>[s('openWindow',40,42,76),s('wind',68,68,66)]);
    add('curtains','しめたカーテン',()=>[r(7,9,86,79,'#fff3b5'),
      p('M7 8H48V91Q41 85 34 91T20 91T5 91ZM93 8H52V91Q59 85 66 91T80 91T95 91Z','#47588c','#202f50',2),
      p('M19 11L17 81M34 11V84M66 11V84M81 11L83 81','none','#324371',5),
      p('M2 6H98','none','#442e29',5)]);
    add('door','戸',()=>[r(19,4,62,90,'#da905c','#915138',4),r(29,14,42,29,'#a5dffa','#754b34'),c(65,62,5,gold,ink)]);
    add('openDoor','開いた戸',()=>[r(18,5,63,90,'#c9effd','#924e30',5),p('M19 6L51 18V83L19 94Z',tan,ink),c(45,56,4,gold,ink)]);
    add('chair','いす',()=>[r(15,7,14,75,tan,ink),r(16,54,69,14,tan,ink),r(68,68,12,24,tan,ink),r(16,68,12,24,tan,ink)]);
    add('chairCat','いすの上のねこ',()=>[s('chair'),s('cat',54,28,56)]);
    add('returnBox','本をかえすはこ',()=>[s('box'),s('book',51,56,54)]);
    add('mat','マット',()=>[p('M18 28H82L98 76H2Z',water,ink),p('M22 43H76M20 60H82','none',cream,4)]);
    add('wetCloth','布のしずく',()=>[s('mat'),c(57,54,6,'#2262a5'),c(36,39,3,'#2262a5')]);
    const shelf=()=>[r(6,6,88,87,'#ffdfaa','#945e3b',5),p('M9 33H92M9 64H92','none','#945e3b',4)];
    for(const [id,level] of [['highToy',17],['lowToy',76],['shelfCar',46]])add(id,'たなのおもちゃ',()=>[...shelf(),s('car',52,level,38)]);
    add('reach','手がとどかない',()=>[r(23,20,72,78,'#ffcf9e','#955b38',4),r(50,1,17,18,red,ink),r(69,1,13,18,water,ink),
      p('M23 46H96M23 73H96','none','#955b38',4),s('little.wave',28,67,72)]);
    add('fetch','本を取る',()=>[r(52,21,43,76,'#ffcf9e','#955b38',4),r(68,1,13,18,water,ink),s('older.wave',37,50,98),s('book',75,18,40)]);
    for(const [id,y] of [['highArt',30],['lowArt',67]])add(id,'絵と子ども',()=>[s('little',26,68,64),s('picture',70,y,52)]);
    add('swing','ぶらんこ',()=>[p('M7 94L23 8H77L93 94','none','#c85732',6),p('M32 8V67H68V8','none',ink,3),r(24,66,52,8,'#fc8348',ink)]);
    add('slide','すべりだい',()=>[p('M9 91V20H28V92M9 43H28M9 65H28','none',ink,5),p('M28 19C58 20 50 83 92 83','none','#3684ba',13)]);
    add('bar','鉄ぼう',()=>[p('M15 91V24H85V91','none',ink,6),p('M3 24H97','none',water,6)]);
    add('flag','はた',()=>[p('M21 7V95','none',ink,6),p('M23 9H91L74 31 91 53H23Z',red,ink)]);
    add('raisedFlag','赤いはたを高く上げる',()=>[s('flag',81,27,53),s('adult.wave',38,62,73)]);
    add('boat','きいろいふね',()=>[p('M3 42H97L74 76H24Z',gold,ink),p('M14 51H87','none','#fff3ba',4)]);
    add('blueBoat','青い紙の船',()=>[p('M5 47L50 62 95 47 72 77H27Z',water,ink),p('M22 53L50 18 78 53 50 63Z','#2681cf',ink)]);
    add('woodCar','木の車',()=>[r(7,40,86,30,tan,ink),r(21,22,47,26,tan,ink),c(24,73,12,ink),c(76,73,12,ink)]);
    for(const [id,color] of [['umbrella','#3e8bdd'],['redUmbrella',red]])add(id,'かさ',()=>[p('M50 8V76a10 10 0 0 0 20 0','none',ink,5),
      p('M3 51Q5 15 50 15Q95 15 97 51Q81 43 67 51Q50 43 33 51Q17 43 3 51Z',color,ink),p('M33 50Q31 25 50 15Q69 26 67 50','none',ink,1.7)]);
    // The tilted handle meets Rina's outstretched hand on the right. Mai is on the left.
    add('sharedUmbrella','雨の中、右のりなが左のまいにかさをかたむける',()=>[
      s('umbrella',48,41,99,false,-15),s('friend.worry',24,72,46),s('peer.offer',74,71,48,true)]);
    add('carriedUmbrella','かさを持つ',()=>[s('umbrella',60,41,84),s('friend.carry',35,66,60)]);
    add('flyingUmbrella','風でとぶ青いかさ',()=>[s('wind',28,70,55),s('umbrella',63,37,72,false,37)]);
    add('wetEntry','入口のぬれたゆか',()=>[s('door',43,44,86),o(62,87,34,7,water,'#307aa0',2),
      o(28,94,11,3,water),s('drop',76,61,22),s('drop',90,75,12)]);
    add('cover','かさとふくろ',()=>[p('M36 15H63L54 86H46Z',water,ink),r(30,28,40,66,'#def7ff99',ink)]);
    add('cap','ぼうし',()=>[p('M10 68Q8 15 47 15Q86 15 83 59L97 66Q77 74 10 68Z',red,ink)]);
    add('glove','手袋',()=>[p('M27 88V64Q-2 30 25 39L32 45V22C32-6 80-6 80 29Q86 55 71 69V88Z',red,ink),r(24,76,52,17,cream,ink)]);
    for(const [id,color] of [['redShoes',red],['blueShoes','#3184d3'],['shoes','#9a6350']])add(id,'くつ',()=>[
      ...[0,37].map(y=>p('M13 '+(16+y)+'Q42 '+(27+y)+' 49 '+(8+y)+'L85 '+(26+y)+'Q92 '+(43+y)+' 75 '+(43+y)+'H13Z',color,ink))]);
    add('shoeStone','くつの中のいし',()=>[s('shoes'),s('stone',31,11,37)]);
    add('looseShoe','ほどけた靴ひも',()=>[s('shoes'),p('M62 60Q23 70 29 96M62 60Q97 58 91 91','none',cream,4)]);
    add('boots','ながぐつ',()=>[0,38].map(x=>p('M'+(6+x)+' 13h28v41l16 10q6 7 0 20H'+(6+x)+'Z',gold,ink)));
    add('stick','ぼう',()=>[r(46,3,8,94,tan,ink)]);
    add('pinwheel','かざぐるま',()=>[s('stick'),p('M50 42L9 16H50V42L85 4V42H50L89 74H50V42L10 79V42Z',red,ink),c(50,42,6,gold)]);
    add('top','こま',()=>[s('stick'),p('M7 38H93L50 83Z',red,ink),o(50,38,43,12,gold,ink),r(46,9,8,29,tan,ink)]);
    add('kite','たこ',()=>[p('M50 73Q64 81 36 96','none',ink,3),p('M50 3L90 30 50 82 10 30Z',red,ink),p('M10 30H90M50 4V82','none',cream,3)]);
    add('brokenKite','きれたいと',()=>[s('kite',67,31,60),p('M8 89L35 71M40 55l-10-9m19 26 7 10','none',ink,4)]);
    add('rope','なわ',()=>[p('M14 19V63C14 105 86 105 86 63V19','none','#d16440',5),r(9,7,10,34,water),r(81,7,10,34,water)]);
    add('coil','まるくしたなわ',()=>[28,36,44].map(j=>c(50,50,j,'none','#cc6e44',5)));
    add('basketBall','かごのボール',()=>[s('ball',49,38,81),p('M6 43H94L82 91H18Z',tan,ink),p('M12 60H88M16 76H84','none',cream,4)]);
    add('roomToy','へやであそぶ',()=>[s('house')]);
    add('clock','時計',()=>[c(50,50,43,'white',ink,5),p('M50 20V50L74 57','none',ink,6)]);
    add('ticking','動く時計',()=>[s('clock'),p('M66 21Q83 23 82 44l-9-8m9 8 9-9','none',red,5)]);
    add('cancelled','中止',()=>[s('ball'),p('M13 13L87 87M13 87L87 13','none',red,9)]);
    add('farDrum','小さい音',()=>[s('drum',39,50,45),s('wave',72,50,23)]);
    add('nearDrum','大きい音',()=>[s('drum',35,50,72),s('wave',79,50,56)]);
    add('switch','スイッチ',()=>[r(23,7,54,86,cream,ink),r(35,22,30,50,'white',ink),r(35,50,30,22,water,ink)]);
    add('helmet','武士のかぶと',()=>[p('M10 84Q31 2 50 18Q75 2 90 84Z',ink),p('M5 9Q47 64 95 9L53 69Z',gold,ink)]);
    add('can','空きかん',()=>[r(23,15,54,73,'#b1cddc',ink,4,11),r(23,35,54,34,water),o(50,16,26,8,cream,ink)]);
    add('towel','タオル',()=>[r(22,11,56,77,'#88ceeb',ink),p('M22 24H78M22 74H78','none',cream,4)]);
    add('waterCan','じょうろ',()=>[
      p('M37 38C29 2 76 2 69 38M69 42C105 27 99 82 70 75','none',ink,10),
      p('M37 38C29 2 76 2 69 38M69 42C105 27 99 82 70 75','none','#67cbb3',5),
      p('M35 75L9 40 15 34 35 52V34H76V79Q56 89 35 79Z','#51b899',ink,3),
      p('M4 39L14 27 20 38 13 46Z',gold,ink,2.5),o(55,34,21,5,'#27505b',ink),
      p('M42 46V71','none','#9aecda',4),r(48,45,18,31,'#d9f3ec',ink,2,5)]);
    add('eraser','けしごむ',()=>[r(23,5,54,87,'white',ink,3,6),r(23,45,54,43,water,ink)]);
    add('sharpener','えんぴつけずり',()=>[r(25,12,57,74,water,ink,3,9),c(53,36,15,ink),r(29,60,49,20,'#fff')]);
    add('pencilCase','ふでばこ',()=>[r(8,16,84,68,'#f37873',ink,3,8),r(12,20,76,29,'#fee2bb',ink),s('pencil',51,66,55,false,45)]);
    add('glue','のり',()=>[r(24,41,52,48,cream,ink),r(20,25,60,18,red,ink),text(50,72,'のり',ink,21)]);
    add('butterflyFlower','白い花にちょう',()=>[s('whiteFlower',50,61,77),o(41,19,10,16,gold,ink),o(60,19,10,16,gold,ink),r(48,11,6,23,ink)]);
  }
""";
}
