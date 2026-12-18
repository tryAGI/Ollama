
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Control what the server sends when streaming.
    /// </summary>
    public sealed partial class OpenAIGenerationOptionsStreamOptions
    {
        /// <summary>
        /// Include a final usage chunk when streaming<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_usage")]
        public bool? IncludeUsage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIGenerationOptionsStreamOptions" /> class.
        /// </summary>
        /// <param name="includeUsage">
        /// Include a final usage chunk when streaming<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIGenerationOptionsStreamOptions(
            bool? includeUsage)
        {
            this.IncludeUsage = includeUsage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIGenerationOptionsStreamOptions" /> class.
        /// </summary>
        public OpenAIGenerationOptionsStreamOptions()
        {
        }

    }
}