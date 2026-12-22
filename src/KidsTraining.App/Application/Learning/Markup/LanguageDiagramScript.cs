namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string LanguageDiagramScript = """
  counterSymbol(unit){
    return {本:'✏️',冊:'📘',枚:'📄',匹:'🐈',台:'🚗',杯:'🥛',個:'🍎',羽:'🐦',
      足:'👟👟',着:'👕',軒:'🏠',人:'🧑'}[unit];
  }
  languageDiagram(q,worked){
    const scene=this.readingSceneDiagram(q,worked);
    if(scene)return scene;
    const p=q.prompt,k=q.subtype||q.skill;
    const {box,label,line,put,draw,flow,blue,teal,ink,orange}=this.diagramCanvas(k||'words');
    const finish=height=>draw(height,p+(worked?' '+q.answer:''));
    const symbol=(x,y,s,size)=>put('text',{x,y,fontFamily:'Segoe UI Emoji, Apple Color Emoji, Noto Color Emoji, sans-serif',
      textAnchor:'middle',fontSize:size},s);
    if(k==='counter'){
      const match=/^([1-3])([本冊枚匹台杯個羽足着軒人])$/.exec(q.readingTarget);
      if(!match)return null;
      const n=+match[1],unit=match[2],item=this.counterSymbol(unit);
      for(let i=0;i<n;i++){
        const x=180+100*(i-(n-1)/2);
        box(x-45,7,90,61,'#fff',blue,12);
        if(unit==='杯'){
          put('path',{d:'M'+(x-17)+' 18h34l-4 40h-26Z',fill:'#e8f7ff',stroke:blue,strokeWidth:2});
          put('path',{d:'M'+(x-14)+' 30h28l-3 26h-22Z',fill:'#78c9ef'});
        }else symbol(x,unit==='足'?47:51,item,unit==='足'?32:38);
      }
      label(180,97,q.readingTarget+'　'+(worked?q.answer:'？'),teal,21);
      return finish(108);
    }
    const members=p.match(/^(.+) は なんの なかま？$/);
    if(members){
      const symbols={りんご:'🍎',みかん:'🍊',ばなな:'🍌',ぶどう:'🍇',いぬ:'🐕',ねこ:'🐈',うま:'🐎',ぞう:'🐘',
        バス:'🚌',でんしゃ:'🚃',ふね:'🚢',ひこうき:'✈️',にんじん:'🥕',きゅうり:'🥒',なす:'🍆',
        はれ:'☀️',あめ:'🌧️',くもり:'☁️',ゆき:'❄️'};
      const colors={あか:'#df3749',あお:'#297cda',しろ:'#fff',きいろ:'#ffe555'};
      const words=members[1].split('・');
      if(words.length!==3)return null;
      for(const [i,word] of words.entries()){
        const x=60+i*120;
        if(colors[word])put('circle',{cx:x,cy:32,r:23,fill:colors[word],stroke:ink,strokeWidth:2});
        else if(word==='だいこん'){
          put('path',{d:'M'+(x-10)+' 19q10 -6 20 0q2 20 -13 37q-10 -15 -7 -37',fill:'#fff',stroke:teal,strokeWidth:2});
          for(const dx of [-9,0,9])line(x,17,x+dx,4,'#349343',5);
        }else if(symbols[word])symbol(x,45,symbols[word],40);
        else return null;
        label(x,78,word,ink,17);
      }
      put('path',{d:'M60 88v7H300v-7 M180 95v9',stroke:teal,strokeWidth:2,fill:'none'});
      label(180,128,worked?q.answer:'なんの なかま？',teal,19);
      return finish(138);
    }
    const opposite=p.match(/^「(.+)」の はんたいの ことば/);
    if(opposite){
      const word=opposite[1],other=worked?q.answer:'？';
      const bars={大きい:[57,53],小さい:[25,23],たかい:[31,54],ひくい:[31,19],ながい:[105,14],みじかい:[43,14],
        ひろい:[99,43],せまい:[35,43]};
      const arrows={みぎ:'→',ひだり:'←',うえ:'↑',した:'↓'};
      const pictures={あさ:'🌅',よる:'🌙',あつい:'🥵',さむい:'🥶',はやい:'🐇',おそい:'🐢',あかるい:'☀️',くらい:'🌑'};
      if(!bars[word]&&!pictures[word]&&!arrows[word])return worked?flow([word,other]):null;
      for(const [x,w] of [[83,word],[277,other]]){
        if(bars[w]){
          const [a,b]=bars[w];
          box(x-a/2,62-b,a,b,'#9bd9f6',blue,4);
        }else if(pictures[w])symbol(x,51,pictures[w],43);
        else label(x,54,arrows[w]||'？',teal,45);
        label(x,89,w,ink,20);
      }
      label(180,53,'↔',orange,34);
      return finish(101);
    }
    // Keep the original order. Only the explanation shows the target word
    // or a syntactic link the child has been asked to identify.
    const sentence=p.match(/^「([^」]+)。」/);
    if(sentence&&(/しゅご|じゅつご|くわしく して/.test(p)||k==='modifier-target'||k==='subject-predicate')){
      const phrases={
        '白い雲がゆっくり流れる':'白い 雲が ゆっくり 流れる','小さな鳥が高く飛んだ':'小さな 鳥が 高く 飛んだ',
        '風が強く吹く':'風が 強く 吹く','妹がとても楽しそうに歌った':'妹が とても 楽しそうに 歌った',
        '赤い花が静かにゆれる':'赤い 花が 静かに ゆれる','弟は昨日、図書室で本を借りた':'弟は 昨日 図書室で 本を 借りた'
      };
      const words=(phrases[sentence[1]]||sentence[1]).split(/\s+/);
      if(words.length<2)return null;
      const source=p.match(/」(?:の|で)\s*「([^」]+)」が/)?.[1];
      const step=344/words.length,x=i=>8+(i+.5)*step;
      const target=worked?words.findIndex(word=>word===q.answer||word.replace(/[がをで]$/,'')===q.answer):-1;
      for(const [i,word] of words.entries()){
        const active=i===target,mark=word===source;
        box(x(i)-step/2+2,8,step-4,38,active?'#a4eed6':mark?'#ffe4a3':'#fff',active?teal:mark?orange:blue,6);
        label(x(i),33,word,ink,Math.min(20,Math.floor((step-7)/word.length)));
      }
      if(source&&words.includes(source)&&target>=0){
        const start=x(words.indexOf(source)),end=x(target);
        put('path',{d:'M'+start+' 46V63H'+end+'V48m-6 7 6 -7 6 7',fill:'none',stroke:teal,strokeWidth:2.5});
      }
      const ask=source?'「'+source+'」 → ':/しゅご|主語/.test(p)?'だれが・なにが → ':'どうする → ';
      label(180,source&&worked?90:75,ask+(worked?q.answer:'？'),teal,18);
      return finish(source&&worked?101:86);
    }
    if(k==='match-keigo-actors'){
      const verbs=p.includes('資料')?['入る','渡す']:p.includes('絵')?['見る','見る']:['言う','答える'];
      return flow(['先生|'+verbs[0],'私|'+verbs[1]]);
    }
    if(k==='kanbun-order'){
      const chars=p.match(/漢文「([^」]+)」/)?.[1];
      const order={客訪友:[1,3,2],鳥鳴:[1,2],児読書:[1,3,2],不知名:[3,2,1],人愛花:[1,3,2],風動葉:[1,3,2]}[chars];
      if(!order)return null;
      for(const [i,char] of [...chars].entries()){
        const x=180+94*(i-(chars.length-1)/2);
        box(x-34,5,68,50,'#fff',blue,5);
        label(x,42,char,ink,30);
        if(worked)label(x,82,order[i]+'番',teal,19);
      }
      return finish(worked?94:62);
    }
    if(k==='compare-quantities'){
      const values=Array.from(p.matchAll(/([甲乙東西][組校]).*?(\d+)人中(\d+)人/g));
      if(values.length!==2)return null;
      const scale=225/Math.max(...values.map(r=>Number(r[2])));
      for(const [i,[,name,total,part]] of values.entries()){
        const y=9+i*57,w=worked?225:total*scale;
        label(33,y+20,name,ink,17);
        box(67,y,w,24,'#fff3d8');box(67,y,w*part/total,24,'#91dbcd',teal);
        label(180,y+46,part+'人 ／ '+total+'人',ink,16);
        if(worked)label(325,y+20,100*part/total+'%',teal,16);
      }
      return finish(123);
    }
    if(!worked)return null;
    if(k==='order-by-cause'||k==='order-by-reference'){
      const order=q.answer.split('→'),texts=Object.fromEntries([...p.matchAll(/([アイウ])「([^」]+)」/g)].map(m=>[m[1],m[2]]));
      if(order.length!==3||order.some(i=>!texts[i]))return null;
      return flow(order.map(i=>i+'|'+texts[i].slice(0,4)+'…'),order.map(i=>texts[i]).join(' → '));
    }
    return null;
  }
""";
}
