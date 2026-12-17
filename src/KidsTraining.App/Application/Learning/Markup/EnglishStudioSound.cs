namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // The recording, stream and playback URL never enter serializable state.
    // Each pending callback belongs to one session and one job within it.
    private const string EnglishStudioSound = """
  englishStudioOpen(){
    return this.state.screen==='studio'&&this.state.studioMode==='english';
  }
  englishCanRecord(){
    return typeof window!=='undefined'&&typeof window.MediaRecorder==='function'&&
      typeof window.navigator?.mediaDevices?.getUserMedia==='function'&&
      typeof window.Audio==='function'&&typeof window.URL?.createObjectURL==='function';
  }
  englishSoundSession(){
    if(this._englishSession)return this._englishSession;
    this.stopEnglishSpeech();
    this.stopLessonVoice();
    this.stopDrillSpeech();
    const r={clip:null,job:null,notice:''};
    const leave=()=>{
      if(this._englishSession!==r)return;
      this.stopEnglishStudio();
      if(this.englishStudioOpen())this.setStudioData({...this.state.studioData});
    };
    const hidden=()=>{if(document.hidden)leave();};
    // Android may pause just to show its permission prompt.
    const paused=()=>{if(r.job?.kind!=='request')leave();};
    window.addEventListener('pagehide',leave);
    window.addEventListener('ktEnglishPause',paused);
    document.addEventListener('visibilitychange',hidden);
    r.detach=()=>{
      window.removeEventListener('pagehide',leave);
      window.removeEventListener('ktEnglishPause',paused);
      document.removeEventListener('visibilitychange',hidden);
    };
    this._englishSession=r;
    return r;
  }
  englishRefresh(r,notice){
    if(this._englishSession!==r||!this.englishStudioOpen())return;
    r.notice=notice;
    this.setStudioData({...this.state.studioData});
  }
  englishReleaseTracks(stream){
    for(const track of stream?.getTracks()||[]){
      track.onended=null;
      track.stop();
    }
  }
  englishEndJob(r){
    const j=r?.job;
    if(!j)return;
    r.job=null;
    clearTimeout(j.timer);
    if(j.kind==='model')this.stopDrillSpeech();
    if(j.recorder){
      j.recorder.onstop=j.recorder.ondataavailable=j.recorder.onerror=null;
      if(j.recorder.state!=='inactive')try{j.recorder.stop();}catch{}
    }
    this.englishReleaseTracks(j.stream);
    if(j.audio){
      j.audio.onended=j.audio.onerror=null;
      j.audio.pause();
      j.audio.removeAttribute('src');
    }
    if(j.url)window.URL.revokeObjectURL(j.url);
  }
  stopEnglishStudio(){
    const r=this._englishSession;
    if(!r)return;
    this._englishSession=null;
    r.detach();
    r.clip=null;
    this.englishEndJob(r);
  }
  englishStopOrErase(){
    this.stopEnglishStudio();
    if(this.englishStudioOpen())this.setStudioData({...this.state.studioData});
  }
  englishStopPlayback(){
    const r=this._englishSession;
    if(!['model','play'].includes(r?.job?.kind))return;
    this.englishEndJob(r);
    this.englishRefresh(r,'');
  }
  englishModel(text,slow=false,compare=false){
    if(!text||!this.englishStudioOpen()||this.state.muted||this._englishSession?.job)return;
    const r=this.englishSoundSession(),j=r.job={kind:'model'};
    const done=ok=>{
      if(r.job!==j)return;
      this.englishEndJob(r);
      if(ok&&compare&&r.clip)this.englishPlayClip();
      else this.englishRefresh(r,ok===false?'おとが でないよ。もじを みて よんでみよう。':'');
    };
    this.englishRefresh(r,compare?'みほんの あとに、じぶんの こえが ながれるよ。':'みほんを きいているよ。');
    j.timer=setTimeout(()=>done(false),30000);
    if(!this.drillSpeak(text,done,true,slow))done(false);
  }
  englishPlayClip(){
    const r=this._englishSession;
    if(!r?.clip||r.job||this.state.muted||!this.englishStudioOpen())return;
    const j=r.job={kind:'play'};
    const done=ok=>{
      if(r.job!==j)return;
      this.englishEndJob(r);
      this.englishRefresh(r,ok?'ききくらべて、もう いちど いってみよう。':'こえを きけなかったよ。もう いちど ためそう。');
    };
    try{
      j.url=window.URL.createObjectURL(r.clip);
      const audio=j.audio=new window.Audio(j.url);
      audio.onended=()=>done(true);
      audio.onerror=()=>done(false);
      j.timer=setTimeout(()=>done(false),20000);
      this.englishRefresh(r,'じぶんの こえを きいているよ。');
      audio.play()?.catch(()=>done(false));
    }catch{done(false);}
  }
  async englishStartRecording(){
    if(!this.englishStudioOpen()||this.state.muted||!this.englishCanRecord()||this._englishSession?.job||document.hidden)return;
    const r=this.englishSoundSession(),j=r.job={kind:'request'};
    r.clip=null;
    const failed=()=>{
      if(r.job!==j)return;
      this.englishEndJob(r);
      this.englishRefresh(r,'ろくおん できなかったよ。マイクを つかわずに、こえに だしてみよう。');
    };
    j.fail=failed;
    j.timer=setTimeout(failed,60000);
    this.englishRefresh(r,'マイクを つかっても いいか、おうちの ひとに きいてね。');
    try{
      const stream=await window.navigator.mediaDevices.getUserMedia({audio:true,video:false});
      if(r.job!==j||!this.englishStudioOpen()||this.state.muted||document.hidden){
        this.englishReleaseTracks(stream);
        if(r.job===j)this.englishEndJob(r);
        return;
      }
      clearTimeout(j.timer);
      j.stream=stream;
      const recorder=j.recorder=new window.MediaRecorder(stream);
      const chunks=[];
      recorder.ondataavailable=e=>{if(r.job===j&&e.data?.size)chunks.push(e.data);};
      recorder.onerror=failed;
      recorder.onstop=()=>{
        if(r.job!==j)return;
        if(!chunks.length){failed();return;}
        try{
          r.clip=new Blob(chunks,{type:recorder.mimeType||chunks[0].type});
        }catch{failed();return;}
        this.englishEndJob(r);
        this.englishRefresh(r,'とれたよ。「みほん → じぶん」で ききくらべよう。');
      };
      for(const track of stream.getTracks())track.onended=failed;
      recorder.start();
      j.kind='record';
      j.timer=setTimeout(()=>{if(r.job===j)this.englishFinishRecording();},15000);
      this.englishRefresh(r,'● ろくおんちゅう。いいおわったら とめよう。15びょうで とまるよ。');
    }catch{failed();}
  }
  englishFinishRecording(){
    const r=this._englishSession,j=r?.job;
    if(j?.kind!=='record')return;
    clearTimeout(j.timer);
    j.kind='finish';
    j.timer=setTimeout(j.fail,4000);
    this.englishRefresh(r,'こえを じゅんびしているよ。');
    try{
      j.recorder.stop();
      this.englishReleaseTracks(j.stream);
      j.stream=null;
    }catch{j.fail();}
  }
""";
}
