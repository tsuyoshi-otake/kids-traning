namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string GardenGameScript = """
  gardenGame(high,step){
    // A design and its planting trial share the same dimensions. The second
    // high-school site reserves the strip beyond 4 m for pedestrians.
    const path=step>=18,trial=step%18>=9,depth=2+step%9,limit=high?(path?4:7):10;
    if(!Number.isInteger(step)||step<0||step>=36||path&&!high||depth>limit)return null;
    const width=high?20-2*depth:12-depth,area=depth*width;
    const target=high?path?48:50:32,matched=area===target;
    const mission=high?'面積を最大に':'目標 32 m²';
    const fence=high?'柵 20 m・3辺':'柵 24 m・4辺';
    const formula=high?'A = x(20 − 2x)':'A = x(12 − x)';
    const guide=!trial?
      high?(path?'通路のため奥行きは4mまで。新しい範囲で面積が最大になる案を探そう。':
        '校舎の壁を1辺に使い、残り3辺に柵を使い切ろう。奥行きを変え、花壇を最も広くしよう。'):
        '中庭の花壇を24mの柵で囲もう。奥行き x を変えて、面積を32m²にしよう。':
      !high?matched?'植え付け成功！ (x−4)(x−8) = 0。縦と横を入れ替えた案も同じ面積になる。':
        '目標より'+Math.abs(area-target)+'m²'+(area<target?'狭い。':'広い。')+' x(12−x) = 32 を満たす長さを探そう。':
      matched?path?'通路を確保できた！ 頂点の x = 5 は範囲外。頂点に一番近い端の x = 4 で48m²になる。':
        '最大の50m²！ A = 50−2(x−5)² だから、頂点の x = 5 で一番広くなる。':
        (depth<5?'もう少し奥行きを伸ばすと':'奥行きを少し短くすると')+'広くなるよ。面積の式を平方完成して、頂点と範囲を比べよう。';
    const actions=trial?[{label:'設計に戻る',step:step-9}]:[
      {label:'奥行き−1m',step:depth===2?step:step-1,disabled:depth===2},
      {label:'奥行き＋1m',step:depth===limit?step:step+1,disabled:depth===limit},
      {label:'この案で植える',step:step+9}];
    if(trial&&matched&&high)actions.push(path?{label:'もう一度',step:0}:{label:'通路を確保する',step:18});

    const {put,box,line,label,draw,ink,teal,orange,blue}=this.diagramCanvas('garden');
    const scale=high?10:11,w=width*scale,h=depth*scale,left=112-w/2,top=high?30:70-h/2;
    const bottom=top+h,right=left+w,success=trial&&matched;
    box(1,1,209,170,'#dcefd7','none',12);
    if(high){
      box(12,4,190,25,'#65788b',ink,3);
      for(const x of [20,39,158,177])box(x,9,13,14,'#ccf3fc',ink,1);
      label(106,22,'校舎の壁','white',16);
      if(path){
        box(2,75,207,65,'#c9d2d8','none');
        line(2,104,209,104,'#f5f9fb',2);
        label(105,129,'通路',ink,17);
      }
    }
    // Each cell is a square metre. Keep the same scale on both axes.
    box(left,top,w,h,success?'#80b878':'#d7ac79','none');
    for(let i=1;i<width;i++)line(left+i*scale,top,left+i*scale,bottom,'#f7d9aa',1);
    for(let i=1;i<depth;i++)line(left,top+i*scale,right,top+i*scale,'#f7d9aa',1);
    if(success)for(let i=0;i<area;i++){
      const cx=left+(i%width+.5)*scale,cy=top+(Math.floor(i/width)+.5)*scale;
      put('circle',{cx,cy,r:3.6,fill:i%3?'#fff0a2':'#ffbfc3'});
      put('circle',{cx,cy,r:1.6,fill:'#b44a29'});
    }
    put('path',{d:'M'+left+' '+top+'v'+h+'h'+w+'v-'+h+(high?'':'Z'),
      stroke:'#74452a',strokeWidth:4,fill:'none'});
    line(left-9,top,left-9,bottom,orange);
    for(const y of [top,bottom])line(left-13,y,left-5,y,orange);
    label(left-21,top+h/2+6,'x',orange,18);
    label(112,bottom+19,'横 '+width+' m',ink,16);
    label(105,164,'2 ≤ x ≤ '+limit,ink,17);

    box(216,1,143,170,'#fffdf6','#9cb9be',11);
    label(287,26,fence,ink,17);
    label(287,54,'x = '+depth+' m',orange,20);
    line(226,67,349,67,'#aac3ca');
    label(287,93,'面積 A',ink,17);
    label(287,124,area+' m²',success?teal:blue,27);
    label(287,157,success?'植え付け完了':mission,teal,17);
    box(1,178,358,37,'#203e5b','none',9);
    label(180,204,formula+' = '+area,'#fff',21);
    const summary=fence+'。奥行きは2mから'+limit+'m。今は奥行き'+depth+'m、横'+width+'m。面積は'+area+'m²。';
    return {title:high?'校舎前の花壇を最大に':'中庭の花壇を設計',guide,actions,depth,width,area,matched,
      visual:draw(216,summary+formula+'。'+(success?'植え付け完了':mission))};
  }
""";
}
