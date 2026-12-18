
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIResponsesInputMessage
    {
        /// <summary>
        /// Omit `type` to send a message using `role` and `content`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Sender role for the message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Role { get; set; }

        /// <summary>
        /// Message text or content parts such as `input_text` and `input_image`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<object>>))]
        public global::Ollama.OneOf<string, global::System.Collections.Generic.IList<object>>? Content { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesInputMessage" /> class.
        /// </summary>
        /// <param name="role">
        /// Sender role for the message.
        /// </param>
        /// <param name="type">
        /// Omit `type` to send a message using `role` and `content`.
        /// </param>
        /// <param name="content">
        /// Message text or content parts such as `input_text` and `input_image`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesInputMessage(
            string role,
            string? type,
            global::Ollama.OneOf<string, global::System.Collections.Generic.IList<object>>? content)
        {
            this.Type = type;
            this.Role = role ?? throw new global::System.ArgumentNullException(nameof(role));
            this.Content = content;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesInputMessage" /> class.
        /// </summary>
        public OpenAIResponsesInputMessage()
        {
        }

    }
}