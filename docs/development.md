# 開発ガイド

[README](../README.md) · [学習の進み方と操作](learning-guide.md) · [学年別の教材](curriculum-alignment.md)

Windows の PowerShell でリポジトリ直下から実行します。目的に合う行のツールを準備してください。

| 目的 | 必要なもの |
|---|---|
| 基本テストと教材の検査 | [global.json](../global.json) に合う .NET 9 SDK（9.0.315、`latestFeature`）と Node.js |
| Windows 版の起動・配布確認 | 上記に加えて Microsoft Edge WebView2 Runtime と WiX Toolset の `wix` コマンド |
| Android 版の作成 | .NET 9 SDK、JDK、Python 3、Android SDK の Platforms と Build Tools。Gradle は不要 |

## テスト

```powershell
dotnet run --project tests/KidsTraining.ArchitectureTests/KidsTraining.ArchitectureTests.csproj -c Release -- .
```

[テストの入口](../tests/KidsTraining.ArchitectureTests/Program.cs)は依存方向、学習画面の生成、出題、状態の保存と復元などを検証します。末尾の `.` はリポジトリのルートです。成功すると `Architecture tests passed` と件数が表示されます。

### 教材を変更したとき

[RuntimeExport](../tools/KidsTraining.RuntimeExport/Program.cs) で通常版と練習専用版を生成し、[出題検査](../tests/KidsTraining.ArchitectureTests/GeneratedQuestionAudit.mjs)を両方に実行します。最後の2引数は単元・段階ごとのサンプル数と乱数のシードです。

```powershell
$out = Join-Path $HOME "tmp/kids-training-$(New-Guid)"
foreach ($mode in 'full', 'drill-only') {
    $html = Join-Path $out "$mode.html"
    dotnet run --project tools/KidsTraining.RuntimeExport -c Release -- . $html --mode $mode
    if ($LASTEXITCODE) { throw "Export failed ($mode)" }
    node tests/KidsTraining.ArchitectureTests/GeneratedQuestionAudit.mjs $html 300 42
    if ($LASTEXITCODE) { throw "Audit failed ($mode)" }
}
```

両方で `generated-question audit passed` と表示されることを確認します。生成した HTML は検査用です。確認後は今回作った `$out` のディレクトリを削除できます。

| 変更箇所 | 対応する検査 |
|---|---|
| 学習計画・追加教材の読み | [StudyPlanningAudit](../tests/KidsTraining.ArchitectureTests/StudyPlanningAudit.mjs) |
| 共通のふりがな辞書・例題（全種類の例と、出す条件） | [IntroLessonAudit](../tests/KidsTraining.ArchitectureTests/IntroLessonAudit.mjs)、[FoundationAudit](../tests/KidsTraining.ArchitectureTests/FoundationAudit.mjs) |
| 小1〜小3の計算の範囲、3つの数の式の「やりかた」 | [ElementaryDifficultyAudit](../tests/KidsTraining.ArchitectureTests/ElementaryDifficultyAudit.mjs) |
| 小1の「ひだり」「みぎ」と「なんばんめ」 | [LeftRightAudit](../tests/KidsTraining.ArchitectureTests/LeftRightAudit.mjs) |
| 文字・漢字・九九を3つずつ出す順番 | [MemoryPacingAudit](../tests/KidsTraining.ArchitectureTests/MemoryPacingAudit.mjs) |
| 小3〜高3の固定問題の選択肢（見た目だけで正解を選べないか） | [ChoiceCueAudit](../tests/KidsTraining.ArchitectureTests/ChoiceCueAudit.mjs) |
| 単元別練習・短いとっくん | [UnitPracticeAudit](../tests/KidsTraining.ArchitectureTests/UnitPracticeAudit.mjs)、[DrillPracticeAudit](../tests/KidsTraining.ArchitectureTests/DrillPracticeAudit.mjs) |
| 難易度の調整・手が止まったときの手助け | [LearningEdgeAudit](../tests/KidsTraining.ArchitectureTests/LearningEdgeAudit.mjs) |
| ホームのおすすめ・再開、保護者画面の切り替え | [DrillHomeAudit](../tests/KidsTraining.ArchitectureTests/DrillHomeAudit.mjs)、[ParentDashboardAudit](../tests/KidsTraining.ArchitectureTests/ParentDashboardAudit.mjs) |
| 中断・再開、保存とリセットの失敗時の復旧 | [SessionRecoveryAudit](../tests/KidsTraining.ArchitectureTests/SessionRecoveryAudit.mjs)、[LearningSaveAudit](../tests/KidsTraining.ArchitectureTests/LearningSaveAudit.mjs)、[LearningResetAudit](../tests/KidsTraining.ArchitectureTests/LearningResetAudit.mjs) |

これらは出題検査から呼び出されます。読みの未注釈が0件でも、文脈に合った読みや、読み問題の答えを隠せているかは別に確認します。

[学習画面の更新処理](../kids-training/app/learning-app.dc.html)で保存や音声の同期順を決めます。描画側は更新ごとに状態オブジェクトを置き換え、`componentDidUpdate` に前回のプロパティだけを渡します。前回の状態は学習画面側で保持します。プロフィールの値を直接書き換える箇所では、画面遷移の前後で保存と再起動を検査してください。

Windows の学習開始と更新の競合は、基本テストの [WindowsUpdateLifecycleTests](../tests/KidsTraining.ArchitectureTests/WindowsUpdateLifecycleTests.cs) で検査します。インストーラー起動前の中止と、起動を決定した後の二重起動防止を分けて確認できます。

## ビルド

| 目的 | コマンド | 出力 |
|---|---|---|
| Windows のテスト・発行・起動確認・MSI 検証 | `.\scripts\verify.ps1` | `artifacts\KidsTraining.msi` |
| Windows の MSI 作成のみ | `.\scripts\build-msi.ps1` | `artifacts\KidsTraining.msi` |
| Android の練習専用 APK 作成 | `.\scripts\build-android.ps1` | `artifacts\KidsTrainingDrill.apk` |

[verify.ps1](../scripts/verify.ps1) は [build-msi.ps1](../scripts/build-msi.ps1) を呼び出し、発行後の実行ファイルと自動起動の登録も検査します。MSI 作成時に `artifacts\publish\win-x64` を作り直します。

WiX のビルドと MSI 検証は警告が出ると失敗します（`-wx`）。自動更新後も同じ場所から起動できるように、通常・サイレント両方の処理順と、インストール先が現在のユーザーの `%LOCALAPPDATA%\KidsTraining` になることを、実際にインストールせずに検査します。

[build-android.ps1](../scripts/build-android.ps1) は Android SDK を `ANDROID_HOME`、`ANDROID_SDK_ROOT`、`%LOCALAPPDATA%\Android\Sdk` の順に探します。JDK のツールは PATH または `JAVA_HOME` から取得します。端末への上書きには `adb install -r artifacts\KidsTrainingDrill.apk` を使えます。

Java のコンパイルは `-Xlint:all -Werror` で警告を検出します。[MainActivity](../android/app/src/main/java/com/kidstraining/drill/MainActivity.java) の全画面表示は API 30、戻る操作は API 33 で実装を切り替えます。非推奨警告の例外は旧端末の互換処理と、音声合成で実装が必須の `onError(String)` に限定しています。

**Android の署名鍵**　`android/debug.keystore` がないと新しい鍵を生成します。既存版の更新用 APK には前回の鍵を使い、`apksigner verify --print-certs` で前版と証明書を照合します。鍵や生成済みの `android/app/src/main/assets/` は Git 管理外です。

### リリース時の確認

1. [KidsTraining.App.csproj](../src/KidsTraining.App/KidsTraining.App.csproj) の `<Version>` を更新します。Android の `versionCode` は `major × 10000 + minor × 100 + patch` で、minor と patch はそれぞれ100未満です。
2. 同じコミットから両版をビルドします。Git の情報を含まないアーカイブでは `SourceRevisionId` に元のコミット SHA を設定します。配布版には個人用の `KT_EXPORT_PROFILE_NAME` や `KT_EXPORT_PIN` を渡しません。
3. GitHub Releases のタグを `v<Version>` に合わせ、`KidsTraining.msi` と `KidsTrainingDrill.apk` を添付します。Windows の自動更新は公開された最新の正式版からこの名前の MSI を探します。
4. 公開後に両ファイルをダウンロードし、`Get-FileHash -Algorithm SHA256` で手元の配布物と照合します。

## コードの入口

Windows 版は [Program.cs](../src/KidsTraining.App/Program.cs) で各処理を組み立てます。WinForms と Infrastructure は Application が定めた処理やインターフェースを使い、Application は Domain の学習ルールを使います。

| 目的 | 読み始める場所 |
|---|---|
| 学年・単元の順序、習熟度、復習間隔 | [CurriculumPolicy](../src/KidsTraining.App/Domain/Learning/CurriculumPolicy.cs)、[SkillEvidence](../src/KidsTraining.App/Domain/Learning/SkillEvidence.cs)、[ReviewSchedule](../src/KidsTraining.App/Domain/Learning/ReviewSchedule.cs) |
| 固定問題の前半・後半の区分 | [CurriculumPolicy.LateHalf](../src/KidsTraining.App/Domain/Learning/CurriculumPolicy.LateHalf.cs)。後半の問題文の一部を表に書き、書かない問題は前半になる。問題文を変えて一致しなくなると、教材の生成に失敗する |
| 次の1問の難しさ、止まったときの手助け | [LearningStepScript](../src/KidsTraining.App/Application/Learning/Markup/LearningStepScript.cs)、[StallHelpScript](../src/KidsTraining.App/Application/Learning/Markup/StallHelpScript.cs)、[StallHintScript](../src/KidsTraining.App/Application/Learning/Markup/StallHintScript.cs) |
| 続けて間違えたときに進む土台の問題 | [SkillBasisScript](../src/KidsTraining.App/Application/Learning/Markup/SkillBasisScript.cs) の表。表と実際の出題が合うかは [SkillSupportAudit](../tests/KidsTraining.ArchitectureTests/SkillSupportAudit.mjs) が確かめる |
| 「きほん」の2択 | 出す条件は [FoundationScript](../src/KidsTraining.App/Application/Learning/Markup/FoundationScript.cs)、中身の選び方は [SkillCheckScript](../src/KidsTraining.App/Application/Learning/Markup/SkillCheckScript.cs)。文は `EarlyNumberCheckScript`・`EarlyMeasureCheckScript`・`EarlyWordCheckScript`（小1〜3）、`PrimaryUpperCheckScript`（小4〜6）、`SecondaryCheckScript`（中学・高校）に書く |
| 文字・漢字・九九を3つずつ出す決まり | [MemoryPacingScript](../src/KidsTraining.App/Application/Learning/Markup/MemoryPacingScript.cs)。間違えたものをいつ「覚えた」とするかは [PracticeReviewScript](../src/KidsTraining.App/Application/Learning/Markup/PracticeReviewScript.cs) が決める |
| 「やりかた」（例題）を出す条件と中身 | 条件は [IntroLessonPatch](../src/KidsTraining.App/Application/Learning/Markup/IntroLessonPatch.cs)、例の選び方は [IntroLessonExamples](../src/KidsTraining.App/Application/Learning/Markup/IntroLessonExamples.cs)、手書きの例は [IntroLessonPrimaryExamples](../src/KidsTraining.App/Application/Learning/Markup/IntroLessonPrimaryExamples.cs) |
| 教材の HTML・表示・入力処理 | [テンプレート](../kids-training/index.template.html)、[学習画面](../kids-training/app/learning-app.dc.html)、[教材のソース](../kids-training/) |
| 画面の生成と置換順 | [LearningPageBuilder](../src/KidsTraining.App/Application/Learning/LearningPageBuilder.cs)、[LearningMarkupPatcher](../src/KidsTraining.App/Application/Learning/Markup/LearningMarkupPatcher.cs) |
| Windows の常駐・全画面・保護者機能 | [WinForms](../src/KidsTraining.App/Presentation/WinForms/)、[保護者画面のサーバー](../src/KidsTraining.App/Infrastructure/ParentControl/ParentControlServer.cs) |
| Android の画面・起動 | [MobileDrillOnlyPatch](../tools/KidsTraining.RuntimeExport/MobileDrillOnlyPatch.cs)、[MainActivity](../android/app/src/main/java/com/kidstraining/drill/MainActivity.java)、[AutoLaunchService](../android/app/src/main/java/com/kidstraining/drill/AutoLaunchService.java) |

教材は両版で同じ生成処理を使い、Android 版は最後に通常学習の入口を隠してスマートフォン用の表示を適用します。テンプレートの置換位置には改行を含むため、[.gitattributes](../.gitattributes) の LF 指定を維持します。必須の置換位置が消えたり重複したりすると生成に失敗します。

Windows 版の `KidsTraining.App.exe` は引数なしで通知領域に常駐します。`--training` は学習を直接開始し、`--auto-training` はサインイン時の常駐と学習開始に使います。ロック解除・再接続時の処理は [SessionTrainingLaunch](../src/KidsTraining.App/Presentation/WinForms/SessionTrainingLaunch.cs) にあります。

### 設定・学習記録

Windows 版の保存先は `%LOCALAPPDATA%\KidsTraining` 配下です。保護者設定は `parent-settings.json`、WebView2 のデータは `WebView2UserData` にあります。教材は端末内のファイルを仮想ホスト `learning.kidstraining.local` で開きます。

| 保存する内容 | 主な localStorage キー |
|---|---|
| プロフィール・設定・消音 | `kt_profiles_v1`、`kt_settings_v1`、`kt_muted_v1` |
| 通常学習の中断位置・履歴 | `kt_session_checkpoint_v1`、`kt_learning_history_v1` |
| とっくんの進捗・完了記録 | `kt_drill_v1`、`kt_drill_log_v1` |
| 単元別復習・学習者ごとの計画 | `kt_unit_review_v1`、`kt_study_plan_v1_*` |

旧 `file://` からの移行対象はプロフィール・設定・消音・中断位置の4項目です。新しい保存先に同じキーがあれば上書きしません。通常学習の中断データは開始時の出題数と合格点を保持します。保護者向けの履歴 JSON は[保存仕様](learning-history-storage.md)に従って検証します。

### 教材の資料

[カリキュラム対応表](curriculum-alignment.md) · [図表](data-figure-content.md) · [そろばん](soroban-content.md) · [中学国語](middle-japanese-content.md) · [ふりがなの検査](question-quality.md) · [設問の点検記録](question-content-audit.md)
