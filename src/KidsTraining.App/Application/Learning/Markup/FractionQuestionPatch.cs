namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildFractionQuestionScript()
    {
        return """
  pickFrac(p){const g=this.effectiveGrade(p),stage=this.topicStage(p,'frac'),unit=()=>{const d=[2,4][this.rand(0,1)];return{topic:'frac',mode:'choices',isFracViz:true,fd:d,fn:1,firstColored:this.rand(0,d-1),prompt:'いろの ついた ところは もとの 大きさの どれだけ？',answer:'1/'+d,choices:this.pick4('1/'+d,['1/'+(d===2?4:2),'1/3',d+'/1']),explanation:'同じ 大きさに '+d+'つに 分けた 1つ分は 1/'+d+'。'};},visual=()=>{const d=this.rand(3,8),k=this.rand(1,d-1);return{topic:'frac',mode:'choices',isFracViz:true,fd:d,fn:k,prompt:'いろの ついた ところは ぜんたいの どれだけ？',answer:k+'/'+d,choices:this.pick4(k+'/'+d,[(d-k)+'/'+d,k+'/'+(d+1),d+'/'+d,(k+1)+'/'+d]),explanation:'ぜんたいを '+d+'つに 分けた '+k+'つ分で '+k+'/'+d+'。'};};if(g<=2){
    // 分数: ものの 数の 1/2・1/3・1/4（12この 1/3 は 4こ）と、もとの 大きさは 何ばいか。
    if(g===2&&stage>=4&&Math.random()<.25){const d=[2,3,4][this.rand(0,2)],each=this.rand(2,6),n=d*each,answer=each+'こ';return{topic:'frac',mode:'choices',subtype:'frac-quantity',isGroups:true,groupCount:d,groupSize:each,prompt:n+'この 1/'+d+' は 何こ？',answer:answer,choices:this.pick4(answer,[n,each+1,each-1,d,each*2].filter(v=>v>0&&v!==each).map(v=>v+'こ')),explanation:n+'こを 同じ 数ずつ '+d+'つに 分けた 1つ分が 1/'+d+'。'+n+'この 1/'+d+' は '+each+'こ。'};}
    const denominators=stage===1?[2,4]:stage===2?[2,3,4]:[2,3,4,8],d=denominators[this.rand(0,denominators.length-1)],answer='1/'+d;
    const q={topic:'frac',mode:'choices',isFracViz:true,fd:d,fn:1,firstColored:stage<=3?this.rand(0,d-1):0,answer:answer,choices:this.pick4(answer,[2,3,4,8].filter(n=>n!==d).map(n=>'1/'+n)),prompt:'1まいの 紙を 同じ 大きさに 分けました。色の ついた 1つ分は、もとの 紙の どれだけ？',explanation:'もとの 紙を 同じ 大きさに '+d+'つに 分けた 1つ分なので、1/'+d+'。'};
    if(stage===1)q.prompt='紙を 同じ 大きさに 分けたよ。色の ついた ところは どれだけ？';
    if(stage===4){q.prompt='図の 紙を 同じ 大きさに 分けています。色の ついた 1つ分を「1/'+d+'」と いうのは なぜ？';q.answer='同じ 大きさの '+d+'つに 分けた 1つ分だから';q.choices=this.pick4(q.answer,['色の ついた ところが '+d+'つ あるから','同じ 大きさに 分けなくても よいから','もとの 紙が '+d+'まい あるから']);}
    if(stage===5){q.prompt='図の 色の ついた 1つ分と 同じ 大きさの 紙を すきまなく ならべて、もとの 大きさに もどします。いくつ 必要？';q.answer=String(d);q.choices=this.pick4(q.answer,[d-1,d+1,d+2].map(String));q.explanation='もとの 紙を 同じ 大きさに '+d+'つに 分けたので、1/'+d+' の 紙を '+d+'つ ならべると もとに もどるよ。';}
    return q;
  }const buckets=[
    [unit],
    [visual],
    [()=>({topic:'frac',mode:'choices',prompt:'1を 同じ 大きさの 10こに 分けた 1こ分を 小数で あらわすと？',answer:'0.1',choices:this.pick4('0.1',['0.01','1.0','10']),explanation:'1の 1/10 は 0.1。'}),()=>{const k=this.rand(2,9);return{topic:'frac',mode:'choices',prompt:'0.1を '+k+'こ あつめた 数は？',answer:'0.'+k,choices:this.pick4('0.'+k,[''+k,'0.'+(k-1),k===9?'1.0':'0.'+(k+1)]),explanation:'0.1が '+k+'こで 0.'+k+'。'};}],
    [()=>{const d=this.rand(4,9),a=this.rand(1,d-2),b=this.rand(1,d-1-a);return{topic:'frac',mode:'choices',diagram:{kind:'sum',values:[a,d,b,d,d]},prompt:a+'/'+d+' + '+b+'/'+d+' は？',answer:(a+b)+'/'+d,choices:this.pick4((a+b)+'/'+d,[(a+b-1)+'/'+d,(a+b+1)+'/'+d,(a+b)+'/'+(d+1)]),explanation:'1/'+d+' が '+(a+b)+'こ分で '+(a+b)+'/'+d+'。'};}],
    [()=>{const d=this.rand(5,9),a=this.rand(3,d-1);let b=this.rand(1,a-1);if(a===2*b)b-=1;return{topic:'frac',mode:'choices',diagram:{kind:'difference',values:[a,d,b,d,d]},prompt:a+'/'+d+' − '+b+'/'+d+' は？',answer:(a-b)+'/'+d,choices:this.pick4((a-b)+'/'+d,[(a+b)+'/'+d,Math.max(1,a-b-1)+'/'+d,(a-b)+'/'+(d+1),(a-b+1)+'/'+d]),explanation:'1/'+d+' が '+(a-b)+'こ分 のこるので '+(a-b)+'/'+d+'。'};},()=>{const a=this.rand(1,7),b=this.rand(1,9-a);return{topic:'frac',mode:'choices',prompt:'0.'+a+' + 0.'+b+' は？',answer:'0.'+(a+b),choices:this.pick4('0.'+(a+b),['0.'+Math.max(1,a+b-1),(a+b)+'','0.'+Math.min(9,a+b+1),'1.0']),explanation:'0.1が '+(a+b)+'こ分で 0.'+(a+b)+'。'};},()=>{const a=this.rand(5,9);let b=this.rand(1,a-1);if(a===2*b)b-=1;return{topic:'frac',mode:'choices',prompt:'0.'+a+' − 0.'+b+' は？',answer:'0.'+(a-b),choices:this.pick4('0.'+(a-b),['0.'+(a-b+1),(a-b)+'','0.'+Math.min(9,a-b+2),'0.'+Math.max(1,a-b-1)]),explanation:'0.1が '+(a-b)+'こ分で 0.'+(a-b)+'。'};}]
  ];return this.pickStage(stage,buckets,0);}
""";
    }
}
