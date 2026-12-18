#nullable enable

namespace Ollama
{
    public partial interface IOllamaClient
    {
        /// <summary>
        /// Generate OpenAI-compatible embeddings<br/>
        /// Generate embeddings from text with a local Ollama server.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/embeddings \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{"model":"embeddinggemma","input":"The sky is blue."}'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.OpenAIEmbeddingList> OpenaiCreateEmbeddingAsync(

            global::Ollama.OpenAIEmbeddingRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate OpenAI-compatible embeddings<br/>
        /// Generate embeddings from text with a local Ollama server.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/embeddings \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{"model":"embeddinggemma","input":"The sky is blue."}'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AutoSDKHttpResponse<global::Ollama.OpenAIEmbeddingList>> OpenaiCreateEmbeddingAsResponseAsync(

            global::Ollama.OpenAIEmbeddingRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate OpenAI-compatible embeddings<br/>
        /// Generate embeddings from text with a local Ollama server.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Ollama.OpenAIEmbeddingList> OpenaiCreateEmbeddingAsync(
            string model,
            global::Ollama.OneOf<string, global::System.Collections.Generic.IList<string>> input,
            global::Ollama.OpenAIEmbeddingRequestEncodingFormat? encodingFormat = default,
            int? dimensions = default,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}