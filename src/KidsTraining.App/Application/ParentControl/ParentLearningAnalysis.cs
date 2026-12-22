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
    const counts=()=>({total:0,alone:0,assisted:0,shown:0,missed:0,measured:0,elapsed:0,units:new Map()});
    const overall=counts(),grades=new Map(),current=counts(),previous=counts();
    // Calendar weeks start at local midnight on Monday, including across year boundaries.
    const now=Date.now(),monday=new Date(now);
    monday.setHours(0,0,0,0);
    monday.setDate(monday.getDate()-(monday.getDay()+6)%7);
    const previousMonday=new Date(monday);
    previousMonday.setDate(previousMonday.getDate()-7);
    const input=Array.isArray(history)?history.slice(-500):[];
    let earliest=Infinity;
    function tally(bucket,field,item){
      bucket.total++;bucket[field]++;
      if(Number.isSafeInteger(item.answerMs)&&item.answerMs>=0&&item.answerMs<=86400000){
        bucket.measured++;
        bucket.elapsed+=item.answerMs;
      }
    }
    function countUnit(bucket,id,label,field,diagnosis){
      if(!bucket.units.has(id))bucket.units.set(id,{label,total:0,count:0,reasons:new Map()});
      const unit=bucket.units.get(id);
      unit.total++;
      if(field==='alone')return;
      unit.count++;
      if(reasons.has(diagnosis))unit.reasons.set(diagnosis,(unit.reasons.get(diagnosis)||0)+1);
    }
    const outcomes=new Map([['independent','alone'],['assisted','assisted'],['revealed','shown'],['incorrect','missed']]);
    for(const item of input){
      const field=outcomes.get(item?.outcome),at=typeof item?.timestamp==='string'?Date.parse(item.timestamp):NaN;
      if(!field||!Number.isFinite(at))continue;
      earliest=Math.min(earliest,at);
      const q=item.question||{},number=Number(q.unitGrade||q.grade);
      const grade=Number.isInteger(number)&&number>=1&&number<=gradeLabels.length?number:0;
      if(!grades.has(grade))grades.set(grade,counts());
      const label=typeof q.unitLabel==='string'&&q.unitLabel.trim()?q.unitLabel.trim().slice(0,60):'単元名のない問題';
      const key=typeof q.unitId==='string'&&q.unitId?q.unitId:label;
      tally(overall,field,item);
      tally(grades.get(grade),field,item);
      countUnit(grades.get(grade),key,label,field,item.diagnosis);
      if(at>=monday.getTime()&&at<=now){
        tally(current,field,item);
        const gradeName=gradeLabels[grade-1]||'学年未登録';
        countUnit(current,grade+'|'+key,gradeName+'「'+label+'」',field,item.diagnosis);
      }else if(at>=previousMonday.getTime()&&at<monday.getTime())tally(previous,field,item);
    }
    // Keep a single miss visible even in the full 500-response window.
    const rate=(hits,n)=>(Math.round(1000*hits/n)/10)+'%（'+hits+' / '+n+'問）';
    function suggestion(bucket){
      // Rank non-independent rates with four observations of damping. A
      // single miss in a new unit should not outrank repeated difficulty.
      let focus=null,score=0;
      for(const unit of bucket.units.values()){
        const weight=unit.count/(unit.total+4);
        if(weight>score||(focus&&weight===score&&unit.total>focus.total)){
          focus=unit;score=weight;
        }
      }
      if(!focus)return {reason:'すべて自力で正解',action:'別の例でも同じ考え方が使えるか、日をおいて試しましょう。'};
      let strongest='',times=0;
      for(const [code,n] of focus.reasons)if(n>times){strongest=code;times=n;}
      const advice=reasons.get(strongest);
      // Old history can show where help was needed, but has no diagnostic evidence.
      const sample=focus.total<3?'（まだ少数のため参考）':'';
      const reason=focus.label+'で見直し '+focus.count+'問 / '+focus.total+'問'+sample+
        (advice?'　注目点の候補「'+advice[0]+'」'+times+'問':'（分類の記録なし）');
      return {reason,action:advice?advice[1]:'どこで迷ったかを聞き、同じ単元の問題を一緒に振り返りましょう。'};
    }
    const date=ms=>{const d=new Date(ms);return (d.getMonth()+1)+'/'+d.getDate();};
    function duration(ms){
      const seconds=Math.round(ms/1000);
      if(!seconds&&ms>0)return '1秒未満';
      return (seconds>=60?Math.floor(seconds/60)+'分':'')+seconds%60+'秒';
    }
    const correct=b=>b.alone+b.assisted;
    const scores=b=>'自力正解 '+rate(b.alone,b.total)+'　見直し後を含む正解 '+rate(correct(b),b.total);
    function week(b,period){
      const time=b.measured?duration(b.elapsed)+'（計測 '+b.measured+' / '+b.total+'問）':'未計測';
      return {period,score:b.total?scores(b):'解答の記録なし',time:'解答時間の目安　'+time};
    }
    const weeks=[
      week(current,'今週　'+date(monday)+'〜'+date(now)),
      week(previous,'先週　'+date(previousMonday)+'〜'+date(monday.getTime()-1))
    ];
    const partial=input.length===500&&earliest>=previousMonday.getTime();
    let comparison='前週比は両方の週に解答があると表示されます。';
    if(partial)comparison='直近500問の範囲で集計しています。週の一部が欠ける可能性があるため、前週比は表示しません。';
    else if(current.total&&previous.total){
      const change=(a,b)=>{
        const points=Math.round(1000*(a/current.total-b/previous.total))/10;
        return (points>0?'＋':'')+points+'ポイント';
      };
      comparison='前週比　自力正解率 '+change(current.alone,previous.alone)+'　正答率 '+change(correct(current),correct(previous));
      if(current.measured===current.total&&previous.measured===previous.total){
        const diff=current.elapsed-previous.elapsed;
        comparison+='　解答時間 '+(diff>0?'＋':diff<0?'−':'')+duration(Math.abs(diff));
      }
    }
    const next=current.total?suggestion(current):null;
    const plan=current.alone<current.total?'週の前半に例題を1問、後半に似た問題を自力で1問。':'';
    const activity=next?next.reason+'。'+plan+next.action:'まずは通常学習に取り組み、最初に迷った問題を一緒に確認しましょう。';
    const note='月曜始まりで今週は今日まで。通常学習の解答画面で計測し、例題・画面を離れた時間・操作が途切れて2分を超えた分は除きます。古い記録などの未計測分は時間に含めません。';
    const pace=this.choicePace(input,now);
    const choicePace=pace?'今週の選択問題（3択以上）で、計測できた直近の異なる5問のうち'+pace.misses+
      '問は、2秒未満で最初の答えを選び、まちがえました。押し間違いもあり、時間だけでは理由はわかりません。「どこを見て選んだの？」と、1問だけ一緒に振り返ってみましょう。':'';
    const weekly={weeks,comparison,activity,note,choicePace};
    if(!overall.total)return {weekly,headline:'まだ通常学習の記録がありません。',detail:'問題に答えると、学年ごとの結果がここに表示されます。',rows:[]};
    const rows=[];
    for(const grade of gradeLabels.map((_,index)=>index+1).concat(0)){
      const g=grades.get(grade);if(!g)continue;
      const name=gradeLabels[grade-1]||'学年未登録';
      rows.push({title:name+'　自力正解 '+rate(g.alone,g.total),...suggestion(g)});
    }
    const {total,assisted,shown,missed}=overall;
    return {
      headline:scores(overall),
      detail:'通常学習の直近'+total+'問。見直して正解 '+assisted+'問、答えを表示 '+shown+'問、不正解 '+missed+'問。自力で解けなかった割合と解いた問題数から、学年ごとに復習候補を選びます。',
      weekly,rows
    };
  }
""";
}
