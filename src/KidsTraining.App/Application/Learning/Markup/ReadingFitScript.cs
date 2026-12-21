namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // A preference within the current stage, never a new grade or mastery score.
    // Keep ordinary learning and optional practice evidence in their own stores.
    private const string ReadingFitScript = """
  readingUnitId(grade){
    if(!Number.isInteger(grade)||grade<1||grade>12)return '';
    const suffix=grade<=3?'dokkai':grade<=6?'language-information':grade<=9?'communication-reading-writing':
      ['modern-information-expression','logical-argument-dialogue','expression-criticism-proposal'][grade-10];
    return 'japanese.g'+grade+'.'+suffix;
  }
  readingPreference(profile,grade,practice=false){
    const id=this.readingUnitId(grade);
    if(!id||!profile)return 0;
    const record=practice?this.unitReviewPage(profile).profile.units.find(row=>row.id===id):profile.unitStats?.[id];
    if(!record)return 0;
    const recent=record.evidenceWindow;
    let {attempts,independent}=record;
    if(Array.isArray(recent)&&recent.length>=4){
      if(recent.some(n=>n!==0&&n!==1))return 0;
      attempts=recent.length;
      independent=recent.reduce((a,b)=>a+b,0);
    }
    if(!Number.isSafeInteger(attempts)||attempts<4||!Number.isSafeInteger(independent)||independent<0||independent>attempts)return 0;
    return independent*2<=attempts?-1:independent*5>=attempts*4?1:0;
  }
  readingDemand(item){
    // Relating speakers, finding evidence or tracing a change can require
    // more reading even in a short passage. Score only what is in the prompt.
    const text=item.prompt||'';
    const lines=(text.match(/[。！？]/g)||[]).length;
    const quotes=(text.match(/「/g)||[]).length;
    const inference=/なぜ|どうして|わけ|理由|りゆう|根拠|こんきょ|気もち|きもち|気持ち|どのように|どう かわ|読み取|考えられ/.test(text);
    const compare=/くらべ|比べ|一方|それぞれ|共通|ちがい|違い|両方|二人|ふたり|条件|対照|関係/.test(text);
    return text.replace(/\s/g,'').length+lines*6+Math.min(3,quotes)*8+(inference?36:0)+(compare?28:0);
  }
  readingOrder(candidates,preference){
    if(!preference)return candidates;
    return candidates.map(item=>({item,demand:this.readingDemand(item)}))
      .sort((a,b)=>preference*(b.demand-a.demand)).map(row=>row.item);
  }
  readingPrompt(q){
    if(!q||!['story','rika','shakai'].includes(q.topic)||q.grade>6||q.display||q.readingTarget)return null;
    const session=this.state.session;
    if(!session||this.state.screen==='calib'||session.questions?.[session.idx]!==q)return null;
    if(session.readingPreference!==-1)return null;
    return this.supportedPrompt(q);
  }
""";
}
