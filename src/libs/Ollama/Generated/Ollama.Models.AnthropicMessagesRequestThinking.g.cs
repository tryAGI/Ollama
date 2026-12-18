
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Control extended thinking for supported models. With `enabled`, the local server honors `output_config.effort` if the model supports that effort and it keeps thinking on. With `disabled`, the local server applies the model's disabled thinking behavior regardless of `output_config.effort`.
    /// </summary>
    public sealed partial class AnthropicMessagesRequestThinking
    {
        /// <summary>
        /// Use `adaptive` to follow `output_config.effort` or the model default. Use `enabled` or `disabled` to turn thinking on or off.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.AnthropicMessagesRequestThinkingTypeJsonConverter))]
        public global::Ollama.AnthropicMessagesRequestThinkingType? Type { get; set; }

        /// <summary>
        /// Accepted for compatibility. The local server does not enforce this budget.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("budget_tokens")]
        public int? BudgetTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesRequestThinking" /> class.
        /// </summary>
        /// <param name="type">
        /// Use `adaptive` to follow `output_config.effort` or the model default. Use `enabled` or `disabled` to turn thinking on or off.
        /// </param>
        /// <param name="budgetTokens">
        /// Accepted for compatibility. The local server does not enforce this budget.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnthropicMessagesRequestThinking(
            global::Ollama.AnthropicMessagesRequestThinkingType? type,
            int? budgetTokens)
        {
            this.Type = type;
            this.BudgetTokens = budgetTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesRequestThinking" /> class.
        /// </summary>
        public AnthropicMessagesRequestThinking()
        {
        }

    }
}