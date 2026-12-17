namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildDrillLetterInputScript() => """
  drillLetterQuestion(q){return !!q&&(q.kind==='spell'||q.kind==='typing');}
  drillLetterKeys(e,q){
    if(!this.drillLetterQuestion(q))return false;
    // Before composition starts some Japanese IMEs report Process even
    // for physical letter keys. Only use KeyA..KeyZ on this non-editable board.
    const key=e.key==='Process'&&/^Key[A-Z]$/.test(e.code)?e.code.slice(-1):String(e.key||'');
    if(/^[a-z]$/i.test(key)){
      e.preventDefault();this.drillEnterLetter(key);
    }else if(key==='Backspace'||key==='Delete'){
      e.preventDefault();this.drillEraseLetter();
    }
    return true;
  }
  drillSpellTiles(d,q){
    const letters=q.ans.split(''),seed=(d.choiceSeed^Math.imul(q.no,2654435761))>>>0;
    const tiles=this.drillChoiceOrder(letters.length,seed).map(i=>letters[i]);
    if(tiles.join('')===q.ans)tiles.push(tiles.shift());
    return tiles;
  }
  // Locate the kana in the spelling the child actually chose (TI / CHI,
  // N / NN, doubled consonant / XTU). A small ゃゅょ forms one sound.
  drillKanaAtKey(text,code,index){
    const spellings=this.drillKanaSpellings();
    let at=0;
    for(let i=0;i<text.length;i++){
      if(/[ゃゅょ]/.test(text[i+1]||'')){
        const separate=code.slice(at).match(/^([a-z]+)[xl]y[auo]$/);
        if(separate)return index<at+separate[1].length?text[i]:text[i+1];
        return text.slice(i,i+2);
      }
      const ch=text[i];
      if(ch==='っ')at+=code.slice(at).match(/^[xl]ts?u/)?.[0].length||1;
      else if(ch==='ん'&&code.startsWith('nn',at))at+=2;
      else at+=spellings[ch].find(part=>code.startsWith(part,at)).length;
      if(index<at)return ch;
    }
    return text;
  }
  drillLetterRetry(d,q,raw){
    const input=String(raw||'').toLowerCase();
    let choices=q.accepted||[q.ans],pos=0;
    for(const letter of input){
      const matching=choices.filter(code=>code[pos]===letter);
      if(!matching.length)break;
      choices=matching;
      pos++;
    }
    const code=choices[0],key=code[pos];
    if(!key)return '';
    const prefix=code.slice(0,pos),spell=q.kind==='spell';
    const good=pos?'「'+(spell?prefix:prefix.toUpperCase())+'」まで できたね。':'';
    const repeat=pos>0&&prefix[pos-1]===key;
    if(spell)return good+(pos+1)+'もじめは「'+key+'」'+(repeat?'を もうひとつ。':'を さがそう。');
    const upper=key.toUpperCase(),place=this.drillTypingKeys()[upper];
    if(d.id==='typing'&&q.spokenAnswer)return place.hint+place.finger+'で '+upper+'を おそう。';
    const kana=this.drillKanaAtKey(q.text,code,pos);
    if(kana==='っ'&&key===code[pos+1]){
      return good+'ちいさい「っ」だね。'+(pos+1)+'つめから '+place.finger+'で '+upper+'を 2かい おそう。';
    }
    const example=choices.some(option=>option[pos]!==key)?'たとえば ':'';
    return good+(pos+1)+'つめの キーは '+example+'「'+kana+'」の '+upper+'。'+place.finger+'で '+(repeat?'もういちど。':'おそう。');
  }
  drillLetterProgress(d,q,input,usedTiles){
    const updated=Object.assign({},d,{usedTiles});
    // Refresh guidance after a correction or undo without resetting the miss
    // or help flags used to award credit and to choose the next review set.
    if(d.hint||d.tried){
      updated.mark='';updated.tried='';
      updated.hint=this.drillLetterRetry(d,q,input);
    }
    return updated;
  }
  drillEnterLetter(value,index){
    const d=this.state.drill;
    if(!d||d.done||d.echo||this._drillSaveRetry)return;
    const q=this.drillQuestion(),letter=String(value).toLowerCase();
    if(!this.drillLetterQuestion(q)||!/^[a-z]$/.test(letter))return;
    const prefix=String(this.state.input||''),next=prefix+letter,accepted=q.accepted||[q.ans];
    const used=d.usedTiles||[];
    if(q.kind==='spell'&&index!=null&&used.includes(index))return;
    if(!accepted.some(answer=>answer.startsWith(next))){
      this.drillAnswerWith(next);
      return;
    }
    // Accept a complete spelling immediately, including alternatives such as SI.
    // The echo blocks both physical keys and taps until advance.
    let taken=used;
    if(q.kind==='spell'){
      const tiles=this.drillSpellTiles(d,q);
      const at=index==null?tiles.findIndex((ch,i)=>ch===letter&&!used.includes(i)):index;
      if(at<0||tiles[at]!==letter)return;
      taken=used.concat(at);
    }
    const patch={input:next,drill:this.drillLetterProgress(d,q,next,taken)};
    if(accepted.includes(next)){
      this.setState(patch,()=>this.drillAnswerWith(next));
    }else{
      this.sfx('step');this.setState(patch);
    }
  }
  drillEraseLetter(){
    const d=this.state.drill;
    if(!d||d.done||d.echo||this._drillSaveRetry||!this.state.input)return;
    const q=this.drillQuestion();
    if(!this.drillLetterQuestion(q))return;
    const input=this.state.input.slice(0,-1);
    this.sfx('tap');
    this.setState({input,drill:this.drillLetterProgress(d,q,input,(d.usedTiles||[]).slice(0,-1))});
  }
  drillLetterView(d,q){
    const typed=String(this.state.input||''),spell=q.kind==='spell',used=d.usedTiles||[];
    const answers=(q.accepted||[q.ans]).filter(a=>a.startsWith(typed)),target=answers[0]||q.ans;
    const guide=d.answerMode==='guide'||d.revealed;
    const next=answers.map(a=>a[typed.length]).filter(Boolean);
    const label=ch=>spell?ch:ch.toUpperCase();
    const key=(ch,i)=>{
      const taken=spell&&used.includes(i);
      return {label:label(ch),state:taken?'used':(guide||d.hint)&&!d.echo&&next.includes(ch)?'next':'ready',
        disabled:taken||d.echo?'true':'false',home:!spell&&(ch==='f'||ch==='j')?'true':'false',
        onTap:()=>this.drillEnterLetter(ch,spell?i:null)};
    };
    const rows=spell?[this.drillSpellTiles(d,q)]:['qwertyuiop','asdfghjkl','zxcvbnm'].map(row=>row.split(''));
    const slots=target.split('').map((ch,i)=>({
      label:i<typed.length||guide||(!spell&&q.spokenAnswer)||(d.hint&&i===typed.length)?label(ch):'_',state:i<typed.length?'done':i===typed.length?'now':'later'
    }));
    return {kind:q.kind,slots:slots,rows:rows.map(row=>({keys:row.map(key)})),
      entered:typed?typed.toUpperCase():'まだ ない',onErase:()=>this.drillEraseLetter(),
      instruction:spell?'もじを じゅんに おそう':q.spokenAnswer?'おなじ キーを おそう':'ローマじで うとう',
      tip:!spell&&q.spokenAnswer?q.explanation:'',showTip:!spell&&!!q.spokenAnswer&&!d.hint&&!d.revealed&&!d.echo};
  }
""";
}
