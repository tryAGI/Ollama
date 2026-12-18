
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnthropicMessagesError
    {
        /// <summary>
        /// Object type. The value is error.
        /// </summary>
        /// <default>"error"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "error";

        /// <summary>
        /// Details of the failed Anthropic-compatible request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Ollama.AnthropicMessagesErrorError Error { get; set; }

        /// <summary>
        /// Request identifier, when issued.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesError" /> class.
        /// </summary>
        /// <param name="error">
        /// Details of the failed Anthropic-compatible request.
        /// </param>
        /// <param name="requestId">
        /// Request identifier, when issued.
        /// </param>
        /// <param name="type">
        /// Object type. The value is error.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnthropicMessagesError(
            global::Ollama.AnthropicMessagesErrorError error,
            string? requestId,
            string type = "error")
        {
            this.Type = type;
            this.Error = error ?? throw new global::System.ArgumentNullException(nameof(error));
            this.RequestId = requestId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesError" /> class.
        /// </summary>
        public AnthropicMessagesError()
        {
        }

        /// <summary>
        /// Creates a new <see cref="AnthropicMessagesError"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static AnthropicMessagesError FromError(global::Ollama.AnthropicMessagesErrorError error)
        {
            return new AnthropicMessagesError
            {
                Error = error,
            };
        }

    }
}