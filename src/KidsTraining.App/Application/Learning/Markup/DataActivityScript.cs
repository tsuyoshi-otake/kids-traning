namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string DataActivityScript = """
  dataActivity(q,step){
    const {kind,values=[]}=q.diagram||{};
    if(!Array.isArray(values))return null;
    const [a,b,c]=values;
    if(!['multiple','speed','ratio','percent','cases'].includes(kind))return null;
    const e=React.createElement,parts=[],ink='#153e60',orange='#a54815',mint='#95e5d5',gold='#ffc869';
    const rect=(x,y,w,h,fill,stroke=ink)=>parts.push(e('rect',{x,y,width:w,height:h,rx:4,fill,stroke,strokeWidth:2.5}));
    const text=(x,y,value,fill=ink)=>parts.push(e('text',{x,y,textAnchor:'middle',fontSize:23,fontWeight:900,fill},value));
    const bars=(count,filled,y,fill)=>{for(let i=0;i<count;i++)rect(40+i*360/count,y,360/count,42,i<filled?fill:'#fff');};
    const view=(title,guide,description,actions,slider)=>({title,guide,actions,slider,visual:e('svg',{viewBox:'0 0 440 240',role:'img','aria-label':description},...parts)});
    if(kind==='cases'){
      const people=['A','B','C'];
      for(const [i,p] of people.entries()){
        const x=85+135*i;
        rect(x-28,18,56,45,step===i+1?gold:mint);text(x,49,p);
        if(step!==i+1)continue;
        people.filter(n=>n!==p).forEach((name,j)=>{
          const dest=x+(j?36:-36);
          parts.push(e('line',{x1:x,y1:63,x2:dest,y2:129,stroke:ink,strokeWidth:3}));
          rect(dest-25,129,50,42,gold);text(dest,158,name);text(dest,205,p+name,orange);
        });
      }
      return view('1人目を きめてみよう',!step?'1人目を選ぼう。次に選べるのはだれ？':a?'順番を入れかえると、1番の人はどう変わる？':'組だけを考えるよ。順番を入れかえても同じ組になるかな？',
        step?people[step-1]+'から始まる組み合わせ':'最初の人を選ぶ図',people.map((p,i)=>({label:p+'から',step:i+1,selected:step===i+1})));
    }
    if(kind==='multiple'){
      if(![a,b,c].every(n=>Number.isInteger(n)&&n>=1&&n<=50)||c%a||c%b)return null;
      const top=c/a,bottom=c/b,max=Math.max(top,bottom);
      bars(top,Math.min(step+1,top),46,'#ffb5a5');bars(bottom,Math.min(step+1,bottom),154,'#9ad9ff');
      text(220,34,'赤　'+a+'cm ずつ');text(220,140,'青　'+b+'cm ずつ');
      return view('もとの長さを 並べよう','同じ長さになるまで、赤と青が何こずつ入るかを見よう。','同じ長さのわくに、赤と青のひもを並べる図',
        [{label:'1本ずつ 並べる',step:step+1,disabled:step===max-1},{label:'1つ もどす',step:step-1,disabled:!step}]);
    }
    if(kind==='ratio'){
      if(![a,b,c].every(n=>Number.isInteger(n)&&n>=1&&n<=50)||a%c||b%c)return null;
      const cell=348/Math.max(a,b);
      for(const [i,count] of [a,b].entries()){
        const y=53+104*i;
        text(220,y-15,count);
        for(let k=0;k<count;k++)rect(46+k*cell,y,cell,45,i?gold:mint);
        if(step)for(let k=0;k<count;k+=step)rect(46+k*cell,y-5,Math.min(step,count-k)*cell,55,'none',orange);
      }
      const sizes=[...new Set([2,3,c])];
      return view('同じ数ずつ まとめよう',step?'どちらもあまりなく分けられたかな？ さらに大きいまとまりを作れるかな？':'上と下を同じ数ずつ囲もう。どちらもぴったり分けられるかな？',
        step?step+'こずつ囲んだ図':'二つの量をますで表した図',sizes.map(size=>({label:size+'こずつ',step:size,selected:step===size})));
    }
    const speed=kind==='speed',count=speed?b:b===30?10:100/b,goal=speed?1:count*b/100;
    if(!Number.isInteger(count)||count<2||count>20)return null;
    text(220,48,speed?a+' km':a+' が 100%');
    bars(count,step,92,mint);
    if(step)text(40+180*step/count,173,speed?step+'時間':Math.round(step*100/count)+'%',orange);
    return view(speed?'1時間分を 見つけよう':'割合を 帯で見よう',speed?'同じ速さで進むよ。全体を時間の数で等しく分けたとき、1ますは何kmかな？':
      step===goal?'色をぬった部分は全体のどれだけかな？ 1ます分をもとに考えよう。':'つまみを動かして、問題に出てくる割合まで色をぬろう。',
      count+'等分した帯のうち'+step+'ますに色をぬった図',
      [{label:'1ます ぬる',step:step+1,disabled:step===count},{label:'1ます けす',step:step-1,disabled:!step}],{max:count,label:'ぬるますの数'});
  }
""";
}
