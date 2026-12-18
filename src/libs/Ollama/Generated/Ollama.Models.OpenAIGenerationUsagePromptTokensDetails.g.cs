
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Additional information about prompt token usage, when available.
    /// </summary>
    public sealed partial class OpenAIGenerationUsagePromptTokensDetails
    {
        /// <summary>
        /// Number of prompt tokens reused from cache.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cached_tokens")]
        public int? CachedTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIGenerationUsagePromptTokensDetails" /> class.
        /// </summary>
        /// <param name="cachedTokens">
        /// Number of prompt tokens reused from cache.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIGenerationUsagePromptTokensDetails(
            int? cachedTokens)
        {
            this.CachedTokens = cachedTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIGenerationUsagePromptTokensDetails" /> class.
        /// </summary>
        public OpenAIGenerationUsagePromptTokensDetails()
        {
        }

    }
}