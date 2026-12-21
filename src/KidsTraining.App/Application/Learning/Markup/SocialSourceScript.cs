namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string SocialSourceScript = """
  socialSourceDiagram(q,worked){
    const p=q.prompt;
    if(q.skill==='photo-evidence')return this.socialPhotoDrawing(p,worked,worked);
    if(q.skill==='island-areas')return this.socialIslandMap(p,worked);
    if(q.skill==='prefecture-map'&&p.includes('北海道のすぐ南'))return this.socialStraitMap(worked);
    const city=q.skill==='prefecture-map'&&worked,plain=q.skill==='classify-landforms'&&p.includes('低くて平ら');
    const compass=q.skill==='map-directions'&&(p.includes('上は南')||p.includes('方位を確かめる印'));
    const key=q.skill==='map-symbols'&&p.includes('色や記号の意味');
    if(!city&&!plain&&!(worked&&(compass||key)))return null;
    const {draw,put,line,label,box,ink,blue,teal,orange}=this.diagramCanvas(q.skill);
    if(plain){
      box(4,4,352,130,'#e0f4ff',blue,8);
      put('path',{d:'M5 83L48 15L69 42L94 27L142 85H355V131H5Z',fill:'#91bd8d'});
      put('path',{d:'M5 84Q70 62 124 72Q220 79 355 67V130H5Z',fill:'#cee6a1'});
      put('path',{d:'M87 70Q93 83 137 91T183 131H249Q234 98 167 87T90 70Z',fill:'#58bde9'});
      label(266,43,worked?'平野':'？',ink,21);
      line(266,52,266,90,orange,3);
      line(266,90,258,82,orange,3);line(266,90,274,82,orange,3);
      label(85,121,'川',blue,17);
      line(106,116,175,116,blue);
      return draw(139,'山のふもとから流れる川の左右に、低くて平らな土地が広がる。'+(worked?'この土地が平野。':''));
    }
    if(compass){
      const flipped=p.includes('上は南');
      box(88,5,184,148,'#eff8ec',teal,9);
      line(91,44,269,44,'#d4c2a3',9);line(218,8,218,150,'#d4c2a3',9);
      put('path',{d:'M180 32L156 96L180 83L204 96Z',fill:ink,transform:flipped?'rotate(180 180 79)':'rotate(0)'});
      label(180,27,flipped?'南':'北',blue,18);label(180,148,flipped?'北':'南',blue,18);
      label(117,86,flipped?'東':'西',ink,18);label(243,86,flipped?'西':'東',ink,18);
      return draw(159,flipped?'南が上の地図では、方位記号の北の先は下向き。':'方位記号の先が北を指す例。');
    }
    if(key){
      box(12,7,159,112,'#f7efda',ink,8);
      line(15,62,168,62,'#cdb99b',11);
      for(const x of [40,77,140])put('circle',{cx:x,cy:39,r:7,fill:blue});
      box(30,78,66,26,'#a8e1ac',teal,2);
      box(191,7,156,112,'white',orange,8);label(269,34,'凡例',orange);
      put('circle',{cx:222,cy:59,r:7,fill:blue});label(282,65,'店',ink,18);
      box(208,84,28,15,'#a8e1ac',teal,2);label(282,98,'公園',ink,18);
      return draw(126,'地図のしるしと意味を組にした凡例の例。青い丸は店、緑の場所は公園。');
    }
    // Example towns only. Do not display this when the learner must first choose a source.
    const track=p.includes('鉄道'),stats=p.startsWith('都道府県の様子');
    if(!track&&!stats&&!p.includes('海に面した市'))return null;
    box(8,5,344,112,'#bee5fb',blue,8);
    put('path',{d:'M10 7H221L243 27L218 71L232 115H10Z',fill:'#f4eac8'});
    put('path',{d:'M118 7V115M118 59H224',stroke:ink,strokeDasharray:'5 4',strokeWidth:2.5,fill:'none'});
    if(track){
      line(23,86,198,39,ink,7);put('path',{d:'M23 86L198 39',stroke:'white',strokeWidth:4,strokeDasharray:'9 7'});
    }
    label(62,42,'A市',ink,17);label(169,29,'B市',ink,17);label(169,86,'C市',ink,17);
    if(stats)for(const [x,y,n] of [[62,71,2],[169,50,3],[169,108,1]])label(x,y,n+'万人',teal,16);
    label(290,69,'海',blue);
    label(180,143,stats?'例　地図に人口を重ねる':track?'例　線路は A市から B市へ':'例　海に面するのは B市と C市',teal,17);
    return draw(153,'例の地図。'+(stats?'A市は2万人、B市は3万人、C市は1万人。':track?'線路がA市とB市の境を通る。':'B市、C市は海に接し、A市は内陸。'));
  }

  socialStraitMap(worked){
    // North-up detail, with the strait widened for the callouts and coastlines simplified.
    const {put,draw,line,label,box,teal,blue,orange,ink}=this.diagramCanvas('prefecture-map');
    box(4,4,352,171,'#d6f0ff',blue,10);
    const land=(d,fill,stroke=teal)=>put('path',{d,fill,stroke,strokeWidth:2});
    land('M108 6H326L295 20L267 31L238 58L204 38L180 32Q155 36 169 49L195 63L160 71L145 66L128 84L109 73L112 49L102 32L119 22Z','#a9d7a0');
    land('M117 173L112 148L124 130L132 104L148 101L153 128L166 134L182 126L191 130L192 113L174 116L169 99L193 88L202 94L205 124L224 145L242 173Z','#cde6aa');
    land('M112 148L124 130L132 104L148 101L153 128L166 134L182 126L191 130L192 113L174 116L169 99L193 88L202 94L205 124L224 145L204 151L179 144L159 150L134 144Z',
      worked?'#ffc474':'#cde6aa',worked?orange:teal);
    line(39,32,39,61,ink,3);land('M39 31L32 45L39 41L46 45Z',ink,ink);
    label(39,25,'北',ink,16);label(39,81,'南',ink,16);
    label(190,26,'北海道',ink,18);
    label(60,119,'本州',ink,18);line(81,124,131,159,ink);
    line(175,138,247,138,worked?orange:ink);
    label(293,145,worked?'青森県':'？',worked?orange:ink,20);
    if(worked){line(161,84,247,84,blue);label(293,89,'津軽海峡',blue,17);}
    return draw(181,'北が上の略図。北海道南部から海をはさんで下に本州がある。'+(worked?'津軽海峡の南、本州の北の端が青森県。':'本州の北の端の県に、はてな印。'));
  }

  socialIslandMap(p,worked){
    const {put,draw,label,line,box,blue,teal,ink,orange}=this.diagramCanvas('island-areas');
    const numbered=p.includes('23万');
    if(!numbered&&!p.includes('面積が最も広い'))return null;
    box(5,3,350,188,'#e3f6ff',blue,9);
    // The four main islands only, in the same north-up frame. No regional borders.
    const islands=[
      ['北海道','M236 10L251 27L268 36L281 29L276 42L292 44L266 48L252 60L228 46L214 47L220 56L205 61L204 49L214 39L226 41L235 29Z',295,21,258,36,'8万'],
      ['本州','M206 66L211 70L220 64L225 78L231 89L221 97L220 110L227 119L218 124L218 134L210 138L212 128L203 126L193 138L190 132L172 138L166 133L160 141L155 154L143 150L139 139L121 136L104 142L88 147L92 135L111 126L125 125L135 121L143 125L151 122L160 114L163 104L171 104L165 115L181 113L192 99L199 94L203 81L199 79Z',276,105,209,96,'23万'],
      ['四国','M115 144L131 140L140 147L132 157L125 153L115 164L108 153Z',185,176,125,148,'2万'],
      ['九州','M81 147L91 153L100 151L98 166L89 172L87 183L79 177L74 182L71 171L77 160L65 164L60 154L71 155Z',40,132,80,160,'4万']
    ];
    for(const [name,d,x,y,u,v,n] of islands){
      const target=worked&&name===(numbered?'北海道':'本州');
      put('path',{d,fill:target?'#ffd37a':'#abd6a6',stroke:target?orange:teal,strokeWidth:1.8});
      if(worked||numbered){
        line(u,v,x+(x>u?-26:22),y+2,ink,1.5);
        label(x,y,name,target?orange:ink,16);
        if(numbered)label(x,y+15,n,target?orange:ink,14);
      }
    }
    label(81,29,numbered?'面積（km²）':'主な島の略図',blue,16);
    if(worked)label(81,53,numbered?'2番目は北海道':'最大は本州',orange,16);
    return draw(195,'日本の主な島を表す略図。'+(numbered?'本州23万、北海道8万、九州4万、四国2万平方キロメートル。':'')+
      (worked?(numbered?'2番目は北海道。':'最も広いのは本州。'):''));
  }

  socialSourceActivity(q,step){
    if(q.skill!=='photo-evidence'||(step!==0&&step!==1))return null;
    const visual=this.socialPhotoDrawing(q.prompt,false,step===1);
    if(!visual)return null;
    return {title:'資料を観察しよう',visual,
      guide:step?'かこみの中で、目で見てたしかめられることは何かな？':'絵を見て、気づいたことを言ってみよう。',
      actions:[{label:step?'しるしを消す':'注目する所を見る',step:1-step}]};
  }

  socialPhotoDrawing(prompt,worked,focus){
    const scene=prompt.includes('みこし')?'festival-bridges':prompt.includes('木の橋')?'crossing':
      prompt.includes('電車')?'streetcar':prompt.includes('家の戸')?'flood':prompt.includes('おどる')?'dance':null;
    if(!scene)return null;
    const {h,rect,path,dot,oval,text}=this.sceneShapes();
    const {draw,put,label,orange,ink}=this.diagramCanvas('photo-evidence');
    const pair=scene==='festival-bridges',wood='#975327',dark='#47342b',gold='#ffd66f';
    const person=(x,y,k,coat,dance=false)=>h('g',{transform:'translate('+x+' '+y+') scale('+k+')'},
      path('M-3 -10L-7 0H-11M3 -10L8 0H12','none',ink,4),
      path(dance?'M-5 -25L-16 -32L-18 -37M5 -25L14 -32L13 -39':'M-5 -23L-12 -17M5 -23L12 -17','none',coat,6),
      path('M-6 -28H6L9 -8H-9Z',coat,ink,1),
      path('M-4 -26L3 -18M5 -26L-3 -16','none','#fff5dd',2),rect(-8,-15,16,3,gold,'none',0,0),
      dot(0,-33,8,'#ffce9a',dark,1.2),path('M-8 -33Q-9 -44 1 -42Q10 -41 8 -32L3 -36L-7 -33Z',dark),
      dot(-3,-32,1,dark),dot(3,-32,1,dark),path('M-2 -29Q0 -27 2 -29','none',dark,1));
    const river=()=>h('g',{},rect(0,79,180,41,'#7cc6e5'),
      ...[0,1,2].map(i=>path('M'+(8+46*i)+' '+(110+i%2*5)+'q6 -4 13 0t13 0','none','#ecfbff',2)));
    const bridge=stone=>h('g',{'data-bridge':stone?'stone':'wood'},
      ...(stone?[
        path('M0 72H180V109H151Q149 86 90 86Q31 86 29 109H0Z','#bfc5ca','#566673',2),
        path('M0 79H180M22 72V79M58 72V79M92 72V79M124 72V79M156 72V79M15 109Q18 81 90 81Q162 81 165 109M47 85L52 91M90 81V86M133 85L128 91M0 93H22M158 93H180','none','#657787',1.6)
      ]:[
        ...[16,70,124,165].map(x=>h('g',{},rect(x,78,8,31,'#b26c38',dark,1.4),
          path('M'+x+' 93l-11 -13m19 13l7 -13','none',wood,3))),
        rect(0,72,180,9,'#d69756',dark,1.6),path('M1 76H179','none',wood,2),
        ...[22,64,112,151].map(x=>dot(x,76,1.6,dark))
      ]));
    const shrine=()=>h('g',{},
      rect(34,49,112,4,wood,dark,1),rect(77,30,26,19,'#bd3029',dark,1),
      path('M72 45H108M82 31V48M98 31V48','none',gold,3),
      path('M62 24Q75 28 90 12Q105 28 118 24L111 31H69Z',ink,wood,1),
      path('M62 24Q75 28 90 12Q105 28 118 24','none',gold,3),
      dot(90,12,4,gold,wood,1),dot(69,34,3,gold),dot(111,34,3,gold),
      ...[50,69,111,130].map((x,i)=>person(x,71,.8,i%2?'#366aad':'#267d86')));
    const building=(x,y,w)=>h('g',{},rect(x,y,w,63,'#fff0c8',wood,1.8),
      path('M'+(x-6)+' '+y+'l8 -14h'+(w-4)+'l8 14Z',ink,dark,1),
      rect(x+6,y+7,w-12,20,'#a8d8e3',wood,1.4),
      path('M'+(x+w/2)+' '+(y+7)+'v20','none',wood,1.5));
    const panel=(x,stone)=>{
      const art=[rect(0,0,180,120,'#d0ecff'),oval(144,17,21,5,'white'),oval(142,13,10,7,'white'),
        path('M0 46Q30 13 56 43Q78 30 119 46Q147 23 180 39V110H0Z','#91bf84')];
      let region;
      if(pair||scene==='crossing'){
        art.push(river(),bridge(stone),pair?shrine():person(98,70,1.12,'#b04830'));
        region=pair?[3,69,174,40]:[59,17,76,69];
      }else if(scene==='dance'){
        art.push(rect(0,83,180,37,'#f2d89c'),path('M0 3Q90 30 180 3','none',dark,1.7));
        for(const xx of [18,48,78,108,138,168]){
          const yy=12+13*Math.sin(xx*Math.PI/180);
          art.push(oval(xx,yy,6,8,'#e45d44',dark,1),rect(xx-4,yy+6,8,2,ink));
        }
        art.push(person(46,96,1.34,'#347997',true),person(92,101,.85,'#ba4b38',true),person(135,96,1.3,'#6261a5',true));
        region=[13,34,154,73];
      }else if(scene==='streetcar'){
        for(const xx of [0,61,122]){
          art.push(building(xx,25,58),rect(xx,55,58,14,'#af4934',dark,1));
          for(let n=0;n<5;n++)art.push(rect(xx+3+11*n,55,5,14,'#ffe5bb'));
        }
        art.push(rect(0,87,180,34,'#cec7b7'),path('M0 108H180M0 113H180M0 15H180','none',ink,2.4),
          path('M70 59L94 39L70 15H96','none',ink,2),dot(55,101,8,ink),dot(123,101,8,ink),
          rect(27,54,121,45,'#2d817a',ink,2,6),rect(28,62,119,25,'#ffe0a1'));
        for(let i=0;i<6;i++)art.push(rect(33+19*i,65,14,18,'#c4e8f5',ink,1.5));
        art.push(dot(140,93,3,gold),dot(35,93,3,gold),text(148,50,'店',dark,16));
        region=[19,49,138,63];
      }else{
        art.push(building(23,26,134),rect(69,45,42,66,wood,dark,2),rect(75,50,30,23,'#d9f0ee',dark,1),
          dot(101,76,2.6,gold),rect(0,78,180,42,'#489aca'),
          path('M0 78H180M12 95q7 -4 15 0t15 0M111 105q7 -4 15 0t15 0','none','#ddf5ff',2.2));
        region=[62,40,56,44];
      }
      if(focus){
        const [a,b,w,hgt]=region;
        art.push(rect(a,b,w,hgt,'none','white',5,6),rect(a,b,w,hgt,'none',orange,2.8,6));
      }
      put('svg',{x,y:24,width:pair?171:210,height:pair?114:140,viewBox:'0 0 180 120',
        'data-source-scene':scene,'data-evidence-focus':focus,overflow:'hidden'},...art);
    };
    const [alt,conclusion]={
      'festival-bridges':['30年前は木の橋、今年は石の橋を、みこしが渡る。','橋のちがいは見える。理由は聞いてみよう。'],
      crossing:['木の橋を人が歩いている。','写したときの人の様子が見える。'],
      streetcar:['店の前に電車が写っている。','店と電車が同時に写っている。'],
      flood:['水面は戸の半分の高さ。','水の高さは見える。時間は別の記録で。'],
      dance:['大人と子どもがいっしょにおどっている。','参加した人の様子が見える。']
    }[scene];
    if(pair){
      label(91,18,'30年前',ink,17);label(269,18,'今年',ink,17);
      panel(5,false);panel(184,true);
    }else panel(75,false);
    const y=pair?158:19;
    label(180,y,'写真の説明をもとにした絵',ink,15);
    if(worked)label(180,186,conclusion,orange,16);
    return draw(worked?196:172,'写真の説明をもとにした絵。'+alt+(worked?conclusion:''));
  }
""";
}
