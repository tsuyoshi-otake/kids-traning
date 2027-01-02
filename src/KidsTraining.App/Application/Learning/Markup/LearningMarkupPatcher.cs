using System.Globalization;
using System.Text.Json;
using KidsTraining.App.Domain.Learning;
using KidsTraining.App.Domain.ParentControl;

namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static readonly string BeginnerMasteryObjectMarkup = BuildBeginnerMasteryObjectMarkup();
    private static readonly string BeginnerMasteryMarkup = "mastery:" + BeginnerMasteryObjectMarkup;

    public static string Apply(string markup, string profileName, string parentPassword)
    {
        markup = ReplaceRequired(markup, "screen:'profile', profileIdx:0,", "screen:'start', profileIdx:0,", StringComparison.Ordinal);
        markup = ReplaceRequired(markup,
            "unlockPC(){this.sfx('unlock');this.setState({screen:'profile',session:null,combo:0,pin:'',emergencyDone:false});}",
            "unlockPC(){this.sfx('unlock');this.setState({screen:'start',session:null,combo:0,pin:'',emergencyDone:false});if(window.chrome&&window.chrome.webview&&typeof window.chrome.webview.postMessage==='function')window.chrome.webview.postMessage('kidsTraining.unlock');}",
            StringComparison.Ordinal);
        markup = PatchBeginnerProgression(markup);
        markup = PatchParentPassword(markup, parentPassword);

        return ReplaceBundledProfiles(markup, profileName);
    }

    private static string PatchParentPassword(string markup, string parentPassword)
    {
        var password = ParentPin.FromOrDefault(parentPassword).Value;
        markup = ReplaceRequired(markup,
            "pinPress(d){if(this.state.emergencyDone||this.state.pin.length>=4)return;",
            $"parentPin(){{try{{return localStorage.getItem('kt_parent_pin_v1')||'{password}';}}catch{{return '{password}';}}}}\n  pinPress(d){{if(this.state.emergencyDone||this.state.pin.length>=4)return;",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "const ok=np==='1234';", "const ok=np===this.parentPin();", StringComparison.Ordinal);
        return markup;
    }

    private static string PatchBeginnerProgression(string markup)
    {
        markup = ReplaceRequired(markup,
            "mastery:{add:.5,sub:.5,mul:.5,clock:.5,kokugo:.5,hissan:.5}",
            BeginnerMasteryMarkup,
            StringComparison.Ordinal);

        markup = ReplaceRequired(markup,
            "    mul:{label:'かけざん',color:'#1fa39a'},",
            "    mul:{label:'九九・かけ算',color:'#1fa39a'},",
            StringComparison.Ordinal);

        markup = ReplaceRequired(markup,
            "defaultSettings(){return {topics:{add:true,sub:true,hissan:true,mul:true,clock:true,kokugo:true},count:this.props.questionCount??10,pass:this.props.passLine??8};}",
            "defaultSettings(){return {topics:{add:true,sub:true,hissan:true,mul:true,clock:true,kokugo:true,moji:true,measure:true,kazu:true,shape:true,div:true,frac:true,chart:true,story:true,bun:true,goi:true,dokkai:true,eigo:true,money:true,groups:true,order:true,soroban:true,shakai:true,rika:true,gijutsu:true,sougou:true,keyboard:true},count:this.props.questionCount??30,pass:this.props.passLine??23,preferSchoolGrade:false};}",
            StringComparison.Ordinal);

        markup = ReplaceRequired(markup,
            "countDelta(d){this.sfx('tap');const s=this.state.settings;const count=this.clamp(s.count+d,4,15);this.setSettings({count:count,pass:Math.min(s.pass,count)});}",
            "countDelta(d){this.sfx('tap');const s=this.state.settings;const prev=this.clamp(Number(s.count)||30,10,50);const count=this.clamp(Math.round((prev+d*5)/5)*5,10,50);if(count===prev)return;const ratio=this.clamp((Number(s.pass)||23)/prev,0,1);this.setSettings({count:count,pass:this.clamp(Math.round(count*ratio),1,count)});}",
            StringComparison.Ordinal);

        markup = ReplaceRequired(markup,
            "    kokugo:{label:'こくご',color:'#d2691e'},\n  };",
            "    kokugo:{label:'こくご',color:'#d2691e'},\n    moji:{label:'もじ',color:'#4f7edb'},\n    measure:{label:'たんい',color:'#3aa655'},\n    kazu:{label:'かず',color:'#c2891f'},\n    shape:{label:'かたち',color:'#9a4fd6'},\n    div:{label:'わりざん',color:'#0f8fbf'},\n    frac:{label:'ぶんすう',color:'#d64f8e'},\n    chart:{label:'グラフ',color:'#5a8f29'},\n    story:{label:'ぶんしょうだい',color:'#8a6d3b'},\n    bun:{label:'ぶん',color:'#7a5cd6'},\n    goi:{label:'ことば',color:'#2f9e8f'},\n    dokkai:{label:'よみとり',color:'#c2503f'},\n    eigo:{label:'えいご',color:'#2563eb'},\n    money:{label:'おかね',color:'#b7791f'},\n    groups:{label:'おなじかず',color:'#0f8f78'},\n    order:{label:'しきのじゅんじょ',color:'#8b5cf6'},\n    soroban:{label:'そろばん',color:'#8b6f47'},\n    shakai:{label:'しゃかい',color:'#9c6b30'},\n    rika:{label:'りか',color:'#16846b'},\n    sougou:{label:'そうごう',color:'#6b5bb5'},\n    keyboard:{label:'キーボード',color:'#0d9488'},\n  };",
            StringComparison.Ordinal);
        markup = ReplaceRequired(
            markup,
            "    rika:{label:'りか',color:'#16846b'},",
            "    rika:{label:'りか',color:'#16846b'},\n    gijutsu:{label:'技術',color:'#4b6b45'},",
            StringComparison.Ordinal);

        markup = ReplaceRequired(markup,
            "buildCalib(){const order=['add','sub','hissan','mul','kokugo'];return order.map(t=>{const q=this.genFor(t);return{q:q,choices:this.calibChoicesFor(q)};});}",
            BuildPlacementQuestionsScript(),
            StringComparison.Ordinal);

        markup = ReplaceBlock(
            markup,
            "calibAnswer(c){",
            "\n\n  genAdd(){",
            BuildCalibrationAnswerScript());

        // pick4 originally padded missing distractors with the answer plus invisible
        // ideographic spaces, producing a choice that looks identical to the correct
        // one but counts as wrong. Return fewer choices instead of fake duplicates.
        markup = ReplaceRequired(markup,
            "pick4(ans,pool){const s=new Set([ans]);const out=[ans];for(const x of pool){if(out.length>=4)break;if(!s.has(x)){s.add(x);out.push(x);}}let k=1;while(out.length<4){const v=ans+'　'.repeat(k);if(!s.has(v)){s.add(v);out.push(v);}k++;}return this.shuffle(out);}",
            "pick4(ans,pool){const a=String(ans),s=new Set([a]),out=[a];for(const x of pool||[]){if(out.length>=4)break;const v=String(x);if(!s.has(v)){s.add(v);out.push(v);}}if(out.length<4){const n=Number(a);if(a.trim()!==''&&Number.isInteger(n))for(let d=1;d<=12&&out.length<4;d++)for(const c of [n+d,n-d]){if(c<0||out.length>=4)continue;const v=String(c);if(!s.has(v)){s.add(v);out.push(v);}}}return this.shuffle(out);}",
            StringComparison.Ordinal);

        markup = PatchRewardSystem(markup);

        markup = ReplaceBlock(
            markup,
            "genAdd(){",
            "\n  genSub(){",
            BuildGenAddScript());

        markup = ReplaceBlock(
            markup,
            "genSub(){",
            "\n  genHissan(){",
            BuildGenSubScript());

        markup = ReplaceBlock(
            markup,
            "genHissan(){",
            "\n  hissanAdd(",
            BuildGenHissanScript());

        markup = ReplaceBlock(
            markup,
            "pickMul(){",
            "\n  pick4(",
            BuildPickMulScript());

        markup = ReplaceBlock(
            markup,
            "clockExplain(h,m,ask,a){",
            "\n  pickKokugo(){",
            BuildClockQuestionScript() + "\n" +
            BuildMeasureQuestionScript() + "\n" +
            BuildNumberQuestionScript() + "\n" +
            BuildShapeQuestionScript() + "\n" +
            BuildDivisionQuestionScript() + "\n" +
            BuildFractionQuestionScript() + "\n" +
            BuildChartQuestionScript() + "\n" +
            BuildStoryQuestionScript() +
            EarlyMathApplicationsScript + BuildSupplementalMathScript());

        markup = ReplaceBlock(
            markup,
            "pickKokugo(){",
            "\n  genFor(k){",
            BuildKanjiCurriculumScript() + "\n  " +
            BuildJapaneseQuestionScript() + "\n" +
            BuildReadingQuestionScript() + "\n" +
            BuildEnglishQuestionScript() + "\n  " +
            BuildCrossCurriculumScript());

        markup = ReplaceRequired(markup,
            "genFor(k){return k==='add'?this.genAdd():k==='sub'?this.genSub():k==='hissan'?this.genHissan():k==='mul'?this.pickMul():k==='clock'?this.pickClock():this.pickKokugo();}",
            "curriculumBankPool(unit,stage){const actual=this.canonicalUnitStage(unit,stage),pool=[];for(const item of unit.questions||[])if((Number(item.stage)||1)===actual)pool.push(item);return pool;}\n  pickCurriculumBank(unit,stage,itemOverride){const pool=this.curriculumBankPool(unit,stage);if(!pool.length)throw new Error('No curriculum questions for '+unit.id);const item=itemOverride||pool[this.rand(0,pool.length-1)],q=this.activityChoice(unit.topicId,item.prompt,item.answer,item.distractors,item.explanation,item.activityPrompt);if(item.skill)q.skill=item.skill;if(item.reading)q.reading=item.reading;q.writtenArithmetic=!!item.writtenArithmetic;q.readingTarget=item.readingTarget||null;q.figure=item.figure||null;if(item.diagram)q.diagram=item.diagram;if(unit.topicId==='eigo')q.speakChoices=q.choices.every(c=>this.isEnglishChoice(c));if(item.display){const authored=[item.answer].concat(item.distractors||[]),presented=[item.display.answer].concat(item.display.choices||[]),displayChoices=q.choices.map(choice=>{const index=authored.findIndex(value=>String(value)===String(choice));return index>=0?presented[index]:null;});q.display={...item.display,choices:displayChoices};}return q;}\n  genFor(k,p,stageOverride,bankItem,focus){const id=this.resolveUnitId(p,k),unit=this.curriculumUnit(id);if(!unit)throw new Error('Unknown curriculum unit '+k);const requested=Number(stageOverride),stage=this.canonicalUnitStage(unit,Number.isFinite(requested)?requested:this.reviewStage(p,id)),sp=this.profileAtStage(p,id,stage),g=unit.generatorKey;if(focus)sp._practiceFocus=focus;const q=g==='curriculum-bank'?this.pickCurriculumBank(unit,stage,bankItem):g==='add'?this.genAdd(sp):g==='sub'?this.genSub(sp):g==='hissan'?this.genHissan(sp):g==='mul'?this.pickMul(sp):g==='clock'?this.pickClock(sp):g==='measure'?this.pickMeasure(sp):g==='kazu'?this.pickKazu(sp):g==='shape'?this.pickShape(sp):g==='div'?this.pickDiv(sp):g==='frac'?this.pickFrac(sp):g==='chart'?this.pickChart(sp):g==='story'?this.pickStory(sp):g==='money'?this.pickMoney(sp):g==='groups'?this.pickGroups(sp):g==='order'?this.pickOrder(sp):g==='soroban'?this.pickSoroban(sp):g==='shakai'?this.pickShakai(sp):g==='rika'?this.pickRika(sp):g==='sougou'?this.pickSougou(sp):g==='kokugo'?this.pickKokugo(sp):g==='bun'?this.pickBun(sp):g==='goi'?this.pickGoi(sp):g==='dokkai'?this.pickDokkai(sp):g==='eigo'?this.pickEigo(sp):g==='keyboard'?this.pickKeyboard(sp):this.pickMoji(sp);q.difficulty=stage;q.grade=unit.grade;q.unitGrade=unit.grade;q.unitId=unit.id;q.topic=unit.topicId;q.unitLabel=unit.label;q.assessmentMode=unit.assessmentMode;return q;}",
            StringComparison.Ordinal);
        markup = ReplaceBlock(
            markup,
            "weightedPick(p){",
            "\n  total(){",
            BuildProgressionScript());

        markup = ReplaceRequired(markup,
            "buildSession(p,attempt){const n=this.total(),qs=[];for(let i=0;i<n;i++)qs.push(this.genFor(this.weightedPick(p)));return{questions:qs,idx:0,correct:0,attempt:attempt,startStars:p.stars};}",
            string.Join("\n", BuildSessionScript(), LearningStepScript, PracticeReviewScript, MemoryPacingScript, TutorPracticeScript, TutorGuidanceScript,
                FoundationScript, PrimaryFoundationScript, SecondaryFoundationScript, SkillBasisScript, SkillCheckScript,
                EarlyNumberCheckScript, EarlyMeasureCheckScript, EarlyWordCheckScript, PrimaryUpperCheckScript, SecondaryCheckScript),
            StringComparison.Ordinal);

        markup = ReplaceBlock(
            markup,
            "next(){",
            "\n  retry(){",
            "next(){this.sfx('select');const s=this.state.session;if(s.idx>=s.rolePlan.length-1){const pass=this.sessionPassOutcome(this.curP(),s).pass;if(pass)setTimeout(()=>this.sfx('clear'),280);this.setState({screen:pass?'clear':'retry'});}else{const nextIndex=s.idx+1,p=this.curP(),q=this.generateSessionQuestion(p,s,s.rolePlan[nextIndex]);s.questions[nextIndex]=q;s.idx=nextIndex;this.setState({screen:'quiz',...this.freshQ()});}}");

        markup = ReplaceBlock(
            markup,
            "lvl(p){",
            "\n\n  selectProfile",
            "skillLevel(p){const values=Object.values(p.mastery||{}).map(v=>Number(v)).filter(v=>Number.isFinite(v));const avg=this.skillAverage(p),top=values.length?Math.max(...values):0.05,stars=Math.min(Number(p.stars)||0,180);const score=Math.min(1,avg*0.45+top*0.35+stars/320);return Math.max(1,Math.min(5,Math.floor(score*5)));}\n  xpLevel(p){return Math.max(1,Math.floor((Number(p&&p.xp)||0)/100)+1);}\n  lvl(p){return 'レベル '+this.xpLevel(p);}");

        markup = ReplaceRequired(markup,
            "const weakKeys=Object.keys(T).filter(k=>p.mastery[k]<0.5);",
            "const progression=this.progressionView(p);\n    const weakKeys=Object.keys(T).filter(k=>progression.weakTopicIds.has(k));",
            StringComparison.Ordinal);

        markup = ReplaceRequired(markup,
            "const m=p.mastery[k];const pct=Math.round(m*100);const weak=m<0.5;const status=m>=0.75?'とくい':m>=0.5?'ふつう':'にがて';const bc=m>=0.75?'#3aa655':m>=0.5?'#9fd17a':'#ff8a8a';const sc2=m<0.5?'#d2503f':'#6b5e45';",
            "const m=Number(p.mastery[k])||0.05;const pct=Math.round(m*100);const masteryLevel=this.topicStage(p,k);const weak=masteryLevel<=2;const available=this.allowedTopics(p).includes(k);const achieved=this.topicComplete(p,k),ready=this.topicReady(p,k),due=this.topicDue(p,k);const status=(!available?'対象外':ready?'じりつ':due?'ふくしゅう':achieved?'さいかくにん':'れんしゅう')+(achieved?' ★':'');const levelColors=['#ff8a8a','#f2a03d','#e0c13d','#79b85a','#3aa655'];const bc=available?levelColors[masteryLevel-1]:'#d8d1c4';const sc2=!available?'#9a9388':ready?'#2f7d44':'#6b5e45';",
            StringComparison.Ordinal);

        markup = ReplaceRequired(markup,
            "const available=this.allowedTopics(p).includes(k);",
            "const available=progression.availableTopicIds.has(k),introduced=progression.introducedTopicIds.has(k);",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup,
            "const status=(!available?'対象外':ready?",
            "const status=(!available?'対象外':!introduced?'これから':ready?",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup,
            "const bc=available?levelColors[masteryLevel-1]:'#d8d1c4';const sc2=!available?",
            "const bc=introduced?levelColors[masteryLevel-1]:'#d8d1c4';const sc2=!available||!introduced?",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "const masteryLevel=this.topicStage(p,k);",
            "const masteryLevel=this.topicLearningStage(p,k);",
            StringComparison.Ordinal);
        markup = ReplaceRequired(
            markup,
            "const achieved=this.topicComplete(p,k),ready=this.topicReady(p,k),due=this.topicDue(p,k);",
            "const achieved=this.topicMastered(p,k),complete=this.topicComplete(p,k),ready=this.topicReady(p,k),due=this.topicDue(p,k),retaining=complete&&!achieved,retentionStep=this.topicStat(p,k).retentionStep||0;",
            StringComparison.Ordinal);
        markup = ReplaceRequired(
            markup,
            "const currentLearningUnit=this.curriculumUnit(this.nextCurriculumTopic(p));",
            "const currentLearningUnit=this.curriculumUnit(progression.nextTopic);",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "const status=", "const legacyStatus=", StringComparison.Ordinal);
        markup = ReplaceRequired(
            markup,
            "const levelColors=['#ff8a8a','#f2a03d','#e0c13d','#79b85a','#3aa655'];",
            "const status=(!available?'対象外':!introduced?'これから':ready?'定着':due?'復習':retaining?'定着確認 '+retentionStep+'/3':achieved?'再確認':'練習')+(achieved?' ★':'');const levelColors=['#ff8a8a','#f2a03d','#e0c13d','#79b85a','#3aa655','#5470c6'];",
            StringComparison.Ordinal);

        markup = ReplaceRequired(markup,
            "const gradeOpts=[1,2,3,4,5,6].map(g=>({label:g+'年',",
            "const gradeOpts=Array.from({length:" + CurriculumPolicy.MaximumGrade + "},(_,i)=>i+1).map(g=>({label:this.schoolGradeName(g),",
            StringComparison.Ordinal);

        markup = PatchEducationalPersistence(markup);
        markup = PatchLearningProgressReset(markup);

        markup = ReplaceRequired(markup,
            "gradeLabel:pr.grade+'年生'",
            "gradeLabel:this.gradeLabel(pr)",
            StringComparison.Ordinal);

        markup = ReplaceRequired(markup,
            "profileGrade:p.grade+'年生'",
            "profileGrade:this.gradeLabel(p)",
            StringComparison.Ordinal);

        markup = ReplaceRequired(markup,
            "        <div style=\"display:flex; align-items:center; gap:14px;\">\n          <div style=\"{{ avatarStyle }}\">{{ profileInitial }}</div>\n          <div>",
            "        <div style=\"display:flex; align-items:center;\">\n          <div>",
            StringComparison.Ordinal);

        markup = PatchArithmeticVisuals(markup);
        markup = PatchEnglishSpeech(markup);
        markup = PatchLearningAccessibility(markup);
        markup = PatchQuestionFurigana(markup);
        markup = PatchLayoutAndTypography(markup);
        markup = PatchQuestionMetadata(markup);
        markup = PatchKeyboardQuestion(markup);
        markup = PatchWrittenArithmetic(markup);
        markup = PatchDataFigures(markup);
        markup = PatchFractionalScoring(markup);
        markup = PatchSessionPassGate(markup);
        markup = PatchLearningCheckpoint(markup);
        markup = PatchAnswerCopyGate(markup);
        markup = PatchSoroban(markup);
        markup = PatchKanjiPictureQuestions(markup);
        markup = PatchPlacementFigures(markup);
        markup = PatchDrillMode(markup);
        markup = PatchDrillRecord(markup);
        markup = PatchParentPinGate(markup);
        markup = PatchCelebrationEffects(markup);
        markup = PatchLearningLabelWording(markup);
        markup = PatchSoundTogglePlacement(markup);
        markup = PatchLearningActivities(markup);
        markup = PatchParentAnalysis(markup);
        markup = PatchIntroLesson(markup);
        markup = PatchUnitPractice(markup);
        markup = PatchLearningSound(markup);
        markup = PatchHighSchoolPresentation(markup);
        markup = PatchStudyStudio(markup);

        return markup;
    }

    private static string BuildBeginnerMasteryObjectMarkup()
    {
        var mastery = LearningDefaults.BeginnerMastery
            .ToString("0.##", CultureInfo.InvariantCulture)
            .TrimStart('0');
        return "{" + string.Join(',', CurriculumPolicy.AllTopics.Select(topic => topic + ":" + mastery)) + "}";
    }


    private static string ReplaceRequired(
        string source,
        string oldValue,
        string newValue,
        StringComparison comparison)
    {
        var index = FindUniqueAnchor(source, oldValue, comparison, "learning markup");
        return source[..index] + newValue + source[(index + oldValue.Length)..];
    }

    private static string ReplaceRequiredOccurrences(
        string source,
        string oldValue,
        string newValue,
        StringComparison comparison,
        int expectedOccurrences)
    {
        if (oldValue.Length == 0)
        {
            throw new ArgumentException("A required learning markup anchor cannot be empty.", nameof(oldValue));
        }

        if (expectedOccurrences <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(expectedOccurrences));
        }

        var count = 0;
        var searchIndex = 0;
        while (searchIndex <= source.Length - oldValue.Length)
        {
            var index = source.IndexOf(oldValue, searchIndex, comparison);
            if (index < 0)
            {
                break;
            }

            count++;
            searchIndex = index + oldValue.Length;
        }

        if (count != expectedOccurrences)
        {
            throw new InvalidOperationException(
                $"Required learning markup anchor must occur exactly {expectedOccurrences} times but occurred {count}: {DescribeAnchor(oldValue)}");
        }

        return source.Replace(oldValue, newValue, comparison);
    }

    private static string ReplaceBlock(string source, string startToken, string endToken, string replacement)
    {
        var start = FindUniqueAnchor(source, startToken, StringComparison.Ordinal, "learning block start");
        var end = FindUniqueAnchor(source, endToken, StringComparison.Ordinal, "learning block end");
        if (end < start + startToken.Length)
        {
            throw new InvalidOperationException(
                $"Required learning block end occurs before its start: {DescribeAnchor(endToken)}");
        }

        return source[..start] + replacement + source[end..];
    }

    private static int FindUniqueAnchor(
        string source,
        string anchor,
        StringComparison comparison,
        string anchorRole)
    {
        if (anchor.Length == 0)
        {
            throw new ArgumentException("A required learning markup anchor cannot be empty.", nameof(anchor));
        }

        var first = source.IndexOf(anchor, comparison);
        if (first < 0)
        {
            throw new InvalidOperationException($"Required {anchorRole} anchor was not found: {DescribeAnchor(anchor)}");
        }

        var duplicate = source.IndexOf(anchor, first + 1, comparison);
        if (duplicate >= 0)
        {
            throw new InvalidOperationException(
                $"Required {anchorRole} anchor must occur exactly once but was duplicated: {DescribeAnchor(anchor)}");
        }

        return first;
    }

    private static string DescribeAnchor(string anchor)
    {
        const int maxLength = 80;
        var singleLine = anchor.Replace("\r", "\\r", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal);
        return singleLine.Length <= maxLength ? singleLine : singleLine[..maxLength] + "...";
    }

    private static string ReplaceBundledProfiles(string html, string profileName)
    {
        const string startToken = "profiles:[\n";
        const string endToken = "\n    session:null";

        var start = FindUniqueAnchor(html, startToken, StringComparison.Ordinal, "profiles block start");
        var end = FindUniqueAnchor(html, endToken, StringComparison.Ordinal, "profiles block end");
        if (end < start + startToken.Length)
        {
            throw new InvalidOperationException(
                $"Required profiles block end occurs before its start: {DescribeAnchor(endToken)}");
        }

        var escapedName = JsonSerializer.Serialize(profileName);
        var replacement =
            "profiles:[\n" +
            $"      {{name:{escapedName},grade:1,color:'#4ad991',streak:0,stars:0,xp:0,{BeginnerMasteryMarkup}}},\n" +
            "    ],";

        return html[..start] + replacement + html[end..];
    }
}
