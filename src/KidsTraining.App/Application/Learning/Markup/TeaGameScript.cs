namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string TeaGameScript = """
  teaGame(step){
    if(!Number.isInteger(step)||step<0||step>31)return null;
    // The water absorbs all the energy from an ideal 420 W heater.
    const second=step>=16,seconds=10*(step&7),run=!!(step&8),mass=second?200:100;
    const energy=420*seconds,rise=energy/(mass*4.2),temp=20+(run?rise:0),ready=temp===50;
    const actions=run?[{label:'時間を調整',step:step-8}]:[
      {label:'−10秒',step:step-1,disabled:!seconds},{label:'＋10秒',step:step+1,disabled:seconds===70},
      {label:'加熱する',step:step+8,disabled:!seconds}];
    if(ready)actions.push({label:second?'1杯分に戻す':'2杯分に挑戦',step:second?0:16});
    const guide=!run?'20℃の水を50℃にしよう。比熱は4.2 J/(g·K)。毎秒420 Jがすべて水に伝わり、容器や周囲への熱移動はないものとする。':
      ready?'50℃に到達！ '+mass+' × 4.2 × 30 ＝ '+energy+' J。'+(second?'水が2倍になると、同じ温度上昇には2倍の熱量が必要だ。':'2杯分にすると時間はどう変わる？'):
      '温度上昇は '+energy+' ÷ ('+mass+' × 4.2) ＝ '+rise+' K。目標より'+Math.abs(50-temp)+'℃'+(temp>50?'高い。時間を短くしよう。':'低い。時間を延ばそう。');
    const {put,box,label,line,draw,ink,orange,teal,blue}=this.diagramCanvas('tea');
    box(0,0,360,216,'#e7f3fb','none',12);
    box(8,8,344,33,'#203b57','none',7);
    label(74,31,'給湯 420 W','#fff',17);label(260,31,'目標 50℃','#ffdf89',18);
    put('path',{d:'M122 76h10q23 0 23 27t-23 27h-10',fill:'none',stroke:ink,strokeWidth:9});
    box(25,60,100,117,'#fff',ink,10);
    const level=mass/2;
    box(29,173-level,92,level,temp>50?'#ffbc89':ready?'#8ae1c2':'#9fdafb','none',6);
    label(75,155,mass+'g',ink,18);
    box(14,179,123,28,run?orange:ink,'none',6);
    label(75,199,seconds+'秒','white',17);
    box(182,59,14,130,'white',ink,7);
    box(185,186-temp*1.25,8,temp*1.25,ready?teal:orange,'none',4);
    put('circle',{cx:189,cy:189,r:10,fill:ready?teal:orange,stroke:ink,strokeWidth:2});
    line(166,123.5,208,123.5,teal,2);
    label(279,86,temp+'℃',ready?teal:ink,29);
    label(279,119,run?'＋'+rise+' K':'加熱前',blue,18);
    label(279,163,run?'吸収した熱量':'予定の熱量',ink,15);
    label(279,190,energy+' J',ink,19);
    return {title:'カフェの給湯タイマー',guide,actions,temp,energy,ready,
      visual:draw(216,'水'+mass+'g、現在'+temp+'℃。設定'+seconds+'秒で'+energy+'J。目標50℃。')};
  }
""";
}
