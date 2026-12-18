
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIResponsesFunctionCallOutputOutputVariant2Item
    {
        /// <summary>
        /// Content part type, such as `input_text`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// Text for a text content part.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesFunctionCallOutputOutputVariant2Item" /> class.
        /// </summary>
        /// <param name="type">
        /// Content part type, such as `input_text`.
        /// </param>
        /// <param name="text">
        /// Text for a text content part.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesFunctionCallOutputOutputVariant2Item(
            string type,
            string? text)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Text = text;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesFunctionCallOutputOutputVariant2Item" /> class.
        /// </summary>
        public OpenAIResponsesFunctionCallOutputOutputVariant2Item()
        {
        }

    }
}