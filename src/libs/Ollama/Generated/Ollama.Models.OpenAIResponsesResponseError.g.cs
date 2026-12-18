
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Information about a failed response, or null when no error was reported.
    /// </summary>
    public sealed partial class OpenAIResponsesResponseError
    {
        /// <summary>
        /// Machine-readable error code.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>
        /// Explanation of the failure.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseError" /> class.
        /// </summary>
        /// <param name="code">
        /// Machine-readable error code.
        /// </param>
        /// <param name="message">
        /// Explanation of the failure.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesResponseError(
            string? code,
            string? message)
        {
            this.Code = code;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseError" /> class.
        /// </summary>
        public OpenAIResponsesResponseError()
        {
        }

    }
}