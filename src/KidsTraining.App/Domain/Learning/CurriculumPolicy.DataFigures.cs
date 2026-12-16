namespace KidsTraining.App.Domain.Learning;

internal sealed record CurriculumFigure(
    string Kind, string Title, string XLabel, string YLabel,
    IReadOnlyList<string> Labels, IReadOnlyList<double> Values,
    IReadOnlyList<string>? RowLabels = null,
    IReadOnlyList<IReadOnlyList<double>>? Table = null,
    string? RowHeading = null);

internal static partial class CurriculumPolicy
{
    private static void AddDataFigureQuestions(List<CurriculumUnit> units)
    {
        void Add(string id, params CurriculumQuestion[] questions)
        {
            var index = units.FindIndex(unit => unit.Id == id);
            if (index < 0) throw new InvalidOperationException($"Missing figure unit {id}");
            units[index] = units[index] with { Questions = units[index].Questions.Concat(questions).ToArray() };
        }
        var temperature = new CurriculumFigure("line", "ある日の気温", "時刻（時）", "気温（℃）", ["8", "10", "12", "14", "16"], [16, 20, 24, 22, 18]);
        var table = new CurriculumFigure("table", "学年と好きな遊び", "遊び", "人数（人）", ["おにごっこ", "なわとび"], [], ["3年", "4年"], [[12, 8], [9, 11]], RowHeading: "学年");
        Add("math.g4.relations-data",
            Q(4, "折れ線グラフを見て、8時から12時までに気温は何℃上がった？", "8℃", ["4℃", "24℃", "40℃"], "8時は16℃、12時は24℃。24−16=8℃。") with { Figure = temperature },
            Q(3, "二次元表を見て、なわとびが好きな3年生と4年生は合わせて何人？", "19人", ["20人", "21人", "40人"], "なわとびの列を足す。8+11=19人。") with { Figure = table },
            Q(3, "二次元表を見て、おにごっこが好きな人は2つの学年で合わせて何人？", "21人", ["12人", "19人", "20人"], "おにごっこの列をたてに読もう。3年生は12人、4年生は9人。12+9=21人だよ。") with { Figure = table },
            Q(4, "折れ線グラフを見て、12時から16時までに気温は何℃下がった？", "6℃", ["2℃", "4℃", "18℃"], "12時の点は24℃、16時の点は18℃。はじめの気温から終わりの気温を引くと24−18=6℃だよ。") with { Figure = temperature });
        var favorite = new CurriculumFigure("pie", "好きな運動（全体40人）", "運動", "割合（%）", ["水泳", "球技", "陸上", "その他"], [40, 30, 20, 10]);
        Add("math.g5.rate-statistics",
            Q(3, "円グラフを見て、水泳が好きな人は40人のうち何人？", "16人", ["10人", "24人", "40人"], "水泳は40%。40×0.4=16人。") with { Figure = favorite },
            Q(4, "帯グラフを見て、球技と陸上が好きな人の割合の合計は？", "50%", ["10%", "30%", "70%"], "球技30%と陸上20%を足して50%。") with { Figure = favorite with { Kind = "band" } },
            Q(3, "円グラフを見て、球技が好きな人は40人のうち何人？", "12人", ["8人", "16人", "30人"], "球技は全体の30%。40人の10%は4人なので、30%はその3倍で12人だよ。") with { Figure = favorite },
            Q(4, "帯グラフを見て、水泳と陸上が好きな人を合わせると全体の何%？", "60%", ["20%", "40%", "90%"], "水泳は40%、陸上は20%。間にある球技を入れずに、40+20=60%だよ。") with { Figure = favorite with { Kind = "band" } });
        var frequency = new CurriculumFigure("bar", "読書時間の度数分布", "時間（分、以上〜未満）", "人数（人）", ["0〜10", "10〜20", "20〜30", "30〜40"], [2, 6, 8, 4]);
        Add("math.g6.ratio-data",
            Q(3, "度数分布のグラフを見て、読書時間が20分以上の人は合わせて何人？", "12人", ["8人", "10人", "20人"], "20〜30分の8人と30〜40分の4人を足して12人。") with { Figure = frequency },
            Q(4, "度数分布のグラフを見て、10分以上20分未満の人は全体の何%？", "30%", ["20%", "40%", "60%"], "全体は2+6+8+4=20人。6÷20×100=30%。") with { Figure = frequency },
            Q(3, "度数分布のグラフを見て、読書時間が20分未満の人は合わせて何人？", "8人", ["2人", "6人", "12人"], "20分ちょうどは入れないよ。10分未満の2人と10分以上20分未満の6人を足すと8人だよ。") with { Figure = frequency },
            Q(4, "度数分布のグラフを見て、読書時間が20分以上30分未満の人は全体の何%？", "40%", ["8%", "30%", "60%"], "棒の高さから、この組は8人。全体は2+6+8+4=20人だから、8÷20=0.4。百分率で40%だよ。") with { Figure = frequency });
        var proportion = new CurriculumFigure("line", "比例のグラフ", "x", "y", ["-2", "-1", "0", "1", "2"], [-6, -3, 0, 3, 6]);
        var fallingProportion = proportion with { Values = [4, 2, 0, -2, -4] };
        Add("math.g7.proportion-functions",
            Q(1, "比例のグラフを見て、x=2のときのyは？", "6", ["2", "3", "-6"], "横軸の2から上へたどると、グラフの点のyは6。") with { Figure = proportion },
            Q(5, "比例のグラフを見て、比例定数を求めよう。", "3", ["-3", "6", "1/3"], "点(2,6)からy÷x=6÷2=3。") with { Figure = proportion },
            Q(1, "右下がりの比例のグラフで、x=2の点のy座標は？", "-4", ["4", "-2", "2"], "x軸の2から下へたどり、直線上の点から左に進むとy軸の-4に着く。") with { Figure = fallingProportion },
            Q(5, "右下がりの直線が表す比例の式y=axで、aは？", "-2", ["2", "-4", "-1/2"], "点(2,-4)を使うと、比例定数はy÷x=(-4)÷2=-2。") with { Figure = fallingProportion });
        var linear = new CurriculumFigure("line", "一次関数のグラフ", "x", "y", ["0", "1", "2", "3", "4"], [1, 3, 5, 7, 9]);
        var fallingLine = linear with { Values = [5, 4, 3, 2, 1] };
        Add("math.g8.linear-functions",
            Q(1, "一次関数のグラフを見て、y軸との交点のy座標は？", "1", ["0", "2", "3"], "x=0のときy=1なので、y軸との交点のy座標は1。") with { Figure = linear },
            Q(3, "一次関数のグラフを見て、xが1から3へ増えるときのyの増加量は？", "4", ["2", "7", "10"], "x=1でy=3、x=3でy=7。7−3=4。") with { Figure = linear },
            Q(1, "グラフから、この一次関数の切片を読み取ろう。", "5", ["-1", "0", "4"], "切片は直線とy軸が交わる点のy座標。x=0でy=5。") with { Figure = fallingLine },
            Q(3, "右下がりの直線で、xが1から3まで増えるときのyの増加量は？", "-2", ["2", "-1", "4"], "x=1でy=4、x=3でy=2。終わりの値からはじめの値を引き、2−4=-2。") with { Figure = fallingLine });
        var box = new CurriculumFigure("box", "通学時間の箱ひげ図", "時間（分）", "", ["最小値", "第1四分位数", "中央値", "第3四分位数", "最大値"], [2, 4, 6, 9, 12]);
        var readingTime = box with { Title = "読書時間の箱ひげ図", Values = [2, 6, 10, 14, 18] };
        Add("math.g8.probability-distribution",
            Q(3, "箱ひげ図を見て、四分位範囲は何分？", "5分", ["3分", "6分", "10分"], "箱の右端9分から左端4分を引く。9−4=5分。") with { Figure = box },
            Q(5, "箱ひげ図を見て、通学時間の範囲は何分？", "10分", ["5分", "6分", "12分"], "最大値12分から最小値2分を引く。12−2=10分。") with { Figure = box },
            Q(3, "読書時間の箱ひげ図で、四分位範囲は何分？", "8分", ["4分", "10分", "16分"], "箱の左端は6分、右端は14分。第3四分位数から第1四分位数を引くと14−6=8分。") with { Figure = readingTime },
            Q(5, "読書時間の資料の範囲を箱ひげ図から求めると何分？", "16分", ["8分", "10分", "18分"], "ひげの両端を読む。最大値18分と最小値2分の差は18−2=16分。") with { Figure = readingTime });
        var quadratic = new CurriculumFigure("quadratic", "関数y=ax²のグラフ", "x", "y", ["-3", "-2", "-1", "0", "1", "2", "3"], [9, 4, 1, 0, 1, 4, 9]);
        var shallowParabola = quadratic with { Values = [4.5, 2, 0.5, 0, 0.5, 2, 4.5] };
        Add("math.g9.quadratic-functions",
            Q(1, "放物線のグラフを見て、x=-2のときのyは？", "4", ["-4", "2", "-2"], "x=-2の点のy座標は4。負のxでもyは正になる。") with { Figure = quadratic },
            Q(3, "放物線のグラフを見て、xが1から3まで増えるときの変化の割合は？", "4", ["2", "8", "9"], "yは1から9へ増える。(9−1)÷(3−1)=4。") with { Figure = quadratic },
            Q(1, "放物線の左側で、x=-2の点のy座標はいくつ？", "2", ["-2", "0.5", "4"], "x軸の-2から上に進むと、放物線上の点はy=2の高さにある。") with { Figure = shallowParabola },
            Q(3, "このグラフで、x=1からx=3までの変化の割合を求めよう。", "2", ["0.5", "4", "4.5"], "yは0.5から4.5へ、xは1から3へ増える。変化の割合は(4.5−0.5)÷(3−1)=2。") with { Figure = shallowParabola });
    }
}
