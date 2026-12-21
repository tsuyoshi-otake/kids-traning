namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string GeometryDiagramScript = """
  geometryDiagram(q,worked){
    const p=q.prompt,skill=q.skill,{put,line,box,label,draw,ink,blue,teal,orange}=this.diagramCanvas(skill);
    const polygon=points=>put('polygon',{points:points.join(' '),stroke:ink,strokeWidth:3,fill:'#dcf4ef'});
    const point=(cx,cy,fill=teal)=>put('circle',{cx,cy,r:5,fill});
    const note=(x,y,text,fill=ink)=>put('text',{x,y,fill,fontSize:17,fontWeight:900,textAnchor:'middle',
      stroke:'#fff',strokeWidth:4,paintOrder:'stroke'},text);
    const finish=()=>draw(196,p+(worked?' '+q.answer:''));
    const rad=deg=>deg*Math.PI/180;
    const result=worked?q.answer:'？';
    switch(skill){
      case 'space-vector-length':{
        const coords=p.match(/P\((\d+),(\d+),(\d+)\)、Q\((\d+),(\d+),(\d+)\)/);
        if(!coords)return null;
        const [a,b,c,d,e,f]=coords.slice(1).map(Number);
        const scale=Math.min(97/(e-b),97/(f-c),105/(d-a));
        // Project the three perpendicular displacements onto the page.
        const x=74+scale*(d-a),right=x+scale*.68*(e-b),y=166-scale*.36*(e-b),top=y-scale*(f-c);
        line(74,166,x,166);line(x,166,right,y);line(right,y,right,top);
        line(74,166,right,top,blue,4);
        point(74,166);point(right,top);
        note(71,189,'P('+[a,b,c]+')');note(right,top-12,'Q('+[d,e,f]+')');
        if(worked){
          note(x,189,d-a,teal);note(right-24,175,e-b,teal);note(right+20,y-41,f-c,teal);
        }
        return finish();
      }
      case 'quadratic-maximum-model':{
        const cord=p.match(/長さ(\d+)mのひもで長方形/);
        if(!cord)return null;
        const w=worked?112:194;
        box(180-w/2,42,w,112,'#dcf4ef',blue);
        note(180,25,'周り '+cord[1]+'m');
        note(180,105,worked?q.answer+'m²':'面積 ？',teal);
        note(180,181,worked?cord[1]/4+'m':'x m');
        note(146-w/2,105,worked?cord[1]/4+'m':'y m');
        return finish();
      }
      case 'coordinate-distance':case 'internal-coordinate':{
        const coords=p.match(/A\((\d+),(\d+)\)、B\((\d+),(\d+)\)/);
        if(!coords)return null;
        const [a,b,c,d]=coords.slice(1).map(Number),scale=Math.min(220/c,127/d);
        const x0=180-c*scale/2,x=n=>x0+scale*n,y=n=>158-scale*n;
        line(x0,8,x0,158);line(x0,158,334,158);
        note(x0-12,21,'y');note(337,178,'x');
        line(x(a),y(b),x(c),y(d),blue,3);
        for(const [m,n,name] of [[a,b,'A'],[c,d,'B']]){
          point(x(m),y(n));note(x(m)+(name==='A'?-32:6),y(n)-12,name+'('+m+','+n+')');
        }
        if(skill==='internal-coordinate'){
          const ratio=p.match(/AP:PB=(\d+):(\d+)/);
          if(!ratio)return null;
          const t=Number(ratio[1])/(Number(ratio[1])+Number(ratio[2])),u=x(a+(c-a)*t),v=y(b+(d-b)*t);
          point(u,v,orange);note(u+20,v+6,'P',orange);
        }
        return finish();
      }
      case 'chord-from-center':{
        const given=p.match(/x²\+y²=(\d+)を直線y=(\d+)/);
        if(!given)return null;
        const h=80*given[2]/Math.sqrt(+given[1]),dx=Math.sqrt(80*80-h*h);
        put('circle',{cx:170,cy:98,r:80,stroke:ink,strokeWidth:2,fill:'#eef9ff'});
        line(170,5,170,190);line(43,98,311,98);
        line(60,98-h,280,98-h,blue);line(170-dx,98-h,170+dx,98-h,teal,5);
        note(303,104-h,'y='+given[2],blue);
        return finish();
      }
      case 'square-area-expression':case 'quadratic-rectangle':{
        const edge=p.match(/1辺が([ax]) (cm|m)/),area=p.match(/(\d+)(cm|m)²/);
        const extra=p.match(/たてより(\d+)(?:cm|m)長/),perimeter=p.match(/周りは(\d+m)/);
        if(!edge&&(!area||!extra&&!perimeter))return null;
        const h=112,w=edge?h:192,l=180-w/2;
        box(l,40,w,h,'#dcf4ef');
        label(l-40,103,edge?edge[1]+edge[2]:'x '+area[2],ink,17);
        if(area){
          label(180,103,area[0],teal);
          label(180,179,extra?'(x + '+extra[1]+') '+area[2]:'？',blue,18);
          if(perimeter)label(180,25,'周り '+perimeter[1],ink,18);
        }
        return finish();
      }
      case 'base-area-times-height':{
        const dims=Array.from(p.matchAll(/(\d+)cm(²)?/g),m=>m[0]);
        if(dims.length<2)return null;
        if(p.includes('円柱')){
          put('path',{d:'M105 44V143A65 23 0 0 0 235 143V44Z',fill:'#c6e6fc',stroke:ink,strokeWidth:2});
          put('ellipse',{cx:170,cy:44,rx:65,ry:23,fill:'#b5edda',stroke:ink,strokeWidth:2});
          line(170,44,235,44,teal,3);point(170,44);note(203,35,dims[0]);
        }else{
          const tri=p.includes('三角柱');
          const face=tri?[[76,68],[222,68],[120,20]]:[[76,68],[222,68],[264,20],[118,20]];
          polygon([[76,68],[222,68],[222,168],[76,168]]);
          if(!tri)polygon([[222,68],[264,20],[264,120],[222,168]]);
          polygon(face);
          if(dims.length===2)note(147,57,dims[0],teal);
          else{note(150,88,dims[0],teal);note(74,36,dims[1],blue);}
        }
        note(p.includes('角柱')?282:305,115,dims.at(-1),orange);
        return finish();
      }
      case 'straight-angle':case 'vertical-angles':{
        const vertical=skill==='vertical-angles',angle=p.match(/が(\d+)度/);
        if(!vertical&&!angle)return null;
        const a=rad(angle?+angle[1]:60),dx=87*Math.cos(a),dy=87*Math.sin(a);
        line(24,98,336,98);line(180,98,180+dx,98-dy,blue,4);
        if(vertical)line(180,98,180-dx,98+dy,blue,4);
        point(180,98);
        note(265,71,angle?angle[1]+'°':'ア',blue);
        note(96,vertical?138:69,angle?result:'イ',orange);
        return finish();
      }
      case 'radian-arc':{
        const arc=p.match(/半径(\d+)cm、中心角π\/3ラジアン/);
        if(!arc)return null;
        const x=92+150*Math.cos(Math.PI/3),y=155-150*Math.sin(Math.PI/3);
        const curve='M'+x+' '+y+' A150 150 0 0 1 242 155';
        put('path',{d:curve+' H92Z',stroke:ink,strokeWidth:2,fill:'#dcf4ef'});
        put('path',{d:curve,stroke:teal,strokeWidth:5,fill:'none'});
        note(167,179,arc[1]+'cm');note(147,128,'π/3');
        note(281,91,(worked?q.answer:'k')+'π cm',teal);
        return finish();
      }
      case 'sector-area':{
        const match=p.match(/半径(\d+)cm、中心角90度/);
        if(!match)return null;
        put('path',{d:'M98 148 V18 A130 130 0 0 1 228 148 Z',stroke:ink,strokeWidth:3,fill:'#b8e8dc'});
        box(98,131,17,17,'#fff');note(163,176,match[1]+'cm');
        note(146,113,'90°');
        return finish();
      }
      case 'cube-edges':case 'similar-volume-ratio':{
        const cube=(x,y,s)=>{
          const d=s*.35;
          polygon([[x,y],[x+d,y-d],[x+s+d,y-d],[x+s+d,y+s-d],[x+s,y+s],[x,y+s]]);
          box(x,y,s,s,'#c2e5ff');
          line(x+s,y,x+s+d,y-d);
          if(worked)put('path',{d:'M'+x+' '+(y+s)+'l'+d+' '+(-d)+'v'+(-s)+'m0 '+s+'h'+s,
            fill:'none',stroke:teal,strokeWidth:2,strokeDasharray:'4 4'});
        };
        const edge=p.match(/辺が(\d+)cm/),factor=p.match(/長さが(\d+)倍/);
        if(edge){cube(110,51,101);note(160,176,edge[1]+'cm');}
        else if(factor){
          const k=+factor[1];cube(53,146-94/k,94/k);cube(185,52,94);
          note(76,175,'1');note(230,175,k);
        }else return null;
        return finish();
      }
      case 'triangle-angle-sum':case 'isosceles-base-angles':case 'isosceles-exterior-angle':{
        const angles=Array.from(p.matchAll(/(\d+)度/g),m=>+m[1]);
        const exterior=skill==='isosceles-exterior-angle',isosceles=skill!=='triangle-angle-sum';
        const left=exterior?180-angles[0]:isosceles?(180-(angles[0]||54))/2:angles[0]||45;
        const right=isosceles?left:angles[1]||64;
        const a=1/Math.tan(rad(left)),b=1/Math.tan(rad(right)),h=Math.min(122,238/(a+b));
        const x=180-(a+b)*h/2,t=x+a*h;
        polygon([[x,157],[t,157-h],[360-x,157]]);
        if(exterior){
          line(9,157,x,157,orange);note(x-28,142,angles[0]+'°',orange);
          note(x,181,'B');note(360-x,181,'C');note(t,146-h,'A');
        }else if(!isosceles){
          note(x+60,147,angles.length?left+'°':'ア');note(360-x-34,147,angles.length?right+'°':'イ');
        }
        if(isosceles){
          for(const base of [x,360-x]){
            const mid=(base+t)/2,dx=(t-base)/h;
            line(mid-6,157-h/2-6*dx,mid+6,157-h/2+6*dx,teal,3);
          }
          if(!exterior&&angles.length)note(x+32,147,result,orange);
        }
        if(angles.length)note(t,157-h+36,isosceles&&!exterior?angles[0]+'°':result,orange);
        else if(!isosceles)note(t,157-h+32,'ウ');
        return finish();
      }
      case 'parallelogram-adjacent-angles':{
        const angle=p.match(/(\d+)度/);
        if(!angle)return null;
        const dx=102/Math.tan(rad(+angle[1])),x=180-(190+dx)/2;
        polygon([[x,150],[x+190,150],[x+190+dx,48],[x+dx,48]]);
        note(x+47,135,angle[1]+'°',teal);note(x+162,135,result,orange);
        return finish();
      }
      case 'congruent-sides':case 'congruence-included-angle':case 'similar-side-length':case 'similar-area-ratio':{
        const ratio=p.match(/(\d+):(\d+)/),length=p.match(/(\d+)cm/),angle=p.match(/角D=(\d+)度/);
        for(let i=0;i<2;i++){
          const x=24+i*176,scale=i||!ratio?1:+ratio[1]/+ratio[2],a=rad(angle?+angle[1]:64);
          const b=x+127*scale,c=x+112*scale*Math.cos(a),y=145-112*scale*Math.sin(a);
          polygon([[x,145],[b,145],[c,y]]);
          line(x,145,b,145,teal,4);
          if(!ratio){
            note(x-7,164,i?'D':'A');note(b+7,164,i?'E':'B');note(c,y-9,i?'F':'C');
            if(p.includes('AC=DF'))line(x,145,c,y,blue,4);
            if(angle)note(x+44,130,angle[1]+'°');
          }
          if(length)note((x+b)/2,186,i?result:length[1]+'cm',i?orange:teal);
          else if(ratio)note((x+b)/2,173,ratio[i+1]);
        }
        return finish();
      }
      case 'inscribed-angle':case 'circumradius':{
        const angle=p.match(/(\d+)度/),side=p.match(/BC=(\d+)cm/);
        if(!angle)return null;
        const a=rad(+angle[1]/(side?1:2)),dx=78*Math.sin(a),y=94+78*Math.cos(a);
        put('circle',{cx:180,cy:94,r:78,stroke:ink,strokeWidth:2,fill:'#eef9ff'});
        for(const x of [180-dx,180+dx]){
          line(180,16,x,y,teal,3);line(180,94,x,y,blue,3);point(x,y);
        }
        point(180,16);point(180,94,blue);
        note(180,64,side?angle[1]+'°':result,teal);
        if(side){
          line(180-dx,y,180+dx,y);note(180,186,side[1]+'cm');note(228,114,'r',blue);
        }else note(180,124,angle[1]+'°',blue);
        return finish();
      }
      case 'pythagorean-hypotenuse':case 'pythagorean-leg':case 'sine-lengths':case 'tangent-lengths':case 'slope-height':{
        const leg=p.match(/斜辺は(\d+)cm、他の1辺は(\d+)cm/),field=p.match(/たて(\d+)m、横(\d+)m/);
        const sides=p.match(/辺が(\d+)(?:cm)?と(\d+)/),sine=p.match(/斜辺が(\d+)cm.*向かいの辺が(\d+)cm/);
        const tangent=p.match(/AC=(\d+)cm、BC=(\d+)cm/),hill=p.match(/30度の角度で長さ(\d+)m/);
        const data=leg||field||sides||sine||tangent;
        if(!data&&!hill)return null;
        const a=hill?+hill[1]:+data[1],b=hill?a/2:+data[2];
        const w=leg||sine||hill?Math.sqrt(a*a-b*b):tangent?a:b,h=leg||sine||tangent||hill?b:a;
        const scale=Math.min(213/w,117/h),l=180-w*scale/2,r=360-l,y=153-h*scale;
        if(field)box(l,y,r-l,153-y,'#fff');
        polygon([[l,153],[r,153],[r,y]]);box(r-14,139,14,14,'white');
        note(180,177,leg?result:hill||sine?'':w+(field?'m':''),leg?orange:ink);
        note(r+32,(153+y)/2+7,hill?result:h+(field?'m':''),hill?orange:ink);
        note(165,(153+y)/2-10,leg||sine||hill?a+(hill?'m':''):sides?result:field?'？':'',teal);
        if(sine||tangent||hill)note(l-15,152,hill?'30°':'A');
        if(tangent){note(r+12,y,'B');note(r+13,170,'C');}
        return finish();
      }
      case 'area-included-angle':case 'cosine-rule-acute':case 'cosine-rule-obtuse':case 'angle-bisector':case 'sine-rule':{
        const bisect=p.match(/ABが(\d+)cm、ACが(\d+)cm、BCが(\d+)cm/);
        const included=p.match(/長さ(\d+)cmと(\d+)cm.*角が(\d+)度/)||p.match(/AB=(\d+)、AC=(\d+)、角Aは(\d+)度/);
        const sine=p.match(/角Aが30度、角Bが45度、BC=(\d+)cm/);
        if(!bisect&&!included&&!sine)return null;
        const [ab,ac,bc]=bisect?bisect.slice(1).map(Number):included?included.slice(1).map(Number):
          [2*Math.sin(rad(105)),Math.SQRT2,1];
        const a=included?rad(bc):Math.acos((ab*ab+ac*ac-bc*bc)/(2*ab*ac));
        const dx=ac*Math.cos(a),h=ac*Math.sin(a),width=Math.max(ab,dx)-Math.min(0,dx);
        const s=Math.min(232/width,106/h),x=180-width*s/2-Math.min(0,dx)*s,b=x+ab*s,c=x+dx*s,y=145-h*s;
        polygon([[x,145],[b,145],[c,y]]);
        note(x-13,157,'A');note(b+13,157,'B');note(c,y-10,'C');
        if(!sine)note((x+b)/2,174,ab);
        note((x+c)/2-22,(145+y)/2-7,sine?'k√2':ac);
        if(bisect){
          const t=ab/(ab+ac),u=b+(c-b)*t,v=145+(y-145)*t;
          line(x,145,u,v,teal,3);point(u,v);note(u+18,v,'D',teal);note(Math.max(b,c)+44,(145+y)/2+6,bc);
        }else{
          note(x+45,132,sine?'30°':bc+'°',teal);
          if(sine){note(b-32,132,'45°',teal);note((b+c)/2+22,(145+y)/2,sine[1]);}
        }
        return finish();
      }
      default:return null;
    }
  }
""";
}
