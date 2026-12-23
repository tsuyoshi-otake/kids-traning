import assert from 'node:assert/strict';

const text = n => Array.isArray(n) ? n.map(text).join('') :
  n?.type ? n.type==='rt' ? '' : text(n.children) : String(n??'');

export function auditPrimaryInquiryQuestionGame(Component,observe,violated) {
  const check='question games: primary science and social studies follow the supplied experiment or town';
  try {
    const app=new Component();
    app.props ||= {};
    app.state.settings={...app.defaultSettings(),preferSchoolGrade:true};
    const questions=[];
    const profile=app.ensureLearningProfile({grade:3,name:'点検',stars:0,xp:0,mastery:{}});
    app.setState({profiles:[profile],profileIdx:0,screen:'start'});
    app.pickRika(profile);
    app.pickShakai(profile);
    for(const unit of app.curriculumCatalog()){
      if(unit.grade>6||!['science','social'].includes(unit.subjectId))continue;
      const games=app.everydayGames(unit.id);
      if(!games.length)continue;
      const source=unit.grade===3?(unit.topicId==='rika'?app._rikaStages:app._shakaiStages).flat().map(make=>make()):
        unit.questions.map(item=>({...item,choices:[item.answer,...item.distractors]}));
      for(const item of source){
        const q={...item,grade:unit.grade,unitId:unit.id,topic:unit.topicId};
        if(!games.some(g=>g.matches(q)))continue;
        questions.push(q);
        const game=app.questionGame(q),before=structuredClone(q);
        assert.ok(game,q.prompt);
        const seen=new Set([0]);
        for(const step of seen){
          const model=game.play(step),tag=q.prompt+' @ '+step;
          assert.ok(model?.title&&model.guide&&model.visual,tag);
          assert.doesNotMatch(JSON.stringify(model),/NaN|undefined|Infinity/,tag);
          const actions=model.actions.filter(a=>!a.disabled&&a.step!==step);
          assert.ok(actions.length,tag);
          // Two buttons with one name are two readings of the same condition.
          const labels=model.actions.map(a=>a.label);
          assert.equal(new Set(labels).size,labels.length,tag+' '+labels);
          for(const action of actions){
            assert.ok(action.label&&Number.isInteger(action.step)&&action.step>=0&&action.step<128,tag);
            seen.add(action.step);
          }
        }
        assert.deepEqual(before,q);
        observe(check);
      }
    }
    assert.ok(questions.length>=80,'missing questions '+questions.length);
    const play=(phrase,...labels)=>{
      const q=questions.find(q=>q.prompt.includes(phrase));
      assert.ok(q,phrase);
      const game=app.questionGame(q);
      let m=game.play(0);
      for(const label of labels){
        const action=m.actions.find(a=>a.label===label&&!a.disabled);
        assert.ok(action,phrase+' '+label);
        m=game.play(action.step);
      }
      return m.visual.props['aria-label']+' '+text(m.visual);
    };
    assert.match(play('てつを はさむ','てつを はさむ'),/ついた/);
    assert.match(play('てつを はさむ','かみを はさむ'),/つかない/);
    assert.match(play('弱い 風では','弱い 風','強い 風'),/2m.*5m/);
    assert.match(play('アでは5秒','ア　5秒で20回','イ　10秒で30回'),/1秒あたり4回.*1秒あたり3回/);
    assert.match(play('20往復で30秒','右へふる','左へもどる'),/1往復.*1\.5秒/);
    const sound=play('アは12秒で8往復','ア','イ');
    assert.match(sound,/12秒 ÷ 8往復 ＝ 1\.5秒.*10秒 ÷ 5往復 ＝ 2秒/);
    const vans=play('2台にまとめた','別々に運ぶ','まとめる');
    assert.match(vans,/別々に運ぶ　3台.*まとめる　2台/);
    assert.doesNotMatch(vans,/1台/);
    assert.match(play('右は6目もり','左にかける','右にかける'),/3 × 2 ＝ 6.*1 × 6 ＝ 6/);
    assert.match(play('あいだに 郵便局','すすむ'),/郵便局/);
    assert.match(play('上は南','矢印を置く'),/矢印は下/);
    assert.match(play('牛乳を運ぶ','出発から店まで'),/4時間/);
    assert.match(play('午後に15個','午前に20個受け取る','午後に15個売る','1個取りよせる'),/今ある数　6個/);
    assert.match(play('あきびん','洗う','飲み物を入れる'),/同じびん/);
    assert.match(play('ベンチの交換','1台交換する','1台交換する'),/残り 27万円/);
    assert.match(play('合計を守る','公園を52万円に'),/図書館 38万円/);
  }catch(error){violated(check,error.message,error.stack);}
}
