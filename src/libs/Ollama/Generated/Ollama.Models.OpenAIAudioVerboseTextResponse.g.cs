
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIAudioVerboseTextResponse
    {
        /// <summary>
        /// Operation performed, transcribe or translate.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("task")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OpenAIAudioVerboseTextResponseTaskJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Ollama.OpenAIAudioVerboseTextResponseTask Task { get; set; }

        /// <summary>
        /// Lowercase English language name. For translations this is the target language. For transcriptions it appears when the request supplies a language.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        public string? Language { get; set; }

        /// <summary>
        /// Audio duration in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Duration { get; set; }

        /// <summary>
        /// Transcribed or translated text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// One segment per processed piece of audio that produced text. This is null when no text was produced.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("segments")]
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIAudioVerboseTextResponseSegment>? Segments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIAudioVerboseTextResponse" /> class.
        /// </summary>
        /// <param name="task">
        /// Operation performed, transcribe or translate.
        /// </param>
        /// <param name="duration">
        /// Audio duration in seconds.
        /// </param>
        /// <param name="text">
        /// Transcribed or translated text.
        /// </param>
        /// <param name="language">
        /// Lowercase English language name. For translations this is the target language. For transcriptions it appears when the request supplies a language.
        /// </param>
        /// <param name="segments">
        /// One segment per processed piece of audio that produced text. This is null when no text was produced.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIAudioVerboseTextResponse(
            global::Ollama.OpenAIAudioVerboseTextResponseTask task,
            double duration,
            string text,
            string? language,
            global::System.Collections.Generic.IList<global::Ollama.OpenAIAudioVerboseTextResponseSegment>? segments)
        {
            this.Task = task;
            this.Language = language;
            this.Duration = duration;
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.Segments = segments;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIAudioVerboseTextResponse" /> class.
        /// </summary>
        public OpenAIAudioVerboseTextResponse()
        {
        }

    }
}