namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildStoryQuestionScript()
    {
        return """
  storyEquationChoices(a,b,op){
    // Use only addition and subtraction for early stories. Every expression has
    // a different value and can be solved without negative numbers.
    const correct=a+op+b,near=op==='＋'?b-1:b+1;
    const wrong=op==='＋'?[Math.max(a,b)+'−'+Math.min(a,b),a+'＋'+near,a+'＋'+(b+1)]:
      [a+'＋'+b,a+'−'+near,a+'−'+(b-1)];
    return this.pick4(correct,wrong);
  }
  pickStory(p){const g=this.effectiveGrade(p),stage=this.topicStage(p,'story');const items=[['りんご','こ'],['えんぴつ','本'],['シール','まい'],['おはじき','こ'],['どんぐり','こ'],['カード','まい'],['ノート','さつ'],['あめ','こ'],['花','本'],['ボール','こ'],['クッキー','まい'],['色紙','まい']];const it=items[this.rand(0,items.length-1)];
    const story=(prompt,answer,explanation,visual)=>({topic:'story',mode:'num',prompt,answer:String(answer),explanation,visual});
    // A stage can offer more story formats than the session's search budget.
    // Match the skill before drawing numbers, without running any rejected builder.
    const formats=[],matching=[];
    const offer=(tag,generate)=>{
      const build=()=>Object.assign(generate(),tag);
      formats.push(build);
      if(p._practiceFocus&&this.practiceCode({topic:'story',...tag})===p._practiceFocus)matching.push(build);
    };
    if(g===1){
      offer({subtype:'story-join'},()=>{
        const a=this.rand(2,7),b=this.rand(1,10-a);
        return story('おさらに あかい あめが '+a+'こ、しろい あめが '+b+'こ。あわせて なんこ？',a+b,
          'あかと しろを いっしょに かぞえよう。'+a+' + '+b+' = '+(a+b)+'。',{a,b,unit:'こ'});
      });
      if(stage>=2)offer({subtype:'story-shortage'},()=>{
        const a=this.rand(3,9);
        return story('はこに ボールが 10こ はいります。いま '+a+'こ。いっぱいまで あと なんこ？',10-a,
          '10この ばしょから、もう はいった '+a+'この ぶんを ひくよ。10 − '+a+' = '+(10-a)+'。',{a:10,b:a,unit:'こ'});
      });
      if(stage>=3)offer({subtype:'story-shortage'},()=>{
        const a=this.rand(7,15),b=this.rand(2,a-2);
        return story('こどもが '+a+'にん。いすは '+b+'こ。みんなが すわるには、いすが あと なんこ いる？',a-b,
          'ひとりに いすを 1こずつ あわせよう。いすが ないのは '+a+' − '+b+' = '+(a-b)+'にん。',{a,b,unit:'こ'});
      });
      if(stage>=4)offer({subtype:'story-in-line'},()=>{
        const a=this.rand(1,7),b=this.rand(1,7);
        return story('わたしの まえに '+a+'にん、うしろに '+b+'にん います。わたしも いれて ぜんぶで なんにん？',a+b+1,
          'まえと うしろで '+a+' + '+b+' = '+(a+b)+'。わたしの ぶんも たして '+(a+b)+' + 1 = '+(a+b+1)+'。',
          {front:a,back:b,ordinal:false});
      });
      if(stage>=5)offer({subtype:'story-two-changes'},()=>{
        const a=this.rand(8,14),b=this.rand(2,6),c=this.rand(1,6);
        return story('きに とりが '+a+'わ。'+b+'わ とんで いき、'+c+'わ きました。いま なんわ？',a-b+c,
          'とんで いくと '+a+' − '+b+' = '+(a-b)+'。きた ぶんを たして '+(a-b)+' + '+c+' = '+(a-b+c)+'。',{start:a,off:b,on:c,unit:'わ'});
      });
    }
    if(g===2&&stage>=3){
      offer({subtype:'story-shortage'},()=>{
        const people=this.rand(21,38),missing=this.rand(3,9);
        return story('クラスは '+people+'人。カードを 1人に 1まい くばります。'+(people-missing)+'まい あるとき、あと 何まい いる？',missing,
          'いるのは '+people+'まい。ある ぶんを ひいて、'+people+' − '+(people-missing)+' = '+missing+'。',{a:people,b:people-missing,unit:'まい'});
      });
      offer({subtype:'story-change-money'},()=>{
        const a=this.rand(2,7)*10,b=this.rand(1,9-a/10)*10;
        return story('100円で '+a+'円の えんぴつと '+b+'円の けしゴムを かうと、おつりは 何円？',100-a-b,
          'まず 代金を まとめて '+a+' + '+b+' = '+(a+b)+'円。おつりは 100 − '+(a+b)+' = '+(100-a-b)+'円。',{a,b,total:100});
      });
      offer({subtype:'story-inverse-compare'},()=>{
        const a=this.rand(15,35),b=this.rand(3,12);
        return story('赤い 花は '+a+'本です。赤い 花は 白い 花より '+b+'本 多いです。白い 花は 何本？',a-b,
          '白い 花は 赤い 花より '+b+'本 少ないよ。'+a+' − '+b+' = '+(a-b)+'。',{base:a,diff:b,more:false,unit:'本',names:['赤い花','白い花']});
      });
      if(stage>=4)offer({subtype:'story-in-line'},()=>{
        const a=this.rand(8,18),b=this.rand(5,16);
        return story('れつの 前から '+a+'ばんめ、うしろから '+b+'ばんめに います。ぜんぶで 何人 ならんで いる？',a+b-1,
          '前と うしろから たすと '+a+' + '+b+' = '+(a+b)+'。じぶんを 2回 かぞえたので 1人 ひくよ。'+(a+b)+' − 1 = '+(a+b-1)+'。',
          {front:a,back:b,ordinal:true});
      });
      if(stage>=5)offer({subtype:'story-reverse-changes'},()=>{
        const end=this.rand(18,33),off=this.rand(5,12),on=this.rand(2,9);
        return story('バスから '+off+'人 おり、'+on+'人 のって、いま '+end+'人です。はじめは 何人？',end-on+off,
          'さいごから もどそう。のる 前は '+end+' − '+on+' = '+(end-on)+'人。おりる 前は '+(end-on)+' + '+off+' = '+(end-on+off)+'人。',{end,off,on,unit:'人'});
      });
    }
    if(g===3){
      offer({subtype:'story-inverse-compare'},()=>{
        const a=this.rand(11,38)*10,b=this.rand(4,10)*10;
        return story('赤い 本は '+a+'円。赤い 本は 青い 本より '+b+'円 やすいよ。青い 本は 何円？',a+b,
          '青い 本の ほうが '+b+'円 高いよ。'+a+' + '+b+' = '+(a+b)+'円。',{base:a,diff:b,more:true,unit:'円',names:['赤い本','青い本']});
      });
      if(stage>=2&&this.topicComplete(p,'mul'))offer({subtype:'story-product-left'},()=>{
        const a=this.rand(4,9),b=this.rand(3,8),empty=this.rand(1,a-1);
        return story('いすが 1れつに '+a+'こずつ、'+b+'れつ あります。'+empty+'こ あいて います。すわって いるのは 何人？',a*b-empty,
          'いすは '+a+' × '+b+' = '+(a*b)+'こ。あいた ぶんを ひいて '+(a*b)+' − '+empty+' = '+(a*b-empty)+'人。',{a,b,c:empty});
      });
      if(stage>=3)offer({subtype:'story-change-money'},()=>{
        const total=this.rand(30,55)*10,a=this.rand(5,11)*10,b=this.rand(6,14)*10;
        return story(total+'円から '+a+'円の パンと '+b+'円の ぎゅうにゅうを かいます。のこりは 何円？',total-a-b,
          '代金は '+a+' + '+b+' = '+(a+b)+'円。のこりは '+total+' − '+(a+b)+' = '+(total-a-b)+'円。',{a,b,total});
      });
      if(stage>=4&&this.topicComplete(p,'div')){
        offer({subtype:'story-share-after'},()=>{
          const each=this.rand(3,8),people=this.rand(3,8),extra=this.rand(1,7);
          return story('シール '+(each*people+extra)+'まいから '+extra+'まいを のこし、あとは '+people+'人で 同じ 数ずつ 分けます。1人分は 何まい？',each,
            '分けるのは '+(each*people+extra)+' − '+extra+' = '+each*people+'まい。'+each*people+' ÷ '+people+' = '+each+'まい。',{a:each*people+extra,b:extra,c:people});
        });
        offer({subtype:'story-remainder-round-up'},()=>{
          const seats=this.rand(3,7),full=this.rand(2,8),left=this.rand(1,seats-1),people=full*seats+left;
          return story(people+'人が ボートに のります。1そうに '+seats+'人まで のれます。みんなが のるには、すくなくとも 何そう いる？',full+1,
            people+' ÷ '+seats+' = '+full+' あまり '+left+'。のこった '+left+'人にも 1そう いるので、'+full+' + 1 = '+(full+1)+'。',{a:people,b:seats});
        });
      }
    }
    const withinTen=g===1&&stage<3,entry=g===2&&stage<=2;
    if(!withinTen&&!entry){
      offer({skill:'total'},()=>({topic:'story',visual:{a:7,b:9,people:true},mode:'num',prompt:'大人が 7人、子供が 9人 います。あわせて 何人 いますか？',answer:'16',explanation:'大人 7人と 子供 9人を あわせるので、7+9=16。16人 います。'}));
      offer({skill:'difference'},()=>({topic:'story',visual:{a:6,b:15},mode:'choices',prompt:'切手が 6枚、封筒が 15枚 あります。どちらが 何枚 おおいですか？',answer:'封筒が 9枚 おおい',choices:this.pick4('封筒が 9枚 おおい',['切手が 9枚 おおい','封筒が 21枚 おおい','切手が 21枚 おおい']),explanation:'封筒の 15枚から 切手の 6枚を ひくと、15−6=9。封筒が 9枚 おおいです。'}));
    }
    // Keep the first two grade-2 stages to one operation. The same operands
    // also have to work with the opposite sign in an equation choice.
    const direct=(skill,generate)=>{
      offer({skill},()=>{
        if(entry){
          const ones=this.rand(3,7),a=(stage===1?0:10)+ones,b=this.rand(2,Math.min(ones-1,9-ones));
          return generate(a,b);
        }
        if(skill==='total'||skill==='add-expression'){
          const limit=skill==='total'?10:9,a=this.rand(3,withinTen?limit-2:9);
          return generate(a,this.rand(2,withinTen?limit-a:9));
        }
        const expression=skill==='subtract-expression',limit=expression?8:10;
        const a=this.rand(5,withinTen?limit:12);
        const max=expression&&g===1?Math.min(a-1,(withinTen?10:20)-a):a-1;
        return generate(a,this.rand(2,max));
      });
    };
    direct('total',(a,b)=>story(it[0]+'が '+a+it[1]+'。あと '+b+it[1]+' もらうと ぜんぶで なん'+it[1]+'？',a+b,
      'あわせる ときは たしざん。'+a+'+'+b+'='+(a+b)+'。',{a,b}));
    direct('remaining',(a,b)=>story(it[0]+'が '+a+it[1]+'。'+b+it[1]+' つかうと のこりは なん'+it[1]+'？',a-b,
      'のこりを もとめる ときは ひきざん。'+a+'−'+b+'='+(a-b)+'。',{a,b}));
    direct('add-expression',(a,b)=>({topic:'story',visual:{a,b},mode:'choices',prompt:it[0]+'が '+a+it[1]+'。あと '+b+it[1]+' ふえた。あう しきは？',answer:a+'＋'+b,choices:this.storyEquationChoices(a,b,'＋'),explanation:'ふえる ときは たしざん。しきは '+a+'＋'+b+'。'}));
    direct('subtract-expression',(a,b)=>({topic:'story',visual:{a,b},mode:'choices',prompt:it[0]+'が '+a+it[1]+'。'+b+it[1]+' あげた。あう しきは？',answer:a+'−'+b,choices:this.storyEquationChoices(a,b,'−'),explanation:'へる ときは ひきざん。しきは '+a+'−'+b+'。'}));
    if(g>=2&&stage>=2){
    if(!entry){
    offer({skill:'tape'},()=>{const known=this.rand(8,24),hidden=this.rand(3,16),total=known+hidden;return{topic:'story',visual:{total},mode:'choices',isTape:true,tapeParts:[known+'','□'],prompt:'テープ図の ぜんぶが '+total+'。□は いくつ？',answer:''+hidden,choices:this.pick4(''+hidden,[hidden+1,Math.max(1,hidden-1),known,total].map(String)),explanation:total+'−'+known+'='+hidden+'。'};});
    offer({skill:'tape'},()=>{const total=this.rand(18,40),used=this.rand(3,total-5),left=total-used;return{topic:'story',visual:{total},mode:'choices',isTape:true,tapeParts:[used+'','□'],prompt:'ぜんぶで '+total+'。はじめの ぶぶんが '+used+'なら、のこりは？',answer:''+left,choices:this.pick4(''+left,[left+1,Math.max(1,left-1),used,total].map(String)),explanation:total+'−'+used+'='+left+'。'};});
    }
    // No.3/42: 二けたと 十の まとまりの ぶんしょうもんだい。
    offer({subtype:'story-tens'},()=>{const a=this.rand(21,69),b=this.rand(1,entry?9-Math.floor(a/10):7)*10;return{topic:'story',visual:{a,b},mode:'num',prompt:it[0]+'が '+a+it[1]+'。あと '+b+it[1]+' かいました。ぜんぶで なん'+it[1]+'？',answer:''+(a+b),explanation:'あわせる ときは たしざん。'+a+'+'+b+'='+(a+b)+'。'};});
    offer({subtype:'story-tens'},()=>{const a=this.rand(41,99),b=this.rand(1,Math.floor((a-1)/10))*10;return{topic:'story',visual:{a,b,subtract:true},mode:'num',prompt:it[0]+'が '+a+it[1]+'。'+b+it[1]+' つかいました。のこりは なん'+it[1]+'？',answer:''+(a-b),explanation:'のこりを もとめる ときは ひきざん。'+a+'−'+b+'='+(a-b)+'。'};});
    // No.43: 二けたどうしを あわせる ぶんしょうもんだい。
    offer({subtype:'story-combine'},()=>{
      const a=this.rand(11,entry?39:49),b=entry?this.rand(1,3)*10+this.rand(0,9-a%10):this.rand(11,49);
      return story('1くみが '+a+'人、2くみが '+b+'人。あわせて 何人？',a+b,
        'あわせる ときは たしざん。'+a+'+'+b+'='+(a+b)+'。',{a,b});
    });
    // No.42: まとめて ふえる ぶんしょうもんだい（バスに 10人、つぎに 4人と 2人）。
    if(!entry)offer({subtype:'story-group'},()=>{const a=this.rand(8,30),b=this.rand(2,9),c=this.rand(2,9);return{topic:'story',visual:{a,b,c},mode:'num',prompt:'バスに '+a+'人 のっていました。つぎの バスていで '+b+'人と '+c+'人が のりました。ぜんぶで 何人？',answer:''+(a+b+c),explanation:'ふえた ぶんを まとめて たす。'+a+'+'+b+'+'+c+'='+(a+b+c)+'。'};});
    }
    if(g>=2&&stage>=3){
    // No.22-25: はじめの かずを さかのぼって もとめる 逆思考（テープ図）。
    offer({subtype:'story-reverse'},()=>{const used=this.rand(4,18),left=this.rand(6,30),total=used+left;return{topic:'story',mode:'choices',isTape:true,tapeParts:[used+'',left+''],prompt:'テープ図の ぜんぶが □。'+used+it[1]+' つかうと のこりが '+left+it[1]+'。ぜんぶは なん'+it[1]+'？',answer:''+total,choices:this.pick4(''+total,[total+1,Math.max(1,total-1),total+10,Math.max(1,left-used)].map(String)),explanation:'つかった 分と のこりを あわせると ぜんぶ。'+used+'+'+left+'='+total+'。'};});
    // ふえた 数を もとめる（25こ → いくつか もらって 41こ）。
    offer({subtype:'story-find-change'},()=>{const start=this.rand(12,45),change=this.rand(6,30),end=start+change;return{topic:'story',visual:{total:end},mode:'choices',isTape:true,tapeParts:[start+'','□'],prompt:it[0]+'が '+start+it[1]+' ありました。いくつか もらったので '+end+it[1]+'に なりました。もらったのは なん'+it[1]+'？',answer:''+change,choices:this.pick4(''+change,[change+1,change-1,change+10,end,start+end].filter(v=>v>0&&v!==change).map(String)),explanation:'ふえた あとの '+end+it[1]+'から はじめの '+start+it[1]+'を ひく。'+end+'−'+start+'='+change+'。'};});
    // つかった 数を もとめる（43こ → いくつか つかって のこり 18こ）。
    offer({subtype:'story-find-used'},()=>{const left=this.rand(8,30),used=this.rand(5,25),start=left+used;return{topic:'story',visual:{total:start},mode:'choices',isTape:true,tapeParts:['□',left+''],prompt:it[0]+'が '+start+it[1]+' ありました。いくつか つかったので のこりが '+left+it[1]+'に なりました。つかったのは なん'+it[1]+'？',answer:''+used,choices:this.pick4(''+used,[used+1,used-1,used+10,left,start+left].filter(v=>v>0&&v!==used).map(String)),explanation:'はじめの '+start+it[1]+'から のこりの '+left+it[1]+'を ひく。'+start+'−'+left+'='+used+'。'};});
    // ふえる 前の はじめの 数を もとめる（いくつか → 12こ もらって 35こ）。
    offer({subtype:'story-find-start'},()=>{const start=this.rand(10,40),change=this.rand(5,25),end=start+change;return{topic:'story',visual:{total:end},mode:'choices',isTape:true,tapeParts:['□',change+''],prompt:it[0]+'を いくつか もっていました。'+change+it[1]+' もらったので '+end+it[1]+'に なりました。はじめは なん'+it[1]+'？',answer:''+start,choices:this.pick4(''+start,[start+1,start-1,start+10,end+change,change].filter(v=>v>0&&v!==start).map(String)),explanation:'ふえた あとの '+end+it[1]+'から もらった '+change+it[1]+'を ひく。'+end+'−'+change+'='+start+'。'};});
    // 多い・少ないの くらべ（あおいさんより 9こ 少ない）。
    offer({subtype:'story-compare'},()=>{
      const base=this.rand(15,45),diff=this.rand(4,14),more=Math.random()<.5,ans=more?base+diff:base-diff;
      return story('あおいさんは '+it[0]+'を '+base+it[1]+' もっています。けんさんは あおいさんより '+diff+it[1]+' '+(more?'多く':'少なく')+' もっています。けんさんは なん'+it[1]+'？',ans,
        (more?'多い ほうは たし算。'+base+'+'+diff:'少ない ほうは ひき算。'+base+'−'+diff)+'='+ans+'。',
        {base,diff,more,unit:it[1],names:['あおいさん','けんさん']});
    });
    }
    if(g>=2&&stage>=3&&this.topicComplete(p,'mul'))offer({skill:'multiply-expression'},()=>{const a=this.rand(2,9),b=this.rand(2,9);return{topic:'story',mode:'choices',prompt:'1さらに '+it[0]+'が '+a+it[1]+'ずつ、'+b+'さら分。あう しきは？',answer:a+'×'+b,choices:this.pick4(a+'×'+b,[a+'×'+(b-1),a+'×'+(b+1),Math.max(a,b)+'−'+Math.min(a,b)]),explanation:'同じ数ずつ あるときは かけざん。しきは '+a+'×'+b+'。'};});
    if(g>=3&&stage>=4){
    offer({skill:'missing-addend'},()=>{const b=this.rand(2,9),ans=this.rand(2,9);return{topic:'story',visual:{a:ans+b,b},mode:'num',prompt:'□ + '+b+' = '+(ans+b)+'　□に あてはまる 数は？',answer:''+ans,explanation:(ans+b)+' から '+b+' を ひくと '+ans+'。'};});
    offer({skill:'missing-factor'},()=>{const b=this.rand(2,9),ans=this.rand(2,9);return{topic:'story',visual:{a:ans*b,b},mode:'num',prompt:'□ × '+b+' = '+(ans*b)+'　□に あてはまる 数は？',answer:''+ans,explanation:(ans*b)+' ÷ '+b+' = '+ans+'。'};});
    if(this.topicComplete(p,'div'))offer({skill:'share-equally'},()=>{const d=this.rand(2,9),q0=this.rand(2,9);return{topic:'story',visual:{a:d*q0,b:d},mode:'num',prompt:(d*q0)+it[1]+'の '+it[0]+'を '+d+'人で 同じ数ずつ 分けると 1人分は なん'+it[1]+'？',answer:''+q0,explanation:'分ける ときは わりざん。'+(d*q0)+'÷'+d+'='+q0+'。'};});
    }
    if(stage>=5)offer({skill:'remaining'},()=>{const a=this.rand(8,g===1?16:18),b=this.rand(3,g===1?Math.min(9,19-a):9),c=this.rand(2,Math.min(8,a+b-1)),ans=a+b-c;return{topic:'story',visual:{a,b,c},mode:'num',prompt:it[0]+'が '+a+it[1]+'。'+b+it[1]+' もらって、'+c+it[1]+' つかった。のこりは？',answer:''+ans,explanation:a+'+'+b+'='+(a+b)+'、'+(a+b)+'−'+c+'='+ans+'。'};});
    const pool=matching.length?matching:formats;
    if(g>=1&&g<=3)this.addEarlyStoryApplications(p,g,stage,story,pool);
    return this.practiceVariant(p,pool);}
""";
    }
}
