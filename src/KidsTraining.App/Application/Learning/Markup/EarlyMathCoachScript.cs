namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Fall back to these cues only after the existing calculation, shape and diagram hints.
    // Match an authored subtype, diagram data or a known prompt, never the answer alone.
    private const string EarlyMathCoachScript = """
  earlyMathCoachHint(q,answer,miss){
    if(!q||![1,2,3].includes(q.grade)||!['choices','num'].includes(q.mode)||q.writtenArithmetic||
       (miss!==1&&miss!==2)||q.unitId&&!String(q.unitId).startsWith('math.g'+q.grade+'.'))return '';
    const p=String(q.prompt||''),picked=String(answer??'').trim(),kind=q.subtype;
    if(!p||!picked||q.answer==null||picked===String(q.answer))return '';
    const cue=(first,next)=>(miss===1?first:next)+'　';
    switch(q.topic){
      case 'kazu':
        if(q.isOrder&&(q.od==='ひだり'||q.od==='みぎ')){
          const reversed=Number.parseInt(picked,10)===q.oc-q.op+1;
          return cue(reversed?'どちらの はしから かぞえるのかな？':q.od+'の はしに ゆびを おこう。',
            'はしの ますが いちばんめ。オレンジの ますも かぞえよう。');
        }
        if(kind==='left-right')return cue(q.visual.from<0?'「ひだり」と「みぎ」、どちらを きかれて いるかな？':'まず '+this.leftRightNames()[q.visual.things[q.visual.from]]+'に ゆびを おこう。',
          'えに むかって、ひだりは ←、みぎは → の ほうだよ。');
        if(q.isCount)return cue('まるを ひとつずつ ゆびで さそう。','かぞえた まるを かくしながら、さいごまで すすもう。');
        if(kind==='number-compose')return cue('ふたつの かずを あわせるよ。','はじめの かずから、あとの かずだけ すすもう。');
        if(['number-sequence','number-line','number-line-big'].includes(kind))
          return cue('はじめの ふたつの かずは、いくつ はなれて いる？','□の まえの かずから、おなじ ぶんだけ すすもう。');
        if(kind==='kanji-num'||kind==='kanji-num-4')
          return cue('おおきな くらいから じゅんに よんで みよう。','かいて いない くらいは、ゼロを かいて ばしょを とろう。');
        if(kind==='digit-place')return cue('きかれた くらいに しるしを つけよう。','みぎから 一、十、百、千と たどろう。');
        if(/^いちばん 大きい かずは/.test(p))return cue('まず、すうじの けたを くらべよう。','けたが おなじなら、ひだりから ちがう すうじを さがそう。');
        if(/の 1つ まえは|より 1 小さい 数は/.test(p))return cue('かずの ならびを うしろに もどるよ。','ひとつ ひいて みよう。もとに もどるには いくつ たす？');
        if(p.endsWith('の つぎの 数は？'))return cue('かずの ならびを ひとつ すすもう。','いちの くらいが 9なら、つぎの くらいも かわるよ。');
        if(/^\d+は \d+と いくつ？$/.test(p))return cue('ぜんぶを ふたつに わけよう。','ぜんぶから わかって いる ぶんを とると、いくつ のこる？');
        if(/^(?:10|100|1000)が |^一万を /.test(p))
          return cue('おおきい まとまりと ちいさい まとまりに わけよう。','それぞれの かずを、くらいに あわせて ならべよう。');
        if(p.includes('あと 1000万を'))return cue('1000万を ひとまとまりに しよう。','1億までの まとまりの かずから、いま ある ぶんを ひこう。');
        if(p.includes('あと いくつで 10000'))return cue('いまの かずは どこまで きたかな？','10000から、いまの かずを ひいてみよう。');
        if(p.includes('100を 何こ あつめた'))return cue('100の まとまりを かぞえるよ。','みぎの ゼロを ふたつ かくすと、どの すうじが のこる？');
        if(/^\d+万?を \d+こ あつめた 数は？$/.test(p))
          return cue('ひとまとまりの おおきさを みつけよう。','その まとまりの かずだけ、じゅんに たそう。');
        if(kind==='make-1000'&&p.endsWith(' で？'))return cue('どちらも 100の まとまりで みよう。','まとまりが あわせて いくつに なるか かぞえよう。');
        if(/を 10で わると/.test(p))return cue('10で わると、もとの かずより おおきく なるかな？','100の まとまり 1つが、10の まとまり 1つに なるよ。');
        if(/を 100*ばいすると/.test(p))return cue('10ばい するたび、くらいが ひとつ あがるよ。','なんかい 10ばい するのかな？ そのぶん ひだりへ うつそう。');
        return '';

      case 'clock':
        if(q.isClock){
          if(q.ask==='hour')return cue('ながさの ちがう はりが あるね。','みじかい はりの さきを すうじまで たどろう。');
          if(q.ask==='minute')return cue('ながい はりは どこを さして いる？','いちばん うえから みぎへ、すうじごとに 5ふんずつ かぞえよう。');
          if(q.ask==='both'){
            const hour=picked.match(/^(\d+)じ/);
            return cue(hour&&Number(hour[1])!==q.h?'みじかい はりが、もう すぎた すうじは どれ？':'ながい はりが どこまで すすんだか みよう。',
              q.m%5?'おおきな めもりまで 5ふんずつ。あとは 1ぷんずつ たそう。':'みじかい はりは すぎた すうじ。ながい はりは 5ふんずつ よもう。');
          }
          return '';
        }
        switch(kind){
          case 'weekday':return p.includes('まえ')?
            cue('カレンダーで もとの ようびを みつけよう。','もとの ひから ひとつ もどると、きのうの ようびだよ。'):
            cue('もとの ひは かぞえず、つぎの ひから かぞえよう。','カレンダーで ひとつずつ すすもう。しゅうが かわっても つづくよ。');
          case 'minutes-before':return cue('「まえ」は どちらに もどるのかな？','いまの「ふん」から、もどる ぶんを ひこう。');
          case 'elapsed-hours':return cue('おひるを さかいに わけよう。','おひるまでと、おひるからの じかんを たしてみよう。');
          case 'elapsed-minutes':return cue('はじめと おわりは、おなじ「じ」だね。','おわりの「ふん」から はじめの「ふん」を ひこう。');
          case 'elapsed-cross-hour':return cue('とちゅうの ちょうどの じこくで わけよう。','ちょうどまで あと なんぷん？ そこからの ぶんも たそう。');
          case 'hour-minute-convert':return cue('ながい はりが ひとまわりすると 1じかんだね。',p.includes('何時間何分')?
            '60ぷんずつ わけよう。のこった ぶんは なんぷん？':'じかんを ふんに なおしてから、のこりの ふんを たそう。');
          case 'hour-shift':return cue('「あと」かな、「まえ」かな？','ながい はりが ひとまわり。かわるのは「じ」と「ふん」の どっち？');
          case 'minute-second-convert':return cue('ふんと びょうを わけよう。','1ぷんは 60びょう。ふんを びょうに なおして、のこりも たそう。');
        }
        if(p.endsWith('分後は？'))return cue('「あと」は みらいへ すすむよ。','いまの「ふん」に すすむ ぶんを たして みよう。');
        if(/^\d+分 は 何秒？$/.test(p))return cue('びょうしんが ひとまわりすると 1ぷんだよ。','とけいの ちいさい めもりを 1ぷんぶんずつ かぞえよう。');
        if(p==='1時間 は 何分？')return cue('ながい はりを ひとまわり させよう。','すうじから つぎの すうじまで 5ふんずつ たそう。');
        if(p==='1日 は 何時間？')return cue('いちにちを ごぜんと ごごに わけよう。','みじかい はりは ごぜんに ひとまわり。ごごの ぶんも たそう。');
        if(p==='ごぜん は 何時間？')return cue('よなかから おひるまでの じかんだよ。','みじかい はりが ひとまわりする じかんを かぞえよう。');
        return '';


      case 'measure':
        if(q.isMeasure){
          if(kind==='compare-gap')return cue('くらべる いろを ふたつ みつけよう。','ひだりを そろえて、はみだした ますだけ かぞえよう。');
          if(p.includes('2ばんめ'))return cue('おおい じゅんに ならべよう。','いちばん おおいのと すくないのを よけると、どれが のこる？');
          return cue('いろごとに ますを かぞえよう。',/みじかい|すくない|せまい/.test(p)?
            'ひだりを そろえて、いちばん はやく おわる れつを さがそう。':'どの れつが とおくまで のびるかな？ おなじ ながさも あるよ。');
        }
        switch(kind){
          case 'ruler-span':return cue('ものさしの はじめの めもりは ゼロかな？','おわりの めもりから、はじめの めもりを ひこう。');
          case 'length-to-meter':return cue('もとの ながさを cmに なおそう。','もとの ながさから、つかった ぶんを ひこう。');
          case 'length-compare-mm':return cue('ひもの ながさを どちらも mmに なおそう。','あかい ひもの ながさから、あおい ひもの ながさを ひこう。');
          case 'capacity-fill':return cue('いっぱいの ときの かさを dLに なおそう。','いっぱいの かさから、もう はいった ぶんを ひこう。');
          case 'mass-net':return cue('はかった ものは なにと なにかな？','ぜんぶの おもさから、いれものの おもさを ひこう。');
          case 'mass-room':return cue('まず、いれた ほんの おもさを たそう。','はこに はいる おもさを gに なおし、ほんの ぶんを ひこう。');
          case 'distance-left':return cue('ぜんぶの みちのりを mに なおそう。','ぜんぶから もう あるいた みちのりを ひいて みよう。');
          case 'distance-return':return cue('いきの みちのりを mに なおそう。','いきと おなじ みちを かえるから、かえりの ぶんも たそう。');
          case 'mm-cmmm':return cue('mmの うち、cmに できる まとまりを さがそう。','10mmずつ わけて、のこりを mmで かこう。');
          case 'cm-mcm':return cue('cmを mに かえるよ。','100cmずつ わけると、いくつの まとまりと、のこりは なんcm？');
          case 'dl-cups':
          case 'dl-ldl':return cue('まず、1dLが いくつぶん あるか みよう。','10dLずつ まとめて Lに かえよう。あまりは dLだよ。');
          case 'ml-ldl':return cue('mLを まず dLに かえよう。','100mLずつで 1dL。さらに 10dLずつ まとめると Lに なるよ。');
          case 'cmmm-add':case 'cmmm-sub':case 'length-story':
            return cue('どちらの ながさも mmに なおそう。',/つなぐ|\+/.test(p)?
              'ふたつを たして、10mmずつ cmに もどそう。':'みじかい ほうを ひいて、10mmずつ cmに もどそう。');
          case 'mcm-add':case 'mcm-sub':
            return cue('どちらも cmに そろえて けいさんしよう。','できた ながさの うち、100cmずつ まとまる ぶんを mに もどそう。');
          case 'dl-add':case 'dl-sub':case 'ldl-mixed':
            return cue('Lが あれば dLに なおそう。',p.includes('+')?
              'たした あと、10dLずつ まとまる ぶんを Lに もどそう。':'おなじ たんいに そろえたら、へった ぶんを ひいてみよう。');
        }
        if(p.endsWith('に あう たんいは？'))return cue('はかるのは ながさかな、かさかな？','ものさしや、みずの いれものを おもいうかべよう。');
        if(/^\d+(?:m|cm|km|L|kg)\d+/.test(p))return cue('おおきい たんいの ぶんを さきに かえよう。','おなじ たんいに そろえて、のこりも たそう。');
        if(/^\d+(?:cm|g) \+ \d+(?:cm|g)/.test(p))
          return cue('おなじ たんいどうしを たそう。','もとめる たんいと おなじかな？ さいごに たしかめよう。');
        if(/^\d+(?:mm|cm|m|km|kg|L|dL) は 何(?:mm|cm|m|g|dL|mL)？$/.test(p)){
          const step=p.startsWith('1')?'ひとまとまりに いくつ はいるかな？':'たんいが かわると、かずは ふえるかな、へるかな？';
          if(/km|kg/.test(p))return cue(step,'キロは 100の まとまりが 10こ。いくつぶんに なる？');
          if(p.includes('mL'))return cue(step,'Lから dLで ひとけた、dLから mLで ふたけた うつそう。');
          if(p.includes('L'))return cue(step,'1Lを 1dLずつに わけると、くらいが ひとつ かわるよ。');
          if(p.includes('mm'))return cue(step,'ものさしで 1cmの あいだに、ちいさい めもりが いくつ ある？');
          return cue(step,'1mは 10cmの まとまりが 10こ。なんmぶん あるかな？');
        }
        return '';

      case 'money':
        if(q.isMoney&&Array.isArray(q.moneyPieces))return cue('おなじ おかねを あつめて みよう。','おおきい おかねから、1まいずつ たして いこう。');
        if(kind==='price-sum')return cue('かう ものは ふたつだね。','ひゃくえんどうし、じゅうえんどうしを あわせよう。');
        if(p.includes('おつり'))return cue('はらう おかねと、ねだんは どれかな？','だした おかねから、ねだんの ぶんを ひいて みよう。');
        if(p.includes('に かえて、'))return cue('おさつを おなじ こうかに かえて みよう。','つかった まいすうを ひいて、のこった おかねを かぞえよう。');
        if(p.includes('円に するには'))return cue('ほしい きんがくには、ぜんぶで なんまい いる？','ぜんぶの まいすうから、もって いる ぶんを ひこう。');
        if(p.includes('1まいは')&&p.includes('円玉'))return cue('ちいさい おかねを 1まいずつ ならべよう。','おなじ きんがくに なった ときの まいすうを かぞえよう。');
        if(p.includes('円玉が')&&p.includes('いくら'))return cue('1まいが いくらか みよう。','まいすうの ぶんだけ、おなじ きんがくを たそう。');
        return '';

      case 'groups':
        if(kind==='times-of')return p.includes('何ばい')?
          cue('みじかい テープを ひとつぶんと みよう。','ながい テープと おなじ ながさまで、なんぼん ならぶかな？'):
          cue('ひとつぶんの ながさを みつけよう。','ばいの かずだけ、おなじ テープを つないで みよう。');
        if(!q.isGroups)return '';
        if(p.includes('ひとりぶん'))return cue('どの まとまりも おなじ かずだね。','ひとりぶんの わくだけを みて、なかを かぞえよう。');
        if(p.includes('かこむと'))return cue('いくつずつで ひとまとめかな？','なかの まるではなく、かこんだ わくを かぞえよう。');
        return cue('ひとまとまりに いくつ あるかな？','わくの かずだけ、おなじ かずを たして いこう。');

      case 'chart':
        if(!q.isChart)return p.includes('グラフにする前')?
          cue('みんなの こたえを ひとつずつ みよう。','おなじ あそびに しるしを つけると、なにが わかるかな？'):'';
        if(p.includes('いちばん'))return cue('さがすのは、おおい ほうかな、すくない ほうかな？',
          p.includes('多い')?'いちばん とおくまで のびる れつの なまえを よもう。':'いちばん みじかい れつの なまえを よもう。');
        if(kind==='chart-total')return cue('ひょうを ひとつずつ みよう。','おなじ ところを 2かい かぞえないように、うえから たそう。');
        if(q.isTable&&p.includes('□'))return cue('□の ところの なまえを みよう。','おなじ なまえの グラフを さがして、ますを かぞえよう。');
        if(p.includes('より いくつ'))return cue('ふたつの れつを みくらべよう。',q.chartScale>1?
          'はみだした ますの かずに、1ますぶんの かずを かけよう。':'かさならない ところの ますだけ かぞえよう。');
        if(p.endsWith('は いくつ？'))return cue('きかれた なまえの れつを さがそう。',q.chartScale>1?
          '1ますぶんの かずを、ますの かずだけ あつめよう。':'はしから じゅんに、ひとますずつ かぞえよう。');
        return '';


      case 'story':
        switch(kind){
          case 'story-join':case 'story-combine':
            return cue('あわせる ものを ふたつ みつけよう。','ひとつめの かずから、ふたつめの ぶんだけ すすもう。');
          case 'story-shortage':return cue('ぜんぶ そろったら いくつ いるかな？','いる かずから、もう ある ぶんを ひこう。');
          case 'story-in-line':return p.includes('ばんめ')?
            cue('まえからも うしろからも、じぶんを かぞえたね。','ふたつを たして、かさなった ぶんを ひこう。'):
            cue('まえと うしろの ひとを あわせよう。','じぶんも れつに いるね。だれか ぬけて いないかな？');
          case 'story-two-changes':return cue('はじめに、へった ぶんを ひこう。','のこった かずに、あとから ふえた ぶんを たそう。');
          case 'story-change-money':return cue('ふたつの ねだんを さきに まとめよう。','もとの おかねから、あわせた ねだんを ひこう。');
          case 'story-inverse-compare':return cue('おおい ほうと すくない ほうを たしかめよう。',p.includes('花')?
            'しろい はなの ほうが すくないね。あかい はなから ちがいを ひこう。':'あおい ほんの ほうが たかいね。あかい ほんに ちがいを たそう。');
          case 'story-reverse-changes':return cue('さいごから じゅんに もどして みよう。','のった ひとを ひき、おりた ひとを たしもどそう。');
          case 'story-product-left':return cue('ひとつぶんの かずが、いくつぶん あるかな？','かけざんで ぜんぶの かずを だして、いらない ぶんを ひこう。');
          case 'story-share-after':return cue('ぜんぶを わけるのかな？ とって おく ぶんは あるかな？','とって おく ぶんを ひき、のこりを にんずうで わろう。');
          case 'story-remainder-round-up':return cue('ぜんぶの かずを、ひとつに はいる かずで わろう。','あまりが でたら、その ぶんを いれる ところも いるね。');
          case 'story-group':return cue('あとから のった ひとを さきに まとめよう。','はじめの にんずうに、まとめた ぶんを たそう。');
          case 'story-reverse':return cue('テープの はじめから おわりまでが ぜんぶだよ。','つかった ぶんと のこった ぶんを あわせよう。');
          case 'story-find-change':return cue('あとから ふえた ぶんは テープの どこかな？','ふえた あとの かずから、はじめの かずを ひこう。');
          case 'story-find-used':return cue('つかった ぶんと のこりで、はじめの かずだね。','はじめの かずから のこりを ひくと、つかった ぶんに なるよ。');
          case 'story-find-start':return cue('はじめの かずに なにを たしたのかな？','さいごの かずから、もらった ぶんを ひいて もどそう。');
          case 'story-compare':return cue('くらべる もとに なるのは だれかな？','もとより おおいなら たす、すくないなら ひくよ。');
          case 'story-tens':return cue('ふえたのかな、へったのかな？','10の まとまりを うごかそう。ばらの かずは かわるかな？');
        }
        if(q.isTape)return cue('テープの ぜんぶと、わかって いる ぶぶんを みよう。','ぜんぶから わかって いる ぶんを ひくと、□に なるよ。');
        if(p.includes('あう しきは'))return p.includes('ずつ')?
          cue('ひとつぶんと、いくつぶんを みつけよう。','ひとつぶんの かずを なんかい あわせるのかな？'):
          cue('もとの かずは ふえるかな、へるかな？','はじめの かずと、かわった ぶんの かずが ある しきを さがそう。');
        if(p.includes('どちらが 何枚'))return cue('それぞれ 1まいずつ くみに しよう。','おおい ほうから すくない ほうを ひいて、ちがいを だそう。');
        if(p.includes('もらって、'))return cue('おはなしの じゅんに かんがえよう。','もらった ぶんを たしてから、つかった ぶんを ひこう。');
        if(p.includes('もらうと')||p.includes('あわせて 何人'))return cue('ぜんぶで いくつに なるかな？','はじめの かずから、あとの かずだけ かぞえたそう。');
        if(p.includes('つかうと のこり'))return cue('いくつ あって、いくつ つかうのかな？','はじめの かずから、つかう ぶんだけ もどろう。');
        if(p.includes('同じ数ずつ 分ける'))return cue('ぜんぶの かずと、わける にんずうを みよう。','ひとりぶんに にんずうを かけて、ぜんぶに もどるかな？');
        if(/^□ ×/.test(p))return cue('かける かずと、かけた あとの かずを みよう。','かけた あとの かずを、かける かずで わって みよう。');
        if(/^□ \+/.test(p))return cue('□に いくつ たす しきかな？','あわせた かずから、たした ぶんを ひいて みよう。');
        return '';

      case 'div':
        if(q.op==='div'&&q.d>0&&q.n>0){
          if(q.n%q.d!==0){
            const rest=picked.match(/あまり\s*(\d+)/);
            return cue(rest&&Number(rest[1])>=q.d?'あまりから もうひとくみ つくれないかな？':'ぜんぶを こえない いちばん おおきな まとまりを さがそう。',
              'わる かずに しょうを かけて、ぜんぶから ひくと あまりだよ。');
          }
          if(q.byGroup)return cue('ひとふくろに なんこずつ いれるのかな？','ひとふくろぶんずつ かこんで、ふくろの かずを かぞえよう。');
          if(p.includes('1人ぶん'))return cue('みんなに おなじ かずずつ くばろう。','ひとりに くばった ぶんだけ かぞえてみよう。');
          if(kind==='div-tens')return cue('10の まとまりと ばらに わけて みよう。','10の まとまりを わった こたえと、ばらを わった こたえを あわせよう。');
          return cue('わる かずの だんを つかえるかな？','わる かずに なにを かけると、わられる かずに もどる？');
        }
        if(p.includes('もとめるのは'))return cue('わかって いるのは、にんずうかな、ひとりぶんかな？','ぜんぶに なる かけざんを つくって、わからない ところを さがそう。');
        if(p.includes('何ばい'))return cue('どの かずが ひとつぶんかな？','ひとつぶんの かずが なんこ はいるか、わりざんで しらべよう。');
        if(p.includes('のこりを'))return cue('まず、わける あめが いくつ のこるか だそう。','のこった かずを わける にんずうで わろう。');
        return '';

      case 'frac':
        if(kind==='frac-quantity')return cue('おなじ かずずつの まとまりを みつけよう。','ひとまとまりの なかに、いくつ あるか かぞえよう。');
        if(q.isFracViz){
          if(p.includes('なぜ'))return cue('かみの わけかたを よく みよう。','わけた あとの おおきさと、いろの ついた ぶんに ちゅうもくしよう。');
          if(p.includes('もどします'))return cue('いろの ついた ところを ひとつぶんと みよう。','いろが ついた ところも いれて、ぜんぶの ますを かぞえよう。');
          return cue('ぜんぶで いくつに わけた？ いろは いくつぶん？','わけた かずは せんの した、いろの ついた かずは うえだよ。');
        }
        if(/^\d+\.\d+\s*[+＋−-]/.test(p))return cue('しょうすうてんを たてに そろえよう。',
          /[+＋]/.test(p)?'0.1が あわせて いくつかな？ 10こで 1に なるよ。':'0.1が いくつ のこるかな？ 1を 0.1の 10こぶんと みよう。');
        if(/^1を (?:同じ 大きさの )?10こに/.test(p))return cue('1より ちいさい かずだね。','しょうすうてんの すぐ みぎは、1を おなじ おおきさの 10こに わけた 1こぶんを かぞえる くらいだよ。');
        if(p.startsWith('0.1を'))return cue('しょうすうてんの すぐ みぎを みよう。','0.1ずつ、もんだいの かずだけ かぞえよう。');
        return '';

      case 'shape':
        if(q.figureKind==='circle'&&q.radius)return cue('まんなかから はしまでの ながさが わかって いるね。','はんたいがわにも、おなじ ながさの せんを のばそう。');
        if(q.figureKind==='circle'&&q.diameter)return cue('はしから はしまでの せんを みよう。','まんなかの てんで、おなじ ながさに わけて みよう。');
        if(q.figureKind==='center')return cue('コンパスを まわす とき、うごかないのは どこ？','どの むきに まわしても、はりから えんまでの ながさは おなじだよ。');
        if(q.figureKind==='compass')return cue('はりの さきと、えんぴつの さきを みよう。','まんなかから えんまでの せんに あう ことばを さがそう。');
        if(q.figureKind==='sphere')return cue('ボールを うえと よこから みたら どう みえる？','たいらな かたちかな、ころがる かたちかな？');
        if(q.figureKind==='angle')return cue('せんが のびる もとの てんを みよう。','ふたつの せんの あいだの ひらきに ちゅうもくしよう。');
        return '';


      case 'add':case 'sub':case 'order':{
        if(kind==='paren-story')return cue('さきに まとめたい ふたつの ねだんを さがそう。','その ふたつだけが、かっこの なかで たしざんに なって いるかな？');
        if(kind==='paren-add'||q.topic==='order'&&p.includes('(')){
          if(p.includes('さいしょに'))return cue('かっこは、どこから どこまで あるかな？','さいごの こたえではなく、さきに まとめる しきを えらぼう。');
          return cue('かっこの なかだけを さきに けいさんしよう。',p.includes('−')?
            'かっこを ひとつの かずに して、はじめの かずから ひこう。':'かっこを ひとつの かずに して、のこりの かずと あわせよう。');
        }
        if(q.topic==='order'&&p.includes('□に はいる しるし'))
          return cue('□の ひだりと みぎは それぞれ いくつ？','おおきい ほうに ひらくよ。おなじ ときの しるしも あるね。');
        if(kind==='missing-add')return cue('ふたつを あわせた かずは どれかな？','あわせた かずから、わかって いる ほうを ひこう。');
        if(kind==='missing-sub')return p.startsWith('□')?
          cue('□は ひく まえの かずだよ。','のこった かずに、ひいた ぶんを たしもどそう。'):
          cue('□は とった ぶんだね。','はじめの かずから、のこった ぶんを ひこう。');
        if(/^\d+ [+\-−] \d+ [+\-−] \d+$/.test(p))
          return cue('まず、ひだりの ふたつで けいさんしよう。','いま でた かずに、つぎの しるしと かずを つけよう。');
        const add=q.topic==='add',a=add?q.n1:q.a,b=add?q.n2:q.b;
        if(q.topic==='order'||!Number.isInteger(a)||!Number.isInteger(b)||!/^\d+ [+\-−] \d+$/.test(p))return '';
        if(b===0)return cue('うごかす かずは いくつかな？','なにも うごかさないと、はじめの かずは どうなる？');
        if(a%10===0&&b%10===0)return cue('おしまいに ならんだ ゼロに ちゅうもくしよう。','おなじ おおきさの まとまりに してから、けいさんしよう。');
        if(a<10&&b<10)return cue('はじめの かずに ゆびを おこう。',add?
          'あとの かずの ぶんだけ、ひとつずつ すすもう。':'あとの かずの ぶんだけ、ひとつずつ もどろう。');
        return cue('くらいを そろえて かいて みよう。','いちの くらいから じゅんに けいさんしよう。');
      }
      case 'mul':
        if(kind==='kuku-rule-step')return cue('かける かずは いくつ ふえた？','ふえたのは なんくみぶん？ ひとくみの かずを みよう。');
        if(kind==='kuku-same-product')return cue('えらべる しきを ひとつずつ よもう。','それぞれの だんを となえて、おなじ こたえを さがそう。');
        if(kind==='kuku-swap-blank'||p.includes('こたえが おなじ しき'))
          return cue('かけざんの まえと あとの かずを みよう。','ふたつの かずの じゅんばんを いれかえると どうなる？');
        return '';
      default:return '';
    }
  }
""";
}
