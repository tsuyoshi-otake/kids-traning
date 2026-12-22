namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string AuditoriumGameScript = """
  auditoriumGame(step){
    if(!Number.isInteger(step)||step<0||step>=48)return null;
    const second=step>=24,rows=second?6:5,target=second?48:40,first=step%6+1,d=Math.floor(step%24/6);
    const last=first+(rows-1)*d,sum=rows*(first+last)/2,limit=14,wide=last>limit;
    const hit=sum===target&&!wide;
    const actions=[
      {label:'初項 −1',step:step-1,disabled:first===1},{label:'初項 ＋1',step:step+1,disabled:first===6},
      {label:'公差 −1',step:step-6,disabled:!d},{label:'公差 ＋1',step:step+6,disabled:d===3}];
    if(hit)actions.push({label:second?'最初の会場へ':'次の会場へ',step:second?0:24});
    const guide=hit?'客席完成！ 初列と最終列の平均に列数を掛けると、'+rows+' × ('+first+' ＋ '+last+') ÷ 2 ＝ '+sum+' 席。':
      wide?'通路に椅子が出ている。最後の列が14席以下になるように公差か初項を下げよう。':
      'ライブの座席を'+target+'席にしよう。最前列の席数が初項、後ろへ1列ごとに増える席数が公差。'+
        (sum<target?'あと'+(target-sum)+'席。':(sum-target)+'席多い。');
    const {put,box,line,label,draw,ink,orange,teal,blue}=this.diagramCanvas('auditorium');
    box(0,0,360,216,'#172f48','none',12);
    const pitch=11,halfWidth=limit*pitch/2;
    box(146-halfWidth,7,2*halfWidth,26,hit?'#82f1cc':'#ffce87','none',6);
    label(146,26,'STAGE',ink,17);
    for(const x of [146-halfWidth,146+halfWidth])line(x,38,x,206,'#e7a762',2);
    for(let i=0;i<rows;i++){
      const count=first+i*d,y=51+28*i;
      label(17,y+6,count,'white',16);
      for(let j=0;j<count;j++){
        const x=146+pitch*(j-(count-1)/2),ok=Math.abs(x-146)<halfWidth;
        put('rect',{x:x-5,y:y-8,width:10,height:16,rx:3,fill:ok?hit?'#62e1b5':'#98ceff':'#ff8f7f'});
        line(x-3,y+4,x+3,y+4,ink,1.5);
      }
    }
    box(272,8,80,199,'#f6fbff','none',10);
    for(const [i,s] of ['目標',target+'席','合計',sum+'席','上限','14席/列'].entries())
      label(312,33+31*i,s,i===3?(wide||sum>target?orange:hit?teal:ink):i%2?ink:blue,i===5?16:i%2?21:16);
    return {title:'ライブ会場の客席設計',actions,guide,sum,last,hit,
      visual:draw(216,rows+'列。初項'+first+'、公差'+d+'、最終列'+last+'席。上限は1列14席。合計'+sum+'席、目標'+target+'席。')};
  }
""";
}
