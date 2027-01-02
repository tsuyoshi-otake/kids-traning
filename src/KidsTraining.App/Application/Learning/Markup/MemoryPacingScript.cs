namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Knowing one letter, kanji or multiplication fact says nothing about the next.
    // The daily session therefore introduces them in small groups. Reviews of missed
    // items stay with the practice queue, and levels with the progression policy.
    private const string MemoryPacingScript = """
  memoryTopic(q){
    // Their levels hold other items, not harder ones.
    return ['moji','kokugo','mul'].includes(q.topic);
  }
  memoryItem(q){
    // Facts keep their own strength, and a picture only repeats a kanji.
    return q.topic==='moji'&&q.subtype!=='kotoba'||q.topic==='kokugo'&&q.subtype!=='kanji-picture'?this.practiceCode(q):'';
  }
  metItems(stat){
    // Codes of the items asked so far. No unit has more than 210. Imported
    // progress is read defensively, and older progress has no list.
    if(!Array.isArray(stat?.met))return [];
    return [...new Set(stat.met.filter(code=>typeof code==='string'&&/^[a-z0-9]{2,16}$/.test(code)))].slice(-320);
  }
  memoryOpen(stat,q){
    // Asked again until it is remembered. That practice is no evidence for the level:
    // an item counts when it is first asked, and once more when it is remembered.
    // Otherwise the same three items would complete a level by themselves.
    const code=this.memoryItem(q);
    return !!code&&this.practiceQueue(stat).some(r=>r.skill===code);
  }
  recordMetItem(stat,q){
    const code=this.memoryItem(q);
    if(code&&!stat.met?.includes(code))stat.met=this.metItems(stat).concat(code);
  }
  memoryMet(stat,q){
    // Outside the daily session every item is available.
    return !this._progressionScope||this.metItems(stat).includes(this.memoryItem(q));
  }
  memoryRows(stat,rows,question,{every=rows,met}={}){
    // Narrow the rows of a daily question. One that was missed is open until the
    // practice queue releases it, on whichever level that was. While three are open
    // no new one joins them. Otherwise the next ones do, in the order of the rows.
    if(!this._progressionScope)return rows;
    const codes=new Map();
    const code=row=>{
      if(!codes.has(row))codes.set(row,this.practiceCode(question(row)));
      return codes.get(row);
    };
    const queued=new Set(this.practiceQueue(stat).map(r=>r.skill));
    const open=every.filter(row=>queued.has(code(row))),free=3-new Set(open.map(code)).size;
    const list=met?null:new Set(this.metItems(stat)),seen=met||(row=>list.has(code(row)));
    const known=[],fresh=[];
    for(const row of rows)if(!queued.has(code(row)))(seen(row)?known:fresh).push(row);
    const active=open.concat(fresh.slice(0,Math.max(0,free)));
    // Known ones stay in the mix, since a single success may have been a guess. A miss
    // opens them again, so they wait as well while three are open.
    return known.length&&(!active.length||free>0&&Math.random()<.25)?known:active;
  }
""";
}
