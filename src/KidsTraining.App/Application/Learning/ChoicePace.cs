namespace KidsTraining.App.Application.Learning;

// Shared by the learner's quiz and both parent reports. The time window ends
// at local midnight next Monday, even across a daylight-saving change.
internal static class ChoicePace
{
    public const string Eligible = """
  paceChoice(q){return q?.mode==='choices'&&Array.isArray(q.choices)&&q.choices.length>=3;}
""";

    public const string Method = """
  choicePace(input,now=Date.now()){
    const monday=new Date(now);
    monday.setHours(0,0,0,0);
    const start=monday.setDate(monday.getDate()-(monday.getDay()+6)%7);
    const seen=new Set();
    let misses=0;
    for(let i=input.length-1;i>=Math.max(0,input.length-500)&&seen.size<5;i--){
      const item=input[i],q=item?.question;
      if(!this.paceChoice(q)||
         typeof q.prompt!=='string'||!q.prompt.trim()||q.answer==null)continue;
      const at=typeof item.timestamp==='string'?Date.parse(item.timestamp):NaN;
      if(!(at>=start&&at<=now))continue;
      const ms=item.firstChoiceMs;
      if(!Number.isSafeInteger(ms)||ms<=0||!Number.isSafeInteger(item.answerMs)||
         item.answerMs<ms||item.answerMs>86400000)continue;
      // Revealing the answer uses a synthetic three misses for scoring.
      if(!['independent','assisted','incorrect'].includes(item.outcome)||
         !Number.isInteger(item.mistakes)||item.mistakes<0||item.mistakes>3)continue;
      const key=JSON.stringify([q.unitId,q.prompt.trim(),q.answer]);
      if(seen.has(key))continue;
      seen.add(key);
      if(ms<2000&&item.mistakes>0&&item.outcome!=='independent')misses++;
    }
    if(seen.size<5||misses<3)return null;
    return {misses,until:monday.setDate(monday.getDate()+7)};
  }
""";
}
