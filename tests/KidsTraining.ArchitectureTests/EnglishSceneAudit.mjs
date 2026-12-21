import assert from 'node:assert/strict';

export function auditEnglishScene(Component, observe, violated) {
  const app = new Component();
  app.props ||= {};
  app.state.settings = {...app.defaultSettings(), preferSchoolGrade:true};
  const check = (name, run) => {
    const label = 'English scene: ' + name;
    observe(label);
    try { run(); } catch (error) { violated(label, error.message, error.stack); }
  };
  const checkImage = (image, kind) => {
    assert.equal(image?.type, 'svg');
    assert.equal(image.props['data-diagram'], kind);
    assert.ok(image.props['aria-label']);
    assert.doesNotMatch(JSON.stringify(image), /undefined|NaN|Infinity/);
  };
  const cardCount = image => image.children.filter(c=>c.props['data-card']!==undefined).length;
  const verify = (q,kind) => {
    const quiz=app.problemDiagram(q,false), solved=app.workedDiagram(q);
    checkImage(quiz, kind);
    checkImage(solved, kind);
    assert.deepEqual(quiz,app.problemDiagram({...q,answer:'hidden'},false));
    assert.notDeepEqual(quiz,solved,q.prompt);
    return {quiz,solved};
  };
  check('both directions of a word exercise, without singling out a translation', () => {
    const q={topic:'eigo',grade:3,skill:'animal-word',prompt:'英語「dog」の いみは？',
      choices:['とり','さかな','いぬ','ねこ'],answer:'いぬ'};
    const {quiz,solved}=verify(q,'english-cards');
    assert.equal(cardCount(quiz),4);
    assert.equal(quiz.props['aria-label'],q.choices.join('、'));
    assert.equal(cardCount(solved),1);
    assert.equal(solved.props['aria-label'],'dog　いぬ');
    const cards=[0,1,2,3].map(step=>app.englishSceneActivity(q,step));
    assert.equal(new Set(cards.map(m=>JSON.stringify(m.visual))).size,4);
    assert.ok(cards.every(m=>cardCount(m.visual)===4));
    assert.equal(app.englishSceneActivity(q,4),null);
    const japanese=verify({...q,answer:'dog',choices:['bird','fish','dog','cat'],prompt:'「いぬ」を 英語で いうと？'},'english-cards');
    assert.equal(japanese.quiz.props['aria-label'],'いぬ');
    assert.deepEqual(japanese.solved,solved);
  });
  check('picture prompts preserve counts, speech preserves speaker and question', () => {
    for(const [word,count] of [['いぬが 2ひき',2],['ねこが 3びき',3],['机に ペンが 4本',4]]){
      const q={topic:'eigo',grade:3,skill:'number-and-item',prompt:word,answer:'response'};
      const {quiz,solved}=verify(q,'english-cards');
      assert.equal(cardCount(quiz),count);
      assert.equal(cardCount(solved),count);
    }
    const q={topic:'eigo',grade:3,skill:'reply-detail',prompt:'しつもん「How are you?」に あう こたえは？',answer:'I am fine.'};
    const {quiz,solved}=verify(q,'english-talk');
    assert.match(quiz.props['aria-label'],/How are you\?/);
    assert.ok(!JSON.stringify(quiz).includes(q.answer));
    assert.ok(solved.props['aria-label'].includes(q.answer));
    assert.notDeepEqual(app.learningActivity(q,0).visual,app.learningActivity(q,1).visual);
    assert.equal(app.learningActivity(q,2),null);
    const reverse={...q,skill:'ask-from-answer',prompt:'友だちが I like red. と こたえました。',answer:'What color do you like?'};
    assert.match(verify(reverse,'english-talk').solved.props['aria-label'],/What color do you like\?.+I like red\./);
    assert.equal(app.englishSceneDiagram({...q,skill:'read-location'},false),null);
  });
  check('all year-four speaking tasks have a picture with no written English answer',()=>{
    const unit=app.curriculumCatalog().find(u=>u.grade===4&&u.topicId==='eigo');
    assert.ok(unit.questions.length>=32);
    // Do not consume any draws from the main generated-question audit.
    for(const item of unit.questions){
      const q={...item,topic:'eigo',grade:4};
      const {quiz}=verify(q,q.skill==='count-and-name'?'english-cards':'english-talk');
      assert.ok(!quiz.props['aria-label'].includes(q.answer),q.prompt);
    }
  });
  check('standalone talk and word courses, including audio-only protection',()=>{
    for(const course of app.drillLanguageCourses().filter(c=>['picture','listen','spell','talk'].includes(c.id))){
      const bank=app.buildDrillLanguageBank(course);
      assert.equal(bank.length,100);
      for(const q of bank){
        const d={id:course.id,hint:'hint'};
        const model=app.drillEnglishScene(d,q,false);
        if(course.id!=='talk')assert.equal(model,null);
        else checkImage(model.diagram,'english-talk');
        checkImage(app.drillEnglishScene(d,q,true)?.diagram,course.id==='talk'?'english-talk':'english-cards');
      }
    }
  });
}
