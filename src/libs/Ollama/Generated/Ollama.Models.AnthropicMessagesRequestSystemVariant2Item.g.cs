
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnthropicMessagesRequestSystemVariant2Item
    {
        /// <summary>
        /// Type of system content block. Use text.
        /// </summary>
        /// <default>"text"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "text";

        /// <summary>
        /// Instructions in the system content block.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesRequestSystemVariant2Item" /> class.
        /// </summary>
        /// <param name="text">
        /// Instructions in the system content block.
        /// </param>
        /// <param name="type">
        /// Type of system content block. Use text.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnthropicMessagesRequestSystemVariant2Item(
            string text,
            string type = "text")
        {
            this.Type = type;
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesRequestSystemVariant2Item" /> class.
        /// </summary>
        public AnthropicMessagesRequestSystemVariant2Item()
        {
        }

        /// <summary>
        /// Creates a new <see cref="AnthropicMessagesRequestSystemVariant2Item"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static AnthropicMessagesRequestSystemVariant2Item FromText(string text)
        {
            return new AnthropicMessagesRequestSystemVariant2Item
            {
                Text = text,
            };
        }

    }
}