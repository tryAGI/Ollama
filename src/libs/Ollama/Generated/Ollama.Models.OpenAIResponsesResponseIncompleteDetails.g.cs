
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Explanation for an incomplete response, or null when no reason is supplied.
    /// </summary>
    public sealed partial class OpenAIResponsesResponseIncompleteDetails
    {
        /// <summary>
        /// Reason code supplied by the server for an incomplete response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseIncompleteDetails" /> class.
        /// </summary>
        /// <param name="reason">
        /// Reason code supplied by the server for an incomplete response.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesResponseIncompleteDetails(
            string? reason)
        {
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponseIncompleteDetails" /> class.
        /// </summary>
        public OpenAIResponsesResponseIncompleteDetails()
        {
        }

    }
}