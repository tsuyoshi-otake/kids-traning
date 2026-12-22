import assert from 'node:assert/strict';

const nodes = x => Array.isArray(x) ? x.flatMap(nodes) : x?.type ? [x, ...nodes(x.children)] : [];
const text = x => Array.isArray(x) ? x.map(text).join('') :
  x?.type === 'rt' ? '' : x?.type === 'sup' ? ({2:'²',3:'³'})[text(x.children)] :
  x?.type ? text(x.children) : String(x ?? '');
const units = tree => nodes(tree).filter(n => n.type === 'ruby' && n.props.className === 'kt-unit-reading')
  .map(n => [text(n), text(n.children.find(child => child.type === 'rt').children)]);

export function auditUnitRuby(Component, observe, violated) {
  const check = (title, run) => {
    const label = 'measurement readings: ' + title;
    observe(label);
    try { run(new Component()); } catch (error) { violated(label, error.message, error.stack); }
  };
  const cm = ['cm','センチメートル'], mm = ['mm','ミリメートル'];
  check('the question, choices and feedback keep the original values', app => {
    const q = {grade:2,topic:'measure',prompt:'46mm は 何cm何mm？',answer:'4cm6mm',
      choices:['4cm6mm','5cm6mm','4cm','46cm'],explanation:'46mm = 4cm6mm。'};
    const before = structuredClone(q);
    const prompt = app.promptRich(q);
    assert.equal(text(prompt), app.measurePrompt(q));
    assert.deepEqual(units(prompt), [mm,cm,mm]);
    assert.equal(app.withFurigana(prompt), prompt);
    for (const [i, choice] of q.choices.entries()) {
      const result = app.questionChoiceRich(q,i,choice,false);
      assert.equal(text(result), choice);
      assert.deepEqual(units(result), i < 2 ? [cm,mm] : [cm]);
    }
    assert.deepEqual(units(app.questionRich(q,'answer',q.answer)), [cm,mm]);
    assert.deepEqual(units(app.explanationRich(q)), [mm,cm,mm]);
    assert.deepEqual(units(app.withRichText('**5cm** と 3 mm')), [cm,mm]);
    assert.deepEqual(q,before);
  });
  check('length, capacity, mass and powers are read as complete units', app => {
    const measures = [['km','キロメートル'],['m','メートル'],cm,mm,['kg','キログラム'],['g','グラム'],
      ['mg','ミリグラム'],['L','リットル'],['dL','デシリットル'],['mL','ミリリットル']];
    for (const pair of measures) {
      const [symbol,reading] = pair;
      const q = {grade:3,topic:'measure',prompt:'たんいは？',answer:symbol};
      assert.deepEqual(units(app.questionChoiceRich(q,0,symbol,false)), [pair]);
      assert.deepEqual(units(app.questionRich(q,'answer',symbol)), [pair]);
      assert.deepEqual(units(app.withFurigana('3'+symbol+' と 何'+symbol+'？')), [pair,pair]);
      assert.equal(app.primarySpokenText(q,'3'+symbol),'3'+reading);
      assert.deepEqual(units(app.withUnitReadings('＋ 1'+symbol)), [pair]);
    }
    const source = '長さ 1km200m、面積 20cm²、体積 0.5m³。';
    assert.deepEqual(units(app.withFurigana('2m=200cm。なんg？')), [measures[1],cm,measures[5]]);
    for (const grade of [4,8,10]) {
      const result = app.gradeText(grade,source);
      assert.equal(text(result),source);
      assert.deepEqual(units(result), [measures[0],measures[1],['cm²','へいほうセンチメートル'],['m³','りっぽうメートル']]);
    }
  });
  check('ruler and tape labels use smaller readings above the same marks', app => {
    const q={topic:'measure',grade:2,subtype:'length-story',prompt:'長さ 13cm の テープから 10cm9mm 切りとると、のこりは 何cm何mm？',
      visual:{whole:'13cm',first:'10cm9mm',fraction:109/130}};
    const verify=(diagram,value,reading)=>{
      const labels=nodes(diagram).filter(n=>n.type==='text');
      const base=labels.find(n=>text(n)===value);
      assert.ok(base,value);
      const rt=labels.find(n=>text(n)===reading&&base.props.x===n.props.x&&base.props.y>n.props.y);
      assert.ok(rt&&rt.props.fontSize<base.props.fontSize,reading);
    };
    verify(app.problemDiagram(q,false),'10cm',cm[1]);
    verify(app.problemDiagram(q,false),'9mm',mm[1]);
    verify(app.lengthActivity(q,1).visual,'1mm',mm[1]);
  });
  check('letters, variables, compound rates and assessed readings stay unannotated', app => {
    for (const sample of ["I'm from London.",'summer','mmHg','Cmg','m(m+1)(2m+1)','m=5','g(x)','80km/h','W/m²','x²']) {
      assert.deepEqual(units(app.withFurigana(sample)), [], sample);
    }
    assert.deepEqual(units(app.questionChoiceRich({grade:2,topic:'moji'},0,'L',false)), []);
    const target = {grade:2,topic:'goi',prompt:'「cm」は どう よむ？',readingTarget:'cm',answer:'センチメートル'};
    assert.deepEqual(units(app.promptRich(target)), []);
    assert.deepEqual(units(app.promptRich({...target,display:{prompt:'**cm**'}})), []);
  });
}
