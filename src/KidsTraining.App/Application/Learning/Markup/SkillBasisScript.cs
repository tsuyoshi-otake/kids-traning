namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Which kinds of question another kind is built on. In most units a lower
    // level is another topic, so a level number alone never says that. Kinds
    // without an entry have no basis in their unit, which is a valid answer.
    private const string SkillBasisScript = """
  // All rows, or the kinds below one kind, nearest first. In grades 1 to 3 the
  // rows belong to the topic, from grade 4 to the unit.
  skillBases(unit,kind){
    const all=this._skillBases||(this._skillBases={
      add:{'two-steps':['regroup'],'type-missing-add':['regroup','plain'],'type-tens-add-100':['regroup'],'type-round-ten':['regroup'],
        'operation-＋':['regroup'],'type-paren-add':['regroup'],'type-hundreds-add':['type-tens-add-100','regroup'],
        'type-hundreds-tens-add':['type-tens-add-100','regroup'],'type-thousands-add':['type-tens-add-100','regroup']},
      sub:{'two-steps':['regroup'],'type-missing-sub':['regroup','plain'],'type-tens-sub-100':['plain'],
        'type-hundreds-tens-sub':['type-tens-sub-100','regroup'],'type-hundreds-sub':['type-tens-sub-100','plain'],
        'type-thousands-sub':['type-tens-sub-100','plain']},
      hissan:{'column-three-add':['column-+'],'type-check':['column-+','column--']},
      div:{remainder:['share','group'],'type-div-tens':['share']},
      order:{parentheses:['type-paren-add'],'type-paren-story':['parentheses'],'type-expr-cmp':['compare']},
      groups:{'type-times-of':['group-total']},
      story:{'type-story-two-changes':['remaining','total'],difference:['remaining'],'type-story-shortage':['remaining'],
        'type-story-find-start':['tape','remaining'],'type-story-find-change':['tape','remaining'],'type-story-find-used':['tape','remaining'],
        'type-story-reverse':['tape'],'type-story-reverse-changes':['type-story-find-start','tape'],'type-story-group':['total'],
        'type-story-change-money':['remaining','total'],'type-story-compare':['total'],'type-story-inverse-compare':['difference','remaining']},
      clock:{'five-minutes':['hour'],minute:['five-minutes'],'type-elapsed-cross-hour':['type-elapsed-minutes','time-units'],
        'type-hour-minute-convert':['time-units'],'type-minute-second-convert':['time-units'],'type-minutes-before':['minutes-after','time-units']},
      measure:{'type-mm-cmmm':['length'],'type-cmmm-add':['length'],'type-cmmm-sub':['length'],'type-cm-mcm':['length'],
        'type-mcm-add':['length'],'type-mcm-sub':['length'],'type-length-to-meter':['length'],'type-length-story':['length'],
        'type-length-compare-mm':['length'],'type-distance-left':['length'],'type-distance-return':['length'],
        'type-capacity-fill':['capacity'],'type-dl-ldl':['capacity'],'type-dl-ml':['capacity'],'type-l-ml':['capacity'],
        'type-ml-ldl':['capacity'],'type-ldl-mixed':['capacity'],'type-mass-net':['mass'],'type-mass-room':['mass']},
      chart:{'type-chart-total':['chart-read'],'chart-compare':['chart-read']},
      frac:{'type-frac-quantity':['fraction-parts'],'diagram-sum':['fraction-parts'],'diagram-difference':['diagram-sum','fraction-parts'],
        'decimal-+':['decimal-tenths'],'decimal-−':['decimal-tenths']},
      shape:{'shape-join':['shape-triangle','shape-square'],'type-box-edges':['shape-edges'],'type-box-build':['shape-edges','shape-vertices'],
        'type-shape-cut':['shape-rightTriangle'],'type-rect-perimeter':['type-shape-side-lengths'],'type-shape-right-angles':['shape-rightAngle'],
        'type-triangle-missing-side':['type-triangle-perimeter','type-triangle-lengths'],'type-triangle-perimeter':['type-triangle-lengths']},
      kazu:{'type-number-line-big':['type-number-line'],'type-compare-4digit':['compare'],'type-make-10000':['type-make-1000'],
        'type-kanji-num-4':['type-kanji-num'],'type-place-4digit':['place-value'],'type-hundreds-count':['place-value'],
        'type-digit-place':['place-value'],sequence:['type-number-sequence'],parts:['count'],'type-number-compose':['count']},
      soroban:{'type-soroban-place':['type-soroban-read'],'type-soroban-add':['type-soroban-place','type-soroban-read'],
        'type-soroban-subtract':['type-soroban-place','type-soroban-read']},
      eigo:{'reply-ability':['say-can'],'reply-preference':['say-like'],'reply-age':['number-word'],'ask-from-answer':['ask-profile'],
        'color-and-item':['color-word'],'number-and-item':['number-word']},

      'math.g4.relations-data':{'figure-line-4':['line-chart-scale'],'line-chart-change':['line-chart-scale']},
      'math.g5.number-calculation':{'diagram-sum':['least-common-multiple'],'diagram-difference':['least-common-multiple']},
      'math.g5.geometry-measurement':{'angle-sum':['diagram-triangulate']},
      'math.g5.rate-statistics':{'percent-whole':['percent-part'],'percent-rate':['percent-part'],'pie-chart-angle':['percent-part'],'mean-to-total':['mean-value']},
      'math.g6.fraction-expression':{'diagram-quotient':['diagram-product'],'fraction-price':['diagram-product'],'fraction-remaining':['diagram-product'],
        'divide-by-reciprocal':['diagram-quotient'],'fraction-unit-price':['diagram-quotient']},
      'math.g6.geometry-measurement':{'diagram-cylinderVolume':['diagram-circle']},
      'math.g6.ratio-data':{'figure-bar-4':['figure-bar-3']},
      'japanese.g6.keigo-vocabulary':{'avoid-double-honorific':['honorific-verbs','honorific-pattern'],'match-keigo-actors':['honorific-verbs','humble-verbs']},

      'math.g7.signed-numbers-expressions':{'substitute-negative-square':['signed-product'],'distribute-negative-factor':['signed-product']},
      'math.g7.linear-equations':{'linear-two-step':['linear-offset','linear-divide'],'linear-parentheses':['linear-divide','linear-offset'],
        'linear-both-sides':['linear-offset','linear-divide'],'linear-common-denominator':['linear-two-step','linear-divide'],
        'linear-unit-price':['linear-two-step'],'linear-fraction-offset':['linear-offset']},
      'math.g7.proportion-functions':{'direct-proportion-constant':['direct-proportion-value'],'inverse-proportion-scaling':['inverse-proportion-value'],
        'figure-line-5':['figure-line-1']},
      'math.g8.algebra-simultaneous-equations':{'scale-and-eliminate':['eliminate-by-addition'],'mixed-price-count':['eliminate-by-addition'],
        'distribute-two-groups':['combine-like-terms']},
      'math.g8.linear-functions':{'slope-from-points':['identify-slope'],'linear-change':['identify-slope'],'intercept-from-point':['linear-substitution','read-intercept'],
        'line-intersection':['linear-substitution'],'line-from-parameters':['identify-slope','read-intercept']},
      'math.g8.congruence-proof':{'isosceles-base-angles':['triangle-angle-sum'],'isosceles-exterior-angle':['isosceles-base-angles','triangle-angle-sum']},
      'math.g8.probability-distribution':{'figure-box-5':['data-range'],'dice-sum-outcomes':['count-die-outcomes']},
      'math.g9.expansion-roots':{'factor-by-sum-product':['expand-binomials']},
      'math.g9.quadratic-equations':{'quadratic-factorization':['zero-product'],'shifted-square-roots':['quadratic-square-roots'],
        'quadratic-rectangle':['quadratic-factorization'],'complete-square':['shifted-square-roots']},
      'math.g9.quadratic-functions':{'quadratic-rate':['quadratic-substitution'],'quadratic-coefficient':['quadratic-substitution'],
        'quadratic-minimum':['quadratic-substitution'],'parabola-line-intersection':['quadratic-substitution'],'figure-quadratic-3':['figure-quadratic-1']},
      'math.g9.similarity-circle-sampling':{'pythagorean-leg':['pythagorean-hypotenuse'],'similar-area-ratio':['similar-side-length'],
        'similar-volume-ratio':['similar-side-length']},

      'math.g10.quadratic-models':{'closed-interval-max':['quadratic-value','vertex-shift'],'restricted-minimum':['quadratic-value','vertex-shift'],
        'quadratic-open-interval':['quadratic-factor-roots'],'quadratic-maximum-model':['complete-square'],'tangent-level':['complete-square']},
      'math.g10.trigonometry-geometry':{'slope-height':['sine-lengths'],'area-included-angle':['sine-lengths']},
      'math.g10.statistics-counting-probability':{'population-variance':['group-mean']},
      'math.g11.polynomials-complex':{'remainder-theorem':['polynomial-division'],'factor-theorem':['polynomial-division']},
      'math.g11.coordinates-trigonometry':{'line-circle-tangent':['coordinate-distance']},
      'math.g11.exponential-calculus':{'cubic-extremum':['polynomial-derivative'],'stationary-parameter':['polynomial-derivative']},
      'math.g11.sequences-inference':{'affine-recurrence':['geometric-term']},
      'math.g12.differentiation-applications':{'derivative-root':['derivative-composition'],'logarithmic-minimum':['natural-log-derivative'],
        'harmonic-acceleration':['second-derivative-cosine']},
      'math.g12.vectors-complex-curves':{'normal-vector-plane':['vector-dot']}
    });
    if(!unit)return all;
    return all[unit.grade<=3?unit.topicId:unit.id]?.[kind]||[];
  }
  // The nearest lower level that asks this kind, or else one it is built on.
  easierKind(p,q,unit,stage){
    const kind=this.practiceSkill(q);
    if(!kind||q.topic==='keyboard'||this.memoryTopic(q))return null;
    const below=this.unitStages(unit).filter(s=>s<stage).reverse();
    for(const name of [kind,...this.skillBases(unit,kind)]){
      const skill=this.questionFingerprint(unit.topicId+'|'+name);
      for(const s of below)if(this.questionOfKind(p,unit,s,skill))return {stage:s,skill};
    }
    return null;
  }
  questionOfKind(p,unit,stage,skill,tries=60){
    const pool=unit.generatorKey==='curriculum-bank'?this.curriculumBankPool(unit,stage):null;
    for(let i=0;i<(pool?pool.length:tries);i++){
      const q=this.genFor(unit.id,p,stage,pool?.[i],skill);
      if(this.practiceCode(q)===skill)return q;
    }
    return null;
  }
  // The step back that is still open, or null at the earned level.
  supportStep(stat,unit){
    const step=this.validSupport(stat?.support);
    return step&&!stat.retentionStartedAt&&this.unitStages(unit).includes(step.stage)&&
      step.stage<this.canonicalUnitStage(unit,this.statStage(stat))?step:null;
  }
  validSupport(step){
    return step&&Number.isInteger(step.stage)&&step.stage>=1&&step.stage<=5&&
      typeof step.skill==='string'&&/^[a-z0-9]{2,16}$/.test(step.skill)?{stage:step.stage,skill:step.skill}:null;
  }
""";
}
