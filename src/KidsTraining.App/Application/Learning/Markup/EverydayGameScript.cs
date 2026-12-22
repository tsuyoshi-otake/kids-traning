namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // One catalogue drives the unit picker and the optional companion to a
    // question. Only the matcher sees the question. Play uses a separate task.
    private const string EverydayGameScript = """
  everydayGames(unitId){
    const game=(name,play,...skills)=>({name,play,matches:q=>skills.includes(q.skill||q.subtype)});
    switch(unitId){
      case 'japanese.g1.bun':case 'japanese.g2.bun':case 'japanese.g3.bun':
        return [game('おとどけゲーム',n=>this.deliveryGame(n),'particle-blank')];
      case 'japanese.g1.goi':case 'japanese.g2.goi':case 'japanese.g3.goi':
        return [game('おみせやさん',n=>this.shopGame(n),'counter')];
      case 'japanese.g4.language-information':case 'japanese.g5.language-information':case 'japanese.g6.language-information':
        return [game('待ち合わせゲーム',n=>this.invitationGame(n),'clarify-details','precise-wording','organize-writing')];
      case 'science.g3.rika':{
        // These skills also cover experiments with other variables.
        const car=(name,power,word)=>({name,play:n=>this.carGame(power,n),
          matches:q=>(q.skill==='force-distance'||q.skill==='fair-comparison')&&q.prompt.includes(word)});
        return [game('あかりゲーム',n=>this.lightGame(n),'electric-conductors','closed-circuit'),
          car('かぜのくるま','wind','風'),car('ゴムのくるま','rubber','ゴム')];
      }
      case 'science.g4.matter-energy':
        return [game('モーターカー',n=>this.carGame('motor',n),'motor-direction','motor-current','motor-comparison')];
      case 'science.g5.matter-energy':
        return [game('ブランコゲーム',n=>this.swingGame(n),'pendulum-time','pendulum-conditions')];
      case 'science.g6.matter-energy':
        return [game('シーソーゲーム',n=>this.seesawGame(n),'lever-balance','lever-effect')];
      case 'social.g3.shakai':
        return [game('まちたんけん',n=>this.townWalkGame('north-up',n),'map-direction','route-order'),
          game('パンのしいれ',n=>this.bakeryGame(n),'shop-sales-planning'),
          game('トマトはいたつ',n=>this.produceGame(n),'product-delivery','shop-labels')];
      case 'social.g4.local-inquiry':
        return [game('さかさま地図',n=>this.townWalkGame('south-up',n),'map-directions')];
      case 'social.g4.prefecture-services':
        return [game('エコ屋台',n=>this.reuseGame(n),'reuse-recycling','waste-prevention')];
      case 'social.g5.land-food':
        return [game('トマトはいたつ',n=>this.produceGame(n),'food-distribution')];
      case 'social.g5.industry-information':
        return [game('トマトはいたつ',n=>this.produceGame(n),'choose-transport'),
          game('パンのしいれ',n=>this.bakeryGame(n),'inventory-planning')];
      case 'social.g6.politics-constitution':
        return [game('町の予算',n=>this.townBudgetGame(n),'budget-allocation','budget-documents','public-services')];
      case 'english.g3.eigo':
      case 'english.g4.listen-speak':{
        const games=[game('くだものやさん',n=>this.picnicGame(n),'request-food','number-and-item','request-number',
            'food-word','number-word','count-and-name','ask-for-number'),
          game('ふうせんやさん',n=>this.balloonGame(n),'request-color','color-word','color-and-item','ask-preference')];
        if(unitId==='english.g4.listen-speak')games.push(game('道案内ゲーム',n=>this.townWalkGame('english',n),'directions'));
        return games;
      }
      case 'english.g5.five-domains-foundation':
        return [game('放課後のクラブ',n=>this.clubGame(n),'can-question','can-statement','can-or-cannot','follow-up-question','weekday')];
      case 'english.g6.five-domains-integration':
        return [game('放課後のクラブ',n=>this.clubGame(n),'ask-when'),
          game('英語の絵はがき',n=>this.postcardGame(n),'past-action','past-event-detail','continue-past-story','find-past-verb')];
      default:return this.secondaryGames(unitId,game);
    }
  }
""";
}
