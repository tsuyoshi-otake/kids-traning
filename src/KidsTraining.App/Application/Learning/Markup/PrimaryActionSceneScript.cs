namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string PrimaryActionSceneScript = """
  // Compose the figures in the same space so that hands touch what they hold.
  // A single full-width frame fits 320 x 100 around the stamp centre (50, 50).
  primaryActionScenes(art){
    const {h,add,path:p,dot:c,oval:o,rect:r,stamp:s,text,ink,cream,water,red,gold,tan}=art;
    const wide=(...items)=>[h('g',{transform:'translate(-110 0)'},...items)];
    const motion=(d)=>p(d,'none','#165f88',2.8);
    const excitement=(d)=>p(d,'none','#bd4824',3.2);
    const route=worked=>{
      const map=[
        r(0,-9,320,112,'#deefc6','none',0,8),
        p('M214 -9Q197 26 226 37Q262 53 320 40','none','#fffef9',26),
        p('M214 -9Q197 26 226 37Q262 53 320 40','none','#62c4e8',21),
        p('M190 9q16 6 29 0M226 35q7 4 14 2M281 46l18 -2','none','#eefcff',2),
        s('tree',12,32,23),s('tree',116,7,19),s('tree',180,91,28),s('tree',308,78,20),
        s('house',44,15,53),s('bridge',211,13,63),s('schoolHouse',41,76,58),s('bakery',277,78,55)
      ];
      for(const [x,y,label,n] of [[94,18,'家',3],[269,17,'はし',2],[99,79,'学校',0],[218,79,'パン屋',1]]){
        const w=label.length*16+13;
        map.push(r(x-w/2,y-12,w,23,cream,'#97af82',1.1,6),text(x,y+5,label,ink,15));
        if(n&&worked)map.push(c(x-w/2-4,y-12,10,'#a43b21','white',1.8),text(x-w/2-4,y-7,String(n),'white',14));
      }
      if(!worked)map.push(s('ask',161,47,47),s('friend.walk',116,49,39));
      else{
        for(const d of ['M128 79H172m-10 -8 10 8 -10 8','M276 49V33m-8 8 8 -8 8 8','M172 18H119m10 -8 -10 8 10 8'])
          map.push(p(d,'none','white',8),p(d,'none','#ae3e1e',4));
        map.push(s('friend.walk',121,49,37),s('peer.wave',159,48,37,true));
      }
      return wide(...map);
    };
    add('minaMap','地図の目じるしは家、はし、学校、パン屋。どこを通ったかな',()=>route(false));
    add('minaRoute','学校 → パン屋 → 川のはし → 家',()=>route(true));

    // The grandfather's outstretched right hand supports the shell at Yuri's
    // ear. The listening pose reveals neither the sound nor its written form.
    const listen=()=>[
      s('friend.listen',90,58,80),s('elder.holdShell',8,47,99),
      s('shell',58,43,40,false,-18),p('M53 50Q57 57 64 52','none','#674638',7),
      p('M53 50Q57 57 64 52','none','#ffdbb1',4.5)
    ];
    add('shellToEar','おじいさんが貝をゆりの耳にあて、ゆりは目をとじる',listen);
    add('seaSound','海のような音を聞くゆり',()=>[
      s('friend.listen',71,51,90),s('shell',34,36,46,false,-15),
      motion('M7 19Q-4 34 7 48M-1 10Q-21 34 -1 58'),
      p('M-22 76q11 8 22 0t22 0M-15 88q11 8 22 0t22 0','none','#136798',4)
    ]);
    add('ropeLesson','あきが手をのばして教え、小さい子がなわを持つ',()=>[
      s('friend.teach',-1,46,107),s('little.ready',98,42,115,true),
      motion('M35 28q6 -2 10 -12M42 32q7 -1 12 -11')
    ]);
    add('ropeCatch','なわが足にひっかかり、あきが見守る',()=>[
      s('friend.worry',20,58,76),s('little.caught',77,59,83,true)
    ]);
    add('ropeCheer','あきが両手を上げてよろこぶ',()=>[
      s('friend.happy',31,51,93),s('little.smile',90,66,64,true),
      excitement('M67 12l7 -11M74 20l16 -7M81 28l9 1')
    ]);

    add('fillCan','じょうろに水をくむ',()=>[
      p('M13 4V21H54V29','none',ink,14),p('M13 4V21H54V29','none','#b6cbd0',9),
      p('M33 17V7M22 7H44','none',ink,5),s('waterCan',50,62,85),
      p('M54 35V48','none','#1986c4',5),r(51,61,11,20,'#1f91d1','none',0,2)
    ]);
    add('leakCan','底のあなから水が少しずつもれる',()=>[
      s('waterCan',51,32,88),r(52,44,11,9,'#1f91d1','none',0,2),
      c(54,61,4,ink,'white',1.5),s('drop',54,73,15),s('drop',54,90,18),
      o(32,95,13,3,water,'#357dab',1),o(9,90,7,2,water),excitement('M66 63l10 -3M65 69l10 6')
    ]);
    add('emptyCan','ひっくりかえしてあなを見つける',()=>[
      s('waterCan',50,54,99,false,180),c(46,22,5,ink,'white',1.8),c(46,22,11,'none','#b03924',3),
      excitement('M28 19l-8 -2M32 11l-6 -6M54 7l4 -6')
    ]);
    add('canToGarden','りさとじょうろ、花だん',()=>[
      s('friend.carry',5,47,104),s('waterCan',57,70,59,true),
      o(132,89,47,6,'#a87545'),s('flower',107,60,61),s('whiteFlower',139,53,71),s('flower',165,70,40)
    ]);

    add('bareAcorn','ぼうしのないどんぐり',()=>[
      p('M21 39Q23 24 50 24Q77 24 79 39Q82 78 50 96Q18 78 21 39Z','#ce8436',ink,3),
      o(50,32,27,9,'#f2c283',ink,2),p('M32 47Q31 60 39 70','none','#ffd99a',5)
    ]);
    add('twoAcorns','大きいどんぐりと小さいどんぐり',()=>[
      s('acorn',19,50,88,false,-14),s('acorn',89,68,50,false,12)
    ]);
    add('acornsFound','こうと妹がいろいろなどんぐりを見る',()=>[
      s('child',-44,47,100),s('little',143,47,100,true),
      s('acorn',16,68,48,false,-16),s('bareAcorn',57,56,65,false,12),s('acorn',90,73,36)
    ]);
    add('capChoice','ぼうしのある二つのうち大きい方',()=>[
      s('acorn',19,63,50),s('acorn',76,50,71),o(76,50,33,42,'none','#af351f',3)
    ]);
    add('biggerNut','妹が大きなどんぐりを指さす。ぼうしがない',()=>[
      s('little.point',13,53,85),s('bareAcorn',79,52,96),excitement('M56 19l-6 -9M66 15l-2 -10')
    ]);
    add('chosenNut','こうがぼうしのあるどんぐりを持つ',()=>[
      s('child.carry',27,50,95),s('acorn',81,32,56,false,8)
    ]);
    add('bigAcornInBag','大きいどんぐりをふくろに入れる',()=>[
      s('acorn',2,66,50,false,-14),s('bag',83,59,83),s('acorn',79,29,64,false,6),
      p('M61 39Q84 47 104 39L112 64H53Z','#fed08b'),p('M59 39Q84 47 106 39','none','#905525',3),
      motion('M40 6V34m-7 -7 7 7 7 -7')
    ]);
    add('nutInGround','どんぐりを土にうめる',()=>[
      r(-22,39,144,63,'#bc7c52'),p('M-22 39H122','none','#6b4828',4),
      o(52,70,24,25,'#975836'),s('acorn',52,69,43,false,-25),
      motion('M52 0V32m-8 -7 8 7 8 -7'),
      ...[[-7,64],[13,81],[100,57],[86,86]].map(([x,y])=>o(x,y,6,3,'#dca673'))
    ]);
    add('dogLeap','水たまりの上をとびこえるいぬ',()=>[
      s('puddle',52,68,110),s('dog',52,31,85,true,-10),
      motion('M-19 35Q-8 18 6 15M-13 49L4 39M-4 59L13 50'),
      p('M77 59l19 2M35 60l-17 3','none',ink,11),p('M77 59l19 2M35 60l-17 3','none',cream,7)
    ]);
    add('lapCat','もえのひざにのるねこ',()=>[
      s('friend.seated',41,47,102),s('cat',62,61,42),
      p('M19 72L47 69','none','#ed7759',10),c(48,69,5.5,'#ffdbb1',ink,1.5)
    ]);
    add('frogLeap','かえるがとび出し、みきが手をたたく',()=>[
      s('friend.applaud',16,51,91),s('frog',95,36,56,false,-9),
      motion('M86 65L79 79M99 64L96 79'),o(88,90,28,5,'none','#f2ffff',3)
    ]);
    add('birthdayCard','ケーキと三本のろうそくの絵',()=>[
      r(-12,0,124,99,'#fff',ink,2,6),r(10,51,80,31,'#ffaaa5',ink,2,5),
      p('M10 51H90V59Q80 72 70 59Q60 72 50 59Q40 72 30 59Q20 72 10 59Z',cream,ink,2),
      ...[27,50,73].flatMap(x=>[r(x-4,29,8,22,water,ink,2),
        p('M'+x+' 7q14 20 0 19q-12 -1 0 -19',gold,'#c25621',2)])
    ]);
    add('flutePlayer','ふえをふく',()=>[
      s('child.talk',42,50,95),p('M44 43L78 77','none',ink,11),p('M44 43L78 77','none',cream,7),
      ...[52,63,69].map(x=>c(x,x-1,1.8,ink)),p('M15 69L51 54','none','#2084b0',9),
      c(52,54,5,'#ffdbb1',ink,1.4),c(70,69,5,'#ffdbb1',ink,1.4),s('wave',91,37,33)
    ]);
    add('ringBell','すずをふってならす',()=>[
      s('child.carry',27,51,95),s('bell',80,46,47,false,-18),
      motion('M64 20q10 -7 19 -4M89 69q12 -1 18 -9'),s('wave',109,36,29)
    ]);
    add('flagInWind','風にはためくはた',()=>[
      p('M20 10V96','none',ink,5),p('M20 12C48 -4 62 35 92 15V55C58 76 43 34 20 50Z',red,ink,3),
      motion('M32 62l20 2M65 75h18')
    ]);
    add('flagStill','たれたはた',()=>[
      p('M20 10V96','none',ink,5),p('M20 12Q39 25 51 77L20 50Z',red,ink,3)
    ]);
    add('pinwheelSpin','まわるかざぐるま',()=>[
      s('pinwheel',50,54,82),motion('M5 37Q4 9 36 4M64 85Q98 82 97 51')
    ]);
    add('topLabel','はこにはったこまの絵',()=>[s('box'),r(27,42,46,42,'white',ink,1),s('top',50,63,39)]);
    add('furByFlowers','花のそばの白い毛',()=>[
      s('flower',20,51,94),s('whiteFlower',78,37,64),o(64,79,31,13,'#805a3e'),
      p('M44 80q21 -18 37 -4M52 86q20 -12 33 -2M53 75l17 11','none','white',3)
    ]);

    add('tailWindow','まどの外に見える白いしっぽ',()=>[
      s('window'),p('M89 80Q55 78 63 56Q73 31 84 43','none',ink,11),
      p('M89 80Q55 78 63 56Q73 31 84 43','none','white',7)
    ]);
    for(const [id,name,cat,black] of [['blackDog','黒い犬',false,true],['whiteCat','白いねこ',true,false],['whiteDog','白い犬',false,false]]){
      const fur=black?'#282634':'#fff';
      add(id,name,()=>[
        p('M62 76Q97 81 88 44','none',ink,14),p('M62 76Q97 81 88 44','none',fur,9),
        o(48,70,31,22,fur,ink,3),o(31,87,13,7,fur,ink),o(65,87,13,7,fur,ink),
        cat?p('M13 37L11 6 31 18Q45 14 57 18L76 6 73 38Q77 66 42 66Q7 66 13 37Z',fur,ink):
          o(42,38,32,28,fur,ink),
        cat?p('M17 17L25 23 18 28M70 17L61 23 68 28','#eda99f'):
          p('M26 17Q5 1 4 42Q14 48 26 17M59 17Q83 3 82 42Q70 49 59 17',fur,ink),
        ...[30,54].flatMap(x=>[c(x,37,5,black?'#fff':ink),c(x,37,black?3:1.5,black?ink:'white')]),
        o(42,51,15,10,'#fff3df'),o(42,47,cat?3:6,3,ink),
        p('M42 50q-4 7 -9 3M42 50q4 7 9 3','none',ink,2),
        cat?p('M22 47H4M24 52L7 58M63 47H80M61 52L77 58','none',ink,2):p('M36 55Q42 68 48 55','#ff8393')
      ]);
    }
    add('mailbox','家のポスト',()=>[
      r(43,55,13,41,tan,ink,3),r(13,17,74,49,'#e55242',ink,3,9),r(23,27,54,10,ink),
      p('M41 43H59M41 49H59M50 49V60','none','white',3)
    ]);
    add('soup','スープ',()=>[
      p('M8 47Q10 91 50 91Q90 91 92 47Z',cream,ink),o(50,47,42,16,'#f8ac48',ink),
      p('M36 25q7 -6 0 -12M55 23q7 -6 0 -12','none','#948477',3),
      ...[27,48,65].map((x,i)=>o(x,i===1?41:51,7,4,i?'#499347':'#feefbc'))
    ]);
    add('cartLoad','台車にのせた大きなはこ',()=>[
      p('M3 34H15V74H91','none',ink,7),s('box',55,39,74),
      ...[26,79].flatMap(x=>[c(x,86,9,ink),c(x,86,4,'#b9dded')])
    ]);
    add('stairs','長いかいだん',()=>[
      p('M2 93V76H21V60H40V44H59V28H78V12H98V93Z','#b6cad6',ink,3),
      p('M4 52L65 1M10 50V74M50 14V42','none','#976337',5)
    ]);
    for(const [id,name,actor] of [['sisterWaters','姉が水をやる','friend.carry'],['brotherWaters','弟が水をやる','little.carry']]){
      add(id,name,()=>[
        s(actor,5,51,96),s('waterCan',53,actor==='friend.carry'?49:56,64,true,27),
        s('flower',111,70,56),s('drop',84,71,16),s('drop',94,84,14)
      ]);
    }
    for(const [id,name,height,length] of [['longRod','長いぼうと長いかげ',71,73],['shortRod','短いぼうと短いかげ',38,38]]){
      add(id,name,()=>[
        r(1,71,98,25,'#c0dfab'),p('M16 77l'+length+' 12','none','#455c62',8),
        r(12,77-height,8,height,tan,ink,2)
      ]);
    }
  }
""";
}
