namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildGenAddScript()
    {
        return """
explainMentalCalculation(a,b,op){
    const add=op==='+',result=add?a+b:a-b;
    if(a%10===0&&b%10===0){
      const unit=a%1000===0&&b%1000===0?1000:a%100===0&&b%100===0?100:10;
      return unit+'の まとまりで かんがえよう。'+(a/unit)+' '+op+' '+(b/unit)+' = '+(result/unit)+'。'+unit+'が '+(result/unit)+'こで '+result+'。';
    }
    if(a<=10&&(result<=10||a===10)){
      const steps=Array.from({length:b},(_,i)=>add?a+i+1:a-i-1);
      return a+'から '+b+'つ '+(add?'すすもう。':'もどろう。')+steps.join('、')+'。こたえは '+result+'。';
    }
    const ones=a%10;
    if(add&&ones===0)return '10が '+(a/10)+'こと 1が '+b+'こ。'+a+' + '+b+' = '+result+'。';
    if(!add&&b===10)return '10の まとまりが 1こ へるよ。'+a+' - 10 = '+result+'。';
    if(b>10||(add?ones+b>10:ones>0&&ones<b)){
      const first=b>10?10:add?10-ones:ones,rest=b-first,middle=add?a+first:a-first;
      return b+'を '+first+'と '+rest+'に わけよう。'+a+' '+op+' '+first+' = '+middle+'。'+middle+' '+op+' '+rest+' = '+result+'。';
    }
    const part=!add&&ones===0?10:ones,base=a-part,left=add?part+b:part-b;
    return a+'は '+base+'と '+part+'。'+part+' '+op+' '+b+' = '+left+'。'+base+' + '+left+' = '+result+'。';
  }
  genAdd(p){const g=this.effectiveGrade(p),stage=this.topicStage(p,'add'),make=(a,b,extra)=>{const ans=a+b;return{topic:'add',mode:'num',n1:a,n2:b,prompt:extra?extra.prompt:a+' + '+b,answer:''+(extra?extra.answer:ans),explanation:extra?.explanation||this.explainMentalCalculation(a,b,'+')};},makeHissan=(presetA,presetB)=>{let a=presetA,b=presetB;if(!Number.isInteger(a)||!Number.isInteger(b)){do{a=this.rand(11,79);b=this.rand(11,Math.min(88,99-a));}while((a%10+b%10)<10);}const q=this.hissanAdd(a,b);q.topic='add';q.difficulty=5;return q;};
  const threeTerm=(x,y,z)=>make(x+y,z,{prompt:x+' + '+y+' + '+z,answer:x+y+z,explanation:'まえから じゅんに。'+x+'+'+y+'='+(x+y)+'、'+(x+y)+'+'+z+'='+(x+y+z)+'。'});
  const missingSecond=(a,b)=>{const total=a+b;return{topic:'add',mode:'num',subtype:'missing-add',prompt:a+' + □ = '+total,answer:''+b,explanation:total+' から '+a+' を ひくと '+b+'。'};};
  const withinTen=[()=>{let a=this.rand(1,9),b=this.rand(1,9);if(a+b>10)b=Math.max(1,10-a);return make(a,b);},()=>make(3,7,{prompt:'3 + 7',answer:10}),()=>make(7,3,{prompt:'7 + 3',answer:10})];
  const withinTwenty=[()=>{let a=this.rand(2,9),b=this.rand(1,9);if(a+b>18)b=Math.max(1,18-a);return make(a,b);},()=>{const a=this.rand(1,9),b=this.rand(1,Math.max(1,10-a)),total=a+b;return{topic:'add',mode:'num',subtype:'missing-add',prompt:'□ + '+b+' = '+total,answer:''+a,explanation:total+' から '+b+' を ひくと '+a+'。'};}];
  const withoutCarry=missing=>[()=>{let a=this.rand(10,89);if(a%10===9)a-=1;const b=this.rand(1,9-a%10);return make(a,b);},()=>{const a=this.rand(1,8)*10,b=this.rand(1,9-a/10)*10;return make(a,b);},missing,()=>make(10,2,{prompt:'10 + 2',answer:12}),()=>make(10,5,{prompt:'10 + 5',answer:15})];
  // 1年: 十の位へ くり上がる 二桁＋一桁（27 + 9）は 2年の 内容。3つの 数も、とちゅうで それが 要る 式（9 + 8 + 7）は 出さない。
  const carryWithinTwenty=make=>{const a=this.rand(2,9);return make(a,this.rand(11-a,9));};
  const gradeOneBuckets=[
    withinTen,
    withinTwenty,
    withoutCarry(()=>{let a=this.rand(10,50);if(a%10===9)a-=1;return missingSecond(a,this.rand(1,9-a%10));}),
    [()=>carryWithinTwenty(make),
    // 3 + 2 + 4 のように 10まで、または 7 + 3 + 5 のように ちょうど 10を 通る 3つの 数。
    ()=>{const x=this.rand(1,9);return threeTerm(x,10-x,this.rand(1,9));},
    ()=>{const x=this.rand(1,7),y=this.rand(1,9-x);return threeTerm(x,y,this.rand(1,10-x-y));}],
    // くり上がりは 1回だけ。あと（3 + 4 + 8）か、さき（8 + 5 + 4）の どちらかに ある。
    [()=>{const s=this.rand(2,9),x=this.rand(1,s-1);return threeTerm(x,s-x,this.rand(11-s,9));},
    ()=>carryWithinTwenty((x,y)=>threeTerm(x,y,this.rand(1,9-(x+y)%10))),
    ()=>Math.random()<.92?carryWithinTwenty(missingSecond):(a=>make(a,0,{prompt:a+' + 0',answer:a,explanation:'0を たしても 数は '+a+'の まま。'}))(this.rand(0,20))]
  ];
  const upperGradeBuckets=[
    withinTen,
    withinTwenty,
    withoutCarry(()=>missingSecond(this.rand(10,50),this.rand(1,9))),
    [()=>{let a=this.rand(18,89);if(a%10===0)a+=1;const b=this.rand(Math.max(2,10-a%10),9);return make(a,b);},()=>threeTerm(this.rand(1,9),this.rand(1,9),this.rand(1,9)),
    // No.5: つぎの 何十に なる 二桁＋一桁（16 + 4 = 20）。
    ()=>{const a=this.rand(2,8)*10+this.rand(1,9),b=10-a%10,q=make(a,b);q.subtype='round-ten';return q;},
    // No.28-29: こたえが 100を こえる 何十＋何十（70 + 60 = 130）。
    ()=>{const a=this.rand(2,9)*10,b=this.rand(11-a/10,9)*10,q=make(a,b);q.subtype='tens-add-100';return q;}],
    [()=>makeHissan(),()=>makeHissan(58,29),()=>makeHissan(68,22),()=>makeHissan(35,25),()=>makeHissan(19,43),
    // No.28-29: 何百＋何百（500 + 200、200 + 800 = 1000 まで）。
    ()=>{const a=this.rand(1,9)*100,b=this.rand(1,10-a/100)*100,q=make(a,b);q.subtype='hundreds-add';return q;},
    // No.44: （ ）を さきに けいさんする。16 + (8 + 2) のように 何十に まとまる 組に する。
    ()=>{const a=this.rand(11,88),b=Math.random()<.5?this.rand(1,9):this.rand(1,8)*10+this.rand(1,9),c=10-b%10,ans=a+b+c;return{topic:'add',mode:'num',subtype:'paren-add',n1:a,n2:b+c,prompt:a+' + ('+b+' + '+c+')',answer:''+ans,explanation:'（ ）の なかを さきに たそう。（'+b+' + '+c+'） = '+(b+c)+'。10の まとまりが できたね。つぎに '+a+' + '+(b+c)+' = '+ans+'。'};},
    // 1000より 大きい 数の 計算: 1000を こえる 何百＋何百（700 + 500）と 何千＋何千（3000 + 4000）。
    ()=>{const big=Math.random()<.5,a=big?this.rand(1,8)*1000:this.rand(2,9)*100,b=big?this.rand(1,9-a/1000)*1000:this.rand(11-a/100,9)*100,q=make(a,b);q.subtype='thousands-add';return q;},
    // 何百何十＋何十（340 + 50、480 + 70 = 550）。
    ()=>{const a=this.rand(1,8)*100+this.rand(1,9)*10,b=this.rand(1,9)*10,q=make(a,b);q.subtype='hundreds-tens-add';return q;}]
  ];
  return this.pickStage(stage,g<=1?gradeOneBuckets:upperGradeBuckets,0);}
""";
    }

    private static string BuildGenSubScript()
    {
        return """
genSub(p){const g=this.effectiveGrade(p),stage=this.topicStage(p,'sub'),make=(a,b,extra)=>{const ans=a-b;return{topic:'sub',mode:'num',a:a,b:b,prompt:extra?extra.prompt:a+' - '+b,answer:''+(extra?extra.answer:ans),explanation:extra?.explanation||this.explainMentalCalculation(a,b,'-')};},mixed=()=>({topic:'sub',mode:'num',prompt:'16 - 6 + 7',answer:'17',explanation:'まえから じゅんに。16−6=10、10+7=17。'}),makeHissan=()=>{let a,b;do{a=this.rand(22,99);b=this.rand(11,Math.min(88,a-1));}while(a%10>=b%10||Math.floor(a/10)<=Math.floor(b/10));const q=this.hissanSub(a,b);q.topic='sub';q.difficulty=5;return q;};
  const basic=()=>{const a=this.rand(2,10),b=this.rand(1,a-1);return make(a,b);};
  const zeroReview=()=>{const a=this.rand(1,10);return make(a,0,{prompt:a+' - 0',answer:a,explanation:'0を ひいても 数は '+a+'の まま。'});};
  const noBorrowWithinTwenty=()=>{const a=this.rand(11,18),b=this.rand(1,a%10);return make(a,b);};
  const borrowWithinTwenty=()=>{const a=this.rand(11,18),b=this.rand(a%10+1,9);return make(a,b);};
  const missingBorrow=()=>{const a=this.rand(11,18),b=this.rand(a%10+1,9),answer=a-b;return{topic:'sub',mode:'num',subtype:'missing-sub',prompt:a+' - □ = '+answer,answer:''+b,explanation:'はじめの '+a+'から のこりの '+answer+'を ひこう。'+a+' - '+answer+' = '+b+'。'};};
  const threeTerm=()=>{const x=this.rand(11,18),y=this.rand(x%10+1,9),z=this.rand(1,Math.min(9,x-y-1)),s=x-y-z;return make(x,y+z,{prompt:x+' - '+y+' - '+z,answer:s,explanation:'まえから じゅんに。'+x+'−'+y+'='+(x-y)+'、'+(x-y)+'−'+z+'='+s+'。'});};
  const gradeOneBuckets=[
    [()=>Math.random()<.08?zeroReview():basic()],
    [noBorrowWithinTwenty],
    [borrowWithinTwenty],
    [borrowWithinTwenty,missingBorrow,()=>({topic:'sub',mode:'num',prompt:'9 - 3 - 2',answer:'4',explanation:'まえから じゅんに。9−3=6、6−2=4。'})],
    [threeTerm,missingBorrow,mixed]
  ];
  const upperGradeBuckets=[
    [basic],
    [()=>{const a=this.rand(11,18),b=this.rand(1,Math.max(1,a%10));return make(a,b);},()=>{const a=this.rand(5,18),b=this.rand(1,a-1),answer=a-b;return{topic:'sub',mode:'num',subtype:'missing-sub',prompt:a+' - □ = '+answer,answer:''+b,explanation:'はじめの '+a+'から のこりの '+answer+'を ひこう。'+a+' - '+answer+' = '+b+'。'};}],
    [()=>{let a=this.rand(21,89);if(a%10===0)a++;const b=this.rand(1,a%10);return make(a,b);},()=>{const a=this.rand(2,9)*10,b=this.rand(1,a/10-1)*10;return make(a,b);},()=>{const a=this.rand(2,9)*10,b=this.rand(1,9),q=make(a,b);q.subtype='tens-sub-one';return q;},()=>{const b=this.rand(2,9),answer=this.rand(10,40),a=answer+b;return{topic:'sub',mode:'num',subtype:'missing-sub',prompt:'□ - '+b+' = '+answer,answer:''+a,explanation:answer+' に '+b+' を たすと '+a+'。'};}],
    [()=>{const a=this.rand(30,99),b=this.rand(a%10+1,Math.min(19,a-1));return make(a,b);},()=>{const a=this.rand(11,19)*10,b=this.rand(1,9)*10,q=make(a,b);q.subtype='tens-sub-100';return q;},()=>{const x=this.rand(12,28),y=this.rand(1,8),z=this.rand(1,Math.max(1,x-y-1)),s=x-y-z;return make(x,y+z,{prompt:x+' - '+y+' - '+z,answer:s,explanation:'まえから じゅんに。'+x+'−'+y+'='+(x-y)+'、'+(x-y)+'−'+z+'='+s+'。'});},()=>({topic:'sub',mode:'num',prompt:'9 - 3 - 2',answer:'4',explanation:'まえから じゅんに。9−3=6、6−2=4。'})],
    [makeHissan,()=>{const a=this.rand(2,10)*100,b=this.rand(1,a/100-1)*100,q=make(a,b);q.subtype='hundreds-sub';return q;},
    // 1000より 大きい 数の 計算: 何千何百−何百（1300 - 500）と 何千−何千（8000 - 3000）。
    ()=>{const big=Math.random()<.5,a=big?this.rand(2,9)*1000:this.rand(11,18)*100,b=big?this.rand(1,a/1000-1)*1000:this.rand(Math.max(1,a/100-10),9)*100,q=make(a,b);q.subtype='thousands-sub';return q;},
    // 何百何十−何十（530 - 40 = 490）。
    ()=>{const a=this.rand(1,9)*100+this.rand(1,9)*10,b=this.rand(1,9)*10,q=make(a,b);q.subtype='hundreds-tens-sub';return q;}]
  ];
  return this.pickStage(stage,g<=1?gradeOneBuckets:upperGradeBuckets,0);}
""";
    }

    private static string BuildGenHissanScript()
    {
        return """
genHissan(p){const g=this.effectiveGrade(p),stage=this.topicStage(p,'hissan'),tag=(q,d)=>{q.difficulty=d;q.writtenArithmetic=true;return q;},add=(a,b,d)=>tag({topic:'hissan',mode:'num',op:'＋',a:a,b:b,prompt:a+' + '+b,answer:''+(a+b),explanation:'くらいを そろえて、右の くらいから じゅんに たす。'+a+' + '+b+' = '+(a+b)+'。'},d),sub=(a,b,d)=>tag({topic:'hissan',mode:'num',op:'−',a:a,b:b,prompt:a+' - '+b,answer:''+(a-b),explanation:'くらいを そろえて、右の くらいから じゅんに ひく。'+a+' - '+b+' = '+(a-b)+'。'},d),mul=(a,b,d)=>tag({topic:'hissan',mode:'num',op:'mul',a:a,b:b,prompt:a+' × '+b,answer:''+(a*b),explanation:'くらいを そろえて、右の くらいから じゅんに かける。'+a+' × '+b+' = '+(a*b)+'。'},d),choose=items=>items[this.rand(0,items.length-1)](),find=(factory,test,fallback)=>{for(let i=0;i<40;i++){const pair=factory();if(test(pair[0],pair[1]))return pair;}return fallback;},carry=(a,b)=>{let count=0,incoming=0;while(a||b||incoming){const total=a%10+b%10+incoming;if(total>=10)count++;incoming=total>=10?1:0;a=Math.floor(a/10);b=Math.floor(b/10);}return count;},borrow=(a,b)=>{let count=0,loan=0;while(a||b){let digit=a%10-loan;const take=b%10;loan=0;if(digit<take){count++;loan=1;}a=Math.floor(a/10);b=Math.floor(b/10);}return count;};
  const gradeTwo=[
    [()=>{const pair=find(()=>[this.rand(21,87),this.rand(11,Math.min(87,99))],(a,b)=>a+b<=99&&carry(a,b)===0,[42,35]);return add(pair[0],pair[1],1);},()=>{const pair=find(()=>{const a=this.rand(32,98);return[a,this.rand(11,a-1)];},(a,b)=>borrow(a,b)===0,[86,43]);return sub(pair[0],pair[1],1);}],
    [()=>{const pair=find(()=>[this.rand(24,79),this.rand(16,79)],(a,b)=>a+b<=99&&carry(a,b)>=1,[48,27]);return add(pair[0],pair[1],2);},
    // No.14: たし算の たしかめ — たす 数を いれかえて おなじ こたえに なるか 見る。
    ()=>{const pair=find(()=>[this.rand(24,79),this.rand(16,79)],(a,b)=>a+b<=99,[48,27]),a=pair[0],b=pair[1],s=a+b;return{topic:'hissan',mode:'num',subtype:'check',op:'＋',a:a,b:b,difficulty:2,prompt:a+' + '+b+' = '+s+' の たしかめ　'+b+' + '+a+' は？',answer:''+s,explanation:'たす 数を いれかえても こたえは おなじ。'+b+' + '+a+' = '+s+'。'};}],
    [()=>{const pair=find(()=>{const a=this.rand(31,98);return[a,this.rand(12,a-1)];},(a,b)=>borrow(a,b)>=1,[72,48]);return sub(pair[0],pair[1],3);},
    // No.20: ひき算の たしかめ — こたえと ひく 数を たすと もとの 数に もどる。
    ()=>{const pair=find(()=>{const a=this.rand(31,98);return[a,this.rand(12,a-1)];},(a,b)=>a-b>0,[72,48]),a=pair[0],b=pair[1],r=a-b;return{topic:'hissan',mode:'num',subtype:'check',op:'−',a:a,b:b,difficulty:3,prompt:a+' - '+b+' = '+r+' の たしかめ　'+r+' + '+b+' は？',answer:''+a,explanation:'ひきざんは たしざんで たしかめる。'+r+' + '+b+' = '+a+'。'};}],
    [()=>{const pair=find(()=>[this.rand(123,799),this.rand(111,799)],(a,b)=>a+b<=999&&carry(a,b)>=1,[368,457]);return add(pair[0],pair[1],4);},()=>{const pair=find(()=>{const a=this.rand(301,999);return[a,this.rand(111,a-1)];},(a,b)=>borrow(a,b)>=1,[704,286]);return sub(pair[0],pair[1],4);},
    // No.34-35: こたえが 三桁に なる 二桁＋二桁（46 + 92 = 138）。
    ()=>{const pair=find(()=>[this.rand(41,99),this.rand(41,99)],(a,b)=>a+b>=100,[96,92]);return add(pair[0],pair[1],4);},
    // No.40: 三桁＋一・二桁（528 + 28、503 + 7）。
    ()=>{const a=this.rand(101,979),b=this.rand(1,Math.min(89,999-a));return add(a,b,4);},
    // 3つの 数の たし算の 筆算（23 + 45 + 18）。一の位の くり上がりが 2に なる ことも ある。
    ()=>{const a=this.rand(11,59),b=this.rand(11,49),c=this.rand(11,39),s=a+b+c;return tag({topic:'hissan',mode:'num',subtype:'three-add',op:'＋',a:a,b:b,c:c,prompt:a+' + '+b+' + '+c,answer:''+s,explanation:'くらいを そろえて、右の くらいから 3つの 数を じゅんに たす。'+a+' + '+b+' + '+c+' = '+s+'。'},4);}],
    [()=>{const pair=find(()=>[this.rand(248,799),this.rand(178,699)],(a,b)=>a+b<=999&&carry(a,b)>=2,[468,357]);return add(pair[0],pair[1],5);},()=>{const pair=find(()=>{const a=this.rand(401,999);return[a,this.rand(112,a-1)];},(a,b)=>borrow(a,b)>=2,[802,467]);return sub(pair[0],pair[1],5);},()=>sub(700,286,5),
    // No.37-39: 三桁−一・二桁（105 - 16、148 - 83）。百のくらいからの くりさがりを ふくむ。
    ()=>{const pair=find(()=>{const a=this.rand(101,989);return[a,this.rand(1,Math.min(99,a-1))];},(a,b)=>borrow(a,b)>=1,[103,96]);return sub(pair[0],pair[1],5);},
    // No.38: きりの よい 百から ひく（100 - 8、300 - 92）。
    ()=>sub(this.rand(1,9)*100,this.rand(1,99),5)]
  ];
  const gradeThree=[
    [()=>{const pair=find(()=>[this.rand(123,899),this.rand(111,699)],(a,b)=>a+b<=999&&carry(a,b)>=1,[368,457]);return add(pair[0],pair[1],1);},()=>{const a=this.rand(321,999),b=this.rand(111,a-1);return sub(a,b,1);}],
    [()=>mul(this.rand(21,89),this.rand(2,9),2)],
    [()=>mul(this.rand(123,899),this.rand(2,9),3)],
    [()=>mul(this.rand(12,89),this.rand(11,89),4)],
    [()=>mul(this.rand(101,909),this.rand(2,9),5),()=>mul(this.rand(21,89),this.rand(11,49),5),()=>{const pair=find(()=>[this.rand(1234,7899),this.rand(111,1999)],(a,b)=>a+b<=9999&&carry(a,b)>=2,[4687,2358]);return add(pair[0],pair[1],5);},()=>{const a=this.rand(2000,9999),b=this.rand(111,a-1);return sub(a,b,5);},()=>mul(this.rand(20,90),this.rand(10,40),5)]
  ];return choose((g>=3?gradeThree:gradeTwo)[Math.max(0,Math.min(4,stage-1))]);}
""";
    }

    private static string BuildPickMulScript()
    {
        return """
explainMultiplicationFact(a,b){
    if(b===1)return a+'が 1つ。'+a+' × 1 = '+a+'。';
    if(b<=5)return a+'を '+b+'かい たそう。'+Array(b).fill(a).join(' + ')+' = '+(a*b)+'。';
    const previous=a*(b-1);
    return a+' × '+(b-1)+' = '+previous+'。もう 1つぶんの '+a+'を たそう。'+previous+' + '+a+' = '+(a*b)+'。';
  }
  pickMul(p){const stage=this.topicStage(p,'mul'),stat=this.topicStat(p,'mul'),facts=stat.multiplicationFacts||{},keys=this.multiplicationStageFactKeys(stage),score=key=>{const f=facts[key];if(!f)return 0;const strength=Math.max(0,Math.min(2,Number(f.strength)||0)),attempts=Math.max(0,Number(f.attempts)||0),errors=Math.max(0,Number(f.errors)||0),age=(Number(f.lastAttemptAt)||0)/1e13;return strength*1000000+(attempts===0?0:errors>0?-100000:1000)+age;},asked=key=>({topic:'mul',multiplicationFactKey:key,memoryAssessment:true}),ranked=this.memoryRows(stat,keys.slice().sort((a,b)=>score(a)-score(b)),asked,{every:this.multiplicationStageFactKeys(5),met:key=>Number(facts[key]?.strength)>0}),limit=Math.min(6,ranked.length),total=limit*(limit+1)/2,pick=()=>{let ticket=this.rand(1,total);for(let i=0;i<limit;i++){ticket-=limit-i;if(ticket<=0)return ranked[i];}return ranked[0];},recall=key=>{const parts=key.split('x'),a=Number(parts[0]),b=Number(parts[1]),ans=a*b;return{topic:'mul',mode:'num',op:'mul',a:a,b:b,prompt:a+' × '+b,answer:''+ans,multiplicationFactKey:key,memoryAssessment:true,explanation:this.explainMultiplicationFact(a,b)};},progress=this.multiplicationFactProgress(stat,stage);
    const focus=this.practiceCandidates(p,keys,asked);
    if(focus.length)return recall(focus[0]);
    if(stage<5||progress.secure<progress.total||Math.random()<.75)return recall(pick());
    const extras=[
()=>{const a=this.rand(2,9),b=this.rand(2,9),ans=a*b,swap=b+' × '+a;return{topic:'mul',mode:'choices',prompt:a+' × '+b+' と こたえが おなじ しきは？',answer:swap,choices:this.pick4(swap,[a+' × '+(b+1),a+' × '+(b-1),(a+1)+' × '+b]),explanation:'かける 数と かけられる 数を いれかえても、こたえは '+ans+'。'};},
()=>{const each=this.rand(2,9),groups=this.rand(2,9),ans=each*groups;return{topic:'mul',mode:'num',op:'mul',a:each,b:groups,prompt:'1さらに りんごが '+each+'こずつ、'+groups+'さら。ぜんぶで？',answer:''+ans,explanation:'同じ数ずつが いくつ分かは かけ算。'+each+' × '+groups+' = '+ans+'。'};},
// 九九の きまり: かける 数が 1 ふえると、こたえは かけられる 数だけ ふえる（7 × 6 = 7 × 5 + 7）。
()=>{const a=this.rand(2,9),b=this.rand(2,8),blank=Math.random()<.5;return{topic:'mul',mode:'num',subtype:'kuku-rule-step',prompt:blank?a+' × '+(b+1)+' = '+a+' × '+b+' + □　□に はいる 数は？':a+' × '+(b+1)+' の こたえは、'+a+' × '+b+' の こたえより いくつ 大きい？',answer:''+a,explanation:'かける 数が 1 ふえると、こたえは かけられる 数の '+a+' だけ ふえる。'+(a*b)+' + '+a+' = '+(a*(b+1))+'。'};},
// こたえが 同じに なる 九九を 見つける（こたえが 24 → 3 × 8、4 × 6、6 × 4、8 × 3）。
()=>{const targets=[12,16,18,24,36],target=targets[this.rand(0,targets.length-1)],pairs=[],pool=[];for(let a=1;a<=9;a++)if(target%a===0&&target/a<=9)pairs.push(a+' × '+(target/a));for(let a=2;a<=9;a++)for(let b=2;b<=9;b++)if(a*b!==target&&Math.abs(a*b-target)<=4)pool.push(a+' × '+b);const answer=pairs[this.rand(0,pairs.length-1)];return{topic:'mul',mode:'choices',subtype:'kuku-same-product',prompt:'こたえが '+target+' に なる 九九は どれ？',answer:answer,choices:this.pick4(answer,this.shuffle(pool)),explanation:'こたえが '+target+' に なる 九九は '+pairs.join('、')+'。'};},
// かける 数と かけられる 数を いれかえる（4 × 6 = 6 × □）。
()=>{const a=this.rand(2,9);let b=this.rand(2,9);while(b===a)b=this.rand(2,9);return{topic:'mul',mode:'num',subtype:'kuku-swap-blank',prompt:a+' × '+b+' = '+b+' × □　□に はいる 数は？',answer:''+a,explanation:'かける 数と かけられる 数を いれかえても、こたえは おなじ。'+a+' × '+b+' = '+b+' × '+a+' = '+(a*b)+'。'};}
];return extras[Math.min(extras.length-1,Math.floor(Math.random()*extras.length))]();}
""";
    }

}
