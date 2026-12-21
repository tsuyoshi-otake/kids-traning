namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildDrillMathCoachScript()
    {
        return """
  // Show groups for multiplication and (only after revealing the quotient)
  // division. One row of ten in grade 1 makes crossing ten visible.
  drillDotModel(d,q){
    if(!q||d.echo||(!d.hint&&!d.revealed))return null;
    const match=/^(\d+) ([＋−×÷]) (\d+|□)(?: ＝ (\d+))?$/.exec(q.text);
    if(!match)return null;
    const a=Number(match[1]),add=match[2]==='＋',blank=match[3]==='□',b=Number(blank?match[4]:match[3]);
    const dots=(n,split,kind)=>Array.from({length:n},(_,i)=>({kind:i<split?'base':kind}));
    if(d.id==='g1'){
      const total=add?(blank?b:a+b):a,keep=add?a:blank?b:a-b;
      const label=add?(blank?'あいた ところを かぞえよう':'あおと オレンジを あわせよう'):
        (blank?'せんで けした まるを かぞえよう':'のこった まるを かぞえよう');
      return {label:label,type:'ten',groups:[{dots:dots(total,keep,add?(blank?'empty':'add'):'remove')}]};
    }
    if(d.id!=='g2'&&!(d.id==='d3'&&d.revealed))return null;
    const count=d.id==='g2'?b:q.ans,each=d.id==='g2'?a:b;
    return {label:each+'こずつ '+count+'くみ',type:'groups',
      diagram:d.id==='g2'?this.multiplicationDiagram(each,count,!!d.revealed):null,
      groups:Array.from({length:count},()=>({dots:dots(each,each)}))};
  }
  drillNumberRetry(d,q,raw){
    if(q.kind!=='num'||!/^\d+$/.test(raw))return q.hint;
    const tried=Number(raw),answer=Number(q.ans);
    if(!Number.isSafeInteger(tried)||tried===answer)return q.hint;
    // A given factor, a digit or a suggested intermediate value can equal
    // the final answer. Keep the action but omit its numbers in that case.
    const cue=(step,other=q.hint)=>(step.match(/\d+/g)||[]).some(n=>Number(n)===answer)?other:step;
    const columns=this.drillHissanParts(d,q);
    if(columns){
      if(d.answerMode==='input'&&String(raw).length>1&&Number(String(raw).split('').reverse().join(''))===answer)return 'みぎの 一の くらいから、ひとけたずつ いれよう。';
      const a=Number(columns[1]),b=Number(columns[3]),add=columns[2]==='＋';
      if(tried===(add?Math.abs(a-b):a+b))return add?'しるしは ＋。同じ くらいの 数を たそう。':'しるしは −。上の 数から 下の 数を ひこう。';
      for(const [place,unit] of [['一',1],['十',10],['百',100]]){
        if(Math.floor(tried/unit)%10===Math.floor(answer/unit)%10)continue;
        const lead=place+'の くらいを みよう。',lower=unit===10?'一':'十';
        const x=Math.floor(a/unit)%10,y=Math.floor(b/unit)%10;
        if(add){
          if(a%unit+b%unit>=unit)return lead+lower+'の くらいからの くりあがりも たしたかな？';
          if(x+y>=10)return lead+'十の まとまりは 左へ。ここには のこりを かこう。';
        }else{
          // A zero that lent to the right first needed to borrow from
          // the left. Remind the child of both steps on that column.
          const lent=a%unit<b%unit;
          if(lent&&x===0)return lead+'百から 十、十から 一へ かした あと、十は いくつ のこるかな？';
          if(lent&&x<=y)return lead+'一の くらいに かした あと、百から かりて ひこう。';
          if(lent)return lead+lower+'の くらいに かした ぶんを ひいたかな？';
          if(x<y){
            if(unit===1&&Math.floor(a/10)%10===0)return lead+'百から 十、十から 一へ かりよう。';
            return lead+'左から ひとつ かりて、この くらいで 十こに しよう。';
          }
        }
        return cue(lead+x+columns[2]+y+'を もういちど。',lead+'上と 下の 数を そろえて、もういちど。');
      }
    }
    if(d.id==='p2'){
      const inner=/\((\d+) ＋ (\d+)\)/.exec(q.text);
      if(!inner)return q.hint;
      const a=Number(inner[1]),b=Number(inner[2]),outer=Number(q.text.replace(inner[0],'').match(/\d+/)?.[0]);
      const subtract=q.text.includes('−');
      if(tried===a+b)return 'かっこの 中の かずだね。つぎは そとの かず'+(subtract?'から ひこう。':'も たそう。');
      if(subtract&&tried===outer-a+b)return 'かっこの 中は ひとまとまり。ふたつを たしてから、まとめて ひこう。';
      if(subtract&&tried===outer+a+b)return 'かっこの まえは − だよ。中を たしてから、そとの かずから ひこう。';
      if(tried===outer||tried===(subtract?outer-a:outer+a)||tried===(subtract?outer-b:outer+b))
        return 'かっこの 中には かずが ふたつ。どちらも つかったかな？';
      if(a%10+b%10===10)return 'かっこの 中の 一の くらいを あわせると、十の まとまりが できるよ。';
      return q.hint;
    }
    const parts=/^(\d+) ([＋−×÷]) (\d+|□)(?: ＝ (\d+))?$/.exec(q.text);
    if(!parts)return q.hint;
    const a=Number(parts[1]),op=parts[2],blank=parts[3]==='□',b=Number(blank?parts[4]:parts[3]);
    if(d.id==='g1'){
      const add=op==='＋';
      if(blank){
        if(tried===a||tried===b)return add?'□は これから たす ぶんだよ。あいた まるだけ かぞえよう。':
          '□は ひいた ぶんだよ。せんで けした まるだけ かぞえよう。';
        if(tried>answer)return add?'その かずだと、わくを こえるよ。あいた ところに ひとつずつ おこう。':
          'その かずだと、けしすぎるよ。のこす まるを さきに よけよう。';
        return add?'まだ あいた ところが あるよ。もうすこし たして みよう。':
          'まだ まるが おおいよ。のこす ぶんまで もうすこし けそう。';
      }
      if(add&&a+b>10){
        if(tried===10)return '10の まとまりが できたね。つぎの だんの まるも たそう。';
        if(tried===a+b-10)return 'のこりに、はじめの だんの 10も あわせよう。';
        return a+'に あと '+(10-a)+'で 10だよ。のこりも たそう。';
      }
      if(!add&&a>10){
        if(tried===10-b)return cue('10から ひいた あと、よけて おいた '+(a-10)+'も たそう。',
          '10から ひいた あと、よけて おいた ぶんも たそう。');
        if(tried===a-10)return '10の まとまりから ひいた のこりも あわせよう。';
      }
      if(add&&tried===Math.abs(a-b))return 'しるしは ＋。あおも オレンジも いっしょに かぞえよう。';
      if(add&&(tried===a||tried===b))return 'もう ひとつの いろの まるも あわせて かぞえよう。';
      if(!add&&tried===a+b)return 'しるしは −。けした まるを のぞいて かぞえよう。';
      if(!add&&tried===b)return 'けした かずと のこった かずは ちがうよ。せんの ない まるを かぞえよう。';
      if(Math.abs(tried-answer)===1)return add?'はじめの かずの つぎから、オレンジの ぶんだけ すすもう。':
        'せんの ない まるを、ひとつずつ ゆびで さして みよう。';
    }
    if(d.id==='g2'){
      if(tried===a+b)return '× は「ひとくみの かず」が なんくみかを あらわすよ。同じ かずを くりかえし たそう。';
      if(tried===answer+a)return cue('ひとくみ おおいね。'+a+'を ひいて みよう。','ひとくみ へらして かぞえよう。');
      if(tried===answer-a)return cue('あと ひとくみ。'+a+'を たして みよう。','あと ひとくみ。ひとくみぶん たそう。');
      if(tried===a||tried===b)return 'ひとくみの かずと くみの かずを みよう。ぜんぶの まるは いくつ？';
      if(tried>0&&tried%a===0&&tried/a<=9)return cue('その かずは '+(tried/a)+'くみ分だね。しきの 右の 数は 何くみかな？');
    }
    if(d.id==='d3'){
      if(blank&&(tried===a||tried===b))return '□は わる 数だよ。□に 右の 数を かけると、左の 数に なるかな？';
      if(tried===a*b)return 'わり算は 九九を ぎゃくに たどろう。ぜんぶの 数に なる かけ算を さがそう。';
      if(tried===a-b)return 'ひとくみ分を ひいた あとも、まだ 分けられるかな？ 何くみ できるか かぞえよう。';
      if(tried===a||tried===b)return 'ぜんぶの 数と ひとくみの 数を 見よう。何くみ できるかな？';
      if(tried>=1&&tried<=9)return cue(b+'×'+tried+'は '+a+'より '+(b*tried<a?'小さいね。九九の つぎへ すすもう。':'大きいね。九九を もどろう。'),
        '九九で たしかめよう。かけた 数が ぜんぶの 数と 同じに なるかな？');
    }
    return q.hint;
  }
  drillMathCoach(d,q,solved){
    if(!d||!q||!['g1','g2','h2n','h2','p2','d3'].includes(d.id))return '';
    const text=String(q.text||'').replace(/\s+/g,''),answer=Number(q.ans);
    if(!Number.isSafeInteger(answer))return '';
    // Even a given number can coincide with the answer (5 + □ = 10, 7 × 1).
    const cue=(step,other)=>(step.match(/\d+/g)||[]).some(n=>Number(n)===answer)?other:step;
    if(d.id==='p2'){
      const inside=/\((\d+)＋(\d+)\)/.exec(text);
      if(!inside)return '';
      const outside=text.replace(inside[0],'□'),sum=Number(inside[1])+Number(inside[2]);
      if(!/^(?:□＋\d+|\d+[＋−]□)$/.test(outside))return '';
      const plus=inside[1]+'＋'+inside[2],subtract=outside.includes('−');
      if(!solved)return cue('まず （'+plus+'）。その あとで '+(subtract?'ひこう。':'たそう。'),
        'かっこの なかを さきに たそう。そとで '+(subtract?'ひくよ。':'たすよ。'));
      return plus+'＝'+sum+'。かっこを '+sum+'に して、'+outside.replace('□',String(sum))+'。';
    }
    const parts=/^(\d+)([＋−×÷])(\d+|□)(?:＝(\d+))?$/.exec(text);
    if(!parts)return '';
    const a=Number(parts[1]),op=parts[2],blank=parts[3]==='□',b=Number(blank?parts[4]:parts[3]);
    if(!Number.isSafeInteger(a)||!Number.isSafeInteger(b))return '';
    if(d.id==='g2'&&op==='×'){
      if(b===1)return solved?'ひとふくろに '+a+'こ。ひとふくろだけで '+a+'×1＝'+answer+'。':
        '「かける いち」は ひとまとまり。中に いくつ あるかな？';
      if(!solved)return cue(a+'×'+(b-1)+'を 思い出そう。そこに '+a+'を たすよ。',
        'ひとつ 前の 九九に、もう ひとつ分を たそう。');
      const previous=a*(b-1);
      return a+'×'+(b-1)+'＝'+previous+'。あと ひとつ分で '+previous+'＋'+a+'＝'+answer+'。';
    }
    if(d.id==='d3'&&op==='÷'){
      if(!solved){
        if(a===answer)return 'ひとつずつ 分けると、いくつの 組に なるかな？';
        if(b===answer)return '九九で 同じ 数どうしを かけて '+a+'に なるのは？';
        return blank?'わる数を さがそう。'+b+'×□で '+a+'に なるかな？':
          b+'の だんを となえて、'+a+'に なる ところを さがそう。';
      }
      return b+'×'+answer+'＝'+a+'。'+(blank?b+'こずつに 分けると、組の 数が □だよ。':
        b+'こずつで '+answer+'組 できるよ。');
    }
    if(op!=='＋'&&op!=='−')return '';
    const add=op==='＋';
    if(d.id==='g1'){
      if(blank){
        const whole=add?b:a,known=add?a:b;
        if(!solved)return cue(add?known+'から '+whole+'まで あと いくつ すすむかな？':
          whole+'から '+known+'まで いくつ もどるかな？',
          add?'10ぽんの ゆびで、まだ ひらいて いないのは なんぼん？':
          '10ぽんの ゆびで、のこす ぶんを よけて みよう。');
        return (add?'ぜんぶから はじめの かずを ひくよ。':'はじめの かずから のこりを ひくよ。')+
          whole+'−'+known+'＝'+answer+'。';
      }
      if(add&&a+b>10){
        const need=10-a,rest=b-need;
        if(!solved)return a+'に あと いくつで 10かな？ '+b+'を わけよう。';
        return b+'を '+need+'と '+rest+'に わけるよ。'+a+'＋'+need+'＝10。10＋'+rest+'＝'+answer+'。';
      }
      if(!add&&a>10){
        if(!solved)return cue('10と '+(a-10)+'に わけよう。さきに 10から ひいて、よけた ぶんを たそう。',
          'さきに 10から ひこう。のこした ぶんは あとで たすよ。');
        return '10−'+b+'＝'+(10-b)+'。のこした '+(a-10)+'を たして '+(10-b)+'＋'+(a-10)+'＝'+answer+'。';
      }
      if(!solved)return add?a+'から '+b+'つ すすもう。どこに つくかな？':
        cue(a+'この まるを かいて '+b+'こ けそう。いくつ のこる？',
          a+'この まるを かいて、ひく ぶんを けそう。');
      const path=Array.from({length:b+1},(_,i)=>a+(add?i:-i));
      return b+'つ '+(add?'すすむよ。':'もどるよ。')+path.join('→')+'。';
    }
    if(d.id!=='h2'&&d.id!=='h2n')return '';
    // Work from the ones column. After borrowing through a zero, that zero
    // has nine left for its own column and the next column still owes one.
    const steps=[],places=['一','十','百'];
    let transfer=0,firstChange='',throughZero=false;
    for(let i=0,p=1;i<places.length&&(p<=a||p<=b);i++,p*=10){
      const x=Math.floor(a/p)%10,y=Math.floor(b/p)%10;
      const top=add?x:x-transfer,change=add?x+y+transfer>=10:top<y;
      const left=top+(!add&&change?10:0),extra=add&&transfer?'＋1':'';
      const value=add?left+y+transfer:left-y;
      if(left||y||extra||p*10<=a)steps.push(left+op+y+extra+'＝'+value);
      if(change&&!firstChange)firstChange=places[i]+'の くらいで '+x+op+y;
      if(!add&&change&&Math.floor(a/(p*10))%10===0)throughZero=true;
      transfer=change?1:0;
    }
    if(!solved){
      if(throughZero)return cue('右の '+a%10+'から '+b%10+'を ひくよ。百から 十、十から 一へ かりよう。',
        '十の くらいが ゼロだね。百から 十、十から 一へ かりよう。');
      if(firstChange)return cue('右から。'+firstChange+'。'+(add?'10に とどくかな？':'そのまま ひけるかな？'),
        '右から。たらない くらいは 左から かりよう。');
      return cue('右の '+a%10+op+b%10+'から。左へ ひとけたずつ すすもう。',
        '右の はしから、同じ くらいの 数どうしを ひこう。');
    }
    const rule=throughZero?'百から くずし、十は 9。':firstChange?(add?'10で 1くり上げ。':'左から かりて 10たす。'):'';
    return rule+'右から '+steps.join('、')+'。';
  }
""";
    }
}
