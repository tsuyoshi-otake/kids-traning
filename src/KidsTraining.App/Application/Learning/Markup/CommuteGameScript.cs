namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string CommuteGameScript = """
  commuteGame(step){
    // Choose the first leg, then keep the same four routes in each phase:
    // map, roadworks overlay, conversion retry, measured route.
    if(!Number.isInteger(step)||step<0||step>18)return null;
    const phase=Math.floor((step-3)/4),route=(step-3)%4;
    const first=step<3?step-1:Math.floor(route/2),second=step<3?-1:route%2;
    if(phase>=2&&second===0)return null;
    const roads=[['A',3.5],['B',3],['C',3],['D',4]];
    const chosen=i=>i===first||second>=0&&i===2+second;
    const cm=roads.reduce((sum,[,n],i)=>sum+(chosen(i)?n:0),0);
    const metres=cm*250,limit=1800,overlay=phase>=1,measured=phase===3,success=measured&&metres<=limit;
    const road=i=>roads[i][0]+' '+roads[i][1]+'cm';
    const actions=[],add=(label,step)=>actions.push({label,step});
    let guide;
    if(first<0){
      guide='登校前に図書館の返却ポストへ。学校まで合計1,800m以内で歩きたい。まず自宅からどの道を使う？';
      add(road(0),1);add(road(1),2);
    }else if(second<0){
      guide='本を返したら、図書館から学校へ。後半の道も選ぼう。';
      add(road(2),3+2*first);add(road(3),4+2*first);add('前半を選び直す',0);
    }else if(!overlay){
      guide='紙の地図で合計'+cm+'cm。出発前に市の工事情報を重ねて、通れる道か確かめよう。';
      add('工事情報を重ねる',step+4);add('後半を選び直す',1+first);
    }else if(second===0){
      guide='Cは工事中で通行止め。図書館から先は別の道に変えよう。';
      add('Dに変更',step+1);add('工事情報を隠す',step-4);
    }else if(phase===1){
      guide='工事区間を避けられた。地図上の合計'+cm+'cmは、実際に歩くと何m？';
      for(const scale of first?[250,500,100]:[100,250,500])
        add(cm*scale+'m',step+(scale===250?8:4));
    }else if(phase===2){
      guide='地図上の1cmは実際の25,000cm、つまり250m。'+cm+'cmなら250mの何倍かな？';
      add('距離を計算し直す',step-4);
    }else if(!success){
      guide='計算は正解！ '+metres+'mだと'+(metres-limit)+'mオーバー。前半を短くしてみよう。';
      add('AをBに変更',10);
    }else{
      guide='返却も登校も完了！ '+cm+' × 250 = '+metres+'m。通行止めを避けて、上限まで'+(limit-metres)+'mの余裕があるね。';
      add('もう一度',0);
    }

    const {put,box,line,label,draw,ink,teal}=this.diagramCanvas('commute');
    const red='#b33328',slate='#496078',navy='#193b55';
    box(0,0,360,216,'#e2ecea','none',12);
    for(let x=18;x<360;x+=36)line(x,31,x,183,'#f9fcfa',4);
    for(let y=46;y<183;y+=30)line(0,y,360,y,'#f9fcfa',4);
    box(4,35,45,36,'#b2ddbb','none',6);
    box(143,145,61,32,'#b2ddbb','none',6);
    box(299,38,51,31,'#bcdfef','none',6);
    box(0,0,360,31,navy,'none',8);
    label(83,22,'縮尺 1：25,000','#fff',16);
    label(261,22,'地図の1cm → 250m','#c1f8e6',16);
    // One printed centimetre spans 60 SVG units. The two sloping ends
    // each run 12 units horizontally, with a 120-unit street in between.
    for(const [i,[name,n]] of roads.entries()){
      const x=i<2?36:180,closed=overlay&&i===2,active=chosen(i);
      const dy=Math.sqrt(((60*n-120)/2)**2-12**2),y=105+(i%2?dy:-dy);
      const stroke=closed?red:active?teal:slate;
      put('polyline',{points:[x+',105',(x+12)+','+y,(x+132)+','+y,(x+144)+',105'].join(' '),
        fill:'none',stroke,strokeWidth:active?7:4,strokeDasharray:closed?'6 4':'none',
        'data-road':name,'data-route-selected':active,'data-closed':closed});
      box(x+33,y-12,78,24,active?stroke:'#fff',stroke,7);
      label(x+72,y+5,road(i),active?'#fff':stroke,15);
    }
    if(overlay){
      box(210,37,84,23,red,'none',5);
      label(252,54,'C 通行止め','#fff',14);
    }
    for(const [x,text] of [[36,'自宅'],[180,'図書館'],[324,'学校']]){
      box(x-31,92,62,26,navy,'none',7);
      label(x,111,text,'#fff',16);
    }
    const distance=first<0?'地図の道を選択':cm+'cm → '+(measured?metres:'？')+'m';
    box(3,184,354,30,'#fff',success?teal:'#aac0c8',7);
    label(94,205,distance,measured&&!success?red:ink,17);
    label(265,205,'上限 '+limit+'m',teal,17);
    const description='縮尺2万5千分の1。1cmは250m。自宅から図書館はAかB、図書館から学校はCかD。'+
      roads.map((_,i)=>road(i)+(chosen(i)?' 選択中':'')).join('、')+'。'+(overlay?'Cは通行止め。':'')+distance+'。上限'+limit+'m。';
    return {title:'通学ルートを設計しよう',guide,visual:draw(216,description),actions};
  }
""";
}
