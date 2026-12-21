namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string PassageActionScript = """
  passageActionPictures(pair,art,worked,frames){
    const {h,stamp:s,path:p,dot:c,rect:r,oval:o,ink,red,gold,leaf,cream,water}=art;
    const {scene,actor,voice,props,photo,bicycle}=frames;
    const move=(x,y,...items)=>h('g',{transform:'translate('+x+' '+y+')'},...items);
    const line=(d,color=ink,width=2)=>p(d,'none',color,width);
    const sheet=(x,mark=false)=>move(x,0,s('paper',0,27,50),
      line('M-11 13h22m-22 7h16m-16 7h22m-22 7h22m-22 7h13','#678398',2),
      mark?line('M-11 23h16',red,3):null);
    const arrow=(x,y,back=false)=>h('g',{transform:'translate('+x+' '+y+') scale('+(back?-1:1)+' 1)'},
      line('M-11 0H11m-7 -6 7 6 -7 6','white',5),line('M-11 0H11m-7 -6 7 6 -7 6','#1f6184',2.6));
    const sound=x=>move(x,0,r(-14,6,28,42,'#39617a',ink,1.5,5),r(-10,10,20,9,'#daffea'),
      c(0,33,10,'#adc2da',ink,1.7),c(0,33,4,ink),c(6,14,2.5,red),s('wave',24,23,23));
    const stage=[p('M0 0H159V6H0Z','#81253d'),p('M0 0H34L14 28L24 50H0ZM159 0H125L145 28L135 50H159Z','#b63e52'),
      line('M0 51H159','#824c2c',5)];
    const gallery=(subject,x=55)=>move(x,0,r(-28,5,56,39,'#fff',ink,1.6),r(-24,9,48,31,'#d3f3ff'),
      s(subject,0,24,32),line('M-23 39H23',leaf,3));
    const desk=(x)=>move(x,0,line('M-23 51V32H23V51','#855427',4),r(-31,27,62,8,'#ebb677',ink,1.6));
    const note=(x)=>move(x,0,r(-15,8,30,37,'#fff',ink,1.7),line('M-10 14H10M-10 20H10M-10 26H3'));
    const talk=(place,who,listener,prop)=>scene(place,actor(who,37),voice(56),actor(listener,124,true),
      prop?s(prop,80,34,36):null);
    // Show what was done or seen. Hold back the decisive detail when
    // selecting it, rather than interpreting it, is itself the question.
    switch(pair){
      case '風景の写真／人物の写真': return [scene('room',...photo('tree')),scene(worked?'library':'room',...photo('friend'))];
      case '店の写真／学校に戻ってから': return [
        scene('table',...photo('shop')),
        scene('classroom',actor('child.point',29),gallery('shop',80),actor('peer',132,true))
      ];
      case '楽器やかばん／お知らせを届ける係': return [
        scene('room',...stage,s('drum',61,27,40),s('bag',103,28,41)),
        scene('room',actor('child.paper',80),worked?s('chair',34,29,45):null,worked?s('chair',126,29,45):null)
      ];
      case '昨日の夕方／今朝': return [
        scene('sunset',line('M0 49L159 32','white',4),actor('adult.walk',73)),
        scene('school',line('M0 49L159 32','white',4),actor('adult.talk',39),voice(57),actor('child',111,true))
      ];
      case '翌朝／夕方': {
        const backdrop=[r(32,7,95,37,'#86caeb',ink,1.5),s('cloud',58,17,33),s('cloud',99,14,24)];
        return [scene('room',...backdrop,worked?s('brushPaint',102,28,45):null),
          scene('room',...backdrop,...stage,line('M75 31q3 -4 6 0q3 -4 6 0'))];
      }
      case '今朝／私が店に着いたとき': return [
        scene('room',s('openDoor',36,26,50),actor('little.walk',68),actor('adult.call',121,true)),
        scene('room',s('shop',36,24,42),actor('little.box',78),actor('child.walk',127,true))
      ];
      case '音を聞いてごらん／それがやんだら': return [
        scene('room',actor('older.talk',34),voice(53),s('openWindow',88,24,42),actor('child',132,true)),
        scene('room',s(worked?'rainWindow':'openWindow',53,27,53),s('wave',88,25,25),actor('child',122,true))
      ];
      case '初めの一週間／次の週': return [0,1].map(i=>scene('library',sheet(63),
        i?p('M46 5H80L70 18H46Z','#efd788',ink,1.5):line('M52 13H74','#1d5e99',4),
        actor(i?'peer':'friend',116,true)));
      case '道のわき／目の高さ': return [
        scene('river',s('bridge',42,23,49),actor('friend.point',80),s('stone',115,41,19),s('grass',135,35,39)),
        scene('river',actor('child',40),s('bridge',117,21,45),
          worked?line('M58 18H79','#94630c'):null,worked?s('grass',88,28,55):null)
      ];
      case '朝寝ができる／今夜は、まだいい': return [
        scene('sunset',s('shop',45,28,50),actor('adult.smile',105,true)),
        scene('nightRoom',actor('adult',62),s('clock',107,29,43))
      ];
      case '何百人もの背中／その子に向かって': return [
        scene('gym',actor('child.paper',32),...[74,99,124].flatMap(x=>[
          r(x-10,33,20,17,'#597cb1',ink,1.2,5),c(x,26,11,'#503b35',ink,1.3)])),
        scene('gym',actor('child.talk',42),s('paper',42,37,24),voice(60),actor('little.paper',110,true))
      ];
      case '一言も話せなかった／紙を広げた': return [
        scene('classroom',actor('child.down',42),s('paper',42,38,23),actor('peer',111,true)),
        scene('table',sheet(51),s('calendar',96,27,45),s('pencil',121,30,35),c(94,29,5,'none',red,2))
      ];
      case '図書室／駅': return [
        scene('library',s('chair',39,32,37),actor('child.book',84),s('wave',123,24,24)),
        scene('plain',s('train',39,24,47),s('wave',73,22,26),actor('child.walk',112))
      ];
      case '葉の裏／昼と夕方': return [
        scene('garden',actor('child.carry',42),s('leaves',83,31,42),s('plantTag',126,28,46)),
        scene('sunset',actor('child.down',42),s('plantTag',89,28,47))
      ];
      case '好きな場面／どこまで知りたいか': return [
        talk('plain','child.talk','friend','openBook'),
        scene('plain',actor('child.book',38),voice(99,true),actor('friend.talk',119,true))
      ];
      case '電話なら／窓口なら': return [
        scene('room',actor('child.call',49),s('calendar',103,27,44)),
        scene('room',actor('child',37),actor('adult.talk',108,true),desk(108),voice(89,true))
      ];
      case '東の入り口／西の入り口': return [0,1].map(i=>scene('park',line('M49 49V13H110V49','#a2694b',5),
        actor('child.walk',79,i===1),s('memo',i?25:134,32,33),
        worked?arrow(80,10,i===1):null,worked&&!i?arrow(80,47,true):null));
      case '作品の横／出口で配る冊子': return [
        scene('room',gallery('tree'),note(113)),
        scene('room',s('openDoor',31,27,50),actor('adult.carry',74),s('book',102,27,27),actor('peer',134,true))
      ];
      case 'こんなに細かく／これだけで': return [
        scene('room',actor('little.talk',39),voice(58),actor('child.book',110,true)),
        scene('room',actor('child.smile',44),s('notebook',85,26,34),actor('little',121,true))
      ];
      case '時計が直った後／自分の頭': return [
        scene('gym',s('clock',51,27,48),s('clock',109,27,48)),
        scene('gym',actor('older.talk',78),line('M94 31L102 29L95 17','#565eac',5),c(95,17,3,'#ffd8aa',ink,1))
      ];
      case 'その一行／答えに困った': return [
        scene('classroom',actor('adult.point',42),sheet(85,true)),
        scene('classroom',actor('child.worry',53),s('shop',106,26,46))
      ];
      case '同じ数字／今日のトマト': return [
        props('openBook','pencil'),
        scene('table',actor('adult.talk',38),voice(57),c(101,31,17,red,ink,1.5),
          p('M100 17L88 11L98 12L103 6L105 13L116 12L104 20Z',leaf))
      ];
      case '試しに録音／初めと終わり': return [
        scene('classroom',actor('peer.book',49),sound(99)),
        scene('plain',s('book',32,26,37),actor('peer.talk',80),voice(98),s('book',130,26,37))
      ];
      case '歩く向きが逆／看板の裏が見えた': return [
        scene('path',s('schoolHouse',28,24,39),s('train',132,24,39),actor('peer.walk',74),arrow(95,12)),
        scene('path',actor('peer.walk',114,true),line('M55 50V15','#785738',5),r(25,7,60,23,'#aabdc9',ink),
          line('M34 14H75M34 22H75','#849bab',3))
      ];
      case '少しこげた／玉子焼き': return [
        scene('table',actor('little.worry',42),s('breadSlice',99,26,56),o(99,27,11,9,'#885137')),
        scene('room',actor('adult.carry',47),s('plate',102,32,49),r(85,27,32,12,'#ffc14a','#946529',1.7,5))
      ];
      case 'ただの雨／どこで雨をやませた': return [
        scene('room',...stage,actor('child',28),s('drop',69,24,30),s('wave',97,24,30)),
        talk('plain','child.talk','friend','drop')
      ];
      case 'そうだね／小さな花': return [
        scene('table',actor('child.talk',31),voice(51),actor('little',126,true),
          r(65,29,35,22,'#efc383',ink,1.5),line('M73 30V50M82 30V50M91 30V50M66 36H99M66 44H99','#986732',1)),
        scene('table',sheet(67),s('flower',72,36,14),s('pencil',101,29,41))
      ];
      case '朝の一枚／朝と夕方の二枚': {
        const plaza=(x,evening)=>move(x,0,r(-33,5,66,43,'white',ink,2),
          r(-29,9,58,31,evening?'#ffad7a':'#bfe8fc'),s('train',-8,24,32),
          s('sun',17,evening?28:17,18),evening?s('little.run',10,30,26):null);
        return [scene('table',plaza(79,false)),scene('table',plaza(41,false),plaza(118,true))];
      }
      case '改札を出て右／北口の時計の下': return [
        scene('room',r(32,19,13,30,'#509da5',ink),r(88,19,13,30,'#509da5',ink),
          actor('child.walk',65),arrow(120,21)),
        scene('room',s('clock',77,17,34),actor('child',36),actor('friend',122,true))
      ];
      case '物語の舞台／町の表し方': return [
        scene('library',actor('peer.book',44),s('roadMap',107,27,50)),
        scene('library',actor('child.book',42),s('roadMap',94,27,50),s('pencil',124,30,39))
      ];
      case '卒業の一週間前／次の春': return [
        scene('school',actor('child.down',48),s('sprout',100,33,39)),
        scene('school',s('flower',48,30,41),s('flower',78,26,40),s('stone',119,29,41))
      ];
      case 'そこで／最後に': return [
        scene('plain',s('shop',32,26,45),actor('child.paper',78),actor('adult.talk',124,true)),
        scene('table',gallery('shop'),sheet(113))
      ];
      case '最初の計画／当日は提案どおり': return [
        scene('table',s('calendar',31,26,44),gallery('shop',91)),
        scene('room',actor('adult.talk',33),gallery('shop',81),actor('child',129,true))
      ];
      case '午前の講座／午後の講座': return [0,1].map(i=>scene('classroom',s('sun',30,i?25:13,23),
        actor('older.paper',76),actor(i?'fourth.book':'peer.book',126,true)));
      case '配った質問紙／提出された質問紙': return [
        scene('classroom',actor('adult.carry',39),sheet(81),actor('peer',123,true)),
        scene('table',sheet(66),sheet(74),sheet(82),s('pencil',120,26,42))
      ];
      case '別の公園から／同じ公園の中': return [0,1].map(i=>scene('plain',
        ...(i?[r(9,5,141,44,'#d6f2b4',leaf,1.8,9)]:
          [r(6,5,56,44,'#d6f2b4',leaf,1.8,9),r(97,5,56,44,'#d6f2b4',leaf,1.8,9)]),
        s('tree',34,26,40),arrow(79,27),s('tree',125,26,40)));
      case '全員がうなずいた／一番困る人は誰か': return [
        scene('classroom',actor('child.nod',36),actor('peer.nod',79),actor('friend.nod',125)),
        talk('classroom','older.talk','child')
      ];
      case '美術館での調査／駅での調査案': return [
        talk('room','adult.talk','peer','wallArt'),
        scene('plain',actor('adult.paper',38),s('train',86,27,43),actor('peer.walk',128,true))
      ];
      case '一か所だけ／次々に話し始めた': return [
        talk('room','older.talk','little','book'),
        scene('room',actor('older',38),voice(98,true),actor('little.talk',118,true),s('openBook',115,40,28))
      ];
      case 'ふたを閉めかけて／決まって三粒': return [0,1].map(i=>scene('table',
        r(41,8,76,40,'#de6651',ink,1.7,8),r(45,12,68,32,'#fff7db','#af4735',1.3,6),
        r(48,15,26,26,'#fff',ink,1,4),r(77,15,33,12,gold,'#a9692a',1.4,4),
        ...(!i?[p('M32 7L97 2L80 15L16 21Z','#ff957a',ink,1.5)]:
          [83,94,105].map(x=>c(x,36,4.6,'#8b4734',ink,1.1)))));
      case '最初に書いた一枚／外した看板': return [
        scene('room',actor('elder.carry',38),sheet(84),s('brushPaint',123,28,39)),
        scene('room',actor('elder.carry',38),r(65,12,71,25,'#d69254',ink,1.7),
          line('M77 28L89 22M97 25L107 21M114 23L124 18','#4c3221',4),s('towel',71,30,24))
      ];
      case '首をかしげ合った／私も笑い返した': return [
        scene('room',s('peer',44,27,49,false,11),s('sing',80,25,33),s('child',116,27,49,true,-11)),
        scene('room',...stage,actor('peer.smile',53),actor('child.happy',106,true))
      ];
      case '坂の上にある階段／車輪のついた重い荷物': return [
        scene('path',p('M17 49V40H45V30H73V20H101V10H139V49Z','#b9c9d2',ink,1.8)),
        scene('path',actor('child.walk',92),r(40,18,30,26,'#bb8253',ink,1.8,4),
          line('M63 18v-5h10v22'),c(46,48,3.5,ink),c(64,48,3.5,ink))
      ];
      case '記事の見出し／報告書の付せん': return [
        scene('table',sheet(62),line('M51 13H73','#195b7e',4),s('fish',105,28,43)),
        scene('table',sheet(66),r(76,13,21,13,'#ffe18c',ink,1.4),s('calendar',117,30,37))
      ];
      case '手が止まった／翌朝の視線': return [
        scene('room',actor('child',35),r(66,6,67,43,'#fff',ink,1.5),
          p('M73 36Q99 12 126 36V42Q99 18 73 42Z','#dd9f65',ink,1.4),s('pencil',119,17,31)),
        scene('river',s('bridge',85,32,84),s('child.down',80,18,36))
      ];
      case '送った原稿／赤い線': return [
        scene('table',sheet(54),s('letter',108,27,47)),
        scene('table',sheet(71,true),s('marker',108,26,44))
      ];
      case '入場券の有無／支払いの有無': return [
        scene('room',actor('older.carry',49),s('ticket',94,24,52)),
        scene('room',actor('older.carry',49),...[89,111].map(x=>c(x,28,11,gold,'#956022',1.6)),
          line('M85 23l4 5 4 -5m-4 5v6m-5 -5h10m-10 3h10M107 23l4 5 4 -5m-4 5v6m-5 -5h10m-10 3h10','#956022',1.6))
      ];
      case '応募のとき／掲載のとき': return [props('paper','pencil'),props('openBook')];
      case '発車のベル／ついさっき': return [
        scene('plain',actor('older.run',36),s('ticket',61,26,22),s('train',109,29,49),s('bell',76,14,22)),
        scene('room',actor('older.worry',34),desk(96),s('openDoor',138,28,46))
      ];
      case '雨の朝／翌週の開会式': return [
        scene('schoolRain',actor('adult',86),s('calendar',127,29,37)),
        scene('school',s('flag',35,28,46),sound(95))
      ];
      case '山頂に着く頃／途中の小屋': return [
        scene('mountain',actor('older.walk',38),actor('child.walk',81),s('drum',127,26,39)),
        scene('rain',actor('older.point',46),s('house',102,28,52))
      ];
      case '次の質問／それでね': return [
        scene('sea',actor('older.talk',35),voice(54),s('paper',36,38,26),actor('adult',119,true)),
        scene('sea',actor('older.talk',35),voice(54),voice(102,true),actor('adult.talk',121,true),s('boat',80,38,25))
      ];
      case '通れる道／実際に通った道': return [0,1].map(i=>scene('plain',
        r(0,21,159,13,water),s('schoolHouse',17,10,20),
        ...[18,49,79,109,141].map((x,j)=>line('M'+x+' 15v28','#8b552c',i&&worked?[2,4,4,4,9][j]:4)),
        i?s('steps',79,46,19):null));
      case '図鑑の写真／確かめた特徴': return [
        scene('table',s('openBook',79,27,66),s('flower',67,25,23),s('flower',92,25,23)),
        scene('garden',actor('older.down',40),s('flower',91,27,50),s('flower',119,27,50))
      ];
      case '箱に入れた時計／浮かせた布': return [
        scene('table',s('box',79,29,60),s('clock',79,30,35)),
        scene('nightRoom',actor('adult.carry',53),r(81,34,64,14,'#dbaa68',ink,1.6),
          line('M94 40h4m5 0h5m4 0h3'),s('towel',95,20,30))
      ];
      case '鍵盤の前／最後列の端': return [
        scene('room',actor('older.talk',49),voice(66),s('piano',50,39,36),actor('peer',112,true)),
        scene('room',s('piano',23,29,28),actor('peer.sing',76),actor('older.sing',121,true))
      ];
      case '花屋の人の声／曲目表の丸': return [
        scene('plain',s('flower',22,32,36),actor('adult.talk',54),voice(73),actor('older',121,true)),
        scene('table',s('sing',37,26,42),sheet(83),c(72,27,4,'none',red,2),s('pencil',121,28,41))
      ];
      case '駅舎の正面／自転車と背中': {
        const station=[r(32,4,95,47,'#fff',ink,1.6),r(36,8,87,39,'#e5d9be'),
          r(41,21,77,23,'#c99467',ink,1.4),r(73,29,13,15,ink),s('clock',80,16,23),
          r(47,26,17,11,'#c2ecf6',ink,1.4),r(96,26,17,11,'#c2ecf6',ink,1.4)];
        return [scene('table',...station),scene('table',...station,r(49,24,24,21,'#617c92',ink,1.4,5),
          c(61,16,12,'#503b35',ink,1.2),...bicycle(93))];
      }
      case '弟が止まった所／書き直した案内': return [
        scene('room',actor('little.paper',40),p('M69 48V37H90V26H111V15H137V48Z','#bdccd8',ink,1.6)),
        scene('room',sheet(40),s('clock',86,23,38),p('M113 7L142 16V50L113 40Z','#538ed6',ink,1.5))
      ];
      case '町の「近い」／村の「近い」': return [
        scene('path',s('house',25,28,43),actor('older.walk',75),s('train',127,24,47)),
        scene('mountain',s('house',25,30,40),actor('friend.walk',74),s('bus',126,28,42))
      ];
      case '展示室の絵巻／閲覧室の絵巻': {
        const scroll=x=>move(x,0,r(-29,10,58,32,cream,ink,1.4),s('tree',-8,26,30),s('house',11,27,26),
          r(-33,5,7,42,'#d2a669',ink,1.7),r(26,5,7,42,'#d2a669',ink,1.7));
        return [scene('room',scroll(79),line('M26 50V33Q79 47 132 33V50','#b44439',3)),
          scene('table',scroll(93),actor(worked?'older.carry':'older',39))];
      }
      case '表に残した記録／平均の計算': return [
        scene('rain',...bicycle(51),s('checked',111,27,47)),
        scene(worked?'sun':'plain',...bicycle(51),s('memo',105,30,41))
      ];
      case '応募の準備／公開の決定': return [
        scene('plain',sound(52),s('memo',114,26,44)),
        talk('room','adult.talk','older','paper')
      ];
      case '九十人が満足／利用者が減った': return [
        talk('room','older.talk','peer','plate'),
        scene('room',actor('older',35),s('chair',78,35,34),actor('peer.talk',123,true),voice(104,true))
      ];
      case '二度の同じ言葉／消した削除の印': return [
        scene('table',sheet(51),sheet(109),...[40,98].map(x=>line('M'+x+' 41h13','#126e67',3))),
        scene('table',sheet(80),s('eraser',102,36,32),s('boat',36,27,40))
      ];
      case '三度の測定／立った場所': return [
        scene('room',actor('older',28),...[12,26,40].map(y=>line('M59 '+y+'h78m-74 -4l-4 4 4 4m70 -8 4 4 -4 4','#23719b',2))),
        scene('table',p(worked?'M57 6H102L129 48H30Z':'M34 6H125V48H34Z','#fff',ink,1.8),
          ...[13,26,40].map(y=>c(79,y,4,red,ink,1.3)))
      ];
      case '窓からの海／戻した枕': {
        const bunk=[line('M38 4V51M117 4V51M38 22H117M38 46H117','#8c4c29',4),
          line('M41 17H114M41 41H114','#e8ae71',6),line('M98 23V49M109 23V49M98 30H109M98 38H109','#8c4c29',2)];
        return [scene('sea',r(0,0,159,54,'none','#9c663e',9),line('M79 3V51','#9c663e',4),actor('older',45)),
          scene('dimRoom',...bunk,r(44,31,24,8,cream,ink,1.3,4),s('moon',138,11,21))];
      }
      case '包装紙を分ける／黒板の三文字': return [
        scene('room',actor('adult.carry',48),r(77,20,41,27,'#e697b7',ink,1.5),r(96,30,32,16,'#9aadec',ink,1.5)),
        scene('room',actor('adult.smile',42),r(69,7,73,40,'#31665b','#996134',3),
          art.text(105,34,'売切れ','white',19))
      ];
      case '分厚い本／挟んだ指': return [
        scene('classroom',actor('older.book',80)),
        scene('classroom',r(36,7,87,39,'#456caa',ink,1.7,3),r(40,11,79,31,'#fff',ink,1.5),
          line('M42 17H117M42 22H77M42 31H77M42 36H117','#a0b6cd',1.3),
          p('M120 18L81 23Q74 27 81 31L120 34Z','#efdbb5','#8f624b',1.2),
          p('M149 17Q138 13 123 22L94 23Q84 27 94 31H119L126 42H149Z','#ffdbb1','#8f624b',1.6))
      ];
      case '投函した晩／その電話の前日': return [
        scene('nightRoom',actor('older.call',65),s('letter',116,26,43)),
        scene('room',actor('older.paper',54),s('calendar',105,23,41))
      ];
      case '画家の手紙／劇場の日誌': return [
        scene('table',s('letter',51,27,48),s('paint',105,28,45)),
        scene('room',...stage,s('openBook',79,26,54))
      ];
      case '作者の日記／買い手の手紙': return [
        scene('table',s('notebook',52,27,42),s('brushPaint',109,27,43)),
        scene('table',s('letter',45,27,45),gallery('flower',105))
      ];
      case '生まれた町／一年暮らした町': return [
        talk('plain','child.talk','older','house'),
        scene('plain',actor('older',37),s('schoolHouse',80,29,40),voice(102,true),actor('friend.talk',123,true))
      ];
      case '増えた人数／観客の質問': return [
        scene('room',gallery('tree',44),note(133),s('peer',87,34,38),s('older',111,34,38)),
        scene('room',gallery('tree',44),note(133),actor('peer.talk',88),voice(106))
      ];
      case '初めて聴く／三度目の録音再生': return [0,1].map(i=>scene('room',actor('older',40),sound(88),
        ...[0,1,2].map(j=>c(115+j*15,45,4,j===0||i?'#258074':'white',ink,1.2)),
        i&&worked?s('sing',135,21,38):null));
      case '自由な意見／一か所の明かり': return [
        scene('table',s('paper',65,27,51),s('pencil',109,23,44)),
        scene('dark',s('house',34,33,41),s('lamp',79,25,44),s('house',127,33,41))
      ];
      case '主人と家族／百年後の私': return [
        scene('room',actor('adult.paper',44),actor('friend',112,true)),
        scene('room',actor('older.book',47),s('notebook',96,27,39),s('paper',123,28,36))
      ];
      case '調査の報告／次の調査': return [
        scene('table',sheet(62),s('pencil',108,26,39)),
        scene('table',sheet(62),sheet(109),c(99,21,14,'#d8f5ff91',ink,3),line('M110 32L128 48',ink,5))
      ];
      case '質問の扱い／氏名の扱い': return [
        scene('table',sheet(38),sheet(45),arrow(82,25),sheet(120)),
        scene('table',sheet(75),line('M63 41h14','#236791',3),s('pencil',114,30,39))
      ];
      case '入口の機器／玄関での聞き取り': return [
        scene('library',actor('older.walk',75),...[34,111].map(x=>r(x,14,13,37,'#5b849e',ink,1.6)),
          line('M37 20h7M114 20h7','#aef8db',4)),
        scene('library',actor('adult.talk',42),voice(61),s('card',80,35,29),actor('older',117,true))
      ];
      case '本文の扱い／目次の扱い': return [
        scene('table',sheet(59),sheet(100)),
        scene('table',r(45,5,69,45,'white',ink,1.6),
          ...[13,23,33,43].map(y=>line('M53 '+y+'h21m5 0h2m5 0h2m5 0h2m5 0h6')))
      ];
      case '反対しなかった／迷っていた': return [
        scene('room',actor('older.talk',38),voice(57),s('paper',38,38,24),actor('peer',119,true)),
        scene('room',actor('older.paper',38),voice(100,true),actor('peer.talk',119,true))
      ];
      case '冒頭で失う場所／旅先の部屋': return [
        scene('path',s('house',43,25,50),actor('older.walk',107)),
        scene('room',s('window',48,22,40),actor('older',103,true))
      ];
      case '明かりを増やした／運行も始まった': {
        const lights=[line('M23 46V12M131 46V12','#a2c1cf',3),
          ...[23,131].map(x=>c(x,12,7,'#fff2ab',gold,2))];
        return [scene('dark',...lights,actor('older.talk',68),voice(86)),
          scene('dark',...lights,s('bus',52,31,47),actor('adult.talk',109,true),voice(90,true))];
      }
      case '数字の二／しおり': {
        const page=[r(41,5,76,43,'#fff',ink,1.5),line('M79 6V47M45 17H113M45 27H113M45 37H113','#a8b6c4',1.4)];
        return [scene('table',...page,line('M52 13V9H64V13L52 24H65',ink,2.4),s('pencil',115,30,39)),
          scene('table',...page,line('M52 14Q52 7 58 9Q69 13 52 24H65',ink,2.4),
            p('M92 3H104V40L98 34L92 40Z','#e46a59',ink,1.4))];
      }
      case '立ったままの私／友人の赤い文字': return [
        scene('room',actor('older',41),sheet(93),s('chair',131,32,38)),
        scene('room',actor('older.point',43),sheet(87,true),line('M80 31l7 -3 7 5 6 -6',red))
      ];
      case '指した棚／余白の書き込み': return [
        scene('library',actor('adult.point',38),actor('little',117,true)),
        scene('room',s('box',32,37,31),s('openBook',79,27,57),sheet(117),line('M126 12v20',red))
      ];
      case '町の人々／新しく来た人': return [
        scene('plain',actor('child',38),actor('friend',81,true),actor('peer',125,true)),
        scene('plain',actor('older.shade',79),p('M55 40C7 55 7 14 51 14M44 8L51 14L44 20','none',ink,2))
      ];
      case '両年の調査範囲／二つの表題': return [
        scene('river',s('bridge',86,30,50),line('M12 32H137','#3164a5',3),line('M12 42H63','#bf4624',3)),
        scene('table',sheet(50),arrow(80,26),sheet(110,true))
      ];
      case '楽譜の空白／踊りの足取り': return [
        scene('table',r(35,5,88,44,'white',ink,1.7),
          ...[20,25,30,35,40].map(y=>line('M43 '+y+'H115','#667993',1)),s('sing',80,26,42)),
        scene('room',actor('older.dance',49),s('steps',106,30,47))
      ];
    }
    return null;
  }
""";
}
