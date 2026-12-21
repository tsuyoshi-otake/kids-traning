namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Draw only the experimental setup. The outcome belongs to feedback.
    private const string ScienceDiagramScript = """
  scienceDiagram(q,worked){
    const p=q.prompt,{put,line,box,label,draw,bars,flow,ink,blue,teal,orange}=this.diagramCanvas(q.skill);
    const finish=(height=176)=>draw(height,p+(worked?' '+q.answer:''));
    const dot=(cx,cy,r,fill)=>put('circle',{cx,cy,r,fill});
    switch(q.skill){
      case 'weight-shape':case 'weight-parts':{
        const split=p.includes('手に'),paper=p.includes('紙を'),pieces=p.includes('2つに 分け'),container=p.startsWith('空の はこ');
        const weights=p.match(/\d+g/g);
        if(split&&weights?.length!==3)return null;
        for(const x of [84,272]){
          box(x-72,85,144,9,'#b5deeb',blue);
          box(x-54,94,108,38,'#fff',blue,6);
          if(paper){
            const width=x===84?110:55;
            for(let i=0;i<(x===84?1:4);i++)box(x-width/2,80-i*5,width,5,'#ebf3ff',blue);
          }else if(container){
            if(x===272)dot(x,46,27,'#c88850');
            box(x-51,53,102,32,'#f8d99f','#87552d');
          }else if(x===84)dot(x,55,30,'#c88850');
          else if(pieces)for(const dx of [-24,24])dot(x+dx,64,21,'#c88850');
          else put('ellipse',{cx:x,cy:72,rx:65,ry:13,fill:'#c88850'});
          const start=weights?.[0]||'もと',end=split||container?weights[1]:worked?weights?.[0]||'おなじ':'？';
          label(x,121,x===84?start:end,teal,19);
        }
        if(split){dot(268,23,10,'#c88850');label(309,30,weights[2],ink,18);}
        return finish(142);
      }
      case 'force-distance':case 'sunlight-temperature':{
        if(p.includes('ゴム')){
          for(const [y,x] of [[36,144],[102,265]]){
            line(28,y-23,28,y+18,ink,5);line(28,y,x,y,orange,5);
            box(x,y-18,61,27,'#bce4ff',blue,6);
            for(const dx of [12,48])dot(x+dx,y+14,7,ink);
          }
          return finish(134);
        }
        const wind=q.skill==='force-distance',names=wind?['弱い風','強い風']:['日なた','日かげ'];
        const readings=Array.from(p.matchAll(wind?/(\d+)m/g:/(\d+)度/g),m=>+m[1]);
        return readings.length===2?bars(names.map((name,i)=>[name,readings[i]]),wind?'m':'度'):null;
      }
      case 'butterfly-growth':{
        const larva=p.includes('はじめの すがた');
        return flow(['たまご',worked||!larva?'ようちゅう':'？',worked||larva?'さなぎ':'？','せいちゅう']);
      }
      case 'insect-anatomy':{
        if(!worked)return null;
        for(const y of [54,87,120])for(const sign of [-1,1]){
          line(161,86,161+sign*55,y,teal,4);
          line(161+sign*55,y,161+sign*75,y+8,teal,4);
        }
        dot(161,35,23,'#fbd18e');dot(161,86,27,'#6ed2ab');
        put('ellipse',{cx:161,cy:140,rx:24,ry:26,fill:'#9cd8f9'});
        for(const [y,name] of [[35,'あたま'],[86,'むね'],[140,'はら']]){
          line(190,y,263,y,ink,1.5);label(304,y+6,name,ink,18);
        }
        label(43,93,'あし',teal,18);
        return finish();
      }
      case 'air-compression':{
        if(p.includes('あわ'))return null;
        const marks=p.match(/(\d+)(?:から|目もり、強くおすと)(\d+)/);
        const water=p.startsWith('同じ強さ'),given=water||marks||worked;
        for(const i of [0,1]){
          const y=10+i*61,amount=marks?+marks[i+1]:i===0?60:40,w=amount*3;
          label(46,y+27,water?(i?'空気':'水'):marks&&p.includes('強く')?(i?'強く':'弱く'):(i?'おす':'もと'),ink,18);
          box(92,y,191,42,'#fff',ink,4);
          if(i&&!given){label(182,y+29,'？',teal);continue;}
          box(94,y+2,w,38,water&&!i?'#99d7fc':'#ffdf95',teal);
          line(94+w,y,94+w,y+42,ink,6);line(94+w,y+21,335,y+21,ink,5);
          if(marks)label(94+w/2,y+28,amount,ink,20);
          else if(!(water&&!i))for(let j=0;j<8;j++)dot(94+(j%4+.5)*w/4,y+(j<4?12:30),3,orange);
        }
        return finish(123);
      }
      case 'evaporation-comparison':{
        const levels=p.match(/朝が(\d+)目もり、夕方が(\d+)目もり/);
        if(levels)return bars([['朝',+levels[1]],['夕方',+levels[2]]],'目もり');
        for(const i of [0,1]){
          const x=90+i*180;
          const empty=i&&p.includes('からの皿');
          put('path',{d:'M'+(x-73)+' 44q73 65 146 0Z',fill:'#fff',stroke:ink,strokeWidth:3});
          if(!empty)put('ellipse',{cx:x,cy:45,rx:61,ry:10,fill:'#86d9ff',stroke:blue});
          label(x,103,empty?'から':'水',blue,18);
        }
        return finish(113);
      }
      case 'water-state':return worked?flow(['水','水蒸気','水']):null;
      case 'pendulum-time':case 'pendulum-conditions':{
        const lengths=p.includes('長さ25cm'),heavy=p.includes('重くして');
        if(lengths||heavy){
          for(const [i,x] of [94,266].entries()){
            const h=lengths?(i?104:26):90;
            line(x-45,14,x+45,14);line(x,14,x,14+h);
            dot(x,14+h,heavy&&i?24:13,teal);
            label(x,156,lengths?(i?'1m':'25cm'):(i?'重い':'軽い'),ink,18);
          }
          return finish();
        }
        line(135,12,225,12,ink,4);
        for(const x of [97,263]){
          line(180,12,x,90,blue,2);dot(x,90,13,blue);
        }
        put('path',{d:'M97 90A114 114 0 0 0 263 90',fill:'none',stroke:teal,strokeWidth:3,strokeDasharray:'5 4'});
        const oneWay=p.includes('これで何往復');
        label(180,83,'行き →',blue,18);
        if(!oneWay||worked)label(180,111,'← 帰り',orange,18);
        label(180,157,oneWay&&!worked?'何往復？':'行って もどると 1往復',ink,18);
        return finish();
      }
      case 'germination-rate':case 'germination-conditions':{
        const seeds=Array.from(p.matchAll(/(\d+)個中(\d+)個/g));
        if(seeds.length===2){
          const cols=Math.max(...seeds.map(m=>+m[1])),step=258/cols;
          if(cols>20)return null;
          for(const [i,[,total,n]] of seeds.entries()){
            const y=23+i*44;
            label(46,y+6,p.includes('水あり')?(i?'水なし':'水あり'):(i?'イ':'ア'),ink,16);
            for(let j=0;j<+total;j++)put('circle',{cx:89+(j+.5)*step,cy:y,r:Math.min(9,step*.4),fill:j<+n?teal:'#fff',stroke:teal,strokeWidth:1.6});
          }
          label(180,107,'● 発芽した種子　○ まだの種子',ink,16);
          return finish(118);
        }
        const wet=p.includes('水のある組');
        for(const i of [0,1]){
          const x=87+186*i;
          box(x-75,7,150,62,'#fffbf0',blue,7);
          if(wet&&!i)box(x-72,42,144,24,'#a4ddfc',blue);
          for(let j=-1;j<=1;j++)put('ellipse',{cx:x+j*39,cy:50,rx:11,ry:7,fill:'#9e6539'});
          label(x,96,wet?(i?'水なし':'水あり'):(i?'冷たい場所':'温かい場所'),ink,18);
        }
        label(180,131,wet?'同じ空気・同じ温度':'同じ水・同じ空気',teal,17);
        return finish(142);
      }
      case 'plant-growth-records':{
        const cm=Array.from(p.matchAll(/(\d+)cm/g),m=>+m[1]);
        if(!cm.length)return null;
        const names=cm.length===2?['前','後']:['ア 前','ア 後','イ 前','イ 後'];
        return bars(cm.map((n,i)=>[names[i],n]),'cm');
      }
      case 'moon-phases':case 'moon-light':{
        if(p.includes('月の右側に太陽')){
          dot(290,52,31,'#ffd263');dot(71,52,34,ink);
          if(worked)put('path',{d:'M71 18A34 34 0 0 1 71 86Z',fill:'#ffdc76'});
          for(const y of [40,65])put('path',{d:'M239 '+y+'h-115m10 -6 -10 6 10 6',stroke:orange,strokeWidth:3,fill:'none'});
          label(71,114,'月');label(290,114,'太陽');
          return finish(125);
        }
        if(!worked&&(!p.includes('日ごとに大きく')&&!p.includes('半分だけ')))return null;
        if(worked){
          dot(49,55,30,'#ffd263');
          for(const y of [42,69])put('path',{d:'M89 '+y+'h57m-10 -6 10 6 -10 6',stroke:orange,strokeWidth:3,fill:'none'});
          dot(193,55,33,ink);put('path',{d:'M193 22A33 33 0 0 0 193 88Z',fill:'#ffdc76'});
          label(49,111,'太陽',ink,18);label(193,111,'月',ink,18);
          label(116,29,'光',orange,16);label(292,47,'光が当たる',ink,17);label(292,72,'側が明るい',ink,17);
        }else{
          const xs=p.includes('半分')?[180]:[62,180,298];
          for(const x of xs){
            dot(x,54,37,ink);
            const curve=x===180?'Z':'A21 37 0 0 '+(x===62?0:1)+' '+x+' 17Z';
            put('path',{d:'M'+x+' 17A37 37 0 0 1 '+x+' 91'+curve,fill:'#ffe085'});
          }
          label(180,118,'地球から 見たようす',blue,17);
        }
        return finish(130);
      }
      case 'cloud-movement':{
        const mountain=p.includes('山の北'),port=p.includes('港の西');
        if(!mountain&&!port&&!p.includes('町の西'))return null;
        for(const i of [0,1]){
          const x=89+i*182;
          box(x-83,7,166,119,'#e1f5ff',blue,6);
          const cx=x+(mountain||i?0:-48),cy=mountain?(i?100:33):42;
          for(const [dx,dy] of [[-14,0],[0,-7],[15,0]])dot(cx+dx,cy+dy,13,'#8baec5');
          label(x,74,mountain?'山':port?'港':'町',ink,18);
          label(x,151,port?(i?'1時間後':'はじめ'):(i?'正午':'午前9時'),teal,18);
        }
        return finish(163);
      }
      case 'food-chain':
        if(p.includes('草→バッタ→カエル'))return flow(['草','バッタ','カエル']);
        if(p.includes('アオムシ'))return flow(['葉','アオムシ','鳥']);
        if(p.includes('フクロウ'))return flow(['木の実','リス|ネズミ','フクロウ']);
        if(!worked)return null;
        if(p.includes('メダカ'))return flow(['水中の|小さな植物','小さな動物','メダカ']);
        if(p.includes('大きな魚'))return flow(['水中の|小さな生物','小さな魚','大きな魚']);
        if(p.includes('バッタとうさぎ'))return flow(['草','バッタ|うさぎ']);
        if(p.includes('木の実と虫'))return flow(['木の実|虫','鳥']);
        return flow(['植物','草食動物','肉食動物']);
      case 'digestive-tract':return worked?flow(['口','食道','胃','小腸','大腸']):null;
      case 'blood-circulation':return worked?flow(['心臓','全身','心臓']):null;
      case 'light-path':{
        const water=p.includes('水へ');
        if(water)box(19,88,322,78,'#bce6ff',blue);
        line(19,88,341,88,blue,4);
        line(90,15,180,88,orange,4);line(180,88,water?222:270,water?158:15,orange,4);
        label(66,119,water?'水':'鏡',blue,18);
        put('path',{d:'M180 11V166',stroke:ink,strokeDasharray:'5 4',fill:'none'});
        return finish();
      }
      case 'spring-extension':case 'hooke-law':{
        const lengths=Array.from(p.matchAll(/(\d+)cm/g),m=>+m[1]);
        if(lengths.length<2)return null;
        for(const [i,n] of lengths.entries()){
          const x=(i+.5)*360/lengths.length,h=105*n/Math.max(...lengths);
          line(x-41,10,x+41,10,ink,4);
          let d='M'+x+' 10';
          for(let j=1;j<=16;j++)d+='L'+(x+(j===16?0:j%2?-13:13))+' '+(10+j*h/16);
          put('path',{d,fill:'none',stroke:blue,strokeWidth:3});
          label(x,39+h,n+'cm',teal,18);
        }
        return finish(158);
      }
      case 'initial-tremor-duration':case 'seismic-waves':{
        const seconds=Array.from(p.matchAll(/(\d+)秒/g),m=>+m[1]);
        if(p.includes('地点ア'))return bars([['ア',seconds[0]],['イ',seconds[1]]],'秒');
        const points=Array.from({length:161},(_,i)=>[20+2*i,82+Math.sin(i*.84)*(i<24?0:i<109?8:33)]);
        put('polyline',{points:points.join(' '),stroke:blue,strokeWidth:2,fill:'none'});
        for(const [i,x] of [68,238].entries()){
          line(x,41,x,124,teal);
          if(seconds.length)label(x,146,seconds[i]+'秒',ink,18);
          if(worked||seconds.length)label(x,29,i?'主要動':'初期微動',ink,18);
        }
        return finish(163);
      }
      case 'strata-order':{
        const broken=p.includes('断層');
        if(!broken&&!p.includes('上から砂')&&!worked)return null;
        const layers=broken?['ア','イ','ウ']:p.includes('砂の層')?['砂','火山灰','どろ']:['上の層','中の層','下の層'];
        for(const [i,name] of layers.entries()){
          box(40,10+i*48,280,48,['#f8d698','#ccd2db','#cfa77a'][i]);label(123,41+i*48,name,ink,19);
        }
        if(broken)line(184,4,259,161,orange,6);
        else if(worked){label(264,42,'新',blue,18);label(264,137,'古',blue,18);}
        return finish(168);
      }
      case 'isobar-spacing':case 'sound-amplitude':{
        const sound=q.skill==='sound-amplitude';
        if(sound&&p.includes('中心から山まで3目もり')){
          for(let i=0;i<=6;i++)line(18,16+21*i,330,16+21*i,i===3?ink:'#b3cbd9',i===3?2:1);
          const points=Array.from({length:121},(_,j)=>[20+j*2,79-63*Math.sin(j*Math.PI/40)]);
          put('polyline',{points:points.join(' '),stroke:blue,strokeWidth:3,fill:'none'});
          line(60,16,60,79,orange,3);label(103,51,'3目もり',orange,16);
          line(267,16,267,142,teal,3);label(307,61,'6目もり',teal,16);
          return finish(154);
        }
        for(let i=0;i<2;i++){
          const y=44+i*80;
          label(34,y+6,i?'イ':'ア',ink);
          if(sound){
            const points=Array.from({length:121},(_,j)=>[65+j*2.25,y+(i?30:12)*Math.sin(j*Math.PI/15)]);
            put('polyline',{points:points.join(' '),stroke:blue,strokeWidth:3,fill:'none'});
          }else for(let j=-2;j<=2;j++)line(185+j*(i?52:17),y-28,209+j*(i?52:17),y+28,blue,3);
        }
        return finish(168);
      }
      case 'closed-circuit':case 'ohm-law':{
        const lamp=q.skill==='closed-circuit',broken=p.includes('とぎれる');
        if(lamp&&!worked)return null;
        const value=unit=>p.match(new RegExp('([0-9.]+)'+unit))?.[1]||'？';
        put('path',{d:'M166 128H56V45H304'+(broken?'V62M304 102':'')+'V128H194',stroke:ink,strokeWidth:3,fill:'none'});
        line(166,102,166,154,ink,4);line(194,114,194,142,ink,7);
        label(147,118,'＋',ink,16);label(214,118,'−',ink,16);
        if(lamp){
          dot(180,45,29,broken?'#d2dbe2':'#ffdb73');
          if(broken)for(const y of [62,102])dot(304,y,5,orange);
          for(const d of [-1,1])line(163,45-17*d,197,45+17*d,orange,3);
        }else{
          box(125,25,110,40,'#fff',blue,4);
          label(180,52,value('Ω')+'Ω',blue,18);
          label(180,90,value('V')+'V',teal,18);
          label(87,90,value('A')+'A',orange,18);
        }
        return finish(165);
      }
      case 'motion-speed-forward':case 'motion-speed-inverse':
      case 'kinetic-energy-forward':case 'kinetic-energy-inverse':{
        const course=p.match(/コース(\d+)m/),mass=p.match(/質量(\d+)kg/);
        if(!course&&!mass)return null;
        const speed=p.match(/([\d.]+)m\/s/),seconds=p.match(/(\d+)秒/),energy=p.match(/(\d+)J/);
        const find=worked?q.answer:'？';
        line(18,108,342,108,ink,3);
        box(33,47,90,42,'#bde1f5',blue,5);
        for(const x of [52,105])dot(x,97,10,ink);
        if(mass)label(78,75,mass[1]+'kg',ink,18);
        line(145,70,310,70,teal,4);for(const y of [58,82])line(310,70,294,y,teal,4);
        label(222,46,speed?speed[0]:find,teal);
        if(course){
          label(178,139,course[1]+'m ／ '+(seconds?seconds[0]:find),ink,19);
        }else label(180,139,'運動エネルギー '+(energy?energy[0]:find),ink,18);
        return finish(151);
      }
      case 'boyle-law-forward':case 'boyle-law-inverse':{
        const values=unit=>Array.from(p.matchAll(new RegExp('[0-9.]+?'+unit,'g')),m=>m[0]);
        const pressure=values('kPa'),volume=values('L'),find=worked?q.answer:'？';
        if(!pressure[0]||!volume[0])return null;
        return flow([pressure[0]+'|'+volume[0],(pressure[1]||find)+'|'+(volume[1]||find)]);
      }
      case 'dry-lapse-rate-forward':case 'dry-lapse-rate-inverse':{
        const temperatures=p.match(/\d+℃/g),rise=p.match(/(\d+)m上昇/);
        if(!temperatures)return null;
        const find=worked?q.answer:'？';
        put('path',{d:'M98 151L180 17L344 151Z',fill:'#daeddb',stroke:teal,strokeWidth:2});
        line(63,105,63,29,orange,3);for(const x of [53,73])line(63,29,x,42,orange,3);
        label(63,129,rise?rise[1]+'m':find,orange,18);
        label(242,28,rise?find:temperatures[1],blue);
        label(180,139,temperatures[0],ink);
        return finish(165);
      }
      case 'trophic-transfer-forward':case 'trophic-transfer-inverse':{
        const amounts=p.match(/\d+kJ/g),rate=p.match(/\d+%/);
        if(!amounts||amounts.length>2)return null;
        const find=worked?q.answer:'？';
        return flow([(p.startsWith('湖')?'プランクトン|':'生産者|')+amounts[0],rate?rate[0]:find,
          (p.startsWith('湖')?'小魚':'一次消費者')+'|'+(amounts[1]||find)],p+(worked?' '+q.answer:''));
      }
      case 'stellar-parallax-forward':case 'stellar-parallax-inverse':{
        const angle=p.match(/[0-9.]+秒角/),dist=p.match(/[0-9.]+パーセク/),find=worked?q.answer:'？';
        line(139,14,139,139,ink);line(61,139,217,139,ink);line(139,14,61,139,blue,3);
        line(139,14,217,139,blue,3);
        dot(139,14,7,orange);dot(139,139,10,'#f5b736');dot(61,139,7,teal);dot(217,139,7,teal);
        put('path',{d:'M139 60A46 46 0 0 0 163.4 53',stroke:orange,strokeWidth:3,fill:'none'});
        line(153,59,217,42,orange);
        label(275,43,angle?angle[0]:find,orange,18);
        label(274,105,dist?dist[0]:find,ink,17);
        label(61,165,'地球',teal,16);label(139,165,'太陽',ink,16);label(217,165,'半年後',teal,16);
        return finish(176);
      }
      case 'earthquake-location':{
        box(6,45,348,125,'#f8dfbd','#967643',4);line(6,45,354,45,teal,4);
        put('path',{d:'M180 45V130',stroke:ink,strokeWidth:2,strokeDasharray:'6 5'});
        for(const r of [21,38,55])put('path',{d:'M'+(180-r)+' 130a'+r+' '+r+' 0 0 1 '+(r*2)+' 0',stroke:orange,strokeWidth:2,fill:'none'});
        dot(180,130,7,orange);dot(180,45,7,blue);
        label(181,31,worked?'震央':p.includes('点をイ')?'イ':'？',blue);
        label(180,159,worked?'震源':p.includes('点をア')?'ア':'？',orange);
        return finish();
      }
      case 'shadow-direction':{
        const tree=p.includes('木の 右から'),pole=p.includes('ぼうの かげが 東');
        if(!tree&&!pole)return null;
        box(4,6,352,162,'#e9f7ff','#b7deef',14);
        line(14,132,346,132,teal,4);
        if(tree||worked){
          const x=tree?309:51,dir=tree?-1:1;
          dot(x,41,22,'#ffbf35');
          for(const y of [54,75]){
            const tip=x+dir*84;
            line(x+dir*27,y,tip,y+34,orange,3);
            line(tip,y+34,tip-dir*13,y+34,orange,3);
            line(tip,y+34,tip-dir*5,y+23,orange,3);
          }
        }
        if(pole||worked)line(180,129,tree?45:315,129,'#586482',9);
        line(180,132,180,39,'#895627',tree?13:8);
        if(tree){
          dot(164,65,24,teal);dot(195,65,24,teal);dot(180,43,27,'#258d66');
          label(55,158,worked?'かげ':'？',ink,19);
          if(!worked)label(305,158,'？',ink,19);
        }else{
          label(48,157,worked?'西':'？',ink,19);label(306,157,'東',ink,19);
        }
        return finish();
      }
      case 'lever-balance':case 'lever-effect':{
        const pair=p.match(/左は(?:支点から)?(\d+)目もりに(?:おもり)?(\d+)個[。、]右は(\d+)目もりに(?:おもり)?(何|\d+)個/);
        const shift=p.match(/おもり1個を支点から(\d+)目もりの所に置き、次に(\d+)目もり/);
        const equal=p.match(/同じ距離に、同じ重さのおもりを左に(\d+)個、右に(\d+)個/);
        if(!pair&&!shift&&!equal)return null;
        put('path',{d:'M180 66L157 116H203Z',fill:'#f7bf5a',stroke:ink,strokeWidth:2});
        box(12,48,336,18,'#ffedc2');
        for(let i=-6;i<=6;i++)dot(180+26*i,57,i?3:6,ink);
        const weight=(n,value,color)=>{
          const x=180+n*26;
          line(x,61,x,92,color,3);
          box(x-21,92,42,35,'#fff',color,6);
          label(x,115,value+'個',color,17);
          if(!equal)label(x,35,Math.abs(n),color,19);
        };
        if(pair){
          weight(-pair[1],pair[2],blue);
          weight(+pair[3],pair[4]==='何'?worked?parseInt(q.answer):'？':pair[4],orange);
        }else if(shift){
          weight(+shift[1],1,blue);weight(+shift[2],1,orange);
          label(258,34,'→',teal);
        }else{
          weight(-4,equal[1],blue);weight(4,equal[2],orange);
        }
        label(180,155,'支点',ink,18);
        return finish();
      }
      case 'reflection-angle':{
        const given=p.match(/間の角(?:は|が)(\d+)度/),fromSurface=p.includes('鏡の面と');
        if(!given&&!p.includes('垂直に入った'))return null;
        const angle=given?(fromSurface?90-Number(given[1]):Number(given[1])):0;
        const dx=119*Math.sin(angle*Math.PI/180),dy=119*Math.cos(angle*Math.PI/180);
        line(15,141,345,141,blue,5);
        label(46,165,'鏡',blue,18);
        put('path',{d:'M180 5V141',stroke:ink,strokeWidth:2,strokeDasharray:'5 5'});
        line(180-dx,141-dy,180,141,orange,4);
        if(worked&&angle)line(180,141,180+dx,141-dy,teal,4);
        if(given){
          label(fromSurface?93:157,fromSurface?132:67,given[1]+'°',orange,18);
          label(fromSurface?135:206,fromSurface?72:65,worked?parseInt(q.answer)+'°':'？',teal,18);
        }else label(110,46,'入射光',orange);
        return finish();
      }
      case 'mirror-image':{
        const length=p.match(/(\d+)cm/);
        if(!length)return null;
        const whole=p.includes('像との距離');
        line(180,14,180,142,blue,6);label(180,166,'鏡',blue,18);
        for(const x of [54,306]){
          label(x,37,x===54?'物体':'像',ink);
          dot(x,65,11,x===54?teal:'#98b5ce');
          line(x,83,x,106);
        }
        line(54,95,306,95);
        if(whole)box(120,81,120,27,'#fff',ink,6);
        label(116,130,whole?worked?q.answer:'？':length[0],teal,17);
        if(whole){
          label(180,100,length[0]+' (全体)',ink,16);
        }else label(246,130,worked?q.answer:'？',blue,17);
        return finish();
      }
      case 'series-circuit':case 'parallel-circuit':{
        const parallel=q.skill==='parallel-circuit',units=p.match(/[\d.]+(?:Ω|V|mA|A)/g)||[];
        const total=p.includes('枝分かれする前')||p.includes('全体の電圧が');
        const source=total?units.shift():null;
        put('path',{d:'M170 19 H30 V119 H'+(parallel?77:330)+' M190 19 H330 V119 H'+(parallel?283:330),
          fill:'none',stroke:ink,strokeWidth:3});
        line(170,4,170,34,ink,4);line(190,11,190,27,ink,5);
        if(source)label(102,16,source,blue,17);
        if(parallel)for(const x of [77,283]){
          line(x,80,x,147,ink,3);dot(x,119,5,ink);
        }
        for(let i=0;i<2;i++){
          const x=parallel?180:107+146*i,y=parallel?80+67*i:119;
          if(parallel)line(77,y,283,y,ink,3);
          if(p.includes('電球')){
            put('circle',{cx:x,cy:y,r:16,fill:'#fff3be',stroke:ink,strokeWidth:2});
            if(!i&&p.includes('モーター'))label(x,y+7,'M',ink,18);
            else{line(x-11,y-11,x+11,y+11);line(x-11,y+11,x+11,y-11);}
          }else box(x-31,y-11,62,22,'#d4f3ec',ink);
          if(units[i]||units.length===1||source)label(x,y-21,units[i]||'？',i?teal:blue,18);
        }
        return finish();
      }
      case 'net-force':{
        const match=p.match(/右向き(\d+)N、左向き(\d+)N/);
        if(!match)return null;
        box(150,58,60,60,'#ffe7ba',ink,6);
        for(const dir of [-1,1]){
          const n=+match[dir===1?1:2],x=180+dir*30,end=x+dir*n*25,color=dir===1?orange:blue;
          line(x,88,end,88,color,5);
          for(const y of [77,99])line(end,88,end-dir*14,y,color,5);
          label((x+end)/2,64,n+'N',color);
        }
        if(worked)label(180,155,q.answer,teal);
        return finish();
      }
      default:return null;
    }
  }
""";
}
