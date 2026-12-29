using System.Net;
using KidsTraining.App.Application.Learning;
using KidsTraining.App.Application.ParentControl;
using KidsTraining.App.Domain.ParentControl;

namespace KidsTraining.App.Infrastructure.ParentControl;

internal static class ParentControlPageRenderer
{
    public static string Build(IReadOnlyList<string> urls, bool trainingActive, LearningSessionSettings? learningSettings = null)
    {
        var urlItems = string.Join(
            "",
            urls.Select(static url => $"<li><code>{WebUtility.HtmlEncode(url)}</code></li>"));
        var initialStatus = trainingActive ? "起動中" : "停止中";
        var inactiveDisabled = trainingActive ? string.Empty : " disabled";
        var settings = learningSettings ?? LearningSessionSettings.Default;
        var gradeOptions = string.Join("\n            ", LearningSessionSettings.SchoolGrades.Select(grade =>
        {
            var selected = grade == settings.SchoolGrade ? " selected" : string.Empty;
            return $"<option value=\"{grade}\"{selected}>{LearningSessionSettings.FormatSchoolGrade(grade)}</option>";
        }));

        return $$"""
<!doctype html>
<html lang="ja">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Kids Training 保護者画面</title>
  <style>
    :root {
      color-scheme: light;
      font-family: system-ui, -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif;
      --page: #f5f7fb;
      --panel: #fff;
      --ink: #20242c;
      --muted: #4f5b70;
      --border: #d9e2f5;
      --primary: #4f6fb7;
      --primary-dark: #3f5d9e;
      --focus: #2458c6;
      --danger: #b42318;
      --space-1: 4px;
      --space-2: 8px;
      --space-3: 12px;
      --space-4: 16px;
      --space-6: 24px;
      --radius: 8px;
    }
    body { margin: 0; min-height: 100vh; background: #f5f7fb; color: #20242c; }
    main { width: min(920px, calc(100% - 32px)); margin: 0 auto; padding: 32px 0; }
    header { display: flex; justify-content: space-between; gap: 16px; align-items: flex-start; margin-bottom: 24px; }
    h1 { margin: 0; font-size: 28px; line-height: 1.25; }
    .status { border: 2px solid #d9e2f5; background: #fff; border-radius: 8px; padding: 10px 14px; font-weight: 800; white-space: nowrap; }
    .panel { background: #fff; border: 2px solid #d9e2f5; border-radius: 8px; padding: 20px; margin-bottom: 16px; }
    .actions { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 14px; }
    button { border: 0; border-radius: 8px; padding: 18px; font-size: 20px; font-weight: 900; cursor: pointer; color: #fff; min-height: 68px; }
    button:disabled { cursor: not-allowed; opacity: .55; }
    .start { background: #bd4e0a; }
    .return { background: #5d6677; }
    .pause { background: #287e4d; }
    .refresh { background: #4f6fb7; font-size: 16px; min-height: 48px; padding: 12px 16px; }
    .message { min-height: 26px; margin-top: 14px; font-weight: 700; color: #4f5b70; }
    .fields { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 12px; align-items: end; }
    h2 { margin: 0 0 var(--space-2); font-size: 20px; line-height: 1.4; }
    .settings-copy { margin: 0 0 var(--space-4); color: var(--muted); line-height: 1.65; text-wrap: pretty; }
    .learning-fields { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: var(--space-4); }
    .check-field > span { display: flex; gap: 10px; align-items: center; color: #20242c; font-size: 16px; }
    .check-field input { width: 22px; height: 22px; padding: 0; accent-color: var(--primary); }
    .field-help { color: #667085; font-size: 13px; font-weight: 600; line-height: 1.5; }
    .field-error { min-height: 22px; margin-top: var(--space-2); color: var(--danger); font-weight: 800; }
    .message:empty, .field-error:empty { display: none; }
    .save-settings { background: var(--primary); font-size: 17px; min-height: 48px; padding: 12px 16px; margin-top: var(--space-4); }
    input:focus-visible, button:focus-visible { outline: 3px solid var(--focus); outline-offset: 3px; }
    input[aria-invalid="true"] { border-color: var(--danger); }
    button { transition: background-color .2s ease, transform .2s ease, box-shadow .2s ease; }
    button:not(:disabled):hover { filter: brightness(.94); box-shadow: 0 4px 12px rgba(32, 36, 44, .16); transform: translateY(-1px); }
    button:not(:disabled):active { transform: translateY(1px) scale(.99); box-shadow: none; }
    label { display: grid; gap: 6px; font-size: 14px; font-weight: 800; color: #4f5b70; }
    input { height: 44px; border: 2px solid #d9e2f5; border-radius: 8px; padding: 0 12px; font: inherit; font-size: 20px; letter-spacing: 0; }
    .save { background: #5d59b3; font-size: 17px; min-height: 48px; padding: 12px 16px; margin-top: 14px; }
    .analysis { margin-top: 16px; line-height: 1.6; overflow-wrap: anywhere; }
    .analysis h3 { color: #225f50; margin: 0 0 6px; font-size: 18px; }
    .analysis p { margin: 0; }
    .analysis article { background: #eff8f3; margin-top: 12px; padding: 12px 16px; border-radius: var(--radius); }
    .analysis .week { background: #eff6ff; margin: 10px 0; }
    .analysis .next { background: #fff5dd; margin: 12px 0 18px; }
    .reset-actions { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 12px; margin-top: 14px; }
    .reset-history { background: #8b5a21; font-size: 17px; min-height: 54px; padding: 12px 16px; }
    .reset-full { background: #b42318; font-size: 17px; min-height: 54px; padding: 12px 16px; }
    ul { margin: 10px 0 0; padding-left: 22px; }
    li { margin: 8px 0; }
    code { background: #eef3ff; border: 1px solid #d9e2f5; border-radius: 6px; padding: 3px 6px; word-break: break-all; }
    @media (max-width: 640px) {
      main { width: min(100% - 20px, 920px); padding: 18px 0; }
      header { display: block; }
      .status { margin-top: 14px; display: inline-block; }
      .actions { grid-template-columns: 1fr; }
      .fields { grid-template-columns: 1fr; }
      .learning-fields { grid-template-columns: 1fr; }
      .reset-actions { grid-template-columns: 1fr; }
      h1 { font-size: 24px; }
      button { font-size: 18px; }
    }
    @media (prefers-reduced-motion: reduce) {
      *, *::before, *::after { scroll-behavior: auto !important; transition-duration: .01ms !important; }
    }
  </style>
</head>
<body>
  <main>
    <header>
      <div>
        <h1>Kids Training 保護者画面</h1>
      </div>
      <div class="status">学習画面: <span id="state">{{WebUtility.HtmlEncode(initialStatus)}}</span></div>
    </header>
    <section class="panel">
      <div class="actions">
        <button class="start" id="start" type="button">勉強を開始</button>
        <button class="pause" id="pause" type="button"{{inactiveDisabled}}>一時停止して戻る</button>
        <button class="return" id="return" type="button"{{inactiveDisabled}}>パソコンの画面に戻す</button>
      </div>
      <div class="message" id="message" aria-live="polite"></div>
    </section>
    <section class="panel" aria-labelledby="resetHeading">
      <h2 id="resetHeading">学習データのリセット</h2>
      <p class="settings-copy">操作には現在の保護者パスワードが必要です。学習画面が閉じているときは、次回起動時にリセットします。</p>
      <label for="resetPassword">いまのパスワード
        <input id="resetPassword" inputmode="numeric" autocomplete="current-password" maxlength="4" type="password" aria-describedby="resetMessage">
      </label>
      <div class="reset-actions">
        <button class="reset-history" id="resetHistory" type="button">履歴のみリセット<br><small>レベル・XP・星は維持</small></button>
        <button class="reset-full" id="resetFull" type="button">すべてリセット<br><small>レベル・XP・星も削除</small></button>
      </div>
      <div class="message" id="resetMessage" aria-live="polite"></div>
    </section>
    <section class="panel" aria-labelledby="exportHeading">
      <h2 id="exportHeading">学習の振り返りとデータの保存</h2>
      <p class="settings-copy">現在の保護者パスワードで学習データを取得します。自力で解けた割合や復習の手がかりを画面で見るか、問題・回答履歴・進行状態をJSONで保存できます。</p>
      <label for="exportPassword">現在のパスワード
        <input id="exportPassword" inputmode="numeric" autocomplete="current-password" maxlength="4" type="password" aria-describedby="exportMessage">
      </label>
      <button class="save-settings" id="showAnalysis" type="button" aria-controls="analysisPanel">週ごと・学年別の結果を見る</button>
      <button class="save" id="exportData" type="button">JSONをダウンロード</button>
      <div class="message" id="exportMessage" aria-live="polite"></div>
      <div id="analysisPanel" class="analysis" hidden>
        <div id="analysisResults"></div>
        <button class="refresh" id="hideAnalysis" type="button" style="margin-top:14px;">結果を閉じる</button>
      </div>
    </section>
    <section class="panel">
      <button class="refresh" id="refresh" type="button">状態を更新</button>
      <ul>{{urlItems}}</ul>
    </section>
    <section class="panel" aria-labelledby="learningSettingsHeading">
      <h2 id="learningSettingsHeading">1回の学習設定</h2>
      <p class="settings-copy">次に始める学習から使う出題数と合格点を設定します。</p>
      <div class="learning-fields">
        <label for="schoolGrade">登録している学校学年
          <select id="schoolGrade" required aria-describedby="schoolGradeHelp settingsError">
            {{gradeOptions}}
          </select>
          <small class="field-help" id="schoolGradeHelp">表示・記録用です。出題の上限にはなりません。</small>
        </label>
        <label class="check-field" for="preferSchoolGrade">
          <span><input id="preferSchoolGrade" type="checkbox"{{(settings.PreferSchoolGrade ? " checked" : string.Empty)}}>登録学年の単元を優先する</span>
          <small class="field-help" id="preferSchoolGradeHelp">ONでは登録学年以上から始めます。学年上限にはならず、OFFで低学年単元へ戻せます。</small>
        </label>
        <label for="questionCount">1回の出題数
          <input id="questionCount" type="number" inputmode="numeric" min="10" max="50" step="1" required aria-describedby="questionCountHelp settingsError" value="{{settings.QuestionCount}}">
          <small class="field-help" id="questionCountHelp">10〜50問</small>
        </label>
        <label for="passLine">合格点
          <input id="passLine" type="number" inputmode="numeric" min="1" max="{{settings.QuestionCount}}" step="1" required aria-describedby="passLineHelp settingsError" value="{{settings.PassLine}}">
          <small class="field-help" id="passLineHelp">1点以上、出題数以下</small>
        </label>
      </div>
      <button class="save-settings" id="saveLearningSettings" type="button">学習設定を保存</button>
      <div class="field-error" id="settingsError" role="alert"></div>
      <div class="message" id="settingsMessage" aria-live="polite"></div>
    </section>
    <section class="panel">
      <div class="fields">
        <label>いまのパスワード
          <input id="currentPassword" inputmode="numeric" autocomplete="current-password" maxlength="4" type="password">
        </label>
        <label>新しいパスワード
          <input id="newPassword" inputmode="numeric" autocomplete="new-password" maxlength="4" type="password">
        </label>
        <label>もう一度
          <input id="confirmPassword" inputmode="numeric" autocomplete="new-password" maxlength="4" type="password">
        </label>
      </div>
      <button class="save" id="savePassword" type="button">パスワードを変更</button>
      <div class="message" id="passwordMessage" aria-live="polite"></div>
    </section>
  </main>
  <script>
    const state = document.getElementById('state');
    const message = document.getElementById('message');
    const passwordMessage = document.getElementById('passwordMessage');
    const startButton = document.getElementById('start');
    const returnButton = document.getElementById('return');
    const pauseButton = document.getElementById('pause');
    const currentPassword = document.getElementById('currentPassword');
    const newPassword = document.getElementById('newPassword');
    const confirmPassword = document.getElementById('confirmPassword');
    const questionCount = document.getElementById('questionCount');
    const passLine = document.getElementById('passLine');
    const schoolGrade = document.getElementById('schoolGrade');
    const preferSchoolGrade = document.getElementById('preferSchoolGrade');
    const settingsError = document.getElementById('settingsError');
    const settingsMessage = document.getElementById('settingsMessage');
    const saveLearningSettingsButton = document.getElementById('saveLearningSettings');
    const resetPassword = document.getElementById('resetPassword');
    const resetMessage = document.getElementById('resetMessage');
    const exportPassword = document.getElementById('exportPassword');
    const exportMessage = document.getElementById('exportMessage');
    const exportButton = document.getElementById('exportData');
    const analysisButton = document.getElementById('showAnalysis');
    const analysisPanel = document.getElementById('analysisPanel');
    const analysisResults = document.getElementById('analysisResults');
    const historySummary = { {{ChoicePace.Eligible}}, {{ChoicePace.Method}}, {{ParentLearningAnalysis.Method}} };
    let analysisRevision = 0;
    const resetHistoryButton = document.getElementById('resetHistory');
    const resetFullButton = document.getElementById('resetFull');

    async function request(path, options) {
      const response = await fetch(path, options);
      const data = await response.json();
      if (!response.ok || !data.ok) {
        throw new Error(data.message || '操作に失敗しました');
      }
      return data;
    }

    async function refresh() {
      const data = await request('/api/status', { cache: 'no-store' });
      state.textContent = data.trainingActive ? '起動中' : '停止中';
      returnButton.disabled = !data.trainingActive;
      pauseButton.disabled = !data.trainingActive;
      questionCount.value = data.questionCount;
      passLine.value = data.passLine;
      schoolGrade.value = data.schoolGrade;
      preferSchoolGrade.checked = data.preferSchoolGrade === true;
      passLine.max = data.questionCount;
    }

    async function action(path, text) {
      const actionButton = path === '/api/start' ? startButton : path === '/api/pause' ? pauseButton : returnButton;
      const actionLabel = actionButton.textContent;
      const wasActive = !returnButton.disabled;
      let nextActive = wasActive;
      startButton.disabled = true;
      returnButton.disabled = true;
      pauseButton.disabled = true;
      actionButton.textContent = '処理中...';
      message.textContent = '処理中...';
      try {
        await request(path, { method: 'POST' });
        nextActive = path === '/api/start';
        message.textContent = text;
      } catch (error) {
        message.textContent = error.message || '操作に失敗しました';
      } finally {
        actionButton.textContent = actionLabel;
        startButton.disabled = false;
        try {
          await refresh();
        } catch {
          returnButton.disabled = !nextActive;
          pauseButton.disabled = !nextActive;
        }
      }
    }

    function showSettingsError(text, fieldId = '') {
      settingsError.textContent = text;
      const invalid = Boolean(text);
      questionCount.setAttribute('aria-invalid', String(invalid && fieldId === 'questionCount'));
      passLine.setAttribute('aria-invalid', String(invalid && fieldId === 'passLine'));
      schoolGrade.setAttribute('aria-invalid', String(invalid && fieldId === 'schoolGrade'));
      if (invalid && fieldId) {
        document.getElementById(fieldId)?.focus();
      }
    }

    function cleanLearningSettings() {
      const count = Number(questionCount.value);
      const pass = Number(passLine.value);
      const grade = Number(schoolGrade.value);
      passLine.max = Number.isInteger(count) ? String(count) : '30';
      if (!Number.isInteger(count) || count < 10 || count > 50) {
        return { error: '1回の出題数は10〜50問にしてください。', fieldId: 'questionCount' };
      }
      if (!Number.isInteger(pass) || pass < 1 || pass > count) {
        return { error: '合格点は1点以上、出題数以下にしてください。', fieldId: 'passLine' };
      }
      if (!Number.isInteger(grade) || grade < {{LearningSessionSettings.MinimumSchoolGrade}} || grade > {{LearningSessionSettings.MaximumSchoolGrade}}) {
        return { error: '学校学年は{{LearningSessionSettings.SchoolGradeRange}}の範囲で選んでください。', fieldId: 'schoolGrade' };
      }
      return { questionCount: count, passLine: pass, schoolGrade: grade, preferSchoolGrade: preferSchoolGrade.checked };
    }

    async function saveLearningSettings() {
      const values = cleanLearningSettings();
      settingsMessage.textContent = '';
      showSettingsError(values.error || '', values.fieldId || '');
      if (values.error) {
        return;
      }

      saveLearningSettingsButton.disabled = true;
      saveLearningSettingsButton.textContent = '保存中...';
      try {
        const data = await request('/api/settings', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify(values)
        });
        questionCount.value = data.questionCount;
        passLine.value = data.passLine;
        schoolGrade.value = data.schoolGrade;
        preferSchoolGrade.checked = data.preferSchoolGrade === true;
        passLine.max = data.questionCount;
        settingsMessage.textContent = data.message;
      } catch (error) {
        showSettingsError(error.message || '学習設定を保存できませんでした。');
      } finally {
        saveLearningSettingsButton.disabled = false;
        saveLearningSettingsButton.textContent = '学習設定を保存';
      }
    }

    function cleanPin(input) {
      input.value = input.value.replace(/\D/g, '').slice(0, 4);
    }

    [currentPassword, newPassword, confirmPassword].forEach(input => {
      input.addEventListener('input', () => cleanPin(input));
    });
    resetPassword.addEventListener('input', () => {
      cleanPin(resetPassword);
      resetPassword.setAttribute('aria-invalid', 'false');
      resetMessage.textContent = '';
    });
    exportPassword.addEventListener('input', () => {
      closeAnalysis();
      cleanPin(exportPassword);
      exportPassword.setAttribute('aria-invalid', 'false');
    });

    async function resetLearning(mode) {
      cleanPin(resetPassword);
      if (resetPassword.value.length !== 4) {
        resetPassword.setAttribute('aria-invalid', 'true');
        resetMessage.textContent = 'いまのパスワードを4桁で入力してください';
        resetPassword.focus();
        return;
      }
      const historyOnly = mode === 'history';
      const warning = historyOnly
        ? '習熟度・復習予定・クリア履歴をリセットします。レベル・XP・星は残します。続けますか？'
        : 'レベル・XP・星を含むすべての学習データをリセットします。この操作は取り消せません。続けますか？';
      if (!window.confirm(warning)) return;

      resetPassword.setAttribute('aria-invalid', 'false');
      resetHistoryButton.disabled = true;
      resetFullButton.disabled = true;
      resetMessage.textContent = '処理中...';
      try {
        const data = await request('/api/reset', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ currentPassword: resetPassword.value, mode })
        });
        resetMessage.textContent = data.message;
        resetPassword.value = '';
        closeAnalysis();
      } catch (error) {
        resetPassword.setAttribute('aria-invalid', 'true');
        resetMessage.textContent = error.message || 'リセットできませんでした';
      } finally {
        resetHistoryButton.disabled = false;
        resetFullButton.disabled = false;
      }
    }

    function closeAnalysis() {
      analysisRevision++;
      analysisResults.replaceChildren();
      analysisPanel.hidden = true;
      exportMessage.textContent = '';
    }

    function renderAnalysis(summary) {
      function append(parent, tag, value) {
        const node = document.createElement(tag);
        node.textContent = value;
        parent.appendChild(node);
      }
      const weekly = summary.weekly;
      append(analysisResults, 'h3', '週ごとの学習レポート');
      for (const week of weekly.weeks) {
        const article = document.createElement('article');
        article.className = 'week';
        append(article, 'h3', week.period);
        append(article, 'strong', week.score);
        append(article, 'p', week.time);
        analysisResults.appendChild(article);
      }
      append(analysisResults, 'strong', weekly.comparison);
      append(analysisResults, 'p', weekly.note);
      if (weekly.choicePace) {
        append(analysisResults, 'h3', '答えを選ぶペース');
        append(analysisResults, 'p', weekly.choicePace);
      }
      const next = document.createElement('article');
      next.className = 'next';
      append(next, 'h3', '来週のおすすめ');
      append(next, 'p', weekly.activity);
      analysisResults.appendChild(next);
      append(analysisResults, 'h3', '学年別の振り返り');
      append(analysisResults, 'strong', summary.headline);
      append(analysisResults, 'p', summary.detail);
      for (const row of summary.rows) {
        const article = document.createElement('article');
        append(article, 'h3', row.title);
        append(article, 'strong', row.reason);
        append(article, 'p', row.action);
        analysisResults.appendChild(article);
      }
      analysisPanel.hidden = false;
    }

    async function readLearningData(analysisOnly) {
      if (exportButton.disabled) return;
      closeAnalysis();
      const revision = analysisRevision;
      cleanPin(exportPassword);
      if (exportPassword.value.length !== 4) {
        exportPassword.setAttribute('aria-invalid', 'true');
        exportMessage.textContent = '現在のパスワードを4桁の数字で入力してください。';
        exportPassword.focus();
        return;
      }

      exportPassword.setAttribute('aria-invalid', 'false');
      exportPassword.disabled = true;
      exportButton.disabled = true;
      analysisButton.disabled = true;
      exportMessage.textContent = analysisOnly ? '集計しています…' : 'JSONを準備しています…';
      const failure = analysisOnly ? '学習結果を取得できませんでした。' : 'JSONの保存に失敗しました。';
      const controller = new AbortController();
      const timeout = setTimeout(() => controller.abort(), 30000);
      try {
        const response = await fetch('/api/export', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ currentPassword: exportPassword.value, recentOnly: analysisOnly }),
          cache: 'no-store',
          signal: controller.signal
        });
        if (!response.ok) {
          const data = await response.json().catch(() => ({}));
          if (revision === analysisRevision) exportPassword.setAttribute('aria-invalid', 'true');
          throw new Error(data.message || failure);
        }
        exportPassword.value = '';
        if (analysisOnly) {
          const snapshot = await response.json();
          if (revision !== analysisRevision) return;
          renderAnalysis(historySummary.parentAnalysis(snapshot.history));
          exportMessage.textContent = '学習結果を表示しました。';
          return;
        }
        const blob = await response.blob();
        if (revision !== analysisRevision) return;
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = 'kids-training-learning-history.json';
        document.body.appendChild(link);
        link.click();
        link.remove();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
        exportMessage.textContent = 'JSONを保存しました。';
      } catch (error) {
        if (revision !== analysisRevision) return;
        exportMessage.textContent = controller.signal.aborted ? '通信がタイムアウトしました。もう一度お試しください。' : error.message || failure;
      } finally {
        clearTimeout(timeout);
        exportPassword.disabled = false;
        exportButton.disabled = false;
        analysisButton.disabled = false;
      }
    }

    async function changePassword() {
      cleanPin(currentPassword);
      cleanPin(newPassword);
      cleanPin(confirmPassword);
      if (newPassword.value.length !== 4) {
        passwordMessage.textContent = '新しいパスワードは4桁の数字にしてください';
        return;
      }
      if (newPassword.value !== confirmPassword.value) {
        passwordMessage.textContent = '新しいパスワードが一致しません';
        return;
      }

      passwordMessage.textContent = '保存中...';
      try {
        const data = await request('/api/password', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ currentPassword: currentPassword.value, newPassword: newPassword.value })
        });
        passwordMessage.textContent = data.message;
        closeAnalysis();
        currentPassword.value = '';
        newPassword.value = '';
        confirmPassword.value = '';
      } catch (error) {
        passwordMessage.textContent = error.message || '保存に失敗しました';
      }
    }

    startButton.addEventListener('click', () => action('/api/start', '勉強画面を起動しました'));
    pauseButton.addEventListener('click', () => action('/api/pause', '学習を一時停止してパソコンの画面に戻しました'));
    returnButton.addEventListener('click', () => action('/api/return', 'パソコンの画面に戻しました'));
    document.getElementById('refresh').addEventListener('click', () => refresh().catch(error => { message.textContent = error.message; }));
    document.getElementById('savePassword').addEventListener('click', changePassword);
    saveLearningSettingsButton.addEventListener('click', saveLearningSettings);
    resetHistoryButton.addEventListener('click', () => resetLearning('history'));
    resetFullButton.addEventListener('click', () => resetLearning('full'));
    exportButton.addEventListener('click', () => readLearningData(false));
    analysisButton.addEventListener('click', () => readLearningData(true));
    document.getElementById('hideAnalysis').addEventListener('click', () => {
      closeAnalysis();
      analysisButton.focus();
    });
    window.addEventListener('pagehide', () => {
      closeAnalysis();
      exportPassword.value = '';
    });
    // Changing the count keeps the pass line at the same share of the session, matching the
    // in-app +/- control. Without this a parent who drops 30 to 10 is told the saved pass line
    // is now invalid instead of simply getting a proportional one.
    let lastQuestionCount = Number(questionCount.value);
    questionCount.addEventListener('input', () => { showSettingsError(''); cleanLearningSettings(); });
    questionCount.addEventListener('change', () => {
      const count = Number(questionCount.value);
      const previous = lastQuestionCount;
      const pass = Number(passLine.value);
      if (Number.isInteger(count) && count >= 10 && count <= 50) {
        if (Number.isInteger(previous) && previous > 0 && Number.isInteger(pass)) {
          const scaled = Math.round(count * Math.min(1, Math.max(0, pass / previous)));
          passLine.value = String(Math.min(count, Math.max(1, scaled)));
        }
        lastQuestionCount = count;
      }
      showSettingsError('');
      cleanLearningSettings();
    });
    passLine.addEventListener('input', () => showSettingsError(''));
    schoolGrade.addEventListener('change', () => showSettingsError(''));
    preferSchoolGrade.addEventListener('change', () => showSettingsError(''));
    refresh().catch(error => { message.textContent = error.message; });
  </script>
</body>
</html>
""";
    }
}
