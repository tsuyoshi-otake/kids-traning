namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildDrillPersistenceScript() => """
  // Preserve both v1 keys. Prepare the complete revision before writing either
  // key. A retry writes the same bytes, never increments the run a second time.
  readDrillJson(key){
    let raw;
    try{raw=localStorage.getItem(key);}
    catch(error){
      if(this._drillBatch)throw {drillReadError:true,cause:error};
      return null;
    }
    // As in v1, a malformed legacy value is an empty record. A failed
    // storage access above must never be treated as an empty record on save.
    try{return raw?JSON.parse(raw):null;}catch(error){return null;}
  }
  stageDrillWrite(key,value){
    const data=JSON.stringify(value);
    if(this._drillBatch)this._drillBatch.set(key,data);
    else localStorage.setItem(key,data);
  }
  persistDrill(prepare,complete){
    if(this._drillSaveRetry)return;
    const writes=new Map();
    let result;
    this._drillBatch=writes;
    try{result=prepare();}
    catch(error){
      if(!error?.drillReadError)throw error;
      this.blockDrillSave(()=>this.persistDrill(prepare,complete),true);
      return;
    }finally{this._drillBatch=null;}
    const commit=()=>{
      const changed=[];
      try{
        // Leave the progress cursor (and stage unlock) as the final write.
        for(const key of [this.drillLogKey(),this.drillStorageKey()]){
          if(!writes.has(key))continue;
          const before=localStorage.getItem(key);
          localStorage.setItem(key,writes.get(key));
          changed.push([key,before]);
        }
      }catch(error){
        // Only the log can have been written before a later failure.
        // If rollback itself is denied, retry still has the exact revision.
        let partial=false;
        for(const [key,before] of changed){
          try{if(before===null)localStorage.removeItem(key);else localStorage.setItem(key,before);}
          catch(rollbackError){partial=true;}
        }
        this.blockDrillSave(commit,false,partial);
        return;
      }
      if(complete)complete(result);
    };
    commit();
  }
  blockDrillSave(retry,read,partial=false){
    const screen=this.state.screen;
    this._drillSaveRetry=()=>this.setState({screen:screen},retry);
    this.stopDrillSpeech();
    this.setState({screen:'drill-save',drillSound:this.state.drillSound==='playing'?'':this.state.drillSound,
      drillSaveError:read?'よみこめなかったよ。':partial?'きろくの いちぶだけ ほぞんしたよ。':'ほぞん できなかったよ。',drillDiscard:false});
  }
  retryDrillSave(){
    const retry=this._drillSaveRetry;if(!retry)return;
    this._drillSaveRetry=null;
    this.setState({drillSaveError:'',drillDiscard:false},retry);
  }
  discardDrillSave(){
    if(!this._drillSaveRetry)return;
    if(!this.state.drillDiscard){this.setState({drillDiscard:true});return;}
    this._drillSaveRetry=null;
    this.setState({drillSaveError:'',drillDiscard:false},()=>this.exitDrill());
  }
""";

    private static string BuildDrillSaveErrorTemplate() => """
  <sc-if value="{{ drillSaveError }}" hint-placeholder-val="{{ false }}">
    <div class="kt-save-error" role="alertdialog" aria-modal="true" aria-label="ほぞんの おしらせ" style="position:fixed; inset:0; z-index:9999; background:#352b21bb; display:grid; place-items:center; padding:12px;">
      <div style="background:white; max-width:540px; border-radius:24px; padding:24px; display:grid; gap:14px; text-align:center; font-size:20px; font-weight:700;">
        <strong>{{ drillSaveError }}</strong>
        <div>おうちの ひとに、あきようりょうと ほぞんの せっていを みてもらおう。</div>
        <button type="button" autofocus onclick="{{ retryDrillSave }}" style="font:inherit; background:#266cb2; color:white; border:0; border-radius:16px; padding:14px;">もういちど ためす</button>
        <button type="button" onclick="{{ discardDrillSave }}" style="font:inherit; background:#f9f1e6; color:#663c18; border:0; border-radius:16px; padding:14px;">{{ drillDiscardLabel }}</button>
      </div>
    </div>
  </sc-if>
""";
}
