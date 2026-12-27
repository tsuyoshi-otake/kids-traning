namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildPlacementQuestionsScript() => """
buildCalib(){
    const grade=this.state.setupGrade,p={grade:grade,mastery:{}};
    const upper=grade>=4&&grade<=6;
    const core=upper?[grade===6?'frac':'kazu','shape','chart','kokugo','bun','rika']:
      grade>=2?['add','sub','hissan','mul','kokugo','moji']:['add','sub','clock','kokugo','moji','kazu'];
    // Placement tests the selected grade independently of the ordinary progression gate.
    // Upper elementary banks combine the early arithmetic topics into one unit.
    // Secondary courses share topic IDs, so select one real unit per
    // assessed subject and record the evidence against its stable ID.
    const units=grade>=7?['math','japanese','english','science','social','technology'].map(subject=>
      this.curriculumCatalog().find(u=>u.grade===grade&&u.subjectId===subject).id):
      core.map(t=>this.curriculumUnitsForTopic(t).find(u=>u.grade===grade)?.id||t);
    const banks=new Map();
    if(grade>=4)for(const id of units){
      const unit=this.curriculumUnit(id);
      if(unit.generatorKey==='curriculum-bank')banks.set(id,this.shuffle(this.curriculumBankPool(unit,1)));
    }
    const items=[],seen=new Set();
    for(let round=0;round<3;round++)for(const id of units){
      let q=this.genFor(id,p,undefined,banks.get(id)?.[round]),key=this.questionIdentity(q);
      for(let attempt=0;seen.has(key)&&attempt<24;attempt++){
        q=this.genFor(id,p);key=this.questionIdentity(q);
      }
      seen.add(key);
      items.push({q:q,choices:this.calibChoicesFor(q)});
    }
    return items;
  }
""";

    private static string BuildCalibrationAnswerScript()
    {
        return """
calibAnswer(c){
    const cb=this.state.calib;
    if(!cb||!cb.items[cb.idx])return;
    const q=cb.items[cb.idx].q,ok=String(c)===String(q.answer);
    this.sfx(ok?'correct':'wrong');
    const results={...cb.results},prior=results[q.topic]||{attempts:0,correct:0};
    results[q.topic]={unitId:q.unitId,attempts:prior.attempts+1,correct:prior.correct+(ok?1:0)};
    const idx=cb.idx+1;
    if(idx<cb.items.length){this.setState({calib:{...cb,idx:idx,results:results}});return;}

    // Initialize a new learner before adding observations. Legacy migration treats
    // topic-only attempts as evidence that earlier units have already been passed.
    const ps=this.state.profiles.slice(),colors=['#4ad991','#f0883e','#6aa0ff','#d96ad9','#23b5a8'],now=Date.now();
    const profile=this.ensureLearningProfile({name:this.state.setupName.trim(),grade:this.state.setupGrade,
      color:colors[ps.length%colors.length],streak:0,stars:0,xp:0,mastery:{},skillStats:{},cleared:{}});
    for(const t of Object.keys(this.topics)){
      const r=results[t],score=(!r||!r.attempts)?0.05:(r.correct===3?0.55:r.correct===2?0.35:0.12);
      const stat=r?this.normalizeUnitStat({attempts:r.attempts,independent:r.correct,errors:r.attempts-r.correct,lastAttemptAt:now},score):this.blankUnitStat();
      profile.mastery[t]=score;
      profile.skillStats[t]=stat;
      if(r){profile.unitStats[r.unitId]=stat;profile.mastery[r.unitId]=score;}
    }
    ps.push(profile);
    this.setState({profiles:ps,profileIdx:ps.length-1,screen:'start',calib:null});
  }
""";
    }
}
