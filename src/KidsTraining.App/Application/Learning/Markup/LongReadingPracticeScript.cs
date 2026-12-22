namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // One authored text per grade and stage. Ordinary short drills stay independent.
    private const string LongReadingPracticeScript = """
  longReadingBooks(grade){
    if(!this._longReadingBooks){
      const books=[...this.primaryLongReading(),...this.upperLongReading(),...this.middleLongReading(),...this.highLongReading()];
      this._longReadingBooks=new Map();
      for(const book of books){
        if(!this._longReadingBooks.has(book.g))this._longReadingBooks.set(book.g,[]);
        this._longReadingBooks.get(book.g).push({...book,text:book.paragraphs.join('\n\n')});
      }
    }
    return this._longReadingBooks.get(grade)||[];
  }
  longReadingQuestions(unit,stage){
    if(!unit||unit.id!==this.readingUnitId(unit.grade))return [];
    const book=this.longReadingBooks(unit.grade).find(b=>b.s===stage);
    if(!book)return [];
    const {g,title,text,scene,mood}=book;
    return book.items.map(({q,a,c,e,focus,depth,first,second,link},index)=>{
      const skill=g>3?'passage-'+focus:({detail:'read-details',order:'sequence'})[focus]||focus;
      const item=this.activityChoice(unit.topicId,text+'\n'+q,a,c,e,'',skill);
      return {...item,unitId:unit.id,unitLabel:unit.label,grade:g,unitGrade:g,difficulty:stage,
        assessmentMode:unit.assessmentMode,sessionRole:'mixed',
        reading:{focus,depth,scene,first,second,link,early:g<=3},
        longReading:{title,number:index+1,scene,mood,first,second,link}};
    });
  }
  startLongReading(unit,stage){
    const {screen,unitChoice,unitSummary}=this.state;
    if(screen==='unit-picker'){
      if(unitChoice?.grade!==unit.grade||unitChoice.subject!=='japanese'||
        (unitChoice.id&&unitChoice.id!==unit.id))return;
    }else if(screen!=='unit-finish'||!unitSummary?.book||unitSummary.id!==unit.id||unitSummary.stage!==stage)return;
    if(!this.unitPracticeAvailable(unit)||!this.unitStages(unit).includes(stage))return;
    const questions=this.longReadingQuestions(unit,stage);
    if(questions.length===3)this.beginUnitSet(unit,stage,questions);
  }
  longReadingSuggestion(unit,books){
    const record=this.unitReviewPage(this.curP()).profile.units.find(row=>row.id===unit.id);
    const plan=this.readingPlan(record);
    if(!plan)return null;
    // Rank whole texts. Never reorder the questions or move the learner to a different grade.
    let best=null,score=-Infinity;
    for(const book of books){
      let value=0;
      for(const item of book.items){
        value+=this.readingFit({prompt:book.text+'\n'+item.q,reading:item},unit.grade,plan);
      }
      if(value>score){score=value;best=book.s;}
    }
    return best;
  }
  longReadingPicker(pick,onPage){
    if(pick.subject!=='japanese')return null;
    const grade=pick.grade,id=this.readingUnitId(grade);
    if(!id||pick.id&&pick.id!==id)return null;
    const unit=this.curriculumUnit(id);
    if(!this.unitPracticeAvailable(unit))return null;
    const books=this.longReadingBooks(grade),h=React.createElement,early=grade<=3;
    const suggestion=this.longReadingSuggestion(unit,books);
    return h('section',{className:'kt-reading-shelf'},
      h('h3',null,early?'ひとつの おはなしで 3もん':'一つの文章で3問'),
      h('div',{className:'kt-reading-books'},...books.map(book=>
        h('button',{key:book.s,type:'button','data-book-level':book.s,
          onClick:onPage(()=>this.startLongReading(unit,book.s))},
          h('span',{className:'kt-book-meta'},'レベル '+book.s+'　'+book.paragraphs.length+(early?'だんらく':'段落'),
            suggestion===book.s?h('b',null,'おすすめ'):null),
          h('span',{className:'kt-book-name'},this.gradeText(grade,book.title))))));
  }
  longReadingPrompt(q,expanded=true){
    const h=React.createElement,{title,number}=q.longReading;
    const split=q.prompt.lastIndexOf('\n'),text=q.prompt.slice(0,split),task=q.prompt.slice(split+1);
    const rich=part=>this.questionRich(q,'prompt',part);
    return h('span',{className:'kt-reading-passage kt-book-passage'},
      h('details',{key:title+'-'+number,open:expanded},
        h('summary',null,this.gradeText(q.grade,title),
          h('span',{className:'kt-book-count'},q.difficulty+(q.grade<=3?'だんらく':'段落'))),
        h('span',{className:'kt-reading-text',tabIndex:0,role:'region','aria-label':title},
          ...text.split('\n\n').map((part,i)=>h('span',{key:i,className:'kt-reading-paragraph'},
            h('span',{'aria-hidden':true,className:'kt-book-number'},i+1),h('span',null,rich(part)))))),
      h('span',{className:'kt-reading-question'},expanded?(q.grade<=3?'もんだい　':'問　'):'',rich(task)));
  }
""";

    private const string LongReadingPracticeStyle = """
  .kt-reading-shelf{margin-top:18px;text-align:left;border-top:2px solid #d6e6df;padding-top:14px;}
  .kt-reading-shelf h3{font-size:clamp(18px,2vw,22px);color:#174f4c;margin:0 0 12px;}
  .kt-reading-books{display:grid;gap:12px;grid-template-columns:repeat(auto-fit,minmax(min(208px,100%),1fr));}
  .kt-unit-screen .kt-reading-books button{display:grid;align-content:start;gap:6px;padding:12px 14px;
    border:2px solid #8ec8be;border-left:7px solid #16796d;border-radius:6px 14px 14px 6px;
    color:#193e49;background:#f2fbf8;text-align:left;box-shadow:0 3px 0 #b8dad2;line-height:1.6;}
  .kt-unit-screen .kt-reading-books button:hover{background:#dff4ec;}
  .kt-book-meta{display:flex;justify-content:space-between;align-items:center;gap:4px;flex-wrap:wrap;color:#17655c;font-size:15px;}
  .kt-book-meta b{border-radius:8px;color:#794000;background:#ffedbe;padding:0 6px;font-size:14px;}
  .kt-book-name{overflow-wrap:anywhere;}
  .kt-reading-passage.kt-book-passage{padding:10px 14px;text-align:left;}
  .kt-book-passage summary{font-weight:850;color:#145c54;cursor:pointer;line-height:1.8;}
  .kt-book-count{display:inline-block;font-size:.78em;padding:0 .55em;margin-left:.8em;border-radius:6px;background:#e3f2ed;}
  .kt-feedback-row .kt-book-passage{padding:0;border:0;background:none;}
  .kt-feedback-row .kt-book-passage .kt-reading-question{border:0;padding-top:0;margin-top:4px;}
  .kt-book-passage .kt-reading-text{display:block;overflow:auto;max-height:clamp(11em,39vh,24em);scrollbar-gutter:stable;}
  .kt-book-passage .kt-reading-paragraph{display:grid;grid-template-columns:1.5em minmax(0,1fr);gap:.4em;margin-top:.5em;line-height:1.95;}
  .kt-book-number{background:#e3f2ed;color:#1b6459;border-radius:50%;text-align:center;align-self:start;font-size:.8em;line-height:1.86;}
  @media(min-width:901px){
    .kt-book-passage .kt-reading-text{max-height:clamp(9em,34vh,24em)}
  }
  .kt-choice-stage .kt-question-prompt:has(.kt-book-passage){font-size:clamp(18px,1.6vw,23px)!important;}
  .kt-book-passage :is(summary,.kt-reading-text):focus-visible{outline:3px solid #1165a2;outline-offset:1px;}
""";
}
