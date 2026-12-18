
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Settings for the generated text.
    /// </summary>
    public sealed partial class OpenAIResponsesRequestText
    {
        /// <summary>
        /// Format for the generated text, such as text or json_schema.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        public global::Ollama.OpenAIResponsesRequestTextFormat? Format { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesRequestText" /> class.
        /// </summary>
        /// <param name="format">
        /// Format for the generated text, such as text or json_schema.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesRequestText(
            global::Ollama.OpenAIResponsesRequestTextFormat? format)
        {
            this.Format = format;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesRequestText" /> class.
        /// </summary>
        public OpenAIResponsesRequestText()
        {
        }

    }
}