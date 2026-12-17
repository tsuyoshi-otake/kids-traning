namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string StudyPlanViewScript = """
  studyUnitLabel(unit){
    // Native select options cannot display ruby.
    const label=unit.label.replace(/^\d+年\s*/,'');
    return ({数:'かず',図形:'ずけい',たし算:'たしざん',ひき算:'ひきざん',時刻と時間:'じこくと じかん',
      単位:'たんい',文章題:'ぶんしょうだい',お金:'おかね',同じ数のまとまり:'おなじ かずの まとまり',
      表とグラフ:'ひょうと グラフ',文字:'もじ',文:'ぶん',漢字:'かんじ',言葉:'ことば',読解:'よみとり',
      筆算:'ひっさん',式の順序:'しきの じゅんじょ',かけ算:'かけざん',分数:'ぶんすう',わり算:'わりざん',
      社会:'しゃかい',理科:'りか',外国語:'がいこくご',総合:'そうごう'})[label]||label;
  }
  primaryPracticeEntry(){
    const p=this.curP(),grade=this.effectiveGrade(p);
    if(![1,2,3].includes(grade))return null;
    // The planner also offers overdue work from other years. Keep the
    // shortcut in the year printed on the home screen.
    const rows=this.studyRecommendations(grade,{sameGradeOnly:true});
    const row=rows.find(r=>!r.reviewLater||r.due||r.missed||r.target)||rows[0];
    if(!row)return null;
    const e=React.createElement,unit=row.unit,subject=this.unitSubjectLabels(grade)[unit.subjectId];
    const why=row.missed?'もういちど':row.due?'ふくしゅう':row.target?'がっこうの つづき':'おすすめ';
    const label=this.studyUnitLabel(unit);
    return e('button',{type:'button',className:'kt-primary-practice',onClick:()=>this.startPrimaryPractice(row,p,grade)},
      e('span',null,e('small',null,grade+'ねん　'+(label===subject?'':subject+' ・ ')+why),e('strong',null,label)),
      e('b',null,this.primaryPracticeLimit+'もんまで　やってみる ▶'));
  }
  studyDayView(g,compact,all=this.studyRecommendations(g)){
    const e=React.createElement,young=g<=3;
    const rows=compact?all.slice(0,2):all.filter((r,i)=>i<3||r.missed||r.due||r.target);
    const active=this.activeCurriculumGrade(this.curP());
    const dayLabel=days=>days===0?'試験当日':days<0?'試験終了':'試験まであと'+days+'日';
    return e('section',{className:'kt-study-panel'},
      e('h2',null,young?'きょうの おすすめ':'今日のおすすめ'),
      e('p',null,young?'じぶんで れんしゅう できるよ。':'単元別練習で確認します。通常学習の合格点や進級には影響しません。'),
      active&&active!==g?e('small',{className:'kt-study-start'},this.gradeText(g,
        '通常学習は'+this.schoolGradeName(active)+'から。ここでは'+this.schoolGradeName(g)+'の練習を選べます。')):null,
      !rows.length?e('p',null,'練習できる単元がありません。教科設定を確認してください。'):null,
      ...rows.map((r,index)=>{
        const t=r.target,u=r.unit,why=young?(r.missed?'もういちど とこう':r.due?'ふくしゅうの ひ':r.done?'きょう れんしゅうしたよ':t?'がっこうの つづき':'やってみよう'):r.reason;
        return e('div',{key:r.id,className:'kt-study-task'},
          e('div',null,e('strong',null,(index+1)+'. ',this.gradeText(u.grade,u.label)),
            e('small',null,why,' ・ レベル ',r.stage),
            t?.date?e('small',null,t.date,'　',dayLabel(r.days),r.phase?' ・ '+r.phase:''):null,
            t?.skill?e('small',null,'指定した範囲のみ'):null,
            t?.mock!=null?e('small',null,'外部模試の得点率 ',t.mock,'%'):null,
            t||r.count?e('small',null,young?'じぶんで とけた かず ':'直近の自力正解 ',
              r.count?r.alone+' / '+r.count+(young?'もん':'問')+'（'+r.rate+'%）':young?'これから':'未測定',
              t?(young?'　もくひょう ':'　目標 ')+t.goal+'%':''):null),
          e('button',{type:'button',className:'kt-study-main',onClick:()=>this.openStudyUnit(r.id,r.stage,r.review,t?.skill)},
            young?'はじめる':'練習する'),
          !compact&&t?e('button',{type:'button',onClick:()=>this.openStudyUnit(r.id,r.stage,false,t.skill,true)},young?'れいを みる':'例題から始める'):null,
          !compact&&t&&r.unit.grade===g?e('button',{type:'button',onClick:()=>{
            this.setStudioData({id:r.id});globalThis.window?.scrollTo?.(0,0);
          }},young?'かえる':'編集'):null,
          !compact&&t?e('button',{type:'button',onClick:()=>{
            this.changeStudyTarget(r.id,null);
            this.setStudioData({notice:'この単元を予定から外しました。'});
          }},young?'よていから はずす':'予定から外す'):null);
      }));
  }
  studyPlanView(g){
    const e=React.createElement,items=this.curriculumCatalog().filter(u=>u.grade===g&&this.unitPracticeAvailable(u));
    if(!items.length)return this.studyDayView(g,false);
    const state=this.state.studioData||{},plan=this.studyPlan(),labels=this.unitSubjectLabels(g);
    const unit=items.find(u=>u.id===state.id)||items[0],saved=plan.targets[unit.id];
    const stages=this.unitStages(unit),stage=Number(state.stage??saved?.stage??stages[0]);
    const draft={id:unit.id,stage,date:state.date??saved?.date??'',goal:state.goal??saved?.goal??80,
      skill:state.skill??saved?.skill??'',mock:state.mock??saved?.mock??''};
    const young=g<=3;
    const select=(label,value,options,change)=>e('label',null,e('span',null,label),
      e('select',{value:String(value),onChange:ev=>change(ev.target.value)},
        ...options.map(([value,text])=>e('option',{key:String(value),value:String(value)},text))));
    const subjects=[...new Set(items.map(u=>u.subjectId))];
    const same=items.filter(u=>u.subjectId===unit.subjectId);
    const examples=new Map();
    for(const q of unit.questions)if(q.stage===stage&&q.skill&&!examples.has(q.skill)){
      examples.set(q.skill,q.prompt);
    }
    const update=change=>this.setStudioData({...draft,...change});
    const submit=()=>{
      const goal=Number(draft.goal),record={...draft,goal};
      if(!this.cleanStudyTarget(unit,record)){
        update({notice:young?'もくひょうは 1から 100までの かずを いれてね。':'目標は1〜100、模試の得点率は0〜100の整数で、試験日は実際の日付で指定してください。'});return;
      }
      const saved=this.changeStudyTarget(unit.id,record);
      update({notice:young?(saved?'よていを いれたよ。':'ほぞん できなかったよ。おうちの ひとに きいてね。'):
        saved?'予定を保存しました。ほかの単元も追加できます。':'端末に保存できませんでした。'});
    };
    const all=this.studyRecommendations(g),upcoming=all.filter(r=>r.exam&&r.unit.grade===g),agenda=this.studyAgenda(upcoming);
    return e(React.Fragment,null,
      e('section',{className:'kt-study-panel'},
        e('h2',null,g<=3?'がっこうで ならっている ところ':'学校の進み具合と試験範囲'),
        e('p',null,young?'がっこうで ならった ところを おうちの ひとと えらぼう。':'単元ごとに、今のレベルと目標を登録できます。試験日は空欄でも使えます。'),
        e('div',{className:'kt-study-config'},
          select(young?'きょうか':'教科',unit.subjectId,subjects.map(s=>[s,labels[s]||s]),s=>this.setStudioData({id:items.find(u=>u.subjectId===s).id})),
          select(young?'ならった ところ':'単元',unit.id,same.map(u=>[u.id,young?this.studyUnitLabel(u):u.label]),id=>this.setStudioData({id})),
          select(young?'いまの レベル':'今のレベル',stage,stages.map(s=>[s,'レベル '+s]),s=>update({stage:Number(s),skill:''})),
          examples.size>1?select('範囲（問題例で選択）',draft.skill,[['','このレベル全体'],...examples],skill=>update({skill})):null,
          e('label',null,young?'テストの ひ（なくても いいよ）':'試験日（任意）',e('input',{type:'date',value:draft.date,onChange:ev=>update({date:ev.target.value})})),
          e('label',null,young?'じぶんで とく もくひょう（%）':'目標の自力正解率（%）',e('input',{type:'number',inputMode:'numeric',min:1,max:100,
            value:draft.goal,onChange:ev=>update({goal:ev.target.value})})),
          g>=10?e('label',null,'外部模試の得点率（%・任意）',e('input',{type:'number',inputMode:'numeric',min:0,max:100,
            value:draft.mock,onChange:ev=>update({mock:ev.target.value})})):null),
        g>=10?e('small',null,'この単元の模試結果を入れると、自力で3問試すまで学習順に反映します。合否の予測には使いません。'):null,
        draft.skill?e('small',null,'問題例　',this.gradeText(g,examples.get(draft.skill))):null,
        e('div',{className:'kt-study-actions'},
          e('button',{type:'button',className:'kt-study-main',onClick:submit},young?(saved?'よていを かえる':'よていに いれる'):saved?'予定を更新':'予定に追加'),
          e('span',{role:'status'},state.notice||''))),
      agenda.length?e('section',{className:'kt-study-panel'},e('h2',null,young?'テストまでの よてい':'試験までの予定（直近7日間）'),
        ...agenda.map(({day,sets})=>e('div',{key:day},e('strong',null,day),
          ...sets.map(({row:r,step})=>e('p',{key:r.id},this.gradeText(g,r.unit.label),' ・ ',
            young?(step==='解き直し'?'もう いちど':step==='自力演習'?'じぶんで とく':'れいを みる'):step)))),
        young?null:e('details',null,e('summary',null,'試験までの進め方'),
        ...upcoming.map(r=>e('div',{key:r.id},e('strong',null,r.unit.label+' ・ '+r.target.date),
          e('p',null,r.days>7?'今は例題と要点を確認。7日前から自力で演習し、2日前から間違えた範囲を解き直します。':
            r.days>2?'まず例題を見ずに挑戦。2日前から失点した範囲をもう一度確認します。':'これまでに助けが必要だった問題を優先して解き直します。'))))):null,
      this.studyDayView(g,false,all));
  }
""";
}
