namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildDrillLanguageScript() => """
  drillLanguageCourses(){
    if(this._drillLanguageCourses)return this._drillLanguageCourses;
    const make=(id,title,sub,names,color,edge,shade)=>({
      id:id,grade:1,total:100,badge:'1年生から',title:title,sub:sub,format:id==='typing'||id==='spell'?id:'english',
      cuts:names.map((name,i)=>[(id==='alpha'?[26,52,76,100]:id==='typing'?[26,50,75,100]:[25,50,75,100])[i],name]),color:color,edge:edge,shade:shade
    });
    const words=['みぢかな ことば','どうぶつと たべもの','いろいろな もの','ながい ことば'];
    const courses=[
      make('alpha','ABC・アルファベット','おおもじと こもじを みつけよう',['おおもじから こもじ','こもじから おおもじ','ABCの じゅんばん','ことばの はじめ'],'#428cc8','#206aa4','#eaf5ff'),
      make('picture','えで おぼえる えいご','えに あう えいごを えらぼう',words,'#3aaa86','#16765c','#e4f8ef'),
      make('listen','えいごを きこう','えいごを きいて えを えらぼう',words,'#8367d3','#6548ae','#f2edff'),
      make('spell','えいごの つづり','もじを ならべて ことばを つくろう',words,'#d47c32','#a05620','#fff3e5'),
      make('talk','えいごで おはなし','あう おへんじを えらぼう',['あいさつと おへんじ','じぶんの こと','がっこうと おうち','おみせと おでかけ'],'#d36386','#a3385b','#fff0f6'),
      make('typing','キーボード','キーの ばしょから ローマじまで',['キーを さがそう','かな 1もじ','かな 2もじ','ことばを うとう'],'#438caa','#25647f','#e4f6fc')
    ];
    courses.push(this.drillKanaCourse(),...this.drillMoreEnglishCourses(),...this.drillJapaneseCourses());
    this._drillLanguageCourses=courses;
    return courses;
  }
  drillLanguageModes(course){
    const pairs=(course.format==='english'||course.format==='japanese')?[
      ['2つから えらぶ','A / B','はじめてでも あんしん','two'],
      ['3つから えらぶ','A / B / C','よく くらべて みよう','three']
    ]:[
      ['おてほん あり','ABC',course.format==='spell'?'みほんを みて ならべよう':'ひかる キーを おそう','guide'],
      ['じぶんで','？',course.format==='spell'?'おとと えで ならべよう':'もじを みて キーを さがそう','solo']
    ];
    return pairs;
  }
  drillLanguageAnswerMode(course,mode){
    const [first,second]=this.drillLanguageModes(course);
    return mode==='choice'||mode===second[3]?second[3]:first[3];
  }
  drillModeLabels(course){
    if(!course.format)return {};
    const [a,b]=this.drillLanguageModes(course);
    return {firstName:a[0],firstAria:'1ばん、'+a[0],firstSymbol:a[1],firstHelp:a[2],
      secondName:b[0],secondAria:'2ばん、'+b[0],secondSymbol:b[1],secondHelp:b[2]};
  }
  buildDrillLanguageBank(c){
    if(c.id==='typing')return this.buildDrillTypingBank();
    if(c.id==='kana')return this.buildDrillKanaBank();
    if(c.format==='japanese')return this.buildDrillJapaneseBank(c.id);
    if(c.id==='sounds'||c.id==='sentences')return this.buildMoreEnglishBank(c.id);
    const rows=[],add=(stage,fields)=>rows.push(Object.assign({
      no:rows.length+1,sec:c.cuts[stage][1],kind:c.format
    },fields));
    if(c.id==='alpha'){
      const upper='ABCDEFGHIJKLMNOPQRSTUVWXYZ';
      for(let stage=0;stage<4;stage++){
        const firstWords=['apple','ball','cat','dog','egg','fish','goat','hand','ice','juice','key','lion','moon','nose','owl','pig','queen','rabbit','sun','tree','umbrella','violin','whale','zebra'];
        const size=stage<2?26:24;
        for(let i=0;i<size;i++){
          const word=firstWords[i],letter=stage===3?word[0].toUpperCase():upper[stage===2?i+1:i];
          const lower=letter.toLowerCase(),answer=stage===0?lower:letter;
          const text=[letter,lower,upper[i]+'　□　'+upper[i+2],word][stage];
          const hint=['おおもじと おなじ なまえの こもじだよ。','おなじ なまえの おおもじを さがそう。','ひだりの もじの つぎを いって みよう。','いちばん ひだりの もじを みよう。'][stage];
          const other=Array.from(stage===0?upper.toLowerCase():upper).filter(x=>x!==answer&&!text.includes(x));
          add(stage,{text:text,ans:answer,ask:['こもじは どれ？','おおもじは どれ？','□に はいる もじは？','はじめの もじを おおもじで えらぼう'][stage],
            choices:[other[i%other.length],other[(i+7)%other.length]],hint:hint,
            speech:stage===3?word:stage===2?upper[i]+', blank, '+upper[i+2]:letter,
            spokenAnswer:letter,main:letter+'　'+lower,sub:stage===3?word:'',
            explanation:stage===2?upper.slice(i,i+3).split('').join(' → ')+' の じゅんだよ。':
              stage===3?word+' の はじめは '+lower+'。おおもじは '+letter+'。':letter+' は おおもじ。'+lower+' は こもじ。'});
        }
      }
    }else if(c.id==='talk'){
      this.drillEnglishDialogs().forEach(([line,reply,other,third,meaning,translation],i)=>{
        add(Math.floor(i/25),{text:line,ans:reply,choices:[other,third],ask:'なんて こたえる？',
          speech:line,spokenAnswer:reply,main:reply,sub:translation,hint:meaning,explanation:'「'+meaning+'」への おへんじだよ。'});
      });
    }else{
      const words=this.drillEnglishWords(),image=row=>row[2]+' '+row[1];
      words.forEach((row,i)=>{
        const [word,ja,icon,sample]=row,stage=Math.floor(i/25),at=offset=>words[stage*25+(i+offset)%25];
        const common={speech:word,spokenAnswer:word,main:word,sub:ja,sample:sample,explanation:sample};
        if(c.id==='spell'){
          add(stage,{...common,text:image(row),ans:word,ask:'もじを じゅんに おそう',hint:'はじめは「'+word[0]+'」。'+word.length+'もじだよ。'});
        }else if(c.id==='listen'){
          add(stage,{...common,text:word,ans:image(row),choices:[image(at(7)),image(at(13))],
            audioOnly:true,ask:'きこえた ことばの えは どれ？',hint:'「'+word[0]+'」で はじまるよ。ゆっくり きこう。'});
        }else{
          add(stage,{...common,text:image(row),ans:word,choices:[at(6)[0],at(17)[0]],
            ask:'えに あう えいごは どれ？',hint:'はじめの もじは「'+word[0]+'」。おとを くらべよう。'});
        }
      });
    }
    return rows;
  }
  drillLanguageChoices(d,q){
    const count=d.answerMode==='three'?3:2;
    const options=q.choices.slice();
    if(((d.choiceSeed||0)+q.no)%2)options.reverse();
    options.length=count-1;
    options.splice(this.drillChoicePosition(d,q,count),0,q.ans);
    return options;
  }
""";
}
