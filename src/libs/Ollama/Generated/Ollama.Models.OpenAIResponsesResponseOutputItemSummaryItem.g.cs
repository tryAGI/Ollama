
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIResponsesResponseOutputItemSummaryItem
    {
        /// <summary>
        /// Type of summary part, such as summary_text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Reasoning summary text for this part.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseOutputItemSummaryItem" /> class.
        /// </summary>
        /// <param name="type">
        /// Type of summary part, such as summary_text.
        /// </param>
        /// <param name="text">
        /// Reasoning summary text for this part.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesResponseOutputItemSummaryItem(
            string? type,
            string? text)
        {
            this.Type = type;
            this.Text = text;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseOutputItemSummaryItem" /> class.
        /// </summary>
        public OpenAIResponsesResponseOutputItemSummaryItem()
        {
        }

    }
}