namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string DiscoveryMapScript = """

  discoveryPrefectures(){
    // Rows follow prefecture codes, not rank. Coordinates are schematic tiles.
    // Population on 1 October 2020, Statistics Bureau of Japan, p. 7:
    // https://www.stat.go.jp/data/kokusei/2020/kekka/pdf/outline_01.pdf
    // One traditional dish per prefecture, MAFF (names simplified for reading):
    // https://www.maff.go.jp/j/keikaku/syokubunka/k_ryouri/index.html
    if(this._discoveryPrefectures)return this._discoveryPrefectures;
    const rows=[
      ['北海道','ほっかいどう',14,1,5224614,'石狩なべ'],
      ['青森県','あおもりけん',13,2,1237984,'せんべい汁'],
      ['岩手県','いわてけん',13,3,1210534,'まめぶ汁'],
      ['宮城県','みやぎけん',13,4,2301996,'ずんだもち'],
      ['秋田県','あきたけん',12,3,959502,'きりたんぽなべ'],
      ['山形県','やまがたけん',12,4,1068027,'いもに'],
      ['福島県','ふくしまけん',13,5,1833152,'こづゆ'],
      ['茨城県','いばらきけん',14,6,2867009,'つけけんちん'],
      ['栃木県','とちぎけん',13,6,1933146,'耳うどん'],
      ['群馬県','ぐんまけん',12,6,1939110,'すいとん'],
      ['埼玉県','さいたまけん',12,7,7344765,'いがまんじゅう'],
      ['千葉県','ちばけん',14,7,6284480,'なめろう'],
      ['東京都','とうきょうと',13,7,14047594,'もんじゃ焼き'],
      ['神奈川県','かながわけん',12,8,9237337,'けんちん汁'],
      ['新潟県','にいがたけん',11,5,2201272,'ささだんご'],
      ['富山県','とやまけん',10,5,1034814,'ぶり大根'],
      ['石川県','いしかわけん',9,5,1132526,'じぶに'],
      ['福井県','ふくいけん',9,6,766863,'丸焼きさば'],
      ['山梨県','やまなしけん',11,7,809974,'ほうとう'],
      ['長野県','ながのけん',11,6,2048011,'手打ちそば'],
      ['岐阜県','ぎふけん',10,6,1978742,'あゆぞうすい'],
      ['静岡県','しずおかけん',11,8,3633202,'とろろ汁'],
      ['愛知県','あいちけん',10,7,7542415,'きしめん'],
      ['三重県','みえけん',9,8,1770254,'伊勢うどん'],
      ['滋賀県','しがけん',9,7,1413610,'ふなずし'],
      ['京都府','きょうとふ',8,7,2578087,'ばらずし'],
      ['大阪府','おおさかふ',7,8,8837685,'バッテラ'],
      ['兵庫県','ひょうごけん',7,7,5465002,'明石焼き'],
      ['奈良県','ならけん',8,8,1324473,'茶がゆ'],
      ['和歌山県','わかやまけん',7,9,922584,'めはりずし'],
      ['鳥取県','とっとりけん',6,7,553407,'いただき'],
      ['島根県','しまねけん',5,7,671126,'うずめめし'],
      ['岡山県','おかやまけん',6,8,1888432,'ママカリのすづけ'],
      ['広島県','ひろしまけん',5,8,2799702,'かきの土手なべ'],
      ['山口県','やまぐちけん',4,8,1342059,'わかめむすび'],
      ['徳島県','とくしまけん',6,10,719559,'半田そうめん'],
      ['香川県','かがわけん',6,9,950244,'しっぽくうどん'],
      ['愛媛県','えひめけん',5,9,1334841,'いもたき'],
      ['高知県','こうちけん',5,10,691527,'かつおのたたき'],
      ['福岡県','ふくおかけん',3,9,5135214,'がめに'],
      ['佐賀県','さがけん',2,9,811442,'だぶ'],
      ['長崎県','ながさきけん',1,10,1312317,'ひきとおし'],
      ['熊本県','くまもとけん',3,10,1738301,'いきなりだんご'],
      ['大分県','おおいたけん',4,9,1123852,'だんご汁'],
      ['宮崎県','みやざきけん',4,10,1069576,'チキン南ばん'],
      ['鹿児島県','かごしまけん',3,11,1588256,'さつま汁'],
      ['沖縄県','おきなわけん',1,12,1467480,'中身汁']
    ];
    const areas=['北海道','東北','関東','中部','近畿','中国','四国','九州・沖縄'];
    const colors=['#f3e3ff','#d9e3ff','#c5f3e9','#dcf3cd','#ffefc2','#ffe0ce','#f9d9ee','#e4defb'];
    this._discoveryPrefectures=rows.map(([name,kana,x,y,pop,food],i)=>{
      const region=[1,7,14,23,30,35,39,47].findIndex(last=>i<last);
      return {i,name,kana,x,y,pop,food,area:areas[region]+'地方',color:colors[region]};
    });
    return this._discoveryPrefectures;
  }
  discoveryMap(ctx){
    const {h,mode,round,d,move,button}=ctx,rows=this.discoveryPrefectures();
    const browse=mode==='main',people=mode==='people',place=mode==='place',name=mode==='name';
    const valid=Number.isInteger(d.value)&&!!rows[d.value];
    const value=valid?d.value:browse?12:null;
    // Stride 13 is coprime to 47, so both directions visit every prefecture.
    const target=rows[browse?value:(round*13+12)%rows.length];
    const dist=r=>(r.x-target.x)**2+(r.y-target.y)**2;
    const near=rows.filter(r=>r!==target).sort((a,b)=>dist(a)-dist(b)||a.i-b.i);
    const other=near[round%3],pair=[target,other];
    const direction=(other.y===target.y?'':other.y>target.y?'北':'南')+(other.x===target.x?'':other.x>target.x?'東':'西');
    const location='この略地図で '+target.name+'は '+other.name+'の '+direction+'に あります。';
    const options=people?pair:[target,...near.slice(0,3)];
    const shift=(round*3+1)%options.length;
    options.push(...options.splice(0,shift));
    const answer=browse?null:people?(target.pop>other.pop?target.i:other.i):target.i;
    const solved=d.reveal||d.checked&&answer===value;
    const number=n=>n.toLocaleString('ja-JP');
    const details=r=>r.name+'（'+r.kana+'）は '+r.area+'。人口は '+number(r.pop)+'人。郷土料理の ひとつは「'+r.food+'」です。';
    const marks=['ア','イ','ウ','エ'];
    const question=browse?'調べたい 都道府県を 地図や 一覧から 選ぼう。':
      name?'「？」の 都道府県は どこ？ 郷土料理の ひとつは「'+target.food+'」です。':
      place?target.name+'（'+target.kana+'）は どこ？ ア〜エから 選ぼう。':
      target.name+'と '+other.name+'。2020年の 人口が 多いのは どちら？';
    // Keep a whole-country reference on narrow screens while the larger map pans.
    const overview=h('svg',{className:'ds-overview',viewBox:'0 0 280 240',role:'img','aria-label':'日本の 略地図の 全体。上が 北です。'},
      h('text',{x:26,y:40,fontSize:16,fill:'#173950'},'↑ 北'),
      ...rows.map(r=>{
        const pos=options.indexOf(r),chosen=browse?r===target:place||people?pos>=0:r===target;
        const mark=name&&r===target?'？':place&&pos>=0?marks[pos]:'';
        return h('g',{key:r.i,transform:'translate('+(r.x*20-10)+' '+(r.y*20-10)+')'},
          h('rect',{x:-9,y:-9,width:18,height:18,rx:3,fill:chosen?'#135e75':r.color,stroke:'#6f8594'}),
          mark?h('text',{textAnchor:'middle',y:5,fontSize:14,fill:'white'},mark):null);
      }));
    const map=h('div',{className:'ds-map-scroll',tabIndex:0,'aria-label':'日本の 略地図。左右に 動かせます。'},
      h('div',{className:'ds-map'},
        h('div',{style:{gridColumn:'1 / 8',gridRow:'1 / 5',alignSelf:'center',fontSize:'.9em',lineHeight:1.6}},
          h('strong',null,'↑ 北'),h('div',null,'西 ←　＋　→ 東'),h('div',null,'↓ 南'),
          h('small',null,'色は 地方ごとに 分けて います。')),
        ...rows.map(r=>{
          const at=options.indexOf(r),hidden=!solved&&(place&&at>=0||name&&r===target);
          const mark=hidden?(name?'？':marks[at]):r.name.replace(/[都府県]$/,'');
          const active=browse||place&&at>=0||people&&at>=0;
          const selected=active&&r.i===value;
          const marked=place&&at>=0||name&&r===target||people&&at>=0;
          return button(mark,()=>move(r.i),{key:r.i,disabled:!active,'aria-label':hidden?'地点 '+mark:r.name,
            'aria-pressed':active?selected:undefined,className:marked?'ds-marker':'',
            style:{gridColumn:r.x,gridRow:r.y,backgroundColor:marked||selected?undefined:r.color,
              fontSize:mark.length>2?'clamp(12px, 1.5vw, 15px)':undefined}});
        })));
    const choices=browse?h('div',{className:'ds-row'},
      button('前へ',()=>move((value+46)%47)),
      h('select',{value,'aria-label':'都道府県の 一覧',onChange:e=>move(Number(e.currentTarget.value))},
        ...rows.map(r=>h('option',{key:r.i,value:r.i},r.name))),
      button('次へ',()=>move((value+1)%47))):
      h('div',{className:'ds-row'},...options.map((r,i)=>button(place?marks[i]:r.name,()=>move(r.i),
        {key:r.i,'aria-pressed':value===r.i,'data-act':'pick'})));
    const stats=people||browse?h('div',{className:'ds-stats'},
      h('strong',null,'2020年の 人口'),...pair.map(r=>h('div',{key:r.i},
        h('div',null,r.name+'　'+number(r.pop)+'人'),
        h('div',{className:'ds-bar'},h('span',{style:{width:100*r.pop/Math.max(target.pop,other.pop)+'%'}})))),
      browse?h('div',null,details(target)+' '+location):null):null;
    return {id:'map-'+mode,title:'47都道府県の たんけん',question,value,answer,
      hint:people?'棒の 長さと、数字の 大きい 位から くらべよう。':
        target.area+'に あります。'+(place?'「'+marks[options.indexOf(other)]+'」':other.name)+'の '+direction+'を 見てみよう。',
      why:people?rows[answer].name+'の ほうが '+number(Math.abs(target.pop-other.pop))+'人 多いね。'+details(rows[answer]):
        details(target)+' '+location,
      body:h('div',null,choices,overview,map,h('small',null,'位置と 形を おおまかに 示した 略地図です。せまい 画面では 左右に 動かせます。'),stats),
      source:'資料　総務省統計局「令和2年国勢調査」（2020年10月1日）・農林水産省「うちの郷土料理」'};
  }

""";
}
