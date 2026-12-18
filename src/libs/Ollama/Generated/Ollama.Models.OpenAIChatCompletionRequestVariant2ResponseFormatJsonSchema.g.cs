
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Schema configuration used when type is json_schema. The local server uses the schema field.
    /// </summary>
    public sealed partial class OpenAIChatCompletionRequestVariant2ResponseFormatJsonSchema
    {
        /// <summary>
        /// JSON Schema the generated output should conform to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schema")]
        public object? Schema { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionRequestVariant2ResponseFormatJsonSchema" /> class.
        /// </summary>
        /// <param name="schema">
        /// JSON Schema the generated output should conform to.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIChatCompletionRequestVariant2ResponseFormatJsonSchema(
            object? schema)
        {
            this.Schema = schema;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionRequestVariant2ResponseFormatJsonSchema" /> class.
        /// </summary>
        public OpenAIChatCompletionRequestVariant2ResponseFormatJsonSchema()
        {
        }

    }
}