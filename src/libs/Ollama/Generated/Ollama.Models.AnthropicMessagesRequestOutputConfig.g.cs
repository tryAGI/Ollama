
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Set the model's reasoning effort through `effort`.
    /// </summary>
    public sealed partial class AnthropicMessagesRequestOutputConfig
    {
        /// <summary>
        /// Model-defined reasoning level. The local server can also recognize legacy effort names for models without level metadata.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effort")]
        public string? Effort { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesRequestOutputConfig" /> class.
        /// </summary>
        /// <param name="effort">
        /// Model-defined reasoning level. The local server can also recognize legacy effort names for models without level metadata.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnthropicMessagesRequestOutputConfig(
            string? effort)
        {
            this.Effort = effort;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesRequestOutputConfig" /> class.
        /// </summary>
        public AnthropicMessagesRequestOutputConfig()
        {
        }

    }
}