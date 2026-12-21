namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Present the stated locations, readings and dimensions. A diagram must
    // not supply the word being assessed by a language or vocabulary task.
    private const string AppliedDiagramScript = """
  appliedDiagram(q,worked){
    const p=q.prompt,{put,line,box,label,draw,ink,blue,teal,orange}=this.diagramCanvas(q.skill);
    const finish=(height=178)=>draw(height,p+(worked?' '+q.answer:''));
    const dot=(cx,cy,r=6,fill=teal)=>put('circle',{cx,cy,r,fill});
    const place=(x,y,name)=>{
      box(x-50,y-19,100,38,'#e1f6eb',teal,7);
      label(x,y+7,name,ink,18);
    };
    switch(q.skill){
      case 'data-range':{
        const ends=p.match(/最小値が(\d+)、最大値が(\d+)/);
        if(!ends)return null;
        // No quartiles were specified. Only show the two known endpoints.
        line(54,63,306,63,teal,5);
        for(const [x,text,value] of [[54,'最小値',ends[1]],[306,'最大値',ends[2]]]){
          line(x,45,x,80);label(x,29,text,ink,18);label(x,105,value,blue);
        }
        label(180,50,worked?q.answer:'？',teal);
        return finish(116);
      }
      case 'independent-choices':{
        const roads=p.match(/家から駅まで道が(\d+)本、駅から図書館まで道が(\d+)本/);
        if(!roads)return null;
        for(const [x,n,color] of [[45,+roads[1],blue],[180,+roads[2],teal]]){
          for(let i=0;i<n;i++){
            const h=(2*i-n+1)*104/Math.max(1,n-1);
            put('path',{d:'M'+x+' 85q67.5 '+h+' 135 0',stroke:color,strokeWidth:3,fill:'none'});
          }
        }
        for(const [x,text] of [[45,'家'],[180,'駅'],[315,'図書館']]){
          box(x-31,66,62,38,'#fff7df',ink,7);label(x,92,text,ink,17);
        }
        return finish(164);
      }
      case 'map-distances':{
        // Compare only routes drawn on the same map. Different scales need
        // two independent scale bars, not a shared axis.
        if(p.includes('地図ア')){
          const maps=Array.from(p.matchAll(/地図([アイ])は縮尺(\d+万分の1)で[^、。]*?(\d+)cm/g));
          if(maps.length!==2)return null;
          maps.forEach((m,i)=>{
            const y=57+82*i;
            label(180,y-26,'地図'+m[1]+'　'+m[2],ink,18);
            const end=49+30*Number(m[3]);
            line(49,y,end,y,teal,3);
            label(end+35,y+5,m[3]+'cm',teal,16);
          });
          return finish(154);
        }
        const lengths=Array.from(p.matchAll(/(\d+)cm/g),m=>+m[1]);
        const key=p.match(/1cmが実際の(\d+m)/),ratio=p.match(/縮尺(\d+万\d*分の1)/);
        if(key)lengths.shift();
        if(ratio){
          const given=p.match(/([\d.]+(?:cm|km))/);
          if(!given)return null;
          for(const i of [0,1]){
            const y=49+86*i;
            label(65,y+5,i?'実際':'地図',ink,18);
            line(121,y,319,y,teal,4);
            for(const x of [121,319])line(x,y-7,x,y+7);
            const known=given[1].endsWith('cm')?0:1;
            label(220,y-12,known===i?given[1]:worked?q.answer:'？',blue,18);
          }
          label(220,90,ratio[1],teal,17);
          return finish(152);
        }
        if(!lengths.length||lengths.length>2||!lengths.every(n=>n>0&&n<=15))return null;
        const via=p.includes('公園を通って'),width=230/(via?lengths[0]+lengths[1]:Math.max(...lengths));
        const names=p.includes('駅から公園')?['公園','学校']:p.includes('山に')?['川ぞい','山ぞい']:
          p.includes('駅前')?['駅前','川ぞい']:p.includes('家から')?['家→学校','学校→店']:['地図'];
        if(key)label(180,26,'1cm ＝ '+key[1],blue,18);
        if(via){
          const middle=65+lengths[0]*width;
          line(65,102,middle,102,blue,5);line(middle,102,295,102,teal,5);
          [65,middle,295].forEach((x,i)=>{dot(x,102);label(x,138,['学校','公園','池'][i]);});
          label((65+middle)/2,82,lengths[0]+'cm');label((295+middle)/2,82,lengths[1]+'cm');
        }else lengths.forEach((n,i)=>{
          const y=79+i*64;
          label(48,y+6,names[i],ink,17);line(100,y,100+n*width,y,teal,4);
          for(let j=0;j<=n;j++)line(100+j*width,y-7,100+j*width,y+7);
          label(100+n*width/2,y-16,n+'cm',teal,19);
        });
        return finish(lengths.length===1?104:159);
      }
      case 'map-direction':case 'map-directions':case 'route-order':{
        const turn=p.includes('右に直角'),north=p.includes('学校は 駅の 北'),route=q.skill==='route-order';
        const park=p.includes('すぐ 右')||p.includes('すぐ左');
        if(!park&&!north&&!turn&&!route)return null;
        if(!route){
          label(28,24,'北',blue,18);
          put('path',{d:'M28 33l-9 16 9 -4 9 4z',fill:blue});line(28,37,28,73,blue,3);
        }
        if(turn){
          put('path',{d:'M126 122 V47 H284 M266 33 L284 47 L266 61',fill:'none',stroke:teal,strokeWidth:6});
          place(126,135,'学校');
        }else if(north){
          line(180,42,180,130,blue,4);place(180,40,'学校');place(180,130,'駅');
        }else if(route){
          line(62,106,180,51,blue,4);line(180,51,300,106,blue,4);
          place(62,106,'学校');place(180,51,'郵便局');place(300,106,'公園');
        }else{
          const left=p.includes('すぐ左');
          line(98,90,286,90,blue,4);
          place(98,90,left?'公園':'学校');place(286,90,left?'学校':'公園');
        }
        if(worked&&!route)label(310,153,q.answer,orange);
        return finish();
      }
      case 'classify-landforms':{
        if(!p.includes('三方を海'))return null;
        box(6,5,348,164,'#b7e4ff',blue,8);
        put('path',{d:'M6 5H106L133 51L205 60L277 87L260 117L164 106L102 119L92 169H6Z',fill:'#b2edbf',stroke:teal,strokeWidth:2});
        label(53,90,'陸',teal);label(305,48,'海',blue);
        return finish();
      }
      case 'read-location':{
        // Preserve the English reading task until the learner has answered.
        if(!worked)return null;
        if(p.includes('library is next to the station')){
          place(116,66,'library');place(224,66,'station');
        }else if(p.includes('park is near the river')){
          line(12,79,348,79,'#8bd5f5',34);label(83,86,'river');
          place(217,46,'park');place(217,120,'school');
        }else return null;
        return finish(150);
      }
      case 'read-timetable':{
        const times=Array.from(p.matchAll(/(\d+)時(?:(\d+)分)?/g),m=>m[1]+':'+(m[2]||'00').padStart(2,'0'));
        if(times.length<3||times.length>4)return null;
        const separate=p.includes('昼は');
        if(!separate&&times[3]===times[2])times[3]=worked?q.answer:'？';
        const width=334/times.length;
        label(180,25,'出発時刻',ink,19);
        times.forEach((time,i)=>{
          const x=13+width*i;
          box(x,39,width,51,separate&&i>1?'#ffeac4':'#e1f6ff');
          label(x+width/2,72,time,blue,time.length>5?14:20);
        });
        if(separate){label(96,116,'朝',blue,18);label(264,116,'昼',orange,18);}
        return finish(separate?128:105);
      }
      case 'line-chart-scale':{
        const [a,b,c,d]=p.match(/\d+/g).map(Number),temp=p.includes('度');
        const steps=temp?c:d;
        if(!Number.isInteger(steps)||steps<1||steps>8)return null;
        line(119,18,119,154);
        for(let i=0;i<=steps;i++){
          const y=154-i*132/steps;
          line(108,y,285,y,i===0||i===steps?ink:'#8eb1c2');
          if(!i||i===steps||worked)label(67,y+6,temp?(a+i*(b-a)/steps)+'度':
            i===steps&&!worked?'？':(c+i*b)+'cm',blue,17);
        }
        const y=154-132/steps;
        put('path',{d:'M289 '+y+'h10V154h-10',stroke:orange,strokeWidth:2,fill:'none'});
        label(329,(y+154)/2+6,temp?worked?q.answer:'？度':b+'cm',orange,17);
        if(!temp)dot(256,22);
        return finish();
      }
      case 'line-chart-direction':case 'line-chart-change':{
        const records=Array.from(p.matchAll(/(\d+時|[月火水木]曜)に(\d+)(cm|度)/g));
        if(records.length<2){
          const dy=p.includes('右上がり')?-70:p.includes('右下がり')?70:p.includes('水平')?0:null;
          if(dy===null)return null;
          line(40,12,40,146);line(40,146,336,146);
          line(78,78-dy/2,298,78+dy/2,teal,5);dot(78,78-dy/2);dot(298,78+dy/2);
          return finish(156);
        }
        const values=records.map(m=>+m[2]),lo=Math.min(...values),range=Math.max(...values)-lo;
        const points=values.map((v,i)=>[52+256*i/(values.length-1),123-82*(v-lo)/(range||1)]);
        line(22,13,22,141);line(22,141,338,141);
        put('polyline',{points:points.join(' '),stroke:teal,strokeWidth:4,fill:'none'});
        points.forEach(([x,y],i)=>{
          dot(x,y);label(x,y-12,values[i]+records[i][3],teal,17);label(x,165,records[i][1],ink,17);
        });
        return finish();
      }
      case 'band-chart-part':{
        const [a,b]=p.match(/\d+/g).map(Number),end=p.includes('そこから')?b:a+b;
        const x=n=>20+3.2*n;
        box(20,45,320,46,'#fff');
        box(20,45,x(a)-20,46,'#ef9c87');box(x(a),45,x(end)-x(a),46,'#97cdfd');
        label(20,32,'0',ink,17);label(328,32,'100%',ink,17);
        if(p.includes('そこから')){
          label(x(a),32,a+'%',ink,17);label(x(end),32,end+'%',ink,17);
          label(x((a+end)/2),75,worked?q.answer:'？',ink,18);
        }else{
          label(x(a/2),75,a+'%',ink,18);label(x((a+end)/2),75,b+'%',ink,18);
          label(x((100+end)/2),75,worked?q.answer:'？',ink,18);
        }
        return finish(105);
      }
      case 'pie-chart-angle':{
        const part=p.match(/(\d+)%/);
        if(!part||+part[1]>50)return null;
        const a=+part[1]*Math.PI/50,x=168+76*Math.sin(a),y=88-76*Math.cos(a);
        put('circle',{cx:168,cy:88,r:76,fill:'white',stroke:ink,strokeWidth:2});
        put('path',{d:'M168 88V12A76 76 0 0 1 '+x+' '+y+'Z',stroke:teal,strokeWidth:2,fill:'#aae8dc'});
        label(205,65,part[0],ink,17);label(296,107,worked?q.answer:'？度',teal,18);
        return finish();
      }
      case 'slope-from-points':{
        const points=Array.from(p.matchAll(/\((\d+),\s*(\d+)\)/g),m=>[+m[1],+m[2]]);
        if(points.length!==2)return null;
        const [[a,b],[c,d]]=points;
        if(c<=a||d<=b)return null;
        const x=n=>41+n*231/c,y=n=>149-n*116/d;
        line(41,6,41,149);line(41,149,336,149);
        label(26,162,'0',ink,16);label(340,168,'x',ink,16);label(24,16,'y',ink,16);
        line(x(a),y(b),x(c),y(d),teal,4);
        for(const [m,n] of points){
          dot(x(m),y(n));label(x(m)-20,y(n)-13,'('+m+', '+n+')',ink,17);
        }
        if(worked){
          line(x(a),y(b),x(c),y(b),blue,3);line(x(c),y(b),x(c),y(d),orange,3);
          label((x(a)+x(c))/2,y(b)+22,c-a,blue,17);label(x(c)+22,(y(b)+y(d))/2,d-b,orange,17);
        }
        return finish();
      }
      case 'area-polynomial-curves':case 'integral-absolute-value':{
        const poly=p.match(/y=x²と直線y=(\d+)x/),abs=p.match(/y=\|x-(\d+)\|とx軸、直線x=0、x=(\d+)/);
        if(!poly&&!abs)return null;
        const turn=poly?0:238*abs[1]/abs[2],base=148;
        const boundary=poly?'M48 148 Q167 148 286 28Z':'M48 148 V88 L'+(48+turn)+' 148 L286 28 V148Z';
        put('path',{d:boundary,stroke:teal,strokeWidth:3,fill:'#c0ecdf'});
        line(48,7,48,base);line(27,base,338,base);
        label(34,166,'0',ink,16);label(338,167,'x',ink,16);label(24,25,'y',ink,16);
        if(poly){
          label(108,57,'y='+poly[1]+'x',teal,17);label(289,103,'y=x²',teal,17);
        }else{
          label(140,48,'y=|x−'+abs[1]+'|',teal,18);
          label(48+turn,169,abs[1],ink,16);label(286,169,abs[2],ink,16);
        }
        return finish(178);
      }
      case 'disk-volume':{
        const root=p.match(/y=√xとx軸と直線x=(\d+)/);
        if(root){
          put('path',{d:'M47 146 Q47 35 283 35 V146Z',stroke:teal,strokeWidth:3,fill:'#b9eade'});
          line(47,9,47,146);line(26,146,338,146);
          label(32,165,'0',ink,16);label(338,168,'x',ink,16);label(283,168,root[1],ink,16);
          label(119,37,'y=√x',teal,18);
        }else if(p.includes('花瓶')&&p.includes('√(x＋1)')&&p.includes('8cm')){
          const edge=[];
          for(let i=0;i<=32;i++)edge.push([180+26*Math.sqrt(1+i/4),149-i*4]);
          const back=edge.map(([x,y])=>[360-x,y]).reverse();
          put('polygon',{points:edge.concat(back).join(' '),fill:'#c3effc',stroke:blue,strokeWidth:2});
          line(180,149,180,12);line(180,85,180+26*Math.sqrt(5),85,teal,4);
          label(283,78,'√(x＋1)',teal,17);label(73,79,'8cm',ink,18);
          line(98,21,98,149,ink,2);
          label(180,170,'底',ink,17);
        }else if(p.includes('旋盤')&&p.includes('1＋x/2')&&p.includes('長さ4cm')){
          put('polygon',{points:'84,65 276,17 276,161 84,113',fill:'#b8e8dc',stroke:teal,strokeWidth:3});
          line(42,89,328,89);label(335,95,'x',ink,17);
          line(180,41,180,89,blue,3);label(225,71,'1＋x/2',blue,17);
          label(180,161,'4cm',ink,17);
        }else if(p.includes('直径10cmの球')&&p.includes('下に1cm')){
          put('circle',{cx:171,cy:89,r:79,stroke:blue,strokeWidth:2,fill:'#e0f3ff'});
          put('path',{d:'M123.6 25.8 A79 79 0 0 1 218.4 25.8Z',stroke:orange,strokeWidth:2,fill:'#ffdd93'});
          line(171,89,171,10);line(171,89,250,89,teal,3);
          label(210,111,'5cm',teal,17);line(217,18,264,18,orange);
          label(288,25,'1cm',orange,17);
        }else return null;
        return finish(181);
      }
      case 'sine-area':{
        const factor=p.match(/y=(\d+)sin x/);
        if(!factor)return null;
        for(const i of [0,1]){
          const points=Array.from({length:65},(_,j)=>[40+142*(i+j/64),91-56*Math.sin((i+j/64)*Math.PI)]);
          put('polygon',{points:points.join(' '),stroke:teal,strokeWidth:2,fill:i?'#ffe3a8':'#b6edda'});
        }
        line(40,9,40,164);line(22,91,343,91);
        label(26,112,'0',ink,16);label(171,115,'π',ink,17);label(328,112,'2π',ink,17);
        label(22,40,factor[1],ink,16);label(20,151,'−'+factor[1],ink,16);
        return finish();
      }
      case 'washer-volume':{
        const factor=p.match(/0≦x≦3、x≦y≦(\d+)x/);
        if(!factor)return null;
        const low=149-120/factor[1];
        put('polygon',{points:'53,149 270,29 270,'+low,fill:'#aae8dc',stroke:teal,strokeWidth:3});
        line(53,5,53,149);line(33,149,339,149);
        label(37,165,0,ink,16);label(270,168,3,ink,16);label(338,169,'x',ink,16);
        label(154,62,'y='+factor[1]+'x',teal,18);label(301,low+5,'y=x',teal,18);
        return finish();
      }
      case 'visual-scale':{
        if(!p.startsWith('棒グラフで100と110を比較'))return null;
        for(const n of [90,100,110]){
          const y=145-(n-90)*6;
          line(67,y,338,y,ink,1.5);label(40,y+6,n,ink,17);
        }
        box(109,85,62,60,'#9ad3eb');box(217,25,62,120,'#a6ecde');
        return finish(159);
      }
      case 'design-dimensions':{
        const photo=p.match(/縦(\d+)cmの写真に、上下それぞれ(\d+)cm/);
        if(photo){
          const margin=140*photo[2]/(+photo[1]+2*photo[2]);
          box(92,12,152,140,'#fff');
          box(92,12+margin,152,140-2*margin,'#c2ecff');
          label(168,89,photo[1]+'cm');
          for(const y of [29,153])label(284,y,photo[2]+'cm',blue,18);
          return finish(167);
        }
        const shelf=p.match(/幅が(\d+)cm.*箱を2個.*間に(\d+)cm、左右の端に各(\d+)cm/);
        const board=p.match(/幅(\d+)cmの板.*仕切りを3枚.*合計(\d+)cm/);
        const stand=p.match(/幅(\d+)cm.*本立て.*左右に各(\d+)cm/);
        if(!shelf&&!board&&!stand)return null;
        const total=+(shelf||board||stand)[1],scale=308/total;
        const parts=shelf?[+shelf[3],null,+shelf[2],null,+shelf[3]]:board?[null,null,null,+board[2]]:[+stand[2],null,+stand[2]];
        const size=(total-parts.reduce((a,b)=>a+(b||0),0))/parts.filter(n=>n===null).length;
        label(180,25,total+'cm');
        put('path',{d:'M26 48V37H334V48',stroke:ink,strokeWidth:2,fill:'none'});
        let x=26;
        for(const part of parts){
          const gap=part!==null,width=(gap?part:size)*scale;
          box(x,56,width,37,gap?'#ffda8b':'#c2ecff');
          label(x+width/2,gap?122:81,gap?part+'cm':worked?q.answer:'？',gap?orange:blue,17);
          x+=width;
        }
        return finish(137);
      }
      default:return null;
    }
  }
""";
}
