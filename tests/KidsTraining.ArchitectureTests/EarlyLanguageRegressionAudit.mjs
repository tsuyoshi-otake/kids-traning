import assert from 'node:assert/strict';

function spoken(value) {
  if (Array.isArray(value)) return value.map(spoken).join('');
  if (value?.type === 'ruby') return spoken(value.children.find(node => node?.type === 'rt'));
  if (value?.children) return spoken(value.children);
  return String(value ?? '');
}

export function auditEarlyLanguageRegression(app) {
  // Use the same contexts as the cards. An isolated 空 or 足 has a different reading.
  const learner = app.ensureLearningProfile({ grade: 1, name: 'テスト', mastery: {}, xp: 0, stars: 0 });
  app.pickDokkai(learner);
  const passage = (grade, stage, phrase) => {
    const records = app._readingPassages.filter(row => row.g === grade && row.s === stage && row.t.includes(phrase));
    assert.equal(records.length, 1, phrase);
    const [item] = records;
    return {
      topic: 'dokkai', grade, passageGrade: grade, prompt: item.t + '\nもんだい： ' + item.q,
      choices: [item.a, ...item.c], explanation: item.e
    };
  };
  const choiceReadings = q => q.choices.map((text, index) => spoken(app.questionChoiceRich(q, index, text)));
  const trip = passage(2, 5, 'えん足');
  assert.match(spoken(app.promptRich(trip)), /えんそく/);
  assert.match(spoken(app.explanationRich(trip)), /えんそく/);
  assert.ok(choiceReadings(trip).some(text => text.startsWith('えんそく')));
  const cups = passage(3, 4, '空の コップ');
  assert.match(spoken(app.promptRich(cups)), /からの コップ/);
  assert.ok(choiceReadings(cups).includes('からの コップ'));
  const snow = passage(3, 5, '木の 下の 雪');
  assert.match(spoken(app.explanationRich(snow)), /きの したが/);

  for (const [text, reading] of [
    ['足を あげる', 'あしを あげる'], ['空の色', 'そらのいろ'], ['空のコップ', 'からのコップ'],
    ['地図の上が', 'ちずのうえが'], ['地図の 上が', 'ちずの うえが'],
    ['さか上がり', 'さかあがり'], ['気温の上がり方', 'きおんのあがりかた'],
    ['気温が下がる', 'きおんがさがる'], ['気温の下がり方', 'きおんのさがりかた']
  ]) assert.equal(spoken(app.withFurigana(text)), reading, text);

  for (const [answer, sound] of [['は', 'わ'], ['を', 'お'], ['へ', 'え']]) {
    const focus = app.practiceCode({ topic: 'bun', subtype: 'particle-blank', answer });
    const q = app.pickBun({ ...learner, _practiceFocus: focus });
    assert.equal(q.answer, answer);
    assert.ok(q.choices.includes(sound));
    const [source, task] = q.prompt.split('\n');
    assert.ok(task.includes('「' + sound + '」と よむ'), task);
    const sentence = source.replace('（　）', answer);
    const trial = app.punctuationActivity(q, q.choices.indexOf(answer) + 1);
    assert.ok(spoken(trial.visual).includes(spoken(app.withFurigana(sentence))), source);
    assert.ok(q.explanation.endsWith(sentence));
  }

  // The cry itself can be written in several ways. The task must request
  // a literal kana conversion, including the long-vowel marks.
  const probe = Object.create(app);
  probe.effectiveGrade = () => 2;
  probe.topicStage = () => 2;
  probe.practiceVariant = (_, builders) => builders.map(make => make());
  const examples = Array.from({ length: 10 }, (_, index) => {
    probe.rand = (min, max) => Math.min(min + index, max);
    return probe.pickBun(learner);
  }).flat();
  const cry = examples.find(q => q.answer === 'ニャーニャー');
  assert.ok(cry.choices.includes('ニャアニャア'));
  assert.match(cry.prompt, /カタカナ.*「ー」は そのまま/);
  assert.match(examples.find(q => q.answer === 'にゃーにゃー').prompt, /どうぶつの なきごえ/);
}
