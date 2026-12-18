#nullable enable

namespace Ollama
{
    public partial interface IOllamaClient
    {
        /// <summary>
        /// Translate audio<br/>
        /// Translate a WAV recording.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/audio/translations \<br/>
        ///   -F 'model=gemma4:e2b' \<br/>
        ///   -F 'file=@audio.wav' \<br/>
        ///   -F 'to_language=es'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AnyOf<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>> OpenaiCreateTranslationAsync(

            global::Ollama.OpenAIAudioTranslationRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Translate audio<br/>
        /// Translate a WAV recording.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/audio/translations \<br/>
        ///   -F 'model=gemma4:e2b' \<br/>
        ///   -F 'file=@audio.wav' \<br/>
        ///   -F 'to_language=es'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AutoSDKHttpResponse<global::Ollama.AnyOf<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>>> OpenaiCreateTranslationAsResponseAsync(

            global::Ollama.OpenAIAudioTranslationRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Translate audio<br/>
        /// Translate a WAV recording.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Ollama.AnyOf<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>> OpenaiCreateTranslationAsync(
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}