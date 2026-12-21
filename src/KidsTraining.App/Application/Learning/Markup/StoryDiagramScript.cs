namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // The story builder supplies the quantities as asked, including any amount
    // set aside. No choice text, solution or learner state is needed to draw them.
    private const string StoryDiagramScript = """
  storyDiagram(q,worked,step=null){
    const key=q.subtype||q.skill;
    if(q.isTape){
      // The ordinary question already has a tape. Extend it for the activity
      // and reveal its completed parts in the explanation.
      if((!worked&&step===null)||!Array.isArray(q.tapeParts)||q.tapeParts.length!==2)return null;
      const [left,right]=q.tapeParts.map(Number),reverse=key==='story-reverse';
      const total=reverse?left+right:q.visual?.total;
      const first=Number.isNaN(left)?total-right:left;
      if(!Number.isSafeInteger(total)||!Number.isSafeInteger(first)||first<1||first>=total||total>1000)return null;
      const captions={
        'story-reverse':['つかった','のこり'],'story-find-change':['はじめ','ふえた'],
        'story-find-used':['つかった','のこり'],'story-find-start':['はじめ','もらった']
      };
      const missing=reverse?-1:Number.isNaN(left)?0:1;
      return this.storyTape(key,[first,total-first],captions[key]||['はじめ','のこり'],missing,worked,step);
    }
    const {a,b,c,people,subtract}=q.visual||{};
    if(![a,b].every(n=>Number.isInteger(n)&&n>0&&n<=1000))return null;
    if(c!=null&&(!Number.isInteger(c)||c<1||c>100))return null;
    if(key==='difference'&&a<b&&b<=15)return this.storyPairs(a,b,worked,step);
    if(key==='total'||key==='remaining'||key==='add-expression'||key==='subtract-expression'){
      const take=key==='remaining'||key==='subtract-expression';
      const subtractOnly=take&&!c,start=subtractOnly?a-b:a;
      if(start<1||start+b>27||c>=start+b)return null;
      return this.storyCounters(key,start,b,take?c||b:0,subtractOnly,people,worked,step);
    }
    if(key==='story-join'&&step!==null)return this.storyTape(key,[a,b],['ひとつめ','ふたつめ'],-1,worked,step);
    if(key==='story-shortage'&&step!==null&&a>b)return this.storyTape(key,[b,a-b],['いま','あと'],1,worked,step);
    if(key==='story-tens'&&subtract)return a>b?this.storyTape(key,[b,a-b],['へった','のこり'],1,worked,step):null;
    if(key==='story-tens'||key==='story-combine')
      return this.storyTape(key,[a,b],['ひとつめ','ふたつめ'],-1,worked,step);
    if(key==='story-group'&&c)return this.storyTape(key,[a,b,c],['はじめ','のった','のった'],-1,worked,step);
    if(key==='missing-addend'&&a>b)return this.storyTape(key,[a-b,b],['はじめ','たした'],0,worked,step);
    if(key==='story-product-left'&&a<=9&&b<=9&&c<a)
      return this.storyGroups(key,a*b,b,c,worked,step);
    if(a>90)return null;
    if(key==='story-share-after'&&c&&a>b&&(a-b)%c===0)
      return this.storyGroups(key,a,c,b,worked,step);
    if((key==='missing-factor'||key==='share-equally')&&a%b===0)
      return this.storyGroups(key,a,b,0,worked,step);
    if(key==='story-remainder-round-up'&&a>b&&a%b!==0)
      return this.storyGroups(key,a,Math.ceil(a/b),0,worked,step,b);
    return null;
  }
  storyPairs(stamps,letters,worked,step){
    const {put,box,line,label,draw,ink,blue,teal,orange}=this.diagramCanvas('difference');
    const paired=step??(worked?stamps:0),mark=paired===stamps;
    const x=i=>180+(i-(letters-1)/2)*23;
    label(180,20,'きって  '+stamps+'まい',blue,18);
    if(mark)box(x(stamps)-11,74,(letters-stamps)*23-1,28,'#fff0c3',orange,5);
    for(let i=0;i<letters;i++){
      const cx=x(i);
      if(i<stamps){
        // A perforated border and a small blossom distinguish the two rows.
        put('rect',{x:cx-9,y:28,width:18,height:23,rx:2,fill:'#ddf4ff',stroke:blue,
          strokeWidth:2,strokeDasharray:'3 1','data-stamp':i});
        for(const [dx,dy] of [[0,-4],[-4,0],[4,0],[0,4]])
          put('circle',{cx:cx+dx,cy:39+dy,r:3,fill:'#d95b74'});
        put('circle',{cx,cy:39,r:2.6,fill:'#ffdf62'});
        if(i<paired)line(cx,54,cx,76,teal,3);
      }
      const extra=mark&&i>=stamps,color=extra?orange:ink;
      put('rect',{x:cx-9,y:81,width:18,height:14,rx:2,stroke:color,strokeWidth:1.8,
        fill:extra?'#ffd173':i<paired?'#9de8d1':'#fff','data-envelope':i,'data-extra':extra});
      put('path',{d:'M'+(cx-9)+' 82l9 7 9 -7',stroke:color,strokeWidth:1.6,fill:'none'});
    }
    label(180,123,'ふうとう  '+letters+'まい',ink,18);
    const result='ふうとうが '+(letters-stamps)+'まい おおい';
    if(worked)label(180,150,letters+' − '+stamps+' ＝ '+(letters-stamps)+'まい',orange,20);
    const description='うえは きって '+stamps+'まい、したは ふうとう '+letters+'まい。';
    return draw(worked?160:132,description+(worked?result:paired?paired+'くみ つないだよ。':''));
  }
  storyCounters(key,first,second,removed,subtract,people,worked,step){
    const {put,line,label,draw,ink,blue,teal,orange}=this.diagramCanvas(key);
    const total=first+second;
    const crossed=removed?(step??removed):0;
    const cols=Math.min(10,total),lines=Math.ceil(total/10);
    for(let i=0;i<total;i++){
      const x=180+(i%10-(cols-1)/2)*33,y=20+31*Math.floor(i/10);
      const shade=i<first||subtract?blue:teal;
      const fill=i<first||subtract?'#b6def9':'#92e3ce';
      const muted=!removed&&step!==null&&i>=first+step;
      if(people){
        put('circle',{cx:x,cy:y-6,r:6,fill:muted?'#fff':fill,stroke:shade,strokeWidth:2});
        put('path',{d:'M'+(x-10)+' '+(y+12)+'q0 -20 20 0Z',fill:muted?'#fff':fill,stroke:shade,strokeWidth:2});
      }else put('circle',{cx:x,cy:y,r:12,fill:muted?'#fff':fill,stroke:shade,strokeWidth:2});
      if(i>=total-crossed)line(x-10,y+10,x+10,y-10,orange,3.5);
    }
    const equation=(subtract?total:first+' ＋ '+second)+(removed?' − '+removed:'')+' ＝ '+(total-removed);
    const before=people?'おとな '+first+'にん　こども '+second+'にん':
      subtract?'はじめ '+total+'　へった '+removed:'はじめ '+first+'　ふえた '+second+(removed?'　へった '+removed:'');
    const note=worked?equation:before;
    label(180,lines*31+27,note,worked?teal:ink,18);
    return draw(lines*31+38,note+(step===null?'':removed?'。'+crossed+'こに せんを ひいたよ。':'。'+step+'こ ぬったよ。'));
  }
  storyTape(key,parts,captions,missing,worked,step){
    const {box,line,label,draw,ink,blue,teal,orange}=this.diagramCanvas(key);
    const total=parts.reduce((a,b)=>a+b),whole='ぜんぶ '+(worked||missing>=0?total:'□');
    const colors=[blue,teal,orange],labels=[];
    let x=15;
    label(180,21,whole,ink,19);
    parts.forEach((n,i)=>{
      const width=330*n/total,end=180+(i-(parts.length-1)/2)*(330/parts.length);
      const active=step===null||step>i,color=active?colors[i]:ink;
      box(x,34,width,26,active?['#bce5ff','#a5eadc','#ffe4ac'][i]:'#fff',color);
      line(x+width/2,60,end,78,color);
      const text=captions[i]+' '+(worked||i!==missing?n:'□');
      label(end,99,text,color,parts.length===2?18:16);
      labels.push(text);
      x+=width;
    });
    const equation=missing<0?parts.join(' ＋ ')+' ＝ '+total:total+' − '+parts[1-missing]+' ＝ '+parts[missing];
    if(worked)label(180,132,equation,teal,20);
    return draw(worked?143:110,whole+'。'+labels.join('、')+(worked?'。'+equation:''));
  }
  storyGroups(key,total,groups,extra,worked,step,capacity){
    const taking=key==='story-product-left',round=key==='story-remainder-round-up';
    const given=total-(taking?0:extra),size=round?capacity:given/groups;
    if(groups>10||size>9||size<1)return null;
    const {put,box,line,label,draw,ink,blue,teal,orange}=this.diagramCanvas(key);
    const organized=taking||worked||step===1;
    const cols=organized?Math.min(groups,5):Math.min(total,15),rows=Math.ceil((organized?groups:total)/cols);
    const text=taking?size+'ずつ '+groups+'くみ　へるのは '+extra:
      round?'ぜんぶ '+total+'　ひとくみ '+size+'まで':
      'ぜんぶ '+total+(extra?'　のこす '+extra:'')+'　'+groups+'くみ';
    label(180,21,text,ink,17);
    if(!organized){
      for(let i=0;i<total;i++){
        put('circle',{cx:180+(i%cols-(cols-1)/2)*22,cy:39+18*Math.floor(i/cols),r:7,
          fill:i<given?'#bce5ff':'#ffdd93',stroke:i<given?blue:orange,strokeWidth:1.5});
      }
      return draw(42+rows*18,text);
    }
    for(let i=0;i<groups;i++){
      const x=180+(i%cols-(cols-1)/2)*70,y=33+66*Math.floor(i/cols);
      const count=Math.min(size,given-i*size),short=count<size;
      box(x-30,y,60,58,short?'#fff3d7':'#e2f9f5',short?orange:teal,7);
      for(let j=0;j<size;j++){
        const cx=x+(j%3-1)*17,cy=y+12+17*Math.floor(j/3);
        put('circle',{cx,cy,r:6.5,fill:j>=count?'white':short?'#ffcf6e':'#8edecf',
          stroke:j>=count?'#bfb494':short?orange:teal,strokeWidth:1.6});
        if(taking&&i*size+j>=total-extra&&step!==0)line(cx-7,cy+7,cx+7,cy-7,orange,3);
      }
    }
    const equation=taking?size+' × '+groups+' − '+extra+' ＝ '+(total-extra):
      round?(groups-1)+'くみ と あまり '+total%size+' → '+groups+'くみ':
      (extra?total+' − '+extra+' ＝ '+given+'、':'')+given+' ÷ '+groups+' ＝ '+size;
    const bottom=32+rows*66;
    if(worked)label(180,bottom+21,equation,teal,17);
    return draw(bottom+(worked?32:0),text+(worked?'。'+equation:step===1?'。まとまりに したよ。':''));
  }
  storyActivity(q,step){
    const key=q.subtype||q.skill,{a,b,c}=q.visual||{};
    let max=1,title='まとまりを つくろう',action='わける',guide='ひとまとまりずつ かこんで みよう。';
    if(key==='difference'){
      max=a;title='ひとつずつ つなごう';action='つなぐ';
      guide=step===max?'せんで つながって いない ふうとうを かぞえよう。':'きってと ふうとうを ひとつずつ つなごう。';
    }else if(['total','remaining','add-expression','subtract-expression'].includes(key)){
      const take=key==='remaining'||key==='subtract-expression';
      max=c||b;
      title=take?'けして みよう':'いろを ぬろう';
      action=take?'ひとつ けす':'ひとつ ぬる';
      guide=take?'へった ぶんに せんを ひこう。のこったのは いくつ？':'しろい ところに いろを ぬろう。ぜんぶで いくつ？';
    }else if(q.isTape||['story-join','story-shortage','story-tens','story-combine','story-group','missing-addend'].includes(key)){
      max=key==='story-group'?3:2;title='テープを わけよう';action='いろを ぬる';
      guide='テープの ぶぶんと ぜんぶを みくらべよう。しかくに はいる かずは？';
    }else if(key==='story-product-left'){
      action='せんを ひく';guide='へる ぶんに せんを ひこう。のこりは いくつ？';
    }
    if(!Number.isInteger(max)||max<1||max>15||step<0||step>max||!Number.isInteger(step))return null;
    const visual=this.storyDiagram(q,false,step);
    if(!visual)return null;
    return {title,visual,guide,actions:[
      {label:'もどす',step:step-1,disabled:step===0},
      {label:action,step:step+1,disabled:step===max}
    ]};
  }
""";
}
