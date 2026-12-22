import assert from 'node:assert/strict';

export function auditStoryDiagram(Component, observe, violated) {
  const title = 'word problems show matching pairs, proportional parts and completed groups';
  const random = Math.random;
  let seed = 145;
  Math.random = () => ((seed = (Math.imul(seed,1664525)+1013904223) >>> 0) / 4294967296);
  const labels = svg => svg.children.filter(n=>n.type==='text').map(n=>n.children[0]);
  const marks = (svg,key) => svg.children.filter(n=>n.props[key]!==undefined).map(n=>n.props);
  try {
    observe(title);
    const app = new Component();
    app.props ||= {};
    app.state.settings = {...app.defaultSettings(), preferSchoolGrade:true};
    const p = app.ensureLearningProfile({grade:2,name:'テスト',stars:0,xp:0,mastery:{}});
    app.setState({screen:'start',profiles:[p],profileIdx:0});
    const sample = (stage,skill,subtype) => {
      const focus = app.practiceCode({topic:'story',skill,subtype});
      return app.genFor('math.g2.story',p,stage,null,focus);
    };
    const q = sample(3,'difference');
    assert.equal(q.answer,'封筒が 9枚 おおい');
    const quiz = app.problemDiagram(q,false);
    const worked = app.workedDiagram(q);
    assert.deepEqual(quiz,app.problemDiagram({...q,answer:'非公開'},false));
    assert.doesNotMatch(labels(quiz).join('')+quiz.props['aria-label'],/9|21|どちらが/);
    const stamps = marks(quiz,'data-stamp'), envelopes = marks(quiz,'data-envelope');
    assert.equal(stamps.length,6);
    assert.equal(envelopes.length,15);
    assert.deepEqual(stamps.map(s=>s.x),envelopes.slice(0,6).map(e=>e.x));
    assert.deepEqual(marks(worked,'data-envelope').filter(e=>e['data-extra']).map(e=>e['data-envelope']),[6,7,8,9,10,11,12,13,14]);
    assert.ok(labels(worked).includes('15 − 6 ＝ 9まい'));
    for(let i=0;i<=6;i++){
      const activity=app.learningActivity(q,i);
      assert.equal(activity.visual.children.filter(n=>n.type==='line').length,i);
      assert.equal(activity.actions[1].disabled,i===6);
    }
    assert.equal(app.learningActivity(q,7),null);

    // When the second class is larger than the first, b/a would produce a
    // negative remainder width and reveal the first quantity as the whole.
    const join=sample(1,undefined,'story-join');
    const strip={...join,visual:{a:12,b:34,unit:'人'},answer:'46'};
    const before=app.problemDiagram(strip,false);
    const bars=before.children.filter(n=>n.type==='rect').map(n=>n.props.width);
    assert.ok(bars[0]>0 && bars[1]>0 && Math.abs(bars[0]/bars[1]-12/34)<1e-8);
    assert.deepEqual(labels(before),['ぜんぶ ？人','12人','34人']);
    assert.equal(labels(app.workedDiagram(strip))[0],'ぜんぶ 46人');
    const reverse=sample(4,undefined,'story-reverse');
    const [first,last]=reverse.tapeParts;
    assert.ok(labels(app.workedDiagram(reverse)).includes(first+' ＋ '+last+' ＝ '+reverse.answer));
    assert.ok(labels(app.learningActivity(reverse,0).visual).includes('ぜんぶ □'));
    const testGroup=(subtype,visual)=>({grade:3,topic:'story',subtype,visual});
    const share=testGroup('story-share-after',{a:25,b:4,c:3});
    assert.ok(labels(app.workedDiagram(share)).includes('25 − 4 ＝ 21、21 ÷ 3 ＝ 7'));
    const boats=testGroup('story-remainder-round-up',{a:15,b:7});
    assert.equal(app.workedDiagram(boats).children.filter(n=>n.type==='circle').length,21);
    assert.equal(app.storyDiagram(testGroup('story-product-left',{a:900,b:9,c:1}),false),null);
  } catch(error) {
    violated(title,error.message,error.stack);
  } finally {
    Math.random=random;
  }
}
