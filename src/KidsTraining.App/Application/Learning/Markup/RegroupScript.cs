namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string RegroupScript = """
  regroupDiagram(q,worked){
    if((q.unitGrade||q.grade)>3||q.writtenArithmetic)return null;
    // Preserve the ten frames and coin-counting controls already shown on early questions.
    if(q.isMoney||q.topic==='money'){
      if(q.isMoney&&!worked)return null;
      const plan=this.shoppingPlan(q);
      return plan?this.shoppingBoard(plan,worked):null;
    }
    if(!worked&&(q.difficulty<=2||q.mode==='hissan-steps'))return null;
    const add=q.topic==='add',a=add?q.n1:q.a,b=add?q.n2:q.b;
    if((!add&&q.topic!=='sub')||!Number.isInteger(a)||!Number.isInteger(b)||a<1||b<1||(!add&&a<b))return null;
    // Some prompts store intermediate totals in these same fields.
    if(String(q.prompt).replace(/\s/g,'').replace('−','-').replace('＋','+')!==a+(add?'+':'-')+b)return null;
    const unit=[1000,100,10,1].find(v=>a%v===0&&b%v===0);
    const first=a/unit,second=b/unit,ones=first%10,delta=second%10;
    if(first>99||second>19||add&&first+second>99||(add?ones+delta<10:ones>=delta))return null;

    const {box,label,line,put,draw,ink,teal,orange}=this.diagramCanvas(add?'carry-blocks':'borrow-blocks');
    const sign=add?'＋':'−',tens=Math.floor(first/10),otherTens=Math.floor(second/10);
    const result=add?first+second:first-second;
    const row=(y,title,bars,loose,accent=-1,crossed=0,crossedRods=0)=>{
      label(38,y+6,title,ink,18);
      box(76,y-24,117,48,'#eef6ff','#99b9d6',8);
      box(200,y-24,155,48,'#f2fbf6','#92cabc',8);
      for(let j=0;j<bars;j++){
        const x=83+j*12,fresh=worked&&add&&j===bars-1&&accent===0;
        const color=fresh?orange:teal;
        put('rect',{x,y:y-19,width:9,height:38,rx:1.5,fill:fresh?'#ffcb83':'#7ed9c8',stroke:color,'data-bundle':10*unit});
        for(let k=1;k<10;k++)line(x,y-19+k*3.8,x+9,y-19+k*3.8,color,.7);
        if(j>=bars-crossedRods)line(x-1,y+16,x+10,y-16,'#9b1d23',3);
      }
      const cols=loose>10?10:5,pitch=cols===10?15:23,side=cols===10?12:17;
      for(let j=0;j<loose;j++){
        const x=277+(j%cols-(cols-1)/2)*pitch,cy=y+(j<cols?-10:10);
        const fresh=accent>=0&&j>=accent;
        put('rect',{x:x-side/2,y:cy-side/2,width:side,height:side,rx:2,strokeWidth:1.6,
          stroke:fresh?orange:teal,fill:fresh?'#ffcd7e':'#80deca','data-single':unit});
        if(j>=loose-crossed)line(x-7,cy+7,x+7,cy-7,'#9b1d23',3);
      }
    };
    label(134,20,unit*10+'の ぼう',ink,17);
    label(277,20,unit+'の ブロック',ink,17);
    const prompt=a+' '+sign+' '+b;
    if(!worked){
      row(54,String(a),tens,ones);
      row(110,sign+' '+b,otherTens,delta,0);
      return draw(139,prompt+'。ぼうは '+10*unit+'、ブロックは '+unit+'。');
    }
    // The first row shows the instant ten singles are exchanged for a rod, or vice versa.
    const change=add?unit+'が 10こで '+10*unit+'の ぼうに':10*unit+'の ぼうを '+unit+'の 10こに';
    if(add)row(54,'たす',tens+otherTens,ones+delta,ones);
    else row(54,'ばらす',tens-1,10+ones,ones,delta,otherTens);
    put('path',{d:'M25 85v18m-7 -7 7 7 7-7',fill:'none',stroke:orange,strokeWidth:4});
    label(197,101,change,orange,18);
    row(135,String(result*unit),Math.floor(result/10),result%10,add?0:-1);
    return draw(165,prompt+'。'+change+'。'+(add?'あわせて ':'のこりは ')+result*unit+'。');
  }

  yenCoinCell(value){
    const fill=value===10?'#f1b48b':value===5?'#ffdc79':'#e4edf5';
    const border=value===10?'#9d4819':value===5?'#94601a':'#526982';
    const hole=value===5?'padding-top:8px;background-image:radial-gradient(circle at 50% 18%,#fff 3px,#94601a 4px,transparent 5px);':'';
    return {text:value+'円',style:'flex:none;width:44px;height:44px;box-sizing:border-box;border-radius:50%;display:flex;align-items:center;justify-content:center;'+
      'font-size:14px;font-weight:900;color:#203e5b;border:3px double '+border+';background:'+fill+';'+hole};
  }

  // The generator stores only givens, so the same model works in placement, review and practice.
  shoppingPlan(q){
    const plan=q.moneyPlan||{},kind=plan.kind;
    const {small,large,n,spent,paid,price,goods,prices}=plan;
    const coins=value=>{
      const pieces=[];
      for(const piece of [1000,500,100,50,10,5,1]){
        const count=Math.floor(value/piece);
        if(count)pieces.push(...Array(count).fill(piece));
        value%=piece;
      }
      return pieces;
    };
    const yen=v=>v+'えん',sheets=v=>v+'まい';
    const row=(title,amount,pieces=coins(amount))=>({title,text:yen(amount),pieces});
    const repeat=(piece,count)=>Array(count).fill(piece);
    if(q.isMoney){
      const p=q.moneyPieces;
      if(!Array.isArray(p)||!p.length||p.length>20||p.some(v=>![1,5,10,50,100,500].includes(v)))return null;
      const sum=p.reduce((a,b)=>a+b,0);
      return {kind:'count',inputs:[],result:row('ぜんぶ',sum,p)};
    }
    if(kind==='sum'){
      if(!Array.isArray(goods)||goods.length!==2||!goods.every(name=>typeof name==='string'&&name.length<=5))return null;
      if(!Array.isArray(prices)||prices.length!==2||!prices.every(v=>Number.isInteger(v)&&v>0&&v<1000&&v%10===0))return null;
      const inputs=prices.map((v,i)=>row(goods[i],v));
      return {kind,inputs,result:row('あわせて',prices[0]+prices[1]),moves:inputs.flatMap(r=>r.pieces)};
    }
    if(kind==='change'){
      if(![100,500,1000].includes(paid)||!Number.isInteger(price)||price<=0||price>=paid||price%10)return null;
      const result=row('おつり',paid-price);
      return {kind,inputs:[row('はらう',paid),row('ねだん',price)],result,moves:result.pieces,start:price};
    }
    if(![10,100].includes(small))return null;
    if(kind==='total'&&Number.isInteger(n)&&n>0&&n<=10){
      const moves=repeat(small,n);
      return {kind,inputs:[{title:yen(small),text:sheets(n),pieces:moves}],result:row('ぜんぶ',small*n),moves};
    }
    if(![100,500,1000].includes(large)||large<=small||large/small>10)return null;
    const count=large/small;
    if(kind==='exchange'||kind==='missing'){
      const known=kind==='missing'?n:0;
      if(!Number.isInteger(known)||known<0||known>=count)return null;
      const inputs=[row('もと',large)];
      if(known)inputs.push({title:'いま',text:sheets(known),pieces:repeat(small,known)});
      const moves=repeat(small,count-known);
      return {kind,inputs,result:{title:known?'あと':yen(small),text:sheets(moves.length),pieces:moves},moves,start:known*small};
    }
    if(kind==='spent'&&Number.isInteger(spent)&&spent>0&&spent<count){
      const moves=repeat(small,count);
      return {kind,inputs:[row('もと',large),{title:'つかった',text:sheets(spent),pieces:moves.slice(0,spent)}],
        result:row('のこり',large-spent*small,moves.slice(spent)),moves,spent};
    }
    return null;
  }
  shoppingBoard(plan,worked,step){
    const {box,put,label,line,draw,ink,teal,orange,blue}=this.diagramCanvas('yen-'+plan.kind);
    const {kind,inputs,result,moves,spent}=plan;
    const coin=(value,x,y,r,used)=>{
      const special=value===500||value===5,copper=value===10;
      const fill=special?'#ffdc79':copper?'#f1b48b':'#e4edf5';
      const border=special?'#94601a':copper?'#9d4819':'#526982';
      if(value===1000){
        put('rect',{x:x-43,y:y-18,width:86,height:36,rx:3,fill:'#d7effc',stroke:blue,strokeWidth:2,'data-note-yen':1000});
        put('ellipse',{cx:x-26,cy:y,rx:9,ry:12,fill:'#fff',stroke:blue});
        label(x+11,y+6,'1000',ink,17);
        return;
      }
      const hole=value===5||value===50;
      put('circle',{cx:x,cy:y,r,fill:used?'#eee':fill,stroke:border,strokeWidth:1.8,'data-coin-yen':value});
      put('circle',{cx:x,cy:y,r:r-2.6,fill:'none',stroke:border,strokeWidth:.8});
      if(hole)put('circle',{cx:x,cy:y-r*.43,r:r*.19,fill:'#fff',stroke:border});
      label(x,y+r*(hole?.53:.29),String(value),ink,r*(value>=100?.77:.92));
      if(used)line(x-r*.85,y+r*.85,x+r*.85,y-r*.85,orange,3);
    };
    const rows=inputs.slice();
    if(worked)rows.push(result);
    if(step!==undefined){
      const pieces=kind==='spent'?moves:moves.slice(0,step);
      const counting=kind==='missing'||kind==='exchange';
      const sum=pieces.reduce((a,b)=>a+b,0);
      const text=kind==='spent'?step+'まい':counting?(step===moves.length?'？':step)+'まい':(step===moves.length?'？':sum)+'えん';
      rows.push({title:kind==='spent'?'しるし':kind==='change'?'おつり':kind==='missing'?'あと':'かぞえる',text,pieces});
    }
    let y=4;
    const descriptions=[];
    rows.forEach(({title,text,pieces},index)=>{
      const last=index===rows.length-1&&(worked||step!==undefined);
      const hasNote=pieces[0]===1000,first=hasNote?1:0;
      const count=pieces.length-first,twoRows=count>(hasNote?4:7),cols=twoRows?Math.ceil(count/2):Math.max(1,count);
      const pitch=Math.min(40,(246-(hasNote?91:0))/cols);
      const height=twoRows?82:56;
      const color=last?teal:index?orange:blue;
      box(3,y,354,height,last?'#e5fbf2':index?'#fff6e4':'#eef6ff',color,10);
      label(55,y+height/2-4,title,color,17);
      label(55,y+height/2+17,text,ink,18);
      if(hasNote)coin(1000,148,y+height/2,0,false);
      for(let i=0;i<count;i++){
        const cx=106+(hasNote?91:0)+(i%cols+.5)*pitch;
        const cy=y+height/2+(twoRows?(i<cols?-19:19):0);
        coin(pieces[i+first],cx,cy,Math.min(18,pitch*.46),last&&kind==='spent'&&!worked&&i<step);
      }
      descriptions.push(title+' '+text+(pieces.length?'。'+pieces.join('、')+'えん':''));
      y+=height+6;
    });
    return draw(y,descriptions.join('。'));
  }
  regroupActivity(q,step){
    // The existing ten-frame activity owns arithmetic; the original counter owns loose coins.
    if(q.topic!=='money'||q.isMoney)return null;
    const plan=this.shoppingPlan(q);
    if(!plan)return null;
    const spending=plan.kind==='spent',end=spending?plan.spent:plan.moves.length;
    const i=Math.min(step,end),next=plan.moves[i];
    const running=plan.moves.slice(0,i).reduce((a,b)=>a+b,plan.start||0);
    const guide=i===end?'まいすうと きんがくを たしかめよう。':
      spending?'つかった おかねに しるしを つけよう。':
      plan.kind==='change'?'ねだんと おつりで '+running+'えん。はらった きんがくまで たそう。':
      plan.kind==='missing'||plan.kind==='exchange'?'いま '+running+'えん。もとの おかねと おなじに しよう。':'1まいずつ かぞえよう。';
    return {title:spending?'のこりは いくら？':plan.kind==='change'?'おつりを かえそう':'おかねを あわせよう',
      guide,visual:this.shoppingBoard(plan,false,i),
      actions:[{label:spending?'1まい つかう':next?next+'えん たす':'おわり',step:Math.min(i+1,end),disabled:i===end},
        {label:'1まい もどす',step:Math.max(0,i-1),disabled:i===0}]};
  }
""";
}
