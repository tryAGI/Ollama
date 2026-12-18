
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIEmbeddingListDataItem
    {
        /// <summary>
        /// Object type. The value is embedding.
        /// </summary>
        /// <default>"embedding"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string Object { get; set; } = "embedding";

        /// <summary>
        /// Zero-based position of the input in the batch.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Index { get; set; }

        /// <summary>
        /// Vector as a JSON array of numbers or a base64 string of little-endian float32 values, according to encoding_format.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("embedding")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OneOfJsonConverter<global::System.Collections.Generic.IList<float>, string>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Ollama.OneOf<global::System.Collections.Generic.IList<float>, string> Embedding { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIEmbeddingListDataItem" /> class.
        /// </summary>
        /// <param name="index">
        /// Zero-based position of the input in the batch.
        /// </param>
        /// <param name="embedding">
        /// Vector as a JSON array of numbers or a base64 string of little-endian float32 values, according to encoding_format.
        /// </param>
        /// <param name="object">
        /// Object type. The value is embedding.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIEmbeddingListDataItem(
            int index,
            global::Ollama.OneOf<global::System.Collections.Generic.IList<float>, string> embedding,
            string @object = "embedding")
        {
            this.Object = @object;
            this.Index = index;
            this.Embedding = embedding;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIEmbeddingListDataItem" /> class.
        /// </summary>
        public OpenAIEmbeddingListDataItem()
        {
        }

    }
}