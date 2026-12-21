namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string PassageDiagramScript = """
  passageDiagram(q,worked){
    const r=q?.reading;
    if(!r||typeof r.first!=='string'||typeof r.second!=='string'||!r.first||!r.second)return null;
    if(worked&&(typeof r.link!=='string'||!r.link))return null;
    const headings={story:'場面',dialogue:'発言',order:'本文',compare:'比較',reason:'手がかり'};
    if(!Object.hasOwn(headings,r.scene))return null;
    const art=this.readingArt(),{h,rect,path,dot,text}=art,parts=[];
    const captions=[r.first,r.second],pictures=this.passagePictures(q,art,worked);
    const parallel=r.scene==='compare'||r.scene==='dialogue';
    const rows=captions.map(label=>{
      if(label.length<=8)return [label];
      const middle=Math.floor(label.length/2);
      const cut=[middle,middle+1,middle-1].find(i=>/[をにでのはがと、]/.test(label[i-1]))||middle;
      return [label.slice(0,cut),label.slice(cut)];
    });
    const top=pictures?58:29,base=top+(rows.some(lines=>lines.length>1)?54:32),mid=Math.round(base/2);
    const ink='#244260',green='#0c6556',rust='#a3451c';
    for(const [i,lines] of rows.entries()){
      const x=i?196:3,cx=x+80.5,color=i?'#814112':'#184e82';
      const frame=[rect(x,3,161,base-3,i?'#fff3df':'#e9f4ff',i?'#daaa69':'#88b7da',1.6,9)];
      if(pictures){
        frame.push(h('svg',{x:x+1,y:4,width:159,height:54,viewBox:'0 0 159 54',overflow:'hidden'},...pictures[i]));
      }else{
        const title=headings[r.scene]+' '+(parallel?(i?'B':'A'):i+1);
        if(r.scene==='dialogue'){
          frame.push(path('M'+(cx-49)+' 9h19v11h-10l-6 5v-5h-3Z',color));
        }
        frame.push(text(cx+(r.scene==='dialogue'?10:0),23,title,color,16));
      }
      const y=top+(base-top)/2+6-(lines.length-1)*11;
      lines.forEach((label,j)=>frame.push(text(cx,y+j*22,label,ink,Math.min(19,151/label.length))));
      parts.push(h('g',{'data-clue':i+1},...frame));
    }
    let description=captions.join('。'),height=base+3;
    if(!worked){
      parts.push(dot(180,mid,13,'#fff9e6','#d89652',1.5),text(180,mid+7,'？',rust,20));
      description+='。二つのつながりは？';
    }else{
      // A story can include flashbacks. Arrows follow the text, not calendar time.
      if(parallel){
        parts.push(text(180,mid+7,'と',green,18));
        description=(r.scene==='dialogue'?'二つの発言':'比べる内容')+'。'+description;
      }else{
        parts.push(path('M169 '+mid+'h22m-8 -8l8 8 -8 8','none',rust,3.5));
        description=(r.scene==='reason'?'手がかり':'本文の流れ')+'。'+captions.join(' → ');
      }
      parts.push(path('M84 '+base+'v8h192v-8m-96 8v7','none',green,2.6),
        rect(3,base+15,354,34,'#def5eb','#74bba9',1.5,9),
        text(180,base+39,r.link,green,Math.min(20,338/r.link.length)));
      description+='。'+r.link;
      height=base+53;
    }
    return h('svg',{role:'img',focusable:'false',viewBox:'0 0 360 '+height,
      'aria-label':description,'data-diagram':'passage',strokeLinecap:'round',strokeLinejoin:'round'},...parts);
  }
  passagePictures(q,art,worked){
    // Use the two authored clues, never the answer or explanation.
    // An unfamiliar pair keeps its clue cards rather than unrelated art.
    const {stamp,path,rect,dot,ink,red}=art;
    const scene=(place,...images)=>[...this.readingSetting(art,place,159,54),...images.filter(Boolean)];
    const actor=(key,x,mirror=false)=>stamp(key,x,28,51,mirror);
    const voice=(x,mirror=false)=>art.h('g',{transform:'translate('+x+' 22) scale('+(mirror?-1:1)+' 1)'},
      path('M1 -4l7 -5M3 0h9M1 4l7 5','none','white',4),
      path('M1 -4l7 -5M3 0h9M1 4l7 5','none','#ae4925',2));
    const pair=q.reading.first+'／'+q.reading.second;
    const props=(...keys)=>scene('table',...keys.map((key,i)=>stamp(key,79+(i-(keys.length-1)/2)*49,25,45)));
    const photo=subject=>[rect(45,4,69,46,'#fff',ink,2),rect(50,9,59,33,'#bce6fc'),
      stamp(subject,80,25,31),path('M50 39H109','none','#66a97d',5)];
    const bicycle=x=>[dot(x-16,40,11,'none',ink,3),dot(x+16,40,11,'none',ink,3),
      path('M'+(x-16)+' 40l11 -16h16l-12 16h-15l11 -16 -2 -6m-4 0h8m14 6 -2 -7h7m-5 7 5 16','none','#a74523',2.8)];
    if(q.grade>=7)return this.passageActionPictures(pair,art,worked,{scene,actor,voice,props,photo,bicycle});
    const star=path('M79 11L84 22L97 22L87 30L90 42L79 35L68 42L71 30L61 22L74 22Z','#fff',ink,1.4);
    const paperFish=x=>[
      path('M'+x+' 27l16 -11 14 10 10 -9v21l-10 -9 -14 10Z','#f87b55',ink,1.6),
      dot(x+10,26,2,ink)
    ];
    switch(pair){
      case '返す日／本の表紙':return [
        scene('library',actor('child.book',52),stamp('calendar',106,27,47)),
        scene('table',rect(56,15,45,33,'white',ink),rect(52,18,45,32,'#6d99cb',ink),
          path('M52 18L69 7H111L97 18Z','#6d99cb',ink,1.6),path('M76 11L82 14L92 9','none','white',2))
      ];
      case '午前と午後／その日の天気':return [props('pinwheel','blueBoat'),scene('sun',stamp('schoolHouse',58,30,48),actor('child.walk',96))];
      case '赤い紙をおる／カードができる':return [
        scene('table',stamp('redPaper',80,26,51),path('M80 5V47','none','#ffdcd0',2)),
        scene('table',rect(48,7,63,40,red,ink,1.8,2),star)
      ];
      case '朝一番の写真／兄の思い出':return [
        scene('table',...photo('basketBall'),stamp('child.throw',62,28,34)),
        scene('room',actor('older.talk',39),voice(57),stamp('rope',103,28,55))
      ];
      case '道がよく分かる／花だんが目立つ':return [
        scene('room',actor('friend.point',38),stamp('roadMap',96,27,53)),
        scene('room',stamp(worked?'parkMap':'roadMap',62,27,53),actor('child.offer',119,true),voice(98,true))
      ];
      case '本のしょうかい／となりの組も':return [
        scene('classroom',actor('child.talk',51),stamp('openBook',51,38,34),voice(69),actor('friend',112,true)),
        scene('classroom',actor('friend',47),actor('peer.talk',107,true),stamp('openBook',107,38,34),voice(89,true))
      ];
      case '丸いね／先が五つ':return [scene('plain',dot(79,27,worked?9:22,'#bf8443',ink,1.8)),
        scene('plain',worked?rect(44,2,70,50,'#fff',ink,1.5):null,dot(79,27,22,'#e5aa62',ink,2),star)];
      case '昨日のすず／今日のすず':return [
        scene('room',actor('child.carry',36),stamp('bell',63,25,30),voice(99,true),actor('peer.talk',118,true)),
        scene('room',actor('child.carry',36),stamp('bell',63,25,30),actor('peer',118,true),
          worked?voice(76):null)
      ];
      case '手の中にかくす／弟に指さす':return [
        scene('room',actor('child.down',79),art.h('g',{transform:'translate(51 25) scale(.33)'},...paperFish(64)),
          dot(75,36,5,'#ffdbb1',ink,1.3),dot(84,36,5,'#ffdbb1',ink,1.3)),
        scene('room',rect(55,3,54,48,'#9ee6ff',ink,1.6),stamp('stone',79,11,23),
          stamp('stone',85,42,21),...paperFish(60),actor('child.point',32),actor('little',130,true))
      ];
      case '前の席のかばん／後ろから見る':{
        const bus=[rect(0,0,159,54,'#f9eadb'),rect(11,4,137,27,'#c3e7fc','#799db2',2,5),
          path('M55 5V31M104 5V31','none','#799db2',3),
          rect(25,17,43,34,'#699fc1',ink,2,6),rect(29,38,49,13,'#93c8dc',ink)];
        const bag=[path('M45 30V25Q53 15 61 25V30','none',ink,2),rect(39,27,28,20,'#f6bb64',ink,2,3)];
        return [[...bus,...bag,actor('peer.sick',109,true)],[...bus,actor('peer.seated',51),
          actor('child.seated',116,true),path('M93 14H77m5 -4 -5 4 5 4','none','#295986',2.5)]];
      }
      case '初めの予定／先生の知らせ':return [props('calendar','sing'),scene('classroom',actor('adult.paper',51),voice(69),actor('child',111,true))];
      case '本を持ってきた人／会場で読む人':return [
        scene('room',actor('child.book',47),actor('adult.carry',105,true)),
        scene('room',actor('peer.seated',79),stamp('openBook',78,36,33))
      ];
      case '初めの地図／直した地図':return [props('roadMap'),scene('table',stamp('roadMap',67,27,53),stamp('pencil',116,29,39),
        worked?stamp('breadSlice',57,17,22):null,worked?stamp('flower',79,37,20):null)];
      case '私はこう話す／同じ順にするよ':return [
        scene('plain',actor('friend.talk',43),voice(63),actor('child',112,true)),
        scene('plain',actor('friend',43),voice(93,true),actor('child.offer',112,true))
      ];
      case '先週の手紙／箱の横の返事':return [
        scene('library',actor('child.paper',57),stamp('box',105,37,35)),
        scene('library',actor(worked?'child.smile':'child',36),stamp('box',79,35,34),stamp('paper',115,25,43),
          path('M105 15h20m-20 7h17m-17 7h20','none',ink,1.8))
      ];
      case 'ゆきの赤いかさ／わたしの時計':return [
        scene('room',actor('friend.carry',31),path('M55 22Q77 -12 99 22Z',red,ink,2),
          path('M77 4V35q0 7 -7 2','none',ink,2),actor('child.worry',126,true)),
        scene('room',actor('friend',31),actor('child.carry',126,true),stamp('clock',89,25,36))
      ];
      case '一週目の記録／二週目の記録':return [0,1].map(i=>scene('pond',stamp('calendar',25,23,36),stamp('checked',128,32,41),
        path('M65 12q7 -6 14 0q7 -6 14 0','none',ink,2.5),i?stamp('pencil',105,23,32):null));
      case '一まい目の紙／かどにもはる':return [
        scene('library',actor('peer.talk',38),voice(56),stamp('paper',108,27,49)),
        scene('room',path('M80 0V37L120 54','none',ink,2),stamp('paper',53,22,40),actor('peer.walk',117,true))
      ];
      case '店を開く前／店を閉めた後':return [
        scene('sun',stamp('shop',31,26,45),actor('adult.carry',72),stamp('broom',100,31,41),
          stamp('leaf',119,44,17)),
        scene('sunset',stamp('shop',31,26,45),actor('adult.carry',72),...bicycle(110))
      ];
      case '花が終わる／札の下に紙':return [
        scene('garden',actor('child.down',51),stamp('petals',95,34,42)),
        scene('garden',stamp('berry',61,25,48),rect(93,20,5,30,'#a06b46'),
          rect(76,9,41,16,'#fff',ink,1.5),stamp('paper',100,35,28))
      ];
      case '駅前を出発／港へ向かう':return [
        scene('yard',stamp('train',49,25,47),actor('child.walk',103)),
        scene('sea',actor('child.walk',34),stamp('boat',101,35,41))
      ];
      case '拾った順／ノートの記録':return [
        scene('table',...[28,62,96,130].map((x,i)=>stamp('card',x,i%2?32:22,35,false,i%2?14:-14))),
        props('tree','notebook')
      ];
      case '一回目の会／二回目の会':return [props('calendar','rope'),props('calendar','bean')];
      case '午前の人数／午後の人数':return [0,1].map(i=>scene('pond',stamp('swing',30,28,48),
        actor('child.paper',128,true),i?stamp('peer.dance',80,32,37):null));
      case '最初の案／次の案':return [props('roadMap'),props('roadMap',worked?'checked':'pencil')];
      case 'それはすごいね／そこじゃないよ':return [
        scene('room',actor('child.talk',37),voice(55),stamp('breadSlice',80,35,40),actor('friend',123,true)),
        scene('room',actor('child',37),voice(99,true),actor('friend.talk',123,true),
          worked?stamp('notebook',77,34,38):null)
      ];
      case 'ポケットに入れた手／前に出た足':return [
        scene('yard',path('M51 54V16H107V54','#4c88b7',ink),
          path('M52 23L70 39M106 23L88 39','none',ink,3),
          path('M44 3L63 31M114 3L95 31','none','#f0bb87',10)),
        scene('yard',actor('child.walk',41),path('M8 34h13M15 40h7','none','#295986',2),
          stamp('little.seated',102,20,40),...bicycle(108))
      ];
      case '初めて聞く／もう一度聞く':return [
        scene('classroom',stamp('child',50,27,49,false,12),stamp('wave',100,26,40)),
        scene('classroom',actor('child.smile',51),stamp('sing',103,25,40))
      ];
      case 'パン屋と本屋／花屋の前':return [
        scene('room',stamp('breadSlice',24,25,34),stamp('chair',54,32,37),actor('child.seated',110),
          stamp('openBook',110,36,32)),
        scene('room',stamp('flower',35,28,43),actor('adult.seated',81),stamp('bag',117,36,36))
      ];
      case '最初の一枚／次の雨の日':return [
        scene('rain',stamp('puddle',79,40,54)),
        scene('school',stamp('puddle',73,40,54),stamp('clock',126,21,35))
      ];
      case '魚のえさ／係の記録':return [
        scene('room',actor('child.carry',32),rect(58,12,78,37,'#a6e5f6',ink),stamp('fish',101,31,38),
          stamp('crumb',72,11,16)),
        props('calendar','memo')
      ];
      case '雨がやむ／かさをしまう':return [
        scene('yard',stamp('puddle',93,40,54),actor('friend.walk',42)),
        scene('room',actor('friend.carry',46),path('M83 48V10Q83 2 91 5Q96 7 94 13','none',ink,3),
          path('M72 16H94L83 47Z','#528eda',ink,1.8),rect(74,24,18,5,'#d9f6ff',ink,1.5))
      ];
      case '二つの箱／そっちにするよ':return [0,1].map(i=>scene('room',actor(i?'older':'older.talk',30),actor(i?'little.talk':'little',129,true),
        voice(i?105:49,!!i),i&&worked?null:rect(59,31,15,16,'#4b95d6',ink,1.5),
        rect(80,24,24,23,'white',ink,1.5)));
      case '外の机／石を二つ':return [
        scene('yard',path('M45 49V36H114V49','none','#82572b',6),rect(32,29,95,8,'#ce9654',ink),
          stamp('paper',79,20,32,false,15)),
        worked?scene('table',stamp('paper',80,27,53),stamp('stone',63,34,19),stamp('stone',97,18,19)):
          props('stone','stone')
      ];
      case '小さな声／友だちの拍手':return [
        scene('classroom',actor('child',65),stamp('openBook',65,24,40),stamp('wave',94,20,15)),
        scene('classroom',actor('child.book',43),actor('friend',108,true),stamp('clap',94,34,28))
      ];
      case '晴れた日／雨の日':return [
        scene('sun',stamp('paper',79,26,46)),
        scene('rain',stamp('paper',79,26,46))
      ];
      case '給食の後／次の当番':return [
        scene('classroom',stamp('plate',30,35,46),actor('peer.carry',69),actor('child.carry',107,true)),
        scene('classroom',actor('peer.carry',43),actor('child.carry',116,true),
          rect(61,21,10,8,'#f9fcfc',ink,1),rect(89,21,10,8,'#f9fcfc',ink,1),
          worked?path('M76 14H61m5 -5l-5 5 5 5M83 14H98m-5 -5l5 5 -5 5','none','#ffe781',2.5):null)
      ];
      case '弟の練習／ゴールの前':return [
        scene('yard',actor('child.talk',44),voice(63),actor('little.down',106,true)),
        scene('school',actor('little.run',35),stamp('flag',85,29,43),actor('child.talk',128,true),voice(109,true))
      ];
      case '一枚目の写真／二枚目の写真':return [scene('gate',...photo('tree')),scene('classroom',...photo('tree'),stamp('window',132,24,33))];
      case '階段の印／本のたなの印':return [
        scene('room',path('M25 50V38H55V26H85V14H115V4H141V50Z','#afc8d8',ink,2),
          worked?path('M30 38h9M60 26h9M90 14h9','none',red,4):null,
          worked?path('M42 38h9M72 26h9M102 14h9','none','#2859ab',4):null),
        scene('library',stamp('book',79,31,36),worked?path('M70 32H89M96 24H116','none',red,4):null)
      ];
      case '会場の入口／席に着く':return [
        scene('room',actor('child',46),stamp('door',95,27,50),stamp('sing',129,22,27)),
        scene('room',actor('child.seated',79),stamp('paper',83,34,18),stamp('chair',120,28,50))
      ];
      case '朝のメモ／夕方のメモ':return ['sun','sunset'].map((sky,i)=>{
        if(!worked)return scene(sky,stamp('memo',76,30,41));
        const flowers=scene(sky);
        for(const [j,x] of [27,57,87,117].entries()){
          flowers.push(path('M'+x+' 29v19l10 -8','none','#216646',3));
          const open=i?j!==2:j!==3,color=j===3?'white':red;
          if(!open)flowers.push(art.oval(x,27,5,9,color,ink,1.6));
          else{
            for(const [dx,dy] of [[0,-6],[6,0],[0,6],[-6,0]])flowers.push(dot(x+dx,25+dy,5,color,ink,1));
            flowers.push(dot(x,25,4,art.gold,ink,1));
          }
        }
        return flowers;
      });
      case 'こう読んだら／その通りにしたよ':return [
        scene('room',actor('friend.talk',46),stamp('openBook',46,39,32),voice(68),actor('child',111,true)),
        scene('room',actor('friend',46),voice(92,true),actor('child.talk',111,true))
      ];
      case '合図の手／うなずく友だち':return [
        scene('classroom',actor('child.wave',63),stamp('bell',46,39,25)),
        scene('classroom',actor('friend.nod',86),stamp('bell',69,39,25),
          worked?actor('child.smile',130,true):null)
      ];
      case '貸し出しの記録／返すときの一言':return [
        scene('library',stamp('checked',60,26,48),stamp('book',103,31,35)),
        scene('library',actor('child.talk',43),voice(63),actor('friend.book',108,true))
      ];
    }
    return null;
  }
""";
}
