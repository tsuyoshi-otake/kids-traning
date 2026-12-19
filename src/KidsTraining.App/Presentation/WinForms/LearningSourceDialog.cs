using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace KidsTraining.App.Presentation.WinForms;

// A citation opens separately from the trusted lesson and has no bridge to the host.
internal sealed class LearningSourceDialog : Form
{
    private readonly WebView2 viewer = new() { Dock = DockStyle.Fill, AllowExternalDrop = false };
    private readonly Label status = new() { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };

    internal LearningSourceDialog(CoreWebView2Environment environment, string url)
    {
        var source = new Uri(url);
        Text = "資料を見る ｜ " + source.Host;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(900, 620);
        MaximizeBox = MinimizeBox = false;
        TopMost = true;
        var back = new Button { Text = "学習にもどる", Dock = DockStyle.Bottom, Height = 46, DialogResult = DialogResult.Cancel };
        CancelButton = back;
        status.Text = "資料を読み込んでいます…";
        Controls.AddRange([viewer, status, back]);
        Shown += async (_, _) =>
        {
            const string failed = "資料を表示できませんでした。学習にもどってください。";
            try
            {
                if (Owner != null)
                {
                    Size = new Size(Math.Min(Width, Owner.Width), Math.Min(Height, Owner.Height));
                    CenterToParent();
                }
                var options = environment.CreateCoreWebView2ControllerOptions();
                options.ProfileName = "LearningSources";
                options.IsInPrivateModeEnabled = true;
                await viewer.EnsureCoreWebView2Async(environment, options);
                if (IsDisposed || viewer.IsDisposed) return;
                var core = viewer.CoreWebView2;
                var settings = core.Settings;
                settings.IsScriptEnabled = settings.IsWebMessageEnabled = settings.AreHostObjectsAllowed = false;
                settings.AreDefaultContextMenusEnabled = settings.AreDevToolsEnabled = settings.AreBrowserAcceleratorKeysEnabled = false;
                settings.IsPasswordAutosaveEnabled = settings.IsGeneralAutofillEnabled = false;
                core.NewWindowRequested += (_, e) => e.Handled = true;
                core.PermissionRequested += (_, e) => e.State = CoreWebView2PermissionState.Deny;
                core.DownloadStarting += (_, e) => e.Cancel = true;
                core.LaunchingExternalUriScheme += (_, e) => e.Cancel = true;
                core.FrameNavigationStarting += (_, e) => e.Cancel = true;
                core.NavigationStarting += (_, e) => e.Cancel = e.Uri != source.AbsoluteUri;
                core.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All,
                    CoreWebView2WebResourceRequestSourceKinds.All);
                core.WebResourceRequested += (_, e) =>
                {
                    if (e.Request.Method != "GET" || !Uri.TryCreate(e.Request.Uri, UriKind.Absolute, out var target) ||
                        target.Scheme != source.Scheme || target.Authority != source.Authority)
                        e.Response = environment.CreateWebResourceResponse(null, 403, "Blocked", "");
                };
                var loaded = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                core.NavigationCompleted += (_, e) => loaded.TrySetResult(e.IsSuccess);
                FormClosed += (_, _) => loaded.TrySetResult(false);
                core.Navigate(source.AbsoluteUri);
                var success = await loaded.Task.WaitAsync(TimeSpan.FromSeconds(20));
                if (!IsDisposed) status.Text = success ? source.Host : failed;
            }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or TimeoutException or
                System.Runtime.InteropServices.COMException or IOException)
            {
                if (!IsDisposed) status.Text = failed;
            }
        };
    }
}
