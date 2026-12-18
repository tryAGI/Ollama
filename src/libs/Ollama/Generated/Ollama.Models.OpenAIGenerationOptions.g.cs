
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIGenerationOptions
    {
        /// <summary>
        /// Return incremental results as server-sent events.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream")]
        public bool? Stream { get; set; }

        /// <summary>
        /// Control what the server sends when streaming.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream_options")]
        public global::Ollama.OpenAIGenerationOptionsStreamOptions? StreamOptions { get; set; }

        /// <summary>
        /// Maximum number of tokens to generate.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_tokens")]
        public int? MaxTokens { get; set; }

        /// <summary>
        /// Seed for sampling locally. Reuse it with the same request and model settings for reproducible output.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seed")]
        public int? Seed { get; set; }

        /// <summary>
        /// A string or list of strings that stop generation when matched.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stop")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>))]
        public global::Ollama.OneOf<string, global::System.Collections.Generic.IList<string>>? Stop { get; set; }

        /// <summary>
        /// Sampling temperature. Higher values make output more random.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("temperature")]
        public double? Temperature { get; set; }

        /// <summary>
        /// Sample from tokens whose cumulative probability reaches this threshold.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("top_p")]
        public double? TopP { get; set; }

        /// <summary>
        /// Adjust how strongly the model avoids tokens it has already used, based on how often they occur.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frequency_penalty")]
        public double? FrequencyPenalty { get; set; }

        /// <summary>
        /// Adjust how strongly the model avoids tokens it has already used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("presence_penalty")]
        public double? PresencePenalty { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIGenerationOptions" /> class.
        /// </summary>
        /// <param name="stream">
        /// Return incremental results as server-sent events.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="streamOptions">
        /// Control what the server sends when streaming.
        /// </param>
        /// <param name="maxTokens">
        /// Maximum number of tokens to generate.
        /// </param>
        /// <param name="seed">
        /// Seed for sampling locally. Reuse it with the same request and model settings for reproducible output.
        /// </param>
        /// <param name="stop">
        /// A string or list of strings that stop generation when matched.
        /// </param>
        /// <param name="temperature">
        /// Sampling temperature. Higher values make output more random.
        /// </param>
        /// <param name="topP">
        /// Sample from tokens whose cumulative probability reaches this threshold.
        /// </param>
        /// <param name="frequencyPenalty">
        /// Adjust how strongly the model avoids tokens it has already used, based on how often they occur.
        /// </param>
        /// <param name="presencePenalty">
        /// Adjust how strongly the model avoids tokens it has already used.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIGenerationOptions(
            bool? stream,
            global::Ollama.OpenAIGenerationOptionsStreamOptions? streamOptions,
            int? maxTokens,
            int? seed,
            global::Ollama.OneOf<string, global::System.Collections.Generic.IList<string>>? stop,
            double? temperature,
            double? topP,
            double? frequencyPenalty,
            double? presencePenalty)
        {
            this.Stream = stream;
            this.StreamOptions = streamOptions;
            this.MaxTokens = maxTokens;
            this.Seed = seed;
            this.Stop = stop;
            this.Temperature = temperature;
            this.TopP = topP;
            this.FrequencyPenalty = frequencyPenalty;
            this.PresencePenalty = presencePenalty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIGenerationOptions" /> class.
        /// </summary>
        public OpenAIGenerationOptions()
        {
        }

    }
}