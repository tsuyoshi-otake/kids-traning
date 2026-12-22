namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string MarketQuestionGameScript = """
  marketQuestionGame(q,step){
    if(!Number.isInteger(step)||step<0)return null;
    const p=q.prompt;
    const amounts=p.match(/需要量が(\d+)個、供給量が(\d+)個/);
    const rates=p.match(/価格が(\d+)％上がり、需要量が(\d+)％減/);
    const show=(title,rows,guide,buttons)=>({title,guide,visual:this.questionGameBoard(title,rows),
      actions:buttons.map(([label,n])=>({label,step:n,disabled:n===step}))});
    if(amounts){
      const demand=Number(amounts[1]),supply=Number(amounts[2]),limit=Math.min(demand,supply);
      if(step>limit)return null;
      return show('取引を成立させよう',['買いたい量　残り '+(demand-step)+'個','売りたい量　残り '+(supply-step)+'個','取引済み　'+step+'個'],
        step===limit?'どちらにいくつ残ったかな？':'売り手と買い手を組み合わせ、取引できる分を動かそう。',
        [['10個取引する',Math.min(limit,step+10)],['全て取り消す',0]]);
    }
    if(rates){
      const price=Number(rates[1]),drop=Number(rates[2]);
      if(step>drop)return null;
      return show('変化率を比べる',['価格の変化率　＋'+price+'％','需要量の変化率　−'+drop+'％',
        '需要の変化幅のうち '+step+'％分を測定　価格の変化幅の '+(step/price)+' 倍'],
        '価格の変化幅をものさしにして、需要量の変化幅を測ろう。',
        [['もう一つ分を測る',Math.min(drop,step+price)],['測り直す',0]]);
    }
    if(step>2)return null;
    if(p.includes('コーヒー')){
      return show('飲み物を選ぶ',['コーヒーの価格　'+(step?'値上がり':'値上げ前'),'紅茶の需要　'+(step===2?'増えた':'変化を調べよう')],
        step===2?'どちらの飲み物からどちらへ買い替えたと考えられる？':'ほかの条件を変えずに二つの変化を追おう。',
        [[['コーヒーの価格を上げる','紅茶の需要を見る','元に戻す'][step],(step+1)%3]]);
    }
    const less=p.includes('不作'),more=p.includes('多く入荷'),tech=p.includes('生産技術');
    if(!less&&!more&&!tech&&!p.includes('基本要因'))return null;
    const title=less?'野菜の市場':tech?'供給曲線を動かす':'市場の動き';
    const actions=less||more||tech?[[less?'不作になる':more?'入荷を増やす':'生産技術を改善する',1],['元に戻す',0]]:
      [['買いたい量を増やす',1],['売りたい量を増やす',2],['元に戻す',0]];
    const supply=!step?'もとの量':less?'減る':more||tech||step===2?'増える':'変わらない';
    return show(title,tech?['価格を固定','供給量　'+supply,'数量の軸　小 ←　'+(step?'　　●':'●　　')+'　→ 大']:
      ['買いたい量　'+(step===1&&!less&&!more?'増える':'変わらない'),'売りたい量　'+supply],
      !step?'条件を変えて、どの量が動くか見よう。':tech?'同じ価格で数量が増えるのは、横軸のどちら向き？':
      less||step===1&&!more?'商品を手に入れにくくなると、買い手はどうする？':'商品が残りやすくなると、売り手はどうする？',actions);
  }
""";
}
