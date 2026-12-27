using KidsTraining.App.Domain.ParentControl;

namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string PatchEducationalPersistence(string markup)
    {
        return ReplaceBlock(
            markup,
            "componentDidMount(){",
            "\n  setSettings(",
            BuildEducationalPersistenceScript());
    }

    private static string BuildEducationalPersistenceScript()
    {
        return $$$"""
componentDidMount(){
    let profiles=this.state.profiles;
    const host=window.__kidsTrainingHost&&typeof window.__kidsTrainingHost==='object'?window.__kidsTrainingHost:{};
    const bundled=Array.isArray(profiles)&&profiles.length?profiles[0]:{};
    const profileName=typeof host.profileName==='string'&&host.profileName.length?host.profileName:String(bundled.name||'');
    const parentPin=typeof host.parentPin==='string'&&/^\d{4}$/.test(host.parentPin)?host.parentPin:this.parentPin();
    const beginnerMastery={{{BeginnerMasteryObjectMarkup}}},masteryKeys=Object.keys(beginnerMastery);
    const numberOrDefault=(value,fallback)=>{const number=Number(value);return Number.isFinite(number)?number:fallback;};
    let storedSettings=null;
    try{const raw=localStorage.getItem('kt_settings_v1');if(raw)storedSettings=JSON.parse(raw);}catch(e){}
    const def=this.defaultSettings(),sourceSettings=storedSettings&&typeof storedSettings==='object'?storedSettings:{};
    const schoolGrade=this.normalizeSchoolGrade(numberOrDefault(host.schoolGrade,numberOrDefault(sourceSettings.schoolGrade,1)));
    const preferSchoolGrade=typeof host.preferSchoolGrade==='boolean'?host.preferSchoolGrade:sourceSettings.preferSchoolGrade===true;
    const isDefaultishMastery=mastery=>masteryKeys.every(key=>{const value=Number(mastery&&mastery[key]);return !Number.isFinite(value)||Math.abs(value-.5)<.001||Math.abs(value-beginnerMastery[key])<.001;});
    const hasMeaningfulProgress=profile=>numberOrDefault(profile.stars,0)>0||numberOrDefault(profile.streak,0)>0||numberOrDefault(profile.xp,0)>0||!isDefaultishMastery(profile.mastery);
    const defaultProfile={...bundled,name:profileName,grade:schoolGrade,color:bundled.color||'#4ad991',streak:0,stars:0,xp:0,mastery:{...beginnerMastery}};
    const normalizeProfile=source=>{const profile=source&&typeof source==='object'?source:{},mastery=profile.mastery&&typeof profile.mastery==='object'?profile.mastery:{},resetToBeginner=!hasMeaningfulProgress(profile)&&!profile.progressResetAt;return{...defaultProfile,...profile,name:profileName,grade:schoolGrade,streak:numberOrDefault(profile.streak,defaultProfile.streak),stars:numberOrDefault(profile.stars,defaultProfile.stars),xp:numberOrDefault(profile.xp,defaultProfile.xp),color:profile.color||defaultProfile.color,mastery:resetToBeginner?{...beginnerMastery}:{...defaultProfile.mastery,...mastery}};};
    let savedProfile=bundled;
    try{const raw=localStorage.getItem('kt_profiles_v1');if(raw){const parsed=JSON.parse(raw);savedProfile=Array.isArray(parsed)?(parsed[0]||bundled):(parsed&&typeof parsed==='object'?parsed:bundled);}}catch(e){}
    profiles=this.migrateProfiles([normalizeProfile(savedProfile)]);
    const migrated=JSON.stringify(profiles);this._lastSaved=migrated;
    try{localStorage.setItem('kt_profiles_v1',migrated);localStorage.setItem('kt_parent_pin_v1',parentPin);}catch(e){}
    const storedTopics=sourceSettings.topics&&typeof sourceSettings.topics==='object'?sourceSettings.topics:{};
    const count=this.clamp(Math.round(numberOrDefault(host.questionCount,numberOrDefault(sourceSettings.count,def.count))),{{{LearningSessionSettings.MinimumQuestionCount}}},{{{LearningSessionSettings.MaximumQuestionCount}}});
    const pass=this.clamp(Math.round(numberOrDefault(host.passLine,numberOrDefault(sourceSettings.pass,def.pass))),1,count);
    const settings={...def,...sourceSettings,topics:Object.fromEntries(Object.keys(def.topics).map(key=>[key,storedTopics[key]!==false])),count:count,pass:pass,schoolGrade:schoolGrade,preferSchoolGrade:preferSchoolGrade};
    if(!this.curriculumData().topicIds.some(key=>settings.topics[key]!==false))settings.topics={...def.topics};
    try{localStorage.setItem('kt_settings_v1',JSON.stringify(settings));}catch(e){}
    window.__kidsTrainingApplySchoolGrade=(value,hostSettings)=>{
      const grade=Number(value);
      if(grade!==this.normalizeSchoolGrade(grade))return false;
      const nextSettings={...this.state.settings,schoolGrade:grade};
      if(hostSettings){
        const {count,pass,preferSchoolGrade}=hostSettings;
        if(!Number.isInteger(count)||count<{{{LearningSessionSettings.MinimumQuestionCount}}}||count>{{{LearningSessionSettings.MaximumQuestionCount}}}||
           !Number.isInteger(pass)||pass<1||pass>count||typeof preferSchoolGrade!=='boolean')return false;
        Object.assign(nextSettings,{count,pass,preferSchoolGrade});
      }
      const nextProfiles=this.state.profiles.map((profile,index)=>index===0?{...profile,grade:grade}:profile);
      try{
        localStorage.setItem('kt_profiles_v1',JSON.stringify(nextProfiles));
        localStorage.setItem('kt_settings_v1',JSON.stringify(nextSettings));
      }catch(e){return false;}
      this.setState({profiles:nextProfiles,settings:nextSettings});
      return true;
    };
    let muted=this.state.muted;try{const value=localStorage.getItem('kt_muted_v1');if(value!=null)muted=value==='1';}catch(e){}
    this.setState({profiles:profiles,settings:settings,muted:muted});
}
""";
    }
}
