import assert from 'node:assert/strict';

// Check complete chants independently of the production pronunciation rules.
const cues = [
  'いんいちが いんにが いんさんが いんしが いんごが いんろくが いんしちが いんはちが いんくが',
  'にいちが ににんが にさんが にしが にご にろく にしち にはち にく',
  'さんいちが さんにが さざんが さんし さんご さぶろく さんしち さんぱ さんく',
  'しいちが しにが しさん しし しご しろく ししち しは しく',
  'ごいちが ごに ごさん ごし ごご ごろく ごしち ごは ごっく',
  'ろくいちが ろくに ろくさん ろくし ろくご ろくろく ろくしち ろくは ろっく',
  'しちいちが しちに しちさん しちし しちご しちろく しちしち しちは しちく',
  'はちいちが はちに はちさん はちし はちご はちろく はちしち はっぱ はっく',
  'くいちが くに くさん くし くご くろく くしち くは くく',
].map(row => row.split(' '));
const products = {
  1:'いち',2:'に',3:'さん',4:'し',5:'ご',6:'ろく',7:'しち',8:'はち',9:'く',
  10:'じゅう',12:'じゅうに',14:'じゅうし',15:'じゅうご',16:'じゅうろく',18:'じゅうはち',
  20:'にじゅう',21:'にじゅういち',24:'にじゅうし',25:'にじゅうご',27:'にじゅうしち',28:'にじゅうはち',
  30:'さんじゅう',32:'さんじゅうに',35:'さんじゅうご',36:'さんじゅうろく',
  40:'しじゅう',42:'しじゅうに',45:'しじゅうご',48:'しじゅうはち',49:'しじゅうく',
  54:'ごじゅうし',56:'ごじゅうろく',63:'ろくじゅうさん',64:'ろくじゅうし',72:'しちじゅうに',81:'はちじゅういち',
};

export function expectedKuku(text) {
  const [a, b] = text.split(' × ').map(Number);
  return cues[a - 1][b - 1] + products[a * b];
}

export function auditDrillKuku(app) {
  const saved = {window:globalThis.window, KtAndroid:globalThis.KtAndroid,
    setTimeout:globalThis.setTimeout, clearTimeout:globalThis.clearTimeout};
  const clips = [], timers = new Map();
  let id = 0, accepts = true;
  globalThis.window = {};
  globalThis.KtAndroid = {
    speak(text, token) { clips.push({text, token}); return accepts; },
    stopSpeaking() {},
  };
  globalThis.setTimeout = (fn, ms) => { timers.set(++id, {fn, ms}); return id; };
  globalThis.clearTimeout = key => timers.delete(key);
  const end = (clip = clips.at(-1), ok = true) => window.__ktDrillSpeechEnd(clip.token, ok);
  const fire = ms => {
    assert.equal(timers.size, 1);
    const [[key, timer]] = timers;
    assert.equal(timer.ms, ms);
    timers.delete(key);
    timer.fn();
  };
  const stages = () => app.renderVals().drillStageView;
  const table = () => stages().kuku;
  const drill = () => app.renderVals().drillView;
  const progress = () => ['kt_drill_v1','kt_drill_log_v1','kt_profiles_v1'].map(key => localStorage.getItem(key));
  app.sfx = () => {};
  try {
    app.state.muted = false;
    app.selectDrillCourse('g1');
    assert.equal(stages().hasKuku, false);
    app.startDrill('g2', true, 'input', 0);
    app.drillAnswerWith(0);
    app.exitDrill();
    const prior = progress();
    assert.ok(prior[0]);
    app.selectDrillCourse('g2');
    assert.equal(stages().stages[2].ariaDisabled, 'true');
    stages().onKuku();
    assert.equal(stages().showStages, false);
    assert.equal(table().rows.length, 9);
    for (let a = 1; a <= 9; a++) {
      table().rows[a - 1].choose();
      assert.equal(table().facts.length, 9);
      table().facts.forEach(({expression, product, cue, answer}, i) => {
        assert.equal(expression, a + ' × ' + (i + 1));
        assert.equal(product, a * (i + 1));
        assert.equal(cue, cues[a - 1][i]);
        assert.equal(answer, products[product]);
      });
    }
    app.selectDrillStage(2); // Number keys in the table only change the row.
    assert.equal(table().row, 3);
    table().onPlay();
    for (let b = 1; b <= 9; b++) {
      assert.equal(clips.at(-1).text, expectedKuku('3 × ' + b));
      assert.equal(table().facts[b - 1].active, 'true');
      end();
      if (b < 9) fire(1000);
    }
    assert.equal(timers.size, 0);
    table().onToggle();
    assert.ok(table().facts.every(f => f.product === '？' && f.answer === '？'));
    table().facts[5].onClick();
    assert.equal(clips.at(-1).text, 'さぶろくじゅうはち');
    assert.equal(table().facts[5].product, 18);
    const old = clips.at(-1);
    table().onPlay(); // Stop the single reading before starting a new run.
    table().onPlay();
    end(old);
    assert.equal(clips.at(-1).text, 'さんいちが');
    assert.equal(table().facts[0].product, '？');
    end();
    fire(2000);
    assert.equal(clips.at(-1).text, 'さんいちがさん');
    assert.equal(table().facts[0].answer, 'さん');
    end();
    fire(1000);
    assert.equal(clips.at(-1).text, 'さんにが');
    end();
    table().onPlay(); // Stop in the silent gap.
    assert.equal(timers.size, 0);
    table().onPlay();
    table().rows[6].choose();
    end();
    assert.equal(timers.size, 0);
    table().onPlay();
    end();
    app.toggleMute();
    assert.equal(timers.size, 0);
    assert.equal(table().canPlay, false);
    const count = clips.length;
    table().facts[6].onClick();
    assert.equal(table().facts[6].answer, 'しじゅうく');
    assert.equal(clips.length, count);
    app.toggleMute();
    fire(0); // Unmute sound.
    accepts = false;
    table().onPlay();
    assert.match(table().help, /おとが でない/);
    accepts = true;
    table().onPlay();
    fire(app.drillSpeechMaxMs());
    end();
    assert.match(table().help, /おとが でない/);
    table().onPlay();
    end(clips.at(-1), false);
    assert.match(table().help, /おとが でない/);
    assert.equal(timers.size, 0);
    table().onPlay();
    stages().onStages();
    end();
    assert.equal(timers.size, 0);
    assert.equal(stages().stages[2].ariaDisabled, 'true');
    stages().stages[2].onClick();
    assert.equal(app.state.screen, 'drill-stage');
    stages().onKuku();
    table().onPlay();
    stages().onBack();
    end();
    assert.equal(timers.size, 0);
    assert.deepEqual(progress(), prior);

    const q = app.drillBank('g2').find(row => row.text === '3 × 7');
    app.startDrillPractice('g2', 0, 'input', [q]);
    drill().reader.onClick();
    assert.equal(clips.at(-1).text, 'さんしち');
    end();
    app.drillAnswerWith(12);
    assert.equal(drill().showAnswer, false);
    app.drillAnswerWith(12);
    assert.equal(drill().answerSub, 'さんしち にじゅういち');
    app.drillAnswerWith(21);
    assert.equal(drill().reflection.sub, 'さんしち にじゅういち');
    assert.equal(clips.at(-1).text, 'さんしちにじゅういち');
    app.exitDrill();
    assert.deepEqual(progress(), prior);

    // A browser can have a silent Japanese voice. On Windows use the local
    // question reader even when an online lesson voice was configured.
    const messages = [], listeners = new Set();
    window.__kidsTrainingHost = {nativeJapaneseSpeech:true, aiSpeech:true};
    window.chrome = {webview:{
      postMessage: message => messages.push(message),
      addEventListener: (_, callback) => listeners.add(callback),
      removeEventListener: (_, callback) => listeners.delete(callback),
    }};
    app.selectDrillCourse('g2');
    stages().onKuku();
    table().rows[2].choose();
    table().facts[5].onClick();
    assert.match(messages.at(-1), /^kidsTraining\.read:\d+:さぶろくじゅうはち$/);
    const reply = [...listeners][0];
    stages().onBack();
    assert.equal(listeners.size, 0);
    assert.equal(timers.size, 0);
    assert.match(messages.at(-1), /^kidsTraining\.read:\d+:$/);
    app.startDrillPractice('g2', 0, 'input', [q]);
    app.drillAnswerWith(21);
    assert.match(messages.at(-1), /^kidsTraining\.read:\d+:さんしちにじゅういち$/);
    reply({data:messages.at(-2) + 'ok'});
    assert.equal(listeners.size, 1);
    app.exitDrill();
    assert.equal(listeners.size, 0);
    assert.deepEqual(progress(), prior);
  } finally {
    app.cancelKukuAudio();
    app.clearDrillEcho();
    Object.assign(globalThis, saved);
  }
}
