namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string HistoryObjectsScript = """
  historyObjects(art,key){
    const {h,path:p,dot:c,oval:o,rect:r}=art;
    const ink='#37445c',red='#bf4e36',leaf='#3d8a4d',tan='#ca8748',wood='#7a4430',cream='#fff8da';
    const wheel=x=>h('g',{},c(x,98,6,ink),c(x,98,2.5,'#fff6de'));
    const repeat=(n,f)=>Array.from({length:n},(_,i)=>f(i));
    const bundle=(x,y)=>h('g',{transform:'translate('+x+' '+y+')'},
      r(0,0,24,16,'#ecb552',wood,1.6,6),r(5,0,2,16,wood),r(16,0,2,16,wood));
    const parts=[];
    switch(key){
      case 'shells':
        parts.push(o(84,96,33,12,'#b68155'),
          ...repeat(3,i=>h('g',{transform:'translate('+(61+i*19)+' '+(88-i%2*5)+')'},
            p('M0 0Q9 -11 18 0L12 12H6Z',cream,wood,1.7),
            p('M5 0L8 10M12 0L10 10','none',tan,1.6))),
          p('M61 66L74 57V75Z M100 57L114 66 100 75Z',cream,wood,1.7),
          p('M72 66H105M78 59l4 7 -4 7M86 59l4 7 -4 7M94 59l4 7 -4 7','none',wood,5),
          p('M72 66H105M78 59l4 7 -4 7M86 59l4 7 -4 7M94 59l4 7 -4 7','none',cream,2.5),c(105,65,1.6,ink));
        break;
      case 'rice':case 'paddy':
        if(key==='paddy')parts.push(p('M45 79H150V116H42Z','#98deea','#8a8936',4),
          p('M54 94L133 85','none','#ffffd8',3),p('M-34 112H65V98','none','#95713a',13),
          p('M-34 112H65V94','none','#51b9e0',7));
        for(const x of [65,82,100])parts.push(
          p('M'+x+' 101l-8 -16 8 7 6 -8 -6 16V71q8 -12 12 3','none',leaf,2.8),
          ...repeat(4,i=>o(x+4+3*i,67+i*i*.75,2.6,5,'#ffcb44','#bd781e',1)));
        break;
      case 'pot':
        parts.push(p('M58 102l52 3m-2 -5 -48 7','none',wood,4),p('M76 102Q60 100 76 83L85 91 96 81Q108 102 90 102Z','#f07229'),
          p('M64 57L73 72Q59 87 79 94H93Q111 87 98 72L108 57Z',tan,wood,2.4),
          o(86,58,22,5,wood),p('M70 65l7 6 7 -6 7 6 10 -6M74 80l6 5 7 -5 7 5 7 -5','none','#7d4027',2.6),
          p('M82 53q-6 -4 0 -9m9 6q-4 -5 1 -11','none',cream,3.4));
        break;
      case 'tablets':
        for(const [i,x] of [64,79,94].entries())parts.push(h('g',{transform:'rotate('+(i*11-11)+' '+x+' 96)'},
          r(x,62,11,40,'#efb974',wood,1.6),...repeat(5,j=>r(x+3,67+j*6,5,3,wood))));
        break;
      case 'tiles':
        parts.push(...repeat(4,i=>p('M'+(56+i*13)+' 99v-19q6 -14 14 0v19Z','#6f8c98',ink,2)),
          ...repeat(4,i=>c(63+i*13,99,7,'#8ba7ab',ink,2)));
        break;
      case 'letter':case 'abacus':case 'papers':
        parts.push(r(58,90,56,8,tan,wood,2),r(61,96,6,10,wood),r(105,96,6,10,wood),
          p('M64 67L101 70 106 90H67Z',cream,wood,1.4),r(75,71,2,13,ink),r(81,73,2,7,ink));
        if(key==='abacus'){
          parts.push(r(55,75,54,19,wood,ink,1.5),...repeat(6,i=>h('g',{},
            c(62+i*8,80,2.9,'#fbc572'),c(62+i*8,89,2.9,'#fbc572'))));
        }else if(key==='letter')parts.push(p('M90 85L109 51','none',wood,4),p('M89 79l-5 11 9 -8Z',ink),r(97,84,13,6,ink));
        else parts.push(...repeat(3,i=>r(84,76+5*i,28,5,cream,wood,1.5)));
        break;
      case 'bow':
        parts.push(p('M76 36Q133 62 77 106','none',wood,5),p('M76 36V106M89 48L64 97','none',ink,1.8),
          p('M93 40l-1 12 -9 -4Z',ink),p('M68 87l-8 3 -3 12 10 -5Z',red));
        break;
      case 'market':
        parts.push(...repeat(5,i=>c(66+i*9,79-(i%2)*6,7,i%2?'#97bc41':'#e66734',leaf,1.5)),
          p('M55 78H111L104 101H61Z','#d99752',wood,2),p('M59 84H109M61 93H106M73 79V99M93 79V99','none','#864c2b',2));
        break;
      case 'tea':
        parts.push(r(59,89,54,6,tan,wood,2),r(63,93,6,10,wood),r(104,93,6,10,wood),
          o(80,79,13,10,'#527d81',ink,2),p('M69 78l-9 -7h7l6 5M92 76q17 -7 0 9','none',ink,3),
          r(73,66,14,5,ink),c(80,64,2,ink),r(98,78,12,11,cream,ink,2));
        break;
      case 'banner':
        parts.push(p('M68 103V40H107','none',wood,4),r(70,43,36,47,red,ink,1.6,0),c(88,64,9,cream),c(88,64,5,red));
        break;
      case 'litter':
        parts.push(p('M48 66H118','none',wood,5),p('M68 67l-8 30h48l-6 -30Z','#cf9257',wood,2),
          r(60,75,50,25,tan,wood,2),r(75,76,21,24,'#303e64'),r(62,73,46,5,ink),r(59,99,52,4,ink));
        break;
      case 'print':
        parts.push(r(59,55,54,49,cream,wood,2),r(63,60,46,39,'#b7deec'),
          p('M63 90L90 65 109 89Z','#365785'),p('M79 75L90 65 99 76 92 73 90 77 87 74Z',cream),
          p('M63 98V78Q75 68 83 82Q71 77 76 88T109 85V98Z','#2c88ad'),p('M65 80Q74 72 79 79M67 92Q83 87 90 95','none',cream,2));
        break;
      case 'survey':
        parts.push(p('M83 65l-20 40M83 65l22 40M83 65V105','none',wood,4),o(83,65,20,7,tan,ink,2),
          p('M70 62V52M95 62V52M72 58h22','none',ink,3));
        break;
      case 'ship':
        parts.push(p('M50 82L118 78 104 95H66Z',wood,ink,2),p('M82 80V21M57 38H109','none',wood,3),
          p('M61 39Q66 59 58 75H107Q114 56 105 39Z',cream,wood,1.5),p('M83 38V76M63 57H109','none','#b39a6b',1.6));
        break;
      case 'bales':parts.push(bundle(59,84),bundle(86,84),bundle(72,67));break;
      case 'lamp':
        parts.push(r(79,47,6,55,ink),r(74,96,16,8,ink),p('M68 33H96L91 57H74Z','#ffdf6b',ink,2.6),
          p('M64 33L82 20 100 33Z',ink),c(82,20,3,ink),r(80,34,3,22,ink));
        break;
      case 'steam':
        parts.push(r(48,102,78,3,ink),r(62,59,11,21,ink),r(58,55,19,7,ink),
          r(54,76,55,20,'#3f5b6f',ink,2),r(87,61,26,34,'#375163',ink,2),r(83,58,34,6,ink),
          r(93,68,13,12,cream),r(53,91,63,6,red),wheel(65),wheel(84),wheel(104),
          p('M65 98H104','none','#e3a763',2.6),...[0,1,2].map(i=>c(66+i*9,48-i*8,5+i*2,'#fffefa','#9aaaba',1)));
        break;
      case 'gear':case 'silk':
        parts.push(r(61,97,50,6,wood),p('M68 99L86 64 102 99','none',wood,4),c(85,77,20,cream,wood,3),
          ...repeat(4,i=>p('M85 77l'+[20,0,-20,0][i]+' '+[0,20,0,-20][i],'none',wood,3)),c(85,77,4,tan,ink,1.5));
        if(key==='gear')parts.push(...repeat(10,i=>h('g',{transform:'rotate('+(36*i)+' 85 77)'},r(80,52,10,7,ink))));
        else parts.push(r(63,66,43,19,'#fffbe2','#ce9e56',1.5),...repeat(4,i=>r(66,69+4*i,37,1,'#e4c990')));
        break;
      case 'tram':case 'bus':
        parts.push(r(54,52,62,44,key==='tram'?'#267969':'#3485af',ink,2,6),r(55,58,60,18,'#fff5dc'),
          ...repeat(4,i=>r(57+15*i,60,11,14,'#9fddf2',ink,1.7)),r(55,78,60,4,'#f9c54b'),
          c(61,88,3,cream),c(110,88,3,cream),wheel(68),wheel(102));
        if(key==='tram')parts.push(r(50,101,80,2,ink),p('M77 51L90 29 103 51M71 29H111','none',ink,2.5));
        break;
      case 'radio':case 'tv':{
        const tv=key==='tv';
        if(tv)parts.push(p('M73 50L87 64 97 49','none',ink,2.4),c(73,50,2,ink),c(97,49,2,ink));
        parts.push(r(60,96,5,10,wood),r(103,96,5,10,wood),r(54,62,60,37,'#b76e46',ink,2,5),
          r(59,66,39,28,tv?'#a5d8e6':'#623b32',ink,2,7),c(106,72,4,cream,ink,1.6),c(106,85,4,cream,ink,1.6));
        if(tv)parts.push(p('M64 78l8 -8M67 84l12 -12','none','#edfffb',3));
        else parts.push(...repeat(4,i=>r(64,70+i*6,30,3,'#d2975b')));
        break;
      }
      case 'washer':
        parts.push(r(64,65,39,37,'#edfaf3',ink,2,5),r(64,68,39,7,'#61acae'),o(83,65,20,5,'#a8dada',ink,2),
          r(65,48,36,14,'#cff2ee',ink,2),r(69,53,28,4,ink),p('M101 52h8v10h6','none',ink,3),r(69,102,5,4,ink),r(94,102,5,4,ink));
        break;
      case 'basin':
        parts.push(o(83,83,28,8,'#85c8ed',wood,2),p('M56 83Q85 93 110 83L104 102H61Z','#d69753',wood,2),
          r(74,51,23,36,'#f9c571',wood,2),...repeat(6,i=>r(78,55+i*5,15,2,tan)),p('M60 96h46','none',wood,2));
        break;
      case 'fridge':
        parts.push(r(70,39,36,65,'#ecfbf6',ink,2,6),r(73,43,30,10,'#a8d4d4'),r(75,65,4,14,ink),
          p('M55 93q8 -21 18 0M52 93H76L72 105H56Z',tan,wood,2));
        break;
      case 'express':
        parts.push(r(43,98,90,5,ink),p('M133 56H87Q75 57 67 75C48 81 45 97 61 97H133Z',cream,ink,2.4),
          p('M71 73L78 62H90V73ZM99 63h10v9H99ZM116 63h10v9h-10Z',ink),
          r(55,86,78,6,'#3369a2'),o(58,86,9,9,'#f6f3df',ink,1.7),c(77,81,3,'#efb438'));
        break;
      case 'bag':
        parts.push(p('M74 74V65H94V74','none',ink,4),r(62,69,44,33,'#ad563a',wood,2,5),
          r(64,70,40,19,'#db7254',wood,2,5),r(81,85,6,9,'#ffd061',wood,1.5));
        break;
      case 'well':
        parts.push(r(58,76,48,25,tan,wood,2),o(82,76,24,6,'#3997aa',wood,2),r(61,44,5,35,wood),r(99,44,5,35,wood),
          p('M52 44L83 28 113 44Z',ink),p('M82 44V67','none',wood,2),r(74,61,17,13,'#dda455',wood,1.7),r(60,92,44,3,wood));
        break;
      case 'tap':
        parts.push(p('M98 98V58H77V67','none',ink,11),p('M98 98V58H77V67','none','#adbfc8',7),
          p('M88 58V48M80 48H96','none',ink,5),p('M77 74V91','none','#38aeed',5),
          p('M55 88H114L106 103H62Z','#f3ffff',ink,2));
        break;
      case 'field':
        parts.push(r(52,85,70,29,'#a46844'),...repeat(3,i=>h('g',{transform:'translate('+(64+20*i)+' 86)'},
          o(0,0,8,9,leaf),o(-5,-1,5,10,'#8bc94e'),o(5,0,5,8,'#66b355'))));
        break;
      case 'slide':
        parts.push(p('M98 103V67H111V103M99 81H111M99 90H111','none',ink,3),
          p('M98 70L67 98H56','none',red,7),p('M97 69v-8h14v8','none','#ffbd34',4));
        break;
      default:throw Error('Unknown history object '+key);
    }
    return h('g',{'data-history-object':key},...parts);
  }
""";
}
