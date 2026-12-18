
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Use `pcm` for raw audio without a WAV header.<br/>
    /// Default Value: wav
    /// </summary>
    public enum OpenAISpeechRequestResponseFormat
    {
        /// <summary>
        ///
        /// </summary>
        Pcm,
        /// <summary>
        ///
        /// </summary>
        Wav,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OpenAISpeechRequestResponseFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OpenAISpeechRequestResponseFormat value)
        {
            return value switch
            {
                OpenAISpeechRequestResponseFormat.Pcm => "pcm",
                OpenAISpeechRequestResponseFormat.Wav => "wav",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OpenAISpeechRequestResponseFormat? ToEnum(string value)
        {
            return value switch
            {
                "pcm" => OpenAISpeechRequestResponseFormat.Pcm,
                "wav" => OpenAISpeechRequestResponseFormat.Wav,
                _ => null,
            };
        }
    }
}