namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildChartQuestionScript()
    {
        return """
  pickChart(p){
    const g=this.effectiveGrade(p),stage=this.topicStage(p,'chart');
    const items=this.shuffle([['りんご','#e05a4e','#b8443a'],['みかん','#f2a03d','#d18426'],['ばなな','#d4c22f','#b0a020'],['ぶどう','#9a4fd6','#7a3aad']]);
    const counts=this.shuffle([2,3,4,5,6,7,8,9]).slice(0,4),scale=g>=3&&stage>=4?5:g>=3&&stage>=3?2:1,unit='こ';
    const rows=items.map((it,i)=>({label:it[0],color:it[1],border:it[2],count:counts[i]})),maxI=counts.indexOf(Math.max(...counts)),minI=counts.indexOf(Math.min(...counts));
    const tableOf=()=>items.map((it,i)=>({label:it[0],value:counts[i]*scale+unit}));
    const mission=stage>=3?'活動：身の回りのものを4つの種類に分け、正の字で数えて表やグラフにしよう。':'';
    const chart=(prompt,answer,pool,explanation,extra={})=>({topic:'chart',mode:'choices',isChart:true,rows:rows,chartScale:scale,chartUnit:unit,prompt:'1ますは '+scale+unit+'。'+prompt,answer:String(answer),choices:this.pick4(String(answer),pool.map(String)),explanation:explanation,...extra});
    if(stage>=4&&Math.random()<.25)return{topic:'chart',mode:'choices',prompt:'「すきな遊び」の記録を グラフにする前に、まず することは？',answer:'同じ なかまごとに 分けて 数える',choices:this.pick4('同じ なかまごとに 分けて 数える',['色を でたらめに ぬる','いちばん多いものだけ 書く','数を かえずに ふやす']),explanation:'何について調べるかを決め、同じなかまに分類して数えると、表やグラフにできる。',activityPrompt:mission};
    if(g>=2&&stage<=2&&Math.random()<.5){
      const hidden=this.rand(0,3),answer=counts[hidden]*scale,tableRows=items.map((it,i)=>({label:it[0],value:i===hidden?'□':counts[i]*scale+unit}));
      return chart('グラフを みて、表の □ に はいる 数は？',answer,[answer+scale,Math.max(scale,answer-scale),answer+2*scale],'グラフの ますを 数えると '+items[hidden][0]+'は '+answer+unit+'。表の □ は '+answer+'。',{isTable:true,tableRows:tableRows,activityPrompt:mission});
    }
    if(stage>=5){
      const diff=(counts[maxI]-counts[minI])*scale;
      return chart(items[maxI][0]+' は '+items[minI][0]+' より いくつ 多い？',diff,[diff+scale,Math.max(scale,diff-scale),diff+2*scale],counts[maxI]*scale+'−'+counts[minI]*scale+'='+diff+unit+'。',{activityPrompt:mission});
    }
    const kind=this.rand(0,2);
    if(kind<2){const index=kind===0?maxI:minI;return chart('いちばん '+(kind===0?'多い':'少ない')+'のは どれ？',items[index][0],items.map(it=>it[0]),items[index][0]+' が '+counts[index]*scale+unit+' で いちばん '+(kind===0?'多い':'少ない')+'。');}
    if(stage>=3&&Math.random()<.2){
      // 4つの 数を じゅんに たすと、1年では まだ しない くり上がり（17 + 7）が 要る。
      if(g===1){const total=counts[0]+counts[1];return chart('表の '+items[0][0]+'と '+items[1][0]+'を あわせると？',total,[total+1,total-1,total-2],items[0][0]+' '+counts[0]+'＋'+items[1][0]+' '+counts[1]+'='+total+unit+'。',{isTable:true,tableRows:tableOf(),activityPrompt:mission,subtype:'chart-total'});}
      const total=counts.reduce((a,b)=>a+b,0)*scale;
      return chart('表の 数を ぜんぶ あわせると？',total,[total+scale,Math.max(scale,total-scale),total-2*scale],counts.map((c,i)=>items[i][0]+' '+c*scale).join('＋')+'='+total+unit+'。',{isTable:true,tableRows:tableOf(),activityPrompt:mission,subtype:'chart-total'});
    }
    const t=this.rand(0,3),answer=counts[t]*scale;
    return chart(items[t][0]+' は いくつ？',answer,[answer+scale,Math.max(1,answer-scale),answer+2*scale],'ますを 数えると '+counts[t]+'こ。1ます '+scale+unit+' だから '+answer+unit+'。');
  }
""";
    }
}
