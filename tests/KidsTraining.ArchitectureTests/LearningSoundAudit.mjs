import assert from 'node:assert/strict';

export function auditLearningSound(app) {
  const original = globalThis.window;
  const contexts = [];
  const parameter = () => ({
    events: [],
    setValueAtTime(value, at) { this.events.push([value, at]); },
    linearRampToValueAtTime(value, at) { this.events.push([value, at]); },
    exponentialRampToValueAtTime(value, at) { this.events.push([value, at]); },
  });
  class Context {
    state = 'running';
    currentTime = 1;
    voices = [];
    gains = [];
    resumes = 0;
    destination = {};
    constructor() { contexts.push(this); }
    createOscillator() {
      const voice = {
        frequency: parameter(),
        connect(node) { this.output = node; },
        disconnect() { this.output = null; },
        start(at) { this.startAt = at; },
        stop(at) { this.stopAt = at; },
      };
      this.voices.push(voice);
      return voice;
    }
    createGain() {
      const gain = {
        gain: parameter(),
        connect(node) { this.output = node; },
        disconnect() { this.output = null; },
      };
      this.gains.push(gain);
      return gain;
    }
    resume() {
      this.resumes++;
      return { then: (ok, fail) => { this.ready = ok; this.reject = fail; } };
    }
    close() { this.state = 'closed'; }
  }
  const fresh = () => {
    const probe = new app.constructor();
    probe.props = { soundCue: true };
    Object.assign(probe.state, { screen: 'quiz', muted: false, cuesOff: false });
    return probe;
  };
  try {
    globalThis.window = { AudioContext: Context };
    const probe = fresh();
    probe.props.soundCue = false;
    probe.sfx('correct');
    probe.props.soundCue = true;
    probe.state.muted = true;
    probe.sfx('step');
    probe.state.muted = false;
    probe.state.cuesOff = true;
    probe.sfx('clear');
    assert.equal(contexts.length, 0);
    probe.state.cuesOff = false;
    const before = JSON.stringify(probe.state);
    const phrases = new Set();
    for (const name of ['tap', 'step', 'select', 'wrong', 'guided', 'retrySuccess',
      'correct', 'correct', 'correct', 'combo', 'practiceClear', 'clear', 'unlock']) {
      probe.sfx(name);
      const ac = contexts[0], note = ac.voices.at(-1), volume = ac.gains.at(-1);
      assert.equal(contexts.length, 1);
      assert.equal(note.output, volume);
      assert.equal(volume.output, ac.destination);
      assert.ok(note.startAt === ac.currentTime && note.stopAt > note.startAt && note.stopAt - note.startAt < 0.55);
      const pitch = note.frequency.events.map(([hz]) => hz);
      assert.ok(pitch.length > 0 && pitch.every(hz => hz >= 300 && hz < 1200));
      assert.ok(!phrases.has(pitch.join(',')), name + ' needs its own melody');
      phrases.add(pitch.join(','));
      const envelope = volume.gain.events;
      assert.equal(envelope[0][0], 0);
      assert.equal(envelope.at(-1)[0], 0);
      assert.ok(envelope.some(([gain]) => gain > 0.001));
      assert.ok(envelope.every(([gain, at], i) => gain >= 0 && gain <= (name === 'wrong' ? 0.03 : 0.06) &&
        (!i || at >= envelope[i - 1][1])));
      ac.currentTime++;
    }
    assert.equal(JSON.stringify(probe.state), before);
    const ac = contexts[0];
    const oldEnd = ac.voices.at(-1).onended;
    probe.state.screen = 'drill';
    probe.sfx('combo');
    oldEnd();
    const current = ac.voices.at(-1);
    assert.ok(current.stopAt - current.startAt <= 0.106);
    assert.ok(current.output.gain.events.every(([v]) => v <= 0.02));
    for (let i = 0; i < 50; i++) probe.sfx('step');
    assert.equal(ac.voices.at(-1), current);
    assert.equal(ac.voices.filter(v => v.output).length, 1);
    assert.equal(ac.gains.filter(g => g.output).length, 1);
    current.onended();
    assert.equal(current.output, null);
    probe.sfx('practiceClear');
    probe.stopLearningCues();
    assert.equal(ac.voices.at(-1).output, null);
    assert.equal(ac.gains.at(-1).output, null);
    assert.equal(ac.state, 'running');

    ac.state = 'suspended';
    const count = ac.voices.length;
    probe.sfx('correct');
    probe.sfx('guided');
    assert.equal(ac.resumes, 1);
    assert.equal(ac.voices.length, count);
    probe.stopLearningCues();
    ac.state = 'running';
    ac.ready();
    assert.equal(ac.voices.length, count, 'muting cancels a pending gesture');
    ac.state = 'suspended';
    probe.sfx('retrySuccess');
    ac.reject();
    probe.sfx('guided');
    assert.equal(contexts.length, 1);
    assert.equal(ac.resumes, 2);
    assert.equal(ac.state, 'closed');

    const broken = fresh();
    window.AudioContext = class extends Context {
      createGain() { throw new Error('no output'); }
    };
    broken.sfx('select');
    broken.sfx('correct');
    assert.equal(contexts.length, 2);
    assert.equal(contexts.at(-1).state, 'closed');
    assert.equal(contexts.at(-1).voices[0].output, null);
    globalThis.window = {};
    fresh().sfx('step');
  } finally {
    if (original === undefined) delete globalThis.window;
    else globalThis.window = original;
  }
}
