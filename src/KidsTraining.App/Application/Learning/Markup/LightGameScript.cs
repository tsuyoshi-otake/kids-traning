namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string LightGameScript = """
  lightGame(step){
    if(!Number.isInteger(step)||step<0||step>63)return null;
    // Low two bits select the bridge, bit 2 closes the switch. Keep an
    // observation for each material only after a test with the switch on.
    const materials=[
      {name:'てつの クリップ',short:'てつ',conducts:true},
      {name:'かみ',short:'かみ',conducts:false},
      {name:'アルミはく',short:'アルミ',conducts:true}
    ];
    const bridge=step&3,closed=!!(step&4),record=step>>3,item=materials[bridge-1];
    const seen=materials.map((_,i)=>!!(record&(1<<i))),tested=seen.filter(Boolean).length;
    const lit=closed&&!!item?.conducts;
    const next=(id,on)=>{
      const observations=on&&id?record|(1<<(id-1)):record;
      return id|(on?4:0)|(observations<<3);
    };
    const actions=materials.map((m,i)=>({label:m.name,selected:bridge===i+1,step:next(i+1,closed)}));
    actions.push({label:closed?'スイッチを きる':'スイッチを いれる',step:next(bridge,!closed)},
      {label:'はずす',disabled:!item,step:next(0,closed)});
    const guide=!item?(closed?'すきまが あると つかないね。なにを はさむと つくかな？':
        'ふねを てらそう！ すきまに はさむ ものを えらんで、スイッチを いれよう。'):
      !closed?'スイッチの ところで みちが きれているよ。いれると どうなるかな？':
      !lit?'かわいた かみは でんきを とおさないね。ほかの ものに かえてみよう。':
      tested===3?'ふねを てらせたね！ てつも アルミも でんきを とおして、みちが わに なったよ。':
        'ついた！ '+item.name+'は でんきを とおすね。ほかの ものも ためそう。';

    const {put,box,line,label,draw,ink,teal,orange}=this.diagramCanvas('light');
    const path=(d,fill,stroke='none',strokeWidth=2)=>put('path',{d,fill,stroke,strokeWidth});
    const dot=(cx,cy,r,fill,stroke='none')=>put('circle',{cx,cy,r,fill,stroke,strokeWidth:2});
    // The toy lighthouse and its beam.
    box(1,1,358,83,'#243864','#243864',12);
    path('M298 10a12 12 0 1 0 15 15a15 15 0 0 1-15-15','#ffefb3');
    for(const [x,y] of [[16,24],[89,10],[119,39],[179,17],[213,32],[269,12],[333,32]])dot(x,y,1.7,'#e1f8ff');
    path('M1 61Q42 53 74 62T145 61T218 61T289 61T359 61V72Q359 85 347 85H13Q1 85 1 72Z','#277999');
    for(const x of [102,158,232,313])line(x,73,x+23,73,'#80cde3',2);
    path('M7 76Q31 47 61 60L92 76Z','#579787',ink);
    path('M37 39H61L67 69H31Z','#fff4cd',ink);
    path('M35 50H63L65 58H33Z','#e86048');
    if(lit)path('M49 30L355 5V83Z','#ffe08c');
    box(34,20,30,21,lit?'#fff6b6':'#5e8baf',ink,3);
    dot(49,31,6,lit?'#fff':'#bed5de');
    path('M28 21L49 6L70 21Z','#ff7456',ink);
    line(28,41,70,41,ink,4);
    box(240,43,34,16,lit?'#fff8df':'#adc8db',ink,3);
    box(245,33,8,10,'#ff7957',ink,1);
    for(const x of [249,264])dot(x,51,3,ink);
    path('M221 58H294L282 71H232Z',lit?'#ff724b':'#9085ad',ink);
    line(222,72,296,72,'#c6f3fa',3);
    box(101,16,94,30,lit?'#fff6c6':'#243864',lit?ink:'#a0cbe2',15);
    label(148,38,lit?'ついた！':'くらいね',lit?ink:'#fff',19);

    // Trace one loop through two different lamp contacts, the cell, the
    // switch and the learner's bridge. Both gaps are independently visible.
    const wire=lit?teal:ink;
    path('M43 124H20V174H136M119 124H161M223 124H279V130H295M307 144V174H224','none',wire,4);
    box(109,118,13,12,'#b6c9d2',ink,2);
    box(41,110,72,28,'#ffce6e',ink,5);
    label(55,131,'−',ink,20);
    label(98,131,'＋',ink,19);
    label(77,159,'でんち',ink,16);
    line(161,124,closed?223:214,closed?124:100,'#bf5226',6);
    label(192,148,closed?'オン':'オフ',closed?teal:orange,16);
    if(lit){
      dot(307,110,23,'#ffeda3');
      for(const dx of [-1,1])line(307+23*dx,105,307+30*dx,101,'#f3a719',4);
    }
    dot(307,110,17,lit?'#ffe168':'#d7e8f2',ink);
    path('M300 128V111L304 106L310 113L314 108V128','none',lit?orange:ink);
    box(295,124,24,15,'#adc2cf',ink,4);
    line(297,134,317,129,ink,2);
    box(302,139,10,5,'#657f99',ink,2);
    if(!item){
      put('rect',{x:136,y:161,width:88,height:26,rx:6,stroke:orange,fill:'#fff4e6',strokeWidth:2,strokeDasharray:'4 4'});
      label(180,180,'すきま',orange,16);
    }else if(bridge===1){
      path('M146 164H216A10 10 0 0 1 216 184H143A8 8 0 0 1 143 168H210A5 5 0 0 1 210 178H154','none',ink,4);
    }else if(bridge===2){
      path('M130 162H218L230 174V186H130Z','#fff',ink);
      path('M218 162V174H230Z','#ffd08d',ink);
      for(const y of [171,178])line(150,y,202,y,'#96bfdb',2);
    }else{
      path('M130 162H230V186H130Z','#a0b6c7',ink);
      path('M134 164H153L144 181ZM157 183L178 165L202 175L192 183ZM209 164H226L206 181Z','#edf7ff');
    }
    for(const [x,y] of [[161,124],[223,124],[136,174],[224,174]])dot(x,y,5,'#ffce6e',ink);

    const notes=materials.map((m,i)=>{
      const result=!seen[i]?'？':m.conducts?'ついた':'つかない';
      const text=m.short+' '+result,color=!seen[i]?ink:m.conducts?teal:orange;
      box(3+119*i,194,116,28,!seen[i]?'#fff':m.conducts?'#cefae2':'#ffeedb',color,8);
      label(61+119*i,214,text,color,16);
      return text;
    });
    const description='スイッチは '+(closed?'オン':'オフ')+'。'+(item?item.name:'すきま')+'。あかりは '+
      (lit?'ついた':'きえている')+'。しらべた けっかは '+notes.join('、')+'。';
    return {title:'とうだいの あかり',guide,visual:draw(225,description),actions,lit,tested};
  }
""";
}
