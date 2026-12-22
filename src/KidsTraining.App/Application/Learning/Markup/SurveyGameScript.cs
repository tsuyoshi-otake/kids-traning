namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string SurveyGameScript = """
  surveyGame(advanced,step){
    // The first two bits are completed surveys. Edits change the claim
    // and pilot plan without discarding the observations after a rejection.
    const result=step===32,mask=result?3:step&3,limited=!!(step&4),trial=!!(step&8),sent=!!(step&16);
    if(!Number.isInteger(step)||step<0||step>32||!advanced&&(trial||result)||!result&&!mask&&step!==0)return null;
    const approved=result||sent&&mask===3&&limited&&(!advanced||trial);
    const other=advanced?'全校から抽選':'校庭で聞く';
    // The middle-school groups are disjoint. In the advanced task the
    // random sample can overlap the library group, so never pool them.
    const rows=result?[['希望した',8,20],['利用した',5,20]]:
      advanced?[['図書室',18,20],['全校抽選',8,20]]:[['図書室',9,10],['校庭',3,10]];
    const useDraw=advanced&&!!(mask&2);
    const sample=useDraw?[rows[1]]:rows.filter((_,i)=>mask&(1<<i));
    const yes=sample.reduce((n,r)=>n+r[1],0),count=sample.reduce((n,r)=>n+r[2],0);
    const percent=count?100*yes/count:0;
    const subject=limited?(useDraw?'抽選で聞いた':'聞いた')+count+'人':'全校生徒';
    const claim=result?'希望は8人、利用は5人。':!mask?'まずは生徒に聞こう。':subject+'の'+percent+'%が希望。';
    const plan=result?'同じ20人で比べた結果':!advanced?'自習室を試しに開きたい。':
      trial?'2週間開いて利用を記録。':'希望率を利用率として報告。';
    const actions=[];
    let guide;
    if(result){
      guide='抽選で聞いた20人のうち、2週間で一度でも使ったのは5人。希望と利用を分けて報告できたね。';
      actions.push({label:'もう一度',step:0});
    }else if(approved){
      guide=advanced?'校長「試行を認めます。抽選で聞いた20人のうち、実際に使った人数も調べよう。」':
        '校長「2か所で聞いた20人のうち12人が希望したのですね。自習室を試しに開きましょう。」';
      actions.push(advanced?{label:'試行結果を見る',step:32}:{label:'もう一度',step:0});
    }else if(sent){
      guide=mask!==3?'校長「調べ方を2通り試す約束でしたね。もう一方の結果も見たいです。」':
        !limited?(advanced?'校長「抽選でも20人の結果は全校の正確な割合とは限りません。誰の数字ですか？」':
          '校長「調べたのは20人ですね。全校生徒の割合と言い切れますか？」'):
        '校長「使いたい人が必ず来るとは限りません。実際の利用をどう確かめますか？」';
      actions.push({label:'書き直す',step:step-16});
    }else{
      if(!(mask&1))actions.push({label:'図書室で聞く',step:step|1});
      if(!(mask&2))actions.push({label:other,step:step|2});
      if(mask){
        actions.push({label:'主語を変える',step:step^4});
        if(advanced)actions.push({label:'計画を変える',step:step^8});
        actions.push({label:'校長に提案',step:step|16});
      }
      guide=!mask?'生徒会の担当として、2通りの調査結果を比べ、自習室の開放を校長に提案しよう。':
        mask!==3?(advanced?'別の方法でも20人に同じ質問をしよう。聞く相手で結果は変わるかな？':
          'もう一方の場所で、別の10人にも同じ質問をしよう。'):
        advanced?'2つの調査で希望率が違うね。全校から抽選した20人の結果を使い、利用の確かめ方も考えよう。':
          '図書室と校庭で結果が違ったね。合わせて20人のうち12人が希望。提案文の主語は合っている？';
    }

    const {put,box,line,label,draw,ink,teal,blue,orange}=this.diagramCanvas('survey');
    const heading=result?'試行後の記録　同じ20人':'放課後に自習室を使いたい？';
    box(1,1,358,110,'#fff',ink,11);
    box(1,1,358,31,ink,ink,9);
    label(180,23,heading,'white',18);
    const notes=rows.map(([name,n,total],i)=>{
      const y=53+35*i,visible=!!(mask&(1<<i)),color=i?teal:blue;
      label(48,y+6,name,ink,17);
      const w=132/total;
      for(let j=0;j<total;j++)box(96+w*j,y-9,w-1.5,18,visible&&j<n?color:'#dde7ec','none',1.5);
      if(visible){
        label(263,y+6,n+'/'+total,ink,17);
        label(324,y+6,100*n/total+'%',color,18);
      }else label(289,y+6,'未調査','#526775',16);
      return name+'、'+(visible?total+'人中'+n+'人':'未調査');
    });
    const color=approved?teal:sent?orange:blue;
    box(1,118,358,95,approved?'#e0f6ee':sent?'#fff0de':'#fffaf0',color,11);
    const status=result?'試行終了':approved?'承認':sent?'再提出':'下書き';
    label(122,144,result?'生徒会の報告':'校長への提案',color,17);
    line(15,151,231,151,'#ccd7d9');
    label(123,175,claim,ink,16);
    label(123,198,plan,ink,16);
    // Open the school doors and light the rooms when the pilot is granted.
    box(250,126,99,25,color,'none',8);
    label(300,145,status,'white',16);
    box(259,166,82,39,'#e6f1fa',ink,2);
    box(254,161,92,7,'#83b8d1',ink,2);
    for(const x of [265,315])for(const y of [174,189]){
      box(x,y,20,10,approved?'#ffda64':'#8cb2c5',ink,1);
      line(x+10,y,x+10,y+10,ink,1);
    }
    box(291,184,18,21,approved?'#ffe9a9':'#597b91',ink,1);
    if(!approved)line(300,184,300,205,ink);
    put('circle',{cx:300,cy:169,r:9,fill:'white',stroke:ink,strokeWidth:2});
    put('path',{d:'M300 163v6l5 3',stroke:ink,strokeWidth:2,fill:'none'});
    return {title:'生徒会の自習室プラン',guide,actions,approved,
      visual:draw(215,heading+(result?'。':' ')+notes.join('。')+'。'+status+'。'+claim+plan)};
  }
""";
}
