
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Details of the failed OpenAI-compatible request.
    /// </summary>
    public sealed partial class OpenAIModelEndpointErrorError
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
        /// Name of the associated request parameter, or null when none is identified.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("param")]
        public string? Param { get; set; }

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
        /// Initializes a new instance of the <see cref="OpenAIModelEndpointErrorError" /> class.
        /// </summary>
        /// <param name="message">
        /// Human-readable explanation of the error.
        /// </param>
        /// <param name="type">
        /// Error category reported by the server.
        /// </param>
        /// <param name="param">
        /// Name of the associated request parameter, or null when none is identified.
        /// </param>
        /// <param name="code">
        /// Machine-readable error code, or null when the server does not assign one.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIModelEndpointErrorError(
            string message,
            string type,
            string? param,
            string? code)
        {
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Param = param;
            this.Code = code;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIModelEndpointErrorError" /> class.
        /// </summary>
        public OpenAIModelEndpointErrorError()
        {
        }

    }
}