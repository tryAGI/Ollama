
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIEmbeddingRequest
    {
        /// <summary>
        /// Name of a local embedding model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Text or a non-empty batch of texts to embed. Pre-tokenized inputs are unsupported.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Ollama.OneOf<string, global::System.Collections.Generic.IList<string>> Input { get; set; }

        /// <summary>
        /// Return each vector as an array of numbers or a base64-encoded sequence of little-endian float32 values.<br/>
        /// Default Value: float
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("encoding_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OpenAIEmbeddingRequestEncodingFormatJsonConverter))]
        public global::Ollama.OpenAIEmbeddingRequestEncodingFormat? EncodingFormat { get; set; }

        /// <summary>
        /// Set `dimensions` to a positive, model-supported vector length. Omit `dimensions` or set it to `0` to return the full vector.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dimensions")]
        public int? Dimensions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIEmbeddingRequest" /> class.
        /// </summary>
        /// <param name="model">
        /// Name of a local embedding model.
        /// </param>
        /// <param name="input">
        /// Text or a non-empty batch of texts to embed. Pre-tokenized inputs are unsupported.
        /// </param>
        /// <param name="encodingFormat">
        /// Return each vector as an array of numbers or a base64-encoded sequence of little-endian float32 values.<br/>
        /// Default Value: float
        /// </param>
        /// <param name="dimensions">
        /// Set `dimensions` to a positive, model-supported vector length. Omit `dimensions` or set it to `0` to return the full vector.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIEmbeddingRequest(
            string model,
            global::Ollama.OneOf<string, global::System.Collections.Generic.IList<string>> input,
            global::Ollama.OpenAIEmbeddingRequestEncodingFormat? encodingFormat,
            int? dimensions)
        {
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Input = input;
            this.EncodingFormat = encodingFormat;
            this.Dimensions = dimensions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIEmbeddingRequest" /> class.
        /// </summary>
        public OpenAIEmbeddingRequest()
        {
        }

    }
}