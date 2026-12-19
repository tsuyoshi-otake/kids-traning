namespace KidsTraining.App.Application.ParentControl;

// Keep the plaintext in the native application. A class avoids including
// the key in the auto-generated ToString of a record.
internal sealed class OpenAiSettings(string apiKey, bool useHints, bool useSpeech, bool useFreeQuestions = false,
    bool useWebSearch = false)
{
    public string ApiKey { get; } = apiKey;
    public bool UseHints { get; } = useHints;
    public bool UseSpeech { get; } = useSpeech;
    // The previous UseVoiceQuestions consent only covered a preset label.
    // Older files keep their key and other preferences without allowing free text.
    public bool UseFreeQuestions { get; } = useHints && useFreeQuestions;
    public bool UseWebSearch { get; } = useHints && useWebSearch;
}

// Storage or decryption failures surface as IOException. Only absent settings
    // return null. The key and feature choices are committed together.
internal interface IOpenAiSettingsStore
{
    OpenAiSettings? Read();

    // Reject invalid input with ArgumentException without replacing the saved settings.
    void Save(OpenAiSettings settings);

    void Delete();
}
