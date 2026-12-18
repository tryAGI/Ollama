
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnthropicMessagesResponseContentItem
    {
        /// <summary>
        /// Output block type such as text, tool_use, or thinking
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// Assistant text in a text block.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// Tool call identifier for a tool_use block.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Name of the requested tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Arguments to pass to the tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        public object? Input { get; set; }

        /// <summary>
        /// Reasoning text from a model that exposes its thinking.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thinking")]
        public string? Thinking { get; set; }

        /// <summary>
        /// Thinking block signature, when returned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("signature")]
        public string? Signature { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesResponseContentItem" /> class.
        /// </summary>
        /// <param name="type">
        /// Output block type such as text, tool_use, or thinking
        /// </param>
        /// <param name="text">
        /// Assistant text in a text block.
        /// </param>
        /// <param name="id">
        /// Tool call identifier for a tool_use block.
        /// </param>
        /// <param name="name">
        /// Name of the requested tool.
        /// </param>
        /// <param name="input">
        /// Arguments to pass to the tool.
        /// </param>
        /// <param name="thinking">
        /// Reasoning text from a model that exposes its thinking.
        /// </param>
        /// <param name="signature">
        /// Thinking block signature, when returned.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnthropicMessagesResponseContentItem(
            string type,
            string? text,
            string? id,
            string? name,
            object? input,
            string? thinking,
            string? signature)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Text = text;
            this.Id = id;
            this.Name = name;
            this.Input = input;
            this.Thinking = thinking;
            this.Signature = signature;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesResponseContentItem" /> class.
        /// </summary>
        public AnthropicMessagesResponseContentItem()
        {
        }

    }
}