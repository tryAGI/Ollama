
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnthropicMessagesRequestTool
    {
        /// <summary>
        /// Tool type. Omit it for a custom function.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Name the model uses to call the tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Tell the model what the tool does and when to use it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// JSON Schema for the function's arguments
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_schema")]
        public object? InputSchema { get; set; }

        /// <summary>
        /// Defer loading on clients and deployments that support client-side tool search
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defer_loading")]
        public bool? DeferLoading { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesRequestTool" /> class.
        /// </summary>
        /// <param name="name">
        /// Name the model uses to call the tool.
        /// </param>
        /// <param name="type">
        /// Tool type. Omit it for a custom function.
        /// </param>
        /// <param name="description">
        /// Tell the model what the tool does and when to use it.
        /// </param>
        /// <param name="inputSchema">
        /// JSON Schema for the function's arguments
        /// </param>
        /// <param name="deferLoading">
        /// Defer loading on clients and deployments that support client-side tool search
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnthropicMessagesRequestTool(
            string name,
            string? type,
            string? description,
            object? inputSchema,
            bool? deferLoading)
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.InputSchema = inputSchema;
            this.DeferLoading = deferLoading;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesRequestTool" /> class.
        /// </summary>
        public AnthropicMessagesRequestTool()
        {
        }

    }
}