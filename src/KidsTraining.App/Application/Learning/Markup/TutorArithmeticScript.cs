namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string TutorArithmeticScript = """
  tutorExpression(q){
    // q.a and q.b can combine two subtractions. The printed expression
    // preserves their order in both current and historical questions.
    if(q?.writtenArithmetic||q?.mode==='hissan-steps'||typeof q?.prompt!=='string'||q.prompt.length>1200)return null;
    const source=q.prompt.normalize('NFKC').trim().replace(/[−–]/g,'-');
    return source.match(/^(\d{1,2})\s*([+\-×÷])\s*(\d{1,2})(?:\s*([+\-])\s*(\d{1,2}))?(?:\s*=\s*\?)?$/);
  }
  tutorArithmetic(q,variant=0){
    const grade=Number(q?.grade),match=this.tutorExpression(q);
    if(!match||!Number.isInteger(grade)||grade<1||grade>6||
       !Number.isInteger(variant)||variant<0||variant>3)return null;
    const [,first,op,second,last,third]=match,ops=last?[op,last]:[op];
    let nums=last?[+first,+second,+third]:[+first,+second];
    const times=op==='×',divide=op==='÷',grouped=times||divide;
    const change=(n,sign,m)=>sign==='+'?n+m:n-m;
    const results=values=>{
      const out=[values[0]];
      for(const [i,sign] of ops.entries())out.push(change(out[i],sign,values[i+1]));
      return out;
    };
    if(grouped){
      const groups=nums[1],each=times?nums[0]:nums[0]/groups;
      if(last||grade<(times?2:3)||groups<1||groups>9||!Number.isInteger(each)||each<1||each>9||
         String(q.answer)!==String(times?groups*each:each))return null;
      const perPlate=(each-1+variant)%9+1;
      nums=[times?perPlate:perPlate*groups,groups];
    }else{
      const original=results(nums);
      if(original.some(n=>n<0||n>99)||String(q.answer)!==String(original.at(-1)))return null;
      if(variant){
        const [a,b,c]=nums,largest=Math.max(...original,...nums);
        const ceiling=[10,20,30,99].find(n=>largest<=n);
        // Keep the sign sequence and number range. Vary equal takeaways
        // together. A small bounded set also covers edge cases such as 0 − 0.
        const candidates=[],answers=new Set([original.at(-1)]);
        const offer=(x,y=b,z=c)=>{
          const values=last?[x,y,z]:[x,y],totals=results(values),answer=totals.at(-1);
          if(values.some(n=>n<0||n>ceiling)||totals.some(n=>n<0||n>ceiling)||answers.has(answer))return;
          answers.add(answer);
          candidates.push(values);
        };
        if(op==='-'&&last==='-'&&b>1&&c>1)offer(a+3,b-1,c-1);
        for(const d of [-1,1,-2,2,-3,3])offer(a+d);
        for(let x=4;x<=8&&candidates.length<3;x++)offer(x,1,1);
        nums=candidates[variant-1];
      }
    }
    const words={'+':'たす','-':'ひく','×':'かける','÷':'わる'};
    const operations=ops.map((sign,i)=>(sign==='-'?'−':sign)+' '+nums[i+1]);
    const segments=[nums[0]+' '+operations[0],...operations.slice(1)];
    const spoken=ops.reduce((s,sign,i)=>s+' '+words[sign]+' '+nums[i+1],String(nums[0]));
    const steps=[];
    const ask=(say,expected,help,visual)=>steps.push({say,expected:String(expected),help,visual});
    const [a,b]=nums;
    if(grouped){
      const each=times?a:a/b;
      ask('あめを おさらに わけるよ。おさらは なんまい あるかな？',b,
        'あおい わくが おさらだよ。ひとつずつ ゆびで さしてみよう。',this.tutorTrays(b,0));
      ask(times?a+'こずつ、'+b+'まいの おさらに のせたよ。ぜんぶで なんこ？':
        a+'こを '+b+'まいの おさらに おなじ かずずつ わけたよ。ひとさらに なんこ？',
        times?a*b:each,times?'ひとさらぶんずつ たしてみよう。':'どれか ひとさらを えらんで、その なかを かぞえよう。',
        this.tutorTrays(b,each));
    }else{
      const totals=results(nums);
      if(!last){
        const gap=op==='+'&&a>0&&a<10&&a+b>10;
        const borrow=op==='-'&&a>10&&a%10>0&&a%10<b&&b<10;
        const warmup=gap?'あめが '+a+'こ。あと なんこで 10こに なるかな？':
          borrow?'あめを 10こずつ ならべたよ。10こに ならない はんぱな あめは なんこ？':
          'あめを ならべたよ。いま なんこ あるかな？';
        ask(warmup,gap?10-a:borrow?a%10:a,gap?'てんてんの まるを かぞえてみよう。':
          borrow?'さいごの れつだけを かぞえてね。':'ひだりから じゅんに かぞえてね。ひとつの れつに 10こずつ はいるよ。',
          this.tutorCandies(a,0,0,gap));
      }
      for(const [i,sign] of ops.entries()){
        const before=totals[i],amount=nums[i+1],add=sign==='+',ones=before%10;
        const start=i===0?'あめが '+before+'こ あるよ。':op==='-'?'のこった '+before+'こから、':'いま '+before+'こ あるね。';
        const say=add?(i?'いま '+before+'こ あるね。':start)+amount+'こ もらったら、ぜんぶで なんこ？':
          start+(i&&op==='-'?'もう ':'')+amount+'こ たべたら、いくつ のこるかな？';
        let help=add?'もとから あった あめに、きいろい あめを たして かぞえよう。':
          'ばつの ついた あめは とったよ。ばつの ない あめだけを かぞえよう。';
        if(!amount)help='うごかす あめは ないね。はじめの かずを みよう。';
        else if(add&&ones&&amount<10&&ones+amount>10)
          help='まず '+(10-ones)+'こ たして、10この れつを つくろう。きいろい あめの のこりも たしてね。';
        else if(!add&&ones&&amount<10&&ones<amount)
          help='まず はんぱな '+ones+'こを とろう。つぎに 10この れつから あと '+(amount-ones)+'こ とってね。';
        const previous=i&&op==='-'&&!add?b:0;
        ask(say,totals[i+1],help,this.tutorCandies(before,add?amount:-amount,previous));
        // A learner stuck at 12 − 4 can first remove just two, count
        // what remains, then remove the other two. Draw only when needed.
        if(!add&&before>10&&before<20&&amount<10&&ones<amount){
          const left=amount-ones;
          steps.at(-1).split=()=>[
            {say:amount+'こを わけて とろう。まず '+ones+'こだけ とるよ。いま なんこ？',
              expected:'10',help:'したの れつを かくして、うえの あめだけ かぞえよう。',
              visual:this.tutorCandies(before,-ones,previous)},
            {say:'10こに なったね。あと '+left+'こ とると、いくつ のこるかな？',
              expected:String(totals[i+1]),help:'うすい ばつも あかい ばつも、かぞえないよ。みどりの あめは なんこ？',
              visual:this.tutorCandies(10,-left,previous+ones)}
          ];
        }
      }
    }
    return {prompt:segments.join(' '),segments,spoken,answer:steps.at(-1).expected,steps,nums,ops};
  }
  tutorMathReply(plan,index,text){
    const step=plan?.steps?.[index];
    if(!step||!plan.ops)return null;
    const [a,b,c]=plan.nums,words=String(text??'').normalize('NFKC').replace(/\s/g,'').replace(/−/g,'-');
    if(plan.ops.join('')==='--'){
      const next=index===0?'まず 1かいめの のこりを かぞえよう。':'さっき のこった あめから もう '+c+'こ とろう。';
      if(words.includes(b+'+'+c)||/足し|足す|たし算|たして|たす|あわせ|合わせ|まとめ|いっぺん|一度に/.test(words))
        return 'とる ぶんを ふたつ あわせて、はじめの '+a+'こから まとめて ひいても いいよ。'+next;
      if(index===1&&(words.includes(a+'から')||words.includes(a+'-'+c)||/また|最初|さいしょ|戻|もど|のこり|残り|もとから/.test(words)||Number(words)===a-c))
        return 'はじめに とった あめは もどさないよ。のこった '+(a-b)+'こから '+c+'こ とってみよう。';
      if(words.includes(b+'-'+c)||words.includes(b+'ひく'+c)||words.includes(b+'引く'+c)||
         /0だから|ゼロだから|うしろから|後ろから|みぎから|右から/.test(words)||Number(words)===a)
        return 'うしろの ふたつは、どちらも とる かずだよ。ひだりから じゅんに ひこう。'+next;
      if(!index&&(words.includes(a+'-'+b)||words.includes(a+'ひく'+b)||words.includes(a+'から'+b)))return step.help;
      if(/なんで|なぜ|どうして|2回|にかい|二回/.test(words))
        return 'あさに '+b+'こ、おやつに '+c+'こ たべたよ。たべる たびに あめは へるね。'+next;
    }
    if(/わから|分から|わかん|できな|むずかし|難し|くり[さあ]|繰り|にがて|どうや|たすけ|ヒント/.test(words))
      return step.help;
    return null;
  }
  tutorCandies(before,delta,earlier,tenFrame=false){
    const e=React.createElement,parts=[],kept=Math.min(before,before+delta),total=Math.max(before,before+delta)+earlier;
    const rows=Math.ceil(Math.max(total,1)/10),wide=rows>5,columns=wide?2:1,perColumn=Math.ceil(rows/columns);
    const dx=wide?25:49,dy=Math.min(68,154/perColumn),scale=Math.min(dx/47,dy/32,1);
    const legend=earlier?'うすい × は まえに、あかい × は いま とったよ':
      delta<0?'あかい × は とった あめだよ':delta>0?'きいろの あめを たそう':tenFrame?'10こに しよう':'あめを かぞえよう';
    parts.push(e('text',{x:280,y:28,textAnchor:'middle',fontSize:21,fontWeight:900,fill:'#285269'},legend));
    // Keep the candies in place on the second subtraction. Faded crosses
    // belong to the previous turn, red crosses to the new one.
    const slots=tenFrame?10:total;
    for(let i=0;i<slots;i++){
      const row=Math.floor(i/10),column=Math.floor(row/perColumn),n=i%10;
      const x=(column+.5)*560/columns+(n-4.5)*dx+(n>=5?1:-1)*dx*.15;
      const y=120+(row%perColumn-(perColumn-1)/2)*dy;
      if(i>=total){
        parts.push(e('circle',{cx:x,cy:y,r:15,stroke:'#bc8937',strokeWidth:2,strokeDasharray:'4 4',fill:'#fff8db'}));
        continue;
      }
      const state=i<kept?'kept':i>=total-earlier?'previous':delta<0?'removed':'added';
      const crossed=state==='removed'||state==='previous';
      const [fill,line]=crossed?['#f9e2d8','#b56959']:state==='added'?['#ffd16c','#a25c00']:['#53d0b3','#09695e'];
      parts.push(e('g',{'data-tutor-candy':state,transform:'translate('+x+' '+y+') scale('+scale+')',opacity:state==='previous'?0.32:1},
        e('path',{d:'M-7 0L-20 -8V8Z M7 0L20 -8V8Z',fill,stroke:line,strokeWidth:1.7,strokeLinejoin:'round'}),
        e('circle',{r:12,fill,stroke:line,strokeWidth:2}),
        e('path',{d:'M-8 -4Q-4 -10 2 -8 M-5 7Q5 5 8 -3',fill:'none',stroke:'#fff',strokeWidth:3,strokeLinecap:'round'}),
        crossed?e('path',{d:'M-13 -12L13 12M13 -12L-13 12',stroke:'#b42e32',strokeWidth:4.5,strokeLinecap:'round'}):null));
    }
    if(!slots)parts.push(e('rect',{x:53,y:70,width:454,height:88,rx:18,stroke:'#88adbc',strokeWidth:2,strokeDasharray:'6 6',fill:'#edf8f9'}));
    const description=legend+'。'+before+'こ'+(delta<0?'から '+(-delta)+'こ とる。':delta>0?'に '+delta+'こ たす。':'。')+
      (earlier?'うすい ばつは まえに とった ぶん。':'');
    return this.tutorPicture(description,parts);
  }
  tutorTrays(groups,each){
    const e=React.createElement,parts=[],cols=Math.min(3,groups),rows=Math.ceil(groups/cols);
    const w=540/cols,h=192/rows;
    for(let i=0;i<groups;i++){
      const x=10+(i%cols)*w,y=9+Math.floor(i/cols)*h;
      parts.push(e('rect',{'data-tutor-tray':i,x:x+4,y:y+4,width:w-8,height:h-8,rx:16,fill:'#eaf6ff',stroke:'#3573a2',strokeWidth:2}));
      if(!each)continue;
      const strip=Math.min(each,5),pitch=Math.min(36,(h-18)/Math.ceil(each/5),(w-16)/strip);
      for(let j=0;j<each;j++){
        const cx=x+w/2+(j%5-(Math.min(5,each-5*Math.floor(j/5))-1)/2)*pitch;
        const cy=y+h/2+(Math.floor(j/5)-(Math.ceil(each/5)-1)/2)*pitch;
        parts.push(e('circle',{cx,cy,r:pitch*.37,stroke:'#09695e',strokeWidth:2,fill:'#53d0b3'}));
      }
    }
    return this.tutorPicture(each?'おなじ かずずつ あめを のせた おさら':'あおい わくの おさら',parts);
  }
  tutorPicture(description,parts){
    return React.createElement('svg',{viewBox:'0 0 560 210',role:'img','aria-label':description,
      style:{display:'block',width:'100%',maxWidth:560,maxHeight:210,margin:'auto'}},...parts);
  }
""";
}
