namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string PlaygroundGameScript = """
  playgroundScene(kind,step,success){
    const weighted=!!(step&4);
    const board=this.diagramCanvas(kind),{put,box,label,ink,teal,orange,blue}=board;
    const h=React.createElement;
    box(1,1,358,181,'#d3f2ff','none',14);
    put('path',{d:'M0 119Q54 78 128 121T258 119Q308 82 360 109V173H0Z',fill:'#a5debe'});
    put('path',{d:'M0 142Q77 128 184 139T360 133V178H0Z',fill:'#74c3a2'});
    put('ellipse',{cx:180,cy:151,rx:158,ry:8,fill:'#52ad94'});
    if(success)for(const x of [149,211])
      put('path',{transform:'translate('+x+' 56)',d:'M0 -12L4 -4L12 0L4 4L0 12L-4 4L-12 0L-4 -4Z',fill:'#ffe263',stroke:'#c17b16',strokeWidth:2});
    const toy=cat=>{
      const coat=cat?'#fffbef':'#eaa264',trim=cat?orange:'#733f29';
      const shape=(d,fill,stroke=trim)=>h('path',{d,fill,stroke,strokeWidth:1.8,strokeLinecap:'round'});
      const dot=(cx,cy,r,fill,stroke='none')=>h('circle',{cx,cy,r,fill,stroke,strokeWidth:1.8});
      return h('g',null,
        cat?shape('M-15 -10L-15 -24L-4 -17H4L15 -24V-10Z',coat):dot(-12,-17,6,coat,trim),
        cat?null:dot(12,-17,6,coat,trim),
        shape('M-12 16V9Q-11 -3 0 -3T12 9V16Z',cat?'#f98b57':'#60a8e7',ink),
        dot(-12,13,4,coat,trim),dot(12,13,4,coat,trim),
        cat&&weighted?shape('M-6 15L-4 8H4L6 15Z',ink,ink):null,
        cat&&weighted?dot(0,7,2,'none',ink):null,
        h('ellipse',{cy:-7,rx:16,ry:12,fill:coat,stroke:trim,strokeWidth:2}),
        dot(-6,-8,1.8,ink),dot(6,-8,1.8,ink),dot(-10,-4,2,'#fc9e8e'),dot(10,-4,2,'#fc9e8e'),
        shape('M-3 -4Q0 0 3 -4','none',ink));
    };
    const card=(cat,detail,record)=>{
      const x=cat?270:90,color=cat?orange:blue;
      box(x-84,160,168,52,cat?'#fff3e3':'#f4fbff',color,10);
      label(x,181,detail,color,17);
      label(x,203,record,success?teal:ink,18);
    };
    const weightAction={label:weighted?'100gを外す':'100gを足す',step:step^4};
    return {...board,toy,card,weightAction};
  }
  swingGame(step){
    if(!Number.isInteger(step)||step<0||step>15)return null;
    // The length runs from the axle to the toy's centre. Model a small swing
    // as a simple pendulum, with the same release angle for both riders.
    const length=20+10*(step&3),weighted=!!(step&4),synced=length===40;
    const seconds=cm=>2*Math.PI*Math.sqrt(cm/100/9.8);
    const {put,box,label,line,toy,card,weightAction,draw,blue,orange,ink}=this.playgroundScene('swing',step,synced);
    const h=React.createElement,period=seconds(length),mass=weighted?200:100;
    for(const x of [20,340]){
      line(x,36,x,148,ink,9);
      line(x,36,x,148,'#3ea69d',5);
      box(x-10,143,20,8,'#ffe05b',ink,3);
    }
    box(8,28,344,10,'#48bcb2',ink,5);
    for(const cat of [false,true]){
      const x=cat?270:90,cm=cat?length:40,r=cm*1.8,time=seconds(cm),color=cat?orange:blue;
      label(x,21,cat?'ねこ '+mass+'g':'くま 100g',color,18);
      put('path',{d:'M'+(x-54)+' 38h9m-5 0v'+r+'m-4 0h9',stroke:color,strokeWidth:2,fill:'none'});
      // Remount both swings together on every trial, even when only the mass changes.
      put('g',{key:'swing-'+x+'-'+step,transform:'translate('+x+' 38)'},
        h('g',{className:'kt-swing',style:{animationDuration:time+'s'}},
          h('path',{d:'M-20 '+(r+19)+'L0 0L20 '+(r+19),fill:'none',stroke:ink,strokeWidth:2.5}),
          h('g',{transform:'translate(0 '+r+')'},toy(cat)),
          h('rect',{x:-23,y:r+17,width:46,height:6,rx:3,fill:'#ffc85e',stroke:ink,strokeWidth:2})),
        h('circle',{r:5,fill:'#fff',stroke:ink,strokeWidth:2}));
      card(cat,'長さ '+cm+'cm','1往復 約'+time.toFixed(2)+'秒');
    }
    const guide=synced?(weighted?'ぴったり！ 重さがちがっても、長さが同じなら1往復の時間は同じだね。':
      'そろった！ 長さはそのまま、ねこにおもりを足すとどうなるかな？'):
      step===0?'ねこのブランコを調整して、くまと1往復の時間をそろえよう。':
      'ねこの方が'+(length<40?'早く':'おそく')+'もどるよ。長さを変えて、1往復の時間をくらべよう。';
    return {title:'ブランコのリズムをそろえよう',guide,synced,period,
      visual:draw(216,'くまは100g、長さ40cmで1往復約'+seconds(40).toFixed(2)+'秒。ねこは'+mass+'g、長さ'+length+'cmで1往復約'+period.toFixed(2)+'秒。'),
      actions:[{label:'10cm短く',step:length===20?step:step-1,disabled:length===20},
        {label:'10cm長く',step:length===50?step:step+1,disabled:length===50},
        weightAction,{label:'もう一度ゆらす',step:step^8}]};
  }
  seesawGame(step){
    if(!Number.isInteger(step)||step<0||step>7)return null;
    const position=(step&3)+1,weighted=!!(step&4),mass=weighted?200:100;
    const tilt=Math.sign(mass*position-100*4),angle=tilt*11;
    const {put,line,label,toy,card,weightAction,draw,teal,ink,orange,blue}=this.playgroundScene('seesaw',step,!tilt);
    const h=React.createElement,status=tilt===0?'つり合った！':tilt>0?'右が下':'左が下';
    label(180,24,status,tilt===0?teal:ink,20);
    put('path',{d:'M155 151L177 108H183L205 151Z',fill:'#5ec5c8',stroke:ink,strokeWidth:3});
    put('line',{x1:14,y1:113,x2:346,y2:113,stroke:blue,strokeWidth:2,strokeDasharray:'5 5'});
    const beam='rotate('+angle+' 180 113)';
    put('rect',{x:28,y:103,width:304,height:20,rx:8,fill:'#ffdb82',stroke:ink,strokeWidth:2,transform:beam});
    for(const cat of [false,true]){
      const index=cat?position:4,color=cat?orange:blue;
      for(let i=1;i<=4;i++){
        const x=180+(cat?1:-1)*32*i;
        if(i===index){
          put('g',{transform:beam+' translate('+x+' 82)'},toy(cat),
            h('rect',{x:-20,y:16,width:40,height:6,rx:3,fill:color,stroke:ink,strokeWidth:1.5}));
        }
        put('text',{x,y:119,transform:beam,fontSize:16,fontWeight:900,fill:ink,textAnchor:'middle'},i);
      }
      card(cat,cat?'ねこ '+mass+'g':'くま 100g',(cat?mass:100)+' × '+index+' ＝ '+(cat?mass:100)*index);
    }
    put('circle',{cx:180,cy:113,r:8,fill:'#fff',stroke:ink,strokeWidth:3});
    line(180,122,180,130,ink,2);
    label(180,147,'支点',ink,16);
    const guide=tilt===0?(weighted?'重さがちがっても、重さ×支点からのきょりが同じならつり合うね！':
      'つり合った！ ねこにおもりを足して、もう一度つり合わせよう。'):
      step===0?'ねこの位置や重さを変えて、シーソーを水平にしよう。数字は支点からの目もりだよ。':
      '右にかたむけるはたらきが'+(tilt>0?'強い':'弱い')+'ね。重さと支点からのきょりのかけ算をくらべよう。';
    return {title:'シーソーを水平にしよう',guide,tilt,
      visual:draw(216,'左のくまは100gで支点から4目もり。右のねこは'+mass+'gで'+position+'目もり。'+status),
      actions:[{label:'支点に近づく',step:position===1?step:step-1,disabled:position===1},
        {label:'支点からはなれる',step:position===4?step:step+1,disabled:position===4},
        weightAction]};
  }
""";

    private const string PlaygroundGameStyles = """
<style id="kt-playground">
  @media(prefers-reduced-motion:no-preference){
    .kt-swing{animation-name:kt-swing;animation-timing-function:cubic-bezier(.3642,0,.6358,1);animation-iteration-count:3;animation-fill-mode:both;}
    @keyframes kt-swing{0%,100%{transform:rotate(-12deg)}50%{transform:rotate(12deg)}}
  }
</style>
""";
}
