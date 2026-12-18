
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Format for the generated text, such as text or json_schema.
    /// </summary>
    public sealed partial class OpenAIResponsesRequestTextFormat
    {
        /// <summary>
        /// Output format. Use json_schema to supply a JSON schema.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Name of the JSON schema, echoed in the format metadata when present.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// JSON Schema the generated output should conform to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schema")]
        public object? Schema { get; set; }

        /// <summary>
        /// Compatibility metadata echoed by the local server. The supplied schema controls constrained generation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("strict")]
        public bool? Strict { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesRequestTextFormat" /> class.
        /// </summary>
        /// <param name="type">
        /// Output format. Use json_schema to supply a JSON schema.
        /// </param>
        /// <param name="name">
        /// Name of the JSON schema, echoed in the format metadata when present.
        /// </param>
        /// <param name="schema">
        /// JSON Schema the generated output should conform to.
        /// </param>
        /// <param name="strict">
        /// Compatibility metadata echoed by the local server. The supplied schema controls constrained generation.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesRequestTextFormat(
            string? type,
            string? name,
            object? schema,
            bool? strict)
        {
            this.Type = type;
            this.Name = name;
            this.Schema = schema;
            this.Strict = strict;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesRequestTextFormat" /> class.
        /// </summary>
        public OpenAIResponsesRequestTextFormat()
        {
        }

    }
}