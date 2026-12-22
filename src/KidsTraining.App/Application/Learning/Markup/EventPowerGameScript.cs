namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string EventPowerGameScript = """
  eventPowerGame(high,step){
    // The performance keeps the rehearsal settings. Three voltage/power levels
    // combine with two circuit layouts or four durations per performance.
    const span=high?12:6;
    if(!Number.isInteger(step)||step<0||step>=2*span)return null;
    const finale=step>=span,level=step%3,mode=Math.floor((step%span)/3);
    const {put,box,line,label,draw,ink,teal,orange}=this.diagramCanvas(high?'event-energy':'event-current');
    const dot=(cx,cy,r,fill)=>put('circle',{cx,cy,r,fill});
    const path=(d,fill)=>put('path',{d,fill});
    const action=(label,delta,disabled=false)=>({label,step:disabled?step:step+delta,disabled});
    let measured,goal,details,guide,matched,light,actions,reading;
    if(high){
      const watts=100*(level+1),hours=mode+1,wattHours=watts*hours,limit=600;
      const energy=(wattHours/1000).toFixed(2)+'kWh';
      const fixed=finale?watts===300:hours===3;
      matched=fixed&&wattHours===limit;
      reading={wattHours};
      light=watts/300;
      measured=energy;
      goal=finale?'本番　300Wで点灯':'リハ　3時間点灯';
      details=watts+'W × '+hours+'h ＝ '+wattHours+'Wh';
      guide=matched?(finale?'本番成功！ 300Wでは2時間で600Wh。リハーサルと同じ電力量でも点灯時間は短くなる。':
        '3時間のリハーサル成功！ 200Wは0.20kW。3時間で0.60kWhを使い切った。'):
        !fixed?(finale?'本番は300Wで照らす。新たに用意した0.60kWhを使い切る点灯時間を探そう。':
          '3時間のリハーサルを照らそう。電力を調整して0.60kWhをちょうど使い切れるかな？'):
        wattHours>limit?'上限を'+(wattHours-limit)+'Wh超えた。'+(finale?'電力を保って時間を短くしよう。':'3時間のまま電力を下げよう。'):
        'あと'+(limit-wattHours)+'Wh使える。'+(finale?'300Wで何時間延ばせる？':'3時間のまま少し明るくできる？');
      actions=[action('100W減らす',-1,level===0),action('100W増やす',1,level===2),
        action('1時間短縮',-3,mode===0),action('1時間延長',3,mode===3)];
      box(1,106,358,103,'#f4f8ff','#c1d3e5',12);
      label(180,133,details,ink,21);
      // Each cell denotes 100 Wh. The second half shows any excess.
      for(let i=0;i<12;i++)box(13+i*28,145,25,21,
        i>=wattHours/100?'#dce5f0':i<6?'#13a18f':'#e46c42','none',4);
      line(179,140,179,171,ink,2.5);
      label(93,193,'上限 0.60kWh',ink,17);
      const diff=wattHours-limit;
      label(268,193,diff===0?'残り 0Wh':(diff>0?'超過 ':'残り ')+Math.abs(diff)+'Wh',diff>0?orange:teal,17);
    }else{
      // Two identical ideal 10-ohm lamps. The meter tracks total current,
      // but the illustration follows the power of each individual lamp.
      const parallel=mode===1,volts=2*(level+1),resistance=parallel?5:20;
      const current=volts/resistance,target=finale?0.8:0.2;
      reading={current};
      matched=current===target;
      light=((parallel?volts:volts/2)/6)**2;
      measured='全体 '+current.toFixed(1)+'A';
      goal=(finale?'本番':'リハ')+'　目標 '+target+'A';
      const layout=parallel?'並列':'直列';
      details='照明2個は各10Ω。'+layout+'の合成抵抗は'+resistance+'Ω。電圧'+volts+'V';
      guide=matched?(finale?'本番成功！ 4Vで並列なら各0.4A。枝の電流を足すと全体で0.8Aになる。':
        'リハーサル成功！ 直列では同じ0.2Aが両方を流れる。本番では明るくしよう。'):
        !step?'照明2個を各10Ωの抵抗とするモデル。電圧とつなぎ方を変え、全体を0.2Aにしよう。':
        parallel&&!finale?'目標を超えた。電圧を変えずに直列にすると、合成抵抗はどう変わる？':
        !parallel&&finale?'直列では6Vにしても0.3A。電圧を保ってつなぎ方を変えてみよう。':
        (current<target?'目標まであと':'目標より')+Math.abs(current-target).toFixed(1)+'A'+
          (current<target?'。同じ抵抗で電圧を上げてみよう。':'大きい。同じ抵抗で電圧を下げてみよう。');
      actions=[action('電圧を下げる',-1,level===0),action('電圧を上げる',1,level===2),
        {label:'直列',step:step-3*mode,selected:!parallel},{label:'並列',step:step+3*(1-mode),selected:parallel}];
      box(1,106,358,103,'#f4f8ff','#c1d3e5',12);
      const resistor=(x,y)=>{
        box(x-30,y-12,60,24,'#fff4c6',ink,3);
        label(x,y+6,'10Ω',ink,16);
      };
      const top=parallel?126:140;
      line(14,top,172,top);line(14,top,14,188);line(172,top,172,188);
      if(parallel){
        line(14,157,172,157);
        for(const x of [14,172])dot(x,157,4,teal);
        resistor(93,126);resistor(93,157);
      }else{resistor(56,140);resistor(130,140);}
      line(14,188,55,188);line(55,175,55,201,ink,3);
      line(64,181,64,195,ink,4);line(64,188,172,188);
      box(85,174,61,28,'#dceafd','none',6);
      label(115,195,volts+'V',ink,18);
      label(267,130,layout+'の合成抵抗',ink,16);
      label(267,154,parallel?'10 ÷ 2 ＝ 5Ω':'10 ＋ 10 ＝ 20Ω',teal,17);
      label(267,188,volts+'V ÷ '+resistance+'Ω',ink,21);
    }

    // A festival stage and a meter share the same preview in both lessons.
    box(0,0,360,100,'#152448','none',13);
    line(162,12,162,88,'#496089',2);
    path('M5 78L24 65H136L155 78V87H5Z','#4e5184');
    line(6,78,154,78,'#a29de7',2);
    for(const x of [44,116]){
      const color=x===44?'#ffc851':'#6feef6';
      put('path',{d:'M'+(x-7)+' 25h14l26 50h-66Z',fill:color,opacity:0.08+0.64*light});
      box(x-13,10,26,16,'#63759c','none',4);
      line(x-12,25,x+12,25,color,4);
    }
    dot(80,39,7,'#ffd1a8');
    path('M72 31Q78 22 87 32V37L75 34V40H72Z','#ef896d');
    path('M72 48H88L91 61H69Z','#ff7b89');
    for(const sign of [-1,1]){
      line(80+sign*6,49,80+sign*19,matched?36:56,'#ffd1a8',4);
      line(80+sign*5,62,80+sign*9,72,'#c8ccff',5);
      if(matched)for(const x of [24,52]){
        const a=80+sign*x,y=x===24?24:46;
        path('M'+a+' '+y+'l2 5 5 2-5 2-2 5-2-5-5-2 5-2Z','#fff1b5');
      }
    }
    for(let i=0;i<8;i++)dot(17+i*18,89-(i%3)*3,7,'#0c1634');
    label(260,26,goal,'#d6e6ff',17);
    label(260,57,measured,'white',25);
    label(260,85,matched?'✓ 達成':'調整中',matched?'#7af5cd':'#ffd17d',17);
    if(matched&&!finale)actions.push({label:'本番へ',step:step+span});
    return {title:high?'文化祭の照明と電力量':'文化祭の照明と電流',guide,actions,finale,matched,...reading,
      visual:draw(210,goal+'。'+details+'。'+measured+'。'+(matched?'達成':'調整中'))};
  }
""";
}
