#nullable enable

namespace Ollama
{
    public partial interface IOllamaClient
    {
        /// <summary>
        /// Transcribe audio<br/>
        /// Transcribe a WAV recording in its original language
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/audio/transcriptions \<br/>
        ///   -F 'model=gemma4:e2b' \<br/>
        ///   -F 'file=@audio.wav'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AnyOf<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>> OpenaiCreateTranscriptionAsync(

            global::Ollama.OpenAIAudioTextRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Transcribe audio<br/>
        /// Transcribe a WAV recording in its original language
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/audio/transcriptions \<br/>
        ///   -F 'model=gemma4:e2b' \<br/>
        ///   -F 'file=@audio.wav'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AutoSDKHttpResponse<global::Ollama.AnyOf<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>>> OpenaiCreateTranscriptionAsResponseAsync(

            global::Ollama.OpenAIAudioTextRequest request,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Transcribe audio<br/>
        /// Transcribe a WAV recording in its original language
        /// </summary>
        /// <param name="model">
        /// Model that supports audio input.<br/>
        /// Example: gemma4:e2b
        /// </param>
        /// <param name="file">
        /// WAV recording at up to 384 kHz and two hours. The entire multipart upload is limited to 512 MiB.
        /// </param>
        /// <param name="filename">
        /// WAV recording at up to 384 kHz and two hours. The entire multipart upload is limited to 512 MiB.
        /// </param>
        /// <param name="language">
        /// Spoken language as a supported language tag or English language name. Omit it to let the model detect the language.<br/>
        /// Example: fr
        /// </param>
        /// <param name="prompt">
        /// Optional guidance for models without speech-specific instructions.
        /// </param>
        /// <param name="responseFormat">
        /// Use json for a text field in a JSON object, text for plain text, or verbose_json for text and segment metadata. Streaming uses server-sent events regardless of this setting.<br/>
        /// Default Value: json
        /// </param>
        /// <param name="temperature">
        /// Sampling temperature for the transcription or translation. The default is 0.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Ollama.AnyOf<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>> OpenaiCreateTranscriptionAsync(
            string model,
            byte[] file,
            string filename,
            string? language = default,
            string? prompt = default,
            global::Ollama.OpenAIAudioTextRequestResponseFormat? responseFormat = default,
            double? temperature = default,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Transcribe audio<br/>
        /// Transcribe a WAV recording in its original language
        /// </summary>
        /// <param name="model">
        /// Model that supports audio input.<br/>
        /// Example: gemma4:e2b
        /// </param>
        /// <param name="file">
        /// WAV recording at up to 384 kHz and two hours. The entire multipart upload is limited to 512 MiB.
        /// </param>
        /// <param name="filename">
        /// WAV recording at up to 384 kHz and two hours. The entire multipart upload is limited to 512 MiB.
        /// </param>
        /// <param name="language">
        /// Spoken language as a supported language tag or English language name. Omit it to let the model detect the language.<br/>
        /// Example: fr
        /// </param>
        /// <param name="prompt">
        /// Optional guidance for models without speech-specific instructions.
        /// </param>
        /// <param name="responseFormat">
        /// Use json for a text field in a JSON object, text for plain text, or verbose_json for text and segment metadata. Streaming uses server-sent events regardless of this setting.<br/>
        /// Default Value: json
        /// </param>
        /// <param name="temperature">
        /// Sampling temperature for the transcription or translation. The default is 0.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/audio/transcriptions \<br/>
        ///   -F 'model=gemma4:e2b' \<br/>
        ///   -F 'file=@audio.wav'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AnyOf<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>> OpenaiCreateTranscriptionAsync(
            string model,
            global::System.IO.Stream file,
            string filename,
            string? language = default,
            string? prompt = default,
            global::Ollama.OpenAIAudioTextRequestResponseFormat? responseFormat = default,
            double? temperature = default,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Transcribe audio<br/>
        /// Transcribe a WAV recording in its original language
        /// </summary>
        /// <param name="model">
        /// Model that supports audio input.<br/>
        /// Example: gemma4:e2b
        /// </param>
        /// <param name="file">
        /// WAV recording at up to 384 kHz and two hours. The entire multipart upload is limited to 512 MiB.
        /// </param>
        /// <param name="filename">
        /// WAV recording at up to 384 kHz and two hours. The entire multipart upload is limited to 512 MiB.
        /// </param>
        /// <param name="language">
        /// Spoken language as a supported language tag or English language name. Omit it to let the model detect the language.<br/>
        /// Example: fr
        /// </param>
        /// <param name="prompt">
        /// Optional guidance for models without speech-specific instructions.
        /// </param>
        /// <param name="responseFormat">
        /// Use json for a text field in a JSON object, text for plain text, or verbose_json for text and segment metadata. Streaming uses server-sent events regardless of this setting.<br/>
        /// Default Value: json
        /// </param>
        /// <param name="temperature">
        /// Sampling temperature for the transcription or translation. The default is 0.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/audio/transcriptions \<br/>
        ///   -F 'model=gemma4:e2b' \<br/>
        ///   -F 'file=@audio.wav'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AutoSDKHttpResponse<global::Ollama.AnyOf<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>>> OpenaiCreateTranscriptionAsResponseAsync(
            string model,
            global::System.IO.Stream file,
            string filename,
            string? language = default,
            string? prompt = default,
            global::Ollama.OpenAIAudioTextRequestResponseFormat? responseFormat = default,
            double? temperature = default,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Transcribe audio<br/>
        /// Transcribe a WAV recording in its original language
        /// </summary>
        /// <param name="model">
        /// Model that supports audio input.<br/>
        /// Example: gemma4:e2b
        /// </param>
        /// <param name="file">
        /// The memory to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// WAV recording at up to 384 kHz and two hours. The entire multipart upload is limited to 512 MiB.
        /// </param>
        /// <param name="language">
        /// Spoken language as a supported language tag or English language name. Omit it to let the model detect the language.<br/>
        /// Example: fr
        /// </param>
        /// <param name="prompt">
        /// Optional guidance for models without speech-specific instructions.
        /// </param>
        /// <param name="responseFormat">
        /// Use json for a text field in a JSON object, text for plain text, or verbose_json for text and segment metadata. Streaming uses server-sent events regardless of this setting.<br/>
        /// Default Value: json
        /// </param>
        /// <param name="temperature">
        /// Sampling temperature for the transcription or translation. The default is 0.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/audio/transcriptions \<br/>
        ///   -F 'model=gemma4:e2b' \<br/>
        ///   -F 'file=@audio.wav'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AnyOf<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>> OpenaiCreateTranscriptionAsync(
            string model,
            global::System.ReadOnlyMemory<byte> file,
            string filename,
            string? language = default,
            string? prompt = default,
            global::Ollama.OpenAIAudioTextRequestResponseFormat? responseFormat = default,
            double? temperature = default,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Transcribe audio<br/>
        /// Transcribe a WAV recording in its original language
        /// </summary>
        /// <param name="model">
        /// Model that supports audio input.<br/>
        /// Example: gemma4:e2b
        /// </param>
        /// <param name="file">
        /// The sequence to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// WAV recording at up to 384 kHz and two hours. The entire multipart upload is limited to 512 MiB.
        /// </param>
        /// <param name="language">
        /// Spoken language as a supported language tag or English language name. Omit it to let the model detect the language.<br/>
        /// Example: fr
        /// </param>
        /// <param name="prompt">
        /// Optional guidance for models without speech-specific instructions.
        /// </param>
        /// <param name="responseFormat">
        /// Use json for a text field in a JSON object, text for plain text, or verbose_json for text and segment metadata. Streaming uses server-sent events regardless of this setting.<br/>
        /// Default Value: json
        /// </param>
        /// <param name="temperature">
        /// Sampling temperature for the transcription or translation. The default is 0.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Ollama.ApiException"></exception>
        /// <remarks>
        /// curl http://localhost:11434/v1/audio/transcriptions \<br/>
        ///   -F 'model=gemma4:e2b' \<br/>
        ///   -F 'file=@audio.wav'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Ollama.AnyOf<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>> OpenaiCreateTranscriptionAsync(
            string model,
            global::System.Buffers.ReadOnlySequence<byte> file,
            string filename,
            string? language = default,
            string? prompt = default,
            global::Ollama.OpenAIAudioTextRequestResponseFormat? responseFormat = default,
            double? temperature = default,
            global::Ollama.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}