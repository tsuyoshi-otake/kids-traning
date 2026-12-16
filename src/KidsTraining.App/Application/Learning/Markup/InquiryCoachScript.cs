namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string InquiryCoachScript = """
  inquiryCoachHint(q,answer,miss){
    if(!q?.skill||!['rika','shakai','sougou','eigo'].includes(q.topic))return '';
    const hint=(focus,next)=>(miss>1?next:focus)+'　';

    // Some inquiry skills recur in more than one subject or grade.
    switch(q.skill){
      case 'fair-comparison':
      case 'seasonal-observation':
      case 'electromagnet-comparison':
      case 'germination-conditions':
      case 'plant-growth-conditions':
        return hint('何の ちがいを しらべたいのかな？','くらべる 2つで、ほかに ちがう ところが ないか 見よう。');
      case 'align-measures':
      case 'comparable-statistics':
        return hint('数の うしろの ことばにも 注目しよう。','同じ ものを、同じ はかり方で くらべているかな？');
      case 'observation-evidence':
      case 'observation-prediction':
      case 'verifiable-facts':
        return hint('見た ことと、考えた ことを 分けよう。','見たり 数えたり して、たしかめられる ところを さがそう。');
      case 'sample-limits':
      case 'limit-conclusion':
      case 'timeline-evidence':
        return hint('しらべたのは どこまでかな？','きろくに ない ことまで 言っていないか たしかめよう。');
      case 'sampling-bias':
        return hint('この 聞き方で、だれが 答えられるかな？','しらべたい 人の 中で、答えにくい 人を さがそう。');
      case 'other-causes':
        return hint('ほかにも 変わった ことは ないかな？','別の 理由でも 同じ 結果に なるか 考えよう。');
      case 'repeated-observation':
      case 'shadow-records':
      case 'seasonal-records':
      case 'before-after':
        return hint('いつの 何を 見た きろくかな？','同じ ものの きろくを、時間の じゅんに ならべてみよう。');
      case 'change-in-counts':
      case 'read-change':
        return hint('どの 日や 年の 数を くらべるのかな？','古い ほうから、となりの 数と くらべて たどろう。');
      case 'count-increase':
      case 'compare-difference':
        return hint('もとの 数と あとの 数を さがそう。','小さい 数に いくつ たすと、大きい 数に なるかな？');
      case 'present-evidence':
      case 'support-claim':
      case 'survey-evidence':
      case 'environment-evidence':
        return hint('いちばん つたえたい ことは 何かな？','聞く 人が「ほんとうかな」と 思ったら、何を 見せよう？');
      case 'verify-records':
      case 'check-sources':
      case 'verify-sources':
        return hint('その じょうほうは どこから 来たかな？','だれが いつ 書いたか、もとの きろくまで たどろう。');
      case 'cite-source':
      case 'report-source':
        return hint('あとで 同じ きろくを さがせるかな？','聞く 人が たしかめる ときの 手がかりを 考えよう。');

      // Science
      case 'weight-material':
        return hint('おおきさと おもさを わけて みよう。','ざいりょうの なまえの となりに、おもさの かずを かいて くらべよう。');
      case 'magnetic-material':
        return hint('じしゃくに ついた ものは、なにで できていたかな？','かたちが ちがっても、おなじ ざいりょうの ものを さがそう。');
      case 'butterfly-feeding':
        return hint('ようちゅうと さなぎの きろくを ならべよう。','それぞれが なにを したか、しなかったかを あらわす ことばを みつけよう。');
      case 'sunlight-temperature':
        return hint('どの ばしょで はかった おんどかな？','ばしょと おんどを くみに して、どちらの かずが おおきいか くらべよう。');
      case 'weight-shape':
      case 'weight-parts':
      case 'solution-mass':
      case 'mass-conservation':
        return hint('重さを はかる ものに 注目しよう。','はじめに あった ものは、今も ぜんぶ 入っているかな？');
      case 'sound-vibration':
        return hint('音を 出している ところを 思いうかべよう。','音が 出る ときと 止まる とき、手に 何を かんじるかな？');
      case 'force-distance':
        return hint('車を うごかす 力に 注目しよう。','力の 大きさと、車が 止まる ばしょを くらべよう。');
      case 'magnet-poles':
        return hint('むかい合う ところの 文字を 見よう。','同じ 文字の ときと、ちがう 文字の ときを くらべよう。');
      case 'closed-circuit':
      case 'electric-conductors':
        return hint('電気の とおる 道に 注目しよう。','電池の 一方から まめ電球を とおって、もう 一方まで たどれる？');
      case 'insect-anatomy':
        return hint('こん虫の 体を 横から 思いうかべよう。','体の くぎりと、あしの つけねを 見てみよう。');
      case 'butterfly-growth':
        return hint('どの すがたの 前や あとを きいているのかな？','たまごから チョウに なるまでを じゅんに 思い出そう。');
      case 'shadow-direction':
        return hint('光が どこから 来るか 考えよう。','光の とおり道を たどって、ものが 光を さえぎる 方を さがそう。');
      case 'pendulum-time':
        return hint('何往復の 時間を 聞かれているかな？','合計した 時間に、何回分の 記録が 入っているか 数えよう。');
      case 'lever-balance':
        return hint('おもりの 重さの ほかに、どこが ちがうかな？','支点からの 距離が 長いとき、同じ 重さでも 働きは どうなる？');
      case 'atom-count':
        return hint('どの種類の原子を数えるのかな？','分子1個の中の数を調べ、分子が何個あるか確かめよう。');
      case 'speed-distance-time':
        return hint('距離と時間の単位に注目しよう。','同じ時間でどれだけ進むかを考えよう。');

      // Social studies and inquiry
      case 'map-distribution':
        return hint('なにが おおい ところを さがすのかな？','ばしょの なまえの となりに、そこに ある ものを かいて くらべよう。');
      case 'route-order':
        return hint('どこを でて、どこに つくのかな？','はじめと おわりの ばしょを かいて、あいだに とおる ところを いれよう。');
      case 'field-survey':
        return hint('まちの どこに なにが あるか、どう しらべよう？','じぶんで みつけた ものと、その ばしょを いっしょに たしかめられるかな？');
      case 'sort-produce':
        return hint('はこに わける とき、どこを みていたかな？','おなじ はこに はいる ふたつを えに して、どこが にているか みよう。');
      case 'shop-sales-planning':
        return hint('うれた かずを ようびごとに くらべてみよう。','よく うれる ひが わかったら、つぎの しゅうに どんな じゅんびが できるかな？');
      case 'shop-display':
        return hint('ほしい ものを さがしている ひとに なってみよう。','にた ものが ちかくに あると、ねだんや おおきさを どう くらべられるかな？');
      case 'product-delivery':
        return hint('しなものは どこから どこへ うごいたかな？','つくる ひとと うる ひとの あいだで、だれが なにを したか たどろう。');
      case 'production-process':
        return hint('できあがる まえは、どんな すがただったかな？','つくりはじめから できあがりまで、なにが どう かわるか たどろう。');
      case 'fire-response':
        return hint('でんわを うけた あと、どんな しごとが まっているかな？','こまっている ひとの ところへ はやく いくには、なかまと どう うごこう？');
      case 'report-location':
        return hint('しらせを きいた ひとは、どこに むかえば いいかな？','その ことばを きいて、ちずの うえで ゆびを させるか ためそう。');
      case 'school-route-support':
        return hint('がっこうへ いく みちで、どんな ところが しんぱいかな？','こどもと おとなが おなじ みちを みると、どんな ことに きづけるかな？');
      case 'road-safety-features':
        return hint('そこを あるく ひとに なって かんがえよう。','みちを とおる とき、なにが みえると こまらずに すむかな？');
      case 'map-direction':
      case 'map-directions':
        return hint('どこから 見るのか たしかめよう。','北の むきを きめて、出る ところから ゆびで たどろう。');
      case 'map-symbols':
        return hint('地図の しるしに 注目しよう。','しるし 1つが 何を あらわすか、ことばに してみよう。');
      case 'map-distances':
        return hint('地図の 長さと 実際の 長さを 分けよう。','もとに する 長さが、いくつ分 あるかな？');
      case 'shop-labels':
        return hint('買う 人が 知りたいのは 何かな？','ふだを 1つずつ よんで、何が わかるか 言ってみよう。');
      case 'daily-life-changes':
      case 'land-use-changes':
        return hint('むかしと 今の ようすを 思いうかべよう。','同じ ところと かわった ところに 分けてみよう。');
      case 'historical-sources':
        return hint('どの ころの、何を 知りたいのかな？','その ころの ようすが わかる 手がかりを さがそう。');
      case 'timeline-order':
      case 'read-timeline':
        return hint('年と できごとを 1組に して よもう。','古い 年から ならべると、何が 先で 何が あとかな？');
      case 'question-person':
        return hint('しりたいのは、なにを している ひとの ことかな？','しつもんに ひとの なまえで こたえてみよう。はなしが つながるかな？');
      case 'question-count':
        return hint('ひとつずつ かぞえられる ものは なにかな？','ゆびを おって かぞえた あと、その かずで こたえられる しつもんを さがそう。');
      case 'interview-questions':
        return hint('はなす ひとと きく ひと、どちらが なにを しりたいかな？','わからない ところを あいてに つたえると、どんな はなしが きけそうかな？');
      case 'interview-purpose':
        return hint('その ねがいを いちばん よく しっているのは だれかな？','じぶんの よそうが あっているか、その ひとの ことばで たしかめられるかな？');
      case 'direct-observation':
        return hint('いつの ようすを たしかめたいのかな？','その ときの すがたを じぶんで みられる ほうほうを さがそう。');
      case 'choose-source':
        return hint('いつの、なんの ことが しりたいかな？','ひとつずつ よんで、しりたい としと できごとの りょうほうが あうか みよう。');
      case 'find-common':
        return hint('ふたつの ばしょに ある ものを わけて かこう。','ひとつめの ばしょに ある ものを、ふたつめでも ひとつずつ さがそう。');
      case 'quote-sources':
        return hint('その ことばを いったのは だれかな？','きいた はなしと じぶんの かんがえを、きく ひとが くべつ できるかな？');
      case 'improve-presentation':
        return hint('きいた ひとには、どこまで つたわったかな？','ともだちの こえを おもいだそう。つぎは どこを くふうすると つたわるかな？');
      case 'research-question':
      case 'question-focus':
      case 'question-time':
      case 'question-reason':
        return hint('何が わかると うれしいかな？','その 問いに こたえたら、知りたい ことが わかるかな？');
      case 'group-records':
      case 'group-comments':
        return hint('何を もとに なかまに 分けるのかな？','メモの 中から、同じ とくちょうの ものを あつめよう。');
      case 'survey-consistency':
        return hint('みんなが 同じ やり方で 答えられるかな？','人によって 答え方が かわらないように、何を そえよう？');
      case 'counting-rules':
        return hint('何を 1つと 数えるのかな？','べつの 人が 数えても 同じ 数に なるか 考えよう。');
      case 'visual-evidence':
        return hint('聞く 人に どこを 見てほしいかな？','ことばで つたえにくい ところが ひと目で わかるかな？');

      // English
      case 'subject-verb-object':
        return hint('最初に「だれが」と「どうする」を探そう。','動作を表す語を見つけ、その前後に何を置くか考えよう。');
      case 'question-word':
      case 'how-many':
      case 'ask-when':
      case 'ask-why':
      case 'duration-or-count':
        return hint('何を 聞いているかに 注目しよう。','質問の はじめの ことばと、答えの 中身が 合うかな？');
      case 'third-person-present':
      case 'present-be':
      case 'past-be':
        return hint('主語はだれで、何人かな？','主語を代名詞に置きかえて、動詞の形を確かめよう。');
      case 'does-base-verb':
        if(/\bdo not\b/i.test(answer))return hint('動作をするのはだれかな？','主語を he に置きかえて、否定の文を作ってみよう。');
        return hint('主語に合わせて形が変わる語に注目しよう。','同じ文の中で、二つの語に同じ変化をつけていないかな？');
      case 'past-auxiliary':
        return hint('過去を 表す 役目を する 語は どれかな？','質問や 否定の 文で、過去を 二度 表していないかな？');
      case 'past-question':
        return hint('何を 聞き返したいのかな？','質問の はじめの 語と、いつの 話かを たしかめよう。');
      case 'simple-past':
      case 'past-action':
      case 'find-past-verb':
      case 'past-and-present':
      case 'continue-past-story':
        return hint('いつの ことか わかる ことばを さがそう。','同じ ことを 今する ときと、もう した ときで 言い分けよう。');
      case 'present-progressive':
      case 'past-progressive':
        return hint('いつもの習慣かな？ そのときの動作かな？','その場面を絵にして、途中だった動作を探そう。');
      case 'can-ability':
      case 'can-question':
      case 'can-or-cannot':
        return hint('だれが 何を できるかに 注目しよう。','「できる」と「できない」を 聞き分けてみよう。');
      case 'can-statement':
        return hint('何が できると 伝えたいかな？','「できる」を 表す 語と、動作を 表す 語を 組に しよう。');
      case 'pronoun-reference':
      case 'reference-word':
        return hint('前の 文に 出てきた ことばを さがそう。','その ことばに おきかえても、話が つながるかな？');
      case 'because-reason':
      case 'supporting-reason':
      case 'opinion-support':
        return hint('伝えたい ことと その わけを 分けよう。','「どうして？」と 聞いてみて、答えに なる 文を さがそう。');
      case 'comparative-than':
        return hint('比べている二つを見つけよう。','比べる語の前と後を分け、どちらが上かを確かめよう。');
      case 'perfect-time-span':
        return hint('時間を表す部分に注目しよう。','始まった時点と、続いた長さのどちらを示しているかな？');
      case 'passive-form':
      case 'passive-agent':
        return hint('動作をした側と、された側を分けよう。','だれが何をしたかを先に考えて、文の主語と比べよう。');
      case 'relative-clause':
      case 'participle-modifier':
        return hint('どの人や物をくわしく説明しているかな？','説明される語と、後ろの説明を組にして読もう。');
      case 'proposal-from-sources':
      case 'propose-action':
        return hint('何をしたいか、どんな条件があるかを分けよう。','一つずつ案を読み、条件と合わないところがないか探そう。');
      default:return '';
    }
  }
""";
}
