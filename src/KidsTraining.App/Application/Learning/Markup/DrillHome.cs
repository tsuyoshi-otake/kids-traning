namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Home is a projection of the existing stage cursors and completion log.
    // A shortcut must never create a run, unlock a stage or consume a correction.
    private const string DrillHomeScript = """
  drillHome(progress,runs){
    const courses=this.drillCourses(),byId=new Map(courses.map(c=>[c.id,c]));
    const grade=this.effectiveGrade(this.curP()||{grade:1}),senior=grade>=10;
    const group=c=>c.format==='typing'?'typing':c.format==='japanese'||c.id==='k1'||c.id==='k2'?'kanji':c.format?'english':'math';
    const filter=this.state.drillFilter||'suggested';
    const filters=[['suggested','おすすめ'],['math','さんすう'],['kanji','こくご'],['english','えいご'],['typing','キー'],['all','すべて']]
      .map(([id,label])=>({
        label,aria:id==='typing'?'キーボード':label,pressed:filter===id?'true':'false',
        onClick:()=>{this.sfx('tap');this.setState({drillAsk:'',drillFilter:id});}
      }));
    const recent=[],seen=new Set();
    const add=(course,stage,resume)=>{
      if(!course||seen.has(course.id)||recent.length===2)return;
      const id=course.id,record=progress[id];
      if(!record?.stages[stage]||!this.drillStageOpen(record,stage))return;
      seen.add(id);
      recent.push({
        label:resume?(senior?'続きから':'つづきから'):(senior?'最近の練習':'さいきん'),
        title:course.title+' ・ ステージ '+(stage+1),
        onClick:()=>{
          if(this.state.screen!=='start')return;
          const current=this.readDrillProgress()[id];
          if(!this.drillStageOpen(current,stage))return;
          this.sfx('select');
          this.setState({screen:'drill-mode',drillAsk:'',drillCourseChoice:id,drillStageChoice:stage,drillPracticeChoice:false});
        }
      });
    };
    for(const c of courses){
      const record=progress[c.id];
      const stage=record.stages.findIndex((s,i)=>(s.idx||s.mistakes||s.sawText||Number.isInteger(s.againAt))&&this.drillStageOpen(record,i));
      if(stage>=0)add(c,stage,true);
      if(recent.length===2)break;
    }
    for(let i=runs.length-1;i>=0&&recent.length<2;i--){
      const r=runs[i];
      if(progress[r.course]?.stages?.[r.stage]?.runs)add(byId.get(r.course),r.stage,false);
    }
    let visible;
    if(filter==='suggested'){
      // Lead with grade-specific arithmetic and Japanese, then offer accessible
      // practice from other subjects. Older learners can revisit earlier work.
      const available=courses.filter(c=>c.grade<=grade);
      const current=available.filter(c=>c.grade===grade&&!c.format);
      const picks=new Set();
      for(const subject of ['math','kanji']){
        const match=current.find(c=>group(c)===subject);
        if(match)picks.add(match);
      }
      for(const c of current)picks.add(c);
      for(const subject of ['english','typing','kanji','math']){
        const match=available.reduce((best,c)=>group(c)===subject&&(!best||c.grade>best.grade)?c:best,null);
        if(match)picks.add(match);
      }
      visible=[...picks].slice(0,4);
    }else visible=courses.filter(c=>filter==='all'||group(c)===filter);
    return {filters,visible,recent,runCount:runs.length,hasRecent:recent.length>0,featured:filter==='suggested'?'yes':'no',
      title:grade<=3?'じゆう れんしゅう':'自由練習'};
  }
""";
}
