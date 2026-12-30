namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // What to look at first, for a learner who has not answered yet. The retry
    // coaches cover most authored questions. Generated questions in the first
    // three grades need their own words, because nothing has been chosen.
    private const string StallHintScript = """
  stallHint(q,step,S=this.state){
    const missed=S.choiceMiss||S.numMiss,level=missed?2:step;
    const written=this.writtenArithmeticPlan(q)?.steps[Number(S.waStep)||0];
    if(written)return written.explain;
    if(q.mode==='hissan-steps')return this.hissanStallHint(q.steps[S.hsStep]);
    if(q.mode==='type')return this.typingStallHint(q,S.typed);
    // These describe a method, so a digit in them is never the answer.
    const method=(q.mode==='num'?this.numberRetryHint(q,'999999',level):'')||
      (q.grade<=3?this.earlyStallHints(q)?.[level-1]:'');
    const coached=[this.choiceRetryHint(q,'',level),this.upperRetryHint(q,level)]
      .find(hint=>hint&&!this.hintGivesAnswer(q,hint));
    const text=String(method||coached||this.workedStallHint(q)||this.figureStallHints(q)?.[level-1]||
      (q.grade<=3?['なにを きいて いるかな？ もんだいを もういちど よもう。','わかって いる ことを 1つずつ たしかめよう。']:
        ['何を聞かれているか、最後の文をもう一度読もう。','分かっていることを書き出して、使うものを選ぼう。'])[level-1]).trim();
    // Do not repeat the words that are already on screen after a miss.
    return String(S.retryHint||S.hsHint||'').includes(text)?'':text;
  }
  // A solved question of the same kind, with other numbers or words.
  workedStallHint(q){
    const card=this.foundationCard(q,'concept');
    if(!card)return '';
    const [,prompt,answer,,why]=card,fold=value=>String(value??'').normalize('NFKC').replace(/\s/g,'');
    // Another question can share this answer. Numbers on the way to its own
    // result belong to that question, but words must not name this answer.
    const own=fold(q.answer),number=value=>fold(value).match(/^[-−]?\d+(?:[.\/]\d+)?/)?.[0];
    if(fold(answer)===own||number(answer)&&number(answer)===number(own))return '';
    // A rule stated in the reason can be the very fact that is asked.
    if(fold(why).includes('は'+own+'。'))return '';
    if(!/^[-−]?\d[\d.,\/]*\D{0,3}$/.test(own)&&fold(prompt+answer+why).includes(own))return '';
    return (q.grade<=6?'にた問題「':'似た問題「')+prompt+'」→「'+answer+'」。'+why;
  }
  hintGivesAnswer(q,hint){
    const fold=value=>String(value??'').normalize('NFKC').toLowerCase().replace(/\s/g,'');
    const answer=fold(q.answer),text=fold(hint),number=answer.match(/^-?\d+(?:\.\d+)?/)?.[0];
    if(answer.length>1&&!/^\d+$/.test(answer)&&text.includes(answer))return true;
    if(!number)return false;
    // Making a ten is a method. A ten in the answer does not turn it into one.
    if(/10(?:の|を|から|より|や)/.test(text)&&number==='10')return false;
    const numbers=value=>fold(value).match(/\d+(?:\.\d+)?/g)||[];
    return numbers(hint).includes(number)&&!numbers(q.prompt).includes(number);
  }
  // Reading a figure or a graph has no worked example in words.
  figureStallHints(q){
    const skill=this.practiceSkill(q);
    switch(skill.replace(/-\d+$/,'')){
      case 'diagram-turn':case 'right-angle-count':
        return ['時計のはりが12から3まで動くときの、向きの変わり方を思いうかべよう。','一直線や1回転は、直角をいくつならべた形か考えよう。'];
      case 'diagram-perpendicular':
        return ['交わるところのかどの形をよく見よう。','三角じょうぎのかどを、交わるところに当てると考えよう。'];
      case 'parallel-sides':case 'diagram-rhombus':case 'diagram-parallel':
        return ['向かい合う辺を、1組ずつ指でたどろう。','辺の長さと、どこまでのばしても交わらない辺に注目しよう。'];
      case 'diagram-box':case 'diagram-edges':case 'diagram-vertices':case 'parallel-faces':case 'vertex-edges':case 'height-edges':case 'prism-face-count':
        return ['箱や柱を思いうかべて、上・下・横に分けて考えよう。','上と下、そのあいだをつなぐところの順に、1つずつたしかめよう。'];
      case 'diagram-prism':
        return ['底面は、向かい合う2つの合同な面だよ。','柱を真上から見た形を思いうかべよう。'];
      case 'diagram-position':
        return ['左下の点から、まず横に進もう。','着いたところから上へ、1ますずつ数えよう。'];
      case 'line-chart-purpose':case 'line-chart-axes':
        return ['時間がたつと変わるものは何か考えよう。','グラフの横とたてに、それぞれ何をとるか考えよう。'];
      case 'diagram-multiple':
        return ['それぞれ、もとの長さの何倍になったか考えよう。','変わったあとの長さを、もとの長さでわろう。'];
      case 'classify-two-ways':
        return ['たての見出しと横の見出しに、別の条件を置くとどうなるかな？','条件を1つだけ使う表との、ちがいを考えよう。'];
      case 'figure-table':
        return ['聞かれている行と列を、指でたどろう。','当てはまるますの数を、1つずつ書き出そう。'];
      case 'figure-line':
        if(q.grade<=6)return ['聞かれている時こくを横じくで見つけて、上の点までたどろう。','2つの点の高さを読んで、ちがいを求めよう。'];
      case 'figure-quadratic':
        return ['グラフの上で、目盛りを読み取りやすい点を見つけよう。','その点のxを横の目盛り、yをたての目盛りから読もう。'];
      case 'figure-bar':
        return ['当てはまる棒を、全部見つけよう。','それぞれの棒の高さを読んで、書き出そう。'];
      case 'figure-pie':case 'figure-band':case 'pie-chart-angle':case 'band-chart-part':
        return ['グラフ全体が100%だよ。当てはまる部分を見つけよう。','その部分が全体のどれだけかを、割合で考えよう。'];
      case 'direct-proportion':
        return ['1つ分、2つ分、3つ分のときの量を、表に書こう。','1つ分のときの量とくらべて、変わり方を見よう。'];
      case 'diagram-congruent':case 'same-angle':
        return ['2つの図形をぴったり重ねるところを思いうかべよう。','重なる辺や角どうしをくらべよう。'];
      case 'diagram-regular':
        return ['中心のまわり1周は360度だよ。','1周を、同じ大きさの角いくつに分けているかな？'];
      case 'diagram-fold':case 'diagram-axes':case 'symmetry-distance':case 'diagram-rotation':case 'rotation-center':
        return ['図形を折ったり回したりして、重なるところを思いうかべよう。','重なる2つの点と、折り目や中心との位置をくらべよう。'];
      case 'diagram-estimate':
        return ['池を長方形とみて、どの長さを使うか決めよう。','長方形の面積の求め方を思い出そう。'];
      case 'median-value':case 'mode-value':case 'outlier-resistant-center':
        return ['それぞれの代表値が、データのどこを見ているか思い出そう。','5つくらいの数で小さな例を作って、ためしてみよう。'];
      case 'isosceles-base-angles':case 'congruence-included-angle':case 'proof-reason':
        return ['図をかいて、分かっていることに印をつけよう。','習った定理や条件の言葉を、1つずつ当てはめよう。'];
      case 'box-quartiles':case 'data-range':case 'figure-box':
        return ['ひげの両端と箱の両端が、それぞれ何を表すか思い出そう。','左から順に、最小値、箱の左端、中の線、箱の右端、最大値だよ。'];
    }
    return null;
  }
  hissanStallHint(step){
    if(step?.place!=='ones')return 'つぎは 十のくらい。となりとの やりとりを わすれずにね。';
    if(step.borrow)return '一のくらいだけで ひけるかな？ ひけない ときは、となりから かりよう。';
    if(step.borrow===false)return '一のくらいを 見よう。上の すうじから 下の すうじを ひこう。';
    return '一のくらいを たして、こたえを そのまま 入れよう。2けたに なったら、2けたとも 入れるよ。';
  }
  typingStallHint(q,input){
    const typed=String(input||''),answer=(q.acceptedAnswers||[q.answer]).find(value=>value.startsWith(typed))||q.answer;
    const key=String(answer).charAt(typed.length);
    const row='qwertyuiop'.includes(key)?'うえの':'asdfghjkl'.includes(key)?'まんなかの':'したの';
    return 'つぎは「'+key.toUpperCase()+'」。'+row+' だんを、'+
      ('qwertasdfgzxcvb'.includes(key)?'ひだり':'みぎ')+'がわから さがそう。';
  }
  earlyStallHints(q){
    const text=String(q.prompt||''),skill=this.practiceSkill(q);
    switch(q.topic){
      case 'kazu':
        if(q.isOrder)return ['はしから ゆびで 1つずつ かぞえよう。どちらの はしからかな？','はじめの 1つを きめてから、じゅんに かぞえよう。'];
        if(q.subtype==='left-right')return ['もんだいの「ひだり」「みぎ」を ゆびで さそう。','えに むかって、ひだりは ←、みぎは → の ほうだよ。'];
        if(q.isCount)return ['ゆびで さわりながら、1つずつ かぞえよう。','かぞえた ものに しるしを つけると、まちがえにくいよ。'];
        if(/number-line/.test(skill))return ['小さい めもり 1つは いくつかな？','すうじの ある めもりから、じゅんに かぞえよう。'];
        if(/sequence/.test(skill))return ['となりの かずと くらべよう。いくつずつ かわるかな？','おなじ かわりかたで、つぎへ すすもう。'];
        if(/compare/.test(skill))return ['いちばん 左の くらいから くらべよう。','おなじ すうじなら、1つ 右の くらいを 見よう。'];
        if(/kanji-num/.test(skill))return ['千、百、十で くぎって よもう。','くらいごとに、すうじを 1つずつ かこう。'];
        if(/times-ten/.test(skill))return ['くらいが 1つ うごくと どうなるかな？','おなじ すうじが、左の くらいへ うつるよ。'];
        if(/divide-ten/.test(skill))return ['くらいが 1つ うごくと どうなるかな？','おなじ すうじが、右の くらいへ うつるよ。'];
        return ['まとまりが いくつと、ばらが いくつかな？','大きい まとまりから、じゅんに あわせよう。'];
      case 'add':
      case 'sub':
        if(/□/.test(text))return ['□の ほかの 2つの かずを 見よう。どちらが 大きいかな？','「ぜんぶ」と わかって いる かずの ちがいを かんがえよう。'];
        if(/[（(]/.test(text))return ['（ ）の 中を さきに けいさんしよう。','その こたえと、のこりの かずを つかおう。'];
        if(/\d+\s*[+＋−-]\s*\d+\s*[+＋−-]/.test(text))return ['ひだりから じゅんに けいさんしよう。','まず はじめの 2つだけ。それから 3つめだよ。'];
        if(/tens|hundreds|thousands/.test(skill))return ['おなじ まとまりが いくつぶんか かんがえよう。','まとまりの かずを けいさんしてから、もとの くらいに もどそう。'];
        // Numbers up to ten have no groups to keep.
        if((text.match(/\d+/g)||[]).every(n=>Number(n)<=10))return q.topic==='add'?
          ['はじめの かずから、たす ぶんだけ つづけて かぞえよう。','ゆびを つかって、たす かずだけ 1つずつ すすもう。']:
          ['はじめの かずから、ひく ぶんだけ もどろう。','ゆびを つかって、ひく かずだけ 1つずつ もどろう。'];
        return q.topic==='add'?['はじめの かずから、たす ぶんだけ つづけて かぞえよう。','まとまりは そのままで、ばらどうしを たそう。']:
          ['はじめの かずから、ひく ぶんだけ もどろう。','まとまりは そのままで、ばらから ひこう。'];
      case 'hissan':
        return ['どの かずを もとに もどす しきかな？','ひきざんの こたえに ひいた かずを たすと、はじめの かずに もどるよ。'];
      case 'clock':
        if(skill==='type-weekday')return ['ようびを、にち・げつ・か・すい…と じゅんに いって みよう。','いまの ようびから、ゆびで 1日ずつ すすもう。'];
        if(q.isClock&&!q.interval)return ['みじかい はりで「なんじ」を 見よう。','つぎに ながい はり。すうじ 1つぶんで 5ふん すすむよ。'];
        if(/units|convert/.test(skill))return ['とけいの はりが ひとまわりする あいだを 思い出そう。','大きい たんい 1つぶんは、小さい たんい いくつぶんかな？'];
        return ['ながい はりを、いまの ところから うごかして みよう。','ちょうどの じこくで 1かい くぎって かんがえよう。'];
      case 'money':
        if(skill==='change')return ['はらった おかねと ねだんの ちがいを かんがえよう。','ねだんから はらった おかねまで、じゅんに ふやそう。'];
        if(skill==='exchange')return ['小さい おかねを ならべると、いくらに なるかな？','おなじ きんがくに なるまで、1まいずつ ふやそう。'];
        if(/price/.test(skill))return ['1つずつの ねだんを 見つけよう。','ひとつめの ねだんに、つぎの ねだんを たそう。'];
        return ['大きい おかねから じゅんに かぞえよう。','おなじ おかねを まとめてから たそう。'];
      case 'measure':
        if(/ruler|compare|gap|fill/.test(skill)||q.isMeasure)return ['はしを そろえて、どこまで あるか 見よう。','めもりや ますを 1つずつ かぞえて くらべよう。'];
        if(/たんい/.test(text))return ['ほんものの 大きさを 思いうかべよう。','小さい ものと 大きい もの、どちらを はかる たんいかな？'];
        if(/distance|story|net|room/.test(skill))return ['わかって いる かずを 2つ 見つけよう。','たんいを そろえてから、ふえるか へるかを かんがえよう。'];
        return ['まず、おなじ たんいに そろえよう。','大きい たんい 1つぶんは、小さい たんい いくつぶんかな？'];
      case 'story':
        if(skill==='type-story-in-line')return ['まえの 人、じぶん、うしろの 人に わけよう。','まるを かいて、じぶんに しるしを つけよう。'];
        if(skill==='tape')return ['ぜんぶの ながさは どこから どこまでかな？','わかって いる ところを ひくと、のこりが 見えるよ。'];
        return ['なにを きいて いるかな？ さいごの 文を もういちど よもう。','わかって いる かずを 見つけて、ふえるか へるかを かんがえよう。'];
      case 'groups':
        if(/まとまりは いくつ|わけ|分け/.test(text))return ['おなじ かずずつ かこんで みよう。','かこんだ まとまりが いくつ できたか かぞえよう。'];
        return ['1つの まとまりに いくつ あるか 見よう。','まとまりの かずだけ、おなじ かずを たそう。'];
      case 'chart':
        if(skill==='chart-plan')return ['しらべた ものが ばらばらだと、くらべられるかな？','グラフに かく かずは、どうすれば わかるかな？'];
        if(q.isTable)return ['見る ぎょうと れつを ゆびで たどろう。','ゆびが かさなる ところを 読もう。'];
        if(skill==='chart-extreme')return ['ならんだ ますの たかさを くらべよう。','1つずつ かずを かいてから くらべよう。'];
        return ['きかれて いる なまえの ところを ゆびで さそう。','その ところの ますを、下から 1つずつ かぞえよう。'];
      case 'order':
        if(/しるし|□/.test(text))return ['左と 右を、それぞれ けいさんしよう。','出た かずを くらべてから、しるしを えらぼう。'];
        return ['（ ）の 中を さきに けいさんしよう。','その こたえと、のこりの かずを つかおう。'];
      case 'div':
        if(skill==='type-div-tens')return ['10の まとまりが いくつ、ばらが いくつかな？','10の まとまりを さきに わけて、つぎに ばらを わけよう。'];
        return ['おなじ かずずつ くばると かんがえよう。','わる数の だんの 九九で、ちかい かずを さがそう。'];
      case 'frac':
        if(/\d\.\d|小数/.test(text))return ['ひとめもりは、1を 同じ 大きさに いくつに 分けた 1つぶんかな？','小数点の 場所を そろえて 考えよう。'];
        if(skill==='type-frac-quantity')return ['まず、同じ かずずつに 分けよう。','分けた 1つぶんが いくつか かぞえよう。'];
        return ['ぜんぶを 同じ 大きさに いくつに 分けて いるかな？','そのうち、聞かれて いるのは いくつぶんかな？'];
      case 'soroban':
        return ['はりに ついた たまだけを 見よう。右はしが 一のくらいだよ。','上の たまは 5、下の たまは 1つで 1だよ。'];
      case 'shape':
        if(skill==='shape-angle')return ['かどの ひらきぐあいだけを 見よう。','へんの ながさは かんけい ないよ。ひらきかたを くらべよう。'];
        if(q.grade===3&&/^shape-(?:circle|center|compass|sphere)$/.test(skill))return ['まん中の 点と、まわりまでの ながさを 見よう。','まん中から まわりまでは、どこも 同じ ながさだよ。'];
    }
    return null;
  }
""";
}
