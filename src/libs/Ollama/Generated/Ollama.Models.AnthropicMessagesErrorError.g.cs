
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Details of the failed Anthropic-compatible request.
    /// </summary>
    public sealed partial class AnthropicMessagesErrorError
    {
        /// <summary>
        /// Error category. Common values include invalid_request_error, authentication_error, permission_error, not_found_error, rate_limit_error, overloaded_error, and api_error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// Human-readable explanation of the error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesErrorError" /> class.
        /// </summary>
        /// <param name="type">
        /// Error category. Common values include invalid_request_error, authentication_error, permission_error, not_found_error, rate_limit_error, overloaded_error, and api_error.
        /// </param>
        /// <param name="message">
        /// Human-readable explanation of the error.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnthropicMessagesErrorError(
            string type,
            string message)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesErrorError" /> class.
        /// </summary>
        public AnthropicMessagesErrorError()
        {
        }

    }
}