
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIResponsesResponse
    {
        /// <summary>
        /// Unique identifier for this response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Object type. The value is response.
        /// </summary>
        /// <default>"response"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string Object { get; set; } = "response";

        /// <summary>
        /// Unix time in seconds
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CreatedAt { get; set; }

        /// <summary>
        /// Unix time in seconds when the response completed, or null while unavailable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("completed_at")]
        public int? CompletedAt { get; set; }

        /// <summary>
        /// State of the response. A final response can be completed, incomplete, or failed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Status { get; set; }

        /// <summary>
        /// Name of the model that generated the response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Ordered items produced by the model. Read content for a message, name, call_id, and arguments for a function_call, and summary for a reasoning item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesResponseOutputItem> Output { get; set; }

        /// <summary>
        /// Information about a failed response, or null when no error was reported.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public global::Ollama.OpenAIResponsesResponseError? Error { get; set; }

        /// <summary>
        /// Explanation for an incomplete response, or null when no reason is supplied.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("incomplete_details")]
        public global::Ollama.OpenAIResponsesResponseIncompleteDetails? IncompleteDetails { get; set; }

        /// <summary>
        /// Token counts for the response, or null when usage is unavailable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::Ollama.OpenAIResponsesResponseUsage? Usage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponse" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for this response.
        /// </param>
        /// <param name="createdAt">
        /// Unix time in seconds
        /// </param>
        /// <param name="status">
        /// State of the response. A final response can be completed, incomplete, or failed.
        /// </param>
        /// <param name="model">
        /// Name of the model that generated the response.
        /// </param>
        /// <param name="output">
        /// Ordered items produced by the model. Read content for a message, name, call_id, and arguments for a function_call, and summary for a reasoning item.
        /// </param>
        /// <param name="completedAt">
        /// Unix time in seconds when the response completed, or null while unavailable.
        /// </param>
        /// <param name="error">
        /// Information about a failed response, or null when no error was reported.
        /// </param>
        /// <param name="incompleteDetails">
        /// Explanation for an incomplete response, or null when no reason is supplied.
        /// </param>
        /// <param name="usage">
        /// Token counts for the response, or null when usage is unavailable.
        /// </param>
        /// <param name="object">
        /// Object type. The value is response.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesResponse(
            string id,
            int createdAt,
            string status,
            string model,
            global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesResponseOutputItem> output,
            int? completedAt,
            global::Ollama.OpenAIResponsesResponseError? error,
            global::Ollama.OpenAIResponsesResponseIncompleteDetails? incompleteDetails,
            global::Ollama.OpenAIResponsesResponseUsage? usage,
            string @object = "response")
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Object = @object;
            this.CreatedAt = createdAt;
            this.CompletedAt = completedAt;
            this.Status = status ?? throw new global::System.ArgumentNullException(nameof(status));
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Output = output ?? throw new global::System.ArgumentNullException(nameof(output));
            this.Error = error;
            this.IncompleteDetails = incompleteDetails;
            this.Usage = usage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesResponse" /> class.
        /// </summary>
        public OpenAIResponsesResponse()
        {
        }

    }
}