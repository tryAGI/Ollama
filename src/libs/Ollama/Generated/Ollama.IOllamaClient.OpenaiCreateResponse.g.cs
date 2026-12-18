#nullable enable

namespace Ollama
{
    public partial interface IOllamaClient
    {
        /// <summary>
        /// Create a response<br/>
        /// Generate a response from text or input items.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/responses \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{<br/>
        ///   "model": "gemma4:31b",<br/>
        ///   "input": "Say hello in one sentence."<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.OpenAIResponsesResponse> OpenaiCreateResponseAsync(

            global::Ollama.OpenAIResponsesRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a response<br/>
        /// Generate a response from text or input items.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/responses \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{<br/>
        ///   "model": "gemma4:31b",<br/>
        ///   "input": "Say hello in one sentence."<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AutoSDKHttpResponse<global::Ollama.OpenAIResponsesResponse>> OpenaiCreateResponseAsResponseAsync(

            global::Ollama.OpenAIResponsesRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a response<br/>
        /// Generate a response from text or input items.
        /// </summary>
        /// <param name="model">
        /// Name of the model to use for the response.
        /// </param>
        /// <param name="input">
        /// Text prompt or ordered input items, including messages, function calls, and function results.
        /// </param>
        /// <param name="instructions">
        /// Instructions inserted before the input as a system message.
        /// </param>
        /// <param name="tools">
        /// Tool definitions available to the model. Built-in web search is available on Ollama Cloud for accounts with access.
        /// </param>
        /// <param name="truncation">
        /// Set to auto to let the local server truncate inputs that exceed the context window.<br/>
        /// Default Value: disabled
        /// </param>
        /// <param name="maxOutputTokens">
        /// Maximum number of tokens to generate.
        /// </param>
        /// <param name="temperature">
        /// Sampling temperature. Higher values make output more random.
        /// </param>
        /// <param name="topP">
        /// Sample from tokens whose cumulative probability reaches this threshold.
        /// </param>
        /// <param name="reasoning">
        /// Reasoning settings for a model. An explicit Ollama think value takes precedence over reasoning.effort on the local server.
        /// </param>
        /// <param name="think">
        /// Ollama thinking control for the local server
        /// </param>
        /// <param name="text">
        /// Settings for the generated text.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Ollama.OpenAIResponsesResponse> OpenaiCreateResponseAsync(
            string model,
            global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.OneOf<global::Ollama.OpenAIResponsesInputMessage, global::Ollama.OpenAIResponsesFunctionCall, global::Ollama.OpenAIResponsesFunctionCallOutput, global::Ollama.OpenAIResponsesRequestInputVariant2Item>>>? input = default,
            string? instructions = default,
            global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesRequestTool>? tools = default,
            global::Ollama.OpenAIResponsesRequestTruncation? truncation = default,
            int? maxOutputTokens = default,
            double? temperature = default,
            double? topP = default,
            global::Ollama.OpenAIResponsesRequestReasoning? reasoning = default,
            string? think = default,
            global::Ollama.OpenAIResponsesRequestText? text = default,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}