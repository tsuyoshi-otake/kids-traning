namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string HistoryLandscapeScript = """
  historyLandscape(art,key){
    const {h,path:p,rect:r,dot:c,oval:o}=art;
    const timber='#864932',tile='#324c65',paper='#fff1ce',red='#bc4935',blue='#477b9b';
    const repeat=(n,draw)=>Array.from({length:n},(_,i)=>draw(i));
    const dusk=['mill','factory','shop','town','coast'].includes(key);
    const layers=[r(-80,-2,280,120,dusk?'#ffe6bc':'#c3eafa'),
      c(23,18,11,dusk?'#ffac51':'#ffca51'),
      p('M39 25q0 -5 7 -5q5 -12 14 -3q10 -3 13 8Z M-34 32q5 -8 11 -5q11 -14 20 5Z M118 20q10 -10 16 -4q10 -10 20 4Z','#fffef2'),
      p('M-80 72L-20 36 9 64 44 31 96 66 144 38 204 72V116H-80Z','#81c0ac'),
      r(-80,69,280,47,'#c9d985'),p('M-80 85Q76 66 200 84V120H-80Z','#f5d597'),
      o(71,104,49,5,'#d5ae6f')];
    const tree=(x,y)=>h('g',{transform:'translate('+x+' '+y+')'},
      r(-2,-30,4,30,timber),c(0,-34,11,'#419876'),c(-6,-25,9,'#4eac72'),c(6,-24,8,'#368568'));
    layers.push(tree(-4,76),tree(129,74));
    const roof=(x,y,w,fill=tile)=>h('g',{transform:'translate('+x+' '+y+') scale('+(w/80)+' 1)'},
      p('M0 16Q12 17 23 0H57Q68 17 80 16Q66 24 14 24Z',fill,'#283f55',1.5),
      p('M3 16Q40 23 77 16M23 0H57','none','#83a5ae',2.4));
    const window=(x,y,w,height)=>h('g',{},r(x,y,w,height,'#bddeea',tile,1.7,0),
      p('M'+(x+2)+' '+(y+height/2)+'h'+(w-4)+' M'+(x+w/2)+' '+y+'v'+height,'none','#fffdeb',1.6));
    const street=()=>layers.push(r(-80,73,280,43,'#cfcbc2'),r(-80,74,280,5,'#f6f1d9'),r(-80,102,280,14,'#e8d5ad'));
    switch(key){
      case 'hut':case 'store':{
        const raised=key==='store';
        if(raised){
          for(const x of [54,74,97])layers.push(r(x,37,6,40,timber),r(x-4,56,14,4,'#633e2a'));
          layers.push(r(45,30,65,22,'#d99752',timber,2),...repeat(7,i=>r(48+i*9,35,2,16,'#aa6839')),
            r(69,32,16,19,'#603b30'),p('M74 52L64 76M81 52L71 76M71 58h7m-9 5h7m-9 5h7','none','#8f572d',2.6));
        }
        const y=raised?35:75;
        layers.push(p('M33 '+y+'L68 13H86L118 '+y+'Z','#d99840','#885029',2),
          p('M33 '+y+'L68 13H86L61 '+y+'Z','#efba5b'),p('M64 12H90M63 6l10 10m0 -10 -10 10M82 6l10 10m0 -10 -10 10','none',timber,3));
        if(!raised)layers.push(p('M63 74V59Q72 45 82 59V74Z','#573e33'),
          p('M43 61L58 39M91 44l9 16M49 56L60 38M85 22l9 17','none','#f6cf77',3));
        break;
      }
      case 'gate':case 'pagoda':{
        const tower=key==='pagoda';
        for(const [i,width] of (tower?[48,61,75]:[71,98]).entries()){
          const x=78-width/2,y=(tower?8:4)+i*(tower?17:26);
          layers.push(r(x+9,y+13,width-18,tower?20:30,paper,red,2),
            ...repeat(5,j=>r(x+8+(width-20)*j/4,y+18,4,tower?16:26,red)),
            r(x+5,y+22,width-10,4,red),roof(x,y,width,'#365972'));
        }
        if(tower)layers.push(p('M78 1V9','none',timber,2),c(78,4,2,'#ffcd4f'));
        else layers.push(r(68,57,19,17,'#613a32'),r(62,74,31,3,'#fff8dc'));
        break;
      }
      case 'palace':
        layers.push(r(41,31,73,42,paper,timber,2),...repeat(5,i=>r(42+17*i,29,4,45,'#bc583a')),
          r(64,36,26,33,'#563b3e'),r(56,36,41,17,'#efa448'),
          ...repeat(4,i=>r(57,38+i*4,39,1.3,'#bb6f32')),r(72,40,8,15,'#a2443c'),
          roof(29,10,96,'#775147'),r(37,68,81,6,timber),p('M33 63H118M48 58V70M101 58V70','none','#c64329',3),
          c(113,45,8,'#eb8795'),c(106,40,6,'#ffbdba'),c(116,36,6,'#ff9b98'));
        break;
      case 'manor':
        layers.push(r(38,32,74,42,paper,timber,2),roof(29,8,94,'#574940'),
          r(65,38,21,36,'#624333'),r(71,37,2,36,'#a97648'),
          ...repeat(6,i=>p('M'+(i<3?38+i*8:88+(i-3)*8)+' 75v-24l4 -7 4 7v24Z','#b37843',timber,1.4)),
          p('M30 61H62M88 61H126','none',timber,4));
        break;
      case 'castle':
        layers.push(p('M39 82L51 55H104L117 82Z','#78808a',tile,2),
          ...repeat(3,i=>h('g',{},r(60-i*8,12+i*18,34+i*16,16,'#fffaf0',tile,1.6),
            ...repeat(3,j=>r(66+j*9,17+i*18,4,6,tile)),
            h('g',{transform:'translate(0 '+(2+18*i)+') scale(1 .52)'},roof(53-i*10,0,48+i*20)))));
        break;
      case 'room':
        layers.push(r(-50,0,220,116,'#cbd786'),r(-50,0,220,72,'#ffe4af'),r(-50,64,220,6,timber),
          r(10,6,70,58,'#fff9dc',timber,3,0),...repeat(6,i=>r(12+i*11,7,1.5,57,'#b48b57')),
          ...repeat(4,i=>r(11,16+i*12,67,1.8,'#b48b57')),r(43,6,3,58,timber),
          r(83,38,43,4,timber),r(100,42,4,16,timber),r(101,55,28,4,timber),
          p('M94 38q-10 -5 -2 -13h6q8 8 -1 13Z',blue),p('M95 25l8 -9M95 25l-2 -12','none','#4e9354',2),
          c(103,16,4,'#e16659'),c(92,12,4,'#efae3d'),
          p('M-64 91H180M60 91l-4 30M85 70l7 21','none','#618454',3));
        break;
      case 'stall':
        layers.push(r(45,35,4,45,timber),r(105,35,4,45,timber),p('M33 42L54 12H103L118 42Z',paper,timber,2),
          ...repeat(3,i=>p('M'+(55+i*15)+' 13l-9 28h8l8 -28Z','#dc7253')),r(39,58,78,17,'#b77640'));
        break;
      case 'shop':case 'warehouse':case 'cottage':case 'office':{
        const shop=key==='shop',warehouse=key==='warehouse';
        layers.push(r(39,26,74,49,paper,timber,2),roof(29,8,94),
          ...repeat(warehouse?2:6,i=>r(46+i*(warehouse?44:11),34,warehouse?13:7,13,tile)),
          r(43,50,64,25,warehouse?'#725440':'#ab693e'),...repeat(9,i=>r(44+i*7,52,2,22,'#623d2e')),
          p('M28 50L40 43H111L122 50Z',tile));
        if(shop)layers.push(...repeat(4,i=>r(44+i*15,51,14,14,'#255f89')),c(67,58,3,paper),
          o(107,56,7,11,'#ee5639',timber,1.2),r(103,44,8,4,tile),r(103,64,8,4,tile));
        break;
      }
      case 'coast':
        layers.push(r(-80,62,280,54,'#73c8e6'),p('M-60 62L13 62 68 86 89 118H-60Z','#f0ce90'),
          p('M54 76h20m21 23h24m-7 -8h24M69 68h8','none','#d6f7ff',3));
        break;
      case 'road':
        layers.push(tree(65,70),tree(106,70),p('M36 78H66L120 116H45Z','#fae6c2'));
        break;
      case 'brick':case 'town':case 'station':{
        street();
        const wall=key==='station'?'#e4dfc6':key==='town'?'#e9ba6e':'#ce6748';
        layers.push(r(34,21,91,53,wall),r(32,17,94,6,tile),
          ...repeat(9,i=>r(36,24+5*i,87,1,'#f6dbac')),
          ...repeat(5,i=>h('g',{},r(38+18*i,26,13,17,paper),window(40+18*i,28,9,14),
            p('M'+(38+i*18)+' 73v-16a7 7 0 0 1 14 0v16Z',blue,paper,3))),
          r(32,44,94,4,paper));
        if(key==='station')layers.push(p('M42 24L76 5 111 24Z',paper,tile,2),c(76,18,6,'#fff',tile,1.4),
          p('M76 14v4h3','none',tile,1.5));
        if(key==='town')layers.push(p('M29 6H136M88 7l-14 46','none',tile,1.6));
        break;
      }
      case 'pole':
        layers.push(...repeat(3,i=>h('g',{},r(52+30*i,8+i*10,4,70-i*10,timber),
          r(44+30*i,12+i*10,20,4,timber),r(46+30*i,8+i*10,4,5,tile),r(58+30*i,8+i*10,4,5,tile))),
          p('M-44 10Q24 29 48 10Q58 21 78 20Q88 30 108 30L170 42M-36 10Q18 28 60 10Q70 21 90 20Q100 30 120 30L170 38','none',tile,1.3));
        break;
      case 'mill':case 'factory':
        street();
        layers.push(r(91,8,12,54,'#ac5537'),r(89,6,16,6,'#814434'),
          p('M29 73V37L56 17 80 37 101 21 130 37V73Z','#c96645',timber,2),
          p('M28 38L56 16 80 36 101 20 130 37','none',key==='mill'?tile:paper,4),
          p('M29 49H127','none',paper,4),
          ...repeat(5,i=>window(40+17*i,37,10,27)));
        if(key==='mill')layers.push(...repeat(5,i=>r(34+17*i,37,3,35,'#744333')));
        break;
      case 'flats':case 'school':case 'city':case 'library':{
        const school=key==='school',library=key==='library';
        const wall=school?'#f7cf76':library?'#ef9874':'#fff7de';
        if(!library)street();
        if(key==='city')layers.push(r(8,24,28,45,blue),r(90,5,40,64,blue),r(125,17,24,56,'#6287ad'));
        layers.push(r(34,19,81,55,wall,blue,1.5,0),r(31,16,87,5,blue),
          ...repeat(3,j=>h('g',{},...repeat(5,i=>window(38+i*15,25+j*17,11,9)),
            r(33,34+j*17,83,4,key==='flats'?'#e4b97b':paper))));
        if(school)layers.push(c(74,18,10,'white',tile,2),p('M74 12v6l5 2','none',tile,1.6));
        if(library)layers.push(r(54,23,43,26,blue),
          p('M75 32q-9 -5 -16 -3v13q9 -1 16 3q7 -4 16 -3v-13q-9 -2 -16 3Z',paper),r(74,32,2,13,blue));
        if(key==='flats')layers.push(...repeat(3,i=>p('M'+(44+23*i)+' 39l-5 5 4 2 1 -2v5h9v-5l2 2 3 -2 -5 -5Z',['#e4765a','#4ca6b4','#f4bc46'][i])));
        break;
      }
      case 'house':
        layers.push(r(43,39,68,36,paper,timber,2),p('M31 40L76 9 120 40Z','#db7145',timber,2),
          r(71,48,16,27,timber),window(48,48,16,15),window(92,48,14,15));
        break;
      default:throw Error('Unknown history setting '+key);
    }
    return h('g',{'data-history-setting':key},...layers);
  }
""";
}
