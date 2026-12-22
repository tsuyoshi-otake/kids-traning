namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string UnitMatchActivityScript = """
  unitMatchActivity(q,step){
    // Try a measuring tool against a familiar object. Associate each tool
    // with an example measurement, independent of the quiz choices.
    const item=['ありの おおきさ','えんぴつの ながさ','プールの たての ながさ','ぎゅうにゅうパックの かさ']
      .findIndex(name=>q.prompt===name+' に あう たんいは？')+1;
    if(!item||step>4)return null;
    const {put,box,line,label,draw,ink,teal,blue,orange}=this.diagramCanvas('unit-match');
    const path=(d,fill,stroke=ink)=>put('path',{d,fill,stroke,strokeWidth:2,strokeLinecap:'round'});
    const names=['','あり','えんぴつ','プール','ぎゅうにゅう'];
    const tools=['','こまかい めもり','ものさし','まきじゃく','ます'];
    const examples=['','5mm','15cm','25m','1L'];
    if(item===1){
      for(const x of [82,103,124])path('M'+x+' 56l-16 22m16-22 15 22','none');
      for(const [cx,r] of [[65,21],[100,14],[131,18]])put('circle',{cx,cy:50,r,fill:ink});
      path('M129 36L139 19M137 36L155 24','none');
      put('circle',{cx:138,cy:46,r:3,fill:'#fff'});
    }else if(item===2){
      box(17,40,119,24,'#ffca63',ink,3);
      path('M136 40L166 52 136 64Z','#f3cba1');
      path('M155 48L166 52 155 56Z',ink);
      line(36,52,134,52,'#dc721f',4);
      box(17,40,18,24,'#ff9074',ink,2);
    }else if(item===3){
      box(19,19,143,65,'#79dafa',blue,5);
      for(const y of [41,63])put('line',{x1:19,x2:162,y1:y,y2:y,stroke:'#fff',strokeWidth:4,strokeDasharray:'8 4'});
      path('M40 30q0-17 12-17v26m5-9q0-17 12-17v26M52 28h17','none');
    }else{
      box(62,30,56,62,'#fff',ink,3);
      path('M62 30l13-17h30l13 17Z','#64b4ec');
      box(75,8,30,7,blue,ink,1);
      path('M90 41Q59 76 90 78Q121 76 90 41Z','#89d6fc',blue);
    }
    label(91,116,names[item],ink,18);
    const exact=item===step;
    box(187,11,163,114,exact?'#d0f5e4':'#fff',exact?teal:'#acd0df',15);
    if(!step)label(268,85,'？',blue,52);
    else{
      if(step===4){
        box(241,26,54,52,'#a5e6ff',ink,3);
        for(let i=1;i<=4;i++)line(241,26+10*i,256,26+10*i);
      }else{
        box(207,39,122,28,'#ffdb88',ink,3);
        const gap=step===1?4:12;
        for(let i=0;i<120;i+=gap)line(211+i,39,211+i,i%24?48:56);
        if(step===3)box(288,23,47,51,'#ff9a4d',ink,13);
      }
      label(268,108,tools[step],ink,18);
    }
    const guide=!step?'どの どうぐで はかろう？':exact?'ぴったり！ たとえば '+examples[item]+' だよ。':
      step===4?'ますは みずの かさを はかるよ。':item===4?'なかに はいる かさを はかりたいね。':
      step>item?'もっと こまかい めもりで はかろう。':'もっと ながい ものを はかれる どうぐは？';
    label(180,162,exact?'ぴったり！':step?'ほかの どうぐも ためそう':'どうぐを えらぼう',exact?teal:orange,20);
    return {title:'どれで はかろう？',launcher:'どうぐゲーム',guide,
      visual:draw(180,names[item]+'。'+tools[step]+'。'+guide),
      actions:tools.slice(1).map((name,i)=>({label:name,step:i+1,selected:step===i+1}))};
  }
""";
}
