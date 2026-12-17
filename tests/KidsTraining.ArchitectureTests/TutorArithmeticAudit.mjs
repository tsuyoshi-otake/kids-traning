import assert from 'node:assert/strict';

export function auditTutorArithmetic(app) {
  const problem = (prompt, answer, grade=2) => ({grade,prompt,answer:String(answer),mode:'num'});
  const source = {...problem('12 - 4 - 4',4),a:12,b:8};
  const before = structuredClone(source);
  const plan = app.tutorArithmetic(source);
  const candyCount = (step,kind) => step.visual.children.filter(node=>node.props['data-tutor-candy']===kind).length;
  assert.deepEqual(plan.steps.map(step=>step.expected),['8','4']);
  assert.ok(!plan.steps[0].say.includes('8') && plan.steps[1].say.includes('8'));
  assert.deepEqual(plan.steps.map(step=>['kept','removed','previous'].map(kind=>candyCount(step,kind))),
    [[8,4,0],[4,4,4]],'second turn must keep the four already removed separate');
  assert.match(app.tutorMathReply(plan,0,'12 − 4 がわからない'),/10こ/);
  assert.match(app.tutorMathReply(plan,0,'４と４を先に足していい？'),/まとめて/);
  assert.match(app.tutorMathReply(plan,0,'4−4は0だから12？'),/ひだりから/);
  assert.match(app.tutorMathReply(plan,1,'また12からひくの？'),/のこった 8こ/);
  assert.match(app.tutorMathReply(plan,1,'8'),/もどさない/);
  assert.equal(app.tutorMathReply(plan,0,'おはじきだと どうなる？'),null);
  const check = app.tutorArithmetic(source,1);
  assert.equal(check.prompt,'15 − 3 − 3');
  assert.equal(check.answer,'9');
  assert.equal(check.spoken,'15 ひく 3 ひく 3');
  assert.deepEqual(source,before);

  for(const q of [
    source,problem('１２－４−４＝？',4),problem('9 - 3 - 2',4,1),problem('6 + 2 - 5',3),problem('10 − 2 ＋ 5',13),
    problem('4 + 3 + 2',9),problem('8 + 7',15,1),problem('16 - 9',7),problem('3 - 0',3),
    problem('1 - 1',0),problem('99 − 99',0),problem('82 + 17',99),
    problem('4 × 5',20),problem('81 ÷ 9',9,3),problem('3 ÷ 3',1,3)
  ]){
    const answers=new Set(),prompts=new Set();
    for(let version=0;version<=3;version++){
      const item=app.tutorArithmetic(q,version);
      assert.ok(item,q.prompt);
      assert.deepEqual(item.ops,app.tutorArithmetic(q).ops);
      assert.ok(item.steps.every(step=>step.say&&step.help&&step.visual.type==='svg'&&
        step.visual.props['aria-label']&&!/[+−×÷=]/.test(step.say)));
      let value=item.nums[0];
      for(const [i,sign] of item.ops.entries()){
        const n=item.nums[i+1];
        value=sign==='+'?value+n:sign==='−'||sign==='-'?value-n:sign==='×'?value*n:value/n;
        assert.ok(Number.isInteger(value)&&value>=0&&value<=99);
        const step=item.steps[item.steps.length-item.ops.length+i];
        assert.equal(step.expected,String(value));
        if(sign==='+'||sign==='-')assert.equal(candyCount(step,'kept')+candyCount(step,'added'),value);
      }
      assert.equal(item.answer,String(value));
      if(version===0)assert.equal(item.answer,q.answer);
      answers.add(item.answer);
      prompts.add(item.prompt);
    }
    assert.equal(answers.size,4,q.prompt);
    assert.equal(prompts.size,4,q.prompt);
  }
  for(const [prompt,answer,grade] of [
    ['12 - 4 - 4',12,2],['2 - 4 + 5',3,2],['6 - (2 - 1)',5,2],['1.5 + 0.5',2,2],
    ['2 + 2 × 3',8,2],['2 × 4',8,1],['7 ÷ 2',3,3],['9 ÷ 0',0,3],['8 ÷ 4',2,2],['□ − 4 = 3',7,2]
  ])assert.equal(app.tutorArithmetic(problem(prompt,answer,grade)),null,prompt);
  assert.equal(app.tutorArithmetic(source,4),null);
}
