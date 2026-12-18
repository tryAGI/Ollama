
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Return each vector as an array of numbers or a base64-encoded sequence of little-endian float32 values.<br/>
    /// Default Value: float
    /// </summary>
    public enum OpenAIEmbeddingRequestEncodingFormat
    {
        /// <summary>
        ///
        /// </summary>
        Base64,
        /// <summary>
        ///
        /// </summary>
        Float,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OpenAIEmbeddingRequestEncodingFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OpenAIEmbeddingRequestEncodingFormat value)
        {
            return value switch
            {
                OpenAIEmbeddingRequestEncodingFormat.Base64 => "base64",
                OpenAIEmbeddingRequestEncodingFormat.Float => "float",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OpenAIEmbeddingRequestEncodingFormat? ToEnum(string value)
        {
            return value switch
            {
                "base64" => OpenAIEmbeddingRequestEncodingFormat.Base64,
                "float" => OpenAIEmbeddingRequestEncodingFormat.Float,
                _ => null,
            };
        }
    }
}