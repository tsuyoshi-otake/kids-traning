namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string QuestionGameScript = """
  // The catalogue decides which skills have a game. Only the current question
  // and an ephemeral step can supply the content of a quiz game.
  questionGame(q){
    if(!this.everydayGames(q.unitId).some(item=>item.matches(q)))return null;
    const subject=q.unitId.split('.')[0];
    let build;
    if(subject==='english')build=this.englishQuestionGame;
    else if(subject==='japanese'&&q.grade<=3)build=this.primaryLanguageQuestionGame;
    else if(subject==='japanese'||subject==='integrated'||subject==='technology'&&q.skill!=='queue-simulation')
      build=this.evidenceQuestionGame;
    else if(q.grade<=6)build=this.primaryInquiryQuestionGame;
    else if(subject==='social'&&['market-mechanism','supply-demand'].includes(q.skill))build=this.marketQuestionGame;
    else build=this.secondaryStemQuestionGame;
    // A saved older prompt may no longer have a matching model. Never substitute a sample.
    const first=build.call(this,q,0);
    if(!first)return null;
    return {name:first.launcher||(q.grade<=3?'ゲームで ためす':'ゲームで試す'),
      play:step=>step===0?first:build.call(this,q,step)};
  }
  questionGameBoard(title,rows){
    const e=React.createElement;
    return e('div',{className:'kt-game-cards',role:'group','aria-label':title},
      e('strong',null,title),
      ...rows.map((row,i)=>e('div',{className:'kt-game-card',key:i},
        typeof row==='string'?this.withUnitReadings(row):row)));
  }
""";
}
