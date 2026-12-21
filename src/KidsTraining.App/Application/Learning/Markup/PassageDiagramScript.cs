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
    const captions=[r.first,r.second],pictures=q.grade<=6?this.passagePictures(q,art,worked):null;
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
    // The first clue identifies the scene. Do not infer a character's
    // emotions from the answer. Unfamiliar scenes keep their clue cards.
    const {stamp,path,rect,dot,ink,red}=art;
    const scene=(place,...images)=>[...this.readingSetting(art,place,159,54),...images.filter(Boolean)];
    const actor=(key,x,mirror=false)=>stamp(key,x,28,51,mirror);
    const props=(...keys)=>scene('table',...keys.map((key,i)=>stamp(key,79+(i-(keys.length-1)/2)*49,25,45)));
    const photo=subject=>[rect(45,4,69,46,'#fff',ink,2),rect(50,9,59,33,'#bce6fc'),
      stamp(subject,80,25,31),path('M50 39H109','none','#66a97d',5)];
    const bicycle=x=>[dot(x-16,40,11,'none',ink,3),dot(x+16,40,11,'none',ink,3),
      path('M'+(x-16)+' 40l11 -16h16l-12 16h-15l11 -16 -2 -6m-4 0h8m14 6 -2 -7h7m-5 7 5 16','none','#a74523',2.8)];
    const star=path('M79 11L84 22L97 22L87 30L90 42L79 35L68 42L71 30L61 22L74 22Z','#fff',ink,1.4);
    const paperFish=x=>[
      path('M'+x+' 27l16 -11 14 10 10 -9v21l-10 -9 -14 10Z','#f87b55',ink,1.6),
      dot(x+10,26,2,ink)
    ];
    switch(q.reading.first){
      case '返す日':return [props('calendar','book'),props('openBook')];
      case '午前と午後':return [props('pinwheel','boat'),scene('sun',stamp('schoolHouse',65,30,48))];
      case '赤い紙をおる':return [
        scene('table',stamp('redPaper',80,26,51),path('M80 5V47','none','#ffdcd0',2)),
        scene('table',rect(48,7,63,40,red,ink,1.8,2),star)
      ];
      case '朝一番の写真':return [scene('table',...photo('flag')),scene('room',actor('older.talk',79))];
      case '本のしょうかい':return [
        scene('classroom',actor('child.book',79)),
        scene('classroom',actor('friend',53),actor('peer.book',102,true))
      ];
      case '丸いね':return [scene('plain',dot(79,27,worked?9:22,'#bf8443',ink,1.8)),
        scene('plain',worked?rect(44,2,70,50,'#fff',ink,1.5):null,dot(79,27,22,'#e5aa62',ink,2),star)];
      case '昨日のすず':return [props('bell','sing'),props('sing','bell')];
      case '手の中にかくす':return [
        scene('room',actor('child',79),art.h('g',{transform:'translate(51 25) scale(.33)'},...paperFish(64)),
          dot(79,34,5,'#ffdbb1',ink,1.3)),
        scene('room',rect(55,3,54,48,'#9ee6ff',ink,1.6),stamp('stone',79,11,23),
          stamp('stone',85,42,21),...paperFish(60),actor('child.point',32),actor('little',130,true))
      ];
      case '前の席のかばん':{
        const bus=[rect(0,0,159,54,'#f9eadb'),rect(11,4,137,27,'#c3e7fc','#799db2',2,5),
          path('M55 5V31M104 5V31','none','#799db2',3),
          rect(25,17,43,34,'#699fc1',ink,2,6),rect(29,38,49,13,'#93c8dc',ink)];
        const bag=[path('M45 30V25Q53 15 61 25V30','none',ink,2),rect(39,27,28,20,'#f6bb64',ink,2,3)];
        return [[...bus,...bag],[...bus,actor('peer.seated',51),actor('child.seated',117,true)]];
      }
      case '初めの予定':return [props('calendar','sing'),scene('classroom',actor('adult.paper',79))];
      case '本を持ってきた人':return [scene('plain',actor('child.book',80)),scene('plain',actor('peer.book',80,true))];
      case '初めの地図':case '最初の案':return [props('roadMap'),props('roadMap','pencil')];
      case '先週の手紙':return [
        scene('library',actor('child.paper',79)),
        scene('library',stamp('box',55,29,49),stamp('paper',103,25,42))
      ];
      case 'ゆきの赤いかさ':return [
        scene('room',actor('friend',51),path('M74 26Q101 -13 128 26Z',red,ink,2),
          path('M101 5V43q0 9 -8 2','none',ink,2)),
        scene('room',actor('child.point',51),stamp('clock',101,27,42))
      ];
      case '一週目の記録':return [props('calendar','checked'),props('calendar','checked','pencil')];
      case '一まい目の紙':return [
        scene('library',stamp('paper',79,27,51)),
        scene('room',path('M80 0V37L120 54','none',ink,2),stamp('paper',53,22,40))
      ];
      case '店を開く前':return [
        scene('sun',stamp('shop',59,25,48),stamp('broom',99,29,43)),
        scene('sunset',stamp('shop',49,26,48),...bicycle(105))
      ];
      case '花が終わる':return [
        scene('yard',stamp('petals',79,33,44)),
        scene('yard',stamp('plantTag',79,25,52),stamp('paper',97,39,28))
      ];
      case '駅前を出発':return [
        scene('yard',stamp('train',49,25,47),actor('child.walk',103)),
        scene('sea',stamp('boat',88,35,41))
      ];
      case '拾った順':return [props('cards','cards'),props('tree','notebook')];
      case '一回目の会':return [props('calendar','rope'),props('calendar','bean')];
      case '午前の人数':return [scene('sun',stamp('swing',64,30,48)),scene('sun',stamp('swing',64,30,48),stamp('memo',106,31,37))];
      case 'ポケットに入れた手':return [
        scene('yard',path('M51 54V16H107V54','#4c88b7',ink),
          path('M52 23L70 39M106 23L88 39','none',ink,3),
          path('M44 3L63 31M114 3L95 31','none','#f0bb87',10)),
        scene('yard',actor('child.walk',36),...bicycle(103))
      ];
      case '初めて聞く':return [
        scene('classroom',actor('child',51),stamp('wave',101,26,40)),
        scene('classroom',actor('child',51),stamp('sing',101,26,40))
      ];
      case 'パン屋と本屋':return [props('breadSlice','book'),props('flower','chair')];
      case '最初の一枚':return [
        scene('rain',stamp('puddle',79,40,54)),
        scene('rain',stamp('puddle',79,40,54),stamp('clock',126,21,35))
      ];
      case '魚のえさ':return [
        scene('room',rect(41,10,77,38,'#a6e5f6',ink),stamp('fish',84,30,38),stamp('crumb',60,12,17)),
        props('calendar','memo')
      ];
      case '雨がやむ':return [
        scene('yard',stamp('puddle',79,39,54)),
        scene('room',path('M79 48V10Q79 2 87 5Q92 7 90 13','none',ink,3),
          path('M68 16H90L79 47Z','#528eda',ink,1.8),rect(70,24,18,5,'#d9f6ff',ink,1.5))
      ];
      case '外の机':return [
        scene('yard',path('M45 49V36H114V49','none','#82572b',6),rect(32,29,95,8,'#ce9654',ink),
          stamp('paper',79,20,32,false,15)),
        worked?scene('table',stamp('paper',80,27,53),stamp('stone',63,34,19),stamp('stone',97,18,19)):
          props('stone','stone')
      ];
      case '小さな声':return [
        scene('classroom',actor('child',65),stamp('openBook',65,23,38),stamp('wave',93,20,15)),
        scene('classroom',actor('friend',70),stamp('clap',92,33,27))
      ];
      case '晴れた日':return [scene('sun',stamp('paper',79,26,46)),scene('rain',stamp('paper',79,26,46))];
      case '給食の後':return [
        scene('classroom',stamp('plate',79,35,46)),
        scene('classroom',actor('peer',43),actor('child',116,true),
          worked?path('M76 19H61m5 -5l-5 5 5 5M83 19H98m-5 -5l5 5 -5 5','none','#ffe781',2.5):null)
      ];
      case '弟の練習':return [
        scene('yard',actor('little.run',75)),
        scene('yard',actor('little.run',54),stamp('flag',109,27,47))
      ];
      case '一枚目の写真':return [scene('yard',...photo('tree')),scene('classroom',...photo('tree'),stamp('window',132,24,30))];
      case '階段の印':return [
        scene('room',path('M25 50V38H55V26H85V14H115V4H141V50Z','#afc8d8',ink,2),
          worked?path('M33 38H48M62 26H77M92 14H107','none',red,4):null),
        scene('library',stamp('book',79,31,36),worked?path('M70 32H89M96 24H116','none',red,4):null)
      ];
      case '会場の入口':return [
        scene('room',stamp('door',65,27,50),stamp('sing',98,22,27)),
        scene('room',stamp('chair',79,28,50))
      ];
      case '朝のメモ':return ['sun','sunset'].map((sky,i)=>{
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
      case '合図の手':return [
        scene('classroom',actor('child.wave',68),stamp('bell',106,30,32)),
        scene('classroom',actor('friend.nod',87,true),stamp('bell',51,30,32))
      ];
      case '貸し出しの記録':return [
        scene('library',stamp('checked',60,26,48),stamp('book',103,31,35)),
        scene('library',actor('child.talk',53),actor('friend.book',105,true))
      ];
    }
    if(q.reading.scene==='dialogue')return [0,1].map(i=>{
      const bubble=art.h('g',{transform:i?'translate(159 0) scale(-1 1)':'translate(0 0)'},
        path('M84 5H138Q144 5 144 11V24Q144 30 138 30H92L76 36L82 29Q78 27 78 23V11Q78 5 84 5Z',
          '#fff',ink,1.7),...[96,111,126].map(x=>dot(x,18,3,i?'#a3451c':'#184e82')));
      const boxes=q.reading.first==='二つの箱',reading=q.reading.first==='こう読んだら';
      const speaker=boxes?(i?'little.talk':'older.talk'):reading?(i?'child.talk':'friend.talk'):(i?'friend.talk':'child.talk');
      const objects=boxes?[i&&worked?null:rect(i?16:98,37,15,12,'#4b95d6',ink,1.5),
                            rect(i?36:118,34,24,15,'white',ink,1.5)]:
        reading?[stamp('openBook',i?40:119,42,24)]:[];
      return scene('plain',actor(speaker,i?112:47,!!i),bubble,...objects);
    });
    return null;
  }
""";
}
