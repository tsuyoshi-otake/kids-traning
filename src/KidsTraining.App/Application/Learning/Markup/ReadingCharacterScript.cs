namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ReadingCharacterScript = """
  readingCharacters(art){
    const {path,dot,oval,rect,text,stamp,add,ink,cream,gold,red}=art;
    const cast={
      child:['#2084b0','#43363a'],friend:['#ed7759','#68402f'],peer:['#2c9c84','#48312e'],
      fourth:['#9064ac','#733d2b'],little:['#efaa33','#57342c'],older:['#565eac','#43342f'],
      adult:['#378974','#4b3226'],elder:['#627895','#e8e6da'],traveler:['#985c3b','#362c28']
    };
    const poses={
      stand:'',walk:'歩く',run:'走る',smile:'にっこり',worry:'こまった顔',sad:'しかめた顔',down:'下をむく',
      happy:'えがお',blink:'目をとじる',wave:'手をふる',talk:'話す',point:'指さす',paper:'紙を持つ',
      shake:'紙を持つ手がふるえる',nod:'うなずく',book:'本を読む',cry:'目をぬぐう',box:'箱を持つ',
      eat:'食べる',drink:'水をのむ',brush:'はをみがく',wash:'かおをあらう',thirst:'のどがかわく',
      jump:'なわとび',relief:'ほっとした顔',seated:'いすにすわる',floor:'ゆかにすわる',
      angry:'おこった顔',gloves:'てぶくろ',redHat:'赤いぼうし',
      whiteHat:'白いぼうし',holdHat:'ぼうしをおさえる',hatQuiz:'ぼうしは何色かな',shade:'目の上に手をかざす',
      sick:'かぜをひく',sleep:'ねる',sing:'うたう',dance:'おどる',call:'電話を持つ',throw:'ボールを投げる',
      offer:'手をのばして話す',carry:'手を前に出す',lunch:'おべんとうのはこを持つ',
      listen:'目をとじて聞く',holdShell:'貝を耳にあててあげる',teach:'手をそえて教える',
      caught:'なわが足にひっかかる',ready:'なわを持つ',applaud:'手をたたく',resolve:'顔を上げる'
    };
    art.isPerson=id=>Object.hasOwn(cast,id.split('.')[0]);
    const person=(id,pose)=>{
      const [shirt,hair]=cast[id],skin='#ffdbb1',line='#513633',small=id==='little',bob=id==='friend'||id==='fourth';
      const run=pose==='run',walk=pose==='walk',sit=pose==='seated'||pose==='relief',jump=pose==='jump',left=run?20:walk?29:38;
      const rope=jump||pose==='ready'||pose==='caught',caught=pose==='caught';
      const figure=[oval(50,96,jump?22:32,4,'#314c6133')];
      if(jump)figure.push(path('M18 21Q7 31 8 44M83 22Q95 32 94 44M33 87l-5 5M66 87l5 5','none','#197497',3));
      if(pose==='floor'){
        figure.push(path('M43 74L20 85 57 90M57 74L80 85 44 90','none','#334c6d',11));
      }else if(jump){
        figure.push(path('M40 63L36 71 47 79M60 63L66 70 56 78','none','#334c6d',10),
          path('M41 80h7M57 80h7','none',line,7));
      }else if(!sit){
        const legs=run?'M42 68L31 85 18 76M56 68L73 75 70 92':walk?'M43 71L29 92M57 71L72 92':'M41 71V91M59 71V91';
        figure.push(path(legs,'none','#334c6d',11),
          path('M'+left+' '+(run?76:91)+'h7M'+(run?70:walk?72:59)+' 91h7','none',line,8));
      }else figure.push(path('M34 70H68L77 90','none','#344b6d',11),path('M29 74V93M55 73V93','none','#a36741',5));
      figure.push(path('M31 53Q50 42 69 53L70 75Q50 80 30 75Z',shirt,ink,2),
        path('M37 52Q50 62 63 52','none',cream,3));
      const raised=['happy','dance'].includes(pose);
      const held={paper:'paper',shake:'paper',book:'openBook',box:'box',lunch:'lunchBox'}[pose];
      const gesture={shade:[57,25],holdHat:[71,12],cry:[65,39],call:[79,39],thirst:[56,55],drink:[65,58],brush:[72,48]}[pose];
      const handA=rope?[14,60]:raised?[13,39]:run?[14,56]:pose==='point'?[14,70]:[21,72];
      const handB=rope?[86,60]:raised||['wave','throw'].includes(pose)?[88,33]:
        pose==='teach'?[94,68]:pose==='offer'?[91,42]:pose==='carry'?[92,48]:pose==='point'?[86,52]:run?[89,48]:[80,72];
      for(const [i,[x,y]] of [handA,handB].entries()){
        if(held||pose==='applaud'||((gesture||pose==='holdShell')&&i===1))continue;
        const start=i?66:34;
        figure.push(path('M'+start+' 57L'+x+' '+y,'none',shirt,11),dot(x,y,6,pose==='gloves'?red:skin,line,1.5));
        if(rope)figure.push(path(i?'M94 63L90 62M82 58L78 57':'M6 63L10 62M18 58L22 57','none','#135366',6));
      }
      if(rope){
        const loop=jump?'M6 63C4 102 96 102 94 63':caught?'M6 63Q12 96 36 88L67 82Q85 84 94 63':'M6 63Q5 97 38 96T94 63';
        figure.push(path(loop,'none','#fffcef',6),path(loop,'none','#bb4028',3.6));
        if(caught)figure.push(path('M18 84l-8 -4m11 12l-8 2M77 76l4 -8','none','#b43526',3));
      }
      if(pose==='point')figure.push(path('M86 50H97','none',line,6),path('M85 50H97','none',skin,4));
      const face=[];
      if(bob)face.push(rect(19,4,61,50,hair,line,1.8,17),dot(13,35,11,hair),dot(87,35,11,hair),dot(21,31,4,gold),dot(79,31,4,gold));
      face.push(dot(22,33,6,skin,line,1.8),dot(78,33,6,skin,line,1.8),
        oval(50,30,28,24,skin,line,2),
        path('M21 31Q15 6 40 3Q61 -4 77 13L86 14L78 19L79 32L69 23L65 15L57 23L56 16Q45 27 33 20Z',hair,line,2),
        path('M31 13Q37 8 44 9','none','#ffffff5c',3));
      if(id==='elder')face.push(path('M30 45Q50 53 70 45Q61 64 50 63Q37 60 30 45',hair,line,1.8));
      const cheerful=['smile','happy','relief','wave','dance','nod','applaud'].includes(pose);
      const shut=['blink','cry','wash','sleep','down','sick','listen'].includes(pose);
      const worried=['worry','shake','sad','down','sick','caught'].includes(pose);
      const look=pose==='holdShell'||pose==='teach'||pose==='point'?3:0;
      for(const x of [39,62]){
        face.push(oval(x,40,5.4,2.7,'#f9947d'));
        if(shut||cheerful)face.push(path('M'+(x-4)+' 33q4 '+(cheerful?-6:5)+' 8 0','none',line,2.7));
        else face.push(oval(x+look,caught?36:32,2.9,3.9,line),dot(x+look+.5,caught?35:31,1,'white'));
        if(worried||['angry','resolve'].includes(pose)){
          const dy=(x===39?1:-1)*(worried?-4:3);
          face.push(path('M'+(x-5)+' '+(26-dy/2)+'l10 '+dy,'none',line,2.3));
        }
      }
      if(['happy','applaud'].includes(pose))face.push(path('M42 41H59Q51 59 42 41Z','#b53b42',line,1.8));
      else if(['eat','talk','offer','sing','teach','cry','thirst'].includes(pose))face.push(oval(51,43,5,4,'#ad4044',line,1.4));
      else face.push(path('M45 43q6 '+(cheerful||['listen','holdShell','resolve'].includes(pose)?7:worried||pose==='angry'?-5:1)+' 12 0','none',line,2));
      if(pose==='cry')face.push(path('M38 36l-2 7m27 -7l1 6','none','#48b8ea',3));
      if(['redHat','whiteHat','hatQuiz','holdHat'].includes(pose)){
        const color=pose==='whiteHat'?'#fff':pose==='hatQuiz'?'#d7e0eb':red;
        face.push(path('M18 20C17 -5 72 -12 81 16L93 19Q73 24 18 20Z',color,line,2));
        if(pose==='hatQuiz')face.push(text(50,18,'？',ink,18));
      }
      if(id==='traveler')face.push(path('M7 22L50 0 93 22Z',gold,line,2.4));
      const tilt=pose==='down'||pose==='nod'||caught?'translate(0 6) rotate(10 50 30)':
        pose==='listen'?'rotate(-9 50 32)':pose==='teach'?'rotate(9 50 32)':'translate(0 1)';
      figure.push(art.h('g',{transform:tilt},...face));
      if(pose==='holdShell')figure.push(path('M67 57L86 67 98 50','none',line,13),
        path('M67 57L86 67 98 50','none',shirt,10),dot(99,49,7,skin,line,1.6));
      if(pose==='applaud')figure.push(path('M33 57L26 69 44 64M67 57L74 69 56 64','none',shirt,10),
        oval(44,62,6,10,skin,line,1.7),oval(56,62,6,10,skin,line,1.7),
        path('M15 48l7 4M17 63H9M85 48l-7 4M83 63H91','none','#b84b1f',3.6));
      if(pose==='happy'||pose==='resolve')figure.push(path('M11 10l6 7M5 24l8 2M89 10l-6 7M95 24l-8 2','none','#bc4e19',3));
      if(pose==='nod')figure.push(path('M89 12v14m-6 -6l6 7 6 -7','none',red,3));
      if(pose==='sing')figure.push(text(89,30,'♪',ink,26));
      if(pose==='sleep')figure.push(rect(8,54,84,44,'#93d4e9',ink,2,10),path('M12 67H88','none',cream,7),text(91,24,'z',ink,19));
      if(held)figure.push(path('M32 56L24 68H76L68 56','none',shirt,11),
        stamp(held,50,68,pose==='box'?59:47),dot(29,68,5,skin,line,1.5),dot(71,68,5,skin,line,1.5));
      if(pose==='shake')figure.push(path('M13 60l-4 6 5 6M88 60l4 6-5 6','none',ink,3));
      if(gesture){
        const [x,y]=gesture;
        figure.push(path('M67 57L86 56L'+x+' '+y,'none',shirt,10),dot(x,y,6,skin,line,1.5));
        if(pose==='call')figure.push(rect(71,23,11,31,ink,ink,1.5,4));
        if(pose==='shade')figure.push(path('M47 26H66','none',skin,7));
      }
      if(pose==='wash')figure.push(stamp('drop',25,45,28),stamp('drop',77,41,21));
      if(pose==='drink')figure.push(stamp('cup',59,53,38,false,-32));
      if(pose==='brush')figure.push(stamp('brush',69,47,47,false,-39));
      if(pose==='sick')figure.push(stamp('thermometer',72,54,50));
      if(small)return [art.h('g',{transform:'translate(9 17) scale(.82)'},...figure)];
      return figure;
    };
    for(const id of Object.keys(cast))for(const [pose,title] of Object.entries(poses)){
      const key=pose==='stand'?id:id+'.'+pose;
      add(key,title,()=>person(id,pose));
    }
    add('sleepingBaby','ねむるあかちゃん',()=>[
      rect(13,10,74,51,cream,ink,2,17),dot(50,38,26,'#ffdbb1',ink,2),
      path('M45 19q10 9 13-1q0-11-10-8M36 39q5 5 10 0M55 39q5 5 10 0','none',ink,3),
      oval(50,51,3,2,'#b96061'),rect(13,60,74,35,'#a7deca',ink,2,9),
      path('M18 70H82','none',cream,6),text(87,24,'z',ink,20)]);
  }
""";
}
