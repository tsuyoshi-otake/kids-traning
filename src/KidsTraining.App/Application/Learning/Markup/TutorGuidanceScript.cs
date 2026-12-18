namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Personalization is read-only. No separate learner database, raw
    // dialogue or historical examples enter the tutor or the AI request.
    private const string TutorGuidanceScript = """
  tutorCalculationKey(parts){
    const [,a,sign,b,last]=parts;
    if(last)return sign+last;
    if(sign==='×'||sign==='÷')return sign+b;
    const regroup=sign==='+'?a%10+b%10>=10:a%10<b%10;
    return sign+(regroup?'regroup':'plain');
  }
  tutorGuidance(q,plan,now=Date.now()){
    const defaults=()=>plan.steps.map(()=>null);
    const profile=this.state.profiles?.[this.state.profileIdx];
    if(!profile||!q.unitId||!q.topic)return defaults();
    const expression=this.tutorExpression(q),key=expression?this.tutorCalculationKey(expression):this.practiceSkill(q);
    if(!key)return defaults();
    const reset=Number(profile.progressResetAt)||0,month=30*86400000;
    const examples=[],basics=[],seen=new Set();
    const basic=expression?.[4]?this.tutorCalculationKey(expression.slice(0,4)):'';
    // The Windows history predates per-profile identifiers. Only the bundled
    // single profile may use it. Unit practice has its own owner and reset.
    const log=this.state.profiles.length===1?this.readLearningHistory():[];
    for(let i=log.length-1;i>=0&&(examples.length<3||basic&&basics.length<3);i--){
      const row=log[i],old=row?.question;
      if(old?.unitId!==q.unitId||old.grade!==q.grade||old.topic!==q.topic||typeof row.timestamp!=='string'||
         old.diagram||old.figure||old.writtenArithmetic||old.mode==='hissan-steps'||
         typeof old.prompt!=='string'||!old.prompt.trim()||old.prompt.length>1200||
         !['independent','incorrect','revealed','assisted'].includes(row.outcome))continue;
      const at=Date.parse(row.timestamp);
      if(!Number.isFinite(at)||at<=reset||at<now-month||at>now)continue;
      const parts=this.tutorExpression(old);
      if(!!parts!==!!expression)continue;
      const kind=parts?this.tutorCalculationKey(parts):this.practiceSkill(old);
      const group=kind===key?examples:basic&&kind===basic?basics:null;
      if(!group||group.length>=3)continue;
      const prompt=old.prompt.normalize('NFKC').replace(/\s|[=?]/g,'').replace(/[−–]/g,'-');
      if(seen.has(prompt))continue;
      seen.add(prompt);
      // Assisted successes may contain the correct final answer. Only an
      // actual incorrect terminal response can suggest stopping after step 1.
      const missed=row.outcome==='incorrect'||row.outcome==='revealed'||
        row.outcome==='assisted'&&Number(row.mistakes)>0;
      const stopped=parts&&kind==='--'&&row.outcome==='incorrect'&&Number(parts[5])>0&&
        ['string','number'].includes(typeof row.userAnswer)&&
        String(row.userAnswer??'').normalize('NFKC').trim()===String(Number(parts[1])-Number(parts[3]));
      group.push({missed,stopped,independent:row.outcome==='independent'&&
        (row.mistakes??0)===0&&Number(old.difficulty)>=Number(q.difficulty)});
    }
    const strong=rows=>rows.length===3&&rows.every(row=>row.independent);
    const repeated=rows=>rows.filter(row=>row.missed).length>=2;
    const guided=expression?'concrete':'clue';
    if(strong(examples))return plan.steps.map(()=>'brief');
    const result=defaults();
    if(repeated(examples))result.fill(guided);
    if(basic){
      if(strong(basics))result[0]='brief';
      else if(repeated(basics))result[0]='concrete';
      if(examples.filter(row=>row.stopped).length>=2){
        // Only focus on the second subtraction. Do not teach borrowing again
        // solely because a child twice gave the intermediate result.
        if(!repeated(basics))result[0]='brief';
        result[1]='remainder';
      }
    }
    if(!basic&&examples.length<2&&!result.some(Boolean)){
      // Unit practice retains scheduled checks rather than individual answers.
      // One pending correction alone cannot establish a repeated difficulty.
      const skill=this.practiceCode(q);
      const unit=this.unitReviewPage(profile).profile.units.find(u=>u.id===q.unitId);
      const check=skill&&unit?.checks.find(c=>c.skill===skill&&c.stage===q.difficulty);
      if(check&&check.dueAt>=now-month&&check.step>=2&&!examples.some(row=>row.missed))result.fill('brief');
    }
    return result;
  }
  tutorGuideStep(t,prefix=''){
    const step=t.plan.steps[t.index],approach=t.guidance?.[t.index];
    if(approach==='concrete'&&step.split){
      t.split=step.split();
      this.tutorTell(t,prefix+t.split[0].say);
      return;
    }
    let cue=step.say;
    if(approach==='remainder'){
      cue='うすい ばつは、もう とった あめだよ。のこった あめから '+t.plan.nums[2]+'こ とると、いくつ？';
    }else if(approach==='brief'&&t.math&&t.plan.ops.length===2){
      const subtract=t.plan.ops[t.index]==='-',change=subtract?'ひく':'たす';
      const start=(t.index===0?'まず '+t.plan.nums[0]:'そこ')+(subtract?'から、':'に、');
      cue=start+t.plan.nums[t.index+1]+'を '+change+'と？';
    }else if(approach==='brief'){
      const short=step.say.split('。').filter(Boolean).at(-1);
      if(short?.includes('？'))cue=short;
    }else if(approach==='clue'){
      cue=(t.index===0?'もんだいの ことばと ずを くらべよう。':'みつけた てがかりを つかおう。')+cue;
    }else if(approach==='concrete'){
      cue=(t.plan.ops.length===2&&t.index===0?'ひだりの しきだけ みよう。':'ずを ゆびで さしてみよう。')+cue;
    }
    t.guideCue=prefix+cue;
    this.tutorTell(t,t.guideCue);
  }
""";
}
