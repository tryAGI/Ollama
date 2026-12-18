
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Token counts for the response, or null when usage is unavailable.
    /// </summary>
    public sealed partial class OpenAIResponsesResponseUsage
    {
        /// <summary>
        /// Number of input tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens")]
        public int? InputTokens { get; set; }

        /// <summary>
        /// Number of generated tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_tokens")]
        public int? OutputTokens { get; set; }

        /// <summary>
        /// Sum of input and output tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_tokens")]
        public int? TotalTokens { get; set; }

        /// <summary>
        /// Breakdown of input token usage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens_details")]
        public global::Ollama.OpenAIResponsesResponseUsageInputTokensDetails? InputTokensDetails { get; set; }

        /// <summary>
        /// Breakdown of generated token usage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_tokens_details")]
        public global::Ollama.OpenAIResponsesResponseUsageOutputTokensDetails? OutputTokensDetails { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseUsage" /> class.
        /// </summary>
        /// <param name="inputTokens">
        /// Number of input tokens.
        /// </param>
        /// <param name="outputTokens">
        /// Number of generated tokens.
        /// </param>
        /// <param name="totalTokens">
        /// Sum of input and output tokens.
        /// </param>
        /// <param name="inputTokensDetails">
        /// Breakdown of input token usage.
        /// </param>
        /// <param name="outputTokensDetails">
        /// Breakdown of generated token usage.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesResponseUsage(
            int? inputTokens,
            int? outputTokens,
            int? totalTokens,
            global::Ollama.OpenAIResponsesResponseUsageInputTokensDetails? inputTokensDetails,
            global::Ollama.OpenAIResponsesResponseUsageOutputTokensDetails? outputTokensDetails)
        {
            this.InputTokens = inputTokens;
            this.OutputTokens = outputTokens;
            this.TotalTokens = totalTokens;
            this.InputTokensDetails = inputTokensDetails;
            this.OutputTokensDetails = outputTokensDetails;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseUsage" /> class.
        /// </summary>
        public OpenAIResponsesResponseUsage()
        {
        }

    }
}