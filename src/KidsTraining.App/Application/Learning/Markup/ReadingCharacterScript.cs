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
      offer:'手をのばして話す',carry:'手を前に出す',lunch:'おべんとうのはこを持つ'
    };
    art.isPerson=id=>Object.hasOwn(cast,id.split('.')[0]);
    const person=(id,pose)=>{
      const [shirt,hair]=cast[id],skin='#ffdbb1',line='#513633',small=id==='little',bob=id==='friend'||id==='fourth';
      const run=pose==='run',walk=pose==='walk',sit=pose==='seated'||pose==='relief',jump=pose==='jump',left=run?20:walk?29:38;
      const figure=[oval(50,95,32,4,'#314c6126')];
      if(jump)figure.push(oval(50,49,43,46,'none','#b0412f',3));
      if(pose==='floor'){
        figure.push(path('M43 74L20 85 57 90M57 74L80 85 44 90','none','#334c6d',11));
      }else if(!sit){
        const legs=run?'M42 68L31 85 18 76M56 68L73 75 70 92':walk?'M43 71L29 92M57 71L72 92':'M41 71V91M59 71V91';
        figure.push(path(legs,'none','#334c6d',11),
          path('M'+left+' '+(run?76:91)+'h7M'+(run?70:walk?72:59)+' 91h7','none',line,8));
      }else figure.push(path('M34 70H68L77 90','none','#344b6d',11),path('M29 74V93M55 73V93','none','#a36741',5));
      figure.push(path('M31 53Q50 42 69 53L70 75Q50 80 30 75Z',shirt,ink,2),
        path('M37 52Q50 62 63 52','none',cream,3));
      const raised=['happy','dance','jump'].includes(pose);
      const held={paper:'paper',shake:'paper',book:'openBook',box:'box',lunch:'lunchBox'}[pose];
      const gesture={shade:[57,25],holdHat:[71,12],cry:[65,39],call:[79,39],thirst:[56,55],drink:[65,58],brush:[72,48]}[pose];
      const handA=raised?[13,39]:run?[14,56]:pose==='point'?[14,70]:[21,72];
      const handB=raised||['wave','throw'].includes(pose)?[88,33]:
        pose==='offer'?[91,42]:pose==='carry'?[92,48]:pose==='point'?[94,52]:run?[89,48]:[80,72];
      for(const [i,[x,y]] of [handA,handB].entries()){
        if(held||(gesture&&i===1))continue;
        const start=i?66:34;
        figure.push(path('M'+start+' 57L'+x+' '+y,'none',shirt,11),dot(x,y,6,pose==='gloves'?red:skin,line,1.5));
      }
      const face=[];
      if(bob)face.push(rect(19,4,61,50,hair,line,1.8,17),dot(13,35,11,hair),dot(87,35,11,hair),dot(21,31,4,gold),dot(79,31,4,gold));
      face.push(dot(22,33,6,skin,line,1.8),dot(78,33,6,skin,line,1.8),
        oval(50,30,28,24,skin,line,2),
        path('M21 31Q15 6 40 3Q61 -4 77 13L86 14L78 19L79 32L69 23L65 15L57 23L56 16Q45 27 33 20Z',hair,line,2),
        path('M31 13Q37 8 44 9','none','#ffffff5c',3));
      if(id==='elder')face.push(path('M30 45Q50 53 70 45Q61 64 50 63Q37 60 30 45',hair,line,1.8));
      const cheerful=['smile','happy','relief','wave','dance','nod'].includes(pose);
      const shut=['blink','cry','wash','sleep','down','sick'].includes(pose);
      for(const x of [39,62]){
        face.push(oval(x,40,5.4,2.7,'#f9947d'));
        if(shut||cheerful)face.push(path('M'+(x-4)+' 33q4 '+(cheerful?-6:5)+' 8 0','none',line,2.7));
        else face.push(oval(x,32,2.6,3.5,line),dot(x+.5,31,.85,'white'));
        if(['worry','shake','angry','sad'].includes(pose)){
          const dy=(x===39?1:-1)*(pose==='angry'?3:-3);
          face.push(path('M'+(x-5)+' '+(26-dy/2)+'l10 '+dy,'none',line,2.3));
        }
      }
      if(['eat','talk','offer','sing','happy','cry','thirst'].includes(pose))face.push(oval(51,43,5,4,'#ad4044',line,1.4));
      else face.push(path('M45 43q6 '+(cheerful?7:['worry','shake','angry','sad','down','sick'].includes(pose)?-5:1)+' 12 0','none',line,2));
      if(pose==='cry')face.push(path('M38 36l-2 7m27 -7l1 6','none','#48b8ea',3));
      if(['redHat','whiteHat','hatQuiz','holdHat'].includes(pose)){
        const color=pose==='whiteHat'?'#fff':pose==='hatQuiz'?'#d7e0eb':red;
        face.push(path('M18 20C17 -5 72 -12 81 16L93 19Q73 24 18 20Z',color,line,2));
        if(pose==='hatQuiz')face.push(text(50,18,'？',ink,18));
      }
      if(id==='traveler')face.push(path('M7 22L50 0 93 22Z',gold,line,2.4));
      figure.push(art.h('g',{transform:pose==='down'||pose==='nod'?'translate(0 6) rotate(10 50 30)':'translate(0 1)'},...face));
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
