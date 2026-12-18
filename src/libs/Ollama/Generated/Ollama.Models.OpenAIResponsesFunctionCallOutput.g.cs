
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIResponsesFunctionCallOutput
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"function_call_output"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "function_call_output";

        /// <summary>
        /// Optional ID for this output item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Call ID of the function whose result this item returns. Use `name` for a standalone output.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        public string? CallId { get; set; }

        /// <summary>
        /// Function name for a standalone output. Required when `call_id` is omitted or null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Optional function namespace for a standalone output.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("namespace")]
        public string? Namespace { get; set; }

        /// <summary>
        /// Result from your function as a string or an array of content parts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item>> Output { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesFunctionCallOutput" /> class.
        /// </summary>
        /// <param name="output">
        /// Result from your function as a string or an array of content parts.
        /// </param>
        /// <param name="id">
        /// Optional ID for this output item.
        /// </param>
        /// <param name="callId">
        /// Call ID of the function whose result this item returns. Use `name` for a standalone output.
        /// </param>
        /// <param name="name">
        /// Function name for a standalone output. Required when `call_id` is omitted or null.
        /// </param>
        /// <param name="namespace">
        /// Optional function namespace for a standalone output.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesFunctionCallOutput(
            global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item>> output,
            string? id,
            string? callId,
            string? name,
            string? @namespace,
            string type = "function_call_output")
        {
            this.Type = type;
            this.Id = id;
            this.CallId = callId;
            this.Name = name;
            this.Namespace = @namespace;
            this.Output = output;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesFunctionCallOutput" /> class.
        /// </summary>
        public OpenAIResponsesFunctionCallOutput()
        {
        }

    }
}