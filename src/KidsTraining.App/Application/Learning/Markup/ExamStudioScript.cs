namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ExamStudioScript = ExamPapersScript + "\n" + """
  examStudioOpen(grade){
    const s=this.state;
    return s.screen==='studio'&&s.studioMode==='exam'&&s.studioGrade===grade;
  }
  stopExamStudio(){
    if(this._examTimer!=null)clearInterval(this._examTimer);
    this._examTimer=null;
  }
  examEnabledItems(items){
    return items.filter(q=>this.unitPracticeAvailable(this.curriculumUnit(q.unitId)));
  }
  startExamStudio(grade,source,previous,retry=false){
    if(!this.examStudioOpen(grade)||this.state.studioData!==previous||this._examTimer!=null)return;
    const items=this.examEnabledItems(source.items).map(q=>({...q,choices:this.shuffle(q.choices.slice())}));
    if(!items.length)return;
    const seconds=retry?Math.max(90,items.length*90):source.minutes*60;
    // A new object identifies every sitting, including a retry of the same set.
    const paper={...source,grade,items,seconds,retry};
    const started=Date.now();
    const timer=setInterval(()=>{
      if(this._examTimer!==timer)return;
      if(!this.examStudioOpen(grade)||this.state.studioData?.paper!==paper){this.stopExamStudio();return;}
      this.examEvent(paper,'tick');
    },1000);
    this._examTimer=timer;
    this.setStudioData({phase:'running',paper,answers:items.map(()=>null),index:0,
      deadline:started+seconds*1000,remaining:seconds});
  }
  examEvent(paper,action,value,index){
    const d=this.state.studioData;
    if(!this.examStudioOpen(paper.grade)||d?.paper!==paper||d.phase!=='running'||this._examTimer==null)return;
    // Check the deadline on input too. A suspended tab may not tick on time.
    const remaining=Math.max(0,Math.min(d.remaining,Math.ceil((d.deadline-Date.now())/1000)));
    if(!remaining||action==='submit'&&d.index===paper.items.length){
      this.stopExamStudio();
      const results=paper.items.map((item,i)=>({...item,selected:d.answers[i],correct:d.answers[i]===item.answer}));
      const missed=results.filter(r=>!r.correct),correct=results.length-missed.length;
      const subjects=new Map();
      for(const row of results){
        const unit=this.curriculumUnit(row.unitId),subject=unit.subjectId;
        const counts=subjects.get(subject)||{subject,total:0,wrong:0,blank:0};
        counts.total++;
        if(row.selected==null)counts.blank++;
        else if(!row.correct)counts.wrong++;
        subjects.set(subject,counts);
      }
      // A blank is time-management evidence only. Keep it out of skill history.
      try{
        for(const row of results)if(row.selected!=null){
          const unit=this.curriculumUnit(row.unitId);
          this.recordStudyResult(unit.grade,unit.id,row.stage,row.correct,row.skill);
        }
      }finally{
        this.setStudioData({phase:'score',paper,results,missed,correct,remaining,subjects:[...subjects.values()]});
      }
      return;
    }
    if(action==='tick'){
      if(remaining!==d.remaining)this.setStudioData({...d,remaining});
    }else if(action==='go'&&Number.isInteger(value)&&value>=0&&value<=paper.items.length){
      this.setStudioData({...d,index:value,remaining});
    }else if(action==='choose'&&d.index===index&&paper.items[index]?.choices.includes(value)){
      const answers=d.answers.slice();
      answers[index]=value===answers[index]?null:value;
      this.setStudioData({...d,answers,remaining});
    }
  }
  examSourceView(grade,sources){
    const h=React.createElement;
    const cell={padding:'5px 6px',border:'1px solid #c1d6df',textAlign:'center',verticalAlign:'middle'};
    return h('div',{style:{display:'grid',gap:12,alignContent:'start'}},...sources.map((s,i)=>{
      const english=/^[A-Za-z]/.test(s.body);
      const table=s.table&&h('table',{style:{width:'100%',fontSize:16,borderCollapse:'collapse'},'aria-label':s.title},
        h('thead',null,h('tr',null,...s.table[0].map((title,j)=>h('th',{key:j,scope:'col',style:{...cell,background:'#e4f3f5'}},this.gradeText(grade,title))))),
        h('tbody',null,...s.table.slice(1).map((row,r)=>h('tr',{key:r},...row.map((value,j)=>
          h(j?'td':'th',{key:j,scope:j?undefined:'row',style:cell},this.gradeText(grade,value)))))));
      return h('section',{key:i,className:'kt-study-panel'},
        h('h3',{style:{fontSize:'1em',color:'#145b5c'}},this.gradeText(grade,'資料'+'ABC'[i]+'　'+s.title)),
        h('p',{lang:english?'en':'ja'},this.gradeText(grade,s.body)),table);
    }));
  }
  examStudioView(grade){
    const h=React.createElement,d=this.state.studioData;
    const read=value=>this.gradeText(grade,value);
    const label=this.unitSubjectLabels(grade),badge=q=>label[this.curriculumUnit(q.unitId).subjectId];
    const clock=s=>Math.floor(s/60)+'分'+String(s%60).padStart(2,'0')+'秒';
    const button=(caption,onClick,props={})=>h('button',{type:'button',onClick,...props},caption);
    const panel=(...nodes)=>h('section',{className:'kt-study-panel'},...nodes);
    const row=(...nodes)=>h('div',{className:'kt-study-actions'},...nodes);
    const current=()=>this.examStudioOpen(grade)&&this.state.studioData===d;
    const columns={display:'grid',gap:14,alignItems:'start',gridTemplateColumns:'repeat(auto-fit,minmax(min(350px,100%),1fr))'};
    if(!d?.paper){
      const title=grade===9?'高校入試ミニ模試':grade===12?'共通テスト形式のミニ演習':'定期試験の練習';
      const papers=this.examPapers(grade).map(p=>({...p,items:this.examEnabledItems(p.items)})).filter(p=>p.items.length);
      if(!papers.length)return panel(h('p',null,'練習できる単元がありません。教科の設定を確認してください。'));
      return panel(h('h2',null,read(title)),
        h('p',null,'3つの資料を読み、教科をまたいで解きます。制限時間内なら前の問題に戻って答えを変更できます。'),
        h('div',{style:columns},...papers.map((p,i)=>h('section',{key:p.title,style:{background:'#eef7f8',padding:16,borderRadius:12,display:'grid',gap:10}},
          h('strong',null,'第'+(i+1)+'回　',read(p.title)),
          h('span',null,p.items.length+'問　制限時間 '+p.minutes+'分'),
          h('small',null,[...new Set(p.items.map(badge))].join('・')),
          button('第'+(i+1)+'回を始める',()=>this.startExamStudio(grade,p,d),{className:'kt-study-main'})))),
        h('small',null,'時間切れで自動採点します。採点前に一覧へ戻ると解答は残りません。設問はこの教材用に作成したものです。'));
    }
    const {paper}=d;
    if(d.phase==='score'){
      const blanks=d.results.filter(r=>r.selected==null).length;
      const repeat=()=>this.startExamStudio(grade,{...paper,items:d.missed},d,true);
      const summary=panel(h('h2',null,(d.remaining?'採点結果':'時間終了')+'　'+d.correct+' / '+d.results.length+'問正解'),
        h('p',null,read(paper.title),'　解答時間 '+clock(paper.seconds-d.remaining)),
        ...d.subjects.map(s=>h('div',{key:s.subject,style:{display:'flex',justifyContent:'space-between',gap:8,flexWrap:'wrap'}},
          h('strong',null,label[s.subject]),h('span',null,'正解 '+(s.total-s.wrong-s.blank)+' / '+s.total+'　誤答 '+s.wrong+'　未解答 '+s.blank))),
        blanks?h('p',null,'未解答の'+blanks+'問は、苦手の記録には入れません。資料の見出しから必要な箇所を探してみよう。'):null,
        h('p',null,d.missed.length?'失点した問題を先に表示します。解説を読み、同じ技能を使う別の問題でも確かめよう。':'全問正解です。根拠がどの資料にあったか説明してみよう。'),
        row(d.missed.length?button('失点した'+d.missed.length+'問を解き直す（'+clock(Math.max(90,d.missed.length*90))+'）',repeat,{className:'kt-study-main'}):null,
          button('演習を選び直す',()=>{if(current())this.setStudioData({});})));
      const sorted=d.results.map((r,i)=>({...r,number:i+1})).sort((a,b)=>Number(a.correct)-Number(b.correct));
      const review=h('div',{className:'kt-exam-review'},
        h('details',{className:'kt-study-panel'},h('summary',{style:{cursor:'pointer'}},'使用した資料を見る'),this.examSourceView(grade,paper.sources)),
        ...sorted.map(r=>{
          const unit=this.curriculumUnit(r.unitId),prior=unit.grade<grade;
          const outcome=r.correct?'正解':r.selected==null?'未解答':'誤答';
          const practice=()=>{
            if(!current())return;
            if(!this.openStudyUnit(unit.id,r.stage,false,r.skill))this.openUnitPicker(unit.grade,unit.subjectId,unit.id);
          };
          return h('article',{key:r.number,className:'kt-study-panel'},
            h('strong',{style:{color:r.correct?'#126453':'#9d4123'}},'問'+r.number+'　',read(outcome+'　'+badge(r)+'・'+r.focus)),
            h('p',null,read(r.prompt)),
            r.selected!=null&&!r.correct?h('p',null,'あなたの解答　',read(r.selected)):null,
            h('strong',null,'正答　',read(r.answer)),
            h('p',null,read(r.why)),
            r.correct?null:h('div',{className:'kt-study-task'},
              h('div',null,h('small',null,prior?'前の学年に戻って確認':'もう一度練習'),read(unit.label),'　レベル'+r.stage),
              button('「'+r.focus+'」を練習',practice)));
        }));
      return h(React.Fragment,null,summary,review);
    }
    const {answers,index,remaining}=d,item=paper.items[index],count=answers.filter(a=>a!=null).length;
    const go=i=>()=>this.examEvent(paper,'go',i);
    const status=panel(row(h('strong',null,read(paper.title)),h('span',null,'解答済み '+count+' / '+answers.length),
      h('strong',{role:'timer',style:{color:remaining<=60?'#a13614':'#135b54',fontVariantNumeric:'tabular-nums'}},'残り '+clock(remaining))),
      row(...answers.map((a,i)=>button('問'+(i+1)+(a==null?'':' ✓'),go(i),{key:i,'aria-current':index===i?'step':undefined,
        'aria-label':'問'+(i+1)+(a==null?' 未解答':' 解答済み'),className:index===i?'kt-study-main':''})),
        button('解答一覧',go(answers.length))));
    if(!item)return h(React.Fragment,null,status,panel(h('h2',null,'提出前の確認'),
      ...answers.map((a,i)=>button(read('問'+(i+1)+'　'+badge(paper.items[i])+'　'+(a??'未解答')),go(i),{key:i,style:{textAlign:'left'}})),
      h('p',null,count<answers.length?'未解答が'+(answers.length-count)+'問あります。解き直すには上の問題を選んでください。':'提出すると解答を変更できません。'),
      button('提出して採点',()=>this.examEvent(paper,'submit'),{className:'kt-study-main'})));
    const form=panel(h('h2',null,'問'+(index+1)+'　'+badge(item)),
      h('p',null,read(item.prompt)),
      ...item.choices.map((option,i)=>{
        const chosen=answers[index]===option;
        return button(h(React.Fragment,null,(chosen?'✓ ':'')+(i+1)+'　',read(option)),()=>this.examEvent(paper,'choose',option,index),
          {key:option,'aria-label':option,'aria-pressed':chosen,style:{textAlign:'left',borderColor:chosen?'#147467':undefined,background:chosen?'#dff5ea':undefined}});
      }),
      h('small',null,'選んだ答えをもう一度押すと、選択を解除できます。'),
      row(index?button('前の問題',go(index-1)):null,button(index+1===answers.length?'提出前に確認':'次の問題',go(index+1),{className:'kt-study-main'})));
    return h(React.Fragment,null,status,h('div',{className:'kt-exam-question',style:columns},this.examSourceView(grade,paper.sources),form));
  }
""";
}
