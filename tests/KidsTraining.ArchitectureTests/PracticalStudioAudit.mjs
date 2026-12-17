import assert from 'node:assert/strict';

function buttons(node) {
  if (!node || typeof node !== 'object') return [];
  return node.type === 'button' ? [node] : (node.children || []).flatMap(buttons);
}

export function auditPracticalStudio(app) {
  const test = new app.constructor();
  test.props = {};
  test.setState({ screen:'start', settings:test.defaultSettings(), muted:true });
  test.recordStudyResult = () => assert.fail('Practical exercises must stay out of the study plan');
  test.recordLearningHistory = () => assert.fail('Practical exercises must stay out of ordinary results');
  const prompts = new Set();
  const names = ['音楽', '美術', '保健体育', '技術', '家庭'];
  for (const grade of [6, 10]) {
    assert.deepEqual(test.practicalCourses(grade), []);
    assert.ok(!test.studyModes(grade).practical);
  }
  for (const grade of [7, 8, 9]) {
    const courses = test.practicalCourses(grade);
    assert.deepEqual(courses.map(c => c.name), names);
    test.openStudio('practical', grade);
    const view = () => test.practicalStudioView(grade);
    const data = () => test.state.studioData;
    const click = label => {
      const b = buttons(view()).find(n => n.props['aria-label'] === label || n.children[0] === label);
      assert.ok(b && !b.props.disabled, grade + ' ' + label);
      return b.props.onClick;
    };
    for (const course of courses) {
      assert.ok(course.items.length >= 4);
      const enter = click(course.name + 'を始める');
      enter();
      for (const [i, q] of course.items.entries()) {
        assert.ok(!prompts.has(q.prompt) && q.why && q.choices.includes(q.answer), q.prompt);
        prompts.add(q.prompt);
        assert.equal(new Set(q.choices).size, 3);
        for (const row of q.table ?? []) assert.equal(row.length, q.table[0].length);
        assert.equal(data().index, i);
        assert.equal(data().answers.length, i);
        assert.equal(data().questions[i].prompt, q.prompt);
        const choose = click(i ? q.answer : q.choices.find(v => v !== q.answer));
        choose();
        choose();
        assert.equal(data().answers.length, i + 1);
        assert.equal(buttons(view()).filter(b => b.props.disabled).length, 3);
        click(i + 1 === course.items.length ? '結果を見る' : '次の問題')();
      }
      click('間違えた1問に再挑戦')();
      assert.deepEqual(data().answers, []);
      assert.equal(data().questions.length, 1);
      assert.equal(data().questions[0].prompt, course.items[0].prompt);
      click(course.items[0].answer)();
      click('結果を見る')();
      assert.ok(!buttons(view()).some(b => String(b.children[0]).includes('間違えた')));
      click('全問に再挑戦')();
      assert.equal(data().questions.length, course.items.length);
      const stale = click(course.items[0].answer);
      click('教科を選び直す')();
      stale();
      assert.deepEqual(data(), {});
    }
  }
  assert.ok(prompts.size >= 60);
}
