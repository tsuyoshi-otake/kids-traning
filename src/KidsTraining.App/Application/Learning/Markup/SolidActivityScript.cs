namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string SolidActivityScript = """
  solidActivity(q,step,worked=false){
    const kind=q?.figureKind||q?.diagram?.kind;
    if(!['sphere','box','cube','edges','vertices','volume','base','prism','cylinder','cylinderVolume'].includes(kind))return null;
    const state=Number.isSafeInteger(step)&&step>=0?step:0;
    const e=React.createElement,parts=[],ink='#214668',blue='#176da8',teal='#087268',orange='#b64614';
    const mint='#a0e5d4',sky='#aedcfa',gold='#ffda83',dash='6 6';
    const put=(tag,props,...content)=>parts.push(e(tag,props,...content));
    const line=([x1,y1],[x2,y2],stroke=ink,strokeWidth=3,strokeDasharray)=>
      put('line',{x1,y1,x2,y2,stroke,strokeWidth,strokeDasharray});
    const face=(points,fill,stroke=ink,strokeWidth=3)=>put('polygon',{points:points.join(' '),fill,stroke,strokeWidth});
    const dot=([cx,cy],fill,r=7)=>put('circle',{cx,cy,r,fill,stroke:'white',strokeWidth:2});
    const text=(x,y,value,fill=ink,fontSize=21)=>put('text',{x,y,fontSize,fontWeight:900,textAnchor:'middle',
      stroke:'#fff',paintOrder:'stroke',strokeWidth:3,fill},value);
    const finish=(title,guide,description,actions)=>({title,guide,actions,
      visual:e('svg',{viewBox:'0 0 440 240',role:'img','aria-label':description,focusable:'false',
        strokeLinejoin:'round',strokeLinecap:'round','data-solid':kind,'data-diagram':worked?'box-net':undefined},...parts)});
    const tabs=(names,current)=>names.map((label,index)=>({label,step:index,selected:current===index}));

    if(kind==='sphere'){
      // Looking down from elevation t projects the equator to an ellipse with
      // minor radius r sin(t). The outside edge stays a circle at every angle.
      const views=['ななめから','うえから','よこから'],view=state%3,traced=state>=3;
      const radius=90,elevation=[Math.PI/6,Math.PI/2,0][view];
      const arc=(ry,sweep,attrs)=>put('path',{d:'M130 120 A90 '+ry+' 0 0 '+sweep+' 310 120',...attrs});
      put('circle',{cx:220,cy:120,r:radius,fill:gold,stroke:ink,strokeWidth:4,'data-ball':true});
      if(view===2)line([130,120],[310,120],ink,4);
      else if(view===0){
        const ry=radius*Math.sin(elevation);
        arc(ry,1,{stroke:ink,strokeDasharray:dash,strokeWidth:3,fill:'none'});
        arc(ry,0,{stroke:ink,strokeWidth:4,fill:'none'});
      }
      // A small cap near the pole helps track the change in viewpoint.
      const cap=38,y=120-Math.sqrt(radius*radius-cap*cap)*Math.cos(elevation);
      if(view===2)put('path',{d:'M'+(220-cap)+' '+y+' A90 90 0 0 1 '+(220+cap)+' '+y+' Z',fill:blue});
      else put('ellipse',{cx:220,cy:y,rx:cap,ry:cap*Math.sin(elevation),fill:blue});
      put('ellipse',{cx:184,cy:72,rx:20,ry:10,transform:'rotate(-35 184 72)',fill:'#fff7dc'});
      if(traced)put('circle',{cx:220,cy:120,r:radius,stroke:teal,strokeWidth:8,fill:'none'});
      const actions=tabs(views,view).map(a=>({...a,step:a.step+(traced?3:0)}));
      actions.push({label:traced?'せんを けす':'ふちを なぞる',step:view+(traced?0:3),selected:traced});
      return finish('むきを かえて みよう',traced?'みどりの せんに ちゅうもく。みる むきを かえても、ふちは かわるかな？':
        'うえと よこから みてみよう。あおい しるしと、そとの ふちは どう みえるかな？',
        views[view]+' みた ところ。あおい しるしは '+['うえの ほう','まんなか','いちばん うえの ふち'][view]+'。そとの ふちは まるい。',actions);
    }

    // Coordinates are measured across the front, towards the back, then upwards.
    // Fit the complete solid once so its footprint stays put while layers are added.
    const project=(depth,width,height)=>{
      const unit=Math.min(264/(width+.62*depth),158/(height+.42*depth));
      const x=216-unit*(width+.62*depth)/2,y=121+unit*(height+.42*depth)/2;
      return (across,back,up)=>[x+unit*(across+.62*back),y-unit*(up+.42*back)];
    };
    const lengthOK=n=>Number.isInteger(n)&&n>=1&&n<=12;
    if(['box','cube','edges','vertices'].includes(kind)){
      // Match the depth, width and height used by the question's shapeDiagram.
      const dims=q.edgeLengths??[5,kind==='cube'?5:8,5];
      if(!Array.isArray(dims)||dims.length!==3||!dims.every(lengthOK))return null;
      const foldable=kind==='box'||kind==='cube',turn=foldable?state%4:0,open=foldable&&(worked||state>=4);
      const [depth,width,height]=turn%2?[dims[1],dims[0],dims[2]]:dims;
      const names=['まえ','みぎ','うしろ','ひだり'],colors=[sky,mint,sky,mint];
      const front=turn,right=(turn+1)%4,back=(turn+2)%4,left=(turn+3)%4;
      const p=project(depth,width,height);
      const corners=z=>[p(0,z,0),p(width,z,0),p(width,z,height),p(0,z,height)];
      const near=corners(0),far=corners(depth),[a,b,c,d]=near,[u,v,w,t]=far;
      if(foldable){
        if(open){
          // One unbroken strip of side faces, with both flaps hinged to the front.
          const scale=Math.min(396/(2*depth+2*width),212/(height+2*depth));
          const x=220-width*scale,y=120-height*scale/2,W=width*scale,D=depth*scale,H=height*scale;
          const panel=(x,y,width,height,fill,name)=>{
            put('rect',{x,y,width,height,fill,stroke:ink,strokeWidth:3});
            const size=Math.min(21,(width-5)/name.length,height-4);
            text(x+width/2,y+height/2+size*.34,name,ink,Math.max(1,size));
          };
          panel(x-D,y,D,H,colors[left],names[left]);
          panel(x,y,W,H,colors[front],names[front]);
          panel(x+W,y,D,H,colors[right],names[right]);
          panel(x+W+D,y,W,H,colors[back],names[back]);
          panel(x,y-D,W,D,gold,'うえ');
          panel(x,y+H,W,D,gold,'した');
          for(const xx of [x,x+W,x+W+D])line([xx,y],[xx,y+H],'#fff',3,dash);
          for(const yy of [y,y+H])line([x,yy],[x+W,yy],'#fff',3,dash);
        }else{
          face([d,c,w,t],gold);
          face([b,v,w,c],colors[right]);
          face(near,colors[front]);
          text((a[0]+b[0])/2,(a[1]+d[1])/2+7,names[front]);
        }
        return finish('むきを かえて みよう',open?'しろい てんせんで おると、どこと どこが むかいあうかな？':
          'まわすと、みぎの いろが まえに くるよ。ひらいて たしかめよう。',
          open?'ひらいた かたち。よこに '+[left,front,right,back].map(i=>names[i]).join('、')+'。'+names[front]+'の うえと したにも つながっている。おなじ いろの めんが むかいあうよ。':
            names[front]+'を てまえに した かたち。みぎに '+names[right]+'が みえる。',
          [{label:'まわす',step:right,disabled:open},{label:open?'おりたたむ':'ひらく',step:open?turn:turn+4}]);
      }

      // The three segments meeting at the rear left bottom corner are hidden.
      const groups=[near.map((point,i)=>[point,far[i]]),[[a,b],[d,c],[u,v],[t,w]],[[a,d],[b,c],[u,t],[v,w]]];
      const vertices=kind==='vertices',active=state%(vertices?4:5),accents=[orange,blue,teal];
      face([d,c,w,t],'#def3ff','none');
      face([b,v,w,c],'#cae6f8','none');
      face(near,'#eef8ff','none');
      for(const hidden of [true,false])groups.forEach((group,index)=>{
        const lit=!vertices&&(active===4||active===index+1);
        for(const [start,end] of group){
          if((start===u||end===u)!==hidden)continue;
          line(start,end,lit?accents[index]:active?'#829bad':ink,lit?7:3,hidden?dash:undefined);
        }
      });
      if(vertices){
        [near,far].forEach((points,i)=>{
          const lit=active===3||active===i+1;
          for(const point of points)dot(point,lit?accents[i]:ink,lit?10:5);
        });
        const views=['そのまま','てまえ','おく','いっしょ'];
        return finish('かどを さがそう',active===3?'かくれた かども わすれずに。ぜんぶで いくつかな？':
          'てまえと おくに わけて、かどの しるしを かぞえよう。',
          'てまえと おくに しかくが ある ほねぐみ。かどの しるしは「'+views[active]+'」。',tabs(views,active));
      }
      const directions=['たて','よこ','高さ'],labels=q.edgeLengths?dims.map(n=>n+'cm'):directions;
      if(q.edgeLengths){
        text(d[0]-39,(d[1]+t[1])/2+7,labels[0],orange);
        text((a[0]+b[0])/2,a[1]+29,labels[1],blue);
        text(v[0]+39,(v[1]+w[1])/2+7,labels[2],teal);
      }
      const focus=active>=1&&active<=3?directions[active-1]+'の むき':active===4?'ぜんぶの むき':'ひご';
      const guide=q.edgeLengths&&dims.includes(q.edgeLength)?q.edgeLength+'cmの ひごを さがそう。':'むきごとに ひごを かぞえよう。';
      return finish('ひごを わけよう',guide+' てんせんは かくれた ひごだよ。',
        'しかくい ほねぐみ。'+focus+'を しめした ず。',tabs(['そのまま',...labels,'ぜんぶ'],active));
    }

    const values=q.diagram?.values;
    if(kind!=='cylinder'&&!Array.isArray(values))return null;
    const [a,b,c]=Array.isArray(values)?values:[];
    if(kind==='prism'&&![0,3,4].includes(a))return null;
    const round=kind==='cylinder'||kind==='cylinderVolume'||(kind==='prism'&&a===0);
    const triangle=kind==='prism'&&a===3,stack=kind!=='prism'&&kind!=='cylinder';
    let depth=4,width=6,height=4,radius=2;
    if(kind==='volume'){depth=a;width=b;height=c;}
    if(kind==='base'){
      // Only area is known. Pick a rectangular example with exactly that many cells.
      if(!Number.isInteger(a)||a<1||a>144)return null;
      depth=Math.floor(Math.sqrt(a));
      while(depth>1&&a%depth!==0)depth--;
      width=a/depth;height=b;
    }
    if(kind==='cylinderVolume'){radius=a;height=b;}
    if(![depth,width,height,radius].every(lengthOK))return null;
    const position=stack?state%(2*(height+1)):state%3;
    const layers=stack?position%(height+1):height;
    const above=stack?position>height:position===1;
    const side=!stack&&position===2;
    const cap=layers?gold:mint;
    const heightScale=(x,y,unit)=>{
      line([x,y],[x,y-height*unit],ink,2);
      for(let i=0;i<=height;i++)line([x-5,y-i*unit],[x+5,y-i*unit],ink,2);
      text(x+40,y-height*unit/2+7,height+'cm');
    };

    if(side){
      const w=round?174:246,h=round?174:164;
      put('rect',{x:220-w/2,y:120-h/2,width:w,height:h,fill:sky,stroke:ink,strokeWidth:3});
      for(const y of [120-h/2,120+h/2])line([220-w/2,y],[220+w/2,y],orange,6);
    }else if(round){
      const unit=Math.min(115/radius,188/(height+.72*radius)),rx=above?92:radius*unit,ry=above?rx:.36*rx;
      const x=212,y=120+height*unit/2,top=above?120:y-layers*unit;
      const rim=(cy,fill,stroke=ink,strokeDasharray)=>put('ellipse',{cx:x,cy,rx,ry,fill,stroke,strokeWidth:3,strokeDasharray});
      if(!above){
        if(layers<height){
          rim(y-height*unit,'none','#88a7bb',dash);
          for(const xx of [x-rx,x+rx])line([xx,y-height*unit],[xx,top],'#88a7bb',2,dash);
        }
        if(layers){
          put('path',{d:'M'+(x-rx)+' '+top+'V'+y+'a'+rx+' '+ry+' 0 0 0 '+(2*rx)+' 0V'+top+'Z',stroke:ink,strokeWidth:3,fill:sky});
          if(stack)for(let k=1;k<layers;k++){
            put('path',{d:'M'+(x-rx)+' '+(y-k*unit)+'a'+rx+' '+ry+' 0 0 0 '+(2*rx)+' 0',stroke:blue,strokeWidth:2,fill:'none'});
          }
        }
        if(stack)heightScale(x+rx+18,y,unit);
      }
      rim(top,cap);
      if(stack){
        line([x,top],[x+rx,top],orange,4);dot([x,top],orange,5);
        text(x+rx/2,top-7,radius+'cm',orange);
      }
    }else{
      const unit=Math.min(252/width,stack?163/depth:196/depth);
      const p=above?(i,j,k)=>[220+unit*(i-width/2),(stack?107:120)+unit*(depth/2-j)]:project(depth,width,height);
      const plane=k=>[p(0,0,k),p(width,0,k),p(width,depth,k),p(0,depth,k)];
      const [l,r,z,t]=plane(0),[lt,rt,zt,tt]=plane(height);
      if(!above&&layers<height){
        const corners=plane(layers);
        plane(height).forEach((point,i)=>{
          line(corners[i],point,'#88a7bb',2,dash);
          line(point,[rt,zt,tt,lt][i],'#88a7bb',2,dash);
        });
      }
      if(!stack){
        if(!above){
          face([l,r,rt,lt],sky);
          face(triangle?[r,t,tt,rt]:[r,z,zt,rt],'#6cb4df');
          line(l,t,ink,2,dash);line(t,triangle?r:z,ink,2,dash);line(t,tt,ink,2,dash);
        }
        face(triangle?[lt,rt,tt]:[lt,rt,zt,tt],gold);
      }else{
        if(!above){
          for(let k=0;k<layers;k++){
            const last=k===layers-1;
            for(let i=0;i<width;i++)face([p(i,0,k),p(i+1,0,k),p(i+1,0,k+1),p(i,0,k+1)],last?'#ffc46d':sky,ink,2);
            for(let j=0;j<depth;j++)face([p(width,j,k),p(width,j+1,k),p(width,j+1,k+1),p(width,j,k+1)],last?'#ec9148':'#6cb4df',ink,2);
          }
          heightScale(z[0]+16,z[1],(z[1]-zt[1])/height);
        }
        for(let i=0;i<width;i++)for(let j=0;j<depth;j++){
          face([p(i,j,layers),p(i+1,j,layers),p(i+1,j+1,layers),p(i,j+1,layers)],cap,ink,2);
        }
        if(kind==='base')text(220,l[1]+30,'底面積 '+a+'cm²',teal);
        else{
          text((l[0]+r[0])/2,l[1]+30,width+'cm');
          text(l[0]-40,(l[1]+t[1])/2+7,depth+'cm');
        }
      }
    }
    if(!stack){
      const views=['ななめから','うえから','まえから'];
      const guide=kind==='cylinder'?'うえから みると、そこの かたちが わかるよ。':'上から見た形と、正面から見た形を比べよう。底面と同じ形はどっちかな？';
      return finish('むきを かえて みよう',guide,views[position]+' みた かたち。'+(side?'上と下が線に見える。':
        round?'ふちが なめらかに つながっている。':triangle?'かどが 3つ ある。':'かどが 4つ ある。'),tabs(views,position));
    }
    const measure=round?'半径'+radius+'cm':kind==='base'?'底面積'+a+'平方センチメートル':'たて'+depth+'cm、横'+width+'cm';
    const guide=above||!layers?(round?'半径を使って、底面の円の面積を求めよう。':
      kind==='base'?'同じ底面積の例だよ。1ますは1cm²。高さ1cm分を積んでみよう。':'底面に1辺が1cmの立方体が何こ並ぶかな？'):
      layers===height?'上まで積めたね。底面積と高さを使って、体積を求めよう。':
        '今は'+layers+'だん。1だん積むと高さが1cm増えるよ。';
    return finish('1だんずつ 積もう',guide,measure+'、高さ'+height+'cmの立体。'+(above?'真上から見た底面。':layers+'だん積んだところ。'),
      [{label:'1だん 積む',step:Math.min(layers+1,height),disabled:above||layers===height},
       {label:'1だん とる',step:Math.max(layers-1,0),disabled:above||layers===0},
       {label:above?'ななめから':'上から見る',step:above?layers:layers+height+1}]);
  }
""";
}
