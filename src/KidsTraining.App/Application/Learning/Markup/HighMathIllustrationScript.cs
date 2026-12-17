namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Worked examples only. Each renderer reads the givens of a supported
    // exercise, recomputes the highlighted value and rejects a stale answer.
    private const string HighMathIllustrationScript = """
  highMathIllustration(q){
    if(!q||![10,11,12].includes(q.grade)||!q.skill||typeof q.prompt!=='string')return null;
    const {prompt,skill}=q,answer=String(q.answer);
    if(!/^-?\d+(?:\/[1-9]\d*)?$/.test(answer))return null;
    const [numerator,denominator=1]=answer.split('/').map(Number);
    const h=React.createElement,parts=[],ink='#203d59',teal='#006f6a',red='#b7471c',pale='#b7ece1',blue='#9fb7c8';
    const draw=(tag,props,...children)=>parts.push(h(tag,props,...children));
    const line=([x1,y1],[x2,y2],stroke=ink,strokeWidth=3,dash)=>draw('line',{x1,y1,x2,y2,stroke,strokeWidth,strokeDasharray:dash});
    const dot=([cx,cy],fill=red)=>draw('circle',{cx,cy,r:5,fill,stroke:'#fff',strokeWidth:1.5});
    const text=(x,y,value,fill=ink,size=17)=>draw('text',{x,y,fill,fontSize:size,textAnchor:'middle',
      fontWeight:800,stroke:'#fff',strokeWidth:4,paintOrder:'stroke'},String(value));
    const path=(points,stroke,fill='none',width=3)=>draw('path',{
      d:'M'+points.map(p=>p.join(' ')).join(' L')+(fill==='none'?'':' Z'),stroke,strokeWidth:width,fill});
    const result=(expected,caption,description)=>{
      if(!Number.isFinite(expected)||Math.abs(expected-numerator/denominator)>1e-8)return null;
      text(160,178,caption,ink,18);
      return h('svg',{viewBox:'0 0 320 188',role:'img',focusable:'false','aria-label':description+'。'+caption,
        strokeLinejoin:'round',strokeLinecap:'round','data-diagram':'high-math','data-skill':skill},...parts);
    };
    const read=pattern=>{
      const match=prompt.match(pattern);
      if(!match)return null;
      const numbers=match.slice(1).map(Number);
      return numbers.every(x=>Number.isInteger(x)&&x>0&&x<2000)?numbers:null;
    };
    const between=(left,right,f)=>Array.from({length:121},(_,i)=>{
      const x=left+(right-left)*i/120;
      return [x,f(x)];
    });

    // Functions have independent axis scales. Label the point and tangent
    // in mathematical coordinates, not the angle of the line on screen.
    const graph=(left,right,f,at,expected,caption,slope,other)=>{
      const curve=between(left,right,f),y=f(at);
      const tangent=slope===null?[]:[left,right].map(x=>[x,y+slope*(x-at)]);
      const trace=other?between(left,right,other):[];
      const values=[...curve,...tangent,...trace].map(p=>p[1]);
      const low=Math.min(...values),high=Math.max(...values);
      if(!(right>left&&high>low)||!values.every(Number.isFinite)||!Number.isFinite(y))return null;
      const xPos=x=>29+262*(x-left)/(right-left),yPos=v=>126-108*(v-low)/(high-low);
      const map=([x,v])=>[xPos(x),yPos(v)],point=map([at,y]);
      if(other)path([...trace,...curve.slice().reverse()].map(map),'none',pale,0);
      if(low<=0&&high>=0)line([18,yPos(0)],[302,yPos(0)],blue,2);
      if(left<=0&&right>=0)line([xPos(0),10],[xPos(0),134],blue,2);
      path(curve.map(map),teal);
      if(other)path(trace.map(map),red);
      if(!other){
        line(point,[point[0],134],blue,2,'4 4');
        if(tangent.length)path(tangent.map(map),red);
        dot(point);
        text(point[0],152,at,red);
        if(skill==='closed-interval-max'){
          if(point[0]-xPos(left)>32)text(xPos(left),152,left);
          if(xPos(right)-point[0]>32)text(xPos(right),152,right);
        }
      }else{
        text(29,152,left);text(291,152,right);
      }
      return result(expected,caption,other?'2本のグラフにはさまれた色の部分が面積':
        '緑のグラフ上の印はx='+at+'の点'+(tangent.length?'。オレンジの直線が接線':''));
    };
    let m;
    if(skill==='vertex-shift'&&(m=read(/^放物線y=2\(x\+(\d+)\)²\+3の頂点のx座標は？$/))){
      const [n]=m;
      return graph(-n-3,1,x=>2*(x+n)**2+3,-n,-n,'頂点  (−'+n+', 3)',null);
    }
    if(skill==='complete-square'&&(m=read(/^y=x²-(\d+)x\+1の最小値は？$/))){
      const a=m[0]/2;
      return graph(-1,2*a+1,x=>(x-a)**2+1-a*a,a,1-a*a,'頂点  ('+a+', '+answer+')',null);
    }
    if(skill==='tangent-level'&&(m=read(/^放物線y=2x²-(\d+)x\+1と直線y=kが接するとき、kは？$/))){
      const a=m[0]/4;
      return graph(-1,2*a+1,x=>2*(x-a)**2+1-2*a*a,a,1-2*a*a,'接線  y = '+answer,0);
    }
    if(skill==='closed-interval-max'){
      // Only a vertex inside the stated interval competes with the endpoints.
      const maximum=(right,f,vertex,name,unit)=>{
        const candidates=[0,right];
        if(vertex>0&&vertex<right)candidates.push(vertex);
        const at=candidates.reduce((best,x)=>f(x)>f(best)?x:best);
        const where=at===0?'左端':at===right?'右端':'頂点';
        return graph(0,right,f,at,f(at),where+'で最大  '+name+' = '+answer+unit,null);
      };
      if((m=read(/^0≦x≦(\d+)でy=\(x-1\)²\+2の最大値は？$/))){
        return m[0]>2?maximum(m[0],x=>(x-1)**2+2,1,'y',''):null;
      }
      if((m=read(/^噴水の高さをh\(x\) m、水平距離をx mとすると、h\(x\)＝－\(x－(\d+)\)²＋(\d+) と近似できる。0≦x≦(\d+)の区間だけを見ると、最大の高さは何m？$/))){
        const [a,c,b]=m;
        return maximum(b,x=>c-(x-a)**2,a,'h(x)','m');
      }
      if((m=read(/^正午からx時間後の保管庫の温度をT\(x\)℃とする。T\(x\)＝\(x－(\d+)\)²＋(\d+) のとき、正午から午後(\d+)時までの最高温度は何℃？$/))){
        const [a,c,b]=m;
        return b<12?maximum(b,x=>(x-a)**2+c,a,'T(x)','℃'):null;
      }
      if((m=read(/^冊子の価格を基準からx百円上げるとき、予想利益をP\(x\)千円とする。P\(x\)＝－(\d+)x²＋(\d+)x＋(\d+) で0≦x≦(\d+)のとき、利益は最大で何千円？$/))){
        const [a,b,c,right]=m;
        return maximum(right,x=>-a*x*x+b*x+c,b/(2*a),'P(x)','千円');
      }
      return null;
    }
    if(skill==='restricted-minimum'&&(m=read(/^0≦x≦2でy=\(x-(\d+)\)²-1の最小値は？$/))){
      const [a]=m,f=x=>(x-a)**2-1;
      if(a<=2)return null;
      return graph(0,2,f,2,f(2),'右端で最小  y = '+answer,null);
    }
    if(skill==='tangent-intercept'&&(m=read(/^放物線y=x²\+1のx=(\d+)の点での接線のy切片は？$/))){
      const [a]=m;
      return graph(0,a+1,x=>x*x+1,a,1-a*a,'接線  y = '+2*a+'x'+answer,2*a);
    }
    if(skill==='polynomial-derivative'&&(m=read(/^関数f\(x\)=(\d+)x³-2x²\+5のx=2での微分係数は？$/))){
      const [n]=m;
      return graph(.5,3.5,x=>n*x**3-2*x*x+5,2,12*n-8,'接線の傾き  f′(2) = '+answer,12*n-8);
    }
    if(skill==='cubic-extremum'&&(m=read(/^関数f\(x\)=x³-(\d+)xが極小になるxの値は？$/))){
      const [a]=m,b=Math.sqrt(a/3);
      return graph(-2*b,2*b,x=>x**3-a*x,b,b,'極小になる点  x = '+answer,0);
    }
    if(skill==='area-polynomial-curves'&&(m=read(/^放物線y=x²と直線y=(\d+)xで囲まれた部分の面積は？$/))){
      const [a]=m;
      return graph(0,a,x=>x*x,0,a**3/6,'面積  S = '+answer,null,x=>a*x);
    }
    if(skill==='derivative-composition'&&(m=read(/^f\(x\)=\((\d+)x\+1\)³のとき、f′\(0\)は？$/))){
      const [n]=m;
      return graph(-2/n,1/n,x=>(n*x+1)**3,0,3*n,'接線の傾き  f′(0) = '+answer,3*n);
    }
    if(skill==='derivative-product'&&(m=read(/^f\(x\)=\(x²\+(\d+)\)\(x\+2\)のとき、f′\(1\)は？$/))){
      const [n]=m;
      return graph(-1,3,x=>(x*x+n)*(x+2),1,n+7,'接線の傾き  f′(1) = '+answer,n+7);
    }
    if(skill==='derivative-quotient'&&(m=read(/^f\(x\)=x\/\(x\+(\d+)\)のとき、f′\(1\)は？$/))){
      const [n]=m,slope=n/(1+n)**2;
      if(n<2)return null;
      return graph(-1,3,x=>x/(x+n),1,slope,'接線の傾き  f′(1) = '+answer,slope);
    }
    if(skill==='natural-log-derivative'&&(m=read(/^f\(x\)=ln\(x²\+(\d+)\)とする。lnは自然対数。f′\(1\)は？$/))){
      const [n]=m,slope=2/(1+n);
      return graph(-1,3,x=>Math.log(x*x+n),1,slope,'接線の傾き  f′(1) = '+answer,slope);
    }
    if(skill==='logarithmic-minimum'&&(m=read(/^lnは自然対数とする。x>0でf\(x\)=x-(\d+)ln xが最小になるxは？$/))){
      const [n]=m;
      return graph(.2*n,2.2*n,x=>x-n*Math.log(x),n,n,'最小になる点  x = '+answer,0);
    }
    if(skill==='integral-absolute-value'&&(m=read(/^曲線y=\|x-(\d+)\|とx軸、直線x=0、x=(\d+)で囲まれる面積をSとする。2Sは？$/))){
      const [n,b]=m;
      if(b!==3*n)return null;
      return graph(0,b,x=>Math.abs(x-n),0,n*n+(b-n)**2,'2S = '+answer,null,()=>0);
    }
    // A single scale on both axes preserves actual angles, side ratios and lengths.
    const plane=(x0,x1,y0,y1)=>{
      const unit=Math.min(222/(x1-x0),103/(y1-y0));
      const at=(x,y)=>[160+unit*(x-(x0+x1)/2),78-unit*(y-(y0+y1)/2)];
      return {unit,at};
    };
    const rightTriangle=(base,height,hypotenuse,expected,caption,letters)=>{
      const {at}=plane(0,base,0,height);
      const a=at(0,0),b=at(base,height),c=at(base,0),size=Math.min(13,(c[0]-a[0])/5,(c[1]-b[1])/4);
      path([a,b,c],teal,pale);
      path([[c[0]-size,c[1]],[c[0]-size,c[1]-size],[c[0],c[1]-size]],ink,'none',2);
      line(c,b,red,4);
      if(letters){
        text(a[0]-15,a[1]+5,'A');text(b[0]+10,b[1]-6,'B');text(c[0]+14,c[1]+15,'C');
      }
      if(hypotenuse)text((a[0]+b[0])/2-12,(a[1]+b[1])/2-6,hypotenuse);
      text((a[0]+c[0])/2,a[1]+21,base);
      text(c[0]+20,(b[1]+c[1])/2+6,height,red);
      return result(expected,caption,'横は'+base+'、縦は'+height+'の直角三角形');
    };
    if(skill==='sine-lengths'&&(m=read(/^直角三角形の斜辺が(\d+)cmで、鋭角Aの向かいの辺が(\d+)cm。sin Aは？$/))){
      const [hyp,height]=m;
      if(hyp<=height)return null;
      return rightTriangle(Math.sqrt(hyp*hyp-height*height),height,hyp,height/hyp,'sin A = '+height+' ÷ '+hyp+' = '+answer,true);
    }
    if(skill==='tangent-lengths'&&(m=read(/^直角三角形ABCで角Cは90度、AC=(\d+)cm、BC=(\d+)cm。tan Aは？$/))){
      const [base,height]=m;
      return rightTriangle(base,height,null,height/base,'tan A = '+height+' ÷ '+base+' = '+answer,true);
    }
    if(skill==='coordinate-distance'&&(m=read(/^2点A\(1,2\)、B\((\d+),(\d+)\)の距離ABは？$/))){
      const x=m[0]-1,y=m[1]-2;
      if(x<=0||y<=0)return null;
      return rightTriangle(x,y,answer,Math.hypot(x,y),'AB = √('+x+'² + '+y+'²) = '+answer,true);
    }
    if(skill==='complex-plane-distance'&&(m=read(/^iは虚数単位。複素数平面上で1\+iと(\d+)\+(\d+)iの表す2点の距離は？$/))){
      const x=m[0]-1,y=m[1]-1;
      if(x<=0||y<=0)return null;
      return rightTriangle(x,y,answer,Math.hypot(x,y),'差の絶対値  '+answer,false);
    }
    if((skill==='cosine-rule-acute'||skill==='cosine-rule-obtuse')&&
        (m=read(/^三角形ABCでAB=(\d+)、AC=(\d+)、角Aは(\d+)度。BC²は？$/))){
      const [ab,ac,angle]=m,r=angle*Math.PI/180;
      if(![60,120].includes(angle))return null;
      const x=ac*Math.cos(r),y=ac*Math.sin(r);
      const {at}=plane(Math.min(0,x),Math.max(ab,x),0,y);
      const a=at(0,0),b=at(ab,0),c=at(x,y);
      path([a,b,c],teal,pale);line(c,b,red,4);
      text(a[0]-8,a[1]+20,'A');text(b[0]+7,b[1]+20,'B');text(c[0],c[1]-8,'C');
      text((a[0]+b[0])/2,a[1]+20,ab);
      text((a[0]+c[0])/2-12,(a[1]+c[1])/2,ac);
      draw('path',{d:'M'+(a[0]+21)+' '+a[1]+' A21 21 0 0 0 '+(a[0]+21*Math.cos(r))+' '+(a[1]-21*Math.sin(r)),
        fill:'none',stroke:ink,strokeWidth:2});
      text(a[0]+41*Math.cos(r/2),a[1]-41*Math.sin(r/2)+4,angle+'°');
      return result(ab*ab+ac*ac-2*ab*x,'BC² = '+answer,'角Aが'+angle+'度の三角形。向かいの辺BCを強調');
    }
    if(skill==='internal-coordinate'&&(m=read(/^A\(1,2\)、B\((\d+),8\)とする。線分ABをAP:PB=2:1に内分する点Pのx座標は？$/))){
      const [x]=m,{at}=plane(1,x,2,8);
      const a=at(1,2),b=at(x,8),px=1+2*(x-1)/3,p=at(px,6),mid=at(1+(x-1)/3,4);
      line(a,b,teal,5);line(p,b,red,5);
      for(const v of [a,b,p,mid])dot(v,v===p?red:teal);
      text(a[0],a[1]+21,'A');text(b[0],b[1]-8,'B');text(p[0]-7,p[1]-12,'P',red);
      line(p,[p[0],a[1]],blue,2,'4 4');
      text(p[0],a[1]+19,answer,red);
      return result(px,'AP : PB = 2 : 1','3等分した線分。Aから2つ進んだ点がP。x座標は'+answer);
    }
    if(skill==='circle-completion'&&(m=read(/^円x²\+y²-(\d+)x\+4y\+4=0の半径は？$/))){
      const radius=m[0]/2,c=[160,79];
      draw('circle',{cx:160,cy:79,r:65,fill:pale,stroke:teal,strokeWidth:3});
      line(c,[225,79],red);dot(c);text(154,104,'('+radius+', −2)');
      text(193,68,radius,red);
      return result(radius,'中心 ('+radius+', −2)　半径 '+answer,'中心から円周までの長さを強調');
    }
    if(skill==='chord-from-center'&&(m=read(/^円x²\+y²=(\d+)を直線y=(\d+)が切り取る弦の長さは？$/))){
      const radius=Math.sqrt(m[0]),height=m[1];
      if(height>=radius)return null;
      const half=Math.sqrt(m[0]-height*height),unit=64/radius;
      const y=81-height*unit,right=160+half*unit;
      draw('circle',{cx:160,cy:81,r:64,fill:pale,stroke:teal,strokeWidth:3});
      line([160-half*unit,y],[right,y],red,4);line([160,y],[160,81]);line([160,81],[right,y]);
      path([[160,y+8],[168,y+8],[168,y]],ink,'none',2);
      dot([160,81],ink);text(144,(81+y)/2+6,height);text(195,y+35,radius);
      text(186,y-6,half,red);
      return result(2*half,'弦の長さ  2 × '+half+' = '+answer,'中心から弦に垂線を下ろすと、弦は2等分される');
    }
    if(skill==='ellipse-foci'&&(m=read(/^楕円x²\/(\d+)\+y²\/(\d+)=1の2つの焦点の間の距離は？$/))){
      const [a,b]=m;
      if(a<=b)return null;
      const rx=Math.sqrt(a),ry=Math.sqrt(b),f=Math.sqrt(a-b),u=107/rx;
      draw('ellipse',{cx:160,cy:80,rx:107,ry:ry*u,fill:pale,stroke:teal,strokeWidth:3});
      line([53,80],[267,80],blue,2);line([160,80-ry*u],[160,80+ry*u],blue,2);
      line([160-f*u,80],[160+f*u,80],red,4);
      for(const sign of [-1,1])dot([160+sign*f*u,80]);
      text(160,68,answer,red);
      return result(2*f,'焦点間  2 × '+f+' = '+answer,'楕円の長軸上の2つの焦点を結んだ線分');
    }
    if(['vector-parallel','vector-orthogonal','complex-plane-rotation'].includes(skill)){
      let first,second,expected,caption;
      if(skill==='vector-parallel'&&(m=read(/^ベクトル\(2,(\d+)\)と\(6,k\)が平行である。kは？$/))){
        expected=3*m[0];first=[2,m[0]];second=[6,expected];caption='同じ向きで3倍　k = '+answer;
      }else if(skill==='vector-orthogonal'&&(m=read(/^ベクトル\(3,(\d+)\)と\(k,-6\)が垂直になるとき、kは？$/))){
        expected=2*m[0];first=[3,m[0]];second=[expected,-6];caption='内積が0　k = '+answer;
      }else if(skill==='complex-plane-rotation'&&(m=read(/^iは虚数単位。複素数(\d+)\+2iを表す点を原点のまわりに反時計回りに90度回す。移った点の虚部は？$/))){
        expected=m[0];first=[expected,2];second=[-2,expected];caption='90°回転　−2 + '+answer+'i';
      }else return null;
      const xs=[0,first[0],second[0]],ys=[0,first[1],second[1]];
      const {at}=plane(Math.min(...xs),Math.max(...xs),Math.min(...ys),Math.max(...ys));
      const [ox,oy]=at(0,0);
      line([22,oy],[298,oy],blue,2);line([ox,12],[ox,153],blue,2);
      const arrow=(v,color)=>{
        const [x,y]=at(...v),t=Math.atan2(y-oy,x-ox),u=10*Math.cos(t),w=10*Math.sin(t);
        line([ox,oy],[x,y],color,4);
        path([[x-u+w*.5,y-w-u*.5],[x,y],[x-u-w*.5,y-w+u*.5]],color,color,2);
        const above=skill==='complex-plane-rotation';
        text(above?x:x+38,above?y-10:y+5,'('+v.join(',')+')',color);
      };
      arrow(second,red);arrow(first,teal);dot([ox,oy],ink);
      if(skill!=='vector-parallel'){
        const [a,b]=[first,second].map(([x,y])=>[12*x/Math.hypot(x,y),-12*y/Math.hypot(x,y)]);
        path([[ox+a[0],oy+a[1]],[ox+a[0]+b[0],oy+a[1]+b[1]],[ox+b[0],oy+b[1]]],ink,'none',2);
      }
      return result(expected,caption,'原点から緑の矢印は('+first.join(',')+')、オレンジの矢印は('+second.join(',')+')へ向かう');
    }
    return null;
  }
""";
}
