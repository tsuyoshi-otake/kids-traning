namespace KidsTraining.App.Application.Learning.Markup;
internal static partial class LearningMarkupPatcher
{
    // A distractor can suggest a way to re-check work. Never infer a diagnosis or
    // store the incorrect answer in the learner's record just to display a cue.
    private const string RetryGuidanceScript = """
  numberRetryHint(q,input,miss){
    if(!q||q.grade>3||!q.grade||q.writtenArithmetic||!/^\d+$/.test(String(input)))return '';
    const add=q.topic==='add',a=add?q.n1:q.a,b=add?q.n2:q.b,n=Number(input);
    if(!Number.isInteger(a)||!Number.isInteger(b))return '';
    if(q.topic==='mul'&&q.op==='mul'&&Number(q.answer)===a*b){
      if(miss===1&&n===a+b)return 'たしざんに なっていないかな？ 同じ かずの まとまりを つくろう。';
      return miss===1?'1つぶんと、いくつぶんかを わけて みよう。':'1つぶんの かずを、まとまりの かずだけ たしてみよう。';
    }
    if((!add&&q.topic!=='sub')||Number(q.answer)!==(add?a+b:a-b)||!/^\d+\s*[+\-−]\s*\d+$/.test(q.prompt))return '';
    if(miss===1&&n===(add?a-b:a+b))return add?'「＋」は ふえるよ。はじめの かずより おおきくなるかな？':'「−」は へるよ。はじめの かずより ちいさくなるかな？';
    if(miss===1&&Math.abs(n-Number(q.answer))===1)return 'はじめの かずから、1つ うごかしてから かぞえよう。';
    if(a%10+b%10>=10&&add)return miss===1?'あと いくつで 10の まとまりが できるかな？':'たす かずを 2つに わけて、さきに 10を つくろう。';
    if(!add&&a%10<b%10)return miss===1?'ばらだけで ひけるかな？ 10の まとまりを 1つ くずそう。':b<10?'10から ひいて、もとの ばらと あわせよう。':'一のくらいは ばらを 10こ ふやして、十のくらいは 1つ へらそう。';
    return '';
  }
  shapeRetryHints(q){
    if(q.grade===1){
      if(['box','sphere','cylinder'].includes(q.figureKind))return ['うえから みると どんな かたちかな？','よこからも みて、たいらな ところが あるか しらべよう。'];
      if(q.figureKind==='join')return ['ながい へん どうしを さがそう。','ぴったり つけて、そとの かどを かぞえよう。'];
      return ['ゆびで ふちを なぞろう。','まっすぐな ところと かどが あるかな？'];
    }
    if(q.subtype==='shape-right-angles')return ['紙の すみを かどに あててみよう。','両方の へんに ぴったり 合う かどだけ 数えよう。'];
    if(q.subtype==='shape-side-lengths')return ['「長さくらべ」で しるしを つけよう。','むかいと となりの へんで、しるしは 同じかな？'];
    if(q.figureKind==='rightAngle')return ['紙を 2かい おってみよう。','2本の おり目が つくる かどを 見てね。'];
    if(q.subtype==='shape-cut')return ['切った あとの へんを たどろう。','もとの 紙の 直角が のこっているかな？'];
    if(q.subtype==='rect-perimeter')return ['まわりは ひとまわりの 長さだよ。','むかいあう へんも わすれずに たそう。'];
    if(q.figureKind==='rightTriangle')return ['三角じょうぎの 直角を かさねてみよう。','小さい 四角の しるしが つく かどを さがそう。'];
    if(['rectangle','square'].includes(q.figureKind))return ['紙の かどと ぴったり 合うかな？','むかいあう へんと、となりの へんの 長さを くらべよう。'];
    if(['isosceles','equilateral'].includes(q.figureKind))return ['同じ しるしの へんは 同じ 長さだよ。','同じ 長さの へんは 何本かな？'];
    if(['quadrilateral','triangle'].includes(q.figureKind))return ['へんは まっすぐな 線、ちょう点は その つなぎ目だよ。','はじめの ところに もどったら 数えるのを やめよう。'];
    if(['edges','vertices','box','cube'].includes(q.figureKind))return ['手前だけでなく、おくも 見てみよう。','面と へんと ちょう点を わけて 考えよう。'];
    return null;
  }
  choiceRetryHint(q,answer,miss){
    if(!q||!q.grade||q.grade>12||![1,2].includes(miss))return '';
    if(q.reading?.scene)return this.passageHint(q.reading,miss);
    if(q.grade<=6){
      const specific=this.distractorHint(q,answer,miss);
      if(specific)return specific;
    }
    const adaptive=this.adaptiveChoiceHint(q,answer,miss);
    if(adaptive)return adaptive;
    if(q.grade>=10)return this.highSchoolHint(q,answer,miss);
    return this.mathCoachHint(q,answer,miss)||this.elementaryMathCoachHint(q,answer,miss)||
      this.languageCoachHint(q,answer,miss)||this.inquiryCoachHint(q,answer,miss)||
      this.earlyMathCoachHint(q,answer,miss)||this.earlyEnglishCoachHint(q,answer,miss)||
      this.scienceCoachHint(q,answer,miss)||
      this.activityCoachHint(q,answer,miss)||this.socialCoachHint(q,answer,miss);
  }
  distractorHint(q,answer,miss){
    if(q.topic==='bun'&&(q.punctuation||q.subtype==='particle-blank'))return this.punctuationHint(q,miss)+'　';
    if(q.topic==='shape'&&q.grade<=3){
      const hints=this.shapeRetryHints(q);
      return hints?.[miss-1]?hints[miss-1]+'　':'';
    }
    if(miss!==1)return '';
    const value=String(answer),n=parseFloat(value);
    if(q.topic==='mul'||q.mode==='num'){
      const hint=this.numberRetryHint(q,answer,miss);
      if(hint)return hint+'　';
    }
    if(q.topic==='div'&&q.op==='div'&&Number(q.n)===q.d*q.q0){
      if(n===q.d)return 'わる かずと、わけた あとの かずを くらべよう。　';
      return 'えらんだ かずに、わる かずを かけると もどるかな？　';
    }
    if(!Array.isArray(q.diagram?.values))return '';
    const {kind,values:[a,b,c,d]}=q.diagram;
    if(kind==='area'){
      if(n===2*(a+b))return 'まわりの長さかな？ 中のますを数えよう。　';
      if(n===a+b)return 'たてと横をたした数だね。1列分が何列あるかな？　';
    }
    if(kind==='polygonArea'){
      if(a!==c&&n===(a+c)*b)return '同じ図形を2つ合わせたときの面積だね。1つ分は？　';
      if(a===c&&n===a*b/2)return '三角形と同じように半分にする必要があるかな？　';
    }
    if(kind==='diamondArea'&&n===a*b)return '外側の長方形の面積だね。ひし形はそのどれだけかな？　';
    if((kind==='volume'&&n===a*b)||(kind==='cylinderVolume'&&n===a*a*314/100))
      return '底面の広さが出たね。同じ広さが何段あるかな？　';
    if(kind==='base'&&n===a+b)return '底面積と高さをたすとよいかな？ 1cmずつ重ねてみよう。　';
    if(kind==='percent'&&n===b)return '割合と、実際の数を分けて考えよう。全体はいくつ？　';
    if(kind==='speed'&&n===a*b)return '何時間分かをかけると道のりになるよ。今は1時間分を考えよう。　';
    if(kind==='cases'&&n===(a?3:6))return a?'ABとBAでは、1番の人が入れかわるよ。　':'ABとBAは同じ2人。重ねて数えていないかな？　';
    if(kind==='ratio'&&value===b/c+':'+a/c)return '比の左と右が入れかわっていないかな？　';
    if(kind==='sum'&&value===(a+c)+'/'+(b+d))return '分母もたしたかな？ 1ますの大きさをそろえよう。　';
    if(kind==='equivalent')return value.startsWith(a+'/')?'分母だけが変わったね。分子も同じ数をかけよう。　':'分子と分母に同じ数をかけよう。　';
    if(kind==='quotient'&&value===(a*c)+'/'+(b*d))return 'そのままかけていないかな？ わる数の逆数を使おう。　';
    if(kind==='inverse'&&n===b*c/a)return '比例のときと同じ計算かな？ 今回は反比例だよ。　';
    return '';
  }
""";
}
