namespace KidsTraining.App.Application.Learning.Markup;

/// <summary>
/// A short set chosen by grade, subject, unit and actual difficulty (#134).
/// The session shares question rendering, input, hints and the copy gate with
/// daily learning. Review references, counts and bounded skill observations
/// are stored separately from daily learning.
/// </summary>
internal static partial class LearningMarkupPatcher
{
    private static string PatchUnitPractice(string markup)
    {
        markup = ReplaceRequired(markup, "\n  renderVals(){",
            "\n" + UnitReviewProgressScript + "\n" + LongReadingPracticeScript + "\n" +
            PrimaryLongReadingScript + "\n" + UpperLongReadingScript + "\n" +
            MiddleLongReadingScript + "\n" + HighLongReadingScript + "\n" +
            BuildUnitPracticeMethods() + "\n  renderVals(){", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "      isProfile:sc===",
            "      unitPicker:this.unitPracticeView(S), unitKeys:this.unitPracticeKeys(S), unitGarden:this.unitPracticeGarden(S),\n" +
            "      unitSession:S.session?.unitPractice?'true':'false',unitBack:S.session?.unitPractice?'kt-drill-mode-back':'',fromHome:!!S.session?.unitPractice?.fromHome,\n" +
            "      unitEntry:S.screen==='start'?this.unitPracticeEntry(p.grade):null,openUnits:()=>this.openUnitPicker(),\n      isProfile:sc===", StringComparison.Ordinal);

        // Keep the existing first-answer checks for each mode. Intercept terminal
        // outcomes before any XP, stars, evidence, pass counters or history change.
        markup = ReplaceRequired(markup, "finishScoredQuestion(q,misses,options){",
            "finishScoredQuestion(q,misses,options){if(this.state.session?.unitPractice)return this.finishUnitItem(q,misses,'correct',q.answer,options);",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "exhaustQuestion(userAns){",
            "exhaustQuestion(userAns){if(this.state.session?.unitPractice)return this.finishUnitItem(this.cur(),3,'incorrect',userAns);",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "revealAnswer(){",
            "revealAnswer(){if(this.state.session?.unitPractice)return this.finishUnitItem(this.cur(),3,'revealed','わからない');",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "next(){if(this.answerCopyPending())return;",
            "next(){if(this.answerCopyPending())return;if(this.state.session?.unitPractice)return this.nextUnitItem();",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "quitQuiz(){this.stopEnglishSpeech();",
            "quitQuiz(){if(this.state.session?.unitPractice)return this.leaveUnitPractice();this.stopEnglishSpeech();",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "checkpointState(){const S=this.state,s=S.session;",
            "checkpointState(){const S=this.state,s=S.session;if(s?.unitPractice)return null;", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "const s=value.session,p=this.curP();",
            "const s=value.session,p=this.curP();if(s?.unitPractice)return false;", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "activeSession:s?{attempt:",
            "activeSession:s&&!s.unitPractice?{attempt:", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "questionRoleLabel(q,s){",
            "questionRoleLabel(q,s){if(s?.unitPractice)return s.unitPractice.fromHome?'おまかせ':q?.grade>=7?'単元別練習':'たんげん とっくん';", StringComparison.Ordinal);

        markup = ReplaceRequired(markup, "            <!-- とっくんモード -->",
            """
            <!-- とっくんモード -->
            <button type="button" class="kt-unit-entry" onclick="{{ openUnits }}">
              <span>📚 {{ unitEntry.title }}</span>
              <span>{{ unitEntry.action }} ▶</span>
            </button>
""", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "  <!-- ============ QUIZ ============ -->",
            BuildUnitPracticeTemplate() + "\n  <!-- ============ QUIZ ============ -->", StringComparison.Ordinal);

        // Use the Android drill back selector only during an independent set.
        markup = ReplaceRequired(markup, "<div data-screen-label=\"出題\"",
            "<div data-screen-label=\"出題\" data-unit-practice=\"{{ unitSession }}\"", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "onclick=\"{{ quitQuiz }}\" title=\"やめる\"",
            "onclick=\"{{ quitQuiz }}\" class=\"{{ unitBack }}\" aria-label=\"やめる\" title=\"やめる\"", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "><span style=\"{{ progressStyle }}\"></span>",
            " class=\"kt-unit-meter\"><span style=\"{{ progressStyle }}\"></span>{{ unitGarden }}", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "aria-live=\"polite\" style=\"{{ feedbackBgStyle }}\">",
            """
aria-live="polite" style="{{ feedbackBgStyle }}" data-unit-practice="{{ unitSession }}" data-primary-practice="{{ fromHome }}">
      <sc-if value="{{ unitBack }}" hint-placeholder-val="{{ false }}">
        <div class="kt-unit-feedback-line">
          <button type="button" class="kt-drill-mode-back kt-unit-quit" onclick="{{ quitQuiz }}">✕ やめる</button>
          {{ unitGarden }}
        </div>
      </sc-if>
""", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "          <sc-if value=\"{{ typeShowBoard }}\"",
            "          {{ unitKeys }}\n          <sc-if value=\"{{ typeShowBoard }}\"", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "typeShowBoard=this.topicStage(p,'keyboard')<=2;",
            "typeShowBoard=!S.session?.unitPractice&&this.topicStage(p,'keyboard')<=2;", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "          <sc-if value=\"{{ answerCopy.showPad }}\"",
            "          {{ unitKeys }}\n          <sc-if value=\"{{ answerCopy.showPad }}\"", StringComparison.Ordinal);
        return ReplaceRequired(markup, "</head>", BuildUnitPracticeStyle() + "\n</head>", StringComparison.Ordinal);
    }

    private static string BuildUnitPracticeMethods() => """
  unitPracticeAvailable(unit){
    return !!unit&&this.state.settings?.topics?.[unit.topicId]!==false;
  }
  unitPracticeEntry(grade){
    return grade>=7?{title:'単元別練習',action:'学年と教科を選ぶ'}:
      {title:'たんげんべつ とっくん',action:'がくねんと きょうかを えらぶ'};
  }
  unitSubjectLabels(grade){
    if(grade<7)return {math:'さんすう',japanese:'こくご',science:'りか',social:'しゃかい',
      english:'えいご',keyboard:'キーボード',integrated:'そうごう'};
    const high=grade>=10;
    return {math:'数学',japanese:'国語',science:'理科',english:'英語',keyboard:'キーボード',
      social:high?'地理歴史・公民':'社会',technology:high?'情報':'技術',integrated:high?'総合的な探究':'総合的な学習'};
  }
  openUnitPicker(grade,subject,id){
    if(!['start','unit-picker','unit-finish'].includes(this.state.screen))return;
    const units=this.curriculumData().units.filter(u=>this.unitPracticeAvailable(u));
    const wanted=grade||Number(this.curP()?.grade)||1;
    const g=units.some(u=>u.grade===wanted)?wanted:(units[0]?.grade||1);
    const eligible=units.filter(u=>u.grade===g);
    const selected=eligible.some(u=>u.subjectId===subject)?subject:eligible[0]?.subjectId;
    const chosen=eligible.find(u=>u.subjectId===selected&&u.id===id);
    this.sfx('select');
    this.setState({screen:'unit-picker',unitChoice:{grade:g,subject:selected,id:chosen?.id},unitSummary:null,learningTool:null});
  }
  practiceReadingPreference(p,grade){
    const id=this.readingUnitId(grade);
    return this.readingPreference(this.unitReviewPage(p).profile.units.find(row=>row.id===id));
  }
  unitPracticeSet(unit,stage,size=5){
    // Never register these examples with the daily recency or review queues.
    // Some generated stages (e.g. soroban) have fewer than five different items.
    const p=this.curP(),seen=new Set(),questions=[];
    const plan=unit.id===this.readingUnitId(unit.grade)?
      this.readingPlan(this.unitReviewPage(p).profile.units.find(row=>row.id===unit.id)):null;
    let items=unit.generatorKey==='curriculum-bank'?this.shuffle(this.curriculumBankPool(unit,stage)):null;
    if(items&&plan?.recent?.length){
      // Reserve a previously seen text first, not the last unseen example
      // of a skill the learner has just tried twice.
      const recent=[],fresh=[];
      for(const item of items){
        const key=this.questionFingerprint(item.prompt.replace(/\s/g,''));
        (plan.recent.includes(key)?recent:fresh).push(item);
      }
      items=recent.concat(fresh);
    }
    // A short set can exhaust an authored skill before its first review.
    // Keep an unseen example at the same level unless it is the only one.
    const reserved=items?new Map():null;
    const limit=items?items.length:20;
    const goal=plan?(items?items.length:size*2):size;
    for(let i=0;i<limit&&questions.length<goal;i++){
      const q=this.genFor(unit.id,p,stage,items?.[i]),key=this.unitPracticeKey(q);
      if(seen.has(key))continue;
      seen.add(key);
      q.sessionRole='mixed';
      if(reserved){
        const skill=this.practiceSkill(q);
        if(skill&&!reserved.has(skill)){reserved.set(skill,q);continue;}
        if(skill)reserved.set(skill,null);
      }
      questions.push(q);
    }
    if(reserved)for(const single of reserved.values()){
      if(questions.length>=size)break;
      if(single)questions.push(single);
    }
    if(!plan)return questions;
    // Start with three matched questions in a five-item set. Rotate the
    // remaining two so a stable preference never fixes the same five texts.
    const ranked=this.readingOrder(questions,plan,unit.grade),priority=Math.ceil(size*3/5);
    return ranked.slice(0,priority).concat(this.shuffle(ranked.slice(priority)).slice(0,size-priority));
  }
  unitPracticeKey(q){
    // Treat reordered distractors and invisible generator metadata as the same
    // exercise. Counting and picture prompts can share wording but vary in answer.
    return this.questionFingerprint(String(q.prompt).replace(/\s/g,'')+'|'+q.answer);
  }
  unitPracticePeers(run){
    // Find one fresh example of each missed skill. Never silently substitute a
    // neighbour from the unit when the relevant pool has already been exhausted.
    const needed=new Map(),peers=[],unit=this.curriculumUnit(run.id);
    for(const {q} of run.missed){
      const skill=this.practiceSkill(q);
      if(skill)needed.set(skill,this.practiceCode(q));
    }
    if(!needed.size)return peers;
    const p=this.curP(),chosenKeys=new Set();
    const take=q=>{
      const skill=this.practiceSkill(q),key=this.unitPracticeKey(q);
      if(!needed.has(skill)||run.seen.has(key)||chosenKeys.has(key))return;
      chosenKeys.add(key);
      q.sessionRole='mixed';
      peers.push(q);
      needed.delete(skill);
    };
    if(unit.generatorKey==='curriculum-bank'){
      const pool=this.curriculumBankPool(unit,run.stage);
      for(const item of this.shuffle(pool)){
        take(this.genFor(run.id,p,run.stage,item));
        if(!needed.size)break;
      }
    }else{
      for(const [skill,focus] of needed){
        for(let i=0;i<12&&needed.has(skill);i++)take(this.genFor(run.id,p,run.stage,null,focus));
      }
    }
    return peers;
  }
  startUnitPractice(id,stage,retry){
    if(!['unit-picker','unit-finish'].includes(this.state.screen)||this.state.unitChoice?.id!==id)return;
    const unit=this.curriculumUnit(id);
    if(!this.unitPracticeAvailable(unit)||!this.unitStages(unit).includes(stage))return;
    const questions=!retry?this.unitPracticeSet(unit,stage):
      retry.every(q=>q.longReading)?retry.slice():this.shuffle(retry.slice());
    this.beginUnitSet(unit,stage,questions,retry?this.state.unitSummary:null);
  }
  beginUnitSet(unit,stage,questions,previous,{example=false,fromHome=previous?.fromHome||false}={}){
    const id=unit.id;
    if(!questions.length||questions.some(q=>q.unitId!==id||q.difficulty!==stage))return;
    const seen=new Set(previous?.seen),prior=new Map(previous?.prior);
    for(const q of questions)seen.add(this.unitPracticeKey(q));
    const session={idx:0,attempt:1,rolePlan:questions.map(()=>'mixed'),questions:questions,
      unitPractice:{id:id,stage:stage,missed:[],seen:seen,prior,fromHome}};
    const book=questions[0].longReading?.title;
    if(book&&questions.every(q=>q.longReading?.title===book))session.unitPractice.book=book;
    if(questions.some(q=>['story','rika','shakai'].includes(q.topic)))
      session.readingPreference=this.practiceReadingPreference(this.curP(),unit.grade);
    this.sfx('select');
    // The reader runs when the view commits, before a setState callback.
    // An example must already cover the first question at that point.
    if(example)this.markIntroLesson(questions[0],session.unitPractice);
    this.setState({...this.freshQ(),session:session,screen:'quiz',combo:0,answerCopy:null,lastResult:null,
      studioGrade:null,studioMode:null,studioData:null,
      unitChoice:{grade:unit.grade,subject:unit.subjectId,id},unitSummary:null,lessonVoiceStatus:''});
  }
  finishUnitItem(q,misses,outcome,answer,options){
    const s=this.state.session;
    if(this.state.screen!=='quiz'||!s?.unitPractice||q!==this.cur()||!this.claimQuestionTerminal())return;
    const correct=outcome==='correct',example=s.unitPractice.example===q,hinted=this.state.usedAiHint;
    const first=correct&&!misses&&!example&&!hinted;
    if(!first){
      const label=q.grade>=7?
        (!correct?'解答を確認':hinted?'ヒントで正解':example?'例題を見て正解':'解き直して正解'):
        (!correct?'こたえを たしかめた':hinted?'ヒントで できた':example?'れいを みて できた':'やりなおして できた');
      s.unitPractice.missed.push({q:q,number:s.idx+1,label:label});
    }
    this.recordUnitAttempt(s.unitPractice,q,first);
    this.recordPlannedPractice(q,first);
    this.stopEnglishSpeech();
    this.sfx(!correct||example?'guided':first?'correct':'retrySuccess');
    this.setState({screen:'feedback',input:'',typed:'',lastResult:{
      correct:correct,perfect:first,helped:correct&&!first,exhausted:outcome==='incorrect',revealed:outcome==='revealed',
      viaSteps:!!options?.viaSteps,q:q,userAns:String(answer??''),points:correct?this.scoreForMistakes(misses):0
    }},()=>this.scheduleAutoAdvance());
  }
  nextUnitItem(){
    const s=this.state.session;
    if(this.state.screen!=='feedback'||!s?.unitPractice||this._advanceBusy||this.answerCopyPending())return;
    this._advanceBusy=true;
    this.stopEnglishSpeech();
    const common={...this.freshQ(),combo:0,answerCopy:null,lastResult:null};
    if(s.idx+1<s.questions.length){
      this.sfx('select');
      this.setState({...common,screen:'quiz',session:{...s,idx:s.idx+1}},()=>{this._advanceBusy=false;});
    }else{
      const peers=this.unitPracticePeers(s.unitPractice);
      this.sfx('practiceClear');
      this.setState({...common,screen:'unit-finish',session:null,
        unitSummary:{...s.unitPractice,total:s.questions.length,peers:peers,reviewIndex:0}},()=>{this._advanceBusy=false;});
    }
  }
  leaveUnitPractice(){
    this.stopEnglishSpeech();
    const home=this.state.session?.unitPractice?.fromHome||this.state.unitSummary?.fromHome;
    this.setState({...this.freshQ(),session:null,lastResult:null,combo:0,answerCopy:null,unitSummary:null,
      unitChoice:home?null:this.state.unitChoice,screen:home?'start':'unit-picker'});
  }
  unitReviewVisual(q){
    const diagram=this.workedDiagram(q);
    if(diagram)return diagram;
    if(q.figure)return this.dataFigureView(q.figure);
    if(q.subtype==='kanji-picture')return this.kanjiPictureSvg(q.pictureId,q.pictureLabel||'かんじの え');
    if(q.soroban)return this.sorobanView({...q,soroban:{...q.soroban,kind:'read'}});
    if(q.isFracViz||q.topic==='frac')return this.fractionActivity(q,0)?.visual;
    if(['add','sub','mul','div'].includes(q.topic))return this.numberActivity(q,0)?.visual;
    const h=React.createElement;
    if(q.isOrder||q.isCount){
      const row=this.numberFigureRow(q),target=q.isOrder?(q.od==='みぎ'?q.oc-q.op:q.op-1):-1;
      return h('div',{className:'kt-unit-dots',role:'img','aria-label':row.ariaLabel,
        style:{gridTemplateColumns:'repeat('+(q.isOrder?row.cells.length:5)+',1fr)'}},
        ...row.cells.map((_,i)=>h('span',{key:i,className:!q.isOrder?'round':i===target?'target':''})));
    }
    let blocks=[];
    if(q.isGroups)blocks=Array.from({length:q.groupCount},()=>'●'.repeat(q.groupSize));
    else if(q.isMoney)blocks=q.moneyPieces.map(value=>value+'円');
    else if(q.isTape)blocks=q.tapeParts;
    else if(q.isTable)blocks=q.tableRows.map(row=>row.label+'　'+row.value);
    else if(q.isChart)blocks=q.rows.map(row=>row.label+'　'+row.count);
    else if(q.isMeasure)blocks=[q.m1,q.m2,q.m3].map((value,i)=>value?['あか','あお','きいろ'][i]+'　'+value:'').filter(Boolean);
    return blocks.length?h('div',{className:'kt-unit-blocks'},...blocks.map((value,i)=>
      h('span',{key:i},this.gradeText(q.grade,value)))):null;
  }
  unitPracticeReview(summary){
    const index=summary.reviewIndex,item=summary.missed[index];
    if(!item)return null;
    const q=item.q,suffix=q.grade>=7?'問目':'もんめ';
    return {number:item.number+suffix,label:item.label,prompt:this.promptRich(q),visual:this.unitReviewVisual(q),
      answer:this.questionRich(q,'answer',String(q.answer)),explanation:this.explanationRich(q),
      pages:summary.missed.map((row,i)=>({label:row.number+suffix,pressed:String(index===i),onClick:()=>{
        if(summary!==this.state.unitSummary||index===i)return;
        this.sfx('tap');
        this.setState({unitSummary:{...summary,reviewIndex:i}});
      }}))};
  }
  unitPracticeView(S){
    if(S.screen!=='unit-picker'&&S.screen!=='unit-finish')return null;
    const pick=S.unitChoice||{},summary=S.unitSummary,unit=this.curriculumUnit(summary?.id||pick.id);
    // Use the selected grade, even when the learner is revisiting another year.
    const grade=unit?.grade||pick.grade,secondary=grade>=7,labels=this.unitSubjectLabels(grade);
    const wording=secondary?{backLabel:'← 戻る',secondary:'true'}:{backLabel:'← もどる',secondary:'false'};
    // An old grade, subject or result button must not act on a newer page.
    // Screen names alone are shared by every grade and every practice set.
    const screen=S.screen;
    const onPage=action=>()=>{
      if(this.state.screen===screen&&this.state.unitChoice===pick&&this.state.unitSummary===summary)action();
    };
    const progress=this.unitReviewPresentation(unit,grade,onPage);
    wording.progress=progress;
    if(summary?.fromHome){
      wording.backLabel='← ホーム';
      progress.plan=null;
    }
    const back=onPage(()=>{if(summary?.fromHome)this.leaveUnitPractice();
      else if(summary||unit)this.openUnitPicker(pick.grade,pick.subject);
      else{this.sfx('select');this.setState({screen:'start',unitChoice:null});}});
    if(summary)return {...wording,finished:true,title:secondary?'練習の結果':'れんしゅう できたね！',back:back,
      unit:summary.book?this.gradeText(grade,summary.book):summary.fromHome?this.studyUnitLabel(unit):this.gradeText(grade,unit.label),
      scoreLabel:secondary?'初回に自力で正解':'ひとりで 1かいめに できた',
      score:(summary.total-summary.missed.length)+' / '+summary.total+(secondary?'問':'もん'),retry:summary.missed.length>0,
      review:this.unitPracticeReview(summary),hasPeers:summary.peers.length>0,
      reviewTitle:secondary?'解き方を振り返る':'ときかたを ふりかえろう',
      reasoning:secondary?'考え方':'かんがえかた',answerLabel:secondary?'解答':'こたえ',
      peerLabel:secondary?'同じ考え方で別の問題に挑戦（'+summary.peers.length+'問）':'にた もんだいを ひとりで とく（'+summary.peers.length+'もん）',
      onPeers:onPage(()=>this.startUnitPractice(summary.id,summary.stage,summary.peers)),
      retryLabel:secondary?'振り返った '+summary.missed.length+'問を解き直す':'おなじ '+summary.missed.length+'もんを もういちど',
      restartLabel:summary.fromHome?'':summary.book?(secondary?'同じ文章で3問解き直す':'おなじ おはなしで 3もん') :secondary?'同じレベルでもう一度':'おなじ レベルで もういちど',
      selectLabel:summary.fromHome?'おしまい ・ ホームへ':secondary?'別の単元を選ぶ':'ほかの たんげんを えらぶ',
      onRetry:onPage(()=>this.startUnitPractice(summary.id,summary.stage,summary.missed.map(row=>row.q))),
      onRestart:onPage(()=>summary.book?this.startLongReading(unit,summary.stage):this.startUnitPractice(summary.id,summary.stage))};
    wording.readings=this.longReadingPicker(pick,onPage);
    if(unit&&this.unitPracticeAvailable(unit))return {...wording,chooseLevel:true,title:secondary?'レベルを選ぶ':'レベルを えらぼう',unit:this.gradeText(grade,unit.label),back:back,
      games:this.unitGames(unit,pick,onPage),
      levelHelp:secondary?'数字が大きいほど難しくなります。':'すうじが おおきいほど むずかしいよ。',
      practiceHelp:secondary?'1回最大5問。練習記録は通常学習の成績や★に影響しません。':'1かい 5もんまで。できた かずを きろくするよ。★は かわらないよ。',
      stages:this.unitStages(unit).map(stage=>({label:'レベル '+stage,onClick:onPage(()=>this.startUnitPractice(unit.id,stage))}))};
    const units=this.curriculumData().units.filter(u=>this.unitPracticeAvailable(u));
    const gradeUnits=units.filter(u=>u.grade===pick.grade);
    return {...wording,chooseUnit:true,title:this.unitPracticeEntry(grade).title,back:back,empty:!units.length,
      gradeLabel:secondary?'学年　'+this.schoolGradeName(grade):'がくねん',subjectLabel:secondary?'教科':'きょうか',
      unitLabel:secondary?'練習する単元を選ぶ':'なにを れんしゅうする？',
      emptyLabel:secondary?'保護者設定で練習する教科を選んでください。':'おうちの ひとに、れんしゅうする きょうかを えらんでもらおう。',
      grades:[...new Set(units.map(u=>u.grade))].sort((a,b)=>a-b).map(g=>({
        label:g<=6?g+'ねん':g<=9?'中'+(g-6):'高'+(g-9),aria:g<=6?g+'ねんせい':this.schoolGradeName(g)+'生',
        pressed:String(pick.grade===g),onClick:onPage(()=>this.openUnitPicker(g,pick.subject))})),
      subjects:[...new Set(gradeUnits.map(u=>u.subjectId))].map(key=>({
        label:labels[key]||key,pressed:String(pick.subject===key),onClick:onPage(()=>this.openUnitPicker(pick.grade,key))})),
      units:gradeUnits.filter(u=>u.subjectId===pick.subject).map(u=>({
        progress:progress.labels[u.id]||'',
        label:this.gradeText(grade,u.label.replace(/^(?:小学|中学|高校)?[1-6]年\s*/,'')),
        onClick:onPage(()=>this.openUnitPicker(pick.grade,pick.subject,u.id))}))};
  }
  unitGames(unit,pick,onPage){
    // Let learners try the activities without drawing random questions,
    // creating a session or writing a unit result.
    const {topicId:topic,grade}=unit;
    const everyday=this.everydayGames(unit.id);
    if(!everyday.length&&(!['measure','shape','clock'].includes(topic)||grade>3||topic==='measure'&&grade===1))return null;
    const h=React.createElement,tool=this.state.learningTool;
    const sample=(name,prompt,extra)=>h('button',{type:'button','aria-haspopup':'dialog',onClick:onPage(()=>{
      if(this.state.learningTool)return;
      const question={topic,grade,prompt,...extra};
      this.setState({learningTool:{question,step:0,picker:pick,game:topic==='shape'||!!question.sampleGame}});
    })},name);
    const games=everyday.length?everyday.map(item=>sample(item.name,'',{unitId:unit.id,sampleGame:item.name})):topic==='shape'?[
        sample('さんかく クッキー','へんと かどを かざろう。',{figureKind:'triangle'}),
        sample('しかく クッキー','かどから かざろう。',{figureKind:'rectangle',partTask:'count-vertices',turnDegrees:20})
      ]:topic==='clock'?[
        sample('とけいゲーム','えきの とけいに あわせよう。',{isClock:true,ask:grade===1?'hour':'both',h:8,m:grade===1?0:35}),
        sample('カレンダーゲーム','金曜日 の つぎの ようびは？',{subtype:'weekday'}),
        grade>1?sample('タイマーゲーム',grade===2?'1時間 は 何分？':'2分 は 何秒？'):null
      ]:[
        sample('みずくみゲーム','1Lの すいとうに みずが 3dL。あと なんdL はいる？',
          {subtype:'capacity-fill',visual:{full:1,inside:3}}),
        sample('ものさしゲーム','ものさしの 3cmから 11cmまで、リボンは なんcm？',
          {subtype:'ruler-span',visual:{start:3,end:11}}),
        sample('どうぐゲーム','えんぴつの ながさ に あう たんいは？'),
        grade===3?sample('はかりゲーム','かごと みかんで 1200g。かごは 300g。みかんだけで なんg？',
          {subtype:'mass-net',visual:{whole:'1200g',first:'かご 300g'}}):null,
        grade===3?sample('おさんぽゲーム','いえから こうえんまで 1km200m。いって かえると なんm？',
          {subtype:'distance-return',visual:{distance:'1km200m'}}):null
      ];
    return h('section',{className:'kt-unit-games'},
      h('h3',null,grade>=7?'ゲームで試す':'ゲームで ためそう'),
      h('div',{className:'kt-unit-tabs'},...games),
      tool?.picker===pick?this.learningActivityView(tool.question,pick):null);
  }
  unitPracticeGarden(S){
    // The garden reflects completed work, not independent credit. A revealed
    // answer blooms only once the learner has finished the required correction.
    const finish=S.screen==='unit-finish',session=S.session;
    if(finish?!S.unitSummary:!session?.unitPractice)return null;
    const total=finish?S.unitSummary.total:session.questions.length;
    const resolved=S.screen==='feedback'&&!this.answerCopyPending();
    const count=finish?total:session.idx+Number(resolved);
    const secondary=(finish?S.unitChoice?.grade:session.questions[session.idx]?.grade)>=7;
    const frame=finish?'finish':resolved?'bloom':'grow',key=frame+'-'+total+'-'+count+'-'+secondary;
    // Typing and moving diagram controls do not change the progress illustration.
    if(this._unitGarden?.key===key)return this._unitGarden.image;
    const h=React.createElement,width=finish?352:total*48;
    const flowerColors=[['#ff8199','#c83b64'],['#66c6ff','#2573ac'],['#ffaf45','#cc620b'],['#b995ff','#7448bc'],['#ff91c4','#c23c86']];
    const plants=Array.from({length:total},(_,i)=>{
      const open=i<count,bud=frame==='grow'&&i===count;
      const [petal,rim]=flowerColors[i],x=width/2+(i-(total-1)/2)*48;
      const head=open?h('g',{className:finish||resolved&&i===count-1?'kt-unit-bloom':'',style:{animationDelay:finish?(40*i)+'ms':'0ms'}},
        ...Array.from({length:6},(_,n)=>h('ellipse',{key:n,rx:7,ry:10,cy:-9,fill:petal,stroke:rim,strokeWidth:1.2,transform:'rotate('+(n*60)+')'})),
        h('circle',{r:9,fill:'#ffe781',stroke:'#bd6c22',strokeWidth:1.4}),
        h('path',{d:'M-4 -2v1 M4 -2v1 M-3 3Q0 6 3 3',fill:'none',stroke:'#613527',strokeWidth:2,strokeLinecap:'round'})):
        bud?h('g',null,
          h('circle',{r:18,fill:'#fff1bd',stroke:'#c57919',strokeWidth:2,strokeDasharray:'4 3'}),
          h('path',{d:'M0 11C-13 11 -13 -5 0 -12C13 -5 13 11 0 11',fill:petal,stroke:rim,strokeWidth:2}),
          h('path',{d:'M-12 1Q-2 1 0 10Q3 1 12 1Q8 16 0 13Q-8 16 -12 1',fill:'#268262'})):null;
      return h('g',{key:i,transform:'translate('+x+' '+(finish?59+(i%2?5:-3):21)+')',
        'data-plant':open?'flower':bud?'bud':'sprout'},
        h('ellipse',{cy:29,rx:14,ry:3,fill:'#78b384',opacity:.58}),
        h('path',{d:open||bud?'M0 29V8':'M0 29V22',stroke:'#266e56',strokeWidth:3,strokeLinecap:'round'}),
        h('path',{d:'M0 26Q-15 27 -16 15Q-3 14 0 26 M0 26Q4 15 16 15Q15 27 0 26',fill:open||bud?'#50bb77':'#b4df98',stroke:'#368264',strokeWidth:1.6}),
        head);
    });
    const backdrop=finish?h('g',null,
      h('rect',{width:352,height:108,rx:20,fill:'#dbf4ff'}),
      h('circle',{cx:35,cy:28,r:16,fill:'#ffcf54'}),
      h('path',{d:'M29 28q2 -5 4 0 M37 28q2 -5 4 0 M32 32q3 4 6 0',stroke:'#814520',strokeWidth:1.8,strokeLinecap:'round',fill:'none'}),
      h('path',{d:'M99 29a9 9 0 0 1 11 -9a13 13 0 0 1 25 1a9 9 0 0 1 9 8Z M218 24a8 8 0 0 1 9 -7a11 11 0 0 1 21 2a8 8 0 0 1 9 5Z',fill:'#fff'}),
      h('path',{d:'M0 65Q55 36 145 68T352 56V88Q352 108 332 108H20Q0 108 0 88Z',fill:'#b5e6a7'}),
      h('path',{d:'M0 83Q92 60 177 78T352 69V88Q352 108 332 108H20Q0 108 0 88Z',fill:'#d9f6b6'}),
      h('path',{d:'M341 39C325 13 314 44 328 44S330 25 302 28',stroke:'#567b86',strokeWidth:1.8,strokeDasharray:'3 4',fill:'none'}),
      h('g',{transform:'translate(290 29) rotate(-12)'},
        h('path',{d:'M0 -3C-23 -17 -1 -27 0 -7C5 -27 24 -9 1 -2',fill:'white',stroke:'#4d889f',strokeWidth:1.4}),
        h('ellipse',{rx:11,ry:8,fill:'#ffcd4c',stroke:'#68462b',strokeWidth:1.7}),
        h('path',{d:'M1 -7V7 M6 -6V6 M-6 -1V0',stroke:'#68462b',strokeWidth:3,strokeLinecap:'round'}))):
      h('rect',{y:43,width:width,height:11,rx:6,fill:'#dff1c8'});
    const message=secondary?'問完了':'もん おわったよ。'+(finish?'はなが ぜんぶ さいたね！':'');
    const image=h('svg',{role:'img','aria-label':count+' / '+total+message,
      className:'kt-unit-garden',viewBox:'0 0 '+width+' '+(finish?108:56),focusable:'false'},backdrop,...plants);
    this._unitGarden={key:key,image:image};
    return image;
  }
  unitPracticeKeys(S){
    // The regular keyboard unit expects a physical keyboard. Supply touch keys
    // for both the question and its mandatory copy step in drill-only WebViews.
    if(!S.session?.unitPractice||this.cur()?.mode!=='type')return null;
    const copy=S.screen==='feedback'&&this.answerCopyPending();
    if(!copy&&S.screen!=='quiz')return null;
    const q=this.cur(),prefix=copy?this.answerCopyState().input:(S.typed||'');
    const guide=copy||q.difficulty<=2||S.typeMiss>=2;
    const next=guide?(copy?[q.answer]:(q.acceptedAnswers||[q.answer]))
      .map(word=>word.toLowerCase()).filter(word=>word.startsWith(prefix)).map(word=>word[prefix.length]):[];
    const h=React.createElement;
    return h('div',{className:'kt-unit-keys'},...['qwertyuiop','asdfghjkl','zxcvbnm'].map(row=>
      h('div',{key:row},...Array.from(row,ch=>h('button',{key:ch,type:'button',
        className:next.includes(ch)?'kt-unit-next-key':'',onClick:()=>{
          if(this.state.session!==S.session||this.state.screen!==S.screen)return;
          if(copy)this.answerCopyInput(ch);else this.typeKey(ch);
        }},ch.toUpperCase())))));
  }
""";

    private static string BuildUnitPracticeTemplate() => """
  <sc-if value="{{ unitPicker }}" hint-placeholder-val="{{ false }}">
    <div class="kt-unit-screen" data-screen-label="単元別とっくん" data-secondary="{{ unitPicker.secondary }}">
      <div class="kt-unit-heading">
        <button type="button" class="kt-drill-mode-back" onclick="{{ unitPicker.back }}">{{ unitPicker.backLabel }}</button>
        <h2>{{ unitPicker.title }}</h2>
        <span role="button" tabindex="0" onclick="{{ toggleMute }}" class="kt-sound-toggle" title="おと の オン/オフ" aria-label="音声のオン・オフ">{{ muteIcon }}</span>
      </div>
      <sc-if value="{{ unitPicker.progress.saveError }}" hint-placeholder-val="{{ false }}">
        <div class="kt-unit-plan" role="alert">
          <span>{{ unitPicker.progress.saveError }}</span>
          <button type="button" onclick="{{ unitPicker.progress.onRetrySave }}">{{ unitPicker.progress.retryLabel }}</button>
        </div>
      </sc-if>
      <sc-if value="{{ unitPicker.progress.plan }}" hint-placeholder-val="{{ false }}">
        <div class="kt-unit-plan">
          <div>
            <strong>{{ unitPicker.progress.plan.title }}</strong>
            <div>{{ unitPicker.progress.plan.description }}</div>
            <div>{{ unitPicker.progress.plan.next }}</div>
          </div>
          <button type="button" onclick="{{ unitPicker.progress.plan.onReview }}">{{ unitPicker.progress.plan.action }}</button>
        </div>
      </sc-if>
      <sc-if value="{{ unitPicker.chooseUnit }}" hint-placeholder-val="{{ false }}">
        <div class="kt-unit-caption">{{ unitPicker.gradeLabel }}</div>
        <div class="kt-unit-tabs kt-unit-grades" role="group" aria-label="{{ unitPicker.gradeLabel }}">
          <sc-for list="{{ unitPicker.grades }}" as="g" hint-placeholder-count="12">
            <button type="button" aria-pressed="{{ g.pressed }}" aria-label="{{ g.aria }}" onclick="{{ g.onClick }}">{{ g.label }}</button>
          </sc-for>
        </div>
        <div class="kt-unit-caption">{{ unitPicker.subjectLabel }}</div>
        <div class="kt-unit-tabs" role="group" aria-label="{{ unitPicker.subjectLabel }}">
          <sc-for list="{{ unitPicker.subjects }}" as="sub" hint-placeholder-count="3">
            <button type="button" aria-pressed="{{ sub.pressed }}" onclick="{{ sub.onClick }}">{{ sub.label }}</button>
          </sc-for>
        </div>
        <div class="kt-unit-caption">{{ unitPicker.unitLabel }}</div>
        <sc-if value="{{ unitPicker.empty }}" hint-placeholder-val="{{ false }}">
          <p>{{ unitPicker.emptyLabel }}</p>
        </sc-if>
        <div class="kt-unit-list">
          <sc-for list="{{ unitPicker.units }}" as="u" hint-placeholder-count="5">
            <button type="button" onclick="{{ u.onClick }}">{{ u.label }}
              <sc-if value="{{ u.progress }}" hint-placeholder-val="{{ false }}"><small>{{ u.progress }}</small></sc-if>
            </button>
          </sc-for>
        </div>
        {{ unitPicker.readings }}
        <button class="kt-unit-log" type="button" onclick="{{ unitPicker.progress.onLog }}">{{ unitPicker.progress.logLabel }}</button>
      </sc-if>
      <sc-if value="{{ unitPicker.chooseLevel }}" hint-placeholder-val="{{ false }}">
        <div class="kt-unit-summary">
          <h3>{{ unitPicker.unit }}</h3>
          <p>{{ unitPicker.levelHelp }}</p>
          <div class="kt-unit-tabs">
            <sc-for list="{{ unitPicker.stages }}" as="level" hint-placeholder-count="5">
              <button type="button" onclick="{{ level.onClick }}">{{ level.label }} ▶</button>
            </sc-for>
          </div>
          <p>{{ unitPicker.practiceHelp }}</p>
          {{ unitPicker.readings }}
          {{ unitPicker.games }}
        </div>
      </sc-if>
      <sc-if value="{{ unitPicker.finished }}" hint-placeholder-val="{{ false }}">
        <div class="kt-unit-summary kt-unit-result">
          <h3>{{ unitPicker.unit }}</h3>
          <div class="kt-unit-finish-line">
            {{ unitGarden }}
            <div><p>{{ unitPicker.scoreLabel }}</p><strong>{{ unitPicker.score }}</strong></div>
          </div>
          <sc-if value="{{ unitPicker.retry }}" hint-placeholder-val="{{ false }}">
            <section class="kt-unit-review" aria-label="{{ unitPicker.reviewTitle }}">
              <h3>{{ unitPicker.reviewTitle }}</h3>
              <div class="kt-unit-tabs" role="group" aria-label="{{ unitPicker.reviewTitle }}">
                <sc-for list="{{ unitPicker.review.pages }}" as="page" hint-placeholder-count="2">
                  <button type="button" aria-pressed="{{ page.pressed }}" onclick="{{ page.onClick }}">{{ page.label }}</button>
                </sc-for>
              </div>
              <div class="kt-unit-review-body" aria-live="polite">
                <p class="kt-unit-review-label">{{ unitPicker.review.number }}　{{ unitPicker.review.label }}</p>
                <div class="kt-unit-review-prompt">{{ unitPicker.review.prompt }}</div>
                <sc-if value="{{ unitPicker.review.visual }}" hint-placeholder-val="{{ false }}">
                  <div class="kt-unit-review-art">{{ unitPicker.review.visual }}</div>
                </sc-if>
                <div class="kt-unit-review-how">
                  <h4>{{ unitPicker.reasoning }}</h4>
                  <div>{{ unitPicker.review.explanation }}</div>
                </div>
                <div class="kt-unit-review-answer">{{ unitPicker.answerLabel }}　<b>{{ unitPicker.review.answer }}</b></div>
              </div>
            </section>
            <button type="button" class="kt-unit-primary" onclick="{{ unitPicker.onRetry }}">{{ unitPicker.retryLabel }}</button>
            <sc-if value="{{ unitPicker.hasPeers }}" hint-placeholder-val="{{ false }}">
              <button type="button" class="kt-unit-peer" onclick="{{ unitPicker.onPeers }}">{{ unitPicker.peerLabel }}</button>
            </sc-if>
          </sc-if>
          <sc-if value="{{ unitPicker.restartLabel }}" hint-placeholder-val="{{ false }}">
            <button type="button" onclick="{{ unitPicker.onRestart }}">{{ unitPicker.restartLabel }}</button>
          </sc-if>
          <button type="button" onclick="{{ unitPicker.back }}">{{ unitPicker.selectLabel }}</button>
        </div>
      </sc-if>
    </div>
  </sc-if>
""";

    private static string BuildUnitPracticeStyle() => """
<style id="kt-unit-practice">
""" + "\n" + LongReadingPracticeStyle + "\n" + """
  .kt-unit-plan{display:flex;align-items:center;justify-content:space-between;flex-wrap:wrap;gap:8px 16px;padding:12px 16px;margin:10px auto;border-radius:14px;background:#edf5ff;color:#20476a;line-height:1.7;font-size:clamp(16px,2vw,19px);overflow-wrap:anywhere;}
  .kt-unit-plan>div{min-width:0;}
  .kt-unit-plan[role=alert]{background:#fff2da;color:#783d00;}
  .kt-unit-list small{display:block;font-size:15px;font-weight:600;color:#325870;}
  .kt-unit-log{margin-top:14px;}
  .kt-unit-entry,.kt-unit-screen button:where(:not(.kt-tool button)),.kt-unit-keys button{cursor:pointer;color:#265674;background:#fff;border:3px solid #bad6e7;border-radius:16px;font:inherit;font-size:19px;font-weight:800;padding:9px 15px;min-height:48px;line-height:1.4;}
  .kt-unit-entry{display:flex;flex-wrap:wrap;align-items:center;justify-content:space-between;gap:3px 12px;flex:1 0 100%;color:#224f80;background:#e8f4ff;border-color:#90c6f3;text-align:left;}
  .kt-unit-entry span+span{font-size:16px;}
  .kt-unit-entry:focus-visible,.kt-unit-screen button:focus-visible,.kt-unit-keys button:focus-visible{outline:4px solid #185b92;outline-offset:2px;}
  .kt-unit-screen{box-sizing:border-box;width:min(100%,1060px);margin:0 auto;min-height:100vh;padding:24px clamp(12px,3vw,34px);color:#39342d;}
  .kt-unit-heading{display:flex;gap:12px;align-items:center;justify-content:space-between;margin-bottom:20px;}
  .kt-unit-heading h2{margin:0;font-size:clamp(20px,3vw,30px);}
  .kt-unit-caption{font-weight:900;font-size:19px;margin:20px 0 8px;}
  .kt-unit-tabs{display:flex;gap:8px;flex-wrap:wrap;justify-content:center;}
  .kt-unit-tabs button{flex:1 1 auto;padding:8px 12px;}
  .kt-unit-grades{display:grid;grid-template-columns:repeat(12,minmax(0,1fr));}
  .kt-unit-tabs.kt-unit-grades button{min-width:0;padding-inline:2px;white-space:nowrap;}
  @media(max-width:960px){.kt-unit-grades{grid-template-columns:repeat(6,minmax(0,1fr));}}
  @media(max-width:460px){.kt-unit-grades{grid-template-columns:repeat(3,minmax(0,1fr));}}
  .kt-unit-screen[data-secondary="true"] :is(.kt-unit-list button,.kt-unit-summary){overflow-wrap:anywhere;}
  .kt-unit-tabs [aria-pressed="true"],.kt-unit-screen .kt-unit-primary{color:white;background:#266ca4;border-color:#1c5481;}
  .kt-unit-list{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(216px,100%),1fr));gap:12px;}
  .kt-unit-list button{background:#fff;border-color:#78c7b5;color:#20574e;min-height:75px;box-shadow:0 4px 0 #badfd5;font-size:22px;line-height:1.65;}
  /* Use the spare width beside the grade and subject captions. Keep the
     review plan, unit progress and record button on the same desktop page. */
  @media (min-width:961px){
    .kt-unit-screen:has(> .kt-unit-grades){
      width:min(100%,1510px);padding-block:16px;
      display:grid;grid-template-columns:9em minmax(0,1fr);
      align-content:start;align-items:center;gap:12px 16px;
      & > *{grid-column:1/-1;margin:0}
      & > .kt-unit-caption:has(+ .kt-unit-tabs){grid-column:1}
      & > .kt-unit-tabs{grid-column:2}
      & .kt-unit-list button{padding:6px 10px;min-height:60px;font-size:19px}
      & .kt-unit-tabs button{font-size:clamp(15px,1.4vw,19px)}
      & .kt-unit-log{justify-self:start;margin-top:4px}
    }
  }
  .kt-unit-summary{display:flex;flex-direction:column;gap:18px;max-width:770px;margin:6vh auto 0;padding:clamp(14px,3vw,30px);background:#fff;border:4px solid #f0e2c8;border-radius:28px;text-align:center;font-size:20px;}
  .kt-unit-summary h3,.kt-unit-summary p{margin:0;}
  @media (min-width:961px) and (max-height:820px){
    .kt-unit-screen{padding-block:12px;}
    .kt-unit-screen:has(> .kt-unit-grades){padding-block:10px;}
    .kt-unit-heading{margin-bottom:10px;}
    .kt-unit-summary{margin-top:12px;gap:10px;padding:14px 20px;font-size:18px;}
    .kt-unit-summary .kt-reading-shelf{margin-top:4px;padding-top:10px;}
  }
  .kt-unit-finish-line{display:flex;gap:10px 20px;align-items:center;justify-content:center;flex-wrap:wrap;}
  .kt-unit-finish-line strong{font-size:36px;color:#177053;}
  .kt-unit-garden{display:block;pointer-events:none;width:100%;max-width:248px;height:44px;min-width:0;margin-inline:auto;}
  .kt-unit-finish-line .kt-unit-garden{max-width:352px;height:auto;margin:0;}
  .kt-unit-feedback-line{display:flex;align-items:center;gap:8px;width:min(100%,470px);min-width:0;padding-inline-end:56px;box-sizing:border-box;}
  .kt-unit-feedback-line .kt-unit-quit{flex:none;}
  [data-unit-practice="true"] .kt-unit-meter{min-width:0;height:44px!important;background:none!important;border:0!important;}
  [data-unit-practice="true"] .kt-unit-meter>span{display:none!important;}
  .kt-unit-bloom{transform-box:fill-box;transform-origin:center;animation:kt-unit-blossom .34s ease-out both;}
  @keyframes kt-unit-blossom{from{transform:scale(.64) rotate(-9deg)}68%{transform:scale(1.07) rotate(2deg)}to{transform:scale(1) rotate(0)}}
  @media(prefers-reduced-motion:reduce){.kt-unit-bloom{animation:none!important;}}
  .kt-unit-summary .kt-unit-tabs button:not([aria-pressed="true"]){background:#e8f4ff;}
  .kt-unit-games{border-top:2px solid #f0e2c8;padding-top:14px;color:#105554;}
  .kt-unit-games>.kt-unit-tabs{justify-content:center;margin-top:10px;}
  .kt-unit-games>.kt-unit-tabs button:not([aria-pressed="true"]){background:#dff8ef;border-color:#69b7a2;color:#125d53;}
  .kt-unit-result{margin-top:15px;gap:12px;}
  .kt-unit-result button.kt-unit-peer{color:#155846;background:#e4faf2;border-color:#66b59c;}
  .kt-unit-review{min-width:0;border-block:2px solid #d7e7ef;padding:15px 0;}
  .kt-unit-review h3{font-size:clamp(18px,4.5vw,24px);text-wrap:balance;}
  .kt-unit-review .kt-unit-tabs{margin:12px 0;}
  .kt-unit-review .kt-unit-tabs button{flex-grow:0;}
  .kt-unit-review-body{display:grid;grid-template-columns:minmax(0,1fr);gap:12px;line-height:1.75;overflow-wrap:anywhere;font-size:clamp(17px,3vw,21px);}
  .kt-unit-review-label{font-size:17px;font-weight:800;color:#245e7c;}
  .kt-unit-review-prompt,.kt-unit-review-answer,.kt-unit-review-how,.kt-unit-review-art{overflow-x:auto;}
  .kt-unit-review-prompt{font-weight:800;white-space:pre-line;text-align:start;}
  .kt-unit-review-how{background:#fff7dd;border-radius:14px;padding:12px 14px;text-align:start;}
  .kt-unit-review-how h4{margin:0 0 3px;color:#815211;font-size:17px;}
  .kt-unit-review-answer{font-size:1.12em;color:#13634e;}
  .kt-unit-review-art>svg{max-width:min(100%,480px);height:auto;}
  @media (min-width:961px){
    .kt-unit-screen:has(.kt-unit-result .kt-unit-review){
      width:min(100%,1500px);height:100dvh;padding-block:12px;
      display:grid;grid-template-rows:auto minmax(0,1fr);
      & .kt-unit-heading{margin-bottom:10px}
    }
    .kt-unit-result:has(.kt-unit-review){
      display:grid;grid-template-columns:minmax(0,2fr) minmax(0,3fr);
      grid-template-rows:repeat(6,auto);align-content:center;align-items:center;
      max-width:none;margin:0;gap:8px 18px;padding:14px 18px;font-size:18px;
      & > *{grid-column:1}
      & > button{font-size:17px;padding:6px 10px}
      & .kt-unit-finish-line{gap:4px}
      & .kt-unit-garden{max-height:12vh}
      & .kt-unit-review{
        grid-area:1/2/7/3;align-self:stretch;border:0;padding:0;
        display:grid;grid-template-rows:auto auto minmax(0,1fr);min-height:0;
      }
      & .kt-unit-review-body{overflow:auto;align-content:start;font-size:17px;line-height:1.55;gap:8px;padding-inline:8px}
      & .kt-unit-review-art>svg{max-height:32vh}
      & .kt-unit-review .kt-unit-tabs{margin:6px 0}
    }
  }
  .kt-unit-review-art .kt-soroban-bead{padding:3px 0;background:transparent;min-height:0;border:0;cursor:default;}
  .kt-unit-blocks{display:flex;justify-content:center;flex-wrap:wrap;gap:6px;}
  .kt-unit-blocks span{padding:3px 8px;color:#235d76;background:#e2f1fa;border:2px solid #87bddb;border-radius:12px;}
  .kt-unit-dots{display:grid;gap:4px;inline-size:fit-content;max-inline-size:100%;margin:auto;}
  .kt-unit-dots span{display:block;width:clamp(16px,5.5vw,26px);aspect-ratio:1;border-radius:5px;background:#cfe3f7;border:2px solid #7aadd5;}
  .kt-unit-dots .target,.kt-unit-dots .round{background:#f2a03d;border-color:#aa650c;}
  .kt-unit-dots .round{border-radius:50%;}
  [data-unit-practice="true"] :is(.kt-feedback-xp,.kt-feedback-rewards){display:none!important;}
  [data-primary-practice="true"] .kt-feedback-score{display:none!important;}
  [data-screen-label="出題"][data-unit-practice="true"] .kt-drill-mode-back{padding:0;}
  [data-unit-practice="true"] .kt-unit-quit{align-self:flex-start;justify-self:start;font-size:16px;min-height:40px;}
  .kt-unit-keys{display:flex;flex-direction:column;gap:6px;width:min(100%,580px);margin:8px auto;}
  .kt-unit-keys>div{display:flex;justify-content:center;gap:clamp(2px,.6vw,7px);}
  .kt-unit-keys button{width:9%;min-width:0;padding:4px 0;font-size:clamp(16px,4vw,22px);border-radius:8px;border-width:2px;}
  .kt-unit-keys .kt-unit-next-key{border-color:#b34e0f;background:#ffe2a6;color:#6e2c03;text-decoration:underline;}
  @media(max-width:650px){
    .kt-unit-heading{flex-wrap:wrap;margin-bottom:5px;gap:6px;}
    .kt-unit-heading h2{flex-basis:100%;order:2;margin-top:8px;}
    .kt-unit-caption{margin-top:14px;font-size:17px;}
    .kt-unit-tabs{gap:5px;}
    .kt-unit-tabs button{font-size:17px;padding:6px 11px;}
    .kt-unit-grades button{min-height:44px;}
    .kt-unit-screen[data-secondary="true"] .kt-unit-list{grid-template-columns:1fr;}
    .kt-unit-list{grid-template-columns:repeat(auto-fit,minmax(min(142px,100%),1fr));gap:9px;}
    .kt-unit-list button{font-size:18px;padding:6px;}
    [data-screen-label="出題"][data-unit-practice="true"]{padding:12px 10px 26px!important;}
    [data-screen-label="出題"][data-unit-practice="true"]>div:first-child{gap:8px!important;}
    [data-screen-label="出題"][data-unit-practice="true"]>div:first-child>span:not(.kt-sound-toggle){display:none!important;}
  }
</style>
""";
}
