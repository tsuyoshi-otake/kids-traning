import assert from 'node:assert/strict';

export async function auditEnglishStudio(app) {
  const globals = ['window', 'document', 'SpeechSynthesisUtterance', 'KtAndroid', 'setTimeout', 'clearTimeout'];
  const saved = globals.map(name => [name, Object.getOwnPropertyDescriptor(globalThis, name)]);
  const voices = [], jobs = new Map(), clips = new Set(), requests = [], players = [];
  let sequence = 0, recorder;
  const stream = () => {
    const track = { stops: 0, stop() { this.stops++; } };
    return { track, getTracks: () => [track] };
  };
  const view = () => app.englishStudioView(app.state.studioGrade);
  const find = (node, id) => {
    if (node?.props?.['data-english'] === id) return node;
    for (const child of node?.children || []) {
      const result = find(child, id);
      if (result) return result;
    }
  };
  const click = id => {
    const node = find(view(), id);
    assert.ok(node && !node.props.disabled, id + ' button unavailable');
    node.props.onClick();
  };
  const tick = async () => { await Promise.resolve(); await Promise.resolve(); };
  try {
    delete globalThis.KtAndroid;
    globalThis.window = Object.assign(new EventTarget(), {
      speechSynthesis: { getVoices: () => [{lang:'en-US'}], speak: value => voices.push(value), cancel() {} },
      navigator: {},
    });
    globalThis.document = Object.assign(new EventTarget(), {hidden:false});
    globalThis.SpeechSynthesisUtterance = class { constructor(text) { this.text = text; } };
    globalThis.setTimeout = (fn, delay) => { jobs.set(++sequence, {fn,delay}); return sequence; };
    globalThis.clearTimeout = id => jobs.delete(id);
    app.state.settings = {...app.defaultSettings(), count:30, pass:20};
    const profile = app.ensureLearningProfile({name:'テスト',grade:7,mastery:{}});
    app.setState({profiles:[profile],profileIdx:0,screen:'start',muted:false});
    app.sfx = () => {};

    // Check the authored question, not an unrelated sentence in an introduction.
    let count = 0, juniorChoices = 0, cloze, passage;
    for (const unit of app.curriculumData().units.filter(u => u.topicId === 'eigo')) {
      for (const item of unit.questions || []) {
        const q = app.genFor(unit.id,profile,item.stage,item);
        const read = app.englishReading(q);
        assert.ok(q.speakChoices || read?.text, q.prompt);
        if (read) assert.doesNotMatch(read.text, /[ぁ-ゟア-ヿ一-龯□]/, q.prompt);
        if (q.speakChoices) {
          assert.ok(q.choices.every(c => /[a-z]/i.test(c) && !/[ぁ-ゟア-ヿ一-龯]/.test(c)), q.prompt);
          if (unit.grade >= 7 && unit.grade <= 9) juniorChoices++;
        }
        if (q.prompt.startsWith('I □ a student.')) cloze = q;
        if (q.prompt.startsWith('I usually walk to school.')) passage = q;
        count++;
      }
    }
    assert.ok(count >= 460 && juniorChoices >= 90);
    assert.equal(app.englishReading(cloze), null);
    assert.equal(app.englishReading(passage).text,'I usually walk to school. Today I am taking the bus.');
    assert.equal(app.englishReading({topic:'eigo',prompt:'英語「red」の いみは？'}).text,'red');
    for (const unitMode of [true,false]) {
      for (const q of [cloze,passage]) {
        app.beginUnitSet(app.curriculumUnit(q.unitId),q.difficulty,[q]);
        if (!unitMode) delete app.state.session.unitPractice;
        const rendered = app.renderVals();
        if (q === cloze) {
          assert.equal(rendered.choices.length,4);
          assert.ok(rendered.choices.every(c => c.speakEnabled));
          rendered.choices[0].onSpeak();
          assert.equal(voices.at(-1).text,q.choices[0]);
        } else {
          const button = rendered.englishRead.children.find(n => n?.type === 'button');
          button.props.onClick();
          assert.equal(voices.at(-1).text,app.englishReading(q).text);
        }
        assert.equal(voices.at(-1).lang,'en-US');
        app.stopEnglishSpeech();
        assert.equal(app.state.speakingEnglish,'');
        assert.equal(app.state.session.idx,0);
      }
    }
    const android = [];
    globalThis.KtAndroid = {speak(){},speakEnglish(text,id){android.push([text,id]);return true;},stopSpeaking(){}};
    app.speakEnglish('Hello.');
    assert.equal(android[0][0],'Hello.');
    window.__ktDrillSpeechEnd(android[0][1],false);
    assert.ok(app.state.englishReadError);
    assert.doesNotMatch(app.englishActivityCue(cloze),/音声を聞き/);
    app.stopEnglishSpeech();
    delete globalThis.KtAndroid;
    app.setState({screen:'start',session:null});
    const dialogues = new Set();
    for (let grade=1;grade<=12;grade++) {
      app.openStudio('english',grade);
      const rows=app.englishSpeakingLessons(grade);
      assert.ok(rows.length>=4);
      for (const [cue,translation,answer,meaning,point] of rows) {
        assert.ok(cue && translation && answer && meaning && point.length>=12);
        assert.ok(!dialogues.has(cue)); dialogues.add(cue);
        assert.ok(!find(view(),'record'),'no recorder should be needed for conversation');
        click('talk');
        assert.ok(!find(view(),'model'));
        click('cue');
        assert.equal(voices.at(-1).text,cue); voices.at(-1).onend();
        click('reveal');
        click('shadow');
        click('slow');
        assert.equal(voices.at(-1).text,answer.replaceAll(' / ',' '));
        assert.equal(voices.at(-1).rate,0.6);
        voices.at(-1).onend();
        click('echo');
        click('check');
        assert.ok(app.state.studioData.checked);
        click('next');
      }
      app.stopEnglishStudio();
    }

    window.navigator.mediaDevices = {getUserMedia: options => new Promise((resolve,reject) => {
      requests.push({options,resolve,reject});
    })};
    window.MediaRecorder = class {
      constructor() { recorder=this; this.mimeType='audio/webm'; }
      start() { this.state='recording'; }
      stop() {
        this.state='inactive';
        queueMicrotask(()=>{
          this.ondataavailable?.({data:new Blob(['voice'])});
          this.onstop?.();
        });
      }
    };
    window.URL = {createObjectURL(blob) {
      assert.equal(blob.size,5);
      const url='blob:voice'+(++sequence); clips.add(url); return url;
    },revokeObjectURL(url){assert.ok(clips.delete(url));}};
    window.Audio = class {
      constructor(url) { assert.ok(clips.has(url)); players.push(this); }
      play() { return Promise.resolve(); }
      pause() { this.paused=true; }
      removeAttribute() {}
    };
    app.openStudio('english',1);
    assert.ok(find(view(),'record'));
    assert.equal(requests.length,0,'recording must require an explicit action');
    click('record');
    assert.deepEqual(requests[0].options,{audio:true,video:false});
    await app.englishStartRecording();
    assert.equal(requests.length,1,'duplicate microphone request');
    requests[0].reject(new Error('denied'));
    await tick();
    assert.equal(app._englishSession.job,null);
    click('record');
    const late=stream();
    click('next');
    requests.at(-1).resolve(late);
    await tick();
    assert.equal(late.track.stops,1);
    assert.equal(app._englishSession,null);

    for(const timed of [false,true]){
      const live=stream();
      click('record');
      requests.at(-1).resolve(live);
      await tick();
      assert.equal(recorder.state,'recording');
      if(timed) [...jobs.values()].find(j=>j.delay===15000).fn();
      else click('stop');
      await tick();
      assert.equal(live.track.stops,1);
      assert.ok(app._englishSession.clip);
      assert.doesNotMatch(JSON.stringify(app.state.studioData),/clip|voice|blob:|record|stream/);
      click('compare');
      voices.at(-1).onend();
      assert.equal(clips.size,1);
      if(timed) window.dispatchEvent(new Event('pagehide'));
      else click('erase');
      assert.equal(clips.size,0);
      assert.ok(players.at(-1).paused);
      assert.equal(app._englishSession,null);
    }

    for(const exit of ['mute','home','pause','hide','unmount']){
      app.setState({muted:false});
      app.openStudio('english',1);
      const live=stream();
      click('record');
      requests.at(-1).resolve(live);
      await tick();
      const previous={...app.state};
      if(exit==='pause')window.dispatchEvent(new Event('ktEnglishPause'));
      else if(exit==='unmount')app.stopStudyMedia();
      else if(exit==='hide'){
        document.hidden=true;
        document.dispatchEvent(new Event('visibilitychange'));
        document.hidden=false;
      }else{
        if(exit==='mute')app.setState({muted:true});
        else app.closeStudio();
        app.syncStudyStudio(previous);
      }
      await tick();
      assert.equal(live.track.stops,1,exit);
      assert.equal(app._englishSession,null,exit);
      assert.equal(jobs.size,0,exit);
    }
  } finally {
    app.stopEnglishStudio();
    app.stopEnglishSpeech();
    for (const [name,descriptor] of saved) {
      if (descriptor) Object.defineProperty(globalThis,name,descriptor);
      else delete globalThis[name];
    }
  }
}
