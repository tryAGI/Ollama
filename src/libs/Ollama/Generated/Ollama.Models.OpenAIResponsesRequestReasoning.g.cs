
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Reasoning settings for a model. An explicit Ollama think value takes precedence over reasoning.effort on the local server.
    /// </summary>
    public sealed partial class OpenAIResponsesRequestReasoning
    {
        /// <summary>
        /// Model-defined reasoning level or a supported compatibility alias.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effort")]
        public string? Effort { get; set; }

        /// <summary>
        /// Summary preference accepted and echoed for compatibility. On the local server, the model determines the reasoning content returned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public string? Summary { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesRequestReasoning" /> class.
        /// </summary>
        /// <param name="effort">
        /// Model-defined reasoning level or a supported compatibility alias.
        /// </param>
        /// <param name="summary">
        /// Summary preference accepted and echoed for compatibility. On the local server, the model determines the reasoning content returned.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesRequestReasoning(
            string? effort,
            string? summary)
        {
            this.Effort = effort;
            this.Summary = summary;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesRequestReasoning" /> class.
        /// </summary>
        public OpenAIResponsesRequestReasoning()
        {
        }

    }
}