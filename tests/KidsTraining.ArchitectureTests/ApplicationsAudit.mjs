import assert from 'node:assert/strict';

// The complete runtime must expose the additional contexts to the same
// selector used in ordinary sessions, not only to the catalog display.
export function auditApplications(app) {
  for (const [surface,reading] of Object.entries({
    'ひし形':'ひしがた', '水てき':'すいてき', '落ち葉':'おちば', '空きかん':'あきかん',
    '後ろ':'うしろ', '指して':'さして', '目指して':'めざして'
  })) {
    const ruby = app.withFurigana(surface).find(node => node.type === 'ruby');
    assert.equal(ruby?.children.find(node => node.type === 'rt')?.children[0], reading, surface);
  }
  const totals = [419, 460, 505, 418, 416, 424, 590, 620, 620];
  for (let grade = 4; grade <= 12; grade++) {
    const units = app.curriculumCatalog().filter(u => u.grade === grade && u.questions.length);
    let varied = 0, total = 0;
    for (const u of units) {
      const prompts = new Set();
      for (const stage of app.unitStages(u)) {
        const answers = new Map();
        for (const item of app.curriculumBankPool(u, stage)) {
          assert.equal(item.stage, stage, u.id);
          assert.ok(!prompts.has(item.prompt), u.id + ' ' + item.prompt);
          prompts.add(item.prompt);
          const q = app.pickCurriculumBank(u, stage, item);
          const skill = app.practiceSkill(q);
          assert.ok(skill && q.explanation && q.prompt && q.choices.includes(q.answer), item.prompt);
          if (!answers.has(skill)) answers.set(skill, new Set());
          answers.get(skill).add(q.answer);
        }
        varied += [...answers.values()].filter(values => values.size >= 5).length;
      }
      assert.equal(prompts.size, u.questions.length, u.id);
      total += prompts.size;
    }
    assert.equal(total, totals[grade - 4], 'grade ' + grade);
    assert.ok(varied >= (grade <= 6 ? 13 : 10), 'five distinct answers for a skill in grade ' + grade);
  }
}
