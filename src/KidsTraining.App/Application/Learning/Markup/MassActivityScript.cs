namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // One step is a 100 g weight. The two pans keep the given quantities
    // separate from the learner's weights, including the empty basket.
    private const string MassActivityScript = """
  massActivity(q,step){
    if(q.grade!==3||!Number.isInteger(step)||step<0||step>100)return null;
    const basket=q.subtype==='mass-net',books=q.subtype==='mass-room';
    let goal,load=0,leftText,loadText='';
    if(basket||books){
      const {whole,first}=q.visual||{};
      const total=(books?/^([2-5])kg$/:/^(1[1-8]00)g$/).exec(whole);
      const given=(books?/^([1-7]00)g ＋ ([2-8]00)g$/:/^かご ([1-4]00)g$/).exec(first);
      if(!total||!given)return null;
      goal=Number(total[1])*(books?1000:1);
      load=Number(given[1])+Number(given[2]||0);
      leftText=whole;
      loadText=books?'ほん '+first:'かご '+given[1]+'g';
    }else{
      const expr=this.measureExpression(q);
      if(!expr||expr.op&&expr.op!=='+')return null;
      const grams=value=>{
        const match=/^(?:([1-9])kg)?(?:([1-9]00)g)?$/.exec(value);
        return match&&value?Number(match[1]||0)*1000+Number(match[2]||0):NaN;
      };
      goal=grams(expr.left)+(expr.op?grams(expr.right):0);
      leftText=expr.op?expr.left+' ＋ '+expr.right:expr.left;
    }
    if(!(goal>load&&goal<=9900))return null;

    const {put,box,line,label,draw,ink,teal,blue,orange}=this.diagramCanvas('mass-balance');
    // More weight lowers that pan. Limit the displacement like a physical
    // stop and keep both ends the same distance from the pivot.
    const added=step*100,diff=goal-load-added,drop=24*diff/(Math.abs(diff)+300);
    const arm=Math.sqrt(102**2-drop**2),lx=180-arm,rx=180+arm,ly=149+drop,ry=149-drop;
    const balance=diff>0?'light':diff<0?'heavy':'level',color=diff>0?blue:diff<0?orange:teal;
    const crate=!basket&&!books&&goal>=2000;
    const leftName=books?'はこの げんかい':basket?'かごと みかん':crate?'はこいり みかん':'みかん';
    label(78,21,leftName,ink,17);
    label(78,46,leftText,ink,leftText.length>9?17:21);
    label(282,21,'のせた おもり',ink,17);
    label(282,46,added+'g',color,22);
    put('ellipse',{cx:180,cy:188,rx:145,ry:6,fill:'#cde6e8'});
    put('path',{d:'M152 185L173 130Q180 117 187 130L208 185Z',fill:'#47b9a6',stroke:ink,strokeWidth:3});
    box(145,181,70,10,'#1d9287',ink,5);
    put('line',{'data-balance':balance,x1:lx,y1:ly,x2:rx,y2:ry,stroke:ink,strokeWidth:8,strokeLinecap:'round'});
    const dot=(cx,cy,r,fill,stroke=ink)=>put('circle',{cx,cy,r,fill,stroke,strokeWidth:2});
    dot(180,149,9,'#ffd15a');
    for(const [x,y] of [[lx,ly],[rx,ry]]){
      line(x,y,x,y-14,ink,6);
      dot(x,y,5,'#fff');
      box(x-63,y-19,126,10,'#ffc865',ink,5);
    }
    const drawBasket=(x,y)=>{
      put('g',{transform:'translate('+x+' '+y+')'},
        React.createElement('path',{d:'M-23 -21H23L18 0H-18Z',fill:'#f6bd6a',stroke:'#79451a',strokeWidth:2}),
        React.createElement('path',{d:'M-21 -14H21M-19 -7H19M-10 -21L-8 0M0 -21V0M10 -21L8 0',stroke:'#b47734',strokeWidth:2}));
    };
    if(books){
      box(lx-14,ly-68,28,22,'none',ink,9);
      box(lx-37,ly-57,74,38,'#5475a4',ink,8);
      label(lx,ly-31,leftText,'#fff');
      for(const i of [0,1]){
        const x=rx-54+3*i,y=ry-33-i*14;
        box(x,y,37,13,i?'#ff947f':'#3ebea8',ink,3);
        line(x+7,y+6,x+35,y+6,'#fff',5);
      }
    }else{
      const r=basket?8:13;
      for(const [i,j] of [[-1,1],[1,1],[-2,0],[0,0],[2,0]]){
        const x=lx+i*r,y=ly-19-r*(1+j*1.65)-(basket?17:crate?12:0);
        dot(x,y,r,'#ff9b30','#9c4b12');
        dot(x-3,y-3,1,'#ffdf8d','#ffdf8d');
        put('ellipse',{cx:x+3,cy:y-r,rx:5,ry:2.5,fill:'#228053'});
      }
      if(basket){drawBasket(lx,ly-19);drawBasket(rx-37,ry-19);}
      if(crate){
        box(lx-47,ly-55,94,36,'#e0ac68','#864b1e',3);
        line(lx-45,ly-37,lx+45,ly-37,'#a66937',2);
        box(lx-20,ly-49,40,23,'#fff9d6','#a66937',3);
        dot(lx,ly-37,7,'#ff9423','#be6011');
      }
    }
    if(load)label(279,211,loadText,ink,15);
    const start=rx+(load?-10:-35);
    put('g',{'data-mass-grams':added},...Array.from({length:step},(_,i)=>
      React.createElement('rect',{key:i,x:start+i%10*7,y:ry-25-Math.floor(i/10)*6,
        width:6,height:5,rx:1,fill:i%10<5?'#246195':'#138378'})));
    if(!diff){
      dot(180,84,19,'#178269','#0b5e56');
      put('path',{d:'M171 84l6 6 12-13',stroke:'white',strokeWidth:4,strokeLinecap:'round',fill:'none'});
    }
    const guide=diff>0?'みぎが かるいよ。おもりを のせよう。':
      diff<0?'みぎが おもいよ。おもりを へらそう。':'ぴったり！ 100gの おもり 10こで 1kgだよ。';
    const description='ひだりは '+leftName+' '+leftText+'。みぎは '+(load?loadText+'と ':'')+'おもり '+added+'g。'+guide;
    const actions=[1,5,-1,-5].map(n=>({label:(n>0?'＋':'−')+Math.abs(n)*100+'g',
      step:step+n,disabled:step+n<0||step+n>100}));
    return {title:books?'ほんを つめよう':'やおやさんの はかり',launcher:'はかりゲーム',
      visual:draw(load?220:200,description),guide,actions};
  }
""";
}
