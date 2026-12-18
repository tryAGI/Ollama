
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIChatCompletionRequestVariant2Message
    {
        /// <summary>
        /// Role of the sender. Common roles are system, user, assistant, and tool. Support for additional roles depends on the model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Role { get; set; }

        /// <summary>
        /// Text, multimodal parts, or null for a tool call
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Ollama.OpenAIChatContentPart>>))]
        public global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.OpenAIChatContentPart>>? Content { get; set; }

        /// <summary>
        /// Optional name for the sender. For a tool result, this can identify the function that produced it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Reasoning text from an earlier assistant message, when available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning")]
        public string? Reasoning { get; set; }

        /// <summary>
        /// Tool calls emitted by an earlier assistant message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_calls")]
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIChatToolCall>? ToolCalls { get; set; }

        /// <summary>
        /// ID of the assistant tool call answered by this tool message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_call_id")]
        public string? ToolCallId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionRequestVariant2Message" /> class.
        /// </summary>
        /// <param name="role">
        /// Role of the sender. Common roles are system, user, assistant, and tool. Support for additional roles depends on the model.
        /// </param>
        /// <param name="content">
        /// Text, multimodal parts, or null for a tool call
        /// </param>
        /// <param name="name">
        /// Optional name for the sender. For a tool result, this can identify the function that produced it.
        /// </param>
        /// <param name="reasoning">
        /// Reasoning text from an earlier assistant message, when available.
        /// </param>
        /// <param name="toolCalls">
        /// Tool calls emitted by an earlier assistant message.
        /// </param>
        /// <param name="toolCallId">
        /// ID of the assistant tool call answered by this tool message.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIChatCompletionRequestVariant2Message(
            string role,
            global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.OpenAIChatContentPart>>? content,
            string? name,
            string? reasoning,
            global::System.Collections.Generic.IList<global::Ollama.OpenAIChatToolCall>? toolCalls,
            string? toolCallId)
        {
            this.Role = role ?? throw new global::System.ArgumentNullException(nameof(role));
            this.Content = content;
            this.Name = name;
            this.Reasoning = reasoning;
            this.ToolCalls = toolCalls;
            this.ToolCallId = toolCallId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionRequestVariant2Message" /> class.
        /// </summary>
        public OpenAIChatCompletionRequestVariant2Message()
        {
        }

    }
}