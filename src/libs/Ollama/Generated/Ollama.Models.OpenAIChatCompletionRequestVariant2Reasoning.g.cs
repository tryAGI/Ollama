
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Reasoning settings for a model. This object takes precedence over reasoning_effort.
    /// </summary>
    public sealed partial class OpenAIChatCompletionRequestVariant2Reasoning
    {
        /// <summary>
        /// Model-defined reasoning level or a supported compatibility alias. Omit this field to use the model's default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effort")]
        public string? Effort { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionRequestVariant2Reasoning" /> class.
        /// </summary>
        /// <param name="effort">
        /// Model-defined reasoning level or a supported compatibility alias. Omit this field to use the model's default.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIChatCompletionRequestVariant2Reasoning(
            string? effort)
        {
            this.Effort = effort;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionRequestVariant2Reasoning" /> class.
        /// </summary>
        public OpenAIChatCompletionRequestVariant2Reasoning()
        {
        }

    }
}