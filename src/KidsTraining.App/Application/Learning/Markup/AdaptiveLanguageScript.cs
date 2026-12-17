namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string AdaptiveLanguageScript = """
  languageAndNumberCheck(q,skill,calculate){
    if(q.topic==='eigo'){
      switch(skill){
        case 'ask-and-tell-time':
        case 'ask-when':
        case 'question-word':
          return ['時をたずねる','答えが At six. なら、何を聞かれた？','時こく','場所','six は6。At six. は6時にという意味だよ。場所を聞くのは Where だね。'];
        case 'state-preference':
        case 'do-you-like':
        case 'can-statement':
        case 'can-or-cannot':
        case 'can-ability':
          return ['好きなこと','I like swimming. から分かるのは？','泳ぐのが好き','泳ぐのが速い','like は好きなことを表すよ。どのくらい速いかまでは分からないね。'];
        case 'past-action':
        case 'find-past-verb':
        case 'past-event-detail':
        case 'simple-past':
        case 'past-sequence':
          return ['過去の出来事','I went home. の中で、過去の動きを表すのは？','went','home','went は go の過去形。home は帰る先を表しているよ。'];
        case 'ask-why':
        case 'supporting-reason':
        case 'because-reason':
        case 'read-reason':
          return ['理由を示す語','I ran because I was late. 走った理由はどちらにある？','because の後','because の前','because の後に理由が続くよ。おくれていたから、走ったんだね。'];
        case 'read-qualification':
        case 'notice-condition':
          return ['条件の境目','under 12 に12歳は入る？','入らない','入る','under はその数より小さい範囲。12歳を含めるなら 12 or under と表す。'];
        case 'perfect-time-span':
        case 'perfect-progressive':
        case 'perfect-aspect':
          return ['期間と始まり','3年間を表すなら □ three years。','for','since','for の後には期間、since の後には始まった時点を置く。'];
        case 'evaluate-sample':
        case 'qualify-claim':
        case 'limits-conclusion':
          return ['主張の範囲','Some students agreed. で確かめられるのは？','賛成者がいた','全員が賛成した','some は少なくとも一部。全員を意味する all に広げる根拠はない。'];
      }
      return null;
    }
    if(['bun','goi','dokkai'].includes(q.topic)){
      switch(skill){
        case 'pronoun-reference':
        case 'clarify-reference':
        case 'order-by-reference':
          return ['指す言葉','「赤い箱を開けた。その中に手紙があった。」手紙があったのは？','赤い箱の中','赤い箱の下','「その」を「赤い箱の」にかえて読もう。前の文からつながるね。'];
        case 'balance-conditions':
        case 'compare-opinions':
          return ['二つの希望','「本を読みたい」「外に出たい」。両方に合うのは？','庭で本を読む','部屋で本を読む','本を読むことと、外に出ることを一つずつ確かめよう。'];
        case 'limits-of-evidence':
        case 'identify-survey-result':
        case 'confirm-sample':
        case 'evidence-boundary':
          return ['記録の範囲','「昼に12人が来た」。朝の人数も分かる？','分からない','12人と分かる','記録は昼の人数だけだね。いつのことか、だれを調べたかに注目しよう。'];
        case 'polite-request':
        case 'humble-pattern':
        case 'honorific-pattern':
        case 'avoid-double-honorific':
          return ['動作をする人','「先生に本をお見せする。」本を見せるのは？','自分','先生','先生に見せるのは自分だね。だれの動作かを先に見つけると敬語を選びやすいよ。'];
        case 'subject-predicate':
        case 'modifier-target':
          return ['文の中心','「小さな犬が大きくほえた。」ほえたのは？','犬','小さな','「何が、どうした」と短くすると「犬がほえた」。くわしい説明を外してみよう。'];
        case 'kanbun-negative-scope':
          return ['否定の範囲','「全員が来たわけではない」から必ず言えるのは？','来なかった人がいる','誰も来なかった','全員という条件を否定している。各人の行動をすべて否定する文とは異なる。'];
        case 'argument-role':
        case 'implicit-assumption':
        case 'inference-validation':
        case 'critical-criteria':
          return ['前提と結論','「雨なら中止」で中止が決まった。雨だと断定できる？','できない','できる','雨は中止の条件の一つ。別の原因で中止になった可能性も残っている。'];
      }
      return null;
    }
    if(!['chart','kazu','shape','frac','order'].includes(q.topic))return null;
    switch(skill){
      case 'table-missing-part':
      case 'table-check-totals':
      case 'table-group-total':
        return ['表の合計','赤が3人、白が4人。どの人もどちらか一方。全部で？','7人','1人','赤と白を合わせるよ。二つの組のちがいを求めるときは引き算だね。'];
      case 'line-chart-scale':
      case 'line-chart-change':
      case 'line-chart-direction':
        return ['目もりの読み方','10度から16度までの間が3ます。1ますは？','2度','3度','温度の差は16−10＝6度。3ますで6度だから、1ますは6÷3＝2度だよ。'];
      case 'rhombus-perimeter':
        return ['同じ長さの辺','ひし形を1周すると、同じ長さの辺をいくつ通る？','4本','2本','ひし形は四つの辺の長さがすべて同じだよ。1辺の長さを4回たそう。'];
      case 'diagram-area':
      case 'diagram-volume':
        return ['広さの数え方','横に4こ、たてに3列のます。全部で？','12こ','7こ','1列が4こ。その列が3つあるので4＋4＋4だね。'];
      case 'diagram-sum':
      case 'diagram-difference':
      case 'diagram-equivalent':
        return ['分数の大きさ','1/5 が三つ集まると？','3/5','3/15','五つに分けた一つ分が1/5。分けた数はそのままにして、集めた数を分子に書こう。'];
      case 'diagram-product':
      case 'diagram-quotient':
        return ['分数と1','2/5 に何をかけると1になる？','5/2','2/5','分子と分母を入れかえた数をかけると、分子も分母も10で1になるよ。'];
      case 'percent-rate':
      case 'percent-whole':
      case 'frequency-percent':
        return calculate?['百分率','0.4 を百分率で表すと？','40％','4％','1が100％だから、0.4に100をかけると40％だよ。']:
          ['割合のもと','全部の本のうち30％は物語。100％を表すのは？','全部の本','物語だけ','割合をくらべるもとが全体。物語はその一部だよ。'];
      case 'independent-choices':
      case 'ordered-choices':
      case 'unordered-pairs':
        return skill==='independent-choices'?['組み合わせ','赤か青を選び、丸か星を選ぶ。赤を選んだあとの形は？','2通り','1通り','赤でも青でも、丸と星の両方が選べるね。1色につき何通りかを見よう。']:
          ['順番を考える','二人の組を作る。組の中で役割がないとき、ABとBAは？','同じ組','別の組','二人が同じなら同じ組。役割があるときは、順番で区別しよう。'];
      case 'signed-product':
      case 'distribute-negative-factor':
      case 'subtract-polynomials':
        return ['負の符号','−2×（−3）は？','6','−6','負の数どうしをかけた結果は正の数だよ。数字と符号を分けて考えよう。'];
      case 'quadratic-square-roots':
      case 'shifted-square-roots':
      case 'quadratic-factor-roots':
        return ['二乗と符号','（−4）を二乗した値は？','16','−16','−4を二つかけるので16。二乗する前には正と負の両方があり得るよ。'];
      case 'conditional-frequency':
      case 'conditional-probability':
        return ['分母の選び方','30人のうち10人が参加。参加者の中での割合を求める分母は？','10人','30人','条件を満たした人だけを新たな全体として、その中で割合を求める。'];
      case 'derivative-composition':
      case 'derivative-root':
        return ['内側の微分','y＝(3x＋2)⁴ の内側 3x＋2 の導関数は？','3','1','一次式の導関数は傾き。合成関数では外側の微分にこの値を掛ける。'];
    }
    return null;
  }
""";
}
