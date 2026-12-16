namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string AreaActivityScript = """
  areaActivity(q,step){
    const {kind,values=[]}=q.diagram||{};
    if(!['area','polygonArea','diamondArea','axes','rotation','fold','triangulate'].includes(kind))return null;
    if(!Array.isArray(values)||!values.every(n=>Number.isInteger(n)&&n>=0&&n<=12))return null;
    const [a,b,c]=values;
    const e=React.createElement,parts=[],ink='#1b4765',teal='#007366',orange='#ae4d12',mint='#a4e5d7',gold='#ffd37e';
    const draw=(tag,props,...children)=>parts.push(e(tag,props,...children));
    const line=(x1,y1,x2,y2,stroke=ink,dash='',strokeWidth=3)=>draw('line',{x1,y1,x2,y2,stroke,strokeDasharray:dash,strokeWidth});
    const text=(x,y,msg,fill=ink)=>draw('text',{x,y,fill,textAnchor:'middle',fontWeight:900,fontSize:22,stroke:'#fff',strokeWidth:5,paintOrder:'stroke'},msg);
    const poly=(points,fill=mint,stroke=ink,props={})=>draw('polygon',{points:points.join(' '),fill,stroke,strokeWidth:3,...props});
    const action=(label,to,disabled=false)=>({label,step:to,disabled});
    const finish=(title,guide,description,actions,slider)=>({title,guide,actions,slider,
      visual:e('svg',{viewBox:'0 0 440 240',role:'img','aria-label':description,strokeLinejoin:'round'},...parts)});
    if(kind==='area'&&a>0&&b>0){
      const size=Math.min(315/b,180/a),x=237-size*b/2;
      for(let row=0;row<a;row++)for(let col=0;col<b;col++)
        draw('rect',{x:x+col*size,y:24+row*size,width:size,height:size,fill:row===step-1?gold:row<step?mint:'#fff',stroke:ink,strokeWidth:1.8});
      text(x-36,34+size*a/2,a+'cm');text(237,52+size*a,b+'cm');
      return finish('1列ずつ ぬろう',step===0?'1つの ますは 1cm²。横に 何こ ならぶかな？':step===a?'横に ならんだ数と、列の数を かけよう。':'同じ数ずつ ぬると、何列 できるかな？',
        a+'列のうち'+step+'列をぬった方眼',[action('1列 ぬる',step+1,step===a),action('1列 けす',step-1,!step)],
        {label:'ぬる列の数',max:a});
    }
    if(kind==='polygonArea'&&a>0&&b>0&&c>=0&&c<=a){
      const cut=c===a,scale=Math.min(150/b,334/(a+2+(cut?0:c)));
      const x=(440-scale*(a+2+(cut?0:c)))/2,y=192,t=y-b*scale;
      const l=x+2*scale,r=x+a*scale,u=l+c*scale,shift=step/10;
      if(cut){
        // Move the left triangle intact. The rest of the parallelogram stays still.
        poly([[l,y],[l,t],[u,t],[r,y]]);
        poly([[x,y],[l,t],[l,y]],gold,orange,{transform:'translate('+(a*scale*shift)+' 0)'});
      }else{
        poly([[x,y],[l,t],[u,t],[r,y]]);
        // The matching half is already turned through 180 degrees.
        const gap=(1-shift)*42;
        poly([[r,y],[u,t],[u+a*scale,t],[r+c*scale,y]],gold,orange,{transform:'translate('+gap+' 0)'});
        if(step===10){
          line(x,y+12,r+c*scale,y+12,teal);
          text((x+r+c*scale)/2,y+40,c?c+'cm + '+a+'cm':a+'cm');
        }else if(c)text((l+u)/2,t-10,c+'cm');
      }
      line(l,y,l,t,ink,'5 5');line(l,y-14,l+14,y-14);line(l+14,y-14,l+14,y);
      text(l+36,(t+y)/2+5,b+'cm');
      if(step<10||cut)text((x+r)/2,223,a+'cm');
      return finish(cut?'三角形を うつそう':'同じ形を 合わせよう',
        step<10?(cut?'つまみを右へ。左はしの三角形を、右にうつそう。':'同じ形を半回転させたよ。黄色の図形を動かして、すきまをなくそう。'):
        (cut?'面積は変わらないね。できた長方形のたてと横は？':'できた平行四辺形の面積のうち、もとの形はどれだけかな？'),
        (cut?'切り取った三角形':'同じ形を2つ')+(step===10?'、すき間がなくなった':'、つまみで移動できる'),
        [action(cut?'右へ うつす':'ぴったり 合わせる',10,step===10),action('はなす',0,step===0)],
        {label:'黄色い形の位置',max:10});
    }
    if(kind==='diamondArea'&&a>0&&b>0){
      const w=120,h=w*b/a;
      for(const dx of [-1,1])for(const dy of [-1,1]){
        const x=220+w*dx,y=120+h*dy;
        if(step>0)poly([[x,y],[x,120],[220,y]],step===2?gold:'#fff',orange);
        poly([[220,120],[x,120],[220,y]],mint,teal);
      }
      text(160,112,a+'cm');text(256,159,b+'cm');
      return finish('ひし形を 囲んでみよう',step===0?'対角線で どんな形に分かれる？':step===1?'外側の白いところと内側の三角形をくらべよう。':'同じ大きさの三角形がいくつずつあるかな？',
        step?'長方形を同じ大きさの三角形に分けた図':'対角線で分けたひし形',
        [action('長方形で 囲む',1,step===1),action('外側を ぬる',2,step===2)]);
    }
    if(kind==='axes'||kind==='fold'){
      const square=kind==='axes',half=step/10;
      const side=square?[[220,24],[316,24],[316,216],[220,216]]:[[220,22],[331,92],[296,216],[220,216]];
      poly(side);
      poly(side.map(([x,y])=>[440-x,y]),'none',teal,{strokeDasharray:'6 6'});
      poly(side.map(([x,y])=>[220+(x-220)*(2*half-1),y]),'#ffbe4fa1',orange);
      line(220,9,220,228,ink,'6 4');
      return finish('折って たしかめよう',step===10?(square?'ぴったり重なったね。ほかにどこで折れるかな？':'対応する点は、折り目から同じだけはなれているね。'):'点線で折ろう。左右の形は重なるかな？',
        step===10?'左右が重なった形':'点線で折る図形',[action('折る',10,step===10),action('ひらく',0,step===0)],{label:'折り方',max:10});
    }
    if(kind==='rotation'){
      const pts=[[168,70],[312,70],[272,170],[128,170]],angle=step*15;
      poly(pts);poly(pts,'#ffc15480',orange,{transform:'rotate('+angle+' 220 120)'});
      draw('circle',{cx:220,cy:120,r:6,fill:ink});text(220,156,angle+'°');
      return finish('中心のまわりに 回そう',step===12?'元の形と重なったね。左上の点はどこに移ったかな？':'黄色い図形を少しずつ回そう。いつぴったり重なる？',
        '中心のまわりに'+angle+'度回した平行四辺形',[action('90度にする',6),action('半回転する',12)],{label:'回す角度',max:12});
    }
    if(kind==='triangulate'&&a>=4){
      const pts=Array.from({length:a},(_,i)=>[220+103*Math.sin(i*2*Math.PI/a),120-103*Math.cos(i*2*Math.PI/a)]);
      poly(pts);
      for(let i=0;i<step;i++)line(...pts[0],...pts[i+2],orange,'5 4',4);
      draw('circle',{cx:220,cy:17,r:7,fill:orange});
      return finish('対角線を 引こう',step===a-3?'全部でいくつの三角形に分かれたかな？':'一番上の点と、となり合わない点を結ぼう。',step+'本の対角線を引いた多角形',
        [action('1本 引く',step+1,step===a-3),action('1本 けす',step-1,!step)]);
    }
    return null;
  }
""";
}
