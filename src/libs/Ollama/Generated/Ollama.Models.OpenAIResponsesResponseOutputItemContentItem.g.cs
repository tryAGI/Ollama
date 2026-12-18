
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIResponsesResponseOutputItemContentItem
    {
        /// <summary>
        /// Kind of message content, such as output_text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Text generated for the content part.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseOutputItemContentItem" /> class.
        /// </summary>
        /// <param name="type">
        /// Kind of message content, such as output_text.
        /// </param>
        /// <param name="text">
        /// Text generated for the content part.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesResponseOutputItemContentItem(
            string? type,
            string? text)
        {
            this.Type = type;
            this.Text = text;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseOutputItemContentItem" /> class.
        /// </summary>
        public OpenAIResponsesResponseOutputItemContentItem()
        {
        }

    }
}