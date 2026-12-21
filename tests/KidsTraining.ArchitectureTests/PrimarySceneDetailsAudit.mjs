import assert from 'node:assert/strict';

export function auditPrimarySceneDetails(Component, observe, violated) {
  const title = 'primary reading scenes show colours, weather and gestures without supplying the inference';
  try {
    observe(title);
    const app = new Component();
    app.props ||= {};
    app.state.settings = { ...app.defaultSettings(), preferSchoolGrade: true };
    const passages = app.readingPassages();
    const nodes = svg => svg?.type ? [svg, ...svg.children.flatMap(nodes)] : [];
    const picture = (svg, id) => nodes(svg).find(node => node.props['data-picture'] === id);
    const settings = svg => nodes(svg).map(node => node.props['data-setting']).filter(Boolean);
    const scene = fragment => {
      const row = passages.find(p => p.t.includes(fragment));
      assert.ok(row, fragment);
      const q = { grade: row.g, passageGrade: row.g, topic: 'dokkai', prompt: row.t + '\nもんだい： ' + row.q, answer: row.a };
      const quiz = app.problemDiagram(q, false), review = app.workedDiagram(q);
      assert.ok(!quiz.props['aria-label'].includes(row.a), row.q);
      return { quiz, review };
    };
    const ribbon = scene('青い リボン');
    const bow = picture(ribbon.quiz, 'blueRibbon');
    assert.ok(nodes(bow).some(n => n.props.fill === '#348aff'));
    assert.doesNotMatch(JSON.stringify(ribbon.quiz), /🎀|catPaper|ねこ/);
    const [yesterday, today] = ribbon.review.children.filter(n => n.type === 'svg');
    assert.ok(picture(yesterday, 'catPaper') && !picture(yesterday, 'blueRibbon'));
    assert.ok(picture(today, 'catPaper'));
    assert.deepEqual(picture(today, 'blueRibbon').children, bow.children);

    const invitation = scene('かさを まいの');
    for (const svg of [invitation.quiz, invitation.review]) {
      assert.ok(settings(svg).includes('schoolRain') && picture(svg, 'schoolHouse'));
      const pair = picture(svg, 'sharedUmbrella');
      assert.ok(picture(pair, 'friend.worry') && picture(pair, 'peer.offer'));
      assert.match(picture(pair, 'umbrella').props.transform, /rotate\(-[1-9]\d*\)/);
    }
    assert.doesNotMatch(invitation.quiz.props['aria-label'], /ぬれない|ため|したい/);

    const curtains = scene('カーテンを あける');
    assert.deepEqual(settings(curtains.review), ['dimRoom', 'room']);
    assert.ok(picture(curtains.quiz, 'curtains') && !picture(curtains.quiz, 'windowSun'));
    assert.ok(picture(curtains.review, 'windowSun') && picture(curtains.review, 'sun'));
    const picnic = scene('おべんとうの はこ');
    assert.ok(picture(picnic.quiz, 'rainWindow') && picture(picnic.quiz, 'lunchBox'));
    assert.ok(!picture(picnic.quiz, 'sun'));
    const sister = scene('妹は かぜを');
    const [cold, later] = sister.review.children.filter(n => n.type === 'svg');
    assert.ok(picture(cold, 'friend.sick') && !picture(cold, 'rainWindow'));
    assert.ok(picture(later, 'friend.sleep') && picture(later, 'rainWindow'));

    const carry = scene('「あめだよ」と あに');
    assert.ok(picture(carry.quiz, 'carriedUmbrella') && !picture(carry.quiz, 'rainWindow'));
    assert.ok(picture(carry.review, 'rainWindow'));
    const toy = scene('兄は 青い 車');
    assert.ok(!picture(toy.quiz, 'redToyCar') && picture(toy.review, 'redToyCar'));
    const line = scene('行列の うしろ');
    const raised = picture(line.quiz, 'raisedFlag');
    assert.ok(picture(raised, 'flag') && picture(raised, 'adult.wave'));
  } catch (error) {
    violated(title, error.message, error.stack);
  }
}
