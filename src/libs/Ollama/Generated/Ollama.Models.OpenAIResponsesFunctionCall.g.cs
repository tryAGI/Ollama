
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIResponsesFunctionCall
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"function_call"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "function_call";

        /// <summary>
        /// Item ID from the earlier response, when present.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Call ID from the earlier response. Use the same ID in the corresponding function output.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        /// Name of the function the model called.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Namespace from the earlier response, when present.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("namespace")]
        public string? Namespace { get; set; }

        /// <summary>
        /// Function arguments as a JSON-encoded string.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("arguments")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Arguments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesFunctionCall" /> class.
        /// </summary>
        /// <param name="callId">
        /// Call ID from the earlier response. Use the same ID in the corresponding function output.
        /// </param>
        /// <param name="name">
        /// Name of the function the model called.
        /// </param>
        /// <param name="arguments">
        /// Function arguments as a JSON-encoded string.
        /// </param>
        /// <param name="id">
        /// Item ID from the earlier response, when present.
        /// </param>
        /// <param name="namespace">
        /// Namespace from the earlier response, when present.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesFunctionCall(
            string callId,
            string name,
            string arguments,
            string? id,
            string? @namespace,
            string type = "function_call")
        {
            this.Type = type;
            this.Id = id;
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Namespace = @namespace;
            this.Arguments = arguments ?? throw new global::System.ArgumentNullException(nameof(arguments));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesFunctionCall" /> class.
        /// </summary>
        public OpenAIResponsesFunctionCall()
        {
        }

    }
}