using System.Text.Json;
using KidsTraining.App.Domain.ParentControl;

namespace KidsTraining.App.Application.ParentControl;

/// <summary>
/// The in-app dashboard and PIN-confirmed LAN page read the same bounded history.
/// Keep the score denominator and the wording of possible causes identical on both.
/// </summary>
internal static class ParentLearningAnalysis
{
    public static string Method { get; } = $$"""
  parentAnalysis(history){
    const gradeLabels={{JsonSerializer.Serialize(LearningSessionSettings.SchoolGrades.Select(LearningSessionSettings.FormatSchoolGrade))}};
    const reasons=new Map([
      ['calculation',['計算の手順','途中の式を一行ずつ書き、どこで数が変わったか一緒に確かめましょう。']],
      ['conditions',['問いや条件の読み取り','「何を答える問題かな」と聞き、手がかりになる言葉や数を探しましょう。']],
      ['concept',['考え方の確認','例題を一緒に解き、「どうしてそうなるかな」と図や言葉で説明してもらいましょう。']],
      ['input',['入力・つづり','お手本と一文字ずつ見比べ、次はお手本を隠して試しましょう。']],
      ['support',['ヒントや見直し','どの手がかりが役立ったかを聞き、似た問題を一人で解けるか確かめましょう。']]
    ]);
    const counts=()=>({total:0,alone:0,assisted:0,shown:0,missed:0});
    const overall=counts(),grades=new Map();
    const outcomes=new Map([['independent','alone'],['assisted','assisted'],['revealed','shown'],['incorrect','missed']]);
    for(const item of Array.isArray(history)?history.slice(-500):[]){
      const field=outcomes.get(item?.outcome);
      if(!field||typeof item.timestamp!=='string'||!Number.isFinite(Date.parse(item.timestamp)))continue;
      const q=item.question||{},number=Number(q.unitGrade||q.grade);
      const grade=Number.isInteger(number)&&number>=1&&number<=gradeLabels.length?number:0;
      if(!grades.has(grade))grades.set(grade,{...counts(),units:new Map()});
      const bucket=grades.get(grade);
      overall.total++;overall[field]++;bucket.total++;bucket[field]++;
      if(field==='alone')continue;
      const label=typeof q.unitLabel==='string'&&q.unitLabel.trim()?q.unitLabel.trim().slice(0,60):'単元名のない問題';
      const key=typeof q.unitId==='string'&&q.unitId?q.unitId:label;
      if(!bucket.units.has(key))bucket.units.set(key,{label,count:0,reasons:new Map()});
      const unit=bucket.units.get(key);
      unit.count++;
      if(reasons.has(item.diagnosis))unit.reasons.set(item.diagnosis,(unit.reasons.get(item.diagnosis)||0)+1);
    }
    if(!overall.total)return {headline:'まだ通常学習の記録がありません。',detail:'問題に答えると、学年ごとの結果がここに表示されます。',rows:[]};
    // Keep a single miss visible even in the full 500-response window.
    const rate=(hits,n)=>(Math.round(1000*hits/n)/10)+'%（'+hits+' / '+n+'問）';
    const rows=[];
    for(const grade of gradeLabels.map((_,index)=>index+1).concat(0)){
      const g=grades.get(grade);if(!g)continue;
      const name=gradeLabels[grade-1]||'学年未登録';
      const title=name+'　自力正解 '+rate(g.alone,g.total);
      let focus=null;
      for(const unit of g.units.values())if(!focus||unit.count>focus.count)focus=unit;
      if(!focus){rows.push({title,reason:'すべて自力で正解',action:'別の例でも同じ考え方が使えるか、日をおいて試しましょう。'});continue;}
      let strongest='',times=0;
      for(const [code,n] of focus.reasons)if(n>times){strongest=code;times=n;}
      const advice=reasons.get(strongest);
      // Old history can show where help was needed, but has no diagnostic evidence.
      const reason=focus.label+'で見直し '+focus.count+'問'+(advice?'　注目点の候補「'+advice[0]+'」'+times+'問':'（分類の記録なし）');
      rows.push({title,reason,action:advice?advice[1]:'どこで迷ったかを聞き、同じ単元の問題を一緒に振り返りましょう。'});
    }
    const {total,alone,assisted,shown,missed}=overall;
    return {
      headline:'自力正解 '+rate(alone,total)+'　見直し後を含む正解 '+rate(alone+assisted,total),
      detail:'通常学習の直近'+total+'問。見直して正解 '+assisted+'問、答えを表示 '+shown+'問、不正解 '+missed+'問。学年ごとに自力正解に至らなかった問題が最も多い単元と、声かけの例を示します。',
      rows
    };
  }
""";
}
