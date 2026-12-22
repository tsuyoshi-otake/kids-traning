namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string KayakGameScript = """
  kayakGame(step){
    // Keep the order of the arrows. Opposite strokes cancel, leaving
    // 1 + 4 + 12 + 36 paths of at most three strokes for each buoy.
    const moves=[['＋a',2,1],['−a',-2,-1],['＋b',-1,2],['−b',1,-2]];
    const paths=[''];
    for(const prefix of paths){
      if(prefix.length===3)break;
      for(let i=0;i<moves.length;i++)if(!prefix.endsWith(String(i^1)))paths.push(prefix+i);
    }
    if(!Number.isInteger(step)||step<0||step>=2*paths.length)return null;
    const base=step>=paths.length?paths.length:0,buoy=base?2:1;
    const path=paths[step-base],strokes=path.length,[tx,ty]=base?[4,-3]:[3,4];
    const back=base+paths.indexOf(path.slice(0,-1));
    const actions=moves.map(([label],i)=>({
      label,disabled:strokes===3,
      step:strokes===3?step:path.endsWith(String(i^1))?back:base+paths.indexOf(path+i)
    }));
    actions.push({label:'1手戻す',step:back,disabled:!strokes});

    const {put,box,line,label,draw,ink,teal}=this.diagramCanvas('kayak');
    const h=React.createElement,colors=['#164eb3','#793bb0'],scale=14;
    const X=x=>105+x*scale,Y=y=>105-y*scale;
    box(1,1,208,208,'#c7f0f4','#4ca7b6',12);
    put('path',{d:'M2 52Q12 47 15 31T38 17Q53 15 53 2H14Q2 2 2 14Z M208 156Q190 161 188 177T165 193L151 208H196Q208 208 208 196Z',
      fill:'#93cf9e',stroke:'#ffdf9d',strokeWidth:4});
    for(const [x,y] of [[20,76],[153,15],[41,173],[162,181],[185,78]]){
      put('path',{d:'M'+x+' '+y+'q4 4 8 0t8 0m-12 5q4 4 8 0',fill:'none',stroke:'#fff',strokeWidth:2});
    }
    for(let i=-6;i<=6;i++){
      const color=i?'#86cad6':'#38687e',width=i?0.8:1.8;
      line(X(-6),Y(i),X(6),Y(i),color,width);
      line(X(i),Y(-6),X(i),Y(6),color,width);
    }
    put('path',{d:'M188 101L198 105L188 109Z M101 22L105 12L109 22Z',fill:ink});
    label(196,96,'x',ink,14);
    label(116,18,'y',ink,14);
    for(const i of [-3,3]){
      label(X(i),119,i,ink,13);
      label(94,Y(i)+5,i,ink,13);
    }
    put('circle',{cx:X(0),cy:Y(0),r:4,fill:ink});
    put('circle',{cx:X(tx),cy:Y(ty),r:11,fill:'#fff',stroke:'#b34a10',strokeWidth:2});
    put('circle',{cx:X(tx),cy:Y(ty),r:7.5,fill:'#88d9e4',stroke:'#ed501d',strokeWidth:6,strokeDasharray:'6 5.78'});
    let x=0,y=0,a=0,b=0,heading=-27;
    for(const digit of path){
      const i=Number(digit),[,dx,dy]=moves[i],color=colors[i>>1];
      heading=Math.atan2(-dy,dx)*180/Math.PI;
      // The arrowhead sits just behind the bow so it stays visible at the endpoint.
      put('g',{transform:'translate('+X(x)+' '+Y(y)+') rotate('+heading+')'},
        h('line',{x1:0,y1:0,x2:scale*Math.hypot(dx,dy),y2:0,stroke:color,strokeWidth:3.6}),
        h('path',{d:'M10 -6L21 0L10 6Z',fill:color}));
      x+=dx;y+=dy;
      if(i<2)a+=i===0?1:-1;
      else b+=i===2?1:-1;
    }
    const reached=x===tx&&y===ty;
    if(reached){
      actions.push({label:base?'もう一周':'次のブイへ',step:base?0:paths.length});
      put('circle',{cx:X(x),cy:Y(y),r:16,fill:'none',stroke:teal,strokeDasharray:'3 4',strokeWidth:3});
    }
    put('g',{transform:'translate('+X(x)+' '+Y(y)+') rotate('+heading+')'},
      h('path',{d:'M-11 0Q-3 -11 13 0Q-3 11 -11 0Z',fill:'#ffbf32',stroke:ink,strokeWidth:1.6}),
      h('path',{d:'M-5 -8L5 8',stroke:ink,strokeWidth:2.5,strokeLinecap:'round'}),
      h('circle',{r:3,fill:'#fff',stroke:ink,strokeWidth:2}));
    const coord=(u,v)=>'('+u+', '+v+')';
    const term=(n,name,first)=>!n?'':(n<0?'−':first?'':'＋')+(Math.abs(n)===1?'':Math.abs(n))+name;
    const sum=term(a,'a',true)+term(b,'b',!a)||'0';
    box(216,1,143,55,reached?teal:ink,'none',10);
    label(287,21,(reached?'到着！':'ブイ ')+buoy+' / 2','#fff',16);
    label(287,46,coord(tx,ty),'#ffe8a2',22);
    box(216,60,143,57,'#fff','#c2dce6',10);
    label(287,82,'a ＝ (2, 1)',colors[0],18);
    label(287,107,'b ＝ (−1, 2)',colors[1],18);
    box(216,121,143,88,reached?'#d9f9ec':'#fff',reached?teal:'#91b4c8',10);
    label(287,143,'現在地　'+strokes+' / 3手',ink,15);
    label(287,170,sum,ink,21);
    label(287,197,coord(x,y),teal,21);
    const guide=reached?(base?'両方に到着！ ':'到着！ ')+sum+' ＝ '+coord(x,y)+'。'+
      (base?'bを引くと、bと逆向きに進むよ。':'こぐ順番を変えても、ベクトルの和は同じだよ。'):
      !strokes?'原点から3手でブイを目指そう。1マスは1。「−」は矢印の逆向きにこぐよ。':
      'ブイまでの差は '+coord(tx-x,ty-y)+'。'+(strokes===3?'1手戻して、別の向きを試そう。':
        '次の矢印をカヤックの位置からつなごう。逆向きにこぐと直前の1手が消えるよ。');
    const description='ブイ'+buoy+'は'+coord(tx,ty)+'。aは(2, 1)、bは(−1, 2)。'+
      (strokes?[...path].map(i=>moves[i][0]).join('、')+'で'+sum+'。':'')+'現在地は'+coord(x,y)+'。';
    return {title:'カヤックでブイを目指そう',guide,visual:draw(210,description),actions,reached,buoy,x,y,strokes};
  }
""";
}
