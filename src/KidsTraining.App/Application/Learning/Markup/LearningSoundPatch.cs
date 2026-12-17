namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string PatchLearningSound(string markup) => ReplaceBlock(
        markup, "  ensureAudio(){", "\n\n  defaultSettings(){",
        """
  // Each note is [Hz, milliseconds]. One voice plays the entire phrase,
  // so the peak stays bounded even when the child taps several keys quickly.
  learningCueNotes(name){
    if(name==='correct'){
      // Musical variation must never consume a question generator's random draw.
      const phrases=[
        [[523,68],[659,72],[784,126]],
        [[587,68],[740,72],[880,126]],
        [[659,68],[784,72],[988,126]]
      ];
      const i=this._cuePhrase||0;
      this._cuePhrase=(i+1)%phrases.length;
      return phrases[i];
    }
    switch(name){
      case 'select':return [[392,46],[587,85]];
      case 'step':return [[659,42]];
      case 'wrong':return [[349,62],[392,98]];
      case 'guided':return [[392,60],[523,112]];
      case 'retrySuccess':return [[392,58],[523,74],[659,114]];
      case 'combo':return [[659,54],[784,56],[880,68],[1047,136]];
      case 'practiceClear':return [[523,58],[659,58],[784,74],[880,74],[1047,145]];
      case 'clear':return [[392,76],[523,62],[659,62],[784,76],[659,58],[1047,178]];
      case 'unlock':return [[587,74],[784,76],[988,74],[1175,158]];
      default:return [[523,38]];
    }
  }
  stopLearningCues(dispose=false){
    if(this._cueWake)this._cueWake.name='';
    const cue=this._learningCue;
    this._learningCue=null;
    if(cue){
      try{cue.voice.onended=null;cue.voice.stop();}catch(e){}
      try{cue.voice.disconnect();}catch(e){}
      try{cue.envelope.disconnect();}catch(e){}
    }
    if(dispose){
      const ac=this._ac;
      this._cueWake=null;this._ac=null;
      try{if(ac&&ac.state!=='closed')ac.close()?.catch(()=>{});}catch(e){}
    }
  }
  wakeLearningCues(ac,name){
    // Only the most recent gesture can play after a browser audio unlock.
    // Dropping old gestures avoids an unexpected chime on return to the app.
    if(this._cueWake){
      this._cueWake.name=name;this._cueWake.at=Date.now();return;
    }
    const wake={name,at:Date.now()};
    this._cueWake=wake;
    const finish=ok=>{
      if(this._cueWake!==wake)return;
      this._cueWake=null;
      if(!ok||ac.state!=='running'){this.stopLearningCues(true);return;}
      if(wake.name&&Date.now()-wake.at<=200)this.sfx(wake.name);
    };
    try{ac.resume().then(()=>finish(true),()=>finish(false));}catch(e){finish(false);}
  }
  sfx(name){
    if(this.state.muted||this.state.cuesOff||!(this.props?.soundCue??true)){
      this.stopLearningCues();return;
    }
    try{
      if(this._ac===undefined){
        const Audio=typeof window!=='undefined'&&(window.AudioContext||window.webkitAudioContext);
        this._ac=Audio?new Audio():null;
      }
      const ac=this._ac;
      if(!ac||ac.state==='closed')return;
      if(ac.state==='suspended'){this.stopLearningCues();this.wakeLearningCues(ac,name);return;}
      if(ac.state!=='running')return;
      const now=ac.currentTime,light=name==='tap'||name==='step';
      if(light&&this._learningCue&&now<this._learningCue.until)return;
      this.stopLearningCues();
      const notes=this.learningCueNotes(name);
      const quiet=this._drillSpeechActive||this.state.speakingEnglish||
        (this.state.screen==='drill'&&name!=='practiceClear'&&name!=='clear');
      const length=notes.reduce((total,note)=>total+note[1],0);
      const scale=quiet?Math.min(1,105/length):1;
      const peak=quiet?0.016:light?0.022:name==='wrong'?0.028:0.060;
      const cue={until:now+length*scale/1000};
      this._learningCue=cue;
      const voice=cue.voice=ac.createOscillator(),envelope=cue.envelope=ac.createGain();
      voice.type='sine';
      voice.connect(envelope);envelope.connect(ac.destination);
      let start=now;
      for(const [hz,ms] of notes){
        const duration=ms*scale/1000,end=start+duration;
        voice.frequency.setValueAtTime(hz,start);
        envelope.gain.setValueAtTime(0,start);
        envelope.gain.linearRampToValueAtTime(peak,start+Math.min(0.009,duration/4));
        envelope.gain.exponentialRampToValueAtTime(0.0001,end-0.002);
        envelope.gain.linearRampToValueAtTime(0,end);
        start=end;
      }
      voice.onended=()=>{if(this._learningCue===cue)this.stopLearningCues();};
      voice.start(now);voice.stop(start);
    }catch(e){
      // A missing/broken output device must never stop an answer being recorded.
      this.stopLearningCues(true);
    }
  }
""");
}
