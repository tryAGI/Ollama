
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIResponsesRequestTool
    {
        /// <summary>
        /// Use `function` for a custom function or `web_search` for built-in search.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// Name the model uses to call the function.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Tell the model what the tool does and when to use it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// JSON Schema for function arguments.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parameters")]
        public object? Parameters { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesRequestTool" /> class.
        /// </summary>
        /// <param name="type">
        /// Use `function` for a custom function or `web_search` for built-in search.
        /// </param>
        /// <param name="name">
        /// Name the model uses to call the function.
        /// </param>
        /// <param name="description">
        /// Tell the model what the tool does and when to use it.
        /// </param>
        /// <param name="parameters">
        /// JSON Schema for function arguments.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesRequestTool(
            string type,
            string? name,
            string? description,
            object? parameters)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Name = name;
            this.Description = description;
            this.Parameters = parameters;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesRequestTool" /> class.
        /// </summary>
        public OpenAIResponsesRequestTool()
        {
        }

    }
}