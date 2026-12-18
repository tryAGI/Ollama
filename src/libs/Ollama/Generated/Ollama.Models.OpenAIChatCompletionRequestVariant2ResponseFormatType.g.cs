
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Output format. Use text for plain text, json_object for JSON, or json_schema to supply a schema.
    /// </summary>
    public enum OpenAIChatCompletionRequestVariant2ResponseFormatType
    {
        /// <summary>
        ///
        /// </summary>
        JsonObject,
        /// <summary>
        ///
        /// </summary>
        JsonSchema,
        /// <summary>
        ///
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OpenAIChatCompletionRequestVariant2ResponseFormatTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OpenAIChatCompletionRequestVariant2ResponseFormatType value)
        {
            return value switch
            {
                OpenAIChatCompletionRequestVariant2ResponseFormatType.JsonObject => "json_object",
                OpenAIChatCompletionRequestVariant2ResponseFormatType.JsonSchema => "json_schema",
                OpenAIChatCompletionRequestVariant2ResponseFormatType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OpenAIChatCompletionRequestVariant2ResponseFormatType? ToEnum(string value)
        {
            return value switch
            {
                "json_object" => OpenAIChatCompletionRequestVariant2ResponseFormatType.JsonObject,
                "json_schema" => OpenAIChatCompletionRequestVariant2ResponseFormatType.JsonSchema,
                "text" => OpenAIChatCompletionRequestVariant2ResponseFormatType.Text,
                _ => null,
            };
        }
    }
}