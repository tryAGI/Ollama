
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class WebSearchRequest
    {
        /// <summary>
        /// Non-blank search query.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("query")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Query { get; set; }

        /// <summary>
        /// Maximum number of results to return. Zero uses the default. Values above 10 are capped at 10.<br/>
        /// Default Value: 3
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_results")]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WebSearchRequest" /> class.
        /// </summary>
        /// <param name="query">
        /// Non-blank search query.
        /// </param>
        /// <param name="maxResults">
        /// Maximum number of results to return. Zero uses the default. Values above 10 are capped at 10.<br/>
        /// Default Value: 3
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WebSearchRequest(
            string query,
            int? maxResults)
        {
            this.Query = query ?? throw new global::System.ArgumentNullException(nameof(query));
            this.MaxResults = maxResults;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WebSearchRequest" /> class.
        /// </summary>
        public WebSearchRequest()
        {
        }

    }
}