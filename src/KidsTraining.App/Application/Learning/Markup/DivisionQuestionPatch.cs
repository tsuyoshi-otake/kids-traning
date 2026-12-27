namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildDivisionQuestionScript()
    {
        return """
  pickDiv(p){const stage=this.topicStage(p,'div'),exact=(d,q0)=>{const n=d*q0;return{topic:'div',mode:'choices',op:'div',d:d,q0:q0,n:n,prompt:n+' ÷ '+d,answer:''+q0,choices:this.pick4(''+q0,[q0+1,Math.max(1,q0-1),q0+2,q0+3,d,d+1].map(String)),explanation:d+'×'+q0+'='+n+' だから '+n+'÷'+d+'='+q0+'。'};},share=()=>{const people=this.rand(2,5),each=this.rand(2,6),n=people*each;return{topic:'div',mode:'choices',op:'div',d:people,q0:each,n:n,prompt:n+'この あめを '+people+'人に おなじかずずつ わけると、1人ぶんは？',answer:''+each,choices:this.pick4(''+each,[each+1,Math.max(1,each-1),people,n].map(String)),explanation:'1人に '+each+'こずつ わけると '+each+'×'+people+'='+n+'。だから '+n+'÷'+people+'='+each+' で、1人ぶんは '+each+'こ。'};},group=()=>{const groups=this.rand(2,5),each=this.rand(2,6),n=groups*each;return{topic:'div',mode:'choices',op:'div',d:each,q0:groups,byGroup:true,n:n,prompt:n+'この あめを '+each+'こずつ ふくろに いれると、何ふくろ？',answer:''+groups,choices:this.pick4(''+groups,[groups+1,Math.max(1,groups-1),each,n].map(String)),explanation:'1ふくろ '+each+'こ。'+each+'×'+groups+'='+n+' だから、'+n+'÷'+each+'='+groups+'。'+groups+'ふくろに なるよ。'};};const buckets=[
    [share,group],
    [()=>exact([2,3,4][this.rand(0,2)],this.rand(1,5)),()=>{const people=this.rand(2,5),each=this.rand(2,6),n=people*each,split=Math.random()<.5,ans=split?'1人ぶんの こすう':'わけられる 人数';return{topic:'div',mode:'choices',prompt:(split?(n+'この あめを '+people+'人に おなじかずずつ わけます。'):(n+'この あめを 1人に '+each+'こずつ わけます。'))+'もとめるのは どれ？',answer:ans,choices:this.pick4(ans,['1人ぶんの こすう','わけられる 人数','ぜんぶの こすう','のこりの こすう'].filter(x=>x!==ans)),explanation:split?('人数で わけるから '+n+'÷'+people+'。1人ぶんの こすうが わかるよ。'):('1人ぶんの こすうで わけるから '+n+'÷'+each+'。なん人に わけられるかが わかるよ。')};}],
    [()=>exact(this.rand(2,9),this.rand(1,9)),share,group],
    [()=>{const base=this.rand(2,9),times=this.rand(2,6),total=base*times;return{topic:'div',mode:'choices',prompt:total+'は '+base+'の 何ばい？',answer:''+times,choices:this.pick4(''+times,[times+1,Math.max(1,times-1),base,total].map(String)),explanation:total+'÷'+base+'='+times+'だから '+times+'ばい。'};},()=>{const used=this.rand(2,6),people=this.rand(2,5),each=this.rand(2,6),total=used+people*each,ans=each;return{topic:'div',mode:'choices',prompt:total+'この あめから '+used+'こ つかい、のこりを '+people+'人で わけると 1人ぶんは？',answer:''+ans,choices:this.pick4(''+ans,[ans+1,Math.max(1,ans-1),people,total-used].map(String)),explanation:total+'−'+used+'='+(total-used)+'、'+(total-used)+'÷'+people+'='+ans+'。'};}],
    [()=>{const d=this.rand(2,9),q0=this.rand(3,19),r=this.rand(1,d-1),n=d*q0+r,ans=q0+' あまり '+r;return{topic:'div',mode:'choices',op:'div',d:d,q0:q0,n:n,prompt:n+' ÷ '+d,answer:ans,choices:this.pick4(ans,[q0+' あまり '+(r===1?2:r-1),(q0+1)+' あまり '+r,(q0-1)+' あまり '+r]),explanation:d+'×'+q0+'='+(d*q0)+'。'+n+'−'+(d*q0)+'='+r+' だから '+ans+'。'};},()=>{const d=this.rand(2,6),q0=this.rand(15,29);return exact(d,q0);}]
  ];return this.pickStage(stage,buckets,0);}
""";
    }
}
