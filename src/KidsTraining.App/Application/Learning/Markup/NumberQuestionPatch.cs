namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildNumberQuestionScript()
    {
        return """
  leftRightNames(){return {apple:'りんご',book:'ほん',umbrella:'かさ',cap:'ぼうし',chair:'いす',star:'ほし',box:'はこ',clock:'とけい'};}
  leftRightTarget({things,from,side}){
    const left=side==='ひだり';
    return from<0?(left?0:things.length-1):from+(left?-1:1);
  }
  pickKazu(p){
    const g=this.effectiveGrade(p),stage=this.topicStage(p,'kazu');
    // A distractor is a number the child has to read, too.
    const limit=(g===1?[10,10,20,120,120]:g===2?[999,999,1000,9999,10000]:
      [99999,99999,99999,99999,100000000])[stage-1];
    const choices=(n,pool)=>this.pick4(String(n),
      [...pool,n-1,n+1,n-2,n+2,n-3,n+3].filter(v=>v>=0&&v<=limit).map(String));
    const mc=(prompt,n,pool,explanation)=>({topic:'kazu',mode:'choices',prompt,answer:String(n),choices:choices(n,pool),explanation});
    const cmp=(min,max)=>{
      // Select four distinct numbers without retrying near a boundary.
      const values=[];
      for(let i=0;i<4;i++){
        let value=this.rand(min,max-i);
        for(const used of values)if(value>=used)value++;
        values.push(value);
        values.sort((a,b)=>a-b);
      }
      const ans=values[3],shown=this.shuffle(values);
      return {topic:'kazu',mode:'choices',prompt:'いちばん 大きい かずは？ '+shown.join('・'),answer:String(ans),
        choices:shown.map(String),explanation:'くらべると '+ans+' が いちばん 大きい。'};
    };
    const count=(n,pr)=>({...mc(pr||'まるは いくつ？',n,[n+1,n-1,n+2],'1つずつ かぞえると '+n+'こ。'),isCount:true,count:n});
    // Name a side before counting from it. Nothing in the row has a face or a
    // front, so "right of" can only mean the reader's right.
    const leftRight=()=>{
      const things=this.shuffle(Object.keys(this.leftRightNames())).slice(0,5),side=Math.random()<.5?'ひだり':'みぎ';
      const from=Math.random()<.5?this.rand(1,3):-1,q={topic:'kazu',mode:'choices',subtype:'left-right',visual:{things,from,side}};
      const name=i=>this.leftRightNames()[things[i]],target=this.leftRightTarget(q.visual);
      // The same place seen from the other side is the mistake worth offering.
      const others=from<0?[4-target,1,3]:[0,1,2,3,4].filter(i=>i!==from&&i!==target);
      return {...q,prompt:from<0?'いちばん '+side+'に あるのは どれ？':name(from)+'の すぐ '+side+'に あるのは どれ？',
        answer:name(target),choices:this.shuffle([target,...others].map(name)),
        explanation:from<0?'えに むかって いちばん '+side+'は '+name(target)+'。':name(from)+'から '+side+'へ 1つ すすむと '+name(target)+'。'};
    };
    if(g<=1){const buckets=[
    [()=>count(this.rand(1,10)),leftRight,()=>{const pos=this.rand(1,8),n=this.rand(Math.max(4,pos),8),dir=Math.random()<0.5?'ひだり':'みぎ';const pool=[pos-1,pos+1,n-pos+1,pos+2,pos-2,n,1].filter(v=>v>=1&&v<=n&&v!==pos).map(v=>v+'ばんめ');return{topic:'kazu',mode:'choices',isOrder:true,oc:n,op:pos,od:dir,prompt:'オレンジの ますは '+dir+'から なんばんめ？',answer:pos+'ばんめ',choices:this.pick4(pos+'ばんめ',pool),explanation:dir+'から かぞえて '+pos+'ばんめ。'};},()=>{const start=this.rand(0,5),answer=start+2;return{...mc(start+'、'+(start+1)+'、□、'+(start+3)+'　□は？',answer,[answer-1,answer+1,answer+2],'1ずつ ふえる ならび。□は '+answer+'。'),subtype:'number-sequence'};}],
    [()=>{const total=this.rand(3,10),a=this.rand(1,total-1),b=total-a;return mc(total+'は '+a+'と いくつ？',b,[a,total,b+1,Math.max(0,b-1),total+1],a+'と '+b+'で '+total+'。');},()=>{const a=this.rand(1,8),b=this.rand(1,10-a);return count(a+b,a+'こと '+b+'こを あわせると？');},()=>{const a=this.rand(1,8),b=this.rand(1,10-a),total=a+b;return{...mc(a+'と '+b+'で いくつ？',total,[Math.abs(a-b),total+1,Math.max(0,total-1)],a+'と '+b+'を あわせて '+total+'。'),subtype:'number-compose'};}],
    [()=>{const n=this.rand(11,20);return mc(n+' の 1つ まえは？',n-1,[n+1,n-2,n+10],n+' の 1つ まえは '+(n-1)+'。');},()=>cmp(1,limit),()=>{const step=Math.random()<.5?1:2,start=this.rand(10,20-3*step),answer=start+step*2;return{...mc(start+'、'+(start+step)+'、□、'+(start+step*3)+'　□は？',answer,[answer-step,answer+step,answer+1,answer-1,answer+2*step],step+'ずつ ふえる ならび。□は '+answer+'。'),subtype:'number-sequence'};}],
    [()=>{const t=this.rand(1,9),o=this.rand(0,9),n=t*10+o;return mc('10が '+t+'こ と 1が '+o+'こで？',n,[n+10,n-1,t+o],'10が '+t+'こで '+(t*10)+'。あわせて '+n+'。');},()=>{const n=this.rand(21,119);return mc(n+' の つぎの 数は？',n+1,[n-1,n+10,n+100],n+' の つぎは '+(n+1)+'。');}],
    [()=>{const n=this.rand(2,12)*10;return mc('10を '+(n/10)+'こ あつめた 数は？',n,[n/10,n+1,n-10],'10が '+(n/10)+'こで '+n+'。');},()=>cmp(21,limit)]
  ];return this.pickStage(stage,buckets,0);}if(g===2){const kj=n=>{const k='一二三四五六七八九',part=(d,u)=>d?(d>1?k[d-1]:'')+u:'',th=Math.floor(n/1000),h=Math.floor(n%1000/100),t=Math.floor(n%100/10),o=n%10;return part(th,'千')+part(h,'百')+part(t,'十')+(o?k[o-1]:'');};
    // 0の くらいを ふくむ 四けたの 数（3052、7008）。
    const fourDigit=()=>{const z=()=>Math.random()<.35?0:this.rand(1,9);return this.rand(1,9)*1000+z()*100+z()*10+z();};const buckets=[
    [()=>{const h=this.rand(1,9),t=this.rand(0,9),o=this.rand(0,9),n=h*100+t*10+o;return mc('100が '+h+'こ、10が '+t+'こ、1が '+o+'こで？',n,[n+100,n+10,h+t+o],'くらいを あわせると '+n+'。');},
    // No.26: 漢字の 数を 数字に おきかえる。
    ()=>{const h=this.rand(1,9),t=this.rand(0,9),o=this.rand(0,9),n=h*100+t*10+o,w=kj(n),q=mc('「'+w+'」を すうじで かくと？',n,[n+100,Math.max(1,n-100),h*10+t],'百・十・一の くらいを あわせると '+n+'。');q.subtype='kanji-num';q.readingTarget=w;return q;}],
    [()=>{const n=this.rand(101,998);return mc(n+' の つぎの 数は？',n+1,[n-1,n+10,n+100],n+' の つぎは '+(n+1)+'。');},()=>cmp(100,limit),
    // No.27: 数直線に そった ならび（10・100 きざみ）。
    ()=>{const step=Math.random()<.5?10:100,start=Math.random()<.5?this.rand(2,6)*step:this.rand(11,60)*10,miss=start+step*2,q=mc('数直線の ならび '+start+'、'+(start+step)+'、□、'+(start+step*3)+'　□は？',miss,[miss+step,miss-step,miss+1],step+'ずつ ふえる ならび。□は '+miss+'。');q.subtype='number-line';q.visual={start,step};return q;}],
    [()=>{const t=this.rand(11,99);return mc('10を '+t+'こ あつめた 数は？',t*10,[t*100,t+10,t*10+10],'10が '+t+'こで '+(t*10)+'。');},
    // No.26: 1000の でき方（100を 10こ、999の つぎ、900+100）。
    ()=>{const q=mc('100を 10こ あつめた 数は？',1000,[100,10000,110],'100が 10こで 1000。');q.subtype='make-1000';return q;},
    ()=>{const q=mc('999 の つぎの 数は？',1000,[998,1099,909],'999 の つぎは 1000。');q.subtype='make-1000';return q;},
    ()=>{const h=this.rand(1,9)*100,q=mc(h+' と '+(1000-h)+' で？',1000,[1000-h-100,1000-h+100,h],'1000 に あと '+(1000-h)+'。あわせて 1000。');q.subtype='make-1000';return q;}],
    [()=>{const th=this.rand(1,9),h=this.rand(0,9),n=th*1000+h*100;return mc('1000が '+th+'こ と 100が '+h+'こで？',n,[n+1000,n+100,th*100+h],'あわせて '+n+'。');},
    // 1000より 大きい 数: 千・百・十・一の くらいを あわせる（0の くらいは 0を かく）。
    ()=>{const n=fourDigit(),d=String(n).split('').map(Number),q=mc('1000が '+d[0]+'こ、100が '+d[1]+'こ、10が '+d[2]+'こ、1が '+d[3]+'こで？',n,[n+1000,n+100,n+10,Number(String(n).replace(/0/g,''))],'千・百・十・一の くらいに '+d.join('・')+' を ならべて '+n+'。0の くらいには 0を かく。');q.subtype='place-4digit';return q;},
    // くらいの 数字を よむ（4618の 百の くらいは 6）。
    ()=>{const n=fourDigit(),d=String(n).split('').map(Number),names=['千','百','十','一'],i=this.rand(0,3),q=mc(n+' の '+names[i]+'の くらいの 数字は？',d[i],d.filter(v=>v!==d[i]).concat([1,9,2,8].map(k=>(d[i]+k)%10)),n+' は 千の くらいが '+d[0]+'、百の くらいが '+d[1]+'、十の くらいが '+d[2]+'、一の くらいが '+d[3]+'。');q.subtype='digit-place';return q;},
    // 漢字で かいた 四けたの 数（三千五十二 → 3052）。
    ()=>{const n=fourDigit(),w=kj(n),q=mc('「'+w+'」を すうじで かくと？',n,[n+1000,n+10,Number(String(n).replace(/0/g,'')),n*10>9999?n-1000:n*10],'千・百・十・一の くらいを あわせると '+n+'。ない くらいには 0を かく。');q.subtype='kanji-num-4';q.readingTarget=w;return q;},
    // 100を いくつ あつめた 数（100を 23こ → 2300、3600は 100を 36こ）。
    ()=>{const k=this.rand(11,99),q=Math.random()<.5?mc('100を '+k+'こ あつめた 数は？',k*100,[k*10,k*1000,k*100+100],'100が 10こで 1000。100が '+k+'こで '+(k*100)+'。'):mc((k*100)+' は 100を 何こ あつめた 数？',k,[k*10,Math.floor(k/10),k+1],'100が 10こで 1000。'+(k*100)+' は 100が '+k+'こ。');q.subtype='hundreds-count';return q;}],
    [()=>{const n=this.rand(1001,9998);return mc(n+' の つぎの 数は？',n+1,[n-1,n+10,n+100],n+' の つぎは '+(n+1)+'。');},
    // 10000の でき方（1000を 10こ、10000より 1 小さい 数、あと いくつで 10000、100を 何こ）。
    ()=>{const forms=[()=>mc('1000を 10こ あつめた 数は？',10000,[1000,100000,1010],'1000が 10こで 10000。'),()=>mc('10000より 1 小さい 数は？',9999,[9000,10001,999],'10000の 1つ まえの 数は 9999。'),()=>{const h=[this.rand(1,9)*1000,9000+this.rand(1,9)*100,9900+this.rand(1,9)*10][this.rand(0,2)],ans=10000-h,unit=ans>=1000?1000:ans>=100?100:10;return mc(h+' と あと いくつで 10000？',ans,[ans+unit,ans+2*unit,ans>unit?ans-unit:ans*10],h+' に '+ans+' を たすと 10000。');},()=>mc('10000は 100を 何こ あつめた 数？',100,[10,1000,1100],'100が 10こで 1000、1000が 10こで 10000。だから 100が 100こ。')],q=forms[this.rand(0,forms.length-1)]();q.subtype='make-10000';return q;},
    // 数直線（100・1000 きざみの 四けたの 数）。
    ()=>{const step=Math.random()<.5?100:1000,start=step===100?this.rand(10,95)*100:this.rand(1,6)*1000,miss=start+step*2,q=mc('数直線の ならび '+start+'、'+(start+step)+'、□、'+(start+step*3)+'　□は？',miss,[miss+step,miss-step,miss+10],step+'ずつ ふえる ならび。□は '+miss+'。');q.subtype='number-line-big';q.visual={start,step};return q;},
    // 四けたの 数の 大小（千の くらいが 同じ 数を くらべる）。
    ()=>{const t=this.rand(1,9),q=cmp(t*1000,t*1000+999);
      return {...q,subtype:'compare-4digit',explanation:'千の くらいは みんな '+t+'。百の くらいから じゅんに くらべると '+q.answer+' が いちばん 大きい。'};}]
  ];return this.pickStage(stage,buckets,0);}const buckets=[
    [()=>{const m=this.rand(1,9),s=this.rand(0,9),n=m*10000+s*1000;return mc('一万を '+m+'こ、千を '+s+'こで？',n,[n+10000,n+1000,m*1000+s*100],'あわせて '+n+'。');}],
    [()=>{const n=this.rand(10001,99999);return mc(n+' の 1つ まえは？',n-1,[n+1,n-10,n-100],n+' の 1つ まえは '+(n-1)+'。');}],
    [()=>{const n=this.rand(2,9)*10;return mc(n+' を 10ばいすると？',n*10,[n,n*100,n+10],n+'×10='+(n*10)+'。');},()=>{const n=this.rand(2,9);return mc(n+' を 100ばいすると？',n*100,[n*10,n*1000,n+100],n+'×100='+(n*100)+'。');},()=>{const n=this.rand(2,9);return mc(n+' を 1000ばいすると？',n*1000,[n*100,n*10000,n+1000],n+'×1000='+(n*1000)+'。');},()=>{const n=this.rand(2,9)*100;return mc(n+' を 10で わると？',n/10,[n,n/100,n*10],n+'÷10='+(n/10)+'。10分の1に なる。');}],
    [()=>cmp(10000,limit)],
    [()=>mc('1000万を 10こ あつめた 数は？',100000000,[10000000,1000000,1000000000],'1000万が 10こで 1億。'),
     ()=>{const n=this.rand(2,9);return mc('1000万を '+n+'こ あつめた 数は？',n*10000000,
       [n*1000000,(n-1)*10000000,(n+1)*10000000],'1000万が '+n+'こで '+(n*1000)+'万。すうじで かくと '+(n*10000000)+'。');},
     ()=>{const n=this.rand(1,9);return mc((n*1000)+'万に あと 1000万を いくつ たすと 1億？',10-n,
       [11-n,9-n,12-n],'1億は 1000万が 10こ。いま '+n+'こ あるので、10−'+n+'＝'+(10-n)+'。');}]
  ];return this.pickStage(stage,buckets,0);}
""";
    }
}
