namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string DeliveryGameScript = """
  deliveryGame(step){
    const requests=[[0,0,0],[1,1,1],[0,1,0]],round=Math.floor(step/24),base=round*24;
    const order=requests[round],stage=step-base;
    if(!Number.isInteger(step)||!order||stage>22)return null;
    // Three pairs of word cards form a binary tree. The last eight stops
    // replay a complete sentence on arrival, retaining the route for retries.
    const arrived=stage>=15,node=stage+1-(arrived?8:0),filled=Math.floor(Math.log2(node));
    const nouns=[['ねこ','いぬ'],['パン','えほん'],['いえ','えき']],particles=['は','を','へ'];
    const picks=nouns.map((_,i)=>i<filled?(node>>(filled-i-1))&1:null);
    const [driver,cargo,place]=picks,wrong=picks.findIndex((n,i)=>n!==order[i]);
    const success=arrived&&wrong<0,last=round===requests.length-1;
    const request=[nouns[0][order[0]]+'さん、'+nouns[2][order[2]]+'で まってるよ。',order[1]?'えほんが よみたいな。':'パンが たべたいな。'];
    const actions=[];
    let guide;
    if(arrived){
      if(success){
        guide=last?'３かい とどいたよ！ くまさんが にっこり。':'とどいた！ くまさんが「ありがとう！」だって。';
        actions.push({label:last?'もう いちど':'つぎの おねがい',step:last?0:base+24});
      }else{
        guide=['ちがう こが きたよ。くまさんが よんだのは だれ？',
          'にもつが ちがうよ。くまさんは なにが ほしいかな？',
          'くまさんが いないよ。どこで まって いるかな？'][wrong];
        actions.push({label:['はこぶ こを かえる','にもつを かえる','いきさきを かえる'][wrong],
          step:base+(node>>(3-wrong))-1});
      }
    }else{
      if(filled<3){
        guide=['だれが はこぶ？ 「は」は「わ」と よむよ。','なにを のせる？ 「を」は「お」と よむよ。',
          'どこへ いく？ 「へ」は「え」と よむよ。'][filled];
        nouns[filled].forEach((word,i)=>actions.push({label:word+particles[filled],step:base+2*node+i-1}));
      }else{
        guide='できた ぶんを よんで、くまさんの おねがいに あわせよう。';
        actions.push({label:'しゅっぱつ！',step:step+8});
      }
      if(filled)actions.push({label:'ひとつ もどす',step:base+(node>>1)-1});
    }

    const {put,line,box,label,draw,ink,teal,orange}=this.diagramCanvas('delivery');
    const dot=(cx,cy,r,fill,stroke='none')=>put('circle',{cx,cy,r,fill,stroke,strokeWidth:1.8});
    const path=(d,fill,stroke=ink)=>put('path',{d,fill,stroke,strokeWidth:2,strokeLinecap:'round'});
    const face=(cx,cy,kind)=>{
      const fur=['#ffca73','#fff4de','#da9562'][kind];
      for(const s of [-1,1]){
        const x=cx+s*13;
        if(kind===0)path('M'+x+' '+(cy-3)+'l'+(-s*2)+' -17 '+(-s*11)+' 11Z',fur);
        if(kind===1)box(x-6,cy-14,12,23,'#a96540',ink,6);
        if(kind===2)dot(x,cy-12,7,fur,ink);
      }
      dot(cx,cy,16,fur,ink);
      for(const s of [-1,1]){
        dot(cx+s*6,cy-2,2,ink);
        dot(cx+s*10,cy+4,2.5,'#fa9281');
      }
      dot(cx,cy+5,6,'#fffbdf');
      path('M'+(cx-3)+' '+(cy+5)+'q3 4 6 0','none');
      dot(cx,cy+2,1.8,ink);
    };
    box(0,0,360,210,'#d3efff','none',14);
    face(28,33,2);
    box(57,5,297,55,'#fffdf5','#e4a23f',13);
    path('M59 23L49 30L59 37','#fffdf5','#e4a23f');
    request.forEach((text,i)=>label(205,27+23*i,text,ink,17));
    box(0,122,360,32,'#8dd6aa','none');
    box(0,137,360,23,'#637891','none');
    put('path',{d:'M0 149H360',stroke:'#fff',strokeWidth:3,strokeDasharray:'17 12'});
    const destination=(x,station)=>{
      box(x-30,93,60,44,station?'#f7fbff':'#fff3c7',ink,3);
      if(station){
        box(x-36,85,72,10,'#51bdc2',ink,3);
        dot(x,82,11,'white',ink);
        path('M'+x+' 75v7h5','none');
      }else path('M'+(x-38)+' 96l38 -26 38 26Z','#f87b60');
      label(x,115,station?'えき':'いえ',ink,18);
      box(x-9,119,18,18,station?'#8bd7ef':'#e39e65',ink,1);
      if(station)line(x,119,x,137);
    };
    if(place===null){destination(206,0);destination(304,1);}
    else destination(304,place);
    const x=arrived?80:10;
    box(x,79,65,61,'#fff4cc',ink,7);
    box(x+63,97,48,43,'#41b7a1',ink,9);
    if(driver===null)label(x+86,122,'？',ink,23);
    else face(x+86,103,driver);
    box(x-2,125,117,15,'#32b49f',ink,6);
    for(const dx of [20,88]){dot(x+dx,141,11,ink);dot(x+dx,141,5,'white');}
    dot(x+108,132,4,'#ffdf76');
    if(arrived&&place===order[2]){
      box(218,112,30,24,'#ffae57',ink,8);
      face(233,97,2);
    }
    const parcel=success?233:x+32,y=success?126:102;
    if(cargo===0){
      path('M'+(parcel-16)+' '+(y+10)+'v-10c-9 -14 11 -19 16 -13c5 -6 25 -1 16 13v10Z','#ffbb55','#92461f');
      line(parcel-7,y-7,parcel-11,y+1,'#fff1bb',4);
      line(parcel+6,y-7,parcel+2,y+1,'#fff1bb',4);
    }else if(cargo===1){
      box(parcel-16,y-13,32,26,'#ef7283',ink,3);
      line(parcel-10,y-11,parcel-10,y+11,ink);
      dot(parcel+3,y,7,'#fff4ab');
    }
    if(success)for(const [u,v] of [[200,85],[256,76],[254,109]]){
      path('M'+u+' '+v+'l3 6 5 2-5 2-3 6-3-6-5-2 5-2Z','#ffdf4b','#af5717');
    }
    const sentence=picks.map((n,i)=>{
      const cx=46+87*i,word=n===null?['だれ','なに','どこ'][i]:nouns[i][n];
      box(cx-41,167,82,37,n===null?'#f8fdff':'#fff7da',i===filled?teal:'#8faaba',8);
      if(n===null)label(cx,193,word,i===filled?teal:'#536a81',19);
      else{
        label(cx-9,193,word,ink,19);
        label(cx+word.length*9.5,193,particles[i],orange,19);
      }
      return n===null?'まる':word+particles[i];
    });
    label(312,193,'とどける。',ink,18);
    return {title:'おとどけゲーム　'+(round+1)+' / 3',guide,actions,
      visual:draw(210,'くまさんの おねがい。'+request.join(' ')+sentence.join(' ')+' とどける。')};
  }
""";
}
