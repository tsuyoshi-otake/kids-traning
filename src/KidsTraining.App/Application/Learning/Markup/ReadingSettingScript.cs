namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ReadingSettingScript = """
  readingSetting(art,place,w,h){
    const {rect,path,dot,oval,stamp,ink}=art;
    const sky={dark:'#253958',nightMount:'#304870',dawn:'#ffd1ac',sunset:'#ffa687',cloud:'#8c9bb0',
      rain:'#b3cedd',schoolRain:'#b3cedd',storm:'#73849b',snow:'#dbeefa',water:'#b4eaff',muddy:'#cbc294',plain:'#fff7e8',
      dimRoom:'#556482',nightRoom:'#ffecd8',
      soil:'#e9d4ab',table:'#fff0d3',room:'#ffecd8',classroom:'#fef0d2',library:'#fce7c6',gym:'#f5e4ce'};
    const scene=[rect(0,0,w,h,sky[place]||'#cceffa','none',0,7)];
    const floor=(level,color)=>scene.push(rect(0,h*level,w,h*(1-level),color));
    if(place==='plain'||place==='table'){
      if(place==='table'){
        floor(.66,'#ffda98');
        scene.push(path('M0 '+h*.66+'H'+w,'none','#cc8c53',2));
      }
      return scene;
    }
    if(['room','dimRoom','nightRoom','classroom','library','gym'].includes(place)){
      const dim=place==='dimRoom';
      floor(.73,dim?'#6d6273':'#ffd499');
      for(let i=0;i<w;i+=28)scene.push(path('M'+i+' '+h*.76+'l-12 '+h*.24,'none',dim?'#524959':'#efb879',1.5));
      if(place==='classroom'){
        scene.push(rect(w*.08,8,w*.84,h*.49,'#4b8680','#bd8053',4,4),rect(w*.73,h*.53,13,3,'white'));
      }else if(place==='library'){
        for(let j=0;j<2;j++){
          const y=h*(.14+j*.28);
          for(let x=6;x<w-13;x+=10){
            const size=(x+j)%4<2?20:16;
            scene.push(rect(x,y+19-size,9,size,['#b5c9dd','#e4a387','#8ec2a5','#ffcd80'][(x/2+j*2)%4]));
          }
          scene.push(rect(3,y+19,w-6,4,'#b37650'));
        }
      }else if(place==='gym'){
        for(let i=1;i<=3;i++)scene.push(rect(i*w/4-12,7,24,21,'#bfe4ff','#fbffff',3));
        scene.push(oval(w/2,h*.86,w*.27,h*.094,'none','#fff',2));
      }else{
        scene.push(rect(0,h*.69,w,5,dim?'#403950':'#cb9668'));
        if(place==='nightRoom'){
          const size=Math.min(h*.44,w*.29);
          scene.push(rect(8,9,size,size,'#253958','#a36a44',4),stamp('moon',8+size*.5,9+size*.5,size*.88));
        }
      }
      return scene;
    }
    if(place==='water'||place==='muddy'||place==='soil'){
      floor(.84,place==='soil'?'#bc8255':'#ceab77');
      if(place==='water')scene.push(stamp('bubbles',w*.14,22,34));
      return scene;
    }
    if(place==='dark'||place==='nightMount'){
      for(const [x,y] of [[.12,.13],[.36,.29],[.71,.1],[.9,.26]])scene.push(dot(w*x,h*y,1.6,'#fef1c4'));
      if(place==='dark')return scene;
    }
    if(place==='mountain'||place==='nightMount'||place==='dawn'){
      if(place==='dawn')scene.push(oval(w*.5,h*.55,w*.48,h*.29,'#fff6d8'));
      scene.push(path('M0 '+h*.53+'L'+w*.23+' '+h*.29+'L'+w*.68+' '+h*.76+'L'+w+' '+h*.33+'V'+h+'H0Z',
        place==='nightMount'?'#233554':'#7f9cae'));
      scene.push(path('M0 '+h*.84+'L'+w*.62+' '+h*.4+'L'+w+' '+h*.78+'V'+h+'H0Z',place==='mountain'?'#438975':'#355370'));
      return scene;
    }
    if(place==='sun'||place==='sunset')scene.push(stamp('sun',w*.79,h*(place==='sunset'?.53:.24),h*.42));
    if(['rain','schoolRain','cloud','storm','snow'].includes(place)){
      for(let x=14;x<w+13;x+=51)scene.push(stamp('cloud',x,9,65));
      if(place==='storm')scene.push(path('M'+w*.5+' 23l-18 35h16l-7 28 32-42h-18l10-21Z','#ffe461'));
    }else if(place!=='sky')scene.push(stamp('cloud',w*.22,18,43));
    if(place==='sky')return scene;
    if(place==='sea'){
      floor(.48,'#56b5dc');
      for(const x of [.02,.32,.66])scene.push(path('M'+w*x+' '+h*.61+'q7 4 15 0t15 0','none','#e0fbff',2));
      scene.push(path('M0 '+h*.85+'q'+w*.3+' -14 '+w+' 0V'+h+'H0Z','#ffe4ad','#fff9db',2));
      return scene;
    }
    const ground=['rain','schoolRain','cloud','storm'].includes(place)?'#8bbca0':place==='snow'?'#fff':place==='sunset'?'#be9472':'#bde19c';
    scene.push(path('M0 '+h*.57+'Q'+w*.25+' '+h*.38+' '+w*.61+' '+h*.58+'T'+w+' '+h*.49+'V'+h+'H0Z',ground));
    if(place==='yard'){
      for(let x=9;x<w;x+=19)scene.push(rect(x-4,h*.37,10,h*.24,'#fff9db','#d8b796',1,4));
      scene.push(rect(0,h*.49,w,5,'#e8bb88'),stamp('house',w*.82,h*.32,h*.58));
    }
    if(place==='garden')floor(.76,'#d29d69');
    if(place==='school'||place==='gate'||place==='schoolRain'){
      const wet=place==='schoolRain';
      scene.push(stamp('schoolHouse',w*(wet ? .18 : .50),h*.33,h*.69));
      floor(.64,wet?'#a8bac4':'#f4dca9');
      if(wet)for(const [x,y] of [[.14,.79],[.79,.88],[.88,.79]])
        scene.push(oval(w*x,h*y,w*.075,h*.027,'#c6e8f5','#739bbb',1));
      if(place==='gate')for(const x of [w*.13,w*.87])scene.push(rect(x-9,h*.34,18,h*.41,'#93aec1',ink,1.5));
    }
    if(['rain','schoolRain','snow'].includes(place))for(let i=0;i<w/13;i++){
      const x=9+13*i,y=20+(i*31)%Math.ceil(h*.61);
      scene.push(place==='snow'?dot(x,y,3,'#fff'):path('M'+x+' '+y+'l-4 10','none','#377ca9',2.4));
    }
    if(place==='path'||place==='park'){
      scene.push(path('M'+w*.46+' '+h*.56+'h'+w*.12+'L'+w*.97+' '+h+'H0Z','#ffe4af'));
      if(place==='park')scene.push(stamp('tree',w*.15,h*.38,h*.6),stamp('tree',w*.87,h*.4,h*.51));
    }
    if(place==='river'){
      scene.push(path('M'+w*.3+' '+h*.54+'q'+w*.51+' 9 '+w*.17+' 22T'+w*.05+' '+h+'H'+w*.78+'Q'+w+' '+h*.61+' '+w*.48+' '+h*.54+'Z','#55bde7','#eaffff',2));
    }
    if(place==='pond')scene.push(oval(w*.50,h*.68,w*.47,h*.29,'#65cdef','#e3fbff',2));
    return scene;
  }
""";
}
