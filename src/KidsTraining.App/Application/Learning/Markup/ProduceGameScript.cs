namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ProduceGameScript = """
  produceGame(step){
    // Two orders on the same map. A detour can be undone without losing
    // the first delivery. The river has a rail bridge but no road bridge.
    const far=step>=10,phase=step%10,base=far?10:0;
    if(!Number.isInteger(step)||step<0||step>18||phase===9||!far&&[1,2,7].includes(phase))return null;
    const target=far?'とおくの みせ':'ちかくの みせ';
    const atShop=phase>=3&&phase<=5,done=phase===5;
    const tag=done?'あおばむら':phase===4?'100えん':'？';
    const actions=[],act=(label,n)=>actions.push({label,step:n});
    let guide;
    if(phase===0||phase===6){
      guide=phase===6?'はたけに せんろは ないよ。まずは トラックを つかおう。':
        'あおばむらの トマトを '+target+'へ！ '+(far?'かわを わたれるのは どの のりものかな？':'みちを たどって はこぼう。');
      act('みせへ トラック',far?18:3);
      act('えきへ トラック',far?11:8);
      if(!phase)act('かもつれっしゃ',base+6);
    }else if(phase===8){
      guide=far?'ここは ちかくの みせ。とおくの みせは かわの むこうだよ。':
        'ここは えき。ちかくの みせへは、はたけから まっすぐ いけるよ。';
      act('はたけに もどる',base);
    }else if(phase===1||phase===7){
      guide=phase===7?'かわを わたる みちが ないよ。はしの せんろを みてみよう。':
        'えきに ついた！ かわの むこうへ トマトを はこぼう。';
      act('かもつれっしゃ',12);
      if(phase===1)act('みせへ トラック',17);
    }else if(phase===2){
      guide='かわを わたったよ！ せんろは ここまで。みせの まえまで はこぼう。';
      act('みせへ トラック',13);
      act('れっしゃで もどる',11);
    }else if(!done){
      guide=phase===4?'ねだんは わかったよ。とれた ばしょを しらせる ふだに かえよう。':
        'とどいた！「どこで とれたの？」おきゃくさんに わかるように ふだを つけよう。';
      if(phase===3)act('ねだんの ふだ',base+4);
      act('さんちの ふだ',base+5);
    }else{
      guide=far?'どちらの みせにも とどいた！ れっしゃと トラックを つないで はこべたね。':
        '「あおばむらで とれたんだね！」さんちは、やさいが とれた ばしょだよ。';
      act(far?'もう いちど':'つぎの おみせへ',far?0:10);
    }

    const {put,box,line,label,draw,ink,teal,orange}=this.diagramCanvas('produce');
    const path=(d,fill,stroke='none',strokeWidth=2)=>put('path',{d,fill,stroke,strokeWidth});
    const dot=(cx,cy,r,fill,stroke='none')=>put('circle',{cx,cy,r,fill,stroke,strokeWidth:1.6});
    const tomato=(x,y)=>{
      dot(x,y,7,'#fa5b45','#ac361f');
      path('M'+x+' '+(y-4)+'l-6 -3 5 0 1 -4 2 4 5 0 -5 3Z','#237245');
      dot(x-3,y-1,1.5,'#ffe2c1');
    };
    box(1,1,358,212,'#dcf3c9','none',12);
    path('M158 0C184 60 130 68 157 114S156 172 147 214H200C213 185 227 152 204 111S229 42 205 0Z','#72ccea');
    for(const [x,y] of [[176,17],[161,75],[180,110],[178,181],[166,199]])
      path('M'+x+' '+y+'q6 -6 12 0t12 0','none','#dbf8ff',2.5);
    for(const x of [53,307]){
      const route='M'+x+' 61V147H'+(x===53?119:241);
      path(route,'none','#fffaf1',22);
      path(route,'none','#9b978b',16);
      put('path',{d:route,fill:'none',stroke:'#fff',strokeWidth:2,strokeDasharray:'6 5'});
    }
    box(120,133,120,28,'#f4ca84',ink,3);
    for(let x=126;x<241;x+=11)line(x,136,x,158,'#925830',5);
    for(const y of [141,153])line(118,y,242,y,ink,3);
    for(const x of [119,241]){
      box(x-23,91,46,30,'#fff6d6',ink,3);
      path('M'+(x-27)+' 98l8 -12h38l8 12Z','#338ab0',ink);
      label(x,116,'えき',ink,16);
    }
    for(const x of [53,307]){
      const distant=x===307,active=distant===far;
      const stocked=distant?far&&done:far||done;
      box(x-51,2,102,24,active?'#ffde77':'white',active?orange:teal,10);
      label(x,20,distant?'とおくの みせ':'ちかくの みせ',ink,15);
      box(x-31,35,62,37,'#fff5df',ink,3);
      box(x-22,46,44,20,'#b6e3eb',ink,2);
      for(let i=0;i<7;i++)box(x-35+i*10,31,10,13,i%2?'#fff8d6':distant?'#478ed7':'#fc785c','none',3);
      if(stocked)for(const offset of [-14,0,14])tomato(x+offset,58);
    }
    if(atShop){
      box(111,20,138,61,'white',done?teal:orange,10);
      label(180,43,done?'さんち':phase===4?'ねだん':'みせの ふだ',ink,16);
      label(180,69,tag,done?teal:orange,20);
    }
    box(8,162,90,26,'#bc8451','#865632',8);
    for(const x of [21,42,63,84])tomato(x,175);
    label(53,207,'あおばむら',ink,17);
    label(178,191,'かわ',ink,16);
    for(const [cx,cy] of [[270,176],[299,187],[331,173]]){
      line(cx,cy,cx,cy+18,'#976138',5);
      dot(cx,cy,12,'#72c982',teal);
      dot(cx-3,cy-4,4,'#a7ed90');
    }

    const localStop=phase===8&&far,west=phase===1||phase===7||phase===8&&!far;
    const rail=phase===2,x=west?119:rail?241:atShop&&far?307:53,y=atShop||localStop?99:147;
    box(x-28,y-15,36,16,'#f7bc5e',ink,3);
    if(!done)for(const dx of [-18,-3])tomato(x+dx,y-14);
    box(x+7,y-24,20,25,rail?'#445fa1':'#ffbe41',ink,4);
    box(x+12,y-19,14,9,'#eefbff',ink,2);
    if(rail)line(x+4,y-25,x+30,y-25,ink,4);
    line(x-28,y+1,x+28,y+1,ink,3);
    for(const dx of rail?[-20,-8,8,20]:[-18,17]){
      dot(x+dx,y+4,5,ink);
      dot(x+dx,y+4,2,'white');
    }
    const location=atShop?target:localStop?'ちかくの みせ':west?'てまえの えき':rail?'むこうの えき':'あおばむらの はたけ';
    const description='とどけさきは '+target+'。いまは '+location+'。はたけから ちかくの みせと えきまで みちが ある。'+
      'かわを わたるのは せんろだけ。むこうの えきから とおくの みせまでは みち。'+(atShop?'みせの ふだは '+tag+'。':'');
    return {title:'トマトを はこぼう　'+(far?2:1)+' / 2',guide,visual:draw(215,description),actions};
  }
""";
}
