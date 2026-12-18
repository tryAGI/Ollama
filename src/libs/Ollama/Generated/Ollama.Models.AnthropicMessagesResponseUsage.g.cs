
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Token counts for the message.
    /// </summary>
    public sealed partial class AnthropicMessagesResponseUsage
    {
        /// <summary>
        /// Number of input tokens reported for the request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int InputTokens { get; set; }

        /// <summary>
        /// Number of generated tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int OutputTokens { get; set; }

        /// <summary>
        /// Number of input tokens reused from cache, when reported.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_read_input_tokens")]
        public int? CacheReadInputTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesResponseUsage" /> class.
        /// </summary>
        /// <param name="inputTokens">
        /// Number of input tokens reported for the request.
        /// </param>
        /// <param name="outputTokens">
        /// Number of generated tokens.
        /// </param>
        /// <param name="cacheReadInputTokens">
        /// Number of input tokens reused from cache, when reported.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnthropicMessagesResponseUsage(
            int inputTokens,
            int outputTokens,
            int? cacheReadInputTokens)
        {
            this.InputTokens = inputTokens;
            this.OutputTokens = outputTokens;
            this.CacheReadInputTokens = cacheReadInputTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesResponseUsage" /> class.
        /// </summary>
        public AnthropicMessagesResponseUsage()
        {
        }

    }
}