namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string AdaptiveChoiceScript = """
  adaptiveChoiceReason(q,answer){
    return this.adaptiveChoiceCue(q,answer)?.[0]||'';
  }
  adaptiveChoiceHint(q,answer,miss){
    if(miss!==1&&miss!==2)return '';
    const cue=this.adaptiveChoiceCue(q,answer);
    return cue?cue[miss]+'　':'';
  }
  adaptiveChoiceCue(q,answer){
    // Return a practice focus, not a claim about how the learner was thinking.
    // Match the value of the option rather than its shuffled position.
    if(!q||answer==null||q.writtenArithmetic||q.mode==='type'||q.topic==='keyboard')return null;
    const chosen=String(answer).trim(),right=String(q.answer??'').trim(),grade=Number(q.unitGrade||q.grade);
    if(!chosen||!right||chosen===right||!(grade>=1&&grade<=12))return null;
    if(q.choices?.length&&!q.choices.some(v=>String(v).trim()===chosen))return null;
    const skill=q.skill||'',text=String(q.prompt||''),topic=q.topic;
    if(grade<=3){
      if(topic==='clock'&&q.isClock&&q.h&&Number.isFinite(q.m)){
        if(chosen.startsWith(String(q.m/5||12)+'じ')&&q.h!==(q.m/5||12))
          return ['conditions','ながい はりの さす すうじを「じ」に していないかな？','「なんじ」は みじかい はり。ながい はりは 12から めもりを かぞえよう。'];
      }
      if(topic==='measure'&&/^\d+\s*(cm|mm|m|mL|dL|L|g|kg)$/.test(chosen)){
        const [unit]=chosen.match(/[a-z]+$/i);
        if(right.match(/[a-z]+$/i)?.[0]!==unit)return ['conditions','もんだいの さいごの たんいを もういちど みよう。','おなじ かずでも、たんいが ちがうと おおきさが かわるね。'];
      }
      if(topic==='rika'&&skill==='weight-parts'){
        if(text.includes(chosen))return ['conditions','その おもさは ぜんぶ？ それとも いちぶ？','はじめと あとの おもさを わけて、なにを はかりたいか みよう。'];
        if(/だけの|だけで/.test(text))return ['calculation','ぜんぶの おもさに、もとの ぶんを たして いないかな？','もとから あった ぶんを のぞくには、たすかな、ひくかな。'];
      }
      if(topic==='shakai'&&skill==='map-direction'&&/^[東西南北]$/.test(chosen)){
        const opposite={北:'南',南:'北',東:'西',西:'東'};
        if(opposite[chosen]===right)return ['conditions','いく むきと かえる むきでは、やじるしは どう かわる？','どこから みるのかを きめて、そこから ゆびで たどろう。'];
        return ['concept','たての むきと よこの むきを わけよう。','きたを うえに した ちずで、みぎと ひだり、うえと したを みよう。'];
      }
      if(topic==='sougou'&&skill.startsWith('question-')){
        if(/何人|いくつ|いく人/.test(chosen))return ['conditions','その ききかたでは、かずを たずねて いるよ。','しりたいのは かずかな？ いつ、どこ、なぜ かな？'];
        if(/いつ|何時|よう日/.test(chosen))return ['conditions','それは ときを たずねる ことばだね。','ときが わかると、しりたい ことの こたえに なるかな？'];
      }
      if(topic==='eigo'&&/(?:like|can|have|ability|preference)/.test(skill)){
        if(/\bcan\b/i.test(chosen)&&!/\bcan\b/i.test(right))return ['concept','can は できる ことを いうよ。','すきな こと、もっている もの、できる ことを わけよう。'];
        if(/\blike\b/i.test(chosen)&&!/\blike\b/i.test(right))return ['concept','like は すきな ことを いうよ。','すきかどうかを きかれたのかな？ はじめの ことばに もどろう。'];
      }
      return null;
    }
    const numeric=value=>value.replace(/[−－]/g,'-').match(/^(-?\d+(?:\.\d+)?)(人|個|店|こ|本|枚|冊|点|台|票|秒|分|時間|回|倍|通り|円|万円|％|%|[kmc]?m[²³]?|kg|g|mL|L|バイト|ビット)?$/);
    if(topic==='rika'){
      if(skill==='pendulum-time'&&chosen.endsWith('秒')){
        if(text.includes(chosen))return ['conditions','選んだ時間は、何往復にかかった時間かな？','求めるのが1往復か、何往復かの合計かを確かめよう。'];
        if(Number.parseFloat(chosen)*2===Number.parseFloat(right))
          return ['conditions','行きだけの時間になっていないかな？','もとのはしにもどるまでが1往復。帰りの分も入れたか見よう。'];
      }
      if(/^litmus-/.test(skill)){
        if(chosen==='中性')return ['concept','中性なら、赤と青の紙はそれぞれどうなる？','初めの色と後の色を並べて、変化した紙があるか見よう。'];
        if(/酸性|アルカリ性/.test(chosen)&&!/中性と/.test(chosen))return ['conditions','何色になったかだけでなく、何色から変わったか見よう。','記録にない変化を足していないかな？ 分かる範囲で考えよう。'];
      }
      if(/^lever-/.test(skill)&&/個/.test(chosen)&&text.includes(chosen))
        return ['conditions','選んだ個数は、どちら側のどの位置の数かな？','個数のほかに、支点から何目もりかを両側で確かめよう。'];
      if(/^moon-/.test(skill)&&/半分に切|欠ける|のびる|倍になる/.test(chosen))
        return ['concept','月そのものと、明るく見える部分を分けよう。','同じ球に光を当てたまま、見る位置を変えたらどう見えるかな？'];
      if(/combustion|gas-exchange/.test(skill)&&/全部|なくなる|0％|すべて/.test(chosen))
        return ['conditions','割合が小さいことと、0になることは同じかな？','前と後の気体をくらべるときは、残っている分も見よう。'];
      if(skill==='river-erosion'||skill==='river-transport'||skill==='river-deposition'){
        if(chosen==='侵食'||/けずる/.test(chosen))return ['concept','けずるのは、もとの土地がへるときだよ。','土がへった場所か、土が動いた場面か、積もった場所かを分けよう。'];
        if(chosen==='運搬'||/運ぶ/.test(chosen))return ['concept','運ぶはたらきでは、土や砂が水といっしょに動くよ。','問題の砂は動いているかな？ それとも、すでに止まったかな？'];
      }
    }
    if(topic==='shakai'){
      if(skill==='trade-direction'&&/輸入|輸出/.test(chosen)){
        if(chosen==='輸入')return ['conditions','受け取る国から見た言い方を選んだね。','聞かれた国を出発するのか、その国に入るのかを確かめよう。'];
        if(chosen==='輸出')return ['conditions','送り出す国から見た言い方を選んだね。','品物が動く向きを、聞かれた国の側からたどってみよう。'];
        return ['conditions','同じ品物でも、二つの国で言い方が変わるよ。','選んだ二つの言葉と、品物を売る国、買う国を順に合わせよう。'];
      }
      if(skill==='disaster-support-roles'){
        if(chosen==='自助')return ['conditions','自分や家族で行う例をさがしているかな？','どこまでが自分たちの家のことか、だれが動いたのかを見よう。'];
        if(chosen==='共助')return ['conditions','地域の人どうしで助け合う場面かな？','住民が協力したのか、市が行ったのかに注目しよう。'];
        if(chosen==='公助')return ['conditions','市や県などが行ったことかな？','家庭、地域の人、市のどれが中心か、文の初めを読み直そう。'];
      }
      if(['separation-of-powers','parliamentary-system'].includes(skill)){
        if(chosen==='国会')return ['concept','法律や予算を話し合って決める仕事かな？','決める、実際に進める、裁判を行う。このうちどの仕事かを考えよう。'];
        if(chosen==='内閣')return ['concept','国の政治を実際に進める仕事を選んだよ。','案を作る仕事と、話し合って決める仕事を区別しよう。'];
        if(chosen==='裁判所')return ['concept','事件について裁判を行う仕事かな？','法律を使って判断することと、法律を作ることはちがうね。'];
      }
    }
    if(topic==='gijutsu'){
      if(skill==='design-dimensions'&&chosen.endsWith('cm')){
        if(text.includes(chosen))return ['conditions','選んだ長さは、使う前の全体の長さかな？','あけておく場所や切るときにへる分を、図に入れて考えよう。'];
        if(/左右|上下/.test(text))return ['calculation','両側の分をそれぞれ数えたかな？','一方のはしと反対のはしの長さを書いてから、全体と部分をくらべよう。'];
      }
      if(skill==='missing-reading'){
        if(/0/.test(chosen))return ['concept','記録がないとき、実際に0と測ったといえるかな？','測定できた日と、何も分からない日を分けてみよう。'];
        if(/入れる|写す/.test(chosen))return ['conditions','別の日の値を使うと、その日に測ったように見えないかな？','実際の記録と、ほかの値から予想したことを分けよう。'];
      }
      if(skill==='condition-boundary'){
        if(/両方|星と丸/.test(chosen))return ['conditions','二つの条件で境目の数が重なっているかな？','以上や以下は同じ値をふくむね。未満や「より小さい」も同じかな？'];
        if(/残り|星|月|三角|丸|以上|以下|長い/.test(chosen))return ['conditions','選んだ動きになる条件に、ちょうど同じ値を入れてみよう。','境目の一つ前、同じ値、一つ後を順にくらべよう。'];
      }
      if(skill==='binary-values'&&/ビット/.test(text)&&chosen==='32')
        return ['conditions','表せる値の個数と、最大の値を区別しよう。','0も一つの値。0から始めて数えると、最後の番号はいくつかな。'];
      if(skill==='array-index'&&text.includes('0')){
        if(chosen.startsWith('［'))return ['conditions','代入先と、計算のために読む場所を区別しよう。','左辺の添字を0から数え、その要素以外も変えていないか確認しよう。'];
        return ['conditions','配列の先頭を1番目として添字を付けていないかな？','各要素の下に0から順に番号を書こう。括弧が重なる場合は内側から読む。'];
      }
      if(skill==='data-size'&&chosen.endsWith('バイト')&&parseInt(chosen)===parseInt(right)*8)
        return ['calculation','ビットで求めた数をそのままバイトにしていないかな？','8ビットを1組にして、何組あるか考えよう。'];
    }
    if(topic==='eigo'){
      if(/^(Where|When|What time|How many|Why)\b/i.test(chosen)){
        const word=chosen.match(/^(Where|When|What time|How many|Why)\b/i)[0].toLowerCase();
        if(!right.toLowerCase().startsWith(word+' ')){
          const focus={where:'場所',when:'時',why:'理由','what time':'時こく','how many':'数'}[word];
          return ['conditions','選んだ文は「'+focus+'」をたずねているよ。','知りたいのは何かな？ 答える人が言いそうな言葉を考えよう。'];
        }
      }
      if(/^(yes|no),/i.test(chosen)&&/^(yes|no),/i.test(right)&&/\b(can|do)\b/i.test(text))
        return chosen.split(',')[0]===right.split(',')[0]?
          ['concept','答えの初めより、後に続く動詞に注目しよう。','聞かれた文が Do と Can のどちらで始まったか、もう一度見よう。']:
          ['conditions','「はい」「いいえ」のどちらを伝える場面かな？','できるかどうか、好きかどうかを日本語でたしかめてから英語にもどろう。'];
      if(/past-|simple-past/.test(skill)&&/every day|tomorrow|will /.test(chosen))
        return ['conditions','選んだ文の時を表す言葉を見てみよう。','毎日のことか、これからのことか、すでにしたことかを分けよう。'];
      if(grade>=10&&/^(All |Every |Always |Nobody |No one )/.test(chosen)&&!/^(All |Every |Always |Nobody |No one )/.test(right))
        return ['conditions','選んだ文は対象や頻度を強く限定している。','例外がないと言える根拠を本文から探そう。一部の事例を全体に広げていないかな。'];
    }
    if(topic==='bun'||topic==='goi'||topic==='dokkai'){
      if(skill==='quote-exactly'&&chosen.startsWith('「')&&chosen.endsWith('」')){
        const quote=chosen.slice(1,-1);
        if(!text.includes(quote))return ['conditions','元の文と一文字ずつ見くらべよう。','言いかえた言葉や、ぬけた記号がないか、かっこの中をたどろう。'];
        if(chosen.length<right.length)return ['conditions','もとの言葉の一部だけを選んでいないかな？','聞かれた人の言葉をどこからどこまで写すか、文の終わりまで見よう。'];
      }
      if(/honorific|humble|keigo/.test(skill)&&/になられ|しゃられ|上がられ/.test(chosen))
        return ['concept','すでに相手を敬う言い方に「られる」を重ねていないかな？','ふつうの言い方にもどしてから、相手を敬う形を一つ選ぼう。'];
    }
    if(topic==='sougou'||topic==='gijutsu'){
      if(skill==='point-difference'||skill==='relative-change'&&/ポイント/.test(text)){
        if(/ポイント$/.test(chosen)&&text.includes(parseFloat(chosen)+'％'))
          return ['conditions','選んだのは一方の割合そのものかな？','ポイントは二つの割合の差を表す。前と後の両方を使おう。'];
        if(chosen.endsWith('ポイント'))return ['calculation','差を求める計算と、何倍かを求める計算を区別しよう。','それぞれの割合を百分率で表し、二つの数の差を調べよう。'];
      }
      if(skill==='proposal-constraints'&&grade>=10){
        // The order of the two requirements can differ from the order of the fields.
        let matched=0;
        for(const [bound,field,minimum] of [
          [/予算は?(\d+)万円/,/(?:総額)?(\d+)万円/],
          [/設置(\d+)日以内/ ,/(\d+)日/],
          [/参加者(\d+)人全員/ ,/(\d+)席/,true],
          [/徒歩(\d+)分以内/ ,/徒歩(\d+)分/],
          [/(\d+)部以上/ ,/紙(\d+)部/,true],
          [/担当者を(\d+)人以内/ ,/担当(\d+)人/],
          [/最長を(\d+)分以内/ ,/最長(\d+)分/]
        ]){
          const limit=text.match(bound),amount=chosen.match(field);
          if(!limit||!amount)continue;
          matched++;
          if(minimum?Number(amount[1])<Number(limit[1]):Number(amount[1])>Number(limit[1]))
            return ['conditions','選んだ案の「'+amount[0]+'」に注目しよう。',minimum?'必要な最低限の量を下回っていないかな？':'許される上限と案の値を比べよう。上限と同じ値は条件に含まれる。'];
        }
        if(matched===2)return ['calculation','必須条件を満たす候補がほかにもないかな？','条件を満たす案を残してから、比較する指標が最大か最小かを確かめよう。'];
      }
    }
    if(['sougou','gijutsu','shakai','dokkai','bun'].includes(topic)&&
       /(?:sample|survey|evidence|observation|limit-conclusion|inquiry-defense|other-causes|verify-sources|photo-evidence|historical-sources)/.test(skill)){
      if(/全員|みんな|必ず|だれでも|すべて/.test(chosen)&&!/全員|みんな|必ず|だれでも|すべて/.test(right))
        return ['conditions','選んだ答えは広い範囲まで言い切っているね。','調べた人や時期をこえても、同じだと言える記録はあるかな？'];
      if(/と思う|気がする|気持ち|感想/.test(chosen)&&!/気持ち|感想|意見/.test(right))
        return ['concept','選んだ答えは人によって感じ方が変わらないかな？','数えたこと、記録にある言葉、自分が考えたことを分けよう。'];
    }
    const value=numeric(chosen),correct=numeric(right);
    if(!value||!correct)return null;
    const n=Number(value[1]),expected=Number(correct[1]);
    if(n!==0&&n===-expected&&grade>=7&&['kazu','shape','order','chart','rika'].includes(topic))
      return ['calculation','絶対値と符号を別々に確かめよう。','引く順番や負の数をかけた回数を確かめ、正と負を区別しよう。'];
    if(skill==='pendulum-time'&&chosen.endsWith('秒')&&n===expected*10)
      return ['calculation','回数のまとまりを一つ多く数えていないかな？','何往復の時間を求めるか確かめてから、1往復あたりの時間に直そう。'];
    if(skill==='independent-choices'){
      const amounts=[...text.matchAll(/([0-9]+)(?:種類|本|つ)/g)].map(m=>Number(m[1]));
      if(amounts.length===2&&n===amounts[0]+amounts[1])
        return ['calculation','二つの数をたしたね。両方から一つずつ選ぶときも同じかな？','一つ目を固定し、二つ目が何通りあるかを調べよう。'];
    }
    if(/^(?:percent-rate|part-and-whole|multiple-responses|weighted-comparison|food-self-sufficiency|percent-whole|percent-part|relative-change|frequency-percent)$/.test(skill)){
      if(/[％%]$/.test(chosen)&&Math.abs(n+expected-100)<1e-8)
        return ['conditions','残りの部分の割合になっていないかな？','全体を100％にしたとき、聞かれたのはどの部分かをたしかめよう。'];
      if((text.match(/\d+(?:\.\d+)?/g)||[]).includes(value[1]))
        return ['conditions','問題の中の数だね。全体、部分、割合のどれを表すかな？','答えの単位を見て、人数を求めるか、割合を求めるかを考えよう。'];
      if(skill==='weighted-comparison')
        return ['calculation','二つの組の人数が違う。単純に平均してよいかな？','それぞれの組の合計や人数に戻し、全体に対する値を求めよう。'];
      if(n===expected*100||n*100===expected)
        return ['calculation','小数と百分率の表し方を区別しよう。','1を100％とすると、どちらへ小数点を動かすのかな？'];
    }
    if(/^(?:table-missing-part|table-group-total|mean-value|mean-time|environment-quantities|read-change|budget-allocation|compare-difference|lighting-duration|solution-mass)$/.test(skill)){
      if((text.match(/\d+(?:\.\d+)?/g)||[]).includes(value[1]))
        return ['conditions','選んだのは文の中にある数だね。何を表しているかな？','分かっている数と、これから求める数を分けてみよう。'];
    }
    return null;
  }
""";
}
