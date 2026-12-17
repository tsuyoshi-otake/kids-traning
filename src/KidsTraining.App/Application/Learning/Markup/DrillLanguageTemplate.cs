namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildDrillLanguageTemplate() => """
            <sc-if value="{{ drillView.showVoice }}" hint-placeholder-val="{{ false }}">
              <div class="kt-voice" aria-busy="{{ drillView.voice.playing }}">
                <sc-if value="{{ drillView.voice.showNotice }}" hint-placeholder-val="{{ false }}">
                  <div class="kt-voice-notice" role="status">{{ drillView.voice.notice }}</div>
                </sc-if>
                <sc-if value="{{ drillView.voice.showButtons }}" hint-placeholder-val="{{ true }}">
                  <button type="button" onclick="{{ drillView.voice.onPlay }}">🔊 きく</button>
                  <button type="button" onclick="{{ drillView.voice.onSlow }}">🐢 ゆっくり</button>
                  <sc-if value="{{ drillView.voice.showSample }}" hint-placeholder-val="{{ false }}">
                    <button type="button" onclick="{{ drillView.voice.onSample }}">💬 ぶんを きく</button>
                  </sc-if>
                </sc-if>
              </div>
            </sc-if>
            <sc-if value="{{ drillView.showLetters }}" hint-placeholder-val="{{ false }}">
              <div class="kt-letters" data-input="{{ drillView.letters.kind }}">
                <div class="kt-drill-ask">{{ drillView.letters.instruction }}</div>
                <div class="kt-letter-line" role="group" aria-live="polite" aria-label="{{ drillView.letters.entered }}">
                  <sc-for list="{{ drillView.letters.slots }}" as="slot" hint-placeholder-count="4">
                    <span data-slot="{{ slot.state }}">{{ slot.label }}</span>
                  </sc-for>
                </div>
                <div class="kt-keyboard" role="group" aria-label="もじの キー">
                  <sc-for list="{{ drillView.letters.rows }}" as="row" hint-placeholder-count="3">
                    <div class="kt-key-row">
                      <sc-for list="{{ row.keys }}" as="key" hint-placeholder-count="10">
                        <button type="button" data-key="{{ key.state }}" data-home="{{ key.home }}" aria-disabled="{{ key.disabled }}" onclick="{{ key.onTap }}">{{ key.label }}</button>
                      </sc-for>
                    </div>
                  </sc-for>
                </div>
                <button type="button" class="kt-key-delete" onclick="{{ drillView.letters.onErase }}">⌫ ひとつ けす</button>
                <sc-if value="{{ drillView.letters.showTip }}" hint-placeholder-val="{{ false }}">
                  <div class="kt-finger-tip">{{ drillView.letters.tip }}</div>
                </sc-if>
              </div>
            </sc-if>
""";
}
