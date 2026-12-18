
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIChatCompletionRequestVariant2
    {
        /// <summary>
        /// Name of the model to use for the chat completion.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Conversation history in order, ending with the message to answer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("messages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Ollama.OpenAIChatCompletionRequestVariant2Message> Messages { get; set; }

        /// <summary>
        /// Maximum number of generated tokens, including reasoning. A positive value takes precedence over `max_tokens`. Otherwise the server uses `max_tokens` when supplied.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_completion_tokens")]
        public int? MaxCompletionTokens { get; set; }

        /// <summary>
        /// Request plain text, a JSON object, or output that conforms to a JSON schema.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_format")]
        public global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormat? ResponseFormat { get; set; }

        /// <summary>
        /// Functions the model can choose to call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIChatCompletionRequestVariant2Tool>? Tools { get; set; }

        /// <summary>
        /// Reasoning effort for models that support it. Values are model-dependent. The reasoning object takes precedence whenever it is present.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning_effort")]
        public string? ReasoningEffort { get; set; }

        /// <summary>
        /// Reasoning settings for a model. This object takes precedence over reasoning_effort.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning")]
        public global::Ollama.OpenAIChatCompletionRequestVariant2Reasoning? Reasoning { get; set; }

        /// <summary>
        /// Request token log probabilities where supported
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("logprobs")]
        public bool? Logprobs { get; set; }

        /// <summary>
        /// Number of alternative token log probabilities to return where supported
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("top_logprobs")]
        public int? TopLogprobs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionRequestVariant2" /> class.
        /// </summary>
        /// <param name="model">
        /// Name of the model to use for the chat completion.
        /// </param>
        /// <param name="messages">
        /// Conversation history in order, ending with the message to answer.
        /// </param>
        /// <param name="maxCompletionTokens">
        /// Maximum number of generated tokens, including reasoning. A positive value takes precedence over `max_tokens`. Otherwise the server uses `max_tokens` when supplied.
        /// </param>
        /// <param name="responseFormat">
        /// Request plain text, a JSON object, or output that conforms to a JSON schema.
        /// </param>
        /// <param name="tools">
        /// Functions the model can choose to call.
        /// </param>
        /// <param name="reasoningEffort">
        /// Reasoning effort for models that support it. Values are model-dependent. The reasoning object takes precedence whenever it is present.
        /// </param>
        /// <param name="reasoning">
        /// Reasoning settings for a model. This object takes precedence over reasoning_effort.
        /// </param>
        /// <param name="logprobs">
        /// Request token log probabilities where supported
        /// </param>
        /// <param name="topLogprobs">
        /// Number of alternative token log probabilities to return where supported
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIChatCompletionRequestVariant2(
            string model,
            global::System.Collections.Generic.IList<global::Ollama.OpenAIChatCompletionRequestVariant2Message> messages,
            int? maxCompletionTokens,
            global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormat? responseFormat,
            global::System.Collections.Generic.IList<global::Ollama.OpenAIChatCompletionRequestVariant2Tool>? tools,
            string? reasoningEffort,
            global::Ollama.OpenAIChatCompletionRequestVariant2Reasoning? reasoning,
            bool? logprobs,
            int? topLogprobs)
        {
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Messages = messages ?? throw new global::System.ArgumentNullException(nameof(messages));
            this.MaxCompletionTokens = maxCompletionTokens;
            this.ResponseFormat = responseFormat;
            this.Tools = tools;
            this.ReasoningEffort = reasoningEffort;
            this.Reasoning = reasoning;
            this.Logprobs = logprobs;
            this.TopLogprobs = topLogprobs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionRequestVariant2" /> class.
        /// </summary>
        public OpenAIChatCompletionRequestVariant2()
        {
        }

    }
}