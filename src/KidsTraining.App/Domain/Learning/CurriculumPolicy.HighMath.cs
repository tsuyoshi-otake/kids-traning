using System.Globalization;

namespace KidsTraining.App.Domain.Learning;

internal static partial class CurriculumPolicy
{
    private static void AddHighMath(Action<string, string, int, string, string, string, CurriculumQuestion[]> add)
    {
        AddFirstYearMath(add);
        AddSecondYearMath(add);
        AddThirdYearMath(add);
    }

    // Each skill has a family of four examples. When two common errors happen
    // to give the same number, fill in a nearby answer without repeating it.
    private static CurriculumQuestion HighNumber(int stage, string skill, string prompt, int answer,
        string explanation, params int[] mistakes)
    {
        var distractors = mistakes.Append(answer + 1).Append(answer - 1).Append(answer + 2)
            .Where(value => value != answer).Distinct().Take(3)
            .Select(value => value.ToString(CultureInfo.InvariantCulture)).ToArray();
        return Q(stage, prompt, answer.ToString(CultureInfo.InvariantCulture), distractors, explanation, skill: skill);
    }

    // Reduce every choice before comparing it, including probabilities and negative ratios.
    private static string HighFraction(int numerator, int denominator)
    {
        int a = Math.Abs(numerator), b = denominator;
        while (b > 0) (a, b) = (b, a % b);
        return denominator == a ? (numerator / a).ToString(CultureInfo.InvariantCulture)
            : FormattableString.Invariant($"{numerator / a}/{denominator / a}");
    }

    private static CurriculumQuestion HighRatio(int stage, string skill, string prompt, int numerator,
        int denominator, string explanation, params (int Top, int Bottom)[] mistakes)
    {
        var answer = HighFraction(numerator, denominator);
        var options = mistakes.Select(p => HighFraction(p.Top, p.Bottom))
            .Concat(["1/2", "1/3", "2/3", "1/4"]).Where(s => s != answer).Distinct().Take(3).ToArray();
        return Q(stage, prompt, answer, options, explanation, skill: skill);
    }

    private static void AddFirstYearMath(Action<string, string, int, string, string, string, CurriculumQuestion[]> add)
    {
        int[] samples = [2, 3, 4, 5];
        add("math", "kazu", 10, "algebra-sets", "高校1年 数と式・集合と命題", HighMathematicsSource,
        [
            .. samples.SelectMany(n => new[]
            {
                HighNumber(1, "expand-linear-factors", $"(x+{n})(x+{n+2})を展開したとき、xの係数は？", 2*n+2,
                    $"xを1つだけ含む項は{n}xと{n+2}x。係数の和は{n}+{n+2}={2*n+2}。", n*(n+2), 2, 2*n),
                Q(1, $"x²-{2*n+3}x+{n*(n+3)}を因数分解すると？", $"(x-{n})(x-{n+3})",
                    [$"(x+{n})(x+{n+3})", $"(x-{n})(x+{n+3})", $"(x-{n+1})(x-{n+2})"],
                    $"積が{n*(n+3)}で和が-{2*n+3}の2数は-{n}と-{n+3}。したがって(x-{n})(x-{n+3})。", skill: "factor-trinomial"),

                HighNumber(2, "combine-radicals", $"√{2*n*n}+√8をa√2の形にすると、aは？", n+2,
                    $"√{2*n*n}=√({n}²×2)={n}√2。√8=2√2だからa={n}+2={n+2}。", n, n*n+4, 2*n),
                HighNumber(2, "rationalize-conjugate", $"{n+2}÷(√{n*n+1}-{n})をa+b√{n*n+1}と表す。aとbがともに整数のとき、aは？", (n+2)*n,
                    $"分子と分母に√{n*n+1}+{n}をかけると分母は{n*n+1}-{n*n}=1。根号を含まない項は{n+2}×{n}={n*(n+2)}。", n+2, -n*(n+2), n),

                HighNumber(3, "absolute-interval", $"絶対値の不等式 |x-3|<{n} を満たす整数xは何個？", 2*n-1,
                    $"3からの距離が{n}未満なので{3-n}<x<{3+n}。両端を除くと{4-n}から{2+n}までの{2*n-1}個。", 2*n, 2*n+1, n),
                HighNumber(3, "reverse-inequality", $"不等式 -3x+{n}≦-{2*n} を満たす最小の整数xは？", n,
                    $"両辺から{n}を引くと-3x≦-{3*n}。負の数-3で割ると向きが変わり、x≧{n}。", -n, n+1, n-1),

                HighNumber(4, "union-count", $"クラスで英語が好きな人は{10+n}人、数学が好きな人は12人、両方好きな人は4人。少なくとも片方が好きな人は何人？", n+18,
                    $"両方好きな4人を2回数えているので1回分引く。{10+n}+12-4={18+n}人。", n+22, n+26, n+14),
                HighNumber(4, "complement-count", $"1以上{6*n}以下の整数のうち、2の倍数でも3の倍数でもないものは何個？", 2*n,
                    $"2の倍数が{3*n}個、3の倍数が{2*n}個、両方の倍数が{n}個。全体から和集合を引くと{6*n}-({3*n}+{2*n}-{n})={2*n}個。", 4*n, n, 3*n),

                HighNumber(5, "disprove-implication", $"整数xの命題「x²≧{n*n}ならばx≧{n}」の反例となるxは？", -n,
                    $"仮定を満たして結論を満たさない数を探す。x=-{n}なら(-{n})²={n*n}だが、-{n}<{n}。", n, n-1, 0),
                HighNumber(5, "universal-square-bound", $"すべての実数xでx²-{2*n}x+k≧0となる実数kの最小値は？", n*n,
                    $"平方完成すると(x-{n})²+k-{n*n}。x={n}のとき最小になるので、k-{n*n}≧0が必要十分。", -n*n, 2*n, 4*n*n)
            })
        ]);
        add("math", "order", 10, "quadratic-models", "高校1年 二次関数・方程式と不等式", HighMathematicsSource,
        [
            .. samples.SelectMany(n => new[]
            {
                HighNumber(1, "vertex-shift", $"放物線y=2(x+{n})²+3の頂点のx座標は？", -n,
                    $"2乗の中が0のときに最小。x+{n}=0だから頂点は(-{n},3)。", n, 3, 2*n),
                HighNumber(1, "quadratic-value", $"f(x)=-x²+4x+{n}のとき、f(-2)は？", n-12,
                    $"xに-2を代入する。-(-2)²+4×(-2)+{n}=-4-8+{n}={n-12}。", n+4, n-4, n+12),

                HighNumber(2, "complete-square", $"y=x²-{2*n}x+1の最小値は？", 1-n*n,
                    $"y=(x-{n})²+1-{n*n}。平方の項を0にすると最小値は{1-n*n}。", n, 1+n*n, -2*n),
                HighNumber(2, "quadratic-factor-roots", $"x²-{2*n+1}x+{n*(n+1)}=0の大きい方の解は？", n+1,
                    $"左辺は(x-{n})(x-{n+1})。どちらかの因数が0だから解は{n}と{n+1}。", n, -n, -(n+1)),

                HighNumber(3, "discriminant-value", $"二次方程式x²+{2*n}x-{n}=0の判別式D=b²-4acの値は？", 4*n*(n+1),
                    $"a=1、b={2*n}、c=-{n}。D={4*n*n}-4×1×(-{n})={4*n*(n+1)}。", 4*n*(n-1), n*(n+1), 4*n*n),
                HighNumber(3, "tangent-level", $"放物線y=2x²-{4*n}x+1と直線y=kが接するとき、kは？", 1-2*n*n,
                    $"水平な直線が接するのは頂点。y=2(x-{n})²+1-{2*n*n}なので頂点の高さは{1-2*n*n}。", n, 1-n*n, 2*n*n+1),

                HighNumber(4, "closed-interval-max", $"0≦x≦{n+3}でy=(x-1)²+2の最大値は？", (n+2)*(n+2)+2,
                    $"軸x=1から遠い端はx={n+3}。そこでy={n+2}²+2={(n+2)*(n+2)+2}。", 2, 3, (n+3)*(n+3)+2),
                HighNumber(4, "restricted-minimum", $"0≦x≦2でy=(x-{n+2})²-1の最小値は？", n*n-1,
                    $"頂点は範囲の右にある。軸に一番近いx=2を代入し、(-{n})²-1={n*n-1}。", -1, (n+2)*(n+2)-1, n*n+1),

                HighNumber(5, "quadratic-open-interval", $"x²-{n+3}x+{2*(n+1)}<0を満たす整数xは何個？", n-2,
                    $"(x-2)(x-{n+1})<0。2つの因数の符号が異なる範囲は2<x<{n+1}。端を含まないので{n-2}個。", n-1, n, n+1),
                HighNumber(5, "quadratic-maximum-model", $"長さ{4*n+8}mのひもで長方形を作る。正方形も含めて、面積の最大値は何m²？", (n+2)*(n+2),
                    $"一辺をx mとすると他方は({2*n+4}-x)m。面積はx({2*n+4}-x)={(n+2)*(n+2)}-(x-{n+2})²なので、x={n+2}で最大。", (2*n+4)*(2*n+4), (n+2)*(n+1), 4*n+8)
            })
        ]);
        add("math", "shape", 10, "trigonometry-geometry", "高校1年 三角比・図形の計量と性質", HighMathematicsSource,
        [
            .. samples.SelectMany(n => new[]
            {
                HighRatio(1, "sine-lengths", $"直角三角形の斜辺が{n*n+1}cmで、鋭角Aの向かいの辺が{2*n}cm。sin Aは？", 2*n, n*n+1,
                    $"sin Aは向かいの辺を斜辺で割った比。{2*n}÷{n*n+1}={HighFraction(2*n,n*n+1)}。", (n*n-1,n*n+1), (n*n+1,2*n), (2*n,n*n-1)),
                HighRatio(1, "tangent-lengths", $"直角三角形ABCで角Cは90度、AC={n+1}cm、BC={n}cm。tan Aは？", n, n+1,
                    $"角Aの向かいはBC、角Aに接する斜辺以外の辺はAC。tan A=BC÷AC={n}/{n+1}。", (n+1,n), (n,2*n+1), (1,n+1)),

                HighNumber(2, "slope-height", $"水平な地面から30度の角度で長さ{2*n+4}mの坂を上る。出発点からの高さの差は何m？", n+2,
                    $"坂を斜辺とする直角三角形を考える。高さは{2*n+4}×sin 30°={2*n+4}×1/2={n+2}m。", 2*n+4, n+1, 4*n+8),
                HighNumber(2, "area-included-angle", $"長さ{2*n}cmと6cmの2辺の間の角が30度の三角形。面積は何cm²？", 3*n,
                    $"三角形の面積は2辺の積に間の角の正弦をかけて半分にする。{2*n}×6×1/2×1/2={3*n}。", 6*n, 12*n, 2*n),

                HighNumber(3, "circumradius", $"三角形ABCで角Aが30度、BC={n+3}cm。外接円の半径は何cm？", n+3,
                    $"正弦定理で2R=BC÷sin A={n+3}÷(1/2)={2*n+6}。半径Rはその半分。", 2*n+6, n+2, 4*n+12),
                HighNumber(3, "sine-rule", $"三角形ABCで角Aが30度、角Bが45度、BC={n}cm。CA=k√2 cmのときkは？", n,
                    $"正弦定理でCA=BC×sin B÷sin A={n}×(√2÷2)÷(1/2)={n}√2 cm。", 2*n, n*n, n+2),

                HighNumber(4, "cosine-rule-acute", $"三角形ABCでAB={n}、AC=3、角Aは60度。BC²は？", n*n+9-3*n,
                    $"余弦定理でBC²={n}²+3²-2×{n}×3×cos 60°。cos 60°=1/2より{n*n+9}-{3*n}={n*n+9-3*n}。", n*n+9, n*n+9+3*n, (3-n)*(3-n)),
                HighNumber(4, "cosine-rule-obtuse", $"三角形ABCでAB={n+1}、AC=4、角Aは120度。BC²は？", (n+1)*(n+1)+16+4*(n+1),
                    $"cos 120°=-1/2。余弦定理の最後の項は-2×{n+1}×4×(-1/2)={4*n+4}。よってBC²={n+1}²+4²+{4*n+4}={(n+1)*(n+1)+16+4*(n+1)}。", (n+1)*(n+1)+16, (n+1)*(n+1)+16-4*(n+1), (n+5)*(n+5)),

                HighNumber(5, "angle-bisector", $"三角形ABCでABが{2*n}cm、ACが{2*n+2}cm、BCが{2*n+1}cm。角Aの二等分線が辺BCと交わる点をDとすると、BDは何cm？", n,
                    $"角の二等分線の性質からBD:DC=AB:AC={n}:{n+1}。全体{2*n+1}cmを{2*n+1}等分したうちの{n}個分。", n+1, 2*n, 2*n+1),
                HighNumber(5, "intersecting-chords", $"円の2本の弦ABとCDが円の内部の点Pで交わる。PA=3、PB={2*n}、PC=2のとき、PDは？", 3*n,
                    $"方べきの定理よりPA×PB=PC×PD。3×{2*n}=2×PDだからPD={3*n}。", 6*n, 2*n+1, 2*n-1)
            })
        ]);
        add("math", "chart", 10, "statistics-counting-probability", "高校1年 データの分析・場合の数と確率", HighMathematicsSource,
        [
            .. samples.SelectMany(n => new[]
            {
                HighNumber(1, "group-mean", $"5人の平均点は{60+n}点。うち4人の合計が240点なら、残り1人は何点？", 60+5*n,
                    $"5人の合計は{60+n}×5={300+5*n}点。4人分を引くと{300+5*n}-240={60+5*n}点。", 60+n, 60+4*n, 60-n),
                HighNumber(1, "interquartile-range", $"小さい順に1、3、5、6、8、{8+n}、{10+n}、20と並ぶデータの四分位範囲は？", 5+n,
                    $"下位4個の中央値は(3+5)÷2=4。上位4個の中央値は({8+n}+{10+n})÷2={9+n}。差は{5+n}。", 19, 9+n, 3+n),

                HighNumber(2, "population-variance", $"データ{10-n}、{10-n}、{10+n}、{10+n}の分散は？　偏差の2乗の平均を求めよう。", n*n,
                    $"平均は10。偏差は-{n}または{n}で、2乗すると全部{n*n}。その平均も{n*n}。", n, 4*n*n, 0),
                HighNumber(2, "covariance", $"2組のデータ(x,y)が(1,{10-n})、(5,{10+n})である。偏差の積の平均で定める共分散は？", 2*n,
                    $"xの平均は3、yの平均は10。偏差の積は(-2)×(-{n})と2×{n}でどちらも{2*n}。", -2*n, 4*n, 0),

                HighNumber(3, "permutation-two", $"{n+3}人から委員長と副委員長を1人ずつ選ぶ。兼任しないとき、選び方は何通り？", (n+3)*(n+2),
                    $"委員長は{n+3}通り、副委員長は残り{n+2}通り。役割が異なるので{n+3}×{n+2}={(n+3)*(n+2)}通り。", (n+3)*(n+2)/2, (n+3)*(n+3), 2*n+5),
                HighNumber(3, "combine-two", $"{n+4}種類の本から異なる2種類を選ぶ。順序を区別しない選び方は何通り？", (n+4)*(n+3)/2,
                    $"順に選ぶと{n+4}×{n+3}通り。前後を入れ替えた2通りが同じ組なので、2で割って{(n+4)*(n+3)/2}通り。", (n+4)*(n+3), (n+4)*(n+4), n+4),

                HighRatio(4, "without-replacement", $"赤玉{n}個、白玉3個の袋から無作為に2個を同時に取り出す。2個とも赤である確率は？", n*(n-1), (n+3)*(n+2),
                    $"戻さず順に取り出しても同じ。1個目が赤の確率は{n}/{n+3}、そのとき2個目も赤の確率は{n-1}/{n+2}。積は{HighFraction(n*(n-1),(n+3)*(n+2))}。", (n,n+3), (n*n,(n+3)*(n+3)), (n-1,n+2)),
                HighRatio(4, "conditional-frequency", $"20人のうち電車通学は{n+4}人。そのうち運動部員が{n}人。無作為に選んだ1人が電車通学と分かったとき、運動部員である確率は？", n, n+4,
                    $"電車通学の{n+4}人に限る。条件を満たす運動部員は{n}人なので{n}÷{n+4}={HighFraction(n,n+4)}。", (n,20), (n+4,20), (4,n+4)),

                HighRatio(5, "independent-trials", $"表と裏が等確率の硬貨を独立に{n}回投げる。表がちょうど1回だけ出る確率は？", n, 1<<n,
                    $"結果の並びは等確率で2の{n}乗、つまり{1<<n}通り。表の位置は{n}通りなので確率は{HighFraction(n,1<<n)}。", (1,1<<n), ((1<<n)-1,1<<n), (1,n)),
                HighRatio(5, "independent-complement", $"1回の当たり確率が1/{n+1}のくじを独立に2回引く。少なくとも1回当たる確率は？", 2*n+1, (n+1)*(n+1),
                    $"2回とも外れる確率は({n}/{n+1})²={n*n}/{(n+1)*(n+1)}。1から引いて{HighFraction(2*n+1,(n+1)*(n+1))}。", (2,n+1), (1,(n+1)*(n+1)), (n*n,(n+1)*(n+1)))
            })
        ]);
    }

    private static void AddSecondYearMath(Action<string, string, int, string, string, string, CurriculumQuestion[]> add)
    {
        int[] samples = [2, 3, 4, 5];
        add("math", "kazu", 11, "polynomials-complex", "高校2年 式と証明・複素数と方程式", HighMathematicsSource,
        [
            .. samples.SelectMany(n => new[]
            {
                HighNumber(1, "binomial-coefficient", $"(x+{n})⁴を展開したときのx²の係数は？", 6*n*n,
                    $"4つの因数のうちxを選ぶ2か所は4×3÷2=6通り。残りの2か所で{n}をかけるので6×{n}²={6*n*n}。", 4*n*n, 6*n, n*n),
                HighNumber(1, "polynomial-division", $"(x³+{n+2}x²+{2*n}x)をx+2で割った商のxの係数は？", n,
                    $"x³を消すためにx²(x+2)を引くと、残りは{n}x²+{2*n}x={n}x(x+2)。よって商はx²+{n}x。", n+2, 2*n, -n),

                HighNumber(2, "complex-product", $"iを虚数単位とする。({n}+i)(2+3i)の実部は？", 2*n-3,
                    $"実部を作る項は{n}×2と3i²。i²=-1から{2*n}-3={2*n-3}。", 2*n+3, 3*n+2, 2*n),
                HighNumber(2, "conjugate-product", $"iを虚数単位とする。複素数{n}+3iとその共役複素数の積は？", n*n+9,
                    $"共役複素数は{n}-3i。積は{n}²-(3i)²={n*n}+9={n*n+9}。", n*n-9, (n+3)*(n+3), 2*n),

                HighNumber(3, "roots-relations", $"x²-{n+3}x+{n}=0の2解をα、βとすると、α²+β²は？", (n+3)*(n+3)-2*n,
                    $"解と係数の関係よりα+β={n+3}、αβ={n}。求める値は(α+β)²-2αβ={n+3}²-{2*n}={(n+3)*(n+3)-2*n}。", (n+3)*(n+3), n*n, (n+3)*(n+3)+2*n),
                HighNumber(3, "complex-quadratic", $"虚数単位をiとする。x²-6x+{9+n*n}=0の解が3±biのとき、正の実数bは？", n,
                    $"平方完成して(x-3)²=-{n*n}。x-3=±{n}iなのでb={n}。", n*n, 2*n, 9+n*n),

                HighNumber(4, "remainder-theorem", $"x³-2x+1をx-{n}で割った余りは？", n*n*n-2*n+1,
                    $"剰余の定理からx={n}を代入する。{n}³-2×{n}+1={n*n*n-2*n+1}。", n*n*n+2*n+1, n*n*n, -n*n*n+2*n+1),
                HighNumber(4, "factor-theorem", $"多項式P(x)=x³+kx-{n*(n*n+n)}がx-{n}を因数にもつとき、kの値は？", n,
                    $"P({n})=0だから{n*n*n}+{n}k-{n*(n*n+n)}=0。{n}k={n*n}を解いてk={n}。", n*n, -n, n*n+n),

                HighNumber(5, "identity-coefficients", $"等式(x+{n})(x+a)=x²+{2*n+1}x+bがxの恒等式であるとき、bは？", n*(n+1),
                    $"xの係数から{n}+a={2*n+1}なのでa={n+1}。定数項はb={n}×{n+1}={n*(n+1)}。", n+1, 2*n+1, n*n),
                HighNumber(5, "arithmetic-geometric-bound", $"正の実数xに対し、x+{n*n}/xの最小値は？", 2*n,
                    $"相加平均と相乗平均の関係からx+{n*n}/x≧2√{n*n}={2*n}。x={n}で2項が等しくなり、この値をとる。", n, n*n, 0)
            })
        ]);
        add("math", "shape", 11, "coordinates-trigonometry", "高校2年 図形と方程式・三角関数", HighMathematicsSource,
        [
            .. samples.SelectMany(n => new[]
            {
                HighNumber(1, "coordinate-distance", $"2点A(1,2)、B({1+3*n},{2+4*n})の距離ABは？", 5*n,
                    $"横の差は{3*n}、縦の差は{4*n}。三平方の定理からAB=√({3*n}²+{4*n}²)=√{25*n*n}={5*n}。", 7*n, n, 25*n*n),
                HighNumber(1, "internal-coordinate", $"A(1,2)、B({1+3*n},8)とする。線分ABをAP:PB=2:1に内分する点Pのx座標は？", 1+2*n,
                    $"AからBまでのxの増加量は{3*n}。その2/3を1に足すので1+{3*n}×2/3={1+2*n}。", 1+n, 2*n, 3*n+1),

                HighNumber(2, "perpendicular-line", $"直線y=(1/{n})x+3に垂直で、点(2,1)を通る直線のy切片は？", 1+2*n,
                    $"垂直な直線の傾きは-{n}。y=-{n}x+bに(2,1)を代入すると1=-{2*n}+b。よってb={1+2*n}。", -n, 1-2*n, 2*n),
                HighNumber(2, "circle-completion", $"円x²+y²-{2*n}x+4y+4=0の半径は？", n,
                    $"xとyそれぞれで平方完成すると(x-{n})²+(y+2)²={n*n}。半径は右辺の正の平方根{n}。", n*n, 2*n, n+2),

                HighNumber(3, "line-circle-tangent", $"円x²+y²={25*n*n}に直線3x+4y=kが接する。k>0のとき、kは？", 25*n,
                    $"中心(0,0)と直線の距離はk÷√(3²+4²)=k/5。これが半径{5*n}に等しいのでk={25*n}。", 5*n, 25*n*n, n),
                HighNumber(3, "chord-from-center", $"円x²+y²={25*n*n}を直線y={3*n}が切り取る弦の長さは？", 8*n,
                    $"y={3*n}を代入してx²={25*n*n}-{9*n*n}={16*n*n}。交点のx座標は±{4*n}なので差は{8*n}。", 4*n, 10*n, 6*n),

                HighNumber(4, "radian-arc", $"半径{3*n}cm、中心角π/3ラジアンの扇形の弧の長さはkπ cm。kは？", n,
                    $"ラジアンでは弧の長さは半径×中心角。{3*n}×π/3={n}π cm。", 3*n, 2*n, 6*n),
                HighNumber(4, "sine-period", $"xをラジアンで測る。y=sin({2*n}x)の最小の正の周期がπ/kのとき、kは？", n,
                    $"正弦の中が2π増えると1周期。周期Tは{2*n}T=2πよりT=π/{n}。", 2*n, n+1, 4*n),

                HighRatio(5, "double-angle-cosine", $"sin θ=1/{n}のとき、cos(2θ)の値は？", n*n-2, n*n,
                    $"倍角の公式cos(2θ)=1-2sin²θに代入し、1-2/{n*n}={HighFraction(n*n-2,n*n)}。", (n*n-1,n*n), (2-n*n,n*n), (2,n*n)),
                HighRatio(5, "tangent-addition", $"tan θ=1/{n}のとき、tan(θ+45°)は？", n+1, n-1,
                    $"加法定理より(1/{n}+1)÷(1-1/{n})。分子と分母に{n}をかけて{n+1}/{n-1}={HighFraction(n+1,n-1)}。", (n-1,n+1), (n+1,n), (n-1,n))
            })
        ]);
        add("math", "chart", 11, "exponential-calculus", "高校2年 指数・対数と多項式の微分積分", HighMathematicsSource,
        [
            .. samples.SelectMany(n => new[]
            {
                HighNumber(1, "solve-exponential", $"2の(x+1)乗が{1<<(n+1)}に等しいとき、実数xは？", n,
                    $"{1<<(n+1)}は2の{n+1}乗。同じ底の指数をくらべるとx+1={n+1}なのでx={n}。", n+1, n-1, 1<<n),
                HighNumber(1, "fractional-power", $"正の数{n*n*n}の2/3乗は？", n*n,
                    $"3乗根をとってから2乗する。{n}³={n*n*n}なので3乗根は{n}。その2乗は{n*n}。", n, 2*n, 3*n*n),

                HighNumber(2, "logarithm-quotient", $"log₂ {1<<(n+2)} - log₂ 4 の値は？", n,
                    $"対数の差を商の対数に直す。{1<<(n+2)}÷4={1<<n}は2の{n}乗だから、求める値は{n}。", n+2, n+4, 1<<n),
                HighNumber(2, "logarithm-domain", $"log₂(x-{n})+log₂(x-{n+2})=3を満たす実数xは？", n+4,
                    $"真数条件はx>{n+2}。積(x-{n})(x-{n+2})=8で、(x-{n+1})²=9。解候補{n+4}と{n-2}のうち条件を満たすのは{n+4}。", n-2, n+3, n+2),

                HighNumber(3, "polynomial-derivative", $"関数f(x)={n}x³-2x²+5のx=2での微分係数は？", 12*n-8,
                    $"f′(x)={3*n}x²-4x。x=2を代入して{3*n}×4-8={12*n-8}。", 8*n-3, 12*n, 6*n-8),
                HighNumber(3, "tangent-intercept", $"放物線y=x²+1のx={n}の点での接線のy切片は？", 1-n*n,
                    $"傾きは2×{n}={2*n}、接点は({n},{n*n+1})。接線はy={2*n}(x-{n})+{n*n+1}なので切片は{1-n*n}。", 2*n, n*n+1, -n*n),

                HighNumber(4, "cubic-extremum", $"関数f(x)=x³-{3*n*n}xが極小になるxの値は？", n,
                    $"f′(x)=3(x-{n})(x+{n})。x=-{n}で正から負、x={n}で負から正に変わる。極小は後者。", -n, 0, -2*n*n*n),
                HighNumber(4, "stationary-parameter", $"関数f(x)=x³-ax²+2がx={2*n}で極値をとるとき、定数aの値は？", 3*n,
                    $"f′(x)=x(3x-2a)。x={2*n}で0だから{6*n}-2a=0。a={3*n}のとき導関数の符号も変わる。", 2*n, 6*n, 3*n*n),

                HighNumber(5, "definite-polynomial-integral", $"3x²+2をx=0からx={n}までxで定積分した値は？", n*n*n+2*n,
                    $"原始関数はF(x)=x³+2x。F({n})-F(0)={n}³+2×{n}={n*n*n+2*n}。", n*n*n, 3*n*n+2, n*n*n+2),
                HighNumber(5, "area-polynomial-curves", $"放物線y=x²と直線y={6*n}xで囲まれた部分の面積は？", 36*n*n*n,
                    $"交点のx座標は0と{6*n}。その間は直線が上なので{6*n}x-x²を積分する。原始関数{3*n}x²-x³/3の端での差は{108*n*n*n}-{72*n*n*n}={36*n*n*n}。", 72*n*n*n, 108*n*n*n, 36*n*n)
            })
        ]);
        add("math", "order", 11, "sequences-inference", "高校2年 数列・確率分布と統計的な推測", HighMathematicsSource,
        [
            .. samples.SelectMany(n => new[]
            {
                HighNumber(1, "arithmetic-term", $"初項5、公差{n}の等差数列の第8項は？", 5+7*n,
                    $"第1項から第8項までは7回進む。5+7×{n}={5+7*n}。", 5+8*n, 7*n, 5+6*n),
                HighNumber(1, "arithmetic-series", $"初項{n}、公差3の等差数列の初項から第10項までの和は？", 10*n+135,
                    $"末項は{n}+3×9={n+27}。初項と末項の平均に項数をかけ、({n}+{n+27})×10÷2={10*n+135}。", 10*n+150, 10*n+270, n+27),

                HighNumber(2, "geometric-term", $"初項3、公比{n}の等比数列の第4項は？", 3*n*n*n,
                    $"初項に公比を3回かける。3×{n}³={3*n*n*n}。", 3*n*n, 3*n*n*n*n, 3+3*n),
                HighNumber(2, "geometric-series", $"初項{n}、公比2の等比数列の初項から第5項までの和は？", 31*n,
                    $"和をSとする。2S-Sをとると途中の項が消えてS={32*n}-{n}={31*n}。", 16*n, 32*n, 15*n),

                HighNumber(3, "sum-of-squares", $"1から{n+2}までの整数をそれぞれ2乗して足した値は？", (n+2)*(n+3)*(2*n+5)/6,
                    $"1からmまでの平方和はm(m+1)(2m+1)÷6。m={n+2}を入れると{n+2}×{n+3}×{2*n+5}÷6={(n+2)*(n+3)*(2*n+5)/6}。", (n+2)*(n+3)/2, (n+2)*(n+2), (n+2)*(n+3)*(2*n+5)/2),
                HighNumber(3, "affine-recurrence", $"初項{n}で、次の項が前の項の2倍に3を足した数になる数列。第5項は？", 16*(n+3)-3,
                    $"各項に3を足すと、次の項は2倍になる。第5項に3を足した値は({n}+3)×16={16*(n+3)}。3を引くと{16*(n+3)-3}。", 16*n+3, 16*(n+3), 8*(n+3)-3),

                HighNumber(4, "expected-value", $"1回のくじで確率1/4で{4*n+8}点、残りの確率で4点を得る。得点の期待値は？", n+5,
                    $"各得点に確率をかけて足す。{4*n+8}×1/4+4×3/4={n+2}+3={n+5}。", 2*n+6, n+2, 3*n+7),
                HighNumber(4, "variance-scaling", $"確率変数Xの分散は3。Y={n}X+4のとき、Yの分散は？", 3*n*n,
                    $"定数4を足しても偏差は変わらず、{n}倍すると偏差の2乗は{n*n}倍。分散は3×{n*n}={3*n*n}。", 3*n, 3*n*n+4, 3*n*n+16),

                HighNumber(5, "binomial-variance", $"成功確率1/4の試行を独立に{16*n}回行う。成功回数Xの分散は？", 3*n,
                    $"二項分布の分散は試行回数×成功確率×失敗確率。{16*n}×1/4×3/4={3*n}。", 4*n, 12*n, n),
                HighNumber(5, "standard-error", $"標準偏差{5*n}の母集団から独立に25個を無作為抽出する。標本平均の標準偏差は？", n,
                    $"標本平均の標準偏差は母標準偏差を標本の大きさの平方根で割る。{5*n}÷√25={n}。", 5*n, n*n, 25*n)
            })
        ]);
    }

    private static void AddThirdYearMath(Action<string, string, int, string, string, string, CurriculumQuestion[]> add)
    {
        int[] samples = [2, 3, 4, 5];
        add("math", "kazu", 12, "functions-limits", "高校3年 いろいろな関数・数列と関数の極限", HighMathematicsSource,
        [
            .. samples.SelectMany(n => new[]
            {
                HighNumber(1, "inverse-square-root", $"x≧{n}でf(x)=√(x-{n})とする。逆関数をgとすると、g(3)は？", 9+n,
                    $"f(x)=3を解けばよい。√(x-{n})=3からx-{n}=9。x={9+n}は定義域に入る。", 9-n, n+3, n*n+3),
                HighRatio(1, "compose-rational", $"f(x)=1/(x+1)、g(x)={n}x+2とする。合成関数f(g(2))は？", 1, 2*n+3,
                    $"先にg(2)={2*n+2}を求める。これをfに入れて1/({2*n+2}+1)=1/{2*n+3}。", (1,2*n+2), (1,n+3), (n+6,3)),

                HighNumber(2, "sequence-leading-coefficient", $"正の整数mを限りなく大きくするとき、({n}m²+3m)/(m²+1)の極限は？", n,
                    $"分子と分母をm²で割る。分子の3/mと分母の1/m²は0に近づき、残る値は{n}÷1。", 0, n+3, 1),
                HighNumber(2, "infinite-geometric-series", $"初項{2*n}、公比1/3の無限等比級数の和は？", 3*n,
                    $"公比の絶対値は1未満なので収束する。和は初項を1から公比を引いた数で割り、{2*n}÷(1-1/3)={3*n}。", 2*n, 6*n, n),

                HighNumber(3, "removable-quadratic", $"xが{n}に近づくとき、(x²-{n*n})/(x-{n})の極限は？", 2*n,
                    $"x≠{n}では分子を(x-{n})(x+{n})と因数分解して約分できる。x+{n}の極限は{2*n}。", n, 0, n*n),
                HighNumber(3, "removable-cubic", $"xが{n}に近づくとき、(x³-{n*n*n})/(x-{n})の極限は？", 3*n*n,
                    $"立方の差を因数分解し、x≠{n}で約分するとx²+{n}x+{n*n}。xを{n}に近づけると{n*n}が3つ残る。", 3*n, n*n, 0),

                HighRatio(4, "rationalize-limit", $"xが0に近づくとき、(√({n*n}+x)-{n})/xの極限は？", 1, 2*n,
                    $"分子と分母に√({n*n}+x)+{n}をかけてxを約分すると1/(√({n*n}+x)+{n})。0に近づけて1/{2*n}。", (1,n), (1,n*n), (0,1)),
                HighNumber(4, "sine-limit", $"xはラジアンとする。xが0に近づくとき、sin({n}x)/xの極限は？", n,
                    $"{n}×sin({n}x)/({n}x)と書く。sin tをtで割った値はtが0に近づくと1に近づくので極限は{n}。", 1, 0, n*n),

                HighRatio(5, "telescoping-series", $"k={n}から始めて1/(k(k+1))を無限に足す。和は？", 1, n,
                    $"各項を1/k-1/(k+1)に分ける。k=mまでの和は1/{n}-1/(m+1)で、最後の項は0に近づく。", (1,n+1), (1,n*(n+1)), (1,n-1)),
                HighNumber(5, "infinity-root-difference", $"xが正の無限大に向かうとき、√(x²+{2*n}x)-xの極限は？", n,
                    $"和をかけて有理化すると{2*n}x/(√(x²+{2*n}x)+x)。分子と分母をxで割ると分母は2に近づき、{2*n}÷2={n}。", 0, 2*n, n*n)
            })
        ]);
        add("math", "order", 12, "differentiation-applications", "高校3年 微分法・接線・最大最小と運動", HighMathematicsSource,
        [
            .. samples.SelectMany(n => new[]
            {
                HighNumber(1, "derivative-composition", $"f(x)=({n}x+1)³のとき、f′(0)は？", 3*n,
                    $"外側の3乗を微分し、内側の微分{n}をかける。f′(x)={3*n}({n}x+1)²なのでf′(0)={3*n}。", 3, n, 3*n*n),
                HighNumber(1, "derivative-product", $"f(x)=(x²+{n})(x+2)のとき、f′(1)は？", n+7,
                    $"積の微分によりf′(x)=2x(x+2)+(x²+{n})。x=1で2×3+{n+1}={n+7}。", n+1, 6, 3*(n+1)),

                HighRatio(2, "derivative-quotient", $"f(x)=x/(x+{n})のとき、f′(1)は？", n, (n+1)*(n+1),
                    $"商の微分よりf′(x)=((x+{n})-x)/(x+{n})²。分子は{n}なのでf′(1)={n}/{(n+1)*(n+1)}。", (1,n+1), (1,(n+1)*(n+1)), (-n,(n+1)*(n+1))),
                HighRatio(2, "derivative-root", $"f(x)=√(3x+1)とする。3a+1={n*n}のとき、f′(a)は？", 3, 2*n,
                    $"平方根の微分と合成関数の微分からf′(x)=3/(2√(3x+1))。√(3a+1)={n}を入れて{HighFraction(3,2*n)}。", (1,2*n), (3,n), (3,2*n*n)),

                HighNumber(3, "derivative-sine", $"xはラジアンとする。f(x)=sin({n}x)+2cos xのとき、f′(0)は？", n,
                    $"f′(x)={n}cos({n}x)-2sin x。cos 0=1、sin 0=0よりf′(0)={n}。", -n, 0, n+2),
                HighNumber(3, "second-derivative-cosine", $"xはラジアンとする。f(x)=cos({n}x)のとき、第2次導関数の値f″(0)は？", -n*n,
                    $"1回微分して-{n}sin({n}x)、もう1回で-{n*n}cos({n}x)。x=0で-{n*n}。", n*n, -n, 0),

                HighNumber(4, "exponential-tangent", $"eは自然対数の底とする。曲線y=eの({n}x)乗のx=0での接線の傾きは？", n,
                    $"指数関数を微分すると元の関数に指数の微分{n}がかかる。x=0でeの0乗は1なので傾きは{n}。", 1, 0, n+1),
                HighRatio(4, "natural-log-derivative", $"f(x)=ln(x²+{n})とする。lnは自然対数。f′(1)は？", 2, n+1,
                    $"自然対数の中身を微分し、元の中身で割る。f′(x)=2x/(x²+{n})だからf′(1)={HighFraction(2,n+1)}。", (1,n+1), (2,n), (n+1,2)),

                HighNumber(5, "logarithmic-minimum", $"lnは自然対数とする。x>0でf(x)=x-{n}ln xが最小になるxは？", n,
                    $"f′(x)=1-{n}/x=(x-{n})/x。x={n}を境に負から正に変わるので、ここで最小になる。", n+1, n*n, 1),
                HighNumber(5, "harmonic-acceleration", $"時刻t秒での位置がs(t)=2cos({n}t) mの運動を考える。角はラジアン。t=0での加速度は何m/s²？", -2*n*n,
                    $"位置を2回微分する。速度は-{2*n}sin({n}t)、加速度は-{2*n*n}cos({n}t)。t=0で-{2*n*n}m/s²。", 2*n*n, -2*n, 0)
            })
        ]);
        add("math", "chart", 12, "integration-applications", "高校3年 積分法・面積・体積", HighMathematicsSource,
        [
            .. samples.SelectMany(n => new[]
            {
                HighNumber(1, "primitive-initial-value", $"F′(x)={3*n}x²+2、F(0)=5のとき、F(1)は？", n+7,
                    $"積分してF(x)={n}x³+2x+C。F(0)=5よりC=5。F(1)={n}+2+5={n+7}。", n+2, 3*n+2, n+5),
                HighRatio(1, "reciprocal-square-integral", $"1/x²をx=1からx={n}まで積分した値は？", n-1, n,
                    $"原始関数は-1/x。上端と下端の差をとって-1/{n}-(-1)={n-1}/{n}。", (1,n), (1-n,n), (n+1,n)),

                HighNumber(2, "substitute-root", $"√(x+1)をx=0からx={n*n-1}まで積分した値をIとする。3Iは？", 2*(n*n*n-1),
                    $"u=√(x+1)とおくとdx=2u du。uは1から{n}まで動く。2u²を積分してI=2({n}³-1)/3。よって3I={2*(n*n*n-1)}。", 2*n*n*n, n*n*n-1, 2*(n*n-1)),
                HighNumber(2, "substitute-trig", $"xはラジアンとする。{2*n}sin x cos xをx=0からx=π/2まで積分した値は？", n,
                    $"u=sin xとおくとdu=cos x dx。uは0から1まで動くので{2*n}uの積分は{n}×1²-{n}×0²={n}。", 2*n, 0, -n),

                HighNumber(3, "parts-sine", $"xはラジアンとする。{n}x sin xをx=0からx=πまで積分した値がkπである。kは？", n,
                    $"部分積分で原始関数は-{n}x cos x+{n}sin x。πを代入すると{n}π、0では0。差をとるとk={n}。", -n, 2*n, 0),
                HighNumber(3, "parts-logarithm", $"eは自然対数の底、lnは自然対数とする。{n}ln xをx=1からx=eまで積分した値は？", n,
                    $"部分積分で原始関数は{n}(x ln x-x)。上端で0、下端で-{n}。差は0-(-{n})={n}。", -n, 0, 2*n),

                HighNumber(4, "sine-area", $"0≦x≦2πで曲線y={n}sin xとx軸で囲まれる2つの部分の面積の合計は？　角はラジアンとする。", 4*n,
                    $"0からπまでの積分は-{n}cos xの端での差で{2*n}。下側の面積も同じなので合計{4*n}。", 0, 2*n, -2*n),
                HighNumber(4, "integral-absolute-value", $"曲線y=|x-{n}|とx軸、直線x=0、x={3*n}で囲まれる面積をSとする。2Sは？", 5*n*n,
                    $"x={n}で折れ曲がる。左の三角形は底辺と高さが{n}、右は両方{2*n}。面積の2倍は{n}²+{2*n}²={5*n*n}。", 3*n*n, 9*n*n, 5*n),

                HighNumber(5, "disk-volume", $"y=√xとx軸と直線x={2*n}で囲まれた部分をx軸のまわりに1回転させる。体積をkπとするとkは？", 2*n*n,
                    $"断面は半径√xの円で面積はπx。0から{2*n}まで積分するとπ×{2*n}²÷2={2*n*n}π。", 4*n*n, 2*n, n*n),
                HighNumber(5, "washer-volume", $"0≦x≦3、x≦y≦{n}x の領域をx軸のまわりに1回転させる。体積はπの何倍？", 9*(n*n-1),
                    $"外半径は{n}x、内半径はx。断面積をπで割ると({n}²-1)x²。0から3までの積分は{n*n-1}×27÷3={9*(n*n-1)}。", 9*(n-1), 9*n*n, 27*(n*n-1))
            })
        ]);
        add("math", "shape", 12, "vectors-complex-curves", "高校3年 ベクトル・複素数平面と平面曲線", HighMathematicsSource,
        [
            .. samples.SelectMany(n => new[]
            {
                HighNumber(1, "vector-linear-combination", $"ベクトルa=({n},2)、b=(1,3)とする。3a-2bの第1成分は？", 3*n-2,
                    $"同じ位置の成分に注目する。第1成分は3×{n}-2×1={3*n-2}。", 3*n+2, n-1, 0),
                HighNumber(1, "vector-parallel", $"ベクトル(2,{n})と(6,k)が平行である。kは？", 3*n,
                    $"第1成分は2から6へ3倍。平行な2つのベクトルでは全成分が同じ倍率なのでk={n}×3={3*n}。", n+4, 6*n, -3*n),

                HighNumber(2, "vector-dot", $"ベクトルa=({n},-2)とb=(4,3)の内積は？", 4*n-6,
                    $"対応する成分の積を足す。{n}×4+(-2)×3={4*n}-6={4*n-6}。", 4*n+6, 3*n-8, 4*n),
                HighNumber(2, "vector-orthogonal", $"ベクトル(3,{n})と(k,-6)が垂直になるとき、kは？", 2*n,
                    $"垂直なら内積は0。3k-6×{n}=0なので、3k={6*n}。3で割ってk={2*n}。", -2*n, 6*n, n),

                HighNumber(3, "space-vector-length", $"空間内の2点P(1,2,3)、Q({1+n},{2+2*n},{3+2*n})の距離は？", 3*n,
                    $"差のベクトルは({n},{2*n},{2*n})。長さは各成分の2乗和の平方根で√{9*n*n}={3*n}。", 5*n, 9*n*n, 2*n),
                HighNumber(3, "normal-vector-plane", $"点(1,0,{n})を通り、法線ベクトルが(2,1,3)の平面を2x+y+3z=dと表す。dは？", 2+3*n,
                    $"法線ベクトルの成分が平面の式の係数になる。通る点の座標を代入してd=2×1+0+3×{n}={2+3*n}。", 3*n, 2+n, -2-3*n),

                HighNumber(4, "complex-plane-rotation", $"iは虚数単位。複素数{n}+2iを表す点を原点のまわりに反時計回りに90度回す。移った点の虚部は？", n,
                    $"反時計回りの90度回転はiをかける操作。i({n}+2i)=-2+{n}iなので虚部は{n}。", -n, -2, 0),
                HighNumber(4, "complex-plane-distance", $"iは虚数単位。複素数平面上で1+iと{1+3*n}+{1+4*n}iの表す2点の距離は？", 5*n,
                    $"差は{3*n}+{4*n}i。差の絶対値は√({3*n}²+{4*n}²)={5*n}。", 7*n, 25*n*n, n),

                HighNumber(5, "parabola-focus", $"放物線y²={4*n}xの焦点のx座標は？", n,
                    $"標準形y²=4pxの焦点は(p,0)。4p={4*n}なのでp={n}。", 4*n, 2*n, -n),
                HighNumber(5, "ellipse-foci", $"楕円x²/{25*n*n}+y²/{16*n*n}=1の2つの焦点の間の距離は？", 6*n,
                    $"長半径は{5*n}、短半径は{4*n}。中心から焦点までは√({25*n*n}-{16*n*n})={3*n}。焦点間はその2倍の{6*n}。", 3*n, 10*n, 2*n)
            })
        ]);
    }
}
