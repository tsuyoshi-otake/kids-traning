namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Use the grade of the material, including when revisiting a previous year.
    // A full elementary vocabulary pass can supply incorrect readings for a
    // classical text. At high school annotate selected technical terms only.
    private const string HighSchoolLearningScript = """
  gradeText(grade,value){
    if(!(grade>=10))return this.withFurigana(value);
    if(value==null||value==='')return '';
    if(typeof value!=='string')return value;
    if(!this._advancedReadings){
      const terms={
        剰余:'じょうよ',恒等式:'こうとうしき',漸化式:'ぜんかしき',漸近線:'ぜんきんせん',弧度法:'こどほう',軌跡:'きせき',
        鈍角:'どんかく',弦:'げん',余弦:'よげん',正弦:'せいげん',正接:'せいせつ',双曲線:'そうきょくせん',
        楕円:'だえん',極限:'きょくげん',収束:'しゅうそく',発散:'はっさん',導関数:'どうかんすう',偏角:'へんかく',
        帰無仮説:'きむかせつ',棄却:'ききゃく',標準偏差:'ひょうじゅんへんさ',四分位範囲:'しぶんいはんい',
        慣性:'かんせい',力積:'りきせき',屈折:'くっせつ',干渉:'かんしょう',電磁誘導:'でんじゆうどう',電離:'でんり',
        沈殿:'ちんでん',平衡:'へいこう',溶媒:'ようばい',溶質:'ようしつ',触媒:'しょくばい',蒸気圧:'じょうきあつ',
        恒常性:'こうじょうせい',酵素:'こうそ',胚:'はい',遷移:'せんい',堆積:'たいせき',褶曲:'しゅうきょく',
        隆起:'りゅうき',海溝:'かいこう',偏西風:'へんせいふう',恒星:'こうせい',緯度:'いど',経度:'けいど',
        批准:'ひじゅん',弾劾:'だんがい',批准書:'ひじゅんしょ',為替:'かわせ',関税:'かんぜい',租税:'そぜい',
        普遍:'ふへん',功利主義:'こうりしゅぎ',主権:'しゅけん',条約:'じょうやく',徴税:'ちょうぜい',
        比喩:'ひゆ',隠喩:'いんゆ',反駁:'はんばく',論拠:'ろんきょ',推敲:'すいこう',帰納:'きのう',
        演繹:'えんえき',仮説:'かせつ',恣意的:'しいてき',示唆:'しさ',謙譲語:'けんじょうご',
        符号化:'ふごうか',量子化:'りょうしか',標本化:'ひょうほんか',閾値:'しきいち',再帰:'さいき',
        探究:'たんきゅう',相関:'そうかん',因果関係:'いんがかんけい'
      };
      this._advancedReadings={terms,pattern:new RegExp(Object.keys(terms).sort((a,b)=>b.length-a.length).join('|'),'g')};
    }
    const {terms,pattern}=this._advancedReadings;
    const nodes=[];
    let from=0;
    for(const match of value.matchAll(pattern)){
      const word=match[0];
      if(match.index>from)nodes.push(this.withLearningNotation(value.slice(from,match.index)));
      nodes.push(React.createElement('ruby',{key:'term-'+match.index},word,React.createElement('rt',null,terms[word])));
      from=match.index+word.length;
    }
    if(!nodes.length)return this.withLearningNotation(value);
    if(from<value.length)nodes.push(this.withLearningNotation(value.slice(from)));
    return nodes;
  }
  highSchoolFocus(unit){
    return ({
      math:'条件を整理|式や図に表す|値と範囲を検算',
      japanese:'表現を拾う|前後を照合|解釈の根拠',
      english:'話題を特定|文の構造と流れ|意味を確認',
      science:'前提を確認|現象と法則|結果を説明',
      social:'背景を読む|資料から判断|因果関係を検討',
      technology:'入力と条件|処理の手順|出力を確認',
      integrated:'問いの設定|根拠と限界|次の検証'
    })[unit.subjectId];
  }
  highSchoolHint(q,answer,miss){
    const unit=this.curriculumUnit(q.unitId);
    if(!unit)return '';
    const skill=q.skill||'',prompt=String(q.prompt),tried=String(answer);
    const hint=(first,second)=>(miss===1?first:second)+'　';
    switch(unit.subjectId){
      case 'math':
        if(/^expand|^factor-trinomial/.test(skill))return hint('展開したときの同じ次数の項に注目しよう。','二つの定数の和が一次の係数、積が定数項になる。符号も確認しよう。');
        if(/derivative-composition|derivative-root/.test(skill))return hint('内側の関数と外側の関数を分けよう。','外側を微分した式に、内側の微分を掛けたか確認しよう。');
        if(/derivative-product/.test(skill))return hint('二つの式の積を微分する問題。片方ずつ微分しよう。','積の微分は f′g＋fg′。両方の項を計算してから代入しよう。');
        if(skill==='combine-radicals')return hint('根号の中に平方数が含まれていないか調べよう。','根号の中を簡単にして、同じ根号の係数どうしをまとめよう。');
        if(/integral|^area-polynomial|^sine-area|volume/.test(skill)&&/積分|面積|体積|∫/.test(prompt))return hint('どの範囲で何を求めるか、式と対応させよう。','面積なら上下、体積なら断面を確認。定積分は上端の値から下端の値を引こう。');
        if(/-count$|^permutation-|frequency|replacement|^combine-two|^independent-/.test(skill))return hint('何を一通りと数えるか、区別する条件を整理しよう。','同じものを重ねて数えていないか、順序や重なりを確かめよう。');
        if(/limit|removable|infinity|sequence-leading/.test(skill))return hint('まず、近づける値を代入できる形か確認しよう。','そのままでは決まらないなら、因数分解や有理化などで式を整理しよう。');
        if(/discriminant|quadratic|vertex|complete-square/.test(skill))return hint('何を求める問題かを確認。頂点と、軸との交点を区別しよう。','頂点には平方完成、解には因数分解や判別式が使える。範囲の指定にも注意。');
        if(/sequence|arithmetic-term|arithmetic-series|geometric-|recurrence/.test(skill))return hint('最初の数項を書いて、項から次の項への変化を見よう。','第１項から第ｎ項までの変化はｎ−１回。項と和も区別しよう。');
        if(/^(?:vector|coordinate|complex-plane-distance|sine-lengths|sine-rule|cosine-rule|chord)|angle|intersecting-chords/.test(skill))return hint('図に条件を書き込み、既知の量と求める量を区別しよう。','向きや符号、辺と角の対応を確かめてから式を立てよう。');
        if(/^[-−]?\d+(?:\.\d+)?$/.test(tried)&&Number(tried.replace('−','-'))===-Number(String(q.answer).replace('−','-'))&&Number(tried)!==0)
          return hint('絶対値は合っている。符号が決まる条件に戻ろう。','負号を括弧の外に出した箇所や、引く順序を見直そう。');
        return hint('求める量を一つに絞り、条件を式に置き換えよう。','得られた値や式が、元の条件をすべて満たすか確かめよう。');
      case 'science':
        if(skill.startsWith('seismic-delay-'))return hint('指定された地点の行で、P波とS波の到達時刻を比べよう。','到達時刻の差は、同じ距離をS波とP波が進むのにかかった時間の差だよ。');
        if(skill.startsWith('population-balance-'))return hint('指定された地点の行を横に読み、増える数と減る数を分けよう。','自然増加は出生から死亡を引いた数。全体の個体数には最初の数と移出入も関係する。');
        if(skill.startsWith('surface-albedo-'))return hint('指定された地点の入射量と反射量を読み取り、答えの単位を確認しよう。','反射した割合は入射量を基準にする。吸収量は入射量から反射量を引く。');
        if(/motion-speed/.test(skill))return hint('速さと時間のどちらを求めるのか、単位を確認しよう。','速さと時間を掛けると道のりになる。式を求める量について解こう。');
        if(/加速度/.test(prompt))return hint('速度の変化と時間を分けて考えよう。','初めと終わりで速度がどう変わったかを、向きも含めて確認しよう。');
        if(/mol|物質量/.test(prompt))return hint('質量・物質量・粒子数のどれが分かっているか確認しよう。','１モルに相当する量を基準にして、求める量の単位をそろえよう。');
        return hint('観察で分かることと、それを説明する仕組みを分けよう。','条件を一つずつ照合し、選んだ答えならどんな結果になるか予測しよう。');
      case 'english':
        if(/\b(if|unless)\b/i.test(prompt))return hint('条件を表す部分と、その結果を表す部分を分けよう。','実際の出来事か仮定か、いつの状況かを動詞の形と照合しよう。');
        return hint('誰が何を伝える場面か、主語と動詞を手がかりにしよう。','候補を文脈に戻し、前後のつながりや時制、語の働きが合うか確かめよう。');
      case 'japanese':
        if(/古典|古文|漢文|言語文化/.test(unit.label))return hint('述語を見つけ、誰の行為や心情かを特定しよう。','文末や助動詞、否定の位置を確認し、場面と矛盾する読みを除こう。');
        return hint('問われた内容に対応する表現を本文から探そう。','主張の範囲や因果関係が変わっていないか、言い換えを本文と照合しよう。');
      case 'social':
        if(/歴史|日本史|世界史/.test(unit.label))return hint('舞台となる地域と時代、関係する人々を特定しよう。','出来事を前後に並べ、原因と結果が逆になっていないか確認しよう。');
        return hint('資料や用語から、対象と比較の基準を絞ろう。','それぞれの選択肢が成り立つ条件を挙げ、設問の条件と照合しよう。');
      case 'technology':
        if(/配列|変数|繰り返|手続|ループ|関数|←/.test(prompt))return hint('処理前の値を書き、操作を上から一行ずつ追おう。','繰り返す回数や添字の始まりを確かめ、最後の操作後の値を見よう。');
        return hint('目的に対して必要な情報や処理を切り分けよう。','データの単位と処理の前提を確認し、小さい例で結果を確かめよう。');
      default:return hint('問いと、実際に集められる証拠を対応させよう。','その証拠から結論までに飛躍がないか、別の説明が成り立たないか考えよう。');
    }
  }
""";
}
