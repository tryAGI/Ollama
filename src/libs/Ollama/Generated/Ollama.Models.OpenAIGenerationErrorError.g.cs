
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Details of the failed OpenAI-compatible request.
    /// </summary>
    public sealed partial class OpenAIGenerationErrorError
    {
        /// <summary>
        /// Human-readable explanation of the error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Error category, when supplied by the server.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Machine-readable error code, or null when the server does not assign one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>
        /// Request parameter or value associated with the error, when supplied.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("param")]
        public object? Param { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIGenerationErrorError" /> class.
        /// </summary>
        /// <param name="message">
        /// Human-readable explanation of the error.
        /// </param>
        /// <param name="type">
        /// Error category, when supplied by the server.
        /// </param>
        /// <param name="code">
        /// Machine-readable error code, or null when the server does not assign one.
        /// </param>
        /// <param name="param">
        /// Request parameter or value associated with the error, when supplied.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIGenerationErrorError(
            string message,
            string? type,
            string? code,
            object? param)
        {
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Type = type;
            this.Code = code;
            this.Param = param;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIGenerationErrorError" /> class.
        /// </summary>
        public OpenAIGenerationErrorError()
        {
        }

    }
}