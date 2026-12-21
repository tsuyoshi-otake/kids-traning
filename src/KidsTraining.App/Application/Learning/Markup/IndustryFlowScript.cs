namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string IndustryFlowScript = """
  industryRoute(q,worked){
    // Build only from facts in the prompt. A requested order, choice of route
    // or example of an industry is shown only after the learner answers.
    const p=q.prompt||'';
    const route=(stops,reason)=>({stops,reason:worked?reason:''});
    const farm=['field','農家'],van=['van','はこぶ'],shop=['shop','店'],factory=['factory','工場'];
    const port=['port','港'],fish=['fish','魚'],home=['home','食たく'],bread=['bread','パン'];
    switch(q.skill){
      case 'product-delivery':
        return route([['bakery','工場'],['breadVan','はこぶ人'],['bakestore','店'],['breakfast','家']],'はこぶ人が 工場と 店を つなぐ');
      case 'production-process':
        return worked?route([['wheat','小麦'],['flour','こな'],['bakery','やく'],bread],'パンを 作る じゅんじょ'):null;
      case 'food-distribution':
        if(p.includes('市場を通って店'))return worked?route([port,['market','市場'],['fishShop','店'],home],'魚を 集めて 売り買いするのが 市場'):null;
        if(p.includes('氷'))return route([port,['ice','氷で冷やす'],['coldVan','運ぶ'],['fishShop','遠くの店']],'冷やして 魚を いたみにくくする');
        if(p.includes('学校の給食'))return route([['field','町の農家'],['veg','野菜'],['school','町の学校']],'同じ町で 作って 食べる ＝ 地産地消');
        if(p.includes('道のり'))return worked?route([port,['van','2km'],['meal','町の食堂']],'近くの食堂へ 直接届ける'):null;
        return null;
      case 'production-inputs':
        if(p.includes('家具'))return route([['log','木材'],factory,['desk','机']],'木は原料、机は製品');
        if(p.includes('小麦'))return route([['wheat','小麦'],['flour','粉'],['bakery','工場'],bread],'食べ物を作る 食料品工業');
        if(p.includes('タイヤ'))return route([['wheel','タイヤ'],['factory','組み立て'],['car','自動車']],'タイヤは 自動車に取り付ける部品');
        return null;
      case 'factory-location':
        if(p.includes('缶詰'))return route([port,['factory','近くの工場'],['can','缶詰']],'港から工場へ すぐに運べる');
        if(p.includes('外国'))return worked?route([['ship','原料の船'],['dock','港'],['factory','近くの工場']],'船からおろす場所の すぐ近く'):null;
        return worked?route([['dock','原料'],factory,van,shop],'工場の前後で 何をどう運ぶかな？'):null;
      case 'choose-transport':
        if(p.includes('鉄道'))return route([factory,['train','鉄道'],['van','トラック'],shop],'駅からは 道路で店の前まで');
        if(p.includes('山の工場'))return worked?route([['dock','港'],['van','道路'],['factory','山の工場']],'線路がなくても トラックは通れる'):null;
        if(p.includes('牛乳'))return worked?route([['train','列車3時間'],['coldVan','車1時間'],shop],'冷やしたまま 3＋1＝4時間'):null;
        if(p.startsWith('物流'))return worked?route([farm,van,shop,home],'生産地と 食べる人を 結ぶ'):null;
        return null;
      case 'inventory-planning':
        if(p.includes('毎日同じ数'))return route([factory,['warehouse','倉庫'],shop],'売れ方に合わせて 倉庫から出す');
        if(p.includes('知らせて'))return route([shop,['note','売れた数'],['warehouse','倉庫']],'売れた数から 次の出荷を考える');
        return null;
      case 'agricultural-adaptation':
        if(p.includes('ハウス'))return route([['house','温度調節'],['veg','野菜'],shop],'寒い時期も ハウスの中は暖かい');
        if(p.includes('夏もすずしい'))return route([['highland','高原の畑'],['veg','野菜'],shop],'暑さに弱い野菜に すずしさが合う');
        if(p.includes('食料生産を'))return worked?route([['field','畑'],['veg','収穫'],van,shop],'土地の様子・育て方・運び方を調べる'):null;
        return null;
      case 'industry-location':
        if(p.includes('近郊農業'))return route([['field','畑'],van,['city','近くの都市']],'近いので 運ぶ時間が短い');
        if(p.includes('製鉄所'))return worked?route([['ship','鉄鉱石'],['dock','港'],['factory','製鉄所']],'港と製鉄所の 距離に注目'):null;
        return null;
      case 'fishing-production':
        if(p.includes('いけす'))return route([['pen','いけす'],['fish','育った魚'],['coldVan','出荷']],'えさを与えて 育てる養殖');
        if(p.includes('食料を得る'))return worked?route([['port','海でとる'],fish,['fishShop','店']],'魚をとる仕事が 漁業'):null;
        return null;
      case 'trade-direction':{
        const sale=(from,goods,to)=>route([['dock',from],goods,['dock',to]],from+'から輸出 → '+to+'が輸入');
        if(p.includes('小麦'))return sale('外国',['wheat','小麦'],'日本');
        if(p.includes('自動車'))return sale('日本',['car','自動車'],'外国');
        if(p.includes('果物'))return sale('A国',['fruit','果物'],'B国');
        if(p.includes('くつ'))return sale('外国',['shoes','くつ'],'日本');
        if(p.includes('まとめて')&&worked)return {stops:[['dock','日本'],['ship','品物'],['dock','外国']],
          bothWays:true,reason:'外国と 売り買いをするのが 貿易'};
        return null;
      }
      default:return null;
    }
  }

  industryFlowDiagram(q,worked){
    const route=this.industryRoute(q,worked);
    return route?this.industryStrip(route):null;
  }
  industryFlowActivity(q,step){
    const route=this.industryRoute(q,false);
    if(!route)return null;
    const stops=route.stops,i=Math.min(step,stops.length-1),last=i===stops.length-1;
    const hint=last?'スタートから じゅんに いえるかな？':'つぎに くる 絵を よそうしよう。';
    return {title:'ながれを たどろう',visual:this.industryStrip(route,i),
      guide:hint,
      actions:[{label:'ひとつ もどる',step:Math.max(0,i-1),disabled:i===0},
               {label:'つぎへ すすむ',step:last?i:i+1,disabled:last}]};
  }
  industryStrip({stops,reason,bothWays},focus=-1){
    const {h,rect,path,text}=this.sceneShapes(),ink='#193c59',warm='#a43f19';
    const width=360/stops.length,scale=(width-17)/100,base=6+scale*73,children=[];
    const names=stops.map(([,name],i)=>focus>=0&&i>focus?'？':name);
    stops.forEach(([picture,label],i)=>{
      const cx=(i+.5)*width,chosen=focus===i,x=i*width+8;
      if(focus>=0&&i>focus){
        children.push(rect(x,4,width-16,base+25,'#edf3f7','#b0ccdb',1,9),
          text(cx,base/2+26,'？','#51718a',28));
      }else children.push(h('g',{'data-stop':picture,'data-current':chosen},
        rect(x,4,width-16,base+25,chosen?'#fff1ce':'#f3f9fc',chosen?warm:'#b0ccdb',chosen?3:1,9),
        h('g',{transform:'translate('+(x+.5)+' 6) scale('+scale+')'},...this.industryPicture(picture)),
        text(cx,base+20,label,chosen?warm:ink,Math.min(19,(width-18)/label.length))));
      if(i){
        const y=6+scale*37;
        children.push(path('M'+(x-14)+' '+y+'h12m-5 -6l6 6 -6 6','none',warm,3));
        if(bothWays)children.push(path('M'+(x-8)+' '+(y-6)+'l-6 6 6 6','none',warm,3));
      }
    });
    if(reason)children.push(text(180,base+51,reason,'#076156',Math.min(18,340/reason.length)));
    const suffix=focus>=0?'。いまは '+names[focus]:reason?'。'+reason:'';
    return h('svg',{viewBox:'0 0 360 '+(base+(reason?61:34)),role:'img',focusable:'false',
      'data-diagram':'industry-flow','aria-label':names.join(bothWays?' ↔ ':' → ')+suffix,
      strokeLinejoin:'round',strokeLinecap:'round'},...children);
  }

  // Each illustration occupies the same 100 x 73 stage. A shipment keeps
  // its identity at the boat, the freezer, the vehicle and the counter.
  industryPicture(kind){
    const {h,rect,path,dot,oval}=this.sceneShapes(),ink='#234863',sky='#cdf0fa',white='#fffefa';
    const red='#db6248',gold='#f5ba4e',sea='#62b7da',mint='#53af87',brown='#98562c';
    const art=[],add=(...shapes)=>art.push(...shapes);
    const small=(x,y,s,...children)=>h('g',{transform:'translate('+x+' '+y+') scale('+s+')'},...children);
    const wheel=(x,y,r=8)=>add(dot(x,y,r,ink),dot(x,y,r*.47,white));
    const loaf=(x,y,s)=>small(x,y,s,path('M-20 8V-1Q-19 -13 -8 -9Q0 -15 8 -9Q19 -12 20 -1V8Z',gold,brown),
      path('M-9 -9l-2 6M2 -10l-2 6M12 -8l-2 5','none',brown,2));
    const fish=(x,y,s)=>small(x,y,s,path('M-23 0Q-9 -19 16 -3L24 -10V10L16 3Q-9 19 -23 0Z','#80cfe5',ink),
      path('M-9 -7q6 7 0 14M2 0l7 -4v8Z',white,ink,1.5),dot(-15,-1,2,ink));
    const fruit=(x,y,r)=>add(dot(x,y,r,red,brown,1.6),path('M'+x+' '+(y-r)+'q3 -9 12 -5q-4 7 -12 5','#238364'));
    const person=(x,y,s,coat)=>add(small(x,y,s,path('M-16 27Q-14 7 0 8Q14 7 16 27Z',coat,ink),
      dot(0,0,12,'#ffdcac',ink),path('M-12 -2Q-14 -16 0 -15Q12 -15 12 -4L2 -8Q-4 -3 -12 -2',ink),
      dot(-4,1,1.5,ink),dot(4,1,1.5,ink),path('M-3 5q3 3 6 0','none',brown,1.4)));
    const seaFloor=()=>add(rect(2,42,96,29,sea),path('M3 60q7 6 15 0t15 0t15 0t15 0t15 0t15 0','none',white,3));
    const carton=(x,y)=>add(rect(x,y,23,16,'#eabd7f',brown,1.8),rect(x+9,y,5,6,white));
    add(rect(2,2,96,69,sky,'none',0,7),oval(50,64,46,6,'#a7d6ce'));
    switch(kind){
      case 'field':case 'highland':case 'house':case 'veg':
        if(kind==='highland')add(path('M2 46L38 6L64 36L81 16L98 43V59H2Z','#70a8ad'));
        if(kind==='house')add(path('M10 62V34A40 29 0 0 1 90 34V62Z',white,ink),
          path('M30 56V32Q30 5 50 5Q70 5 70 32V56M10 34H90','none',sea));
        add(path('M2 49Q46 25 98 45V68H2Z','#a5d780'));
        if(kind==='field'){person(30,31,1.1,mint);add(oval(30,20,22,4,gold,brown,1.6),rect(18,10,24,10,gold,brown,1.6,5));}
        for(const x of [20,48,76])add(oval(x,55,13,11,mint,ink,1.5),oval(x-4,50,8,7,'#aeec91','#33795f',1.5));
        if(kind==='veg'){fruit(35,36,9);fruit(64,31,11);add(rect(6,54,88,15,gold,brown));}
        break;
      case 'factory':case 'bakery':
        add(rect(74,9,13,42,red,ink),path('M7 65V34L34 17V34L61 17V34H93V65Z',white,ink));
        for(const x of [14,33,52])add(rect(x,41,12,10,sea,ink,1.5));
        add(rect(70,43,16,22,mint,ink));
        if(kind==='bakery')add(loaf(36,52,1.3));
        break;
      case 'van':case 'breadVan':case 'coldVan':
        add(rect(5,12,54,42,white,ink),path('M59 54V24H79L94 41V54Z',red,ink),
          path('M66 28H77L88 42H66Z',sky,ink,2),dot(73,36,5,'#f6c697',ink,1.5));
        wheel(23,56);wheel(75,56);
        if(kind==='breadVan')add(loaf(32,34,1));
        if(kind==='coldVan')add(path('M32 19V47M19 26L45 40M19 40L45 26M27 22L32 27L37 22M27 44L32 39L37 44','none','#2577ab',3));
        if(kind==='van')carton(20,25);
        break;
      case 'market':case 'shop':case 'bakestore':case 'fishShop':
        add(rect(11,14,78,51,white,ink));
        person(64,40,.8,mint);
        for(let i=0;i<7;i++)add(rect(8+12*i,10,12,18,i%2?white:kind==='market'?sea:red,ink,1.5,3));
        add(rect(13,53,74,11,gold,brown));
        if(kind==='bakestore')add(loaf(33,47,.8));
        else if(kind==='shop'){fruit(26,45,7);fruit(43,43,8);}
        else add(fish(34,44,.84));
        break;
      case 'breakfast':case 'home':case 'meal':
        person(23,27,.86,mint);person(76,25,.95,red);
        add(rect(6,47,88,16,'#dfb27b',brown),oval(50,49,28,10,white,ink,1.6));
        add(kind==='breakfast'?loaf(50,44,.95):fish(50,47,.95));break;
      case 'school':
        add(rect(9,24,82,41,'#fff4ce',ink),rect(6,18,88,7,red,ink),rect(41,45,18,20,mint,ink));
        for(const x of [16,65])for(const y of [31,49])add(rect(x,y,18,10,sea,ink,1.5));
        add(dot(50,22,12,white,ink),path('M50 14V22L56 25','none',ink,2));break;
      case 'port':case 'ship':case 'dock':
        seaFloor();
        if(kind==='dock')add(path('M7 46V8H90V15H15V46M15 27L42 15M74 15V22','none',ink,4));
        if(kind==='port')person(55,28,.83,gold);
        else {carton(34,26);carton(59,26);}
        add(path('M9 39H94L78 55H22Z',red,ink),rect(16,23,21,16,white,ink),rect(19,26,13,6,sea));
        if(kind==='port')add(fish(75,32,.7));
        break;
      case 'pen':
        seaFloor();add(rect(12,20,76,45,'#80cfe5',ink));
        for(let x=14;x<88;x+=10)add(path('M'+x+' 20v45','none',white,1.6));
        add(rect(7,17,86,7,gold,ink),fish(37,36,.63),fish(60,53,.66));break;
      case 'fish':case 'ice':
        if(kind==='ice'){
          add(rect(6,11,88,52,white,ink));
          for(let i=0;i<5;i++)for(const y of [16,45])add(rect(12+i*16,y,13,13,'#bdeafa','#4998cd',1.6));
        }
        add(fish(50,37,1.56));break;
      case 'can':
        add(rect(24,14,52,44,red,ink),oval(50,15,26,7,white,ink),fish(50,39,.9));break;
      case 'wheat':
        for(const x of [24,50,76]){
          add(path('M'+x+' 64V16','none',brown,3));
          for(const y of [22,34,46])add(oval(x-6,y,5,8,gold,brown,1.5),oval(x+6,y-3,5,8,gold,brown,1.5));
          add(oval(x,12,5,8,gold,brown,1.5));
        }
        break;
      case 'flour':
        add(path('M32 18L24 6H76L68 18Q87 40 80 63H20Q13 40 32 18Z',white,brown),
          path('M30 18H70','none',red,4),oval(50,42,15,11,gold,brown));break;
      case 'bread':add(loaf(50,40,2));break;
      case 'fruit':fruit(34,45,17);fruit(64,43,18);fruit(49,24,14);break;
      case 'log':
        for(const y of [15,38])add(rect(16,y,69,20,'#be8045',brown),oval(17,y+10,9,11,gold,brown),oval(17,y+10,4,6,'none',brown,1.5));
        break;
      case 'desk':
        add(path('M17 30V60M83 30V60M36 19V45M69 19V45','none',brown,7),
          path('M9 31L22 14H78L91 31V38H9Z',gold,brown));break;
      case 'wheel':wheel(50,36,29);add(dot(50,36,9,sea,ink));break;
      case 'car':
        add(path('M7 53V32L20 30L33 14H66L78 31L93 36V53Z',red,ink),path('M28 30L36 19H62L70 30Z',white,ink));
        wheel(24,54);wheel(74,54);break;
      case 'shoes':
        for(const y of [0,28])add(small(18,y,.8,path('M8 15L28 19L44 12L62 24L79 27V38H8Z',red,ink),
          path('M8 34H78M45 16L40 24M54 20L49 28','none',white,3)));break;
      case 'train':
        add(rect(4,51,92,7,ink),rect(10,15,80,34,red,ink,2,6));
        for(const x of [17,41,65])add(rect(x,21,17,14,white,ink,1.7));
        wheel(26,49,5);wheel(73,49,5);break;
      case 'warehouse':
        add(path('M7 64V26L50 6L93 26V64Z',white,ink),rect(16,26,68,38,sea,ink));
        carton(22,44);carton(52,44);carton(35,28);break;
      case 'note':
        add(rect(24,9,52,55,white,ink),rect(38,4,24,10,gold,ink));
        for(const y of [25,38,51])add(path('M31 '+y+'l4 4 6 -7m5 3h20','none','#086d66',3));break;
      case 'city':
        for(const [x,y] of [[6,29],[36,8],[66,18]]){
          add(rect(x,y,26,65-y,white,ink));
          for(let row=y+5;row<57;row+=12)add(rect(x+5,row,16,6,sea));
        }
        break;
    }
    return art;
  }
""";
}
