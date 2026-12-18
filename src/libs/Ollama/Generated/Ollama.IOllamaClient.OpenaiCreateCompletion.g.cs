#nullable enable

namespace Ollama
{
    public partial interface IOllamaClient
    {
        /// <summary>
        /// Create a text completion<br/>
        /// Complete a text prompt.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/completions \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{<br/>
        ///   "model": "gemma4:31b",<br/>
        ///   "prompt": "Finish this sentence: The sky is",<br/>
        ///   "max_tokens": 16<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.OpenAITextCompletionResponse> OpenaiCreateCompletionAsync(

            global::Ollama.OpenAITextCompletionRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a text completion<br/>
        /// Complete a text prompt.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/completions \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{<br/>
        ///   "model": "gemma4:31b",<br/>
        ///   "prompt": "Finish this sentence: The sky is",<br/>
        ///   "max_tokens": 16<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AutoSDKHttpResponse<global::Ollama.OpenAITextCompletionResponse>> OpenaiCreateCompletionAsResponseAsync(

            global::Ollama.OpenAITextCompletionRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a text completion<br/>
        /// Complete a text prompt.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Ollama.OpenAITextCompletionResponse> OpenaiCreateCompletionAsync(
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}