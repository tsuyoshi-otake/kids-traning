namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string EarlyEnglishCoachScript = """
  earlyEnglishCoachHint(q,answer,miss){
    if(q?.topic!=='eigo'||q.grade!==3||(miss!==1&&miss!==2))return '';
    const cue=(look,tryIt)=>{
      // Short Japanese choices can also occur in an unrelated instruction.
      const options=miss===1?[look,'どんな おとかな？','ばめんを おもいうかべよう。']:
        [tryIt,'ひとつずつ こえに だそう。','ゆびで おって くらべてね。'];
      const hint=options.find(s=>!q.answer||!s.replace(/\s/g,'').includes(q.answer));
      return hint?hint+'　':'';
    };
    const listen=q.speakChoices?'おとを きいて、':'こえに だして、';
    switch(q.skill){
      case 'color-word':
        return cue('その いろの クレヨンを おもいうかべよう。',listen+'おなじ いろの ものを ゆびで さそう。');
      case 'number-word':
        return cue('ゆびを つかって かぞえてみよう。','えいごで ひとつずつ かぞえて、おとと ゆびの かずを あわせよう。');
      case 'animal-word':
        return cue('どんな どうぶつかな？ うごく まねを しよう。',listen+'その どうぶつの すがたを ひとつずつ おもいだそう。');
      case 'food-word':
        return cue('たべものかな？ のみものかな？',listen+'どんな いろや かたちか おもいうかべよう。');
      case 'item-word':
        return cue('どんな ときに つかう ものかな？',listen+'つかう まねを しながら なまえを たしかめよう。');
      case 'body-word':
        return cue('からだの どこを あらわす おとかな？',listen+'じぶんの からだの その ばしょを さわってみよう。');
      case 'request-color':
        return cue('ほしい いろを おもいうかべよう。','それぞれの おとを きいて、ほしい いろを おねがい してみよう。');
      case 'request-number':
        return cue('ほしい かずだけ ゆびを だそう。','えいごで かぞえて、さいごに いった かずと おねがいの はじめを くらべよう。');
      case 'count-forward':
        return cue('さいごに どこまで かぞえたかな？','ゆびを もう ひとつ ひらいて、はじめから えいごで かぞえよう。');
      case 'color-and-item':
        return cue('いろと、ものの なまえを わけて きこう。','はじめの いろが あったら、つぎの なまえも えに あうか きこう。');
      case 'number-and-item':
        return cue('いくつ あるかな？ なにを かぞえたかな？','かずが あう ものを のこして、あとの なまえも ききくらべよう。');
      case 'request-food':
        return cue('おさらや コップの なかを おもいうかべよう。','おねがいの ことばの まえに、ほしい ものの なまえが きこえるかな？');
      case 'greet-scene':
        return cue('あう とき、わかれる とき、ねる まえの どれかな？','その ばめんの まねを して、あいさつを ひとつずつ いってみよう。');
      case 'courtesy':
        return cue('あいてに なにを つたえたいかな？','おれいを いう ときと、あやまる ときの かおを つくって いいわけよう。');
      case 'ask-profile':
        return cue('なまえ、ちょうし、ねんれいの どれを しりたいかな？','しつもんを きいて、あいてが どんな へんじを するか かんがえよう。');
      case 'greet-and-ask':
        return cue('あいさつと しつもんの さかいめで ひといき おこう。','はじめに いつの あいさつか、つぎに なにを きいたか たしかめよう。');
      case 'say-like':
        return cue('すきな ものを つたえる いいかたを おもいだそう。',listen+'さいごに どんな ものや いろを いったか くらべよう。');
      case 'say-have':
        return cue('もっている ものや、かっている どうぶつは なにかな？','もっている ときの いいかたと、ものの なまえの りょうほうを たしかめよう。');
      case 'say-can':
        return cue('できる ことを うごきで あらわそう。',listen+'さいごの ことばと うごきが あうか たしかめよう。');
      case 'say-mine':
        return cue('だれの ものかに ちゅうもくしよう。','だれの ものかと、ものの なまえを わけて たしかめよう。');
      case 'reply-detail':
        return cue('なにを たずねられたのかな？','にほんごで へんじを してみて、おなじ はなしに なる こたえを さがそう。');
      case 'reply-age':
        return cue('なんさいの こに なって こたえるのかな？','その としまで ゆびで かぞえて、へんじの なかの かずと あわせよう。');
      case 'reply-preference':
      case 'reply-ability':{
        const isAbility=q.skill==='reply-ability';
        const oppositeForm=isAbility?/\bdo\b/i.test(answer):/\bcan(?:not)?\b/i.test(answer);
        const focus=oppositeForm?'すきか どうかと、できるか どうかは、へんじの しかたが ちがうよ。':
          isAbility?'できるかな？ できないかな？':'すきかな？ すきでは ないのかな？';
        return cue(focus,'うなずくか、くびを ふるか きめよう。しつもんの はじめと へんじの さいごも くらべよう。');
      }
      case 'ask-from-answer':
        return cue('へんじの なかで なにが わかったかな？','しつもんを ひとつずつ きいて、つづけて へんじを いうと はなしが あうかな？');
      default:return '';
    }
  }
""";
}
