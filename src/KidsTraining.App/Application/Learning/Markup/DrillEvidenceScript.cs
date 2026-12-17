namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Counters are per run, including a partially saved main pass. Never infer
    // how an old item was answered from the most recently selected mode.
    private static string BuildDrillEvidenceScript() => """
  drillEvidence(raw,max){
    const out={};
    if(raw&&typeof raw==='object'){
      let remaining=max;
      for(const mode of ['guide','solo','two','three','reading','writing','input','choice','audio','text']){
        if(mode==='audio')remaining=max;
        const row=raw[mode];
        if(!Array.isArray(row)||!Number.isInteger(row[0])||!Number.isInteger(row[1]))continue;
        const n=Math.min(remaining,row[0]);if(n<=0)continue;
        out[mode]=[n,this.clamp(row[1],0,n)];remaining-=n;
      }
    }
    return out;
  }
  drillUsedText(d,q){
    return !!(q.audioOnly&&(d.sawText||this.state.muted||this.state.drillSound==='unavailable'));
  }
  drillNoteEvidence(d,q,clean){
    const evidence={...d.evidence};
    const add=mode=>{
      const [n,right]=evidence[mode]||[0,0];
      evidence[mode]=[n+1,right+(clean?1:0)];
    };
    add(d.firstMode||d.answerMode);
    if(q.audioOnly)add(this.drillUsedText(d,q)?'text':'audio');
    return evidence;
  }
  drillEvidenceLabel(evidence,total,legacy){
    const e=evidence||{},parts=[];
    const modes=Object.keys(e).filter(k=>k!=='audio'&&k!=='text');
    const known=modes.reduce((sum,k)=>sum+e[k][0],0);
    const detail=k=>{
      const name=k==='audio'?'おとで':k==='text'?'もじで':this.drillLogModeName(k);
      return name+' '+e[k][1]+' / '+e[k][0];
    };
    if(modes.length===1&&known===total&&!e.guide&&!e.solo)parts.push(this.drillLogModeName(modes[0]));
    else for(const k of modes)parts.push(detail(k));
    for(const k of ['audio','text'])if(e[k])parts.push(detail(k));
    if(!known&&legacy)return this.drillLogModeName(legacy);
    if(known&&known<total)parts.push('きろくなし '+(total-known)+'もん');
    return parts.join(' ・ ');
  }
  drillSawText(){
    const d=this.state.drill;
    if(!d||d.done||d.echo||d.sawText||!this.drillQuestion()?.audioOnly)return;
    this.setState({drill:{...d,sawText:true}});
    // Seeing the printed prompt is evidence even before a first attempt. Save
    // only that bit, keeping a resumed question's original hint and mode.
    if(d.practice||d.counted)return;
    this.persistDrill(()=>{
      const progress=this.readDrillProgress();
      progress[d.id].stages[d.stage].sawText=true;
      this.writeDrillProgress(progress);
    });
  }
""";
}
