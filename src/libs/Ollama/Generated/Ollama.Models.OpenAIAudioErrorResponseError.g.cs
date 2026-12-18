
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Details of the failed audio request.
    /// </summary>
    public sealed partial class OpenAIAudioErrorResponseError
    {
        /// <summary>
        /// Human-readable explanation of the error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Error category reported by the server.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// Parameter associated with the error. Local audio errors return null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("param")]
        public object? Param { get; set; }

        /// <summary>
        /// Machine-readable error code, or null when the server does not assign one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIAudioErrorResponseError" /> class.
        /// </summary>
        /// <param name="message">
        /// Human-readable explanation of the error.
        /// </param>
        /// <param name="type">
        /// Error category reported by the server.
        /// </param>
        /// <param name="param">
        /// Parameter associated with the error. Local audio errors return null.
        /// </param>
        /// <param name="code">
        /// Machine-readable error code, or null when the server does not assign one.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIAudioErrorResponseError(
            string message,
            string type,
            object? param,
            string? code)
        {
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Param = param;
            this.Code = code;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIAudioErrorResponseError" /> class.
        /// </summary>
        public OpenAIAudioErrorResponseError()
        {
        }

    }
}