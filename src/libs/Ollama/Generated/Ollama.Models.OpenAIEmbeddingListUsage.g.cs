
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Input token counts for the embedding request.
    /// </summary>
    public sealed partial class OpenAIEmbeddingListUsage
    {
        /// <summary>
        /// Number of input tokens processed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int PromptTokens { get; set; }

        /// <summary>
        /// Same as `prompt_tokens` for embeddings.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int TotalTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIEmbeddingListUsage" /> class.
        /// </summary>
        /// <param name="promptTokens">
        /// Number of input tokens processed.
        /// </param>
        /// <param name="totalTokens">
        /// Same as `prompt_tokens` for embeddings.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIEmbeddingListUsage(
            int promptTokens,
            int totalTokens)
        {
            this.PromptTokens = promptTokens;
            this.TotalTokens = totalTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIEmbeddingListUsage" /> class.
        /// </summary>
        public OpenAIEmbeddingListUsage()
        {
        }

    }
}