
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Use json for a text field in a JSON object, text for plain text, or verbose_json for text and segment metadata. Streaming uses server-sent events regardless of this setting.<br/>
    /// Default Value: json
    /// </summary>
    public enum OpenAIAudioTextRequestResponseFormat
    {
        /// <summary>
        ///
        /// </summary>
        Json,
        /// <summary>
        ///
        /// </summary>
        Text,
        /// <summary>
        ///
        /// </summary>
        VerboseJson,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OpenAIAudioTextRequestResponseFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OpenAIAudioTextRequestResponseFormat value)
        {
            return value switch
            {
                OpenAIAudioTextRequestResponseFormat.Json => "json",
                OpenAIAudioTextRequestResponseFormat.Text => "text",
                OpenAIAudioTextRequestResponseFormat.VerboseJson => "verbose_json",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OpenAIAudioTextRequestResponseFormat? ToEnum(string value)
        {
            return value switch
            {
                "json" => OpenAIAudioTextRequestResponseFormat.Json,
                "text" => OpenAIAudioTextRequestResponseFormat.Text,
                "verbose_json" => OpenAIAudioTextRequestResponseFormat.VerboseJson,
                _ => null,
            };
        }
    }
}