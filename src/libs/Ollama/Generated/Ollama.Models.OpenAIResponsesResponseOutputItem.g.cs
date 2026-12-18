
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIResponsesResponseOutputItem
    {
        /// <summary>
        /// Unique identifier of the output item within the response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Item kind. A message contains assistant text, a function_call requests a tool, and a reasoning item supplies a summary when available. Supported tool types can emit additional items.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// State of the item, when provided.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string? Status { get; set; }

        /// <summary>
        /// Sender role for a message item, usually assistant.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public string? Role { get; set; }

        /// <summary>
        /// Content parts of an assistant message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesResponseOutputItemContentItem>? Content { get; set; }

        /// <summary>
        /// Identifier to include in the function_call_output item that returns the result of this call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        public string? CallId { get; set; }

        /// <summary>
        /// Name of the requested function.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// JSON-encoded arguments for a function call or an object for a tool search
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("arguments")]
        public string? Arguments { get; set; }

        /// <summary>
        /// Summary parts returned for a reasoning item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesResponseOutputItemSummaryItem>? Summary { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseOutputItem" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the output item within the response.
        /// </param>
        /// <param name="type">
        /// Item kind. A message contains assistant text, a function_call requests a tool, and a reasoning item supplies a summary when available. Supported tool types can emit additional items.
        /// </param>
        /// <param name="status">
        /// State of the item, when provided.
        /// </param>
        /// <param name="role">
        /// Sender role for a message item, usually assistant.
        /// </param>
        /// <param name="content">
        /// Content parts of an assistant message.
        /// </param>
        /// <param name="callId">
        /// Identifier to include in the function_call_output item that returns the result of this call.
        /// </param>
        /// <param name="name">
        /// Name of the requested function.
        /// </param>
        /// <param name="arguments">
        /// JSON-encoded arguments for a function call or an object for a tool search
        /// </param>
        /// <param name="summary">
        /// Summary parts returned for a reasoning item.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesResponseOutputItem(
            string id,
            string type,
            string? status,
            string? role,
            global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesResponseOutputItemContentItem>? content,
            string? callId,
            string? name,
            string? arguments,
            global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesResponseOutputItemSummaryItem>? summary)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Status = status;
            this.Role = role;
            this.Content = content;
            this.CallId = callId;
            this.Name = name;
            this.Arguments = arguments;
            this.Summary = summary;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseOutputItem" /> class.
        /// </summary>
        public OpenAIResponsesResponseOutputItem()
        {
        }

    }
}