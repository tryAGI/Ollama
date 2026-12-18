
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnthropicMessagesRequest
    {
        /// <summary>
        /// Model name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Maximum number of tokens to generate. Must be at least 1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxTokens { get; set; }

        /// <summary>
        /// Conversation history in order.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("messages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestMessage> Messages { get; set; }

        /// <summary>
        /// System prompt as text or as text blocks
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestSystemVariant2Item>>))]
        public global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestSystemVariant2Item>>? System { get; set; }

        /// <summary>
        /// Stream the message as server-sent events<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream")]
        public bool? Stream { get; set; }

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
        /// Restrict sampling to the specified number of most likely tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("top_k")]
        public int? TopK { get; set; }

        /// <summary>
        /// Strings that stop generation when matched.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stop_sequences")]
        public global::System.Collections.Generic.IList<string>? StopSequences { get; set; }

        /// <summary>
        /// Tools the model can use while generating the message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestTool>? Tools { get; set; }

        /// <summary>
        /// Control extended thinking for supported models. With `enabled`, the local server honors `output_config.effort` if the model supports that effort and it keeps thinking on. With `disabled`, the local server applies the model's disabled thinking behavior regardless of `output_config.effort`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thinking")]
        public global::Ollama.AnthropicMessagesRequestThinking? Thinking { get; set; }

        /// <summary>
        /// Set the model's reasoning effort through `effort`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_config")]
        public global::Ollama.AnthropicMessagesRequestOutputConfig? OutputConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesRequest" /> class.
        /// </summary>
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
        /// <param name="stream">
        /// Stream the message as server-sent events<br/>
        /// Default Value: false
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnthropicMessagesRequest(
            string model,
            int maxTokens,
            global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestMessage> messages,
            global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestSystemVariant2Item>>? system,
            bool? stream,
            double? temperature,
            double? topP,
            int? topK,
            global::System.Collections.Generic.IList<string>? stopSequences,
            global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestTool>? tools,
            global::Ollama.AnthropicMessagesRequestThinking? thinking,
            global::Ollama.AnthropicMessagesRequestOutputConfig? outputConfig)
        {
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.MaxTokens = maxTokens;
            this.Messages = messages ?? throw new global::System.ArgumentNullException(nameof(messages));
            this.System = system;
            this.Stream = stream;
            this.Temperature = temperature;
            this.TopP = topP;
            this.TopK = topK;
            this.StopSequences = stopSequences;
            this.Tools = tools;
            this.Thinking = thinking;
            this.OutputConfig = outputConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessagesRequest" /> class.
        /// </summary>
        public AnthropicMessagesRequest()
        {
        }

    }
}