namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // The bank provides measurements, never executable markup. Placement and quiz
    // share the unworked drawing. Answer-only labels are added after submission.
    private const string UpperMathDiagramScript = """
  upperRetryHint(q,misses){
    if(!Array.isArray(q?.diagram?.values))return '';
    const {kind,values:[a,b,c]}=q.diagram;
    const hints={
      triangulate:['しるしのある点から対角線を引いてみよう。','となりには引けないよ。三角形は何こかな？'],
      cylinderVolume:['下の円の半径は何cmかな？','円の面積に高さをかけよう。'],
      decimalAbacus:['はりに近づけたたまだけを数えよう。','一の位の右では、下のたま1こが0.1だよ。'],
      area:['1れつに何ますあるかな？','同じれつがいくつあるか、かけてみよう。'],
      squareUnits:['もとにする正方形の1辺の長さをそろえよう。','たてと横の両方を同じ単位に直したかな？'],
      capacity:[c?'水の入った部分のたて、横、深さを見よう。':'どの単位から、どの単位に直すのかな？',
        c?'水の体積を求めてから、Lに直そう。':b===1000?'1L分の体積がいくつ入るかな？':b?'1本分の体積を求めてから合わせよう。':'1Lは1辺10cmの立方体に入る量だよ。'],
      scale:['もとの図の長さと、何倍にするかを見よう。','拡大図ではもとより長く、縮図では短くなるね。'],
      polygonArea:['高さはどの線かな？ 直角のしるしを見よう。',a===c?'左の三角形を右へ動かすと何の形？':'同じ形を2つ合わせてから、半分にしよう。'],
      diamondArea:['2本の対角線を見よう。','まわりの長方形の何分のいくつかな？'],
      volume:['下の面に、立方体が何こならぶかな？','下の面と同じものが何だんあるかな？'],
      base:['下の面の広さはどれかな？','高さ1cmの分が何だんあるかな？'],
      circle:[q.prompt.includes('まわり')?'円を1周する長さを考えよう。':'半径の長さをたしかめよう。',q.prompt.includes('まわり')?'直径の何倍になるかな？':'半径を1辺とする正方形の面積は？'],
      sum:[b===q.diagram.values[3]?'同じ大きさの1ますが何こ？':'上下のますの大きさをそろえよう。','分母をそろえたら、分子をたそう。'],
      difference:['同じ大きさのますに分けよう。','分母をそろえたら、分子をひこう。'],
      product:['たてと横にいくつずつ分けたかな？','色が重なるところは、全部の何ます分かな？'],
      quotient:['わる数は左右どちらかな？','わる数の分子と分母を入れかえてかけよう。'],
      ratio:['両方の数をわれる数は？','両方を同じ数でわってみよう。'],
      speed:['何時間分の道のりかな？','1時間で進む道のりを考えよう。'],
      percent:['帯全体が100%だよ。','1ます分の大きさを考えよう。'],
      proportion:['xが1のとき、yはいくつ？','yをxでわった数に注目しよう。'],
      inverse:['xが大きくなると、yはどうなる？','同じ列のxとyをかけてみよう。'],
      cases:['最初の1人を決めると、次はだれを選べる？',a?'ABとBAでは1番の人は同じかな？':'ABとBAは同じ組かな？']
    };
    const hint=hints[kind]?.[misses-1];
    return hint?hint+'　':'';
  }
  upperMathDiagram(q,worked){
    const {kind,values}=q.diagram;
    // A restored checkpoint may have a missing or malformed measurement list.
    if(!Array.isArray(values)||values.length>5||!values.every(n=>Number.isInteger(n)&&n>=0&&n<=2500))return null;
    const [a,b,c,d,unit]=values;
    const boxDetail=a===1&&['box','vertices','edges'].includes(kind);
    if(!boxDetail&&['box','vertices','edges'].includes(kind))return this.shapeDiagram({figureKind:kind},worked);
    if(kind==='circle')return this.shapeDiagram({figureKind:'circle',radius:b?undefined:a,diameter:b?a*2:undefined},worked);

    const e=React.createElement,parts=[],ink='#204665',teal='#106e70',orange='#af461b',mint='#b5ece3',gold='#ffcf79',pale='#edf6ff';
    const add=(tag,props,...children)=>parts.push(e(tag,props,...children));
    const line=(x1,y1,x2,y2,stroke=ink,strokeWidth=3,dash)=>add('line',{x1,y1,x2,y2,stroke,strokeWidth,strokeDasharray:dash});
    const dot=(cx,cy,fill=orange)=>add('circle',{cx,cy,r:5,fill,stroke:'#fff',strokeWidth:1.5});
    const polygon=(points,fill=mint,stroke=ink)=>add('polygon',{points,fill,stroke,strokeWidth:3});
    const rect=(x,y,width,height,fill,stroke=ink)=>add('rect',{x,y,width,height,fill,stroke,strokeWidth:2});
    const text=(x,y,value,fill=ink,size=18)=>add('text',{x,y,textAnchor:'middle',fill,fontSize:size,fontWeight:900,
      stroke:'#fff',strokeWidth:4,paintOrder:'stroke'},value);
    const finish=description=>e('svg',{viewBox:'0 0 320 180',role:'img','aria-label':description,
      'data-diagram':kind,strokeLinecap:'round',strokeLinejoin:'round',focusable:'false'},...parts);
    const bar=(y,total,count,fill,x=82,width=222)=>{
      if(!Number.isInteger(total)||total<1||total>100)return;
      for(let i=0;i<total;i++)rect(x+i*width/total,y,width/total,34,i<count?fill:'#fff',ink);
    };

    if(kind==='area'){
      const step=Math.min(205/b,115/a),w=b*step,h=a*step;
      const x=170-w/2,y=89-h/2;
      rect(x,y,w,h,mint);
      if(worked)rect(x,y,w,step,gold);
      for(let i=1;i<a;i++)line(x,y+step*i,x+w,y+step*i,teal,1.4);
      for(let i=1;i<b;i++)line(x+step*i,y,x+step*i,y+h,teal,1.4);
      text(x-30,95,a+'cm');text(170,y+h+23,b+'cm');
      return finish('1cmのます。たて'+a+'列、横'+b+'列。');
    }
    if(kind==='squareUnits'){
      // One square is the reference. When converting back, its count is unknown.
      const forward=a===1||c===1,large=b===100?'m':'km',small=b===100?'cm':'m';
      const side=worked?b+small:'1'+large,total=a*b*b+small+'²',amount=a+large+'²';
      const count=worked||forward?a:'？';
      rect(88,33,101,101,mint);
      text(138,22,side);text(49,90,side);
      text(138,90,worked?b*b+small+'²':'1'+large+'²',ink,17);
      if(a>1)text(247,92,'× '+count,orange,23);
      const from=forward?amount:total,to=forward?total:amount,target=forward?small:large;
      text(160,165,from+' ＝ '+(worked?to:'？'+target+'²'),teal,20);
      return finish('1辺が'+side+'の正方形。'+from+'を'+target+'²に直す。'+(worked?to:''));
    }
    if(kind==='turn'){
      if(a===360)add('circle',{cx:159,cy:90,r:63,fill:pale,stroke:teal,strokeWidth:5});
      if(a===180)add('path',{d:'M56 122 A104 104 0 0 1 264 122',fill:mint,stroke:teal,strokeWidth:4});
      if(a===90){line(113,25,113,132);line(113,132,225,132);rect(113,110,22,22,gold);}
      if(a===180)line(38,122,282,122);
      if(a===360){line(159,90,222,90);polygon('221,90 211,105 231,105',gold,ink);}
      if(worked&&a!==90){
        if(a===180)line(160,122,160,18,orange,3,'6 5');
        else{line(159,27,159,153,orange,3,'6 5');line(96,90,222,90,orange,3,'6 5');}
      }
      if(worked)text(160,a===360?98:90,a+'°',orange,22);
      return finish(a===90?'正方形のかど':a===180?'一直線まで回る':'1回転');
    }
    if(['parallel','trapezoid','rhombus','rotation'].includes(kind)){
      if(kind==='rhombus'){
        polygon('160,17 275,90 160,163 45,90');
        if(worked&&b===1){
          line(45,90,160,17,orange,6);line(160,163,275,90,orange,6);
          line(160,17,275,90,teal,6);line(45,90,160,163,teal,6);
        }else if(worked)for(const x of [102.5,217.5])for(const y of [53.5,126.5]){
          const slope=(x-160)*(y-90)>0?-1:1;
          line(x-5,y+8*slope,x+5,y-8*slope,orange,4);
        }
        if(a)text(239,41,a+'cm');
        return finish('上下、左右が向かい合う四角形。'+(a?'1辺が'+a+'cm。':'')+(worked&&b?'向かい合う辺は同じ色。':''));
      }
      const trapezoid=kind==='trapezoid',r=trapezoid?221:277;
      polygon('104,34 '+r+',34 216,146 43,146');
      if(kind==='rotation'){
        if(a){
          // The long diagonal passes through the centre, splitting it in two.
          line(43,146,277,34,ink,3,'6 5');
          line(43,146,160,90,teal,4);
          if(worked)line(160,90,277,34,orange,4);
          dot(43,146);dot(277,34);dot(160,90,ink);
          const half=b===1?a:a/2;
          text(94,105,b===1||worked?half+'cm':'？',teal);
          text(230,85,worked?half+'cm':'？',orange);
          text(160,171,'全体 '+(b===2||worked?half*2+'cm':'？'));
          return finish('向かい合う頂点を結ぶ線分。'+(b===1?'頂点から中心まで':'全体が')+a+'cm。');
        }
        if(worked){line(43,146,277,34,orange,3,'7 5');line(104,34,216,146,teal,3,'7 5');dot(43,146);dot(277,34);}
        dot(160,90,ink);
        return finish('中心に点のある平行四辺形');
      }
      if(worked){
        line(104,34,r,34,orange,6);line(43,146,216,146,orange,6);
        if(!trapezoid){line(104,34,43,146,teal,6);line(277,34,216,146,teal,6);}
      }
      if(a){text(190,23,a+'cm');text(130,171,worked?a+'cm':'？',orange);}
      return finish('上と下が水平な四角形。'+(a?'上の辺は'+a+'cm。':''));
    }
    if(kind==='fold'||kind==='axes'){
      if(kind==='axes'){
        rect(90,20,140,140,pale);
        if(worked){
          if(a!==1){line(160,20,160,160,teal,3,'5 5');line(90,90,230,90,teal,3,'5 5');}
          if(a!==2){line(90,20,230,160,orange,3,'5 5');line(230,20,90,160,orange,3,'5 5');}
        }
        return finish('正方形。'+(worked?(a===1?'2本の対角線。':a===2?'たてと横の折り目。':'たて、横と2本の対角線。'):''));
      }
      polygon('160,24 248,74 221,145 99,145 72,74',mint);
      line(160,8,160,166,ink,3,'6 5');
      if(a){
        line(72,74,248,74,ink,2,'5 5');
        line(72,74,160,74,teal,4);
        if(worked)line(160,74,248,74,orange,4);
        const half=b===1?a:a/2;
        text(116,101,b===1||worked?half+'cm':'？',teal);
        text(204,101,worked?half+'cm':'？',orange);
        if(b===2)text(160,22,'全体 '+a+'cm');
      }
      dot(72,74);dot(248,74);
      if(worked){if(!a)line(72,74,248,74,orange);rect(160,60,14,14,gold);}
      return finish('中央の点線をはさんで、左右に対応する点がある形。'+(a?(b===1?'左の点から軸まで':'左右の点の間は')+a+'cm。':''));
    }
    if(kind==='decimalAbacus'){
      // The middle rod (marked by a dot) represents ones.
      const digits=[a,b,c+(worked&&d?d:0)],names=['10','1','0.1'];
      const bead=(x,y,on)=>polygon([[x-24,y],[x-12,y-7],[x+12,y-7],[x+24,y],[x+12,y+7],[x-12,y+7]].join(' '),on?gold:pale,on?orange:ink);
      for(const [i,n] of digits.entries()){
        const x=70+90*i;
        text(x,19,names[i]);line(x,24,x,168,teal,5);
        bead(x,n>=5?55:33,n>=5);
        for(let k=1;k<=4;k++)bead(x,79+(k-1)*17+(k<=n%5?0:27),k<=n%5);
        if(worked)text(x+33,95,n,orange,20);
      }
      line(20,67,300,67,ink,7);dot(160,67);
      return finish('はりによせたたま。左から順に'+digits.map(n=>'上が'+Math.floor(n/5)+'こ、下が'+n%5+'こ').join('。'));
    }
    if(kind==='position'){
      for(let i=0;i<=5;i++)line(85+30*i,15,85+30*i,165,teal,2);
      for(let i=0;i<=5;i++)line(85,15+30*i,235,15+30*i,teal,2);
      if(worked){line(85,165,85+30*a,165,orange,5);line(85+30*a,165,85+30*a,165-30*b,orange,5);}
      dot(85,165,ink);
      for(const [name,x,y] of [['A',2,3],['B',3,2],['C',3,4],['D',4,2]]){
        dot(85+30*x,165-30*y);text(96+30*x,158-30*y,name);
      }
      return finish('左下の黒い点が出発点。Aは右2上3、Bは右3上2、Cは右3上4、Dは右4上2。');
    }
    if(kind==='halfPie'){
      add('circle',{cx:160,cy:90,r:76,fill:pale,stroke:ink,strokeWidth:3});
      add('path',{d:'M160 14 A76 76 0 0 1 160 166 Z',fill:mint,stroke:ink,strokeWidth:3});
      if(a){text(43,78,'全体');text(43,103,a+'人');}
      text(197,96,worked?(a?a/2+'人':'180°'):'50%');dot(160,90);
      return finish((a?'全体は'+a+'人。':'')+'円の半分に色をぬった図');
    }
    if(kind==='cylinderVolume'){
      const s=Math.min(84/a,148/(b+.68*a)),rx=a*s,ry=.34*rx,h=b*s;
      const y=90-h/2,end=y+h,right=160+rx;
      add('path',{d:'M'+(160-rx)+' '+y+' V'+end+' A'+rx+' '+ry+' 0 0 0 '+right+' '+end+' V'+y+'Z',fill:pale,stroke:ink,strokeWidth:3});
      add('ellipse',{cx:160,cy:end,rx,ry,fill:worked?gold:'none',stroke:ink,strokeWidth:2,strokeDasharray:'5 5'});
      add('ellipse',{cx:160,cy:y,rx,ry,fill:mint,stroke:ink,strokeWidth:3});
      dot(160,y);line(160,y,right,y,orange);text(160+rx/2,y-6,a+'cm');
      line(right+12,y,right+12,end,teal,2);text(right+41,96,b+'cm');
      if(worked)text(160,end+6,Math.round(a*a*314)/100+'cm²');
      return finish('底面の半径が'+a+'cm、高さが'+b+'cmの円柱');
    }
    if(kind==='regular'||kind==='triangulate'){
      const points=Array.from({length:a},(_,i)=>[160+76*Math.sin(i*2*Math.PI/a),90-76*Math.cos(i*2*Math.PI/a)]);
      polygon(points.join(' '));
      if(kind==='regular'){
        for(const p of points)line(160,90,...p,ink,2);
        polygon([[160,90],points[0],points[1]].join(' '),gold);
        text(181,60,worked?360/a+'°':'?');dot(160,90);
        return finish('中心とそれぞれの頂点を結んだ正多角形');
      }
      dot(...points[0]);
      if(worked)for(let i=2;i<a;i++){
        const [p,r,s]=[points[0],points[i-1],points[i]];
        if(i<a-1)line(...p,...s,orange,3,'5 4');
        text((p[0]+r[0]+s[0])/3,(p[1]+r[1]+s[1])/3+6,i-1);
      }
      return finish('頂点の1つにしるしをつけた多角形');
    }
    if(kind==='congruent'){
      const angle=a*Math.PI/180,tip=a?21+98/Math.tan(angle):56;
      polygon('21,139 138,139 '+tip+',41');polygon('299,41 182,41 '+(320-tip)+',139',gold);
      line(79,130,79,148,orange);line(241,32,241,50,orange);
      if(a){
        const dx=25*Math.cos(angle),dy=25*Math.sin(angle);
        add('path',{d:'M46 139 A25 25 0 0 0 '+(21+dx)+' '+(139-dy)+' M274 41 A25 25 0 0 0 '+(299-dx)+' '+(41+dy),fill:'none',stroke:orange,strokeWidth:3});
        text(65,117,a+'°');text(255,76,worked?a+'°':'？',orange);
      }
      if(worked){dot(21,139);dot(299,41);dot(138,139,teal);dot(182,41,teal);dot(tip,41,ink);dot(320-tip,139,ink);}
      if(a)return finish('向きのちがう2つの三角形。左の角は'+a+'度。右の角を考えよう。');
      return finish('向きのちがう2つの三角形。同じしるしが対応する辺。');
    }

    if(kind==='capacity'&&!c){
      // One amount is in cm³. Two values represent equal bottles, or groups
      // of 1000 cm³ to convert back to litres without storing large numbers.
      const reverse=b===1000,bottles=b&&!reverse;
      const vessel=(cx,filled,label)=>{
        const y=125-filled;
        rect(cx-46,21,92,104,pale);
        rect(cx-46,y,92,filled,mint,teal);
        for(let i=1;i<8;i++)line(cx-46,125-i*13,cx-(i%2?37:29),125-i*13,ink,2);
        line(cx-46,y,cx+46,y,teal,3);
        text(cx,92,label);
      };
      if(bottles){
        vessel(83,91,a+'mL');vessel(237,91,a+'mL');text(160,84,'＋',ink,26);
        text(160,162,worked?a+' × '+b+' ＝ '+a*b+'cm³':'あわせて ？cm³',orange,20);
        return finish(a+'mLずつ入った容器が'+b+'本。');
      }
      const given=reverse?a*b+'cm³':a===1?'1mL':a/1000+'L';
      // The large jug holds 4L. Show 1mL separately on a smaller scale.
      vessel(84,reverse||a===1?104:104*a/4000,given);
      const converted=reverse?a+'L':a+'cm³';
      if(worked)text(225,87,converted,orange,22);
      else text(225,87,reverse?'？L':'？cm³',teal,22);
      text(153,87,'→',ink,22);
      if(worked)text(160,161,a===1?'1L ÷ 1000':'1L ＝ 1000cm³');
      return finish('容器の水は'+given+'。'+(worked?converted+'。':(reverse?'L':'cm³')+'に直そう。'));
    }
    if(kind==='volume'||kind==='base'||kind==='capacity'||kind==='prism'||boxDetail){
      if(kind==='prism'&&a===0)return this.shapeDiagram({figureKind:'cylinder'},worked);
      const tri=kind==='prism'&&a===3,measured=kind==='volume'||kind==='capacity';
      let depth=measured?a:4,width=measured?b:6,height=measured?c:kind==='base'?b:4;
      if(kind==='base'&&a){
        depth=Math.floor(Math.sqrt(a));
        while(depth>1&&a%depth)depth--;
        width=a/depth;
      }
      const net=kind==='prism'&&b&&worked;
      const highlightBase=worked&&(!boxDetail||kind==='box')&&!(tri&&b===1);
      const s=Math.min(89/height,(net?116:175)/(width+depth*.62),128/(height+depth*.42)),dx=depth*s*.62,dy=depth*s*.42;
      const x=(net?68:155)-(width*s+dx)/2,y=88+(height*s+dy)/2,t=y-s*height,r=x+s*width;
      const p=[x,y],q1=[r,y],u=[x+dx,y-dy],v=[r+dx,y-dy],top=pt=>[pt[0],pt[1]-height*s];
      const base=tri?[p,q1,v]:[p,q1,v,u];
      polygon([p,q1,top(q1),top(p)].join(' '),'#c3e6fa');
      polygon([q1,v,top(v),top(q1)].join(' '),'#86bfe4');
      if(highlightBase||kind==='base')polygon(base.join(' '),'#ffd37dbb',orange);
      if(tri)line(...p,...v,ink,2,'5 5');
      else{
        line(...u,...top(u),ink,2,'5 5');line(...p,...u,ink,2,'5 5');line(...u,...v,ink,2,'5 5');
      }
      polygon(base.map(top).join(' '),highlightBase?gold:mint);
      if(boxDetail){
        if(kind==='vertices'){
          if(worked)for(const [i,pt] of [p,top(q1),top(u)].entries())line(...top(p),...pt,[orange,teal,'#246195'][i],5);
          dot(...top(p));
          return finish('手前の左上の頂点にしるしがある直方体。');
        }
        if(kind==='edges'){
          if(worked)for(const pt of [p,q1,u,v])line(...pt,...top(pt),orange,5,pt===u?'5 5':undefined);
          return finish('直方体の見えない辺は点線。'+(worked?'高さを表す辺に色を付けた図。':''));
        }
        return finish('直方体の上の面に注目しよう。'+(worked?'平行な2面を同じ色で示したよ。':''));
      }
      if(measured){
        text(x+dx/2-27,t-dy/2-4,depth+'cm');text((x+r)/2,y+23,width+'cm');
        text(r+dx+27,(t+y)/2-dy,height+'cm');
        if(kind==='capacity'&&worked)text((x+r)/2,(t+y)/2+6,a*b*c+'cm³',orange);
      }
      if(kind==='base'){text(r+dx+32,(t+y)/2-dy,height+'cm');text(155,t-dy/2+6,a+'cm²',orange);}
      if(net){
        // The strip follows the actual perimeter of the same right triangle or rectangle.
        const sides=tri?[Math.hypot(width,depth),width,depth]:[depth,width,depth,width];
        const unit=155/sides.reduce((sum,n)=>sum+n,0),h=unit*height,w=unit*width,d=unit*depth;
        const left=153+sides[0]*unit,upper=90-h/2;
        let at=153;
        for(const [i,side] of sides.entries()){
          rect(at,upper,side*unit,h,i===2?'#86bfe4':'#c3e6fa');
          at+=side*unit;
        }
        for(const [edge,tip] of [[upper,upper-d],[upper+h,upper+h+d]]){
          if(tri)polygon([[left,edge],[left+w,edge],[left+w,tip]].join(' '),mint);
          else rect(left,Math.min(edge,tip),w,d,gold);
        }
        return finish('側面を横に広げた展開図。底面は上と下にあるよ。');
      }
      return finish(measured?'たて'+a+'cm、横'+b+'cm、'+(kind==='capacity'?'深さ':'高さ')+c+'cmの立体':kind==='base'?'底面積'+a+'平方センチメートル、高さ'+b+'cm':'上下の面が同じ形の立体');
    }
    if(kind==='scale'){
      const w=95/Math.max(1,b/c),other=w*b/c;
      rect(72-w/2,90-w/2,w,w,mint);rect(248-other/2,90-other/2,other,other,gold);
      text(72,163,a+'cm');text(248,163,worked?a*b/c+'cm':'? cm',orange);
      text(160,73,'×'+(c===1?b:b+'/'+c));text(160,105,'→',teal,26);
      return finish('正方形の対応する辺の長さをくらべる図。'+a+'cmの'+(c===1?b:b+'/'+c)+'倍。'+(worked?a*b/c+'cm。':''));
    }
    if(kind==='product'){
      const w=204/b,h=122/d;
      for(let row=0;row<d;row++)for(let col=0;col<b;col++)
        rect(69+col*w,31+row*h,w,h,col<a?(worked&&row<c?gold:mint):pale);
      text(69+102*a/b,22,a+'/'+b);text(36,37+61*c/d,c+'/'+d,orange);
      line(59,31,59,31+122*c/d,orange,5);
      return finish('横を'+b+'等分、たてを'+d+'等分した図。'+(worked?'重なりが積。':''));
    }
    if(kind==='equivalent'||kind==='sum'||kind==='difference'||kind==='quotient'||kind==='ratio'){
      const ratio=kind==='ratio',convert=(kind==='sum'||kind==='difference')&&worked;
      const den=ratio?Math.max(a,b):convert?unit:b,second=ratio?den:kind==='equivalent'?b*2:convert?unit:d;
      const firstCount=convert?unit*a/b:a,secondCount=ratio?b:kind==='equivalent'?(worked?2*a:0):convert?unit*c/d:c;
      bar(31,den,firstCount,mint);bar(110,second,secondCount,gold);
      text(40,54,ratio?a:firstCount+'/'+den);
      text(40,133,ratio?b:kind==='equivalent'&&!worked?'?':secondCount+'/'+second,orange);
      if(ratio&&worked&&c>0)for(let i=c;i<den;i+=c)line(82+222*i/den,23,82+222*i/den,150,teal,3,'4 5');
      return finish(ratio?'2つの量を同じ大きさのますで表した図':'同じ長さのテープを'+den+'等分と'+second+'等分にした図');
    }
    if(kind==='percent'||kind==='speed'){
      const speed=kind==='speed',n=speed?b:b===30?10:100/b,count=speed?1:n*b/100;
      bar(69,n,count,mint,26,268);text(160,32,speed?a+'km':a,ink,22);
      line(26,51,294,51);line(26,46,26,56);line(294,46,294,56);
      text(26+134*count/n,130,speed?'1時間':b+'%',teal,17);
      if(worked)text(26+134*count/n,154,speed?a/b+'km':a*b/100,orange);
      return finish(speed?'全体を1時間ごとに分けた図':'全体に対する割合を示した帯');
    }
    if(kind==='proportion'||kind==='inverse'){
      const inverse=kind==='inverse';
      for(const [i,value] of ['x',a,c,'y',b,worked?(inverse?a*b/c:b/a*c):'?'].entries()){
        const x=28+i%3*88,y=36+Math.floor(i/3)*54;
        rect(x,y,88,54,i%3===0?mint:i===5?gold:pale);text(x+44,y+35,value,ink,22);
      }
      return finish((inverse?'反比例':'比例')+'の表。xが'+a+'のときyは'+b+'。xが'+c+'のときを考える。');
    }
    if(kind==='polygonArea'){
      // c is the top edge (zero at the apex). A second copy makes a parallelogram.
      const shift=2,span=worked?a+shift+(c===a?0:c):Math.max(a,shift+c),scale=Math.min(108/b,266/span);
      const x=(320-span*scale)/2,y=146,t=y-b*scale;
      const l=x+shift*scale,r=x+a*scale,u=l+c*scale;
      if(worked){
        if(c===a)polygon([[r,y],[u,t],[u,y]].join(' '),gold,orange);
        else polygon([[r,y],[u,t],[u+a*scale,t],[r+c*scale,y]].join(' '),gold,orange);
      }
      polygon([[x,y],[l,t],[u,t],[r,y]].join(' '));
      line(l,t,l,y,orange,3,'5 5');line(l,y-10,l+10,y-10,orange,2);line(l+10,y-10,l+10,y,orange,2);
      text((x+r)/2,170,a+'cm');text(l+28,(y+t)/2+5,b+'cm',orange);
      if(c&&a!==c)text((l+u)/2,t-9,c+'cm');
      return finish((c===a?'平行四辺形':c?'台形':'三角形')+'の高さを点線で示した図');
    }
    if(kind==='diamondArea'){
      if(worked)rect(72,24,176,132,pale);
      polygon('72,90 160,24 248,90 160,156');
      line(72,90,248,90,orange,3,'5 5');line(160,24,160,156,orange,3,'5 5');
      text(114,81,a+'cm');text(186,123,b+'cm');
      return finish('ひし形と直角に交わる対角線');
    }
    if(kind==='estimate'){
      add('path',{d:'M68 38 Q109 18 147 26 T237 21 Q280 27 255 81 Q237 109 264 135 Q259 165 176 151 T74 163 Q38 150 59 91 Q74 69 68 38Z',fill:mint,stroke:teal,strokeWidth:3});
      if(worked)add('rect',{x:64,y:26,width:192,height:128,fill:'none',stroke:orange,strokeWidth:3,strokeDasharray:'6 4'});
      text(34,98,a+'m');text(160,175,b+'m');
      return finish('まわりが曲がった池と、およそのたてと横の長さ');
    }
    if(kind==='perpendicular'){
      line(40,113,280,113);line(130,18,130,163);
      rect(130,91,22,22,gold,orange);
      if(worked)text(185,78,'90°',orange,22);
      return finish('直角の印がついた2本の直線');
    }
    if(kind==='multiple'){
      for(const [i,n] of [a,b].entries()){
        const y=42+i*75;
        bar(y,worked?c/n:1,worked?1:0,i?mint:gold,76,216);
        line(76,y+17,76+216*n/c,y+17,i?teal:orange,6);
        text(38,y+23,n+'cm',i?teal:orange);
      }
      text(184,28,c+'cm');
      return finish('上が赤、下が青。太い線はもとの長さ。');
    }
    if(kind==='cases'){
      const names=['A','B','C'];
      for(const [i,first] of names.entries()){
        const x=56+104*i,others=names.filter(name=>name!==first);
        rect(x-20,14,40,36,mint);text(x,39,first);
        for(const [j,second] of others.entries()){
          const target=x+54*j-27;
          if(!worked&&i!==0)continue;
          const repeat=worked&&!a&&second<first;
          line(x,51,target,96,repeat?'#78859a':ink,3,repeat?'4 4':undefined);
          rect(target-18,97,36,36,repeat?pale:gold);text(target,122,second);
          if(worked)text(target,160,repeat?'×':first+second,repeat?orange:teal);
        }
      }
      return finish('最初に選ぶ人ごとに、次に選べる人をつなぐ図');
    }
    return null;
  }
""";
}
