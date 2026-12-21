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
    if(q.reading?.scene)return this.passageHint(q.reading,miss);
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
        if(skill==='rationalize-conjugate')return hint('分母の根号を消すために、差にどんな和を掛ければよいか考えよう。','分母の引き算を足し算に変えた式を分子と分母に掛けよう。整理して根号を含まない項を探そう。');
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
        if(skill.startsWith('uniform-acceleration-'))return hint('速度の変化と時間を分けて考えよう。','加速度に経過時間を掛けると速度の変化になる。初めの速度も確認しよう。');
        if(skill.startsWith('net-force-'))return hint('質量と合力、加速度を結び付ける運動方程式を使おう。','合力の大きさは質量と加速度の大きさの積。分かっている二つの量を式に入れよう。');
        if(skill.startsWith('molar-mass-'))return hint('モル質量は物質1molあたりの質量を表す。何を求めるのか単位を見よう。','モル質量（g/mol）に物質量（mol）を掛けると、質量（g）になる。');
        if(skill.startsWith('molar-concentration-'))return hint('モル濃度は溶液1Lあたりの物質量。体積をmLからLに直そう。','溶液の体積（L）にモル濃度（mol/L）を掛けると、溶質の物質量（mol）になる。');
        if(skill.startsWith('reaction-enthalpy-'))return hint('1molの反応で放出する熱量を基準にしよう。','反応した物質量が何倍になると、放出する熱量は何倍になるかな。比例の式を立てよう。');
        if(skill.startsWith('reaction-rate-'))return hint('最初と最後の濃度の差に注目しよう。経過時間は何秒かな。','初濃度から最後の濃度を引いた値は、平均の減少速度に経過時間を掛けた値に等しい。');
        return hint('観察で分かることと、それを説明する仕組みを分けよう。','条件を一つずつ照合し、選んだ答えならどんな結果になるか予測しよう。');
      case 'english':
        if(skill==='read-qualification')return hint('だれに、どの条件で当てはまる規則かを探そう。','対象や上限を限る語と、例外を示す語に注目しよう。設問の条件はその範囲に入るかな。');
        if(skill==='qualify-claim')return hint('観察した範囲と、そこから確かに言えることを分けよう。','全員や毎回に当てはまると言えるかな。原因や効果まで断定できるかも確認しよう。');
        if(/\b(if|unless)\b/i.test(prompt))return hint('条件を表す部分と、その結果を表す部分を分けよう。','実際の出来事か仮定か、いつの状況かを動詞の形と照合しよう。');
        return hint('誰が何を伝える場面か、主語と動詞を手がかりにしよう。','候補を文脈に戻し、前後のつながりや時制、語の働きが合うか確かめよう。');
      case 'japanese':
        if(skill==='historical-spelling')return hint('かぎ括弧の語を一音ずつ読み、現代の仮名遣いと違う箇所を探そう。','語の途中や末尾のハ行、今は使わない仮名、続けて読むと長音になる部分がないか確かめよう。');
        if(skill==='kanbun-order')return hint('漢文の各文字を、書き下し文の対応する語と結び付けよう。','だれが何をどうするか、助詞と述語を手がかりに整理しよう。否定の語を読む位置にも注意しよう。');
        if(skill==='kanbun-negative-scope')return hint('否定を表す文字を探し、どの部分まで否定しているかを考えよう。','否定の語の数と順序に注目しよう。書き下し文を言い換えたときも意味が変わらないかな。');
        if(/古典|古文|漢文|言語文化/.test(unit.label))return hint('述語を見つけ、誰の行為や心情かを特定しよう。','文末や助動詞、否定の位置を確認し、場面と矛盾する読みを除こう。');
        return hint('問われた内容に対応する表現を本文から探そう。','主張の範囲や因果関係が変わっていないか、言い換えを本文と照合しよう。');
      case 'social':
        if(skill==='population-balance'&&/増減/.test(prompt))return hint('人口を増やす要因と減らす要因に分けよう。','出生と死亡による自然増減、転入と転出による社会増減のうち、どちらを使うか、両方を合わせるかを確認しよう。');
        if(/歴史|日本史|世界史/.test(unit.label))return hint('舞台となる地域と時代、関係する人々を特定しよう。','出来事を前後に並べ、原因と結果が逆になっていないか確認しよう。');
        return hint('資料や用語から、対象と比較の基準を絞ろう。','それぞれの選択肢が成り立つ条件を挙げ、設問の条件と照合しよう。');
      case 'technology':
        if(skill==='binary-values')return hint('2進数の各桁に、右から順に位の重みを書こう。','一番右の位の重みは1。左へ進むたびに2倍になる。数字が1の位の重みを足すといくつかな。');
        if(/配列|変数|繰り返|手続|ループ|関数|←/.test(prompt))return hint('処理前の値を書き、操作を上から一行ずつ追おう。','繰り返す回数や添字の始まりを確かめ、最後の操作後の値を見よう。');
        return hint('目的に対して必要な情報や処理を切り分けよう。','データの単位と処理の前提を確認し、小さい例で結果を確かめよう。');
      default:
        if(skill==='weighted-comparison')return hint('各集団の人数に差があるよ。全体では何人いるかな。','集団ごとに人数と割合から該当者数を、人数と平均から合計を求めよう。合算して全体の人数で割ろう。');
        return hint('問いと、実際に集められる証拠を対応させよう。','その証拠から結論までに飛躍がないか、別の説明が成り立たないか考えよう。');
    }
  }
""";
}
