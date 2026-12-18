
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAISpeechRequest
    {
        /// <summary>
        /// Name of an installed model that supports speech generation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Text to speak. Must contain at least one non-whitespace character.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Input { get; set; }

        /// <summary>
        /// Voice name from `ollama show`. Omit it to use the model's default voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice")]
        public string? Voice { get; set; }

        /// <summary>
        /// Use `pcm` for raw audio without a WAV header.<br/>
        /// Default Value: wav
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OpenAISpeechRequestResponseFormatJsonConverter))]
        public global::Ollama.OpenAISpeechRequestResponseFormat? ResponseFormat { get; set; }

        /// <summary>
        /// Optional. Omit this field or set it to `1`. Other speeds return `400`.<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speed")]
        public double? Speed { get; set; }

        /// <summary>
        /// Optional. Omit this field or set it to `audio`. The `sse` format returns `400`.<br/>
        /// Default Value: audio
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream_format")]
        public string? StreamFormat { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAISpeechRequest" /> class.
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAISpeechRequest(
            string model,
            string input,
            string? voice,
            global::Ollama.OpenAISpeechRequestResponseFormat? responseFormat,
            double? speed,
            string? streamFormat)
        {
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Input = input ?? throw new global::System.ArgumentNullException(nameof(input));
            this.Voice = voice;
            this.ResponseFormat = responseFormat;
            this.Speed = speed;
            this.StreamFormat = streamFormat;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAISpeechRequest" /> class.
        /// </summary>
        public OpenAISpeechRequest()
        {
        }

    }
}