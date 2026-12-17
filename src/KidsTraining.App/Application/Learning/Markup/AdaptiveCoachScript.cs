namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string AdaptiveCoachScript =
        AdaptiveScienceScript + "\n" + AdaptiveEvidenceScript + "\n" +
        AdaptiveLanguageScript + "\n" + AdaptiveChoiceScript + "\n" + """
  adaptiveFoundation(q,grade,skill,reason){
    const topic=q.topic,conditions=reason==='conditions',calculate=reason==='calculation';
    if(grade<=3)return this.earlySkillCheck(q,skill);
    const check=topic==='rika'?this.scienceSkillCheck(skill,conditions,calculate):
      ['shakai','gijutsu','sougou'].includes(topic)?this.evidenceSkillCheck(skill,calculate):
      this.languageAndNumberCheck(q,skill,calculate);
    if(check&&check[1]!==q.prompt)return check;
    return this.sameSkillPair(q,skill,grade);
  }
  sameSkillPair(q,skill,grade){
    // A nearby, shorter worked example can also be practised as a binary choice.
    // Never sample the generator here: feedback can be rendered more than once.
    if(!q.unitId||!q.skill||q.writtenArithmetic||q.readingTarget)return null;
    const unit=this.curriculumUnit(q.unitId);
    if(!unit||unit.grade!==grade||unit.topicId!==q.topic||unit.generatorKey!=='curriculum-bank')return null;
    const stage=Number(q.difficulty||q.stage);
    let best=null,cost=Infinity;
    for(const item of unit.questions){
      if(item.stage!==stage||item.skill!==skill||item.prompt===q.prompt||item.answer===q.answer||
         item.diagram||item.figure||item.display||item.readingTarget||item.writtenArithmetic||
         !item.explanation||item.prompt.length>96||item.explanation.length>88||
         /図を見て|図の|次の表|次の図|表を見て|左の図|右の図|上の表|グラフを見て/.test(item.prompt))continue;
      const wrong=item.distractors.find(choice=>choice!==q.answer&&choice!==item.answer&&choice.length<=44);
      if(!wrong||item.answer.length>44)continue;
      const size=item.prompt.length+item.explanation.length+wrong.length+item.answer.length;
      if(size>=cost)continue;
      cost=size;
      best=[grade<=6?'べつの れいで かくにん':'別の例で確認',item.prompt,item.answer,wrong,item.explanation];
    }
    return best;
  }
  earlySkillCheck(q,skill){
    // Lower primary has generators instead of a fixed unit question array.
    switch(q.topic){
      case 'kazu':
        if(skill==='compare')return ['くらべる','34 と 43。十の くらいが おおきいのは？','43','34','34は 10が 3こ、43は 10が 4こ。おなじ けたなら ひだりから くらべるよ。'];
        if(skill==='sequence')return ['かずの じゅん','7の すぐ まえは？','6','8','6、7、8。まえは 1つ ちいさい かずだよ。'];
        if(skill==='place-value'||skill==='times-ten')return ['10の まとまり','10が 2こ、ばらが 3こ。あわせて？','23','32','10と 10で 20。ばらの 3を たすよ。'];
        if(skill==='parts')return ['わける','5こを 2こと あと いくつに わける？','3こ','7こ','●● と ●●● に わけたら、あわせて 5こだね。'];
        break;
      case 'clock':
        if(skill==='hour')return ['みじかい はり','ちょうど 4じ。4を さすのは？','みじかい はり','ながい はり','「なんじ」は みじかい はり。ちょうどの とき、ながい はりは 12だよ。'];
        return ['ながい はり','ながい はりが 12から 1まで すすむと？','5ふん','1ふん','ちいさい めもりを かぞえると 5つ。1つが 1ぷんだよ。'];
      case 'money':
        return ['おかねの まとまり','10えんが 3まい。いくら？','30えん','13えん','10、20、30。10えんずつ ふえるよ。'];
      case 'measure':
        if(skill==='capacity')return ['かさ','おなじ コップで 3ばいと 5はい。おおいのは？','5はい','3ばい','1ぱいの かさを そろえると、はいすうで くらべられるよ。'];
        if(skill==='mass')return ['おもさ','1kgは 100gの いくつぶん？','10こ','100こ','1kgは 1000g。100gが 10こで 1000gだよ。'];
        return ['ながさ','2ほんの ひもの ながさを くらべる。どこを そろえる？','はし','まんなかの いろ','はしを そろえて のばすと、もう いっぽうの はしで くらべられるよ。'];
      case 'shape':
        if(/perimeter/.test(skill))return ['まわり','しかくの まわりを 1しゅう。へんは いくつ とおる？','4つ','2つ','うえ、みぎ、した、ひだり。もとの ところまで もどろう。'];
        if(q.grade>=2&&/triangle|quadrilateral|side-lengths|rectangle|square/i.test(skill))
          return ['へんと かど','さんかくの まっすぐな せんを なんと いう？','へん','ちょうてん','せんが へん。へんと へんが つながる ところが ちょうてんだよ。'];
        break;
      case 'frac':
        if(!skill.startsWith('decimal-'))return ['おなじ おおきさ','はんぶんに わけるには？','おなじ おおきさに 2つ','おおきいのと ちいさいのに 2つ','2つに わけても、おおきさが ちがうと はんぶんに ならないよ。'];
        return ['0.1の まとまり','1を 10こに おなじ おおきさに わけた 1こぶんは？','0.1','10','0.1を 10こ あつめると 1に もどるよ。'];
      case 'dokkai':
        if(skill==='reference')return ['さす ことば','「ほんを かった。それを よんだ。」それは？','ほん','かった','「ほんを よんだ」と いれかえて よめるね。'];
        if(skill==='feeling')return ['きもち','「やった！ とべた！」どんな きもちかな？','うれしい','かなしい','「やった！」は できて よろこんだ ときの ことばだね。'];
        break;
      case 'goi':
      case 'bun':
        if(skill==='はんたい')return ['はんたいの ことば','「ながい」の はんたいは？','みじかい','ほそい','ながさを くらべるよ。ほそいは ふとさの ことだね。'];
        if(skill==='かざる')return ['くわしく いう','「あかい はなが さく。」あかいのは？','はな','さく','「どんな はな？」と きくと「あかい」が つながるよ。'];
        break;
      case 'eigo':
        if(skill==='reply-age')return ['としを きく','How old are you? と きかれたら？','I am eight.','I like red.','How old は なんさいかな、と きく ことば。eight は 8だよ。'];
        if(skill==='count-forward')return ['かぞえる','one, two の つぎは？','three','four','ゆびを ひらいて one、two、three。four は 4ほんめだよ。'];
        if(/number/.test(skill))return ['かずを きく','How many? と きかれたら？','Three.','Blue.','いくつかを きかれたよ。いろの Blue とは ちがうね。'];
        if(/color/.test(skill))return ['いろ','a red bag の いろを あらわすのは？','red','bag','red が いろ、bag が ものの なまえだよ。'];
        if(/can|ability/.test(skill))return ['できる こと','I can sing. は うたうのが すき？ できる？','できる','すき','can は できること、like は すきなことを つたえるよ。'];
        if(/like|have|preference/.test(skill))return ['すきな もの','I like cats. は ねこが すき？ かっている？','すき','かっている','like は すき。ねこを かっている ことは I have a cat. と いえるよ。'];
        if(/greet/.test(skill))return ['あいさつ','あさの あいさつに つかうのは？','morning','night','morning は あさ、night は よる。いつかを かんがえよう。'];
        if(/request|food/.test(skill))return ['おねがい','ものを たのむときに そえるのは？','please','goodbye','Milk, please. で「ぎゅうにゅうを ください」だよ。'];
        break;
      case 'rika':
        if(skill.startsWith('weight-'))return ['おもさ','ねんどを 2つに わけて、りょうほう はかると？','もとと おなじ','はんぶん','へらしても ふやしても いないね。2つとも のせて はかるよ。'];
        if(skill==='magnetic-material')return ['じしゃくと もの','てつの くぎと、かみ。じしゃくに つくのは？','てつの くぎ','かみ','いろや かたちより、なにで できているかを みるよ。'];
        if(skill==='magnet-poles')return ['じしゃく','じしゃくの Nと Nは おなじ きょく？','おなじ','ちがう','Nと N、Sと Sは おなじ きょく。Nと Sは ちがう きょくだよ。'];
        if(skill==='force-distance'||skill==='fair-comparison')return ['くらべかた','くるまを おす つよさを かえる。はしりはじめる ばしょは？','そろえる','かえる','つよさだけを かえて、おなじ ところから はしらせよう。'];
        if(/circuit|conductors/.test(skill))return ['でんきの みち','どうせんが きれていると、でんきは ひとまわり できる？','できない','できる','みちが とちゅうで とぎれると、でんきは ながれないよ。'];
        if(/insect|butterfly/.test(skill))return ['こんちゅう','チョウの せいちゅうの あしは どこから でる？','むね','おなか','あたま、むね、おなかの まんなか。むねから 6ぽんの あしが でるよ。'];
        if(/shadow|sunlight/.test(skill))return ['ひかりと かげ','ひかりを てで さえぎった。かげは ての どちらがわ？','ひかりと はんたい','ひかりが くる ほう','ひかりが とどかない、ての うしろが かげになるよ。'];
        if(skill==='sound-vibration')return ['おと','わゴムを はじくと おとが した。ゴムは？','ふるえている','とまっている','はじいた ゴムが ふるえている あいだ、おとが するよ。'];
        break;
      case 'shakai':
        if(skill==='map-direction')return ['ほうい','きたを むいた とき、みぎは？','ひがし','にし','きたを うえに した ちずで みぎが ひがし、ひだりが にし。'];
        if(/^map-|^report-location|^route-/.test(skill))return ['ちずの しるし','「●は みせ」と かいて ある。●●は みせ いくつ？','2つ','1つ','しるしの いみを たしかめてから、かずを かぞえよう。'];
        if(/timeline|historical|changes/.test(skill))return ['むかしと いま','10ねんまえの つぎに 5ねんまえ。どちらが ふるい？','10ねんまえ','5ねんまえ','いまから とおい ほうが ふるいよ。いつの きろくかを みよう。'];
        if(/shop|produce|product/.test(skill))return ['しごとの じゅん','やさいを つくる、みせに はこぶ。さきは？','つくる','はこぶ','はたけで そだてて、とれた やさいを みせへ はこぶよ。'];
        break;
      case 'sougou':
        if(skill==='question-person')return ['ひとを たずねる','パンを つくる ひとを しりたい。どう きく？','だれが つくるの？','いつ つくるの？','だれは ひと、いつは ときを たずねる ことばだよ。'];
        if(skill==='question-count')return ['かずを たずねる','「3にんです」と こたえられるのは？','なんにん？','なんじ？','ひとを かぞえて こたえる ときは「なんにん」と きくよ。'];
        if(skill==='question-reason')return ['わけを たずねる','「あめだから」と こたえられるのは？','なぜ？','どこで？','なぜは わけを きくよ。「だから」が ついた こたえに あうね。'];
        if(/question|interview/.test(skill))return ['しりたい こと','あそぶ ばしょを きくには？','どこで？','いつ？','どこは ばしょ、いつは ときを きくよ。'];
        if(skill==='group-records'||skill==='group-comments')return ['なかまに わける','あかい はな、しろい はな。なにで わけた？','いろ','かず','あかと しろは いろの なまえ。わける めじるしを きめよう。'];
        if(skill==='find-common')return ['おなじ もの','あさは「ねこ、とり」、ひるは「いぬ、とり」。どちらにも いたのは？','とり','いぬ','あさの メモを ひとつずつ よんで、ひるの メモにも あるか さがそう。'];
        if(skill==='quote-sources'||skill==='choose-source')return ['はなしの もと','おみせの ひとに きいた はなし。メモに かきそえるのは？','だれに きいたか','じぶんの なまえだけ','だれから きいたかを のこすと、あとで たしかめられるよ。'];
        if(skill==='survey-consistency'||skill==='counting-rules')return ['かぞえかた','きのうと きょうの くるまの かずを くらべる。かぞえる じかんは？','どちらも あさの 10ぷん','きのうは 1ぷん、きょうは 10ぷん','ながく みれば おおく かぞえそうだね。くらべる ときは じかんを そろえよう。'];
        if(skill==='visual-evidence'||skill==='improve-presentation')return ['つたえかた','「はなの かたちが わからない」と いわれた。なにを みせる？','はなの しゃしん','みずを やった じかん','あいてが しりたい ところが よく みえる しゃしんを えらぼう。'];
        if(/increase|count/.test(skill))return ['ふえた ぶん','3こが 5こに なった。ふえた ぶんは？','2こ','5こ','5こは いまの かず。まえの 3こを ひくよ。'];
        return ['きろくと よそう','「きのう 3にん きた」「あした 5にん くると おもう」。きろくは？','きのうの 3にん','あしたの 5にん','きのうの かずは かぞえられたね。あしたの ことは よそうだよ。'];
    }
    return null;
  }
""";
}
