
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIAudioTextRequest
    {
        /// <summary>
        /// Model that supports audio input.<br/>
        /// Example: gemma4:e2b
        /// </summary>
        /// <example>gemma4:e2b</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// WAV recording at up to 384 kHz and two hours. The entire multipart upload is limited to 512 MiB.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required byte[] File { get; set; }

        /// <summary>
        /// WAV recording at up to 384 kHz and two hours. The entire multipart upload is limited to 512 MiB.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filename")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Filename { get; set; }

        /// <summary>
        /// Spoken language as a supported language tag or English language name. Omit it to let the model detect the language.<br/>
        /// Example: fr
        /// </summary>
        /// <example>fr</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        public string? Language { get; set; }

        /// <summary>
        /// Optional guidance for models without speech-specific instructions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        public string? Prompt { get; set; }

        /// <summary>
        /// Use json for a text field in a JSON object, text for plain text, or verbose_json for text and segment metadata. Streaming uses server-sent events regardless of this setting.<br/>
        /// Default Value: json
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OpenAIAudioTextRequestResponseFormatJsonConverter))]
        public global::Ollama.OpenAIAudioTextRequestResponseFormat? ResponseFormat { get; set; }

        /// <summary>
        /// Sampling temperature for the transcription or translation. The default is 0.<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("temperature")]
        public double? Temperature { get; set; }

        /// <summary>
        /// Return server-sent events instead of the selected response format.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream")]
        public bool? Stream { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIAudioTextRequest" /> class.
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
        /// <param name="stream">
        /// Return server-sent events instead of the selected response format.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIAudioTextRequest(
            string model,
            byte[] file,
            string filename,
            string? language,
            string? prompt,
            global::Ollama.OpenAIAudioTextRequestResponseFormat? responseFormat,
            double? temperature,
            bool? stream)
        {
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.File = file ?? throw new global::System.ArgumentNullException(nameof(file));
            this.Filename = filename ?? throw new global::System.ArgumentNullException(nameof(filename));
            this.Language = language;
            this.Prompt = prompt;
            this.ResponseFormat = responseFormat;
            this.Temperature = temperature;
            this.Stream = stream;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIAudioTextRequest" /> class.
        /// </summary>
        public OpenAIAudioTextRequest()
        {
        }

    }
}