
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnthropicMessagesRequestMessage
    {
        /// <summary>
        /// Role of the sender. Use user for a user turn or assistant for an earlier model turn.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.AnthropicMessagesRequestMessageRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Ollama.AnthropicMessagesRequestMessageRole Role { get; set; }

        /// <summary>
        /// Text or an array of content blocks for the message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Ollama.AnthropicMessageInputBlock>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.AnthropicMessageInputBlock>> Content { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesRequestMessage" /> class.
        /// </summary>
        /// <param name="role">
        /// Role of the sender. Use user for a user turn or assistant for an earlier model turn.
        /// </param>
        /// <param name="content">
        /// Text or an array of content blocks for the message.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnthropicMessagesRequestMessage(
            global::Ollama.AnthropicMessagesRequestMessageRole role,
            global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.AnthropicMessageInputBlock>> content)
        {
            this.Role = role;
            this.Content = content;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesRequestMessage" /> class.
        /// </summary>
        public AnthropicMessagesRequestMessage()
        {
        }

    }
}