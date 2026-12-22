namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string SecondaryGameScript = """
  secondaryGames(unitId,game){
    switch(unitId){
      case 'math.g7.linear-equations':
        return [game('チケットの単価',n=>this.ticketGame(false,n),'linear-unit-price','linear-two-step')];
      case 'math.g8.algebra-simultaneous-equations':
        return [game('チケットの売上',n=>this.ticketGame(true,n),'mixed-price-count','substitution','eliminate-by-addition')];
      case 'math.g9.quadratic-equations':
        return [game('花壇の設計',n=>this.gardenGame(false,n),'quadratic-rectangle','quadratic-factorization')];
      case 'math.g10.quadratic-models':
        return [game('花壇の面積最大化',n=>this.gardenGame(true,n),'quadratic-maximum-model','closed-interval-max')];
      case 'math.g11.sequences-inference':
        return [game('ライブ客席設計',n=>this.auditoriumGame(n),'arithmetic-term','arithmetic-series')];
      case 'math.g12.vectors-complex-curves':
        return [game('カヤック航路',n=>this.kayakGame(n),'vector-linear-combination')];
      case 'science.g7.light-sound-force':
        return [{name:'舞台照明',play:n=>this.mirrorGame(n),matches:q=>
          q.skill==='reflection-angle'||q.skill==='light-path'&&q.prompt.includes('鏡')}];
      case 'science.g8.electricity':
        return [game('照明回路',n=>this.eventPowerGame(false,n),'ohm-law','ohm-comparison','series-circuit','parallel-circuit')];
      case 'science.g9.motion-energy':
        return [game('ミニコースター',n=>this.coasterGame(false,n),'mechanical-energy')];
      case 'science.g10.physics-foundations':
        return [game('照明の電力量',n=>this.eventPowerGame(true,n),'electrical-energy-forward','electrical-energy-inverse')];
      case 'science.g11.physics-motion-waves':
        return [game('コースターの発射',n=>this.coasterGame(true,n),'kinetic-energy-forward','kinetic-energy-inverse')];
      case 'science.g12.physics-fields':
        return [game('カフェの給湯',n=>this.teaGame(n),'heat-capacity-forward','heat-capacity-inverse')];
      case 'math.g7.proportion-functions':
        return [game('通学ルート',n=>this.commuteGame(n),'direct-proportion-value','direct-proportion-constant')];
      case 'social.g7.geography-foundations':
        return [game('通学ルート',n=>this.commuteGame(n),'map-distances')];
      case 'social.g10.geography-foundations':
        return [{name:'通学ルート',play:n=>this.commuteGame(n),matches:q=>q.skill==='gis-overlays'&&q.prompt.includes('分の1')}];
      case 'social.g9.civics':
        return [game('レモネード市場',n=>this.festivalMarketGame(false,n),'supply-demand')];
      case 'social.g12.political-economy':
        return [{name:'需要の変化',play:n=>this.festivalMarketGame(true,n),matches:q=>
          q.skill==='market-mechanism'&&/需要|供給/.test(q.prompt)}];
      case 'japanese.g8.communication-reading-writing':case 'japanese.g9.communication-reading-writing':
      case 'integrated.g7.inquiry-project':case 'integrated.g8.inquiry-project':case 'integrated.g9.inquiry-project':
        return [game('生徒会アンケート',n=>this.surveyGame(false,n),'confirm-sample','limits-of-evidence','sampling-bias')];
      case 'japanese.g10.modern-information-expression':case 'japanese.g11.logical-argument-dialogue':
      case 'japanese.g12.expression-criticism-proposal':case 'integrated.g11.inquiry-evidence':
      case 'integrated.g12.inquiry-practice':case 'technology.g10.information-basics':
        return [game('自習室の提案',n=>this.surveyGame(true,n),'evidence-boundary','inference-validation','proposal-design',
          'sampling-bias','limit-conclusion','indicator-validity','sample-limits')];
      case 'technology.g12.information-applications':
        return [game('学食の行列',n=>this.queueGame(n),'queue-simulation')];
      case 'english.g7.five-domains-foundation':case 'english.g8.five-domains-development':
        return [game('留学生と映画へ',n=>this.exchangeGame(false,n),'meeting-details','arrival-time','invitation-response')];
      case 'english.g9.five-domains-integration':case 'english.g10.communication-1':
        return [game('変更連絡と乗換',n=>this.exchangeGame(true,n),'updated-schedule','combine-updates','notice-update')];
      case 'english.g11.communication-2':case 'english.g12.communication-3':
        return [game('英字新聞の編集',n=>this.sportsDeskGame(n),'summarize-evidence','compare-metrics')];
      default:return [];
    }
  }
""";
}
