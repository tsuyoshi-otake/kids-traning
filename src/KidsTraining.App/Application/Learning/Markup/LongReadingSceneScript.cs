namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string LongReadingSceneScript = """
  longReadingScene(q,worked){
    const story=q?.longReading;
    if(!story)return null;
    const places={library:'図書室で本を開く',stage:'舞台で紙を手に話す',garden:'菜園で植物の世話をする',
      sports:'校庭で走る',music:'鍵盤を弾く',gallery:'展示室で作品を見る',route:'分かれ道で案内板を見る',classroom:'教室で紙を使って話す'};
    const expressions={smile:'ほほえむ',relief:'ほっとした顔',worry:'心配そうな顔',surprise:'おどろいた顔',
      think:'考えこむ顔',happy:'うれしそうな笑顔'};
    const {scene,first,second,number}=story,grade=q.passageGrade||q.grade;
    if(!Object.hasOwn(places,scene)||![first,second].every(s=>typeof s==='string'&&s.trim()))return null;
    // Do not consult the answer, the inferred expression or the connection in the quiz.
    const mood=worked?story.mood:'neutral';
    if(worked&&(!Object.hasOwn(expressions,mood)||typeof story.link!=='string'||!story.link.trim()))return null;
    const art=this.sceneShapes(),{h,rect,text,path,dot}=art;
    const rows=[first,second].map(s=>{
      if(s.length<=8)return [s];
      const mid=Math.floor(s.length/2);
      const cut=[mid,mid+1,mid-1,mid+2,mid-2].find(n=>/[ 　、をがでとはにのへ]/.test(s[n-1])&&!/[、。っゃゅょー」]/.test(s[n]))||mid;
      return [s.slice(0,cut).trim(),s.slice(cut).trim()];
    });
    const base=116+(rows.some(lines=>lines.length===2)?52:31),green='#0c6253';
    const parts=rows.map((lines,i)=>{
      const x=i?192:4,cx=x+82,shade=i?'#ffefda':'#e7f3ff',border=i?'#ce9153':'#6f9ec5';
      const captionY=116+(base-116)/2+6-(lines.length-1)*11;
      return h('g',{'data-clue':i+1},
        rect(x,4,164,base-4,shade,'none',0,6),
        h('svg',{x,y:4,width:164,height:112,viewBox:'0 0 164 112',overflow:'hidden','aria-hidden':true},
          ...this.longReadingPanel(art,scene,i===1,i?mood:'neutral',grade,number,worked)),
        rect(x,4,164,base-4,'none',border,1.7,5),
        ...lines.map((s,j)=>text(cx,captionY+j*22,s,'#203e58',Math.min(19,154/s.length))));
    });
    if(scene==='route'&&grade===2){
      places.route=number===1?'左に川、右にさくらの木。分かれ道の立てふだ':
        number===2?'ベビーカーをおす人と話す。池のそばに石のかいだん':'公園への二つの矢印。ベビーカーをおす人';
      if(worked&&number!==2)places.route+='。左は八分で平ら、右は五分でかいだん';
    }
    if(scene==='classroom'&&grade===3)places.classroom='二つのはこに紙をわたしたはし';
    if(scene==='gallery'&&grade===9)places.gallery='展示室の茶わんといす';
    let description=places[scene]+'。'+first+'。'+second;
    if(worked){
      parts.push(path('M172 62H188M181 54L189 62L181 70','none','#a24423',3.5),
        path('M86 '+base+'v7h188v-7m-94 7v7','none',green,2.5),
        rect(4,base+14,352,35,'#def5eb','#78b7a8',1.5,7),
        text(180,base+38,story.link,green,Math.min(20,338/story.link.length)));
      description+='。'+expressions[mood]+'。'+story.link;
    }else{
      parts.push(dot(180,62,12,'#fff9e9','#cc8243',1.6),text(180,69,'？','#983d16',19));
      description+='。二つの場面のつながりは？';
    }
    return h('svg',{viewBox:'0 0 360 '+(base+(worked?54:4)),role:'img',focusable:'false',
      'data-diagram':'long-reading','data-scene':scene,'data-mood':mood,'aria-label':description,
      strokeLinejoin:'round',strokeLinecap:'round'},...parts);
  }
  longReadingPanel(art,scene,later,mood,grade,number,worked){
    const teen=grade>=7;
    const {h,path:p,dot:c,oval:o,rect:r}=art;
    const ink='#283e53',skin='#ffdbb4',edge='#734b40',cream='#fff8e2',wood='#ad653e';
    const shirt=scene==='sports'?'#f16c43':scene==='music'||scene==='stage'?'#5160a7':'#168981';
    const group=(transform,...parts)=>h('g',{transform},...parts);
    const line=(d,color=ink,w=2)=>p(d,'none',color,w);
    const hand=(x,y)=>o(x,y,5.3,4.6,skin,edge,1.4);
    const sleeve=(d,color=shirt)=>[line(d,ink,13),line(d,color,10)];
    const actor=(x,y,tilt,gaze=0,talk=false)=>group('translate('+x+' '+y+')',
      p('M-20 78L-19 35Q-19 18 0 18Q19 18 20 37L22 78Z',shirt,ink,2),
      p('M-10 21L0 32L10 21Z',cream),r(-5,12,10,12,skin,edge,1.3,4),
      line('M-12 22L-5 33L0 29L6 33L12 23',teen?cream:'#ffffff80',2),
      this.longReadingFace(art,mood,tilt,gaze,talk,teen));
    const windowLight=[r(0,0,164,112,'#ffefd4'),r(0,87,164,25,'#dfb37a'),
      line('M0 87H164M12 112L30 87M138 87L155 112','#c68d56',2)];
    const outdoors=[r(0,0,164,112,'#ace4fb'),o(33,18,28,7,'white'),o(41,14,12,9,'white'),
      p('M0 58Q21 27 52 48Q89 24 116 54Q140 28 164 49V112H0Z','#69b787'),r(0,61,164,51,'#a8d678')];
    const paper=(x,y,angle)=>group('translate('+x+' '+y+') rotate('+angle+')',
      r(-18,-15,36,30,'#fffefa',ink,1.6,1),line('M-11 -8H11M-11 -2H7M-11 4H11M-11 10H4','#7693a8',1.7));
    const note=(x,y)=>group('translate('+x+' '+y+') rotate(12)',o(0,0,4,2.8,ink),line('M3 0V-13L9 -9',ink,2.6));
    const friend=(x,y,k,talk=false)=>group('translate('+x+' '+y+') scale('+k+' '+Math.abs(k)+')',
      p('M-20 65L-17 30Q0 9 18 30L20 65Z','#e18a37',ink,1.8),line('M-9 22L0 30L10 22',cream,3),
      this.longReadingFace(art,'neutral',3,1,talk,teen));
    switch(scene){
      case 'library':{
        const shelves=[];
        const books=['#859fd1','#ef8769','#6fb7a5','#f4be57','#eee2ba','#7382b4'];
        for(const y of [36,72]){
          for(let i=0;i<15;i++){
            const tall=22+(i*7+y)%11,x=4+i*10.6;
            shelves.push(r(x,y-tall,9,tall,books[(i+y/4)%books.length],'#805337',.8,1),r(x+1,y-7,7,2,cream));
          }
          shelves.push(r(0,y,164,5,wood));
        }
        return [r(0,0,164,112,'#946245'),...shelves,r(19,49,70,51,'#de9969',wood,2,7),
          ...(grade===1||grade===3||grade===7?[friend(later?121:139,later?44:57,grade===1?-.74:-.91,later)]:[]),
          actor(60,35,later?3:12,later?0:3),...sleeve('M45 70L36 89L56 83M76 68L94 83L117 78'),
          r(0,95,164,17,'#f6cc91'),line('M0 95H164',wood,3),
          p('M48 62L84 70L123 61V92L85 101L48 92Z','#c54838',ink,2),
          p('M51 58Q70 57 85 67Q101 57 120 58V88Q101 88 85 97Q68 88 51 88Z','#fffdf1',ink,1.4),
          line('M85 67V97','#be9470',1.8),
          line('M58 66L77 71M58 72L77 77M58 78L72 82M93 71L112 66M93 77L112 72M93 83L107 79','#7c9aa8',1.7),
          ...(later?[p('M85 96L81 61L103 51L99 84Z',cream,'#b18f64',1.5)]:[]),hand(50,82),hand(120,79),
          ...(later&&grade>1?[paper(141,93,-10),line('M129 104L152 81','#cf7926',4)]:[])];
      }
      case 'stage':
      case 'classroom':{
        if(grade===3&&scene==='classroom'){
          const folded=later&&number!==1,fallen=later&&number===1&&worked;
          return [...windowLight,actor(later?111:55,32,later?13:6,3),r(0,68,164,44,'#f6ce94'),
            ...[13,116].map(x=>r(x,75,35,29,'#dd9855',wood,2,1)),
            ...(folded?[p('M20 75L29 66H144L135 75Z',cream,ink,1.4),
              line('M20 75l6 -8 6 8 6 -8 6 8 6 -8 6 8 6 -8 6 8 6 -8 6 8 6 -8 6 8 6 -8 6 8 6 -8 6 8 6 -8 6 8 6 -8 6 8',ink,1.7)]
              :[line(fallen?'M27 72H48Q80 108 116 72H140':'M27 72H140',ink,6),
                line(fallen?'M27 72H48Q80 108 116 72H140':'M27 72H140',cream,4)]),
            ...(later&&number===1?[o(81,fallen?103:66,8,4,'#ec6c48',ink,1.5)]:[]),
            ...(worked&&folded?[...['#c65b43','#578de3','#f5bc41'].map((color,i)=>o(60+i*21,62,8,4,color,ink,1.4))]:[])];
        }
        const concert=scene==='stage',x=concert?75:57;
        const setting=concert?[r(0,0,164,112,'#62335b'),p('M62 0H98L148 104H11Z','#ffce9270'),
          ...[false,true].map(right=>group(right?'translate(164 0) scale(-1 1)':'translate(0 0)',
            p('M0 0H52Q47 39 18 60L33 101H0Z','#bb384e','#742243',2),
            line('M23 0Q23 35 11 60L17 101M39 0Q39 34 15 60','#e75f60',4),line('M2 59H18','#ffc355',6))),
          r(0,100,164,12,'#bf7445'),line('M0 101H164','#ffe19e',3)]
          :[...windowLight,r(6,7,152,65,'#285f59','#a66d3f',4,2),
            line('M13 64H151','#99beb0',1.4),r(127,65,16,4,cream),paper(123,35,-3),c(123,21,3,'#f5b543')];
        const out=later?(concert?'M91 67L105 77L122 63':'M73 66L89 66L108 46'):
          (concert?'M91 67L100 86L91 81':'M73 66L82 86L73 81');
        if(!later&&concert&&[3,4,7].includes(grade))return [...windowLight,actor(44,34,8,2,true),friend(119,36,-1),
          paper(55,78,-6),hand(38,82),hand(72,81),...(grade===4?[paper(116,77,4)]:[])];
        if(!later&&!concert)return [...windowLight,r(0,63,164,49,'#ecbc7e'),friend(135,32,-.9,true),
          paper(39,70,-7),paper(85,75,6),line('M120 104L86 77','#dd8541',6),hand(111,96)];
        return [...setting,actor(x,34,later?-3:8,later?0:2,true),
          ...sleeve('M'+(x-16)+' 65l-9 18 6 1'),...sleeve(out),
          paper(x-3,78,later?-7:4),hand(x-20,83),later?hand(concert?122:108,concert?63:46):hand(x+15,81),
          ...(concert?[line('M111 110V56L103 49',ink,4),p('M100 43L115 52L109 59L95 48Z','#768fa5',ink,1.5),
            c(98,44,6.3,ink),line('M95 42L99 40','#a4bfca',2)]:[]),
          ...(later?[line('M'+(x+23)+' 38l6 -4m-6 9h8',concert?'#ffe18e':'#fff4ba',2.4)]:[])];
      }
      case 'garden':{
        const sprout=(x,y,k)=>group('translate('+x+' '+y+') scale('+k+')',
          line('M0 0Q-2 -16 2 -33','#30734e',3),
          p('M0 -11Q-18 -10 -21 -28Q-2 -29 0 -11ZM0 -22Q4 -38 20 -37Q19 -20 0 -22Z','#49a75e','#246748',1.8),
          line('M-14 -23L-1 -13M2 -24L14 -33','#bfdf74',1.6));
        return [...outdoors,...Array.from({length:11},(_,i)=>p('M'+(i*16)+' 70v-23l5 -6 5 6v23Z',cream)),
          r(0,55,164,5,'#e0b67e'),actor(42,32,later?13:5,2),...sleeve('M27 65L29 80L57 80M58 64L65 55L76 57'),
          r(0,90,164,22,'#975b3e'),o(128,99,25,6,'#693d2d'),sprout(126,98,1),sprout(19,99,.7),
          group('translate(75 75) rotate('+(grade===1?17:0)+')',
            line('M-18 -9Q-18 -32 2 -22Q12 -19 12 -9','#3e6c7b',5),
            p('M10 0L36 -18L38 -10L16 10Z','#94dae0',ink,1.8),
            p('M32 -20L40 -23L46 -10L38 -7Z','#3da2bd',ink,1.8),
            r(-20,-12,36,27,'#63bad2',ink,2,5),line('M-14 -4H10','#c8f6f3',3)),
          hand(later?80:74,54),hand(56,80),
          ...(later&&grade===1?[p('M129 75Q79 65 101 41Q128 25 145 52Q151 69 129 75Z','#5aaa4b','#1c6541',2),
            line('M128 74L119 43M126 64L105 53M126 64L140 50','#caed89',2)]:[]),
          ...(later&&grade!==1?[r(96,35,61,52,grade===11?'#284f50':cream,wood,2),r(124,87,5,22,wood),
            ...(grade===4?Array.from({length:12},(_,i)=>c(105+i%4*14,45+Math.floor(i/4)*15,4.3,'none','#486b7b',1.5)):
              [line('M102 47H146M102 58H137M102 70H121',grade===11?cream:ink,2)])]:[]),
          ...(grade===1?[line('M119 73L125 82M124 71L132 78M114 76L117 83','#0878cc',2.5),
            c(130,87,2,'#0878cc'),c(120,89,2,'#0878cc')]:[])];
      }
      case 'sports':{
        const stride=later?'M-6 45L-20 59L-39 44M4 46L19 62L29 80':'M-5 45L-24 64L-39 59M4 46L25 50L17 70';
        const shoe=(x,y,a)=>group('translate('+x+' '+y+') rotate('+a+')',
          p('M-4 -4L9 -1L13 4H-4Z',cream,ink,1.6),line('M-4 4H13','#ba382a',2));
        const runner=(x,y,k,color,expression)=>group('translate('+x+' '+y+') scale('+k+')',
            line(stride,ink,10),line(stride,skin,7),
            shoe(-39,later?44:59,later?-45:-25),shoe(later?29:17,later?80:70,later?-7:23),
            p('M-12 36H8L15 47L4 54L-2 48L-11 56L-21 49Z','#24496b',ink,1.5),
            p('M-13 39Q-13 21 0 12Q9 7 15 19L8 40Z',color,ink,1.7),
            line('M-10 31L8 34',cream,2.5),
            ...sleeve('M1 19L-19 22L-27 32M11 20L22 32L33 19',color),
            hand(-28,34),hand(34,18),
            group('translate(10 0) scale(.71)',this.longReadingFace(art,expression,8,0,false,teen)),
            line('M-45 13H-28M-52 21H-36M-44 33H-36',cream,2.5));
        return [...outdoors,r(0,13,164,42,'#fff4dd','#ca9869',2),
          ...Array.from({length:12},(_,i)=>r(6+i%6*27,i<6?20:37,19,11,'#85bfd5','#437490',1)),
          r(0,52,164,10,'#61a66a'),r(0,62,164,50,'#df9163'),line('M0 70H164M0 88H164M0 108H164',cream,2),
          ...(later?[line('M75 62L112 112','white',6)]:[]),
          ...([2,5].includes(grade)?[runner(later?71:31,later?22:38,later ? .78 : .59,'#2478bc','neutral')]:
            [friend(29,37,.93),paper(32,80,-7),hand(17,85)]),
          runner(later?113:110,later?19:25,1,shirt,mood)];
      }
      case 'music':{
        if(grade===2&&later&&number===2)return [...windowLight,r(7,7,150,77,'#a9cce4',wood,4),
          ...Array.from({length:14},(_,i)=>line('M'+(74+i%7*12)+' '+(17+Math.floor(i/7)*29+i%3*6)+'l-6 16','#267ab3',3)),
          line('M83 8V82',wood,4),actor(41,42,-8,-1)];
        const staff=group('translate(116 38)',
          p('M-30 -18L0 -13L31 -18V13L0 18L-30 13Z',cream,ink,2),
          line('M0 -13V18M-25 -8H-5M-25 -3H-5M-25 2H-5M6 -8H25M6 -3H25M6 2H25','#797e89',1.1),
          note(-17,4),note(14,2));
        return [...windowLight,r(74,10,91,86,'#65454b',ink,2,5),r(82,16,76,47,'#432f36'),staff,
          ...(later?[friend(120,36,-.9,grade===2),...(grade===2&&number===3&&worked?
            [...sleeve('M137 60L150 26L119 11','#e18a37'),hand(119,11)]:[])]:[]),
          r(14,71,40,41,'#935137'),actor(40,34,later?0:9,later?0:2),r(57,78,111,38,'#5e3a36',ink,2),
          r(55,66,113,23,'#fffcef',ink,2,1),
          ...Array.from({length:11},(_,i)=>line('M'+(60+i*10)+' 67v21',ink,1)),
          ...[1,2,4,5,6,8,9].map(i=>r(57+i*10,66,6,14,ink,'none',0,1)),
          ...sleeve(later?'M55 65L77 63L111 71M28 67L45 93L86 79':'M55 65L71 63L94 70M28 67L42 88L69 80'),
          hand(later?112:95,71),hand(later?86:69,80),
          note(later?67:15,later?20:24),...(later?[note(13,34)]:[])];
      }
      case 'gallery':{
        const exhibit=grade===1?[r(7,8,56,45,'#f8d191'),p('M7 8H63V32Q50 24 37 31T7 31Z','#4087cf','white',1.3),
          r(19,36,6,11,'#d32725',ink,.7),r(27,36,6,11,'#d32725',ink,.7),
          ...(later&&worked?[o(39,40,2,1.6,wood),o(47,44,2,1.6,wood),o(55,41,2,1.6,wood)]:[])]:
          grade===8?[r(7,8,56,45,'#3372aa'),line('M9 18q14 7 26 0t26 0M9 31q14 7 26 0t26 0M9 44q14 7 26 0t26 0','white',2.5)]:
          grade===9?(later?[line('M20 49V14H46V49M20 32H46',wood,5)]:
            [p('M13 23Q35 17 57 23Q54 46 35 46Q16 46 13 23Z','white',ink,1.5),line('M39 21L30 32L40 45M30 32L20 36','#da9625',2)]):
          [r(7,8,56,45,'#859fab'),grade===11&&!later?r(7,23,56,11,cream):
            line('M9 29H61M17 29V47M29 29V47M41 29V47M53 29V47',grade===5?'white':wood,3),
            ...(grade===5?[line('M42 19V26',ink,2),p('M36 20Q42 10 48 20Z','#cf3432')]:[])];
        const picture=group(later?'translate(78 8) scale(1.17)':'translate(84 12) scale(.94)',
          r(0,0,70,61,'#c88641','#754528',2),r(4,4,62,53,cream),...exhibit,r(47,66,21,8,'#fff',wood,.7),line('M50 69H63M50 72H58','#8c6758',1));
        return [...windowLight,p('M106 0H127L161 87H62Z','#fffefaad'),picture,
          actor(later?49:40,36,later?-6:0,-1),
          ...sleeve(later?'M33 66L28 94L58 86M65 65L71 83L61 59':'M24 67L19 88L27 103M56 66L65 83L60 102'),
          hand(later?59:27,later?87:103),hand(later?61:60,later?59:102)];
      }
      case 'route':{
        if(grade===2)return [...outdoors,...this.longReadingPark(art,number,later,mood,worked)];
        const sign=(x,y,right)=>group('translate('+x+' '+y+') scale('+(right?1:-1)+' 1)',
          p('M-23 -9H20L30 0L20 9H-23Z',right?'#216a76':'#b55637',ink,1.7),
          line('M-13 0H16M10 -5L16 0L10 5','white',2.5));
        return [...outdoors,p('M8 61H28L89 79L146 61H160L102 89L127 112H53L76 89Z','#f7d296'),
          r(108,21,8,67,wood,'#794027',1.5),sign(104,27,false),sign(119,48,true),
          actor(42,37,later?-8:-2,-1),...sleeve('M25 67L18 90L35 92M58 67L74 83L66 92'),
          p('M26 79L43 75L58 80L75 75V99L57 104L43 99L26 104Z',cream,ink,1.6),
          line('M43 76V98M58 81V103','#caac7d',1.5),line('M31 87L50 92L62 85L69 89','#449eb4',2.5),
          hand(27,91),hand(74,90)];
      }
    }
  }
  // At the fork the left path follows the river. Time and terrain are
  // precisely what the first question asks the reader to pair up.
  longReadingPark(art,number,later,mood,worked){
    const {h,path:p,dot:c,oval:o,rect:r,text}=art;
    const ink='#263e57',skin='#ffdbb4',green='#136b5c',rust='#ad4728',cream='#fff9df';
    const group=(id,transform,...parts)=>h('g',{'data-picture':id,transform},...parts);
    const line=(d,color=ink,w=2)=>p(d,'none',color,w);
    const cherry=(x,y,k)=>group('cherry-tree','translate('+x+' '+y+') scale('+k+')',
      o(0,2,13,3,'#50784459'),line('M0 0V-28M0 -12L-13 -25M0 -18L12 -29','#905432',5),
      p('M-17 -20C-32 -23 -23 -41 -14 -39C-14 -55 9 -54 12 -41C28 -43 30 -19 16 -20Q9 -12 0 -19Q-8 -11 -17 -20Z','#ffb9ce','#cb6286',1.8),
      ...[[-16,-30],[-6,-41],[0,-28],[8,-34],[15,-25]].map(([x,y])=>c(x,y,3,'#fff0ef')));
    const pram=(x,y,k)=>group('stroller','translate('+x+' '+y+') scale('+k+')',
      o(51,95,49,5,'#76543738'),line('M17 59L6 90M24 59L34 90',ink,9),line('M5 92H13M33 92H41','#713b31',6),
      p('M8 30Q18 24 29 33L34 63H6Z','#5468ac',ink,2),
      line('M14 36L25 49L42 45','#5468ac',10),line('M39 43H48L80 89M54 89L80 65',ink,4),
      c(42,44,4.5,skin,ink,1.4),
      group('adult','translate(19 18) scale(.69)',this.longReadingFace(art,'neutral',4,1,true,true)),
      p('M49 61Q42 30 76 34L65 62Z','#e05565',ink,2),line('M56 55Q52 37 76 34','#fda5a3',2),
      group('baby','translate(69 51)',c(0,0,10,skin,ink,1.8),c(1,0,1.3,ink),c(7,0,1.3,ink),
        line('M-5 -7Q-1 -13 2 -8Q3 -5 -1 -7',ink,1.5)),
      p('M49 59H94Q92 79 67 77Q51 76 49 59Z','#f06b65',ink,2),
      line('M55 65H88',cream,2),
      ...[54,85].flatMap(t=>[c(t,88,7.5,ink),c(t,88,3.5,cream)]));
    const child=(x,y,k,talk)=>group('child','translate('+x+' '+y+') scale('+k+' '+Math.abs(k)+')',
      p('M-17 60L-15 23Q0 13 14 23L17 60Z','#168981',ink,2),line('M-8 21L0 28L8 21',cream),
      this.longReadingFace(art,mood,talk?0:-9,talk?0:-1,talk,false));
    const fork=[p('M0 41Q12 52 13 60Q35 69 49 112H0Z','#58b6e0','#e1ffff',2),
      line('M6 71L14 74M19 90L27 95','#e4fbff',2),
      p('M17 45L28 45Q42 61 83 77Q124 63 145 46H156Q144 66 102 89L111 112H56L68 89Q33 72 17 45Z','#f6d69c'),
      cherry(123,50,.61),cherry(145,64,.87),cherry(159,85,1.04)];
    const oldSign=group('park-sign','translate(77 5)',
      r(-4,6,8,75,'#a76b43','#724829',1.5),
      p('M-56 14L-42 2H5V26H-42Z',green,ink,1.3),text(-19,20,'公園','white',16),
      p('M-6 29H41L55 41L41 53H-6Z',rust,ink,1.3),text(16,47,'公園','white',16));
    if(!later){
      if(number===2)return [...fork,pram(5,21,.9),child(132,68,-.93,true)];
      return [...fork,oldSign,...(number===3?[pram(3,47,.64)]:[])];
    }
    if(number===2||number===3&&!worked){
      const steps=group('stone-steps','translate(0 0)',
        ...Array.from({length:4},(_,j)=>{
          const x=113-j*6,y=49+j*11;
          return group('step','translate('+x+' '+y+')',
            p('M0 5L6 0H52V5Z','#f6f1e6',ink,1.3),r(0,5,60,7,'#a4b2bc',ink,1.3,0));
        }));
      return [r(0,78,164,34,'#f7d69f'),o(120,41,43,13,'#52b6d9','#e5fbff',2),
        line('M95 42H112M128 36H147','#e4fbff',2.3),cherry(78,50,.9),
        steps,pram(2,9,1),...(worked?[child(150,82,-.67,false)]:[])];
    }
    return [r(76,9,11,98,'#b37846','#6e422b',2),
      p('M4 25L22 5H83V46H22Z',green,ink,1.5),p('M81 50H141L160 70L141 90H81Z',rust,ink,1.5),
      ...(worked?[text(49,26,'八分','white',19),line('M29 37H69','white',4),text(113,69,'五分','white',19),
        line('M95 84H108V79H120V74H134','white',3.3)]:
        [text(46,34,'？','white',25),text(117,79,'？','white',25)]),
      cherry(141,38,.67),child(38,78,.96,false)];
  }
  longReadingFace(art,mood,tilt,gaze,talk,teen){
    const {h,path:p,dot:c,oval:o}=art;
    const dark='#3c2d34',skin='#ffdbb4',stroke=(d,w=1.9)=>p(d,'none',dark,w);
    const joy=mood==='happy',relaxed=mood==='relief',surprised=mood==='surprise';
    const worried=mood==='worry',thinking=mood==='think',smiling=mood==='smile';
    const face=[o(-18,1,5.4,6,skin,dark,1.5),o(0,0,20,21,skin,dark,1.8),
      p('M-19 4Q-29 -14 -13 -22Q-5 -27 7 -23Q15 -23 24 -10L17 -11L19 -5Q10 -7 6 -14Q1 -6 -6 -6L-5 -11L-12 -4L-15 5Z',
        '#493639',dark,1.6),p('M-16 -11Q-13 -17 -5 -18','none','#947067',2.7),
      o(-9,9,4,2.2,'#f99a7b'),o(15,8,3.2,2,'#f99a7b')];
    for(const x of [-4,12]){
      const browY=surprised?-7:thinking&&x===12?-6:-4;
      const slope=worried?(x===12?3:-3):thinking?(x===12?1:-2):0;
      face.push(stroke('M'+(x-3)+' '+browY+'q3 -2 6 '+slope,1.6));
      if(joy||relaxed){
        face.push(stroke('M'+(x-3.5)+' 3q3.5 '+(joy?-6:4)+' 7 0',2.1));
      }else{
        if(surprised)face.push(o(x,2,4,5,'#fff',dark,1));
        const y=thinking?0:2+gaze*.6;
        face.push(o(x+1,y,surprised?1.8:2.2,3.2,dark),c(x+1.5,y-1,.75,'#fff'));
      }
    }
    if(joy)face.push(p('M-2 10Q5 12 11 9Q7 22 -2 10Z','#c54c45',dark,1.6));
    else if(surprised)face.push(o(5,12,3,4,'#b44742',dark,1.4));
    else if(worried)face.push(stroke('M0 14Q5 8 10 14'));
    else if(relaxed||smiling)face.push(stroke('M0 10Q5 '+(relaxed?15:18)+' 11 10',2.2));
    else if(talk&&!thinking)face.push(o(5,11,3,2.2,'#b44742',dark,1.4));
    else face.push(stroke(thinking?'M2 13L8 12':'M1 11Q5 12 9 11'));
    return h('g',{transform:'rotate('+tilt+') scale('+(teen ? .89 : 1)+')'},...face);
  }
""";
}
