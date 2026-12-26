package com.kidstraining.drill;

import android.annotation.SuppressLint;
import android.app.Activity;
import android.app.AlertDialog;
import android.content.Intent;
import android.content.SharedPreferences;
import android.content.pm.PackageManager;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.provider.Settings;
import android.speech.tts.TextToSpeech;
import android.speech.tts.UtteranceProgressListener;
import android.speech.tts.Voice;
import android.util.Log;
import android.view.View;
import android.view.WindowInsets;
import android.view.WindowInsetsController;
import android.webkit.JavascriptInterface;
import android.webkit.PermissionRequest;
import android.webkit.WebChromeClient;
import android.webkit.WebResourceRequest;
import android.webkit.WebSettings;
import android.webkit.WebView;
import android.webkit.WebViewClient;
import android.window.OnBackInvokedCallback;
import android.window.OnBackInvokedDispatcher;

import java.util.Locale;
import java.util.Set;

public class MainActivity extends Activity {
    static final String PREFS_NAME = "kt_settings";
    static final String PREF_AUTO_LAUNCH = "auto_launch";

    private static final String LEARNING_PAGE_URL = "file:///android_asset/kids-training.runtime.html";
    private static final int ENGLISH_RECORDING = 1002;
    private PermissionRequest recordingRequest;
    private AlertDialog recordingConsent;

    // The drill flow is a single-page app: Android back should step out of the
    // current drill screen the same way the on-screen やめる/もどる buttons do.
    // The results keep the persistent quit button in the header.
    private static final String BACK_STEP_SCRIPT =
        "(function(){if(document.querySelector('.kt-save-error'))return true;"
        + "var b=document.querySelector('.kt-drill-back');if(b){b.click();return true;}"
        + "b=document.querySelector('.kt-drill-quit');if(b){b.click();return true;}"
        + "b=document.querySelector('.kt-drill-mode-back');if(b){b.click();return true;}"
        + "b=document.querySelector('.kt-mobile-back');if(b){b.click();return true;}"
        + "return false;})()";

    private WebView webView;
    private Runnable unregisterSystemBack;
    private int backRequest;
    private SharedPreferences prefs;
    // Choose the rate on every request, including the next normal reading.
    // Both clients share one active reading.
    private final Handler speechHandler = new Handler(Looper.getMainLooper());
    private final Object speechLock = new Object();
    private final SpeechChannel japanese = new SpeechChannel(Locale.JAPAN);
    private final SpeechChannel english = new SpeechChannel(Locale.US);
    private SpeechChannel speaking;
    private String pageSpeechId;
    private long speechSequence;

    @SuppressLint({"SetJavaScriptEnabled", "AddJavascriptInterface"})
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        prefs = getSharedPreferences(PREFS_NAME, MODE_PRIVATE);
        webView = new WebView(this);
        WebSettings settings = webView.getSettings();
        settings.setJavaScriptEnabled(true);
        settings.setDomStorageEnabled(true);
        settings.setMediaPlaybackRequiresUserGesture(false);
        webView.setWebViewClient(new WebViewClient() {
            @Override
            public boolean shouldOverrideUrlLoading(WebView view, WebResourceRequest request) {
                return !request.isForMainFrame() || !LEARNING_PAGE_URL.equals(request.getUrl().toString());
            }
        });
        webView.setWebChromeClient(new WebChromeClient() {
            @Override
            public void onPermissionRequest(PermissionRequest request) {
                askForEnglishRecording(request);
            }

            @Override
            public void onPermissionRequestCanceled(PermissionRequest request) {
                if (recordingRequest == request) clearRecordingRequest();
            }
        });
        webView.addJavascriptInterface(new AndroidBridge(), "KtAndroid");
        setContentView(webView);
        if (Build.VERSION.SDK_INT >= 30 && Build.VERSION.SDK_INT < 35) {
            enableLegacyEdgeToEdge();
        }
        applyImmersiveMode();
        japanese.start();
        english.start();

        if (prefs.getBoolean(PREF_AUTO_LAUNCH, false)) {
            startAutoLaunchService();
        }
        if (savedInstanceState == null || webView.restoreState(savedInstanceState) == null) {
            webView.loadUrl(LEARNING_PAGE_URL);
        }
    }

    private final class SpeechChannel {
        private final Locale preferred;
        private TextToSpeech engine;
        private boolean ready;

        SpeechChannel(Locale preferred) {
            this.preferred = preferred;
        }

        void start() {
            try {
                // Even a synchronous initialization callback must see the assigned client.
                engine = new TextToSpeech(MainActivity.this,
                    status -> speechHandler.post(() -> initialize(status)));
            } catch (RuntimeException unavailable) {
                engine = null;
            }
        }

        private void initialize(int status) {
            synchronized (speechLock) {
                if (status != TextToSpeech.SUCCESS || engine == null) return;
                try {
                    if (this == japanese) {
                        // Keep the existing Japanese engine's language selection policy.
                        if (engine.setLanguage(preferred) < TextToSpeech.LANG_AVAILABLE) return;
                    } else {
                        Voice voice = installedVoice();
                        if (voice == null || engine.setVoice(voice) != TextToSpeech.SUCCESS) return;
                    }
                    ready = engine.setOnUtteranceProgressListener(speechListener) == TextToSpeech.SUCCESS;
                } catch (RuntimeException unavailable) {
                    ready = false;
                }
            }
        }

        private Voice installedVoice() {
            Set<Voice> voices = engine.getVoices();
            if (voices == null) return null;
            Voice current = engine.getVoice();
            Voice best = null;
            int bestRank = -1;
            for (Voice voice : voices) {
                if (voice == null || voice.getLocale() == null || voice.isNetworkConnectionRequired()
                        || !preferred.getLanguage().equals(voice.getLocale().getLanguage())
                        || voice.getFeatures() == null
                        || voice.getFeatures().contains(TextToSpeech.Engine.KEY_FEATURE_NOT_INSTALLED)) {
                    continue;
                }
                int rank = preferred.getCountry().equals(voice.getLocale().getCountry()) ? 2 : 0;
                if (voice.equals(current)) rank++;
                if (best == null || rank > bestRank || (rank == bestRank && voice.getQuality() > best.getQuality())) {
                    best = voice;
                    bestRank = rank;
                }
            }
            return best;
        }

        void shutdown() {
            ready = false;
            TextToSpeech client = engine;
            engine = null;
            if (client == null) return;
            try {
                client.shutdown();
            } catch (RuntimeException unavailable) {
                Log.w("KidsTraining", "TTS client could not shut down cleanly");
            }
        }
    }

    private final UtteranceProgressListener speechListener = new UtteranceProgressListener() {
        @Override public void onStart(String id) { }
        @Override public void onDone(String id) { finishSpeech(id, true); }
        // The platform still requires the deprecated abstract overload.
        @SuppressWarnings("deprecation")
        @Override public void onError(String id) { finishSpeech(id, false); }
        @Override public void onError(String id, int code) { finishSpeech(id, false); }
        @Override public void onStop(String id, boolean interrupted) { finishSpeech(id, false); }
    };

    private boolean readAloud(SpeechChannel channel, String text, String id, boolean slow) {
        String pageId = digitsOnly(id);
        if (text == null || text.trim().isEmpty() || pageId.isEmpty()) return false;
        synchronized (speechLock) {
            if (!channel.ready || channel.engine == null) return false;
            try {
                if (!stopReading()) return false;
                float normal = channel == english ? 0.85f : 0.95f;
                if (channel.engine.setSpeechRate(slow ? 0.6f : normal) != TextToSpeech.SUCCESS) {
                    return false;
                }
                String nativeId = Long.toString(++speechSequence);
                if (channel.engine.speak(text, TextToSpeech.QUEUE_FLUSH, null, nativeId) != TextToSpeech.SUCCESS) {
                    return false;
                }
                speaking = channel;
                pageSpeechId = pageId;
                return true;
            } catch (RuntimeException unavailable) {
                return false;
            }
        }
    }

    // Android can report cancellation late, after the page has started another reading.
    private void finishSpeech(String nativeId, boolean success) {
        speechHandler.post(() -> {
            synchronized (speechLock) {
                if (speaking == null || !Long.toString(speechSequence).equals(nativeId)) return;
                speaking = null;
                notifySpeechEnd(pageSpeechId, success);
            }
        });
    }

    private boolean stopReading() {
        synchronized (speechLock) {
            if (speaking == null) return true;
            TextToSpeech client = speaking.engine;
            speaking = null;
            try {
                return client.stop() == TextToSpeech.SUCCESS;
            } catch (RuntimeException unavailable) {
                return false;
            } finally {
                notifySpeechEnd(pageSpeechId, false);
            }
        }
    }

    private void notifySpeechEnd(String id, boolean success) {
        runOnUiThread(() -> {
            if (webView != null) {
                webView.evaluateJavascript(
                    "window.__ktDrillSpeechEnd&&window.__ktDrillSpeechEnd('" + id + "'," + success + ")", null);
            }
        });
    }

    // Utterance ids come from the page and go back into a script, so only digits survive.
    private static String digitsOnly(String value) {
        return value == null ? "" : value.replaceAll("[^0-9]", "");
    }

    private void startAutoLaunchService() {
        Intent service = new Intent(this, AutoLaunchService.class);
        if (Build.VERSION.SDK_INT >= 26) {
            startForegroundService(service);
        } else {
            startService(service);
        }
    }

    /**
     * Bridge exposed to the generated runtime as window.KtAndroid. The parent
     * dashboard's "Android せってい" card uses it for the daily auto-launch toggle
     * and the Android settings shortcuts, and the drill uses speak/stopSpeaking to
     * read correct answers aloud. Calls arrive on a background thread,
     * so anything touching the activity hops back to the UI thread.
     */
    private class AndroidBridge {
        @JavascriptInterface
        public boolean getAutoLaunch() {
            return prefs.getBoolean(PREF_AUTO_LAUNCH, false);
        }

        @JavascriptInterface
        public void setAutoLaunch(boolean enabled) {
            prefs.edit().putBoolean(PREF_AUTO_LAUNCH, enabled).apply();
            runOnUiThread(() -> {
                if (enabled) {
                    startAutoLaunchService();
                } else {
                    stopService(new Intent(MainActivity.this, AutoLaunchService.class));
                }
            });
        }

        @JavascriptInterface
        public boolean canDrawOverlays() {
            return Build.VERSION.SDK_INT < 23
                || Settings.canDrawOverlays(MainActivity.this);
        }

        @JavascriptInterface
        public void openOverlaySettings() {
            runOnUiThread(() -> {
                if (Build.VERSION.SDK_INT >= 23) {
                    startActivity(new Intent(
                        Settings.ACTION_MANAGE_OVERLAY_PERMISSION,
                        Uri.parse("package:" + getPackageName())));
                }
            });
        }

        @JavascriptInterface
        public void openNotificationSettings() {
            runOnUiThread(() -> {
                if (Build.VERSION.SDK_INT >= 33) {
                    requestPermissions(
                        new String[]{android.Manifest.permission.POST_NOTIFICATIONS}, 1001);
                } else {
                    startActivity(new Intent(Settings.ACTION_APP_NOTIFICATION_SETTINGS)
                        .putExtra(Settings.EXTRA_APP_PACKAGE, getPackageName()));
                }
            });
        }

        @JavascriptInterface
        public void openBatterySettings() {
            runOnUiThread(() -> {
                try {
                    startActivity(new Intent(
                        Settings.ACTION_REQUEST_IGNORE_BATTERY_OPTIMIZATIONS,
                        Uri.parse("package:" + getPackageName())));
                } catch (Exception e) {
                    startActivity(new Intent(
                        Settings.ACTION_IGNORE_BATTERY_OPTIMIZATION_SETTINGS));
                }
            });
        }

        /**
         * The return value means queued. The callback reports whether playback completed.
         */
        @JavascriptInterface
        public boolean speak(String text, String id) {
            return readAloud(japanese, text, id, false);
        }

        @JavascriptInterface
        public boolean speakJapanese(String text, String id, boolean slow) {
            return readAloud(japanese, text, id, slow);
        }

        @JavascriptInterface
        public boolean speakEnglish(String text, String id, boolean slow) {
            return readAloud(english, text, id, slow);
        }

        @JavascriptInterface
        public void stopSpeaking() {
            stopReading();
        }
    }

    // ---- lifecycle / navigation ----

    // Only the packaged document may ask. WebView identifies local assets by
    // the file origin, so also check the complete URL of the top-level page.
    private boolean trustedEnglishRecording(PermissionRequest request) {
        Uri origin = request.getOrigin();
        String[] resources = request.getResources();
        return webView != null && !isFinishing() && !isDestroyed()
            && LEARNING_PAGE_URL.equals(webView.getUrl()) && origin != null
            && "file".equals(origin.getScheme())
            && (origin.getAuthority() == null || origin.getAuthority().isEmpty())
            && (origin.getPath() == null || origin.getPath().isEmpty() || "/".equals(origin.getPath())
                || LEARNING_PAGE_URL.equals(origin.toString()))
            && resources.length == 1 && PermissionRequest.RESOURCE_AUDIO_CAPTURE.equals(resources[0]);
    }

    private void askForEnglishRecording(PermissionRequest request) {
        if (recordingRequest != null || !trustedEnglishRecording(request)) {
            request.deny();
            return;
        }
        recordingRequest = request;
        // Even if Android remembers an earlier permission, require a fresh
        // choice each time. The WebView gets access only for this recording.
        recordingConsent = new AlertDialog.Builder(this)
            .setTitle("保護者の方へ ・ 英語の録音")
            .setMessage("今回だけマイクを使いますか？ 最長15秒です。録音は送信せず、練習を閉じると消えます。許可しなくても練習できます。")
            .setNegativeButton("使わない", (dialog, which) -> finishRecordingRequest(false))
            .setOnCancelListener(dialog -> finishRecordingRequest(false))
            .setPositiveButton("今回だけ使う", (dialog, which) -> {
                if (recordingRequest != request) return;
                if (checkSelfPermission(android.Manifest.permission.RECORD_AUDIO) == PackageManager.PERMISSION_GRANTED) {
                    finishRecordingRequest(true);
                } else {
                    requestPermissions(new String[]{android.Manifest.permission.RECORD_AUDIO}, ENGLISH_RECORDING);
                }
            }).show();
    }

    private void clearRecordingRequest() {
        recordingRequest = null;
        if (recordingConsent != null) recordingConsent.dismiss();
        recordingConsent = null;
    }

    private void finishRecordingRequest(boolean allow) {
        PermissionRequest request = recordingRequest;
        if (request == null) return;
        clearRecordingRequest();
        if (allow && trustedEnglishRecording(request)
                && checkSelfPermission(android.Manifest.permission.RECORD_AUDIO) == PackageManager.PERMISSION_GRANTED) {
            request.grant(new String[]{PermissionRequest.RESOURCE_AUDIO_CAPTURE});
        } else {
            request.deny();
        }
    }

    @Override
    public void onRequestPermissionsResult(int requestCode, String[] permissions, int[] grantResults) {
        super.onRequestPermissionsResult(requestCode, permissions, grantResults);
        if (requestCode == ENGLISH_RECORDING) {
            finishRecordingRequest(grantResults.length == 1 && grantResults[0] == PackageManager.PERMISSION_GRANTED);
        }
    }

    @Override
    public void onWindowFocusChanged(boolean hasFocus) {
        super.onWindowFocusChanged(hasFocus);
        if (hasFocus) {
            applyImmersiveMode();
        }
    }

    @Override
    protected void onResume() {
        super.onResume();
        webView.onResume();
        if (Build.VERSION.SDK_INT >= 33) {
            unregisterSystemBack = SystemBack.register(this, () -> stepBack(this::performSystemBack));
        }
    }

    @Override
    protected void onPause() {
        if (unregisterSystemBack != null) {
            unregisterSystemBack.run();
            unregisterSystemBack = null;
        }
        ++backRequest; // Ignore late WebView replies after leaving the activity.
        webView.evaluateJavascript("window.dispatchEvent(new Event('ktEnglishPause'))", null);
        webView.onPause();
        super.onPause();
    }

    @Override
    protected void onSaveInstanceState(Bundle outState) {
        super.onSaveInstanceState(outState);
        webView.saveState(outState);
    }

    @Override
    protected void onDestroy() {
        finishRecordingRequest(false);
        WebView closingView = webView;
        webView = null;
        synchronized (speechLock) {
            stopReading();
            japanese.shutdown();
            english.shutdown();
        }
        closingView.destroy();
        super.onDestroy();
    }

    // Android 8-12 deliver Back through this callback.
    @SuppressWarnings("deprecation")
    @Override
    public void onBackPressed() {
        stepBack(super::onBackPressed);
    }

    private void stepBack(Runnable fallback) {
        if (isFinishing() || isDestroyed()) return;
        int request = ++backRequest;
        if (webView == null || !LEARNING_PAGE_URL.equals(webView.getUrl())) {
            fallback.run();
            return;
        }
        webView.evaluateJavascript(BACK_STEP_SCRIPT, handled -> {
            if (request == backRequest && !isFinishing() && !isDestroyed() && !"true".equals(handled)) {
                fallback.run();
            }
        });
    }

    private void performSystemBack() {
        // This is the app's MAIN/LAUNCHER activity. Android 12+ backgrounds
        // the launcher task at its root and finishes a non-root activity.
        if (!isTaskRoot() || !moveTaskToBack(false)) {
            finishAfterTransition();
        }
    }

    // Keep the API 33-only callback types off the legacy activity's load path.
    @android.annotation.TargetApi(33)
    private static final class SystemBack {
        static Runnable register(Activity activity, Runnable onBack) {
            OnBackInvokedDispatcher dispatcher = activity.getOnBackInvokedDispatcher();
            OnBackInvokedCallback callback = onBack::run;
            dispatcher.registerOnBackInvokedCallback(OnBackInvokedDispatcher.PRIORITY_DEFAULT, callback);
            return () -> dispatcher.unregisterOnBackInvokedCallback(callback);
        }
    }

    private void applyImmersiveMode() {
        if (Build.VERSION.SDK_INT >= 30) {
            WindowInsetsController controller = getWindow().getInsetsController();
            if (controller != null) {
                controller.setSystemBarsBehavior(WindowInsetsController.BEHAVIOR_SHOW_TRANSIENT_BARS_BY_SWIPE);
                controller.hide(WindowInsets.Type.statusBars() | WindowInsets.Type.navigationBars());
            }
        } else {
            applyLegacyImmersiveMode();
        }
    }

    @SuppressWarnings("deprecation")
    private void enableLegacyEdgeToEdge() {
        // Android 15+ supplies edge-to-edge for the app's target SDK.
        getWindow().setDecorFitsSystemWindows(false);
    }

    @SuppressWarnings("deprecation")
    private void applyLegacyImmersiveMode() {
        getWindow().getDecorView().setSystemUiVisibility(
            View.SYSTEM_UI_FLAG_IMMERSIVE_STICKY
                | View.SYSTEM_UI_FLAG_FULLSCREEN
                | View.SYSTEM_UI_FLAG_HIDE_NAVIGATION
                | View.SYSTEM_UI_FLAG_LAYOUT_FULLSCREEN
                | View.SYSTEM_UI_FLAG_LAYOUT_HIDE_NAVIGATION
                | View.SYSTEM_UI_FLAG_LAYOUT_STABLE);
    }
}
