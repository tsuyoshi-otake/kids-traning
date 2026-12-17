namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ResponseStudioScript = ResponseStudioBankScript + "\n" + """
  responseStudioParse(q,raw){
    if(q.mode==='order'){
      if(!Array.isArray(raw)||raw.length!==q.answer.length||new Set(raw).size!==raw.length||
        raw.some(i=>!Number.isInteger(i)||i<0||i>=q.answer.length))return null;
      const first=raw.findIndex((value,i)=>value!==i);
      return {ok:first<0,first};
    }
    const text=String(raw??'').trim().replace(/[！-～]/g,c=>String.fromCharCode(c.charCodeAt(0)-65248));
    if(!text)return null;
    if(q.mode==='number'){
      const value=text.replace(/−/g,'-');
      // Compare decimal strings exactly. Reject incomplete entries, formulas,
      // infinities and exponent notation without counting a wrong attempt.
      if(!/^[+-]?(?:\d+|\d*\.\d+)$/.test(value))return null;
      const [whole,fraction='']=value.replace(/^[+-]/,'').split('.');
      const suffix=fraction.replace(/0+$/,'');
      const magnitude=(whole.replace(/^0+/,'')||'0')+(suffix?'.'+suffix:'');
      return {ok:((value[0]==='-'&&magnitude!=='0'?'-':'')+magnitude)===q.answer};
    }
    const normalize=s=>s.normalize('NFKC').replace(/[ァ-ヶ]/g,ch=>String.fromCharCode(ch.charCodeAt(0)-96)).toLowerCase();
    const typed=normalize(text),answer=normalize(q.answer);
    if(q.pad?!/^[ぁ-ゖ、。「」!?（）()]+$/.test(typed):!/^[a-z]+$/.test(typed))return null;
    let first=0;
    while(first<typed.length&&typed[first]===answer[first])first++;
    return {ok:typed===answer,first};
  }
  responseStudioStep(grade,items,at,marks){
    const q=items[at],tiles=q?.mode==='order'?this.shuffle(q.answer.map((_,i)=>i)):[];
    if(tiles.length&&tiles.every((n,i)=>n===i))tiles.push(tiles.shift());
    return {grade,mode:items[0].mode,at,marks,tiles,picked:[],value:'',tries:0,phase:q?'input':'finish'};
  }
  responseStudioView(grade){
    const h=React.createElement,rich=s=>this.gradeText(grade,s),young=grade<=3,raw=this.state.studioData;
    const d=raw?.grade===grade?raw:{},labels=this.unitSubjectLabels(grade);
    const owns=()=>this.state.screen==='studio'&&this.state.studioMode==='response'&&
      this.state.studioGrade===grade&&this.state.studioData===raw;
    const set=next=>{if(owns())this.setStudioData(next);};
    const btn=(id,label,fn,props={})=>h('button',{key:id,'data-response':id,type:'button',onClick:fn,...props},label);
    const main=(id,label,fn,disabled=false)=>btn(id,rich(label),fn,{className:'kt-study-main',disabled});
    const row=(...kids)=>h('div',{className:'kt-study-actions'},...kids);
    const panel=(...kids)=>h('section',{className:'kt-study-panel'},...kids);
    const titles=young?{number:'かずを いれよう',fill:'あいている ところは？',order:'じゅんに ならべよう'}:
      {number:'数値入力',fill:'言葉の穴埋め',order:'並べ替え'};
    const descriptions=young?{number:'すうじで こたえよう',fill:'□ に じを いれよう',order:'カードを おすと ならぶよ'}:
      {number:'計算した数を入力',fill:'文に合う文字や単語を入力',order:'カードを順に選んで組み立てる'};
    const bank=this.responseStudioBank(grade).filter(q=>this.unitPracticeAvailable(this.curriculumUnit(q.unitId)));
    const subject=q=>labels[this.curriculumUnit(q.unitId).subjectId];
    const items=bank.filter(q=>q.mode===d.mode);
    const begin=tasks=>set(this.responseStudioStep(grade,tasks,0,[]));
    const menu=()=>btn('menu',rich(young?'えらびなおす':'形式を選び直す'),()=>set({}));
    if(!items.length){
      if(!bank.length)return panel(h('p',null,rich(young?'いま えらべる もんだいは ないよ。':'有効な教科にこの学年の問題がありません。')));
      return panel(h('h2',null,rich(young?'どうやって こたえる？':'答え方を選ぼう')),
        h('div',{className:'kt-study-tools'},...Object.keys(titles).map(mode=>{
          const tasks=bank.filter(q=>q.mode===mode);
          if(!tasks.length)return null;
          return btn(mode,h(React.Fragment,null,
            h('strong',null,rich(titles[mode]+'　'+tasks.length+(young?'もん':'問'))),
            h('span',null,rich(descriptions[mode])),
            h('span',null,rich([...new Set(tasks.map(subject))].join('・')))),()=>begin(tasks));
        })),
        h('p',null,rich(young?'まちがえても だいじょうぶ。ヒントを みて やりなおせるよ。':
          '最初の答えを学習計画に記録します。ヒントを読んで自分でやり直せます。')));
    }
    if(d.phase==='finish'){
      const total=items.length,first=d.marks.filter(m=>m==='first').length;
      const fixed=d.marks.filter(m=>m==='fixed').length;
      return panel(h('h2',{role:'status'},rich(titles[d.mode]+(young?'　おしまい！':'　完了'))),
        h('p',null,rich((young?'いちどで できた':'初回正解')+'　'+first+' / '+total)),
        h('p',null,rich((young?'やりなおして できた':'解き直して正解')+'　'+fixed+' / '+total)),
        ...items.map((q,i)=>h('details',{key:i},h('summary',null,rich((i+1)+'　'+subject(q)+'　'+
          (d.marks[i]==='first'?(young?'できた！':'初回正解'):d.marks[i]==='fixed'?(young?'やりなおせた！':'解き直して正解'):(young?'みほんを みた':'解答を確認')))),
          h('p',null,rich(q.prompt)),h('strong',null,rich(q.mode==='order'?q.answer.join(' → '):q.answer)),h('p',null,rich(q.why)))),
        row(main('restart',young?'もう いちど':'もう一度練習',()=>begin(items)),menu()));
    }
    const q=items[d.at],order=q.mode==='order',number=q.mode==='number',stage=this.canonicalUnitStage(q.unitId,q.stage);
    const input=order?d.picked:d.value,result=this.responseStudioParse(q,input);
    const solved=d.phase==='right',shown=d.phase==='example',locked=solved||shown,miss=d.phase==='wrong';
    const change=patch=>{if(!locked)set({...d,...patch,phase:'input'});};
    const clear=()=>change({value:'',picked:[]});
    const undo=()=>change(order?{picked:d.picked.slice(0,-1)}:{value:d.value.slice(0,-1)});
    const submit=()=>{
      if(!owns()||locked||miss||!result)return;
      // Only the independent attempt belongs in the study plan. A correction
      // is useful practice, but it must not replace the original evidence.
      if(!d.tries)this.recordStudyResult(grade,q.unitId,stage,result.ok);
      set({...d,tries:d.tries+1,phase:result.ok?'right':'wrong'});
      this.sfx(result.ok?(d.tries?'retrySuccess':'correct'):'wrong');
    };
    const advance=()=>{
      if(!owns()||!locked)return;
      const marks=[...d.marks,shown?'seen':d.tries===1?'first':'fixed'];
      set(this.responseStudioStep(grade,items,d.at+1,marks));
      if(marks.length===items.length)this.sfx('practiceClear');
    };
    const checkLabel=young?'こたえあわせ':'答え合わせ';
    const response=order?this.responseStudioTiles(grade,d,q,btn,change,locked,result):
      this.responseStudioEntry(grade,d,q,btn,change,locked,submit);
    const hint=()=>{
      if(!result||number)return '';
      const pos=result.first+1;
      return order?(young?pos+'まいめから みなおそう。':pos+'枚目から順を確かめよう。'):
        (young?pos+'もじめを たしかめよう。':pos+'文字目から確かめよう。');
    };
    const invalid=!order&&d.value.trim()&&!result;
    const solution=order?q.answer.join(q.unitId.startsWith('english.')?' ':' → '):q.answer;
    const feedback=locked?
      h('div',{role:'status',style:{background:shown?'#fff3dc':'#dbf4ea',padding:14,borderRadius:14}},
        h('strong',null,rich(shown?(young?'みほん':'解答例'):d.tries>1?(young?'やりなおせたね！':'解き直して正解！'):(young?'せいかい！':'正解！'))),
        h('div',null,rich((young?'こたえ　':'解答　')+solution)),h('p',null,rich(q.why))):
      miss?h('div',{role:'status',style:{background:'#fff3dc',padding:14,borderRadius:14}},
        h('strong',null,rich((young?'もう いちど。':'もう一度。')+hint())),h('p',null,rich(q.hint))):
      invalid?h('p',{role:'status'},rich(number?(young?'すうじだけ いれてね。':'単位や式を付けずに数を入力してください。'):
        q.pad?(young?'したの キーでも いれられるよ。':'下のキーでも入力できます。'):(young?'えいじで いれよう。':'英字で入力してください。'))):null;
    return panel(row(h('strong',null,rich(titles[d.mode]+'　'+(d.at+1)+' / '+items.length+'　'+subject(q))),menu()),
      h('progress',{value:d.at+Number(locked),max:items.length,'aria-label':young?'すすみぐあい':'進み具合',style:{width:'100%',accentColor:'#117267'}}),
      h('h2',{id:'kt-response-prompt'},this.promptRich({...q,grade})),
      response,
      feedback,
      locked?row(main('next',d.at+1===items.length?(young?'ふりかえり':'結果を見る'):(young?'つぎへ':'次の問題'),advance),
        shown?btn('retry',rich(young?'じぶんで やってみる':'自分で解き直す'),()=>set({...d,value:'',picked:[],phase:'input'})):null):
        row(main('submit',checkLabel,submit,!result||miss),
          btn('undo',rich(order?(young?'1まい もどす':'1枚戻す'):(young?'1じ けす':'1文字消す')),undo,{disabled:!input.length}),
          btn('clear',rich(young?'ぜんぶ けす':'入力を消す'),clear,{disabled:!input.length}),
          d.tries?btn('example',rich(young?'みほんを みる':'解答と解説を見る'),()=>set({...d,phase:'example'})):null));
  }
  responseStudioEntry(grade,d,q,btn,change,locked,submit){
    const h=React.createElement,number=q.mode==='number',young=grade<=3;
    const keys=number?(grade>=7?'123456789−0.':grade>=4?'1234567890.':'1234567890'):
      q.pad||'abcdefghijklmnopqrstuvwxyz';
    const max=24;
    const edit=value=>change({value:value.slice(0,max)});
    const press=e=>{
      if(e.key!=='Enter'||e.isComposing||e.nativeEvent?.isComposing||e.keyCode===229||e.repeat)return;
      e.preventDefault();e.stopPropagation();submit();
    };
    const label=number?(young?'すうじだけ いれよう':'単位なしで数を入力'):q.pad?
      (young?'あいている ところの じ':'空所に入る文字'):(young?'えいじで いれよう':'空所に入る英字');
    return h('div',{style:{display:'grid',gap:10}},
      h('label',{className:'kt-study-field'},h('span',null,this.gradeText(grade,label)),
        h('input',{key:d.at,type:'text',autoComplete:'off',autoCapitalize:'off',spellCheck:false,
          'aria-describedby':'kt-response-prompt',inputMode:number?(grade<=3?'numeric':'decimal'):'text',
          value:d.value,maxLength:max,readOnly:locked,style:{fontSize:'1.3em',width:'min(100%,16em)',fontWeight:700},
          onChange:e=>edit(e.target.value),onKeyDown:press})),
      locked?null:h('div',{style:{display:'grid',gap:5,width:number?'min(100%,310px)':'min(100%,620px)',
        gridTemplateColumns:number?'repeat(3,1fr)':'repeat(auto-fit,minmax(39px,1fr))'}},
        ...[...keys].map((key,i)=>btn('key-'+i,key,()=>edit(d.value+key),{
          disabled:d.value.length>=max,style:{padding:4,fontSize:'1.15em',background:'#f1f7fc'}}))));
  }
  responseStudioTiles(grade,d,q,btn,change,locked,result){
    const h=React.createElement,young=grade<=3,rich=s=>this.gradeText(grade,s);
    const tile=(index,chosen)=>{
      const pos=d.picked.indexOf(index),used=pos>=0;
      const mismatch=chosen&&d.phase==='wrong'&&result?.first===pos;
      return btn((chosen?'remove-':'pick-')+index,rich((chosen?(pos+1)+'　':'')+q.answer[index]),()=>{
        if(chosen)change({picked:d.picked.filter(n=>n!==index)});
        else if(!used)change({picked:[...d.picked,index]});
      },{disabled:locked||!chosen&&used,style:{background:mismatch?'#ffe3b5':chosen?'#d8f2eb':'#fff',
        borderColor:mismatch?'#ac5700':chosen?'#388272':'#b8cddd',textAlign:'left'}});
    };
    return h('div',{style:{display:'grid',gap:10}},
      locked?null:h('p',null,rich(young?'カードを おすと したに ならぶよ。したの カードを おすと もどるよ。':
        '使う順にカードを選ぼう。選んだカードを押すと元に戻ります。')),
      locked?null:h('div',{className:'kt-study-actions'},...d.tiles.map(i=>tile(i,false))),
      h('div',{className:'kt-study-actions','aria-live':'polite',style:{background:'#eef5fa',padding:10,minHeight:64,borderRadius:12}},
        d.picked.length?d.picked.map(i=>tile(i,true)):rich(young?'ここに ならぶよ':'選んだ順にここに並びます')));
  }
""";
}
