#nullable enable

namespace Ollama
{
    public partial interface IOllamaClient
    {
        /// <summary>
        /// Create a model<br/>
        /// Create a custom model from an existing model or uploaded files
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/api/create -d '{<br/>
        ///   "from": "gemma4",<br/>
        ///   "model": "alpaca",<br/>
        ///   "system": "You are Alpaca, a helpful AI assistant. You only answer with Emojis."<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.StatusResponse> CreateAsync(

            global::Ollama.CreateRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a model<br/>
        /// Create a custom model from an existing model or uploaded files
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/api/create -d '{<br/>
        ///   "from": "gemma4",<br/>
        ///   "model": "alpaca",<br/>
        ///   "system": "You are Alpaca, a helpful AI assistant. You only answer with Emojis."<br/>
        /// }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AutoSDKHttpResponse<global::Ollama.StatusResponse>> CreateAsResponseAsync(

            global::Ollama.CreateRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a model<br/>
        /// Create a custom model from an existing model or uploaded files
        /// </summary>
        /// <param name="model">
        /// Name for the model to create
        /// </param>
        /// <param name="from">
        /// Existing model to create from
        /// </param>
        /// <param name="template">
        /// Prompt template to use for the model
        /// </param>
        /// <param name="renderer">
        /// Name of the renderer for the model
        /// </param>
        /// <param name="parser">
        /// Name of the parser for the model
        /// </param>
        /// <param name="files">
        /// Source file names mapped to their SHA-256 digests. Split GGUF models must include each shard under its original split filename.
        /// </param>
        /// <param name="draftFiles">
        /// Draft source file names mapped to their SHA-256 digests
        /// </param>
        /// <param name="license">
        /// License string or list of licenses for the model
        /// </param>
        /// <param name="system">
        /// System prompt to embed in the model
        /// </param>
        /// <param name="parameters">
        /// Key-value parameters for the model
        /// </param>
        /// <param name="messages">
        /// Message history to use for the model
        /// </param>
        /// <param name="quantize">
        /// Quantization level to apply during import (e.g. `nvfp4`)
        /// </param>
        /// <param name="draftQuantize">
        /// Quantization level to apply to draft weights during import
        /// </param>
        /// <param name="requires">
        /// Minimum Ollama version required by the model
        /// </param>
        /// <param name="capabilities">
        /// Capabilities to add without removing inherited or inferred capabilities (e.g. `decision` for compatible decision models)
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Ollama.StatusResponse> CreateAsync(
            string model,
            string? from = default,
            string? template = default,
            string? renderer = default,
            string? parser = default,
            global::System.Collections.Generic.Dictionary<string, string>? files = default,
            global::System.Collections.Generic.Dictionary<string, string>? draftFiles = default,
            global::Ollama.OneOf<string, global::System.Collections.Generic.IList<string>>? license = default,
            string? system = default,
            object? parameters = default,
            global::System.Collections.Generic.IList<global::Ollama.ChatMessage>? messages = default,
            string? quantize = default,
            string? draftQuantize = default,
            string? requires = default,
            global::System.Collections.Generic.IList<string>? capabilities = default,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}