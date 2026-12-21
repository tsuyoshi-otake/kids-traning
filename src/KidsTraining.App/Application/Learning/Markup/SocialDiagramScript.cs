namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string SocialDiagramScript = """
  socialDiagram(q,worked){
    const p=q.prompt,{box,line,label,draw,flow,bars,put,ink,blue,teal,orange}=this.diagramCanvas(q.skill);
    const description=p+(worked?' '+q.answer:'');
    const pair=(names,units)=>{
      const values=Array.from(p.matchAll(/(\d+)(万人|千人|人|トン|円|店|か所|本)/g)).filter(m=>m[2]===units);
      if(values.length!==names.length)return null;
      return bars(names.map((name,i)=>[name,Number(values[i][1])]),units,description);
    };
    switch(q.skill){
      case 'map-distribution':{
        const homes=p.match(/東に 家が (\d+)けん、西に (\d+)けん/);
        if(homes){
          box(158,4,44,143,'#addeff',blue);
          label(180,80,'川',blue,17);
          for(const [x,n,name] of [[79,+homes[2],'西'],[281,+homes[1],'東']]){
            if(n>9)return null;
            label(x,24,name+'　'+n+'けん',ink,18);
            for(let i=0;i<n;i++){
              const cx=x+(i%3-1)*42,cy=45+35*Math.floor(i/3);
              box(cx-11,cy,22,17,'#ffedb7',orange);
              put('path',{d:'M'+(cx-16)+' '+cy+'l16 -12 16 12Z',fill:orange});
            }
          }
          return draw(152,description);
        }
        if(!p.includes('畑')||!p.includes('店'))return null;
        box(65,6,268,140,'#f4f6e3',ink,8);
        for(const x of [78,156,234]){
          box(x,16,66,44,'#bfe7b4',teal,3);
          for(let i=1;i<=3;i++)line(x+16*i,18,x+16*i,58,'#72b97d',1.5);
          box(x+9,107,48,28,'#ffe9c3',orange);
          box(x+6,97,54,12,'#ffba83',orange);
        }
        line(67,78,331,78,'#c7bcaa',13);
        label(32,44,'北',blue);label(32,129,'南',blue);
        label(188,46,'畑',ink,20);label(189,131,'店',ink,18);
        return draw(154,description);
      }
      case 'map-symbols':{
        const dots=p.match(/●が([1-9])こある通り/);
        if(!dots)return null;
        line(16,52,344,52,'#cbc0ac',12);
        for(let i=0;i<+dots[1];i++)put('circle',{cx:16+328*(i+.5)/dots[1],cy:23,r:10,fill:blue});
        label(180,86,'● は 店 1店',blue,19);
        return draw(99,description);
      }
      case 'land-use-changes':
        return p.includes('畑')?flow(['むかし|畑','いま|学校']):flow(['むかし|公園','いま|公園と図書館']);
      case 'change-in-counts':{
        if(p.includes('はし'))return pair(['むかし','いま'],'本');
        const records=Array.from(p.matchAll(/(\d+年)に (\d+)(けん|人)/g));
        return records.length?bars(records.map(m=>[m[1],+m[2]]),records[0][3],description):null;
      }
      case 'population-comparison':
        return p.includes('万人')?pair(['A市','B市'],'万人'):pair(['東町','西町'],'千人');
      case 'crop-yields':return pair(p.includes('A地区')?['A地区','B地区']:['北','南'],'トン');
      case 'area-totals':return p.includes('駅前')?pair(['駅前','川ぞい'],'店'):pair(['北地区','南地区'],'か所');
      case 'read-change':{
        if(p.startsWith('公園の'))return pair(['月曜','火曜','水曜'],'人');
        if(p.startsWith('駅前の店'))return pair(['10年前','今'],'店');
        const fields=p.match(/(\d+)年前は(\d+)、今は(\d+)/);
        return fields?bars([[fields[1]+'年前',+fields[2]],['今',+fields[3]]],'',description):null;
      }
      case 'waste-change':{
        const waste=p.match(/(\d+)トンから(\d+)トンに減った/);
        return waste?bars([['前',+waste[1]],['今',+waste[2]]],'トン',description):null;
      }
      case 'population-balance':
        if(p.includes('死亡')&&p.includes('人'))return pair(['出生','死亡'],'人');
        if(p.includes('転入'))return pair(['転入','転出'],'人');
        if(p.includes('自然減'))return pair(['自然減','社会増'],'人');
        if(p.includes('総人口'))return pair(['総人口','65歳以上'],'万人');
        if(p.includes('人口ピラミッド')){
          for(const [i,w] of [35,48,83,92,85,69,46].entries()){
            const y=8+i*18;
            box(175-w,y,w,15,'#c7e6ff',blue);box(179,y,w,15,'#b6e8dc',teal);
          }
          label(48,25,'高年齢',ink,17);label(48,128,'低年齢',ink,17);
          return draw(145,description+' 模式図。');
        }
        return null;
      case 'exchange-rates':return pair(['1ドル','1ドル'],'円');
      case 'longitude-difference':{
        // A third, zero meridian may be stated as a reference between the two endpoints.
        const meridians=Array.from(p.matchAll(/(東経|西経|経度)(\d+)度/g),m=>[m[1]+m[2]+'°',Number(m[2])*(m[1]==='西経'?-1:1)]).slice(0,2);
        if(meridians.length!==2)return null;
        meridians.sort((a,b)=>a[1]-b[1]);
        const [[left,a],[right,b]]=meridians;
        line(16,64,344,64,ink,3);
        for(const [x,text] of [[66,left],[294,right]]){
          line(x,40,x,80,blue,3);label(x,29,text,blue,18);
        }
        if(a<0&&b>0){
          const zero=66-228*a/(b-a);
          line(zero,49,zero,80);label(zero,101,'0°',ink,16);
        }
        label(34,105,'西',blue,17);label(326,105,'東',blue,17);
        label(180,56,worked?(b-a)+'°':'？',teal);
        return draw(118,description);
      }
      case 'latitude-longitude':{
        const point=p.match(/北緯(\d+)度、東経(\d+)度/);
        box(36,22,288,144,'#dff5fb',ink);
        for(let i=1;i<12;i++)line(36+24*i,22,36+24*i,166,'#b5d9ed',1);
        for(let i=1;i<6;i++)line(36,22+24*i,324,22+24*i,'#b5d9ed',1);
        line(36,94,324,94,point||p.startsWith('緯度')?orange:blue,3);
        line(180,22,180,166,point||p.startsWith('経度')?orange:blue,3);
        label(18,100,'0°',ink,16);label(180,16,'0°',ink,16);
        if(point)put('circle',{cx:180+.8*point[2],cy:94-.8*point[1],r:6,fill:teal});
        return draw(175,description);
      }
      case 'ocean-directions':return p.includes('太平洋')?flow(['日本','太平洋|東へ','北アメリカ']):flow(['北アメリカ','大西洋|東へ','ヨーロッパ']);
      case 'trade-direction':
        if(p.includes('小麦')||p.includes('くつ'))return flow(['外国',p.includes('小麦')?'小麦':'くつ','日本']);
        if(p.includes('自動車'))return flow(['日本','自動車','外国']);
        if(p.includes('果物'))return flow(['A国','果物','B国']);
        return worked?flow(['外国','日本|売る・買う']):null;
      case 'product-delivery':return flow(['工場','パン','店']);
      case 'food-distribution':
        if(p.includes('学校'))return flow(['町の農家','野菜','町の学校']);
        if(p.includes('氷'))return flow(['産地','氷で冷やす','遠くの店']);
        return worked&&p.includes('市場')?flow(['港','市場','店']):null;
      case 'water-supply':
        if(!worked)return null;
        if(p.includes('下水道'))return flow(['家','下水処理場','川']);
        if(p.includes('ダム'))return flow(['雨','ダムに|ためる','川の下流']);
        return flow(['川','浄水場','家']);
      case 'separation-of-powers':
        if(!worked)return null;
        for(const [x,y,name,role] of [[180,35,'国会','立法'],[72,129,'内閣','行政'],[288,129,'裁判所','司法']]){
          line(x,y,180,106,blue,3);box(x-57,y-29,114,58,'#e1f5ec',teal,8);
          label(x,y-5,name,ink,18);label(x,y+19,role,teal,17);
        }
        return draw(165,description);
      case 'read-timeline':
        if(p.includes('1871年'))return flow(['1871年|廃藩置県','1872年|鉄道開通']);
        if(p.includes('710年'))return flow(['710年|平城京','794年|平安京']);
        if(p.startsWith('次のうち、1947年'))return flow(['1947年|憲法施行','？','1964年|東京五輪']);
        if(p.includes('昭和時代'))return flow(['江戸','明治','大正','昭和']);
        if(worked&&p.startsWith('奈良時代'))return flow(['奈良','平安','江戸']);
        if(worked&&p.startsWith('第二次世界大戦'))return flow(['終戦','憲法施行','東京五輪']);
        return null;
      case 'gis-overlays':
        if(p.includes('駅から800m')&&worked){
          put('circle',{cx:153,cy:82,r:74,fill:'#e0f6ee',stroke:teal,strokeWidth:2});
          label(153,73,'駅',blue);line(153,82,227,82,blue,3);label(276,89,'800m',ink,18);
          return draw(165,description);
        }
        if(p.includes('道路が6cm')){
          line(24,56,336,56,teal,6);
          for(let i=0;i<=6;i++)line(24+52*i,46,24+52*i,66);
          label(180,28,'地図の上で 6cm',ink,20);
          label(180,96,'縮尺 1 / 25,000',blue,18);
          return draw(110,description);
        }
        return null;
      default:return null;
    }
  }
""";
}
