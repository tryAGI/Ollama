
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Breakdown of generated token usage.
    /// </summary>
    public sealed partial class OpenAIResponsesResponseUsageOutputTokensDetails
    {
        /// <summary>
        /// Number of generated reasoning tokens reported by the server.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning_tokens")]
        public int? ReasoningTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseUsageOutputTokensDetails" /> class.
        /// </summary>
        /// <param name="reasoningTokens">
        /// Number of generated reasoning tokens reported by the server.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesResponseUsageOutputTokensDetails(
            int? reasoningTokens)
        {
            this.ReasoningTokens = reasoningTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseUsageOutputTokensDetails" /> class.
        /// </summary>
        public OpenAIResponsesResponseUsageOutputTokensDetails()
        {
        }

    }
}