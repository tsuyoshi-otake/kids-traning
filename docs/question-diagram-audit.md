# 全学年・全教科の図解点検（Issue #142）

小1から高3までの全198単元を対象に、出題時に必要な図と、答え合わせで見せる図を分けて点検した。固定問題は全件を出題し、生成問題は各単元の難易度1〜5で各300回ずつ抽出した。問題文、出題形式、既存の図・表・操作教材と解説の有無を照合し、図を足すかどうかは問題形式ごとに判断した。

## 図を出すタイミング

- **出題時**　文章から位置・長さ・量・時間・図形の関係を読み取る問題で、与えられた条件を図にする。求める値は空欄や「？」で残す。読み上げ用の説明にも答えを入れない。
- **解説・復習**　同じ図に区切り、補助線、数え方、結果を加える。出来事の順序や指示語、英語の位置関係など、図から直接答えを読める問題は解説で初めて関係を示す。
- **例題**　実際の問題と異なる例に、その例の数値を使った図を付ける。たとえば小2の4cmから11cmの問題には、3cmから8cmの例を使う。
- **九九**　通常の3×5では、いちご3個を載せた皿を5枚示し、解説に「3＋3＋3＋3＋3＝15」「3×5＝15」を加える。100問とっくんでは既存のヒント・答え表示・振り返りのタイミングに合わせ、最初は自力で答えられるようにした。
- **国語の場面**　小1〜小3の読解全197話と気持ちを考える語彙6問、小4〜高3の固定問題124問で、問いと解説にそれぞれ場面を描いた。場所を問うときは出題時に背景を伏せ、解説で場所が分かる絵にする。時間の順にたどるコマは矢印でつなぐ。複数人の発言や二つの条件を比べるときは横に並べる。
- **図を足さない場合**　単位名の選択、語句の暗記、キー入力など、図で条件を整理する必要がない場合や、既存の図表・操作教材で条件を読み取れる場合は、重ねて表示しない。

## 教科ごとの内訳

| 教科区分 | 単元 | 固定問題 | 出題に追加 | 解説のみ追加 | 生成回数 | うち出題に追加 | 例 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| 算数・数学 | 73 | 1,198 | 168 | 0 | 60,000 | 8,273 | ものさし、かさ、九九、時計、文章題、角度、座標、積分 |
| 国語 | 35 | 652 | 141 | 9 | 27,000 | 7,535 | 物語の場面、登場人物の動作、数え方、仲間分け、文節と修飾関係、出来事の順序、古文、漢文 |
| 理科 | 34 | 1,001 | 125 | 22 | 1,500 | 537 | かげ、振り子、発芽、てこ、反射、回路、月、地層、年周視差 |
| 社会 | 24 | 675 | 52 | 17 | 1,500 | 463 | 地図、経度、土地利用、人口、流通、年表、三権分立 |
| 英語 | 13 | 460 | 0 | 2 | 1,500 | 0 | 位置関係の読み取り |
| 総合 | 10 | 293 | 5 | 0 | 1,500 | 0 | 時刻表 |
| 技術・情報 | 6 | 193 | 5 | 0 | 0 | 0 | 寸法、目盛りによる見え方の違い |
| キーボード | 3 | 0 | 0 | 0 | 4,500 | 0 | 入力課題を確認 |
| **計** | **198** | **4,472** | **496** | **50** | **97,500** | **16,808** | |

固定問題133単元のうち、図を追加したのは計546問。出題に追加した496問には、以前の版ですでに解説に図があった36問を含む。残り50問は解説のみ。生成問題65単元は同じ問題の再出題を含む回数で集計した。小1〜小3のものさし、かさ、九九、読解などは生成問題に含まれる。場面図327問の内訳は上の集計と重複する。

## 再検査

通常版と練習専用版をそれぞれ生成し、両方に同じ出題検査を実行する。[出題検査](../tests/KidsTraining.ArchitectureTests/GeneratedQuestionAudit.mjs)から[図解検査](../tests/KidsTraining.ArchitectureTests/QuestionDiagramAudit.mjs)を呼ぶ。図解検査は専用の乱数列（シード42）で固定問題の全件と生成問題を検査する。出題検査全体の件数とは別集計で、両者は重複する。

```powershell
foreach ($mode in 'full', 'drill-only') {
    $html = Join-Path $HOME "tmp/kids-training-$mode-$(New-Guid).html"
    dotnet run --project tools/KidsTraining.RuntimeExport -c Release -- . $html --mode $mode
    if ($LASTEXITCODE) { throw "Export failed for $mode" }
    node tests/KidsTraining.ArchitectureTests/GeneratedQuestionAudit.mjs $html 300 42
    if ($LASTEXITCODE) { throw "Audit failed for $mode" }
    Remove-Item -LiteralPath $html
}
```

| Verify | Expect |
| --- | --- |
| 各版で `node tests/KidsTraining.ArchitectureTests/GeneratedQuestionAudit.mjs $html 300 42` | 各297,000回の出題検査に合格。図解検査は上表の件数と一致し、対象の問題形式に図がある |
| 同じ検査の `verifyRuler` | 始点1〜5cm、長さ3〜9cmの全35通りで両端が目盛りと一致。4cmから11cmは解説で1cmずつ7区間を数える。旧形式の保存問題でも表示できる |
| 同じ検査のかさ・出題と解説の切り替え | 1L→dL、1L→mL、1dL→mLの容器は10等分し、1目盛りは順に1dL、100mL、10mL。正答を書き換えても出題図と代替テキストは不変。解説・復習で結果が出る |
| 同じ検査の `verifyMultiplication` と `verifySubjectDiagram` | 九九全81通りと100問とっくんで皿数と1皿の個数が一致。助数詞の個数、文節と修飾先、東西の経度差、発芽した種子の個数が問題文と一致 |
| 同じ検査の `verifyReadingScenes` と `auditDrillKuku` | 読解全197話を列挙し、語彙6問・固定124問とともに絵と見出しを検査。設問が変われば図を流用しない。九九の読み、段選択、答えの表示、音声の中断と再生、進捗の分離も検査 |
| `dotnet run --project tests/KidsTraining.ArchitectureTests/KidsTraining.ArchitectureTests.csproj -c Release -- .` | 39項目に合格 |

Chromeで代表例を幅320・390・1,100・1,120pxで確認した。当初の出題と解説から抽出したSVG 4,993枚で、文字領域の重なり・枠外へのはみ出しの検出は0件。国語の場面図を追加した後、両版それぞれで327問の出題図と解説図654枚の文字が枠内に収まることを確認した。全乱数の組合せや全画面の目視、Android実機での表示はこの検査の対象外。表の件数は教科別の単元カタログに限り、初回判定・単独ドリルの回帰検査は別に扱う。

## 次に図を追加するとき

[LearningDiagramScript.cs](../src/KidsTraining.App/Application/Learning/Markup/LearningDiagramScript.cs) の `problemDiagram` が出題図を選び、`workedDiagram` が解説・復習の図を選ぶ。選択肢と数値入力で同じ図を使う。学習履歴や採点のルールは変えない。

- 生成問題は出題側で `visual` または `interval` に与えられた条件を持たせる。復習を決める `subtype` は維持する。既存の `figureKind` には解説専用の図もあるため、出題には `isShape` を確認する。九九は既存の2因子を [MultiplicationDiagramScript.cs](../src/KidsTraining.App/Application/Learning/Markup/MultiplicationDiagramScript.cs) に渡し、通常問題・例題・とっくんで同じ描画を使う。
- 固定問題は `skill` に対応する描画処理を確認する。単位換算や一部の固定問題は問題文から値を取り出すため、文型を変えるときは図解検査に対応する例を含める。新しい形式では、解答前の図と解説の両方を検査する。
- 国語の場面図は、小1〜小3の読解なら [JapaneseQuestionPatch.cs](../src/KidsTraining.App/Application/Learning/Markup/JapaneseQuestionPatch.cs) の各本文の `scene`、それ以外なら [ReadingSceneCatalogScript.cs](../src/KidsTraining.App/Application/Learning/Markup/ReadingSceneCatalogScript.cs) の設問全文を編集する。[ReadingSceneScript.cs](../src/KidsTraining.App/Application/Learning/Markup/ReadingSceneScript.cs) は `quiz` と `review` を切り替え、各コマを背景・見出し・登場人物や物の順に受け取る。並列の比較には `parallel: true` を付ける。保存済みの問題にも本文と設問の一致で対応し、画像や採点結果を新たに保存しない。
