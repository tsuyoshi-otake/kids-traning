namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string NumberActivityScript = """
  numberActivity(q,step){
    if(!q||q.writtenArithmetic||(q.unitGrade||q.grade)>3)return null;
    const e=React.createElement,parts=[],ink='#233e5c',blue='#246195',teal='#11796e',amber='#b95416';
    const draw=(tag,props,...children)=>parts.push(e(tag,props,...children));
    const label=(x,y,value,fill=ink)=>draw('text',{x,y,fill,fontSize:22,fontWeight:900,textAnchor:'middle'},value);
    const tray=(x,y,width,height,fill,stroke,dashed=false)=>draw('rect',{x,y,width,height,rx:Math.min(15,height/3),fill,stroke,strokeWidth:2,strokeDasharray:dashed?'6 5':undefined});
    const token=(cx,cy,r,fresh=false)=>{
      draw('circle',{cx,cy,r,fill:fresh?'#ffad48':'#35b6a0',stroke:fresh?amber:teal,strokeWidth:1.7});
      draw('circle',{cx:cx-r*.27,cy:cy-r*.32,r:r*.24,fill:'#fff',opacity:.83});
    };
    const position=limit=>Number.isInteger(step)?Math.min(limit,Math.max(0,step)):0;
    const activity=(title,guide,description,index,limit,forward,back)=>({
      title,guide,visual:e('svg',{viewBox:'0 0 440 240',role:'img','aria-label':description},...parts),
      actions:[
        {label:forward,step:Math.min(limit,index+1),disabled:index===limit},
        {label:back,step:Math.max(0,index-1),disabled:index===0}
      ]
    });

    if(q.isCount||q.isOrder||q.isMoney){
      // Count in the same order as the question. The orange square is a
      // stopping point, not necessarily the last cell on the screen.
      const money=!!q.isMoney,order=!!q.isOrder,right=order&&q.od==='みぎ';
      const n=money?q.moneyPieces.length:order?q.oc:q.count,limit=order?q.op:n;
      const index=position(limit),columns=order?n:5,rows=Math.ceil(n/columns);
      const dx=Math.min(76,416/columns),dy=Math.min(76,212/rows),r=Math.min(dx,dy)*.42;
      for(let i=0;i<n;i++){
        const rank=right?n-i:i+1,visited=rank<=index,here=rank===index;
        const cx=220+(i%columns-(columns-1)/2)*dx,cy=120+(Math.floor(i/columns)-(rows-1)/2)*dy;
        const coin=money?q.moneyPieces[i]:0;
        const fill=order?(rank===limit?'#ffb64e':'#dbeafe'):visited?'#a7e8d7':
          money?(coin===10?'#f1b48b':coin===5?'#ffdc79':'#e4edf5'):'#ffe0a1';
        const props={fill,stroke:here?ink:visited?teal:'#9b896a',strokeWidth:here?5:2,'data-counted':visited};
        if(order)draw('rect',{...props,x:cx-r,y:cy-r,width:r*2,height:r*2,rx:7});
        else draw('circle',{...props,cx,cy,r});
        if(money){
          if(coin===5)draw('circle',{cx,cy:cy-r*.48,r:r*.17,fill:'#fff',stroke:ink});
          label(cx,cy+(coin===5?12:8),coin,ink);
        }
        if(visited){
          const y=money?cy-r+2:cy;
          draw('path',{d:'M'+(cx-9)+' '+y+'l6 6 13 -14',fill:'none',stroke:teal,strokeWidth:5,strokeLinecap:'round'});
        }
      }
      if(order){
        label(48,64,'ひだり',ink);
        label(400,64,'みぎ',ink);
      }
      const finished=index===limit,back='1つ もどす';
      if(money){
        // Leave the current addition to the learner, including the last one.
        const sum=q.moneyPieces.slice(0,Math.max(0,index-1)).reduce((a,b)=>a+b,0);
        const guide=!index?'ひだりうえから、1まいずつ たそう。':
          sum+'えん と '+q.moneyPieces[index-1]+'えん。'+(finished?'ぜんぶで いくら？':'あわせて いくら？');
        return activity('おかねを かぞえよう',guide,'おかね。'+index+'まいに しるし。',index,limit,'1まい すすむ',back);
      }
      const guide=order?(finished?'オレンジで とまったね。なんばんめ だった？':
        q.od+'から、オレンジまで ひとつずつ かぞえよう。'):
        finished?'みんなに しるしが ついたね。いくつ あった？':'しるしが つくたびに、こえに だして かぞえよう。';
      return activity(order?'なんばんめかな？':'いくつかな？',guide,
        (order?q.od+'から ':'')+index+'こに しるし。',index,limit,'1つ すすむ',back);
    }
    if(q.topic==='add'||q.topic==='sub'){
      const add=q.topic==='add',a=add?q.n1:q.a,b=add?q.n2:q.b;
      // Three-term and parenthesized questions may store a partial sum in n1 or n2.
      if(!Number.isInteger(a)||!Number.isInteger(b)||a<1||b<1||(!add&&b>a))return null;
      if(q.prompt&&String(q.prompt).replace(/\s/g,'').replace('−','-').replace('＋','+')!==a+(add?'+':'-')+b)return null;
      const unit=[1000,100,10,1].find(v=>a%v===0&&b%v===0),start=a/unit,change=b/unit;
      if(start>99||change>19||(add&&start+change>99))return null;

      // A regroup is its own action. It must conserve the value on the board and in the tray.
      const frames=[{bars:Math.floor(start/10),loose:start%10,moved:0}];
      const advance=(action,bars,loose,moved)=>frames.push({action,bars,loose,moved});
      const sign=add?1:-1,verb=add?'たす':'ひく';
      if(change>=10)advance('ぼうを '+verb,frames[0].bars+sign,frames[0].loose,10);
      for(let i=change-change%10;i<change;i++){
        let {bars,loose}=frames[frames.length-1];
        if(!add&&loose===0){
          bars--;
          loose=10;
          advance('ぼうを ばらす',bars,loose,i);
        }
        loose+=sign;
        advance('1こ '+verb,bars,loose,i+1);
        if(loose===10)advance('ぼうに まとめる',bars+1,0,i+1);
      }
      const limit=frames.length-1,index=position(limit),now=frames[index],next=frames[index+1];
      const previous=frames[index-1],pending=add?change-now.moved:now.moved;
      const block=(x,y,r,fresh)=>{
        draw('rect',{x:x-r,y:y-r,width:r*2,height:r*2,rx:4,fill:fresh?'#ffb555':'#68cfba',
          stroke:fresh?amber:teal,strokeWidth:2,'data-single':unit});
      };
      const rod=(x,y,h,fresh)=>{
        draw('rect',{x,y,width:17,height:h,rx:4,fill:fresh?'#ffb555':'#68cfba',stroke:fresh?amber:teal,strokeWidth:2,'data-bundle':unit*10});
        for(let j=1;j<10;j++)draw('path',{d:'M'+x+' '+(y+j*h/10)+'h17',stroke:fresh?amber:teal,strokeWidth:1});
      };
      label(108,26,'ぼうは '+(unit*10),blue);
      label(327,26,'ブロックは '+unit,teal);
      tray(6,37,204,126,'#f0f7ff','#97bad8');
      for(let i=0;i<now.bars;i++)rod(17+i*20.5,45,110,i>=frames[0].bars);
      tray(222,37,212,126,'#f0fbf6','#91caba');
      for(let i=0;i<10;i++){
        const x=248+(i%5)*40,y=i<5?72:128;
        draw('rect',{x:x-18,y:y-20,width:36,height:40,rx:9,fill:'#fff',stroke:'#c4ded9',strokeWidth:1.6});
        if(i<now.loose)block(x,y,14,add?(now.bars>frames[0].bars||i>=frames[0].loose):now.bars<frames[0].bars-Math.floor(now.moved/10));
      }
      label(34,214,verb,amber);
      draw('path',{d:add?'M73 219v-27m-9 10 9-10 9 10':'M73 192v27m-9-10 9 10 9-10',stroke:amber,strokeWidth:4,strokeLinecap:'round',strokeLinejoin:'round',fill:'none'});
      tray(94,177,340,57,'#fff6e7','#dfa765');
      if(pending>=10)rod(105,185,41,true);
      for(let i=0;i<pending%10;i++)block(144+i*33,206,12.5,true);
      const guide=!next?(add?'あわせた かずを かぞえよう。':'うえに のこった かずは いくつ？'):
        add&&now.loose===10?'ブロックが 10こ！ ぼう 1ぽんに まとめよう。':
        next.bars<now.bars&&next.moved===now.moved?'ブロックが たりないね。ぼう 1ぽんを 10こに ばらそう。':
        next.moved-now.moved===10?'まず ぼうを 1ぽん '+verb+'よ。':
        add?'したの ブロックを 1こずつ うえに うつそう。':'うえの ブロックを 1こずつ したに うつそう。';
      const undo=previous&&previous.moved===now.moved?(add?'ばらす':'まとめる'):'1かい もどす';
      return activity(add?'あわせて みよう':'とって みよう',guide,
        'うえの わくに '+(unit*10)+'の ぼうが '+now.bars+'ほん、'+unit+'の ブロックが '+now.loose+'こ。したの わくに ぼうが '+Math.floor(pending/10)+'ほん、ブロックが '+pending%10+'こ。',
        index,limit,next?next.action:now.action,undo);
    }

    const multiply=q.topic==='mul'&&q.op==='mul',divide=q.topic==='div'&&q.op==='div';
    if(!multiply&&!divide)return null;
    const byGroup=divide&&q.byGroup;
    const groups=multiply?q.b:byGroup?q.q0:q.d,each=multiply?q.a:byGroup?q.d:q.q0;
    if(![groups,each].every(v=>Number.isInteger(v)&&v>=1&&v<=9))return null;
    if(divide&&q.n!==groups*each)return null;
    const limit=multiply||byGroup?groups:each,index=position(limit),finished=index===limit;
    let left=5;
    if(divide){
      const remaining=q.n-index*q.d;
      label(92,27,'のこり',blue);
      tray(5,40,174,194,'#f0f7ff','#97bad8');
      const columns=Math.min(9,Math.ceil(Math.sqrt(q.n))),pitch=Math.min(30,154/columns);
      for(let i=0;i<remaining;i++){
        token(92+(i%columns-(columns-1)/2)*pitch,54+pitch*(Math.floor(i/columns)+.5),pitch*.39);
      }
      left=192;
    }
    const width=435-left,heading=multiply?each+'こずつ  '+groups+'さら':byGroup?each+'こずつ':groups+'人に くばろう';
    label(left+width/2,27,heading,teal);
    // In grouping division only the next empty bag is visible, never the answer's worth of bags.
    const columns=byGroup?(groups<=6?2:3):groups<=2?groups:groups<=4?2:3,rows=byGroup?3:Math.ceil(groups/columns);
    const cardWidth=width/columns-7,cardHeight=198/rows-7;
    const shown=byGroup?Math.min(index+1,groups):groups;
    for(let g=0;g<shown;g++){
      const count=multiply||byGroup?(g<index?each:0):index;
      const fresh=(multiply||byGroup)&&g===index-1;
      const x=left+3.5+g%columns*(cardWidth+7),y=40+Math.floor(g/columns)*(cardHeight+7);
      tray(x,y,cardWidth,cardHeight,fresh?'#fff6e7':count?'#ecfaf5':'#f5f8fc',fresh?'#d97a25':count?'#68b59e':'#95b0c8',!count);
      const across=divide&&!byGroup?3:Math.min(5,each);
      const down=divide&&!byGroup?3:Math.ceil(each/across);
      const gap=Math.min(40,(cardWidth-9)/across,(cardHeight-7)/down);
      for(let i=0;i<count;i++){
        const cx=x+cardWidth/2+(i%across-(across-1)/2)*gap,cy=y+cardHeight/2+(Math.floor(i/across)-(down-1)/2)*gap;
        token(cx,cy,gap*.385,fresh||(!multiply&&!byGroup&&i===count-1));
      }
    }
    if(multiply)return activity('おさらを ならべよう',
      finished?'みんなで いくつ？ おさらごとに たして みよう。':'おさら 1まいに '+each+'こ。1まい ふやすと いくつ ふえるかな？',
      each+'こずつ のせた おさらが '+index+'さら。',index,limit,'1さら ふやす','1さら へらす');
    if(byGroup)return activity('ふくろに いれよう',
      finished?'つかった ふくろは いくつかな？':'ひだりから '+each+'こ とって、1ふくろに いれよう。',
      q.n+'こから '+each+'こずつ ふくろに いれます。のこりは '+(q.n-index*q.d)+'こ。',index,limit,'1ふくろ つくる','1ふくろ もどす');
    return activity('おなじ かずに わけよう',
      finished?'みんな おなじ かずだね。ひとりぶんを かぞえよう。':groups+'人に 1こずつ くばろう。わく 1つが ひとりぶんだよ。',
      q.n+'こを '+groups+'人に おなじ かずずつ くばります。のこりは '+(q.n-index*q.d)+'こ。',index,limit,'1こずつ くばる','1こずつ もどす');
  }
""";
}
