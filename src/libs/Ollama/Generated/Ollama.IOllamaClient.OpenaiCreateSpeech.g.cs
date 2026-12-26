#nullable enable

namespace Ollama
{
    public partial interface IOllamaClient
    {
        /// <summary>
        /// Generate speech<br/>
        /// Turn text into speech with a [local speech model](/capabilities/speech)
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/audio/speech \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{"model":"phonon","input":"Hello from Ollama."}' \<br/>
        ///   --output speech.wav
        /// </remarks>
        global::System.Threading.Tasks.Task<byte[]> OpenaiCreateSpeechAsync(

            global::Ollama.OpenAISpeechRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate speech<br/>
        /// Turn text into speech with a [local speech model](/capabilities/speech)
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/audio/speech \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{"model":"phonon","input":"Hello from Ollama."}' \<br/>
        ///   --output speech.wav
        /// </remarks>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> OpenaiCreateSpeechAsStreamAsync(

            global::Ollama.OpenAISpeechRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate speech<br/>
        /// Turn text into speech with a [local speech model](/capabilities/speech)
        /// </summary>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/audio/speech \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{"model":"phonon","input":"Hello from Ollama."}' \<br/>
        ///   --output speech.wav
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AutoSDKHttpResponse<global::System.IO.Stream>> OpenaiCreateSpeechAsStreamAsResponseAsync(

            global::Ollama.OpenAISpeechRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate speech<br/>
        /// Turn text into speech with a [local speech model](/capabilities/speech)
        /// </summary>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Ollama.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> OpenaiCreateSpeechWriteToAsync(

            global::Ollama.OpenAISpeechRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate speech<br/>
        /// Turn text into speech with a [local speech model](/capabilities/speech)
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/audio/speech \<br/>
        ///   -H 'Content-Type: application/json' \<br/>
        ///   -d '{"model":"phonon","input":"Hello from Ollama."}' \<br/>
        ///   --output speech.wav
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AutoSDKHttpResponse<byte[]>> OpenaiCreateSpeechAsResponseAsync(

            global::Ollama.OpenAISpeechRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate speech<br/>
        /// Turn text into speech with a [local speech model](/capabilities/speech)
        /// </summary>
        /// <param name="model">
        /// Name of an installed model that supports speech generation.
        /// </param>
        /// <param name="input">
        /// Text to speak. Must contain at least one non-whitespace character.
        /// </param>
        /// <param name="voice">
        /// Voice name from `ollama show`. Omit it to use the model's default voice.
        /// </param>
        /// <param name="responseFormat">
        /// Use `pcm` for raw audio without a WAV header.<br/>
        /// Default Value: wav
        /// </param>
        /// <param name="speed">
        /// Optional. Omit this field or set it to `1`. Other speeds return `400`.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="streamFormat">
        /// Optional. Omit this field or set it to `audio`. The `sse` format returns `400`.<br/>
        /// Default Value: audio
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> OpenaiCreateSpeechAsync(
            string model,
            string input,
            string? voice = default,
            global::Ollama.OpenAISpeechRequestResponseFormat? responseFormat = default,
            double? speed = default,
            string? streamFormat = default,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}