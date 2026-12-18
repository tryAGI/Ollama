
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIEmbeddingList
    {
        /// <summary>
        /// Object type. The value is list.
        /// </summary>
        /// <default>"list"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string Object { get; set; } = "list";

        /// <summary>
        /// Embedding result for each input, in input order.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Ollama.OpenAIEmbeddingListDataItem> Data { get; set; }

        /// <summary>
        /// Name of the model that generated the embeddings.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Input token counts for the embedding request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Ollama.OpenAIEmbeddingListUsage Usage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIEmbeddingList" /> class.
        /// </summary>
        /// <param name="data">
        /// Embedding result for each input, in input order.
        /// </param>
        /// <param name="model">
        /// Name of the model that generated the embeddings.
        /// </param>
        /// <param name="usage">
        /// Input token counts for the embedding request.
        /// </param>
        /// <param name="object">
        /// Object type. The value is list.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIEmbeddingList(
            global::System.Collections.Generic.IList<global::Ollama.OpenAIEmbeddingListDataItem> data,
            string model,
            global::Ollama.OpenAIEmbeddingListUsage usage,
            string @object = "list")
        {
            this.Object = @object;
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Usage = usage ?? throw new global::System.ArgumentNullException(nameof(usage));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIEmbeddingList" /> class.
        /// </summary>
        public OpenAIEmbeddingList()
        {
        }

    }
}