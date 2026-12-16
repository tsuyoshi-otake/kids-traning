namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string LanguageCoachScript = """
  languageCoachHint(q,answer,miss){
    if(!q||!['bun','goi','dokkai','moji','kokugo'].includes(q.topic)||!(q.grade>=1&&q.grade<=9))return '';
    if(q.punctuation||q.subtype==='particle-blank'||(miss!==1&&miss!==2))return '';
    const cue=(look,tryIt)=>(miss===1?look:tryIt)+'　';
    const text=String(q.prompt||''),choice=String(answer??'');
    if(q.topic==='moji'||q.topic==='kokugo'){
      if(q.mode!=='choices'||q.grade>(q.topic==='moji'?3:6))return '';
      // Even ordinary advice can spell a one-kana answer. Use the key only
      // to exclude those phrases, never as an example or a spoken reading.
      const target=String(q.answer??'');
      const letterCue=(look,tryIt)=>{
        const options=miss===1?[look,'じの かたちを よく みよう。','どんな おと？']:
          [tryIt,'ひとつずつ こえに だそう。','ゆびで おって くらべてね。'];
        const hint=options.find(s=>!target||!s.replace(/\s/g,'').includes(target));
        return hint?hint+'　':'';
      };
      if(q.topic==='moji'){
        switch(q.subtype){
          case 'hiragana':
          case 'katakana':
            return letterCue('もんだいの じを こえに だそう。','えらぶ じも ひとつずつ よんで、おなじ おとを さがそう。');
          case 'alphabet':
            return letterCue('この じは、どの あたりに でてくるかな？','うたう ように じゅんに いって、その じで とまろう。');
          case 'romaji':
            if(text.includes('「n」'))
              return letterCue('くちを とじて、はなに ひびく おとを だそう。','ほかの じを たさずに、その おとだけを いってみよう。');
            if(/「[aiueo]」/.test(text))
              return letterCue('ひとつの じで よむ おとだよ。','ぼいんを じゅんに いって、おなじ おとを さがそう。');
            return letterCue('いちばん うしろの じに ちゅうもくしよう。','さいごの おとで だんを きめて、はじめの おとも あわせよう。');
          case 'kotoba':
            if(q.choices?.some(s=>/[ゃゅょ]/.test(s)))
              return letterCue('ちいさい じと おおきい じで おとが かわるよ。','まえの じと いっしょに よむ ときと、べつべつの ときを くらべよう。');
            if(q.choices?.some(s=>s.includes('っ'))&&q.choices.some(s=>s.includes('つ')))
              return letterCue('おとが いったん とまる ところは あるかな？','てを たたいて よもう。こえを やすむ ところも ひとつ かぞえよう。');
            return letterCue('どこで おとを のばすかな？','ゆっくり よんで、のばす ところの じを くらべよう。');
          default:return '';
        }
      }
      const inSentence=!!(q.pre||q.post);
      switch(q.subtype){
        case 'kanji-picture':
          return letterCue('えに かいて ある ものの なまえを いおう。','かんじを ひとつずつ よんで、えの なまえと くらべよう。');
        case 'kanji-choice':
          if(inSentence)
            return letterCue('まえと うしろを よんで、どんな ばめんか かんがえよう。','それぞれの かんじの いみが、ぶんに あうか ためそう。');
          return letterCue('その ことばを つかって、みじかい ぶんを つくろう。','かんじを ひとつずつ よんで、おとと いみを くらべよう。');
        case 'reading':
          if(/[ぁ-ん]$/.test(q.word))
            return letterCue('かんじの うしろに つく ひらがなを みよう。','おくりがなまで つなげて、ひとつの ことばで よんでみよう。');
          if(inSentence)
            return letterCue('かんじの ところを あけて、ぶんを よんでみよう。','よみかたを ひとつずつ いれて、はじめから よんでみよう。');
          if(q.word?.length>1)
            return letterCue('よめる かんじを ひとつ さがそう。','しっている じの よみを ためして、ことば ぜんたいの おとを きこう。');
          return letterCue('この じを つかう ことばを おもいだそう。','その ことばを ゆっくり いって、この じの おとを さがそう。');
        default:return '';
      }
    }
    const skill=this.practiceSkill(q);
    if(q.grade<=3){
      switch(skill){
        case 'reason':
          return cue('どうしてかな？ その すこし まえを よもう。','「〜だから、〜した」と つなげて よんでみよう。');
        case 'type-feeling-reason':
        case 'feeling':
          return cue('その ひとに なにが あったかな？','じぶんが その ひとなら、どんな かおに なるかな？');
        case 'reference':
          return cue('ひとつ まえの ぶんに もどろう。','「それ」や「これ」の ところに、まえに でた ことばを いれて よもう。');
        case 'sequence':
          return cue('いつの おはなしを きかれたかな？','おきた ことを ゆびで かぞえながら、じゅんに いってみよう。');
        case 'read-details':
          if(/どこ|ばしょ/.test(text.split('もんだい：').pop()))
            return cue('どこで した ことかな？','その ひとが した ことと、ばしょを つなげて よもう。');
          return cue('きかれた ことばを おはなしの なかで さがそう。','みつけた ところを、ぶんの はじめから「。」まで よもう。');
        case 'はんたい':
          return cue('ふたつの ようすを おもいうかべよう。','おなじ ところを くらべて、ぎゃくに なる ことばを さがそう。');
        case 'なかま':
          return text.includes('なかまはずれ')
            ?cue('にている ものを ふたつ さがそう。','その ふたつと おなじ なかまを もう ひとつ さがそう。')
            :cue('みっつに おなじ ところが あるよ。','ひとつずつ「これは 〜の なかま」と いってみよう。');
        case 'type-counter':
          return cue('なにを いくつ かぞえるのかな？','ひとつめから こえに だして、かずの あとの おとも きこう。');
        case 'type-greeting':
          return cue('いつ、どこで いうのかな？','その ときの まねを して、ぴったりの あいさつを いってみよう。');
        case 'じてん':
          return cue('まず、ことばの はじめの じを くらべよう。','おなじ じなら、つぎの じを あいうえおの じゅんで くらべよう。');
        case 'いみ':
          return cue('どんな ときに つかう ことばかな？','みじかい ぶんを つくって、ほかの いいかたに かえてみよう。');
        case 'カタカナ':
          return cue('よその くにの ことばや、おとを さがそう。','ひとつずつ、ものの なまえや なきごえを こえに だしてみよう。');
        case '書きかた':
          return cue('おとを ひとつずつ きいてみよう。','ちいさい じや、てんてん、のばす おとも くらべよう。');
      }
      if(q.topic!=='bun')return '';
      if(/しゅご|主語/.test(text))
        return cue('うごきを あらわす ことばは どれかな？','その うごきを するのは だれかな？ なにかな？');
      if(/じゅつご|述語/.test(text))
        return cue('だれが、なにが でてきたかな？','ばしょや ようすを とって、「だれが どうする」で よもう。');
      if(/くわしく|かざる/.test(text))
        return cue('どんな ものかな？ どんな うごきかな？','くわしく する ことばと、つながる ことばを ふたつ ならべて よもう。');
      return '';
    }

    switch(skill){
      // Quotations, facts and evidence
      case 'quote-exactly':
        if(/出典|メモ|引用するとき/.test(text))
          return cue('読む人が元の文に戻れるかな？','どこからどこまで借りた言葉か、何を見て書いたかを確かめよう。');
        if(text.includes('とだけ引用'))
          return cue('短くする前と後を比べよう。','消えた言葉を戻すと、いつの話かがどう変わるかな？');
        return cue('取り出す言葉の始まりのかっこを見つけよう。','同じ形の閉じかっこまで、言葉を足したりぬいたりせずに読もう。');
      case 'quote-speaker':
        return cue('かっこの中の言葉はだれのものかな？','かっこの外を読んで、話した人と書いた人を分けよう。');
      case 'identify-source':
        return cue('その情報をどこで知ったのかな？','元の資料をもう一度さがすとしたら、どの言葉が役に立つかな？');
      case 'choose-source':
        return cue('何を知りたいか、一言で言ってみよう。','その資料だけで、聞かれたことに答えられるか試そう。');
      case 'identify-opinion':
      case 'identify-fact':
      case 'fact-versus-opinion':
        return cue(/と思う|感じ|ほしい|だろう/.test(choice)
          ?'今の答えの文末は、どんな気持ちや考えを表しているかな？'
          :'見たり数えたりして、みんなで確かめられるかな？',
          '文を一つずつ読み、記録にあることと、人によって変わる考えを分けよう。');
      case 'identify-report-purpose':
        return cue('調べ始める前の問いは何かな？','「何を知りたくて調べたか」に答える言葉をさがそう。');
      case 'identify-research-method':
        return cue('調べた人は何をしたかな？','だれに聞いたか、何を見たかを、分かったことと分けよう。');
      case 'identify-survey-result':
        return cue('実際に記録した数と、その数が表すものを見よう。','いつ、何を調べた数かをそろえ、記録どおりの説明をさがそう。');
      case 'limits-of-evidence':
        return cue('資料に書かれているのはどこまでかな？','その考えを確かめるのに、ほかの情報も必要か考えよう。');
      case 'support-claim':
        return cue('何を伝えたいか、先に短く言ってみよう。','「なぜそう言えるの？」と聞かれたら、どの事実を使えるかな？');
      case 'confirm-sample':
        return cue(/全員|すべて|いつも/.test(choice)
          ?'今の答えほど広い範囲を、実際に調べたかな？'
          :'意見を知りたい人と、実際に調べた人を比べよう。',
          '調べていない人や時間があるかな？ そこでも同じことが言えるか考えよう。');
      case 'compare-conditions':
        return cue('二つの間で何を比べたいのかな？','比べたい点のほかに、時期や場所、単位まで変わっていないか見よう。');
      case 'alternative-cause':
        return cue('変化が起きたとき、ほかに変わったことはあるかな？','別の理由でも同じ結果になるか考え、原因を一つに決められるか判断しよう。');
      case 'compare-quantities':
        return cue('それぞれの数が何を表すか、単位を見よう。','全体の数と、一人当たりの数や割合を分けて説明しよう。');

      // Speaking, discussion and revision
      case 'compare-opinions':
      case 'compare-perspectives':
        return cue('それぞれが一番伝えたいことは何かな？','二人の言葉を短くして並べ、同じ点とちがう点を見つけよう。');
      case 'find-common-point':
        return cue('片方だけに出てくる話を分けよう。','二つに同じ見出しをつけるなら、どの言葉が合うかな？');
      case 'ask-for-reasons':
      case 'clarify-details':
        return cue('まだはっきりしないのはどこかな？','その質問に答えたら、知りたいことが分かるか試そう。');
      case 'balance-conditions':
      case 'revise-proposal':
        return cue('大切にしたいことを二つに分けよう。','案を一つ選び、二つの条件に一つずつ合うか調べよう。');
      case 'check-feasibility':
        return cue('実行するときに何が足りなくなりそうかな？','必要な分と用意できる分を比べるには、何を調べればよいかな？');
      case 'focus-discussion':
        return cue('今、何を決める話合いかな？','決まったことを取りのぞき、次に答えが必要な問いを作ろう。');
      case 'presentation-pacing':
        return cue('聞く人はそのとき何をしているかな？','聞く人が話についていけるように、どこで一息つくか考えよう。');
      case 'communicate-change':
        return cue('前の数と今の数、どちらを先に言うと分かりやすいかな？','時を表す言葉と数を組にして、変化を伝えてみよう。');
      case 'give-example':
        return cue('聞いた人は、実際にしたことを思いうかべられるかな？','「たとえば」に続けて、場面が分かる言葉を選ぼう。');
      case 'precise-wording':
        return cue('初めて聞く人にも分かるかな？','読む人の立場で、二通りに受け取れそうな言葉を言いかえよう。');
      case 'organize-writing':
        return cue('この文章で伝えたいことは何かな？','一文ずつ役目を考え、話題と順番が合うか確かめよう。');
      case 'remove-repetition':
        return cue('同じことを二度言っている部分を見つけよう。','片方をぬいても、意味が変わらずに読めるかな？');
      case 'clarify-reference':
        return cue('だれが何をしたのか、一つずつ分けよう。','説明する言葉を、説明したい人や動作の近くに置いてみよう。');
      case 'subject-predicate-agreement':
        return cue('文の始めと終わりをつなげて読もう。','「何は、何だ」や「だれが、どうする」の形に合うかな？');
      case 'sentence-order':
        return cue('いつ、どこで、何をしたかに分けよう。','時と場所を動作の前に置き、元の出来事だけを一文で伝えよう。');

      // Voice, viewpoint and politeness
      case 'plain-style':
      case 'polite-style':
      case 'polite-verb':
      case 'polite-ending':
        return cue('言い方をそろえるところは、文の終わりだよ。','元の文の時や問いかけを変えず、前後の文と調子を合わせよう。');
      case 'polite-negative':
        return cue('「いつ」と「しない」の両方に注目しよう。','ていねいに直した後も、元の文と同じ時の話になっているかな？');
      case 'honorific-verbs':
      case 'honorific-pattern':
        return cue('敬いたい人がする動作はどれかな？','その人を主語にして、動作をする人を高める言い方で読もう。');
      case 'humble-verbs':
      case 'humble-pattern':
        return cue('自分から相手に何をする場面かな？','「私が」を文の先に置いて、自分の動作をひかえめに表そう。');
      case 'identify-keigo-actor':
        return cue('呼びかけた人と、動作をする人を分けよう。','「だれが」を入れて読み、だれの動作をていねいに言ったのか考えよう。');
      case 'give-receive-perspective':
        return cue('だれからだれへ、物や親切が動いたかな？','同じ出来事を、わたす人と受け取る人の立場から一度ずつ言おう。');
      case 'polite-request':
        return cue('相手に何をしてもらいたいのかな？','相手の返事を思いうかべて、ていねいにお願いできる言葉をさがそう。');
      case 'match-keigo-actors':
        return cue('動作ごとに、だれがしたかを書き出そう。','一つ目と二つ目で、敬う人が動作をするのはどちらかな？');
      case 'avoid-double-honorific':
        return cue('一つの動作に、敬う表現がいくつあるかな？','一つ外して読み、相手への敬意と元の意味が残るか確かめよう。');

      // Reading and grammar
      case 'pronoun-reference':
        return cue('指す言葉の前に出てきたものを見よう。','指す言葉の代わりに入れて、文が自然につながるか読もう。');
      case 'choose-connective':
      case 'connect-cause-effect':
        return cue('つなぎ言葉の前と後を、別々に読もう。','後の文は例かな、理由かな？ 二つの文の関係を言ってみよう。');
      case 'summarize-main-point':
      case 'summarize-outcome':
        return cue('文全体に合う題名を考えてみよう。','一つの例だけにしぼらず、何がどうなったかを短く言おう。');
      case 'event-cause':
      case 'event-motivation':
        return cue('行動が変わる直前に注目しよう。','その出来事がなかったら、同じ行動をしたかな？');
      case 'trace-events':
        return cue('いつ、だれが、何をしたかに分けよう。','起きた順に並べて、問われた場面に戻ってみよう。');
      case 'infer-feelings':
      case 'contrast-actions':
        return cue('言葉に出ていない気持ちが、どんなしぐさに表れているかな？','前と後の行動を並べ、両方を説明できる気持ちを考えよう。');
      case 'repeated-expression':
        return cue('同じ言葉を、いつ、だれが使ったかな？','二つの場面を並べ、言葉にこめた気持ちがどうつながるか考えよう。');
      case 'order-by-cause':
      case 'order-by-reference':
        return cue('ほかの文がなくても話を始められる文をさがそう。','指す言葉やつなぎ言葉の直前に、必要な説明があるか読もう。');
      case 'subject-predicate':
        return cue('文の中心になる動作や様子を見つけよう。','「だれが・何が」と「どうする」を組にして、問われた方を選ぼう。');
      case 'modifier-target':
        return cue('くわしく説明しているのは、物かな、動作や様子かな？','間の言葉を外し、説明する言葉と受ける言葉だけで読もう。');
      case 'passive-voice':
        return cue('動作をした人と、動作を受けた人を分けよう。','動作をした人を主語に置き、同じ出来事を言い直そう。');
      case 'auxiliary-meaning':
      case 'spontaneous-voice':
        return cue('「れる・られる」の前後から、だれに何が起きたかを読もう。','できること、自然に起きること、相手を敬う言い方などに置きかえて比べよう。');
      case 'kanji-compound-reading':
        return cue('二字のうち、一字だけでも読めるかな？','知っている熟語の読みを試し、文に戻して音の変化を確かめよう。');
      case 'context-vocabulary':
      case 'compare-vocabulary':
      case 'research-vocabulary':
        return cue('空らんの前後に、意味の手がかりがあるかな？','自分の言葉で文を言い直してから、近い意味の語を当てはめよう。');
      case 'historical-kana':
        return cue('声に出したとき、今の読みと書き方がちがう所をさがそう。','一音ずつ今のかなで書き、言葉全体でもう一度読もう。');
      case 'classical-setting':
      case 'classical-action':
        return cue('古文の中で、時や場所、人を表す語を見つけよう。','その場面を絵にするつもりで、何がどこにあるかを説明しよう。');
      case 'classical-sequence':
        return cue('最初の一文で何が分かるかな？','前と後を一言ずつでまとめ、何から何へ話が進むか確かめよう。');
      case 'verse-pause':
        return cue('声に出して読み、ひと息置く場所を探そう。','そこまでの景色が心に残るように、どの一字で区切っているかな？');
      case 'classical-vocabulary':
      case 'classical-imagery':
        return cue('一語だけでなく、その前後を続けて読もう。','今の言葉で言い直して、場面や変化が自然に伝わるか確かめよう。');
      case 'classical-metaphor':
        return cue('何を何にたとえたのか、二つに分けよう。','たとえるものと、たとえられるものの共通点を一言で表そう。');
      case 'classical-time-contrast':
        return cue('今、見えるものと、昔を思わせる言葉をさがそう。','二つの時代の様子を並べて、何が変わったか考えよう。');
      default:return '';
    }
  }
""";
}
