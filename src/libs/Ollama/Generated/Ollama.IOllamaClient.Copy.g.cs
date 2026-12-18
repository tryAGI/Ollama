#nullable enable

namespace Ollama
{
    public partial interface IOllamaClient
    {
        /// <summary>
        /// Copy a model<br/>
        /// Copy a local model to a new name
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/api/copy -d '{<br/>
        ///   "source": "gemma4",<br/>
        ///   "destination": "gemma4-backup"<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.StatusResponse> CopyAsync(

            global::Ollama.CopyRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Copy a model<br/>
        /// Copy a local model to a new name
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/api/copy -d '{<br/>
        ///   "source": "gemma4",<br/>
        ///   "destination": "gemma4-backup"<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AutoSDKHttpResponse<global::Ollama.StatusResponse>> CopyAsResponseAsync(

            global::Ollama.CopyRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Copy a model<br/>
        /// Copy a local model to a new name
        /// </summary>
        /// <param name="source">
        /// Existing model name to copy from
        /// </param>
        /// <param name="destination">
        /// New model name to create
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Ollama.StatusResponse> CopyAsync(
            string source,
            string destination,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}