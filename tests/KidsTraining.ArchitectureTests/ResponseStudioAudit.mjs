import assert from 'node:assert/strict';

// Exercise the rendered buttons, text fields and Enter handlers. The learning
// plan itself has its own storage tests. Here we observe its scoring boundary.
export function auditResponseStudio(app) {
  const studio = Object.create(app);
  const records = [];
  studio.state = { screen: 'studio', studioMode: 'response', settings: studio.defaultSettings() };
  studio.setState = patch => Object.assign(studio.state, patch);
  studio.recordStudyResult = (...args) => records.push(args);
  studio.sfx = () => {};
  const state = () => studio.state.studioData;
  const view = () => studio.responseStudioView(studio.state.studioGrade);
  const nodes = node => !node || typeof node !== 'object' ? [] :
    Array.isArray(node) ? node.flatMap(nodes) : [node, ...nodes(node.children)];
  const find = id => nodes(view()).find(n => n.props?.['data-response'] === id);
  const input = () => nodes(view()).find(n => n.type === 'input');
  const click = id => {
    const button = find(id);
    assert.ok(button && !button.props.disabled, 'expected enabled response control ' + id);
    button.props.onClick();
  };
  const type = value => input().props.onChange({ target: { value } });
  const enter = (field, extra = {}) => field.props.onKeyDown({
    key: 'Enter', preventDefault() {}, stopPropagation() {}, ...extra
  });
  const text = n => !n || n.type === 'rt' ? '' : typeof n === 'string' ? n :
    Array.isArray(n) ? n.map(text).join('') : text(n.children);
  const visible = expected => assert.ok(text(view()).replace(/−/g, '-')
    .includes(text(studio.gradeText(studio.state.studioGrade, expected)).replace(/−/g, '-')), expected);
  const prompts = new Set();
  for (let grade = 1; grade <= 12; ++grade) {
    Object.assign(studio.state, {studioGrade:grade,studioData:{},settings:studio.defaultSettings()});
    const bank = studio.responseStudioBank(grade);
    assert.ok(new Set(bank.map(q => studio.curriculumUnit(q.unitId)?.subjectId)).size >= 2);
    for (const mode of ['number', 'fill', 'order']) {
      const items = bank.filter(q => q.mode === mode);
      assert.ok(items.length >= 4, grade + ' ' + mode);
      const oldStart = find(mode).props.onClick;
      click(mode);
      for (const [index,q] of items.entries()) {
        assert.ok(!prompts.has(q.prompt), q.prompt);
        prompts.add(q.prompt);
        assert.equal(studio.curriculumUnit(q.unitId)?.grade, grade, q.unitId);
        assert.ok(studio.unitStages(q.unitId).includes(q.stage), q.unitId + ' ' + q.stage);
        assert.ok(q.hint && q.why && q.hint !== q.why, q.prompt);
        assert.equal(state().at, index);
        assert.equal(state().phase, 'input');
        visible(q.prompt);
        if (q.readingTarget) {
          const prompt = nodes(view()).find(n => n.props?.id === 'kt-response-prompt');
          for (const ruby of nodes(prompt).filter(n => n.type === 'ruby')) {
            assert.ok(!text(ruby).includes(q.readingTarget) && !q.readingTarget.includes(text(ruby)),
              'the prompt must not read out the assessed word ' + q.readingTarget);
          }
        }
        assert.ok(find('submit').props.disabled);
        const before = records.length;
        if (mode === 'order') {
          assert.ok(q.answer.length >= 3);
          assert.equal(q.answer.length, new Set(q.answer).size);
          const expected = q.answer.map((_,i) => i);
          assert.notDeepEqual(state().tiles,expected);
          assert.deepEqual([...state().tiles].sort((a,b)=>a-b),expected);
          const first = find('pick-0').props.onClick;
          first(); first();
          assert.deepEqual(state().picked,[0]);
          assert.ok(find('pick-0').props.disabled);
          click('remove-0');
          assert.deepEqual(state().picked,[]);
          assert.equal(studio.responseStudioParse(q,expected.map(()=>0)),null);
          if (!index) {
            for (const i of [...expected].reverse()) click('pick-'+i);
            click('submit');
            visible(q.hint);
            click('example');
            visible(q.why);
            click('retry');
            assert.deepEqual(state().picked,[]);
          }
          for (const i of expected) click('pick-'+i);
          const submit = find('submit').props.onClick;
          submit(); submit();
        } else {
          assert.equal(input().props.value,'');
          type(mode==='number'?'1e4':'34');
          enter(input());
          assert.equal(records.length,before);
          assert.ok(find('submit').props.disabled);
          click('clear');
          if (!index) {
            type(mode==='number'?'98765':q.pad?'の':'zzz');
            const field = input();
            enter(field,{isComposing:true});
            enter(field,{nativeEvent:{isComposing:true}});
            enter(field,{keyCode:229});
            enter(field,{repeat:true});
            assert.equal(records.length,before);
            enter(field); enter(field);
            assert.equal(state().phase,'wrong');
            visible(q.hint);
            assert.ok(find('submit').props.disabled);
            click('clear');
          }
          if (index%2 && mode==='number') {
            // Japanese full-width digits, plus extra fractional zeroes.
            const decimal = q.answer + (q.answer.includes('.')?'0':'.0');
            type(decimal.replace(/[0-9.\-]/g, ch => String.fromCharCode(ch.charCodeAt(0)+65248)));
          } else if (index%2 && mode==='fill') {
            type(q.answer.toUpperCase().replace(/[ぁ-ゖ]/g,c=>String.fromCharCode(c.charCodeAt(0)+96)));
          } else {
            const keys = nodes(view()).filter(n=>n.props?.['data-response']?.startsWith('key-'));
            for (const ch of q.answer.toLowerCase().replace('-','−')) {
              const key = keys.find(k=>text(k)===ch);
              assert.ok(key,'missing on-screen key '+ch+' for '+q.prompt);
              click(key.props['data-response']);
            }
            const value = state().value;
            click('undo');
            assert.equal(state().value,value.slice(0,-1));
            type(value);
          }
          const field = input();
          enter(field); enter(field);
        }
        assert.equal(state().phase,'right', q.prompt);
        assert.equal(records.length,before+1);
        assert.deepEqual(records.at(-1),[grade,q.unitId,q.stage,index!==0]);
        visible(q.why);
        const next = find('next').props.onClick;
        next(); next(); oldStart();
        assert.equal(state().at,index+1);
      }
      assert.equal(state().phase,'finish');
      assert.equal(state().marks[0],'fixed');
      assert.ok(state().marks.slice(1).every(m=>m==='first'));
      click('restart');
      assert.equal(state().at,0);
      assert.deepEqual(state().marks,[]);
      click('menu');
    }
  }
  assert.equal(records.length,prompts.size);
  const sample={mode:'number',answer:'0.5'};
  assert.equal(studio.responseStudioParse(sample,'.50').ok,true);
  assert.equal(studio.responseStudioParse(sample,'+00.5').ok,true);
  assert.equal(studio.responseStudioParse(sample,'0.500000000000000001').ok,false);
  for (const bad of ['','-','+','1.','1+1','1e3','0x10','Infinity','4m','1 2'])
    assert.equal(studio.responseStudioParse(sample,bad),null,bad);
  Object.assign(studio.state,{studioGrade:1,studioData:{},settings:{topics:{add:false,sub:false,kazu:false,story:false}}});
  assert.equal(find('number'),undefined);
  click('fill');
  type('を');
  const stale = input();
  studio.state.screen = 'start';
  enter(stale);
  assert.equal(records.length,prompts.size);
}
