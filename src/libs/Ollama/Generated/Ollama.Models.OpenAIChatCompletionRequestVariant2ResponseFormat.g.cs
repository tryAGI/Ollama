
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Request plain text, a JSON object, or output that conforms to a JSON schema.
    /// </summary>
    public sealed partial class OpenAIChatCompletionRequestVariant2ResponseFormat
    {
        /// <summary>
        /// Output format. Use text for plain text, json_object for JSON, or json_schema to supply a schema.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OpenAIChatCompletionRequestVariant2ResponseFormatTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatType Type { get; set; }

        /// <summary>
        /// Schema configuration used when type is json_schema. The local server uses the schema field.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("json_schema")]
        public global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatJsonSchema? JsonSchema { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionRequestVariant2ResponseFormat" /> class.
        /// </summary>
        /// <param name="type">
        /// Output format. Use text for plain text, json_object for JSON, or json_schema to supply a schema.
        /// </param>
        /// <param name="jsonSchema">
        /// Schema configuration used when type is json_schema. The local server uses the schema field.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIChatCompletionRequestVariant2ResponseFormat(
            global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatType type,
            global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatJsonSchema? jsonSchema)
        {
            this.Type = type;
            this.JsonSchema = jsonSchema;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionRequestVariant2ResponseFormat" /> class.
        /// </summary>
        public OpenAIChatCompletionRequestVariant2ResponseFormat()
        {
        }

    }
}