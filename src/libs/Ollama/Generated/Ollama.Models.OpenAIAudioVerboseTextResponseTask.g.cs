
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Operation performed, transcribe or translate.
    /// </summary>
    public enum OpenAIAudioVerboseTextResponseTask
    {
        /// <summary>
        ///
        /// </summary>
        Transcribe,
        /// <summary>
        ///
        /// </summary>
        Translate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OpenAIAudioVerboseTextResponseTaskExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OpenAIAudioVerboseTextResponseTask value)
        {
            return value switch
            {
                OpenAIAudioVerboseTextResponseTask.Transcribe => "transcribe",
                OpenAIAudioVerboseTextResponseTask.Translate => "translate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OpenAIAudioVerboseTextResponseTask? ToEnum(string value)
        {
            return value switch
            {
                "transcribe" => OpenAIAudioVerboseTextResponseTask.Transcribe,
                "translate" => OpenAIAudioVerboseTextResponseTask.Translate,
                _ => null,
            };
        }
    }
}