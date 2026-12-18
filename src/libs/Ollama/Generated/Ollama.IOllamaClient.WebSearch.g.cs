#nullable enable

namespace Ollama
{
    public partial interface IOllamaClient
    {
        /// <summary>
        /// Search the web<br/>
        /// Search the web for relevant pages and snippets.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl https://ollama.com/api/web_search \<br/>
        ///   -H "Authorization: Bearer $OLLAMA_API_KEY" \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{<br/>
        ///   "query": "What is Ollama?",<br/>
        ///   "max_results": 3<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.WebSearchResponse> WebSearchAsync(

            global::Ollama.WebSearchRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search the web<br/>
        /// Search the web for relevant pages and snippets.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl https://ollama.com/api/web_search \<br/>
        ///   -H "Authorization: Bearer $OLLAMA_API_KEY" \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{<br/>
        ///   "query": "What is Ollama?",<br/>
        ///   "max_results": 3<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AutoSDKHttpResponse<global::Ollama.WebSearchResponse>> WebSearchAsResponseAsync(

            global::Ollama.WebSearchRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search the web<br/>
        /// Search the web for relevant pages and snippets.
        /// </summary>
        /// <param name="query">
        /// Non-blank search query.
        /// </param>
        /// <param name="maxResults">
        /// Maximum number of results to return. Zero uses the default. Values above 10 are capped at 10.<br/>
        /// Default Value: 3
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Ollama.WebSearchResponse> WebSearchAsync(
            string query,
            int? maxResults = default,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}