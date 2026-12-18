
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAITextCompletionResponse
    {
        /// <summary>
        /// Unique identifier for the text completion.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Object type. The value is text_completion.
        /// </summary>
        /// <default>"text_completion"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string Object { get; set; } = "text_completion";

        /// <summary>
        /// Unix time in seconds
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Created { get; set; }

        /// <summary>
        /// Name of the model that generated the completion.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Backend fingerprint reported by the server, when available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_fingerprint")]
        public string? SystemFingerprint { get; set; }

        /// <summary>
        /// Generated text completions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("choices")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Ollama.OpenAITextCompletionResponseChoice> Choices { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::Ollama.OpenAIGenerationUsage? Usage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAITextCompletionResponse" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for the text completion.
        /// </param>
        /// <param name="created">
        /// Unix time in seconds
        /// </param>
        /// <param name="model">
        /// Name of the model that generated the completion.
        /// </param>
        /// <param name="choices">
        /// Generated text completions.
        /// </param>
        /// <param name="systemFingerprint">
        /// Backend fingerprint reported by the server, when available.
        /// </param>
        /// <param name="usage"></param>
        /// <param name="object">
        /// Object type. The value is text_completion.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAITextCompletionResponse(
            string id,
            int created,
            string model,
            global::System.Collections.Generic.IList<global::Ollama.OpenAITextCompletionResponseChoice> choices,
            string? systemFingerprint,
            global::Ollama.OpenAIGenerationUsage? usage,
            string @object = "text_completion")
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Object = @object;
            this.Created = created;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.SystemFingerprint = systemFingerprint;
            this.Choices = choices ?? throw new global::System.ArgumentNullException(nameof(choices));
            this.Usage = usage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAITextCompletionResponse" /> class.
        /// </summary>
        public OpenAITextCompletionResponse()
        {
        }

    }
}