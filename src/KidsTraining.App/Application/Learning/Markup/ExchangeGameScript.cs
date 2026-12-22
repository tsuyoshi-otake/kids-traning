namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ExchangeGameScript = """
  exchangeGame(advanced,step){
    // 0/1 are the invitation, 2 is the first train. From 8 on, keep
    // destination, departure and the incoming train while rereading Sam's messages.
    if(!Number.isInteger(step)||step<0||step>31||step>2&&step<8||
       !advanced&&(step===2||(step&4)))return null;
    const lake=!!(step&1),early=!!(step&2),local=!!(step&4);
    const station=lake?'Lake':'Park',depart=advanced?(early?'2:15':'2:45'):(early?'1:15':'1:35');
    const arrival=advanced?(early?'2:30':'3:00'):(early?'1:45':'2:05');
    const transfer=local?'2:25':'2:10',reading=step>=8&&step<16,planning=step>=16&&step<24;
    const attempted=step>=24,missed=attempted&&local&&early,arrived=attempted&&!missed;
    const wrongStop=lake!==advanced,met=arrived&&!wrongStop&&early;
    const title=advanced?'留学生と映画へ　乗り換え編':'留学生と映画へ';
    const actions=[],accept=advanced?2:8;
    let speech,guide,ticket;
    if(step===0){
      speech="Let's see a movie on Saturday!";
      guide='留学生のサムから映画のおさそい。土曜に行くか、用事があると伝えよう。';
      actions.push({label:'Sounds good!',step:accept},{label:"Sorry, I'm busy.",step:1});
    }else if(step===1){
      speech='How about Sunday?';
      guide='サムが別の日を提案してくれたよ。日曜日なら行けると伝えよう。';
      actions.push({label:'Sunday is fine!',step:accept});
    }else if(step===2){
      speech='Meet at Park Station at three.';
      guide='午後2時に出発。Central 駅で乗り換えるよ。最初の列車を選ぼう。';
      actions.push({label:'急行に乗る',step:8},{label:'各駅停車に乗る',step:12});
      ticket='Central まで　急行 10分 ／ 各停 25分';
    }else if(reading){
      speech=advanced?'Meet at Lake Station instead.':'Meet me at Park Station.';
      guide=advanced?'乗り換え駅でサムから変更の連絡！ 場所を確かめて、時刻の連絡も読もう。':
        'サムと会う駅はどこかな？ 次の連絡で集合時刻も確かめよう。';
      actions.push({label:'時刻の連絡を読む',step:step+8});
    }else if(planning){
      speech=advanced?'Meet half an hour earlier.':'Please come 15 minutes early.';
      guide=advanced?'最初の予定と2通の連絡を合わせて、間に合う列車に乗ろう。':
        '映画が始まる何分前に会うのかな？ 行き先と時刻を合わせて乗ろう。';
      actions.push({label:(lake?'Park':'Lake')+' 行きに変更',step:step^1},
        {label:(advanced?(early?'2:45':'2:15'):(early?'1:35':'1:15'))+' 発に変更',step:step^2},
        {label:'乗車する',step:step+8},{label:'場所を読み直す',step:step-8});
    }else{
      if(missed){
        speech='That train has already left.';
        guide='各駅停車が着いたときには、もう出発していたよ。最初の列車を変えてみよう。';
      }else if(wrongStop){
        speech=advanced?"I'm at Lake Station!":"I'm at Park Station!";
        guide='別の駅に着いたよ。サムが待っている駅をもう一度確かめよう。';
      }else if(!early){
        speech=advanced?"You're 30 minutes late.":"You're 20 minutes late.";
        guide='駅は合っているよ。集合時刻に間に合うように、出発を早めてみよう。';
      }else{
        speech="You're right on time!";
        guide=advanced?'会えた！ 最初の午後3時より30分早い午後2時30分に、変更後の駅に着いたね。':
          '会えた！ 映画が始まる午後2時の15分前、午後1時45分に着いたね。';
      }
      if(met)actions.push({label:'もう一度',step:0});
      else{
        if(!missed)actions.push({label:'列車を選び直す',step:step-8});
        if(advanced)actions.push({label:'最初の列車を変える',step:2});
      }
    }

    const {put,box,line,label,draw,ink,teal,blue,orange}=this.diagramCanvas('exchange');
    const dot=(cx,cy,r,fill,stroke='none')=>put('circle',{cx,cy,r,fill,stroke,strokeWidth:2});
    const path=(d,stroke,width,fill='none')=>put('path',{d,fill,stroke,strokeWidth:width,strokeLinecap:'round'});
    const face=(x,y,hair,skin)=>{
      dot(x,y,13,skin,ink);
      path('M'+(x-13)+' '+(y-2)+'q2-13 13-12q12-1 13 12q-8 0-11-6q-6 6-15 6Z',ink,1.5,hair);
      for(const side of [-5,5])dot(x+side,y+1,1.7,ink);
      path('M'+(x-3)+' '+(y+6)+'q3 3 6 0',ink,2);
    };
    box(0,0,360,216,'#e0f4fc','none',12);
    box(2,2,356,39,'white',teal,12);
    face(23,22,'#814b36','#ffd4ac');
    label(197,28,speech,ink,18);
    const schedule=advanced?'当初  Park  3:00 PM':'映画  2:00 PM';
    const status=advanced?(step>=8?'Central 着 '+transfer:'Home 発 2:00'):'乗車時間 30分';
    label(91,63,schedule,ink,16);
    label(269,63,status,advanced&&step>=8?orange:ink,16);
    const selected=planning||attempted;
    const rail=(d,color)=>{
      path(d,color,10);
      put('path',{d,stroke:'white',strokeWidth:2,strokeDasharray:'6 6',fill:'none'});
    };
    rail('M30 120H155',teal);
    for(const [i,to] of ['Park','Lake'].entries()){
      const y=i?146:92,chosen=selected&&lake===!!i,color=chosen?teal:'#87a9bf';
      rail('M155 120L201 '+y+'H263',color);
      dot(263,y,7,'white',color);
      box(277,y-16,79,32,chosen?'#fff1be':'white',chosen?orange:color,9);
      label(316,y+6,to,chosen?orange:ink,18);
    }
    dot(30,120,8,'white',teal);
    label(31,150,'Home',ink,17);
    if(advanced){
      dot(129,120,8,'white',teal);
      label(129,150,'Central',ink,16);
    }
    const x=arrived?236:advanced&&step>=8?129:32,y=arrived?(lake?146:92):120;
    box(x-24,y-24,48,21,missed?'#ffac84':'#ffcf52',ink,6);
    for(let i=0;i<3;i++)box(x-19+i*14,y-20,10,9,'#fafcfe',ink,2);
    for(const dx of [-14,14])dot(x+dx,y-3,4,ink);
    if(met){
      const row=lake?98:146;
      for(const dx of [222,253]){
        box(dx-11,row,22,14,dx===222?'#f59671':'#80b7ff',ink,5);
        face(dx,row-7,dx===222?'#814b36':'#293b56',dx===222?'#ffd4ac':'#ffe4c3');
      }
    }
    if(!ticket)ticket=step<2?'Sam　映画のおさそい':reading?'Sam　場所のメッセージ':
      missed?'乗り換え失敗　'+depart+' 発':station+' 行き　'+depart+' 発  →  '+arrival+' 着';
    box(3,171,354,42,met?'#d9f8e6':'#fff8de',met?teal:'#deb965',10);
    label(180,198,ticket,met?teal:ink,17);
    return {title,guide,speech,actions,visual:draw(216,'Sam: '+speech+'　'+schedule+'、'+status+'。'+ticket+
      (met?'。サムと会えた！':''))};
  }
""";
}
