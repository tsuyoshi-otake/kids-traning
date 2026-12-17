import assert from 'node:assert/strict';

function find(node, prop, value = true) {
  if (node?.props?.[prop] === value) return node;
  for (const child of Array.isArray(node) ? node : node?.children || []) {
    const result = find(child, prop, value);
    if (result) return result;
  }
  return null;
}

function auditWriting(app) {
  const passages = new Set();
  for (let grade = 1; grade <= 12; grade++) {
    app.openStudio('writing', grade);
    const lessons = app.writingStudioLessons(grade);
    assert.ok(lessons.length >= 2);
    const view = () => app.writingStudioView(grade);
    const click = (prop, value = true) => find(view(), prop, value).props.onClick();
    const input = (value, prop = 'data-writing-input') =>
      find(view(), prop).props.onChange({ currentTarget: { value } });
    for (const [index, lesson] of lessons.entries()) {
      assert.ok(!passages.has(lesson.text), lesson.title);
      passages.add(lesson.text);
      if (grade === 2) assert.match(lesson.genre, /かんさつ/);
      if (grade >= 11) {
        assert.ok(app.writingLength(lesson.text) >= 500, lesson.title);
        assert.ok(lesson.text.split('\n').length >= 4);
      }
      const count = app.writingLength(lesson.example);
      assert.ok(count >= lesson.min && count <= lesson.max, lesson.title + ' ' + count);
      assert.ok(lesson.task && lesson.check && lesson.comment);
      click('data-writing-topic', index);
      assert.equal(find(view(), 'data-writing-example'), null);
      assert.equal(find(view(), 'data-writing-input').type, 'textarea');
      input('　\n。');
      assert.ok(find(view(), 'data-writing-advance').props.disabled);
      if (grade === 2) {
        const before = find(view(), 'data-observation', 'before');
        const after = find(view(), 'data-observation', 'after');
        assert.equal(before.type, 'svg');
        assert.equal(after.type, 'svg');
        assert.notEqual(before.props['aria-label'], after.props['aria-label']);
        assert.notDeepEqual(before.children, after.children);
        for (const i of [1, 2, 5]) {
          click('data-observation-choice', i);
          assert.equal(find(view(), 'data-observation-choice', i).props['aria-pressed'], true);
        }
        click('data-observation-choice', 2);
        assert.equal(app.state.studioData.drafts[index].observed.length, 2);
        assert.equal(find(view(), 'data-writing-input').props.value, '　\n。');
        input('えの メモ', 'data-writing-memo');
        assert.equal(find(view(), 'data-writing-repair', 'は'), null);
      }
      if (grade >= 7) {
        click('data-writing-mark', 0);
        assert.equal(find(view(), 'data-writing-mark', 0).props['aria-pressed'], true);
        input('根拠のメモ', 'data-writing-memo');
      }
      if (grade === 11) {
        for (const field of ['claim', 'counter', 'reply']) input('メモ ' + field, 'data-writing-' + field);
        click('data-writing-interview', 'start');
        for (let turn = 0; turn < 3; turn++) {
          assert.ok(find(view(), 'data-writing-interview', 'next').props.disabled);
          find(view(), 'data-writing-response', turn).props.onChange({currentTarget: {value: '要点 ' + turn}});
          assert.equal(find(view(), 'data-writing-interview', 'next').props.disabled, false);
          click('data-writing-interview', 'next');
        }
        click('data-writing-interview', 'again');
        assert.equal(find(view(), 'data-writing-response', 0).props.value, '要点 0');
        assert.equal(find(view(), 'data-writing-counter').props.value, 'メモ counter');
        assert.equal(find(view(), 'data-writing-example'), null);
      }
      const first = 'わたしは　' + (index + 1) + '。';
      input(first);
      assert.ok(find(view(), 'data-writing-count', 6));
      assert.equal(find(view(), 'data-writing-example'), null);
      click('data-writing-advance');
      assert.ok(find(view(), 'data-writing-example'));
      if (grade === 2) {
        click('data-writing-repair', 'は');
        click('data-writing-repair', '。');
        assert.equal(find(view(), 'data-writing-repair', 'わ').props['aria-pressed'], false);
        assert.equal(find(view(), 'data-writing-repair', '。').props['aria-pressed'], true);
        assert.equal(find(view(), 'data-writing-memo').props.value, 'えの メモ');
      }
      assert.equal(find(view(), 'data-writing-input').props.value, first);
      const revised = first + '\nみなおしたよ。';
      input(revised);
      click('data-writing-advance');
      assert.ok(find(view(), 'data-writing-finished'));
      const draft = app.state.studioData.drafts[index];
      assert.equal(draft.first, first);
      assert.equal(draft.value, revised);
      if (grade >= 7) assert.equal(draft.memo, '根拠のメモ');
      click('data-writing-edit');
      assert.equal(find(view(), 'data-writing-input').props.value, revised);
    }
    click('data-writing-topic', 0);
    const stale = find(view(), 'data-writing-input');
    assert.match(stale.props.value, /1。/);
    app.closeStudio();
    stale.props.onChange({ currentTarget: { value: '別の画面' } });
    assert.equal(app.state.studioData, null);
  }
  assert.equal(app.writingLength('𠮟　る\n。'), 3);
  const hints = (grade, value) => app.writingFeedback(grade, app.writingStudioLessons(grade)[0], value).join('');
  assert.match(hints(2, '「きのう。'), /かぎかっこ/);
  assert.match(hints(2, 'はじめわ 小さな めでした。'), /じょし/);
  assert.doesNotMatch(hints(2, 'はじめは 小さな めでした。'), /じょし/);
  assert.match(hints(3, 'わたし'), /おわり/);
  assert.match(hints(10, '「出典のない引用」です。'), /原文/);
}

function auditReadingSkills(app) {
  const profile=app.ensureLearningProfile({name:'読解',grade:1,mastery:{}});
  app.pickDokkai(profile);
  const cues={'read-details':/まわりも/, sequence:/じゅんに/, reason:/わけを/, feeling:/かおを/, reference:/「それ」/};
  assert.ok(app._readingPassages.length>=197);
  for (const row of app._readingPassages) {
    const q={grade:row.g, topic:'dokkai', passageGrade:row.g, readingStage:row.s,
      prompt:row.t+'　もんだい： '+row.q, answer:row.a, explanation:row.e};
    const skill=app.practiceSkill(q);
    assert.ok(Object.hasOwn(cues,skill),row.q);
    assert.match(app.readingActivity(q,1).guide,cues[skill],row.q);
  }
  for (const [grade, task, skill, guide] of [
    [1, 'くつを はいた つぎに した ことは？', 'sequence', /じゅん/],
    [1, 'りすの まえに きたのは？', 'sequence', /じゅん/],
    [1, 'きる すぐ まえに する ことは？', 'sequence', /じゅん/],
    [1, 'さいごに おきた ことは？', 'sequence', /じゅん/],
    [1, 'とを しめたのは どうして？', 'reason', /わけ/],
    [2, 'あおいが ねがって いるのは？', 'feeling', /かお/],
    [2, 'ゆきが はじめに した ことは？', 'sequence', /じゅん/],
    [3, '帰りに 西口の つぎに 通るのは？', 'sequence', /じゅん/],
    [3, 'ゆなは 何の ために 字を 書きなおした？', 'reason', /わけ/],
    [3, '二つの くふうは どちらも 何の ため？', 'reason', /わけ/]
  ]) {
    const q = { topic: 'dokkai', grade, prompt: 'なぜだろう。あとで きこう。\nもんだい： ' + task };
    assert.equal(app.practiceSkill(q), skill, task);
    assert.equal(app.practiceCode(q), app.practiceCode({ ...q, prompt: task }));
    assert.match(app.readingActivity(q, 1).guide, guide, task);
  }
}

function auditSentenceAudio(app) {
  const parts = ['ゆいは「いこう。いそいで。」と いいました。', 'あめが やみ、にじが でました。'];
  const q = { topic: 'dokkai', grade: 2, prompt: parts.join('') + '\nもんだい： だれが いいましたか？' };
  const recordings = [];
  let stopped = 0;
  app.drillSpeak = (text, done, english) => {
    assert.equal(english, false);
    recordings.push({ text, done });
    return true;
  };
  app.stopDrillSpeech = () => { stopped++; };
  app.setState({ screen: 'quiz', muted: false, session: { idx: 0, questions: [q] }, learningTool: null });
  const view = () => app.learningActivityView(q);
  const play = index => find(view(), 'data-reading-voice', index).props.onClick();
  try {
    find(view(), 'aria-haspopup', 'dialog').props.onClick();
    assert.equal(recordings.length, 0);
    play('all');
    assert.equal(recordings[0].text, parts[0]);
    assert.ok(find(view(), 'aria-current', 'step'));
    recordings[0].done(true);
    assert.equal(recordings[1].text, parts[1]);
    assert.equal(app.state.learningTool.step, 2);
    play(1);
    recordings[1].done(true);
    assert.ok(app.readingVoiceOpen());
    assert.equal(app.state.learningTool.step, 1);
    play(1);
    assert.ok(stopped > 0);
    assert.ok(!app.readingVoiceOpen());
    play('all');
    const pending = recordings.at(-1), before = app.state;
    app.setState({ learningTool: null });
    app.syncStudyStudio(before);
    pending.done(true);
    assert.equal(recordings.at(-1), pending);
    assert.ok(!app._readingVoice);
    app.setState({ learningTool: { question: q, step: 0 }, muted: true });
    play(2);
    assert.match(app.state.learningTool.notice, /オフ/);
    app.setState({ muted: false });
    app.drillSpeak = () => false;
    play(2);
    assert.ok(!app._readingVoice);
    assert.match(app.state.learningTool.notice, /おとが でない/);
  } finally {
    app.stopReadingVoice();
  }
}

export function auditWritingStudio(app) {
  const probe = new app.constructor();
  probe.props ||= {};
  probe.state.screen = 'start';
  auditWriting(probe);
  auditReadingSkills(probe);
  auditSentenceAudio(probe);
}
