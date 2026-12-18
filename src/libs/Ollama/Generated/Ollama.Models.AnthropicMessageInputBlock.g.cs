
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnthropicMessageInputBlock
    {
        /// <summary>
        /// Input block type such as text, image, tool_use, tool_result, or thinking
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// Text of a text content block.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// Base64 image source for vision-capable models
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public global::Ollama.AnthropicMessageInputBlockSource? Source { get; set; }

        /// <summary>
        /// Identifier of a tool call in an assistant message
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Function name for a tool_use block
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Arguments for a tool_use block
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        public object? Input { get; set; }

        /// <summary>
        /// Identifier of the tool_use block that a tool_result answers
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_use_id")]
        public string? ToolUseId { get; set; }

        /// <summary>
        /// Text or content blocks for a tool_result
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<object>>))]
        public global::Ollama.OneOf<string, global::System.Collections.Generic.IList<object>>? Content { get; set; }

        /// <summary>
        /// Indicates that a tool result reports a failure.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_error")]
        public bool? IsError { get; set; }

        /// <summary>
        /// Reasoning text from an earlier assistant message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thinking")]
        public string? Thinking { get; set; }

        /// <summary>
        /// Thinking signature supplied with an earlier assistant block, when available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("signature")]
        public string? Signature { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessageInputBlock" /> class.
        /// </summary>
        /// <param name="type">
        /// Input block type such as text, image, tool_use, tool_result, or thinking
        /// </param>
        /// <param name="text">
        /// Text of a text content block.
        /// </param>
        /// <param name="source">
        /// Base64 image source for vision-capable models
        /// </param>
        /// <param name="id">
        /// Identifier of a tool call in an assistant message
        /// </param>
        /// <param name="name">
        /// Function name for a tool_use block
        /// </param>
        /// <param name="input">
        /// Arguments for a tool_use block
        /// </param>
        /// <param name="toolUseId">
        /// Identifier of the tool_use block that a tool_result answers
        /// </param>
        /// <param name="content">
        /// Text or content blocks for a tool_result
        /// </param>
        /// <param name="isError">
        /// Indicates that a tool result reports a failure.
        /// </param>
        /// <param name="thinking">
        /// Reasoning text from an earlier assistant message.
        /// </param>
        /// <param name="signature">
        /// Thinking signature supplied with an earlier assistant block, when available.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnthropicMessageInputBlock(
            string type,
            string? text,
            global::Ollama.AnthropicMessageInputBlockSource? source,
            string? id,
            string? name,
            object? input,
            string? toolUseId,
            global::Ollama.OneOf<string, global::System.Collections.Generic.IList<object>>? content,
            bool? isError,
            string? thinking,
            string? signature)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Text = text;
            this.Source = source;
            this.Id = id;
            this.Name = name;
            this.Input = input;
            this.ToolUseId = toolUseId;
            this.Content = content;
            this.IsError = isError;
            this.Thinking = thinking;
            this.Signature = signature;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessageInputBlock" /> class.
        /// </summary>
        public AnthropicMessageInputBlock()
        {
        }

    }
}