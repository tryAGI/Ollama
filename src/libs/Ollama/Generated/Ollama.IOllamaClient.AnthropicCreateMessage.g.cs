#nullable enable

namespace Ollama
{
    public partial interface IOllamaClient
    {
        /// <summary>
        /// Create a message<br/>
        /// Generate a message with the Anthropic-compatible API.
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/messages \<br/>
        ///   -H 'anthropic-version: 2023-06-01' \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{<br/>
        ///   "model": "gemma4:31b",<br/>
        ///   "max_tokens": 128,<br/>
        ///   "messages": [<br/>
        ///     {<br/>
        ///       "role": "user",<br/>
        ///       "content": "Say hello in one sentence."<br/>
        ///     }<br/>
        ///   ]<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AnthropicMessagesResponse> AnthropicCreateMessageAsync(

            global::Ollama.AnthropicMessagesRequest request,
            string? anthropicVersion = default,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a message<br/>
        /// Generate a message with the Anthropic-compatible API.
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/messages \<br/>
        ///   -H 'anthropic-version: 2023-06-01' \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{<br/>
        ///   "model": "gemma4:31b",<br/>
        ///   "max_tokens": 128,<br/>
        ///   "messages": [<br/>
        ///     {<br/>
        ///       "role": "user",<br/>
        ///       "content": "Say hello in one sentence."<br/>
        ///     }<br/>
        ///   ]<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AutoSDKHttpResponse<global::Ollama.AnthropicMessagesResponse>> AnthropicCreateMessageAsResponseAsync(

            global::Ollama.AnthropicMessagesRequest request,
            string? anthropicVersion = default,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a message<br/>
        /// Generate a message with the Anthropic-compatible API.
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="model">
        /// Model name
        /// </param>
        /// <param name="maxTokens">
        /// Maximum number of tokens to generate. Must be at least 1.
        /// </param>
        /// <param name="messages">
        /// Conversation history in order.
        /// </param>
        /// <param name="system">
        /// System prompt as text or as text blocks
        /// </param>
        /// <param name="temperature">
        /// Sampling temperature. Higher values make output more random.
        /// </param>
        /// <param name="topP">
        /// Sample from tokens whose cumulative probability reaches this threshold.
        /// </param>
        /// <param name="topK">
        /// Restrict sampling to the specified number of most likely tokens.
        /// </param>
        /// <param name="stopSequences">
        /// Strings that stop generation when matched.
        /// </param>
        /// <param name="tools">
        /// Tools the model can use while generating the message.
        /// </param>
        /// <param name="thinking">
        /// Control extended thinking for supported models. With `enabled`, the local server honors `output_config.effort` if the model supports that effort and it keeps thinking on. With `disabled`, the local server applies the model's disabled thinking behavior regardless of `output_config.effort`.
        /// </param>
        /// <param name="outputConfig">
        /// Set the model's reasoning effort through `effort`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Ollama.AnthropicMessagesResponse> AnthropicCreateMessageAsync(
            string model,
            int maxTokens,
            global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestMessage> messages,
            string? anthropicVersion = default,
            global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestSystemVariant2Item>>? system = default,
            double? temperature = default,
            double? topP = default,
            int? topK = default,
            global::System.Collections.Generic.IList<string>? stopSequences = default,
            global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestTool>? tools = default,
            global::Ollama.AnthropicMessagesRequestThinking? thinking = default,
            global::Ollama.AnthropicMessagesRequestOutputConfig? outputConfig = default,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}