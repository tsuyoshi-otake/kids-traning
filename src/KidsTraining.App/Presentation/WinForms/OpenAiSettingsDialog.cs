using KidsTraining.App.Application.ParentControl;
using KidsTraining.App.Domain.ParentControl;

namespace KidsTraining.App.Presentation.WinForms;

internal sealed class OpenAiSettingsDialog : Form
{
    private readonly IParentPinProvider pins;
    private readonly IOpenAiSettingsStore settings;
    private readonly CheckBox hints = Feature("AI ヒント（GPT-6.3 Astra）");
    private readonly CheckBox questions = Feature("マイクで自由に質問する（AI ヒント用）");
    private readonly CheckBox search = Feature("必要なときに公的機関などのウェブ情報を調べる");
    private readonly CheckBox speech = Feature("自然な日本語の読み上げ（OpenAI）");
    private readonly TextBox pin = SecretField("保護者パスワード（数字4桁）");
    private readonly TextBox key = SecretField("OpenAI API キー");
    private readonly Label status = Caption("");
    private readonly bool hasSavedKey;

    internal OpenAiSettingsDialog(IParentPinProvider pins, IOpenAiSettingsStore settings)
    {
        this.pins = pins;
        this.settings = settings;
        SuspendLayout();
        Text = "Kids Training ｜ 保護者の設定";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = MaximizeBox = MinimizeBox = false;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        ClientSize = new Size(640, 598);
        BackColor = SystemColors.Window;
        ForeColor = SystemColors.WindowText;

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1, Padding = new Padding(20, 16, 20, 12)
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var title = Caption("OpenAI を使った学習サポート");
        var titleFont = new Font(Font.FontFamily, 14, FontStyle.Bold);
        title.Font = titleFont;
        title.Disposed += (_, _) => titleFont.Dispose();
        content.Controls.Add(title);
        content.Controls.Add(Caption(
            "各機能の利用には、それぞれ OpenAI API の利用料がかかります。\n" +
            "マイクの音声、プロフィール、学習履歴は送りません。"));
        content.Controls.Add(hints);
        content.Controls.Add(Detail("AI ヒントは問題の開始時から表示します。家庭教師の対象問題では最初から先生も呼べます。\nヒントを押すと問題文と教材の学年を送ります。"));
        content.Controls.Add(search);
        content.Controls.Add(Detail("AI ヒントや質問で事実確認が必要なとき、OpenAI が作った検索語が検索サービスに送られます。\n検索には追加料金がかかります。出典を開くと、そのサイトに接続します。"));
        content.Controls.Add(questions);
        content.Controls.Add(Detail(
            "この PC で声を文字にします。お子さんは質問文を修正し、確認してから送信できます。\n" +
            "問題文と教材の学年に加え、質問文の全文（書き込んだ答えも含む）を OpenAI に送ります。\n" +
            "家庭教師では、今の問いと先生の直前の説明も送ります。名前や住所は入力しないでください。\n" +
            "13歳未満の個人情報を扱うには、事前に OpenAI の Zero Data Retention の設定が必要です。"));
        hints.CheckedChanged += (_, _) => questions.Enabled = search.Enabled = hints.Checked;
        content.Controls.Add(speech);
        content.Controls.Add(Detail(
            "小1〜3の問題文は自動で読みます。オンの場合、自動再生でも文章を OpenAI に送り、課金されます。\n" +
            "オフのときや AI 音声を利用できないときは、Windows の音声で読み上げます。"));
        status.Padding = new Padding(10, 8, 10, 8);
        status.BackColor = SystemColors.Control;
        status.Margin = new Padding(0, 6, 0, 12);
        content.Controls.Add(status);
        content.Controls.Add(Caption(pin.AccessibleName!));
        content.Controls.Add(pin);
        content.Controls.Add(Caption(key.AccessibleName!));
        content.Controls.Add(key);
        content.Controls.Add(Caption("キーはこの PC に暗号化して保存します。保存済みのキーは表示されません。"));

        var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, Margin = new Padding(0, 8, 0, 0) };
        var save = ActionButton("設定を保存");
        var remove = ActionButton("キーを削除");
        var cancel = ActionButton("キャンセル");
        save.BackColor = SystemColors.Highlight;
        save.ForeColor = SystemColors.HighlightText;
        save.FlatStyle = FlatStyle.Flat;
        save.Click += (_, _) => ApplyChange(delete: false);
        remove.Click += (_, _) => ApplyChange(delete: true);
        cancel.DialogResult = DialogResult.Cancel;
        actions.Controls.AddRange([save, remove, cancel]);
        content.Controls.Add(actions);
        Controls.Add(content);
        AcceptButton = save;
        CancelButton = cancel;

        try
        {
            var saved = settings.Read();
            hasSavedKey = saved is not null;
            hints.Checked = saved?.UseHints ?? true;
            questions.Enabled = search.Enabled = hints.Checked;
            search.Checked = saved?.UseWebSearch ?? false;
            questions.Checked = saved?.UseFreeQuestions ?? false;
            speech.Checked = saved?.UseSpeech ?? true;
            remove.Enabled = hasSavedKey;
            status.Text = hasSavedKey
                ? "キーは設定済みです。機能の切り替えだけなら、キー欄は空のまま保存できます。"
                : "キーは未設定です。利用する機能を選び、キーを入力して保存してください。";
        }
        catch (IOException)
        {
            status.Text = "保存したキーを読み込めません。キーを再設定するか、削除してください。";
        }
        ResumeLayout(true);
    }

    private static Label Caption(string text) => new()
    {
        Text = text, Dock = DockStyle.Top, AutoSize = true, Margin = new Padding(0, 0, 0, 6)
    };

    private static CheckBox Feature(string text) => new()
    {
        Text = text, AutoSize = true, Margin = new Padding(0, 7, 0, 3)
    };

    private static Label Detail(string text)
    {
        var label = Caption(text);
        label.Margin = new Padding(20, 0, 0, 6);
        return label;
    }

    private static TextBox SecretField(string name) => new()
    {
        AccessibleName = name, Dock = DockStyle.Top, UseSystemPasswordChar = true,
        ImeMode = ImeMode.Disable, Margin = new Padding(0, 0, 0, 10)
    };

    private static Button ActionButton(string text) => new()
    {
        Text = text, AutoSize = true, Padding = new Padding(8, 5, 8, 5), Margin = new Padding(0, 0, 8, 4)
    };

    private bool TrySaveSettings()
    {
        var value = hasSavedKey && key.Text.Length == 0
            ? settings.Read()?.ApiKey ?? ""
            : key.Text.Trim();
        if (value.Length is < 20 or > 4096 || !value.StartsWith("sk-", StringComparison.Ordinal) ||
            value.Any(c => c is < '!' or > '~'))
        {
            status.Text = "「sk-」で始まる OpenAI API キーを、途中に空白を入れずに入力してください。";
            key.Focus();
            key.SelectAll();
            return false;
        }

        settings.Save(new OpenAiSettings(value, hints.Checked, speech.Checked, questions.Checked, search.Checked));
        return true;
    }

    private void ApplyChange(bool delete)
    {
        try
        {
            if (delete && MessageBox.Show(this,
                    "この PC の保存済みキーを削除しますか？\nAI ヒントは無効になり、読み上げには Windows の音声を使います。",
                    "API キーの削除", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            if (!ParentPin.TryCreate(pin.Text, out var candidate) || candidate != pins.GetCurrentPin())
            {
                status.Text = "保護者パスワードが違います。現在の数字4桁を入力してください。";
                pin.Clear();
                pin.Focus();
                return;
            }

            if (delete)
            {
                settings.Delete();
            }
            else if (!TrySaveSettings())
            {
                return;
            }

            DialogResult = DialogResult.OK;
        }
        catch (Exception error) when (error is IOException or ArgumentException)
        {
            status.Text = "設定を変更できませんでした。キーと保存先を確認して、もう一度お試しください。";
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        pin.Clear();
        key.Clear();
        base.OnFormClosed(e);
    }
}
