
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Set to auto to let the local server truncate inputs that exceed the context window.<br/>
    /// Default Value: disabled
    /// </summary>
    public enum OpenAIResponsesRequestTruncation
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Disabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OpenAIResponsesRequestTruncationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OpenAIResponsesRequestTruncation value)
        {
            return value switch
            {
                OpenAIResponsesRequestTruncation.Auto => "auto",
                OpenAIResponsesRequestTruncation.Disabled => "disabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OpenAIResponsesRequestTruncation? ToEnum(string value)
        {
            return value switch
            {
                "auto" => OpenAIResponsesRequestTruncation.Auto,
                "disabled" => OpenAIResponsesRequestTruncation.Disabled,
                _ => null,
            };
        }
    }
}