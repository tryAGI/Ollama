
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIResponsesRequest
    {
        /// <summary>
        /// Name of the model to use for the response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Text prompt or ordered input items, including messages, function calls, and function results.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Ollama.OneOf<global::Ollama.OpenAIResponsesInputMessage, global::Ollama.OpenAIResponsesFunctionCall, global::Ollama.OpenAIResponsesFunctionCallOutput, global::Ollama.OpenAIResponsesRequestInputVariant2Item>>>))]
        public global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.OneOf<global::Ollama.OpenAIResponsesInputMessage, global::Ollama.OpenAIResponsesFunctionCall, global::Ollama.OpenAIResponsesFunctionCallOutput, global::Ollama.OpenAIResponsesRequestInputVariant2Item>>>? Input { get; set; }

        /// <summary>
        /// Instructions inserted before the input as a system message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// Tool definitions available to the model. Built-in web search is available on Ollama Cloud for accounts with access.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesRequestTool>? Tools { get; set; }

        /// <summary>
        /// Return incremental results as server-sent events.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream")]
        public bool? Stream { get; set; }

        /// <summary>
        /// Set to auto to let the local server truncate inputs that exceed the context window.<br/>
        /// Default Value: disabled
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("truncation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OpenAIResponsesRequestTruncationJsonConverter))]
        public global::Ollama.OpenAIResponsesRequestTruncation? Truncation { get; set; }

        /// <summary>
        /// Maximum number of tokens to generate.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_output_tokens")]
        public int? MaxOutputTokens { get; set; }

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
        /// Reasoning settings for a model. An explicit Ollama think value takes precedence over reasoning.effort on the local server.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning")]
        public global::Ollama.OpenAIResponsesRequestReasoning? Reasoning { get; set; }

        /// <summary>
        /// Ollama thinking control for the local server
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("think")]
        public string? Think { get; set; }

        /// <summary>
        /// Settings for the generated text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public global::Ollama.OpenAIResponsesRequestText? Text { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesRequest" /> class.
        /// </summary>
        /// <param name="model">
        /// Name of the model to use for the response.
        /// </param>
        /// <param name="input">
        /// Text prompt or ordered input items, including messages, function calls, and function results.
        /// </param>
        /// <param name="instructions">
        /// Instructions inserted before the input as a system message.
        /// </param>
        /// <param name="tools">
        /// Tool definitions available to the model. Built-in web search is available on Ollama Cloud for accounts with access.
        /// </param>
        /// <param name="stream">
        /// Return incremental results as server-sent events.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="truncation">
        /// Set to auto to let the local server truncate inputs that exceed the context window.<br/>
        /// Default Value: disabled
        /// </param>
        /// <param name="maxOutputTokens">
        /// Maximum number of tokens to generate.
        /// </param>
        /// <param name="temperature">
        /// Sampling temperature. Higher values make output more random.
        /// </param>
        /// <param name="topP">
        /// Sample from tokens whose cumulative probability reaches this threshold.
        /// </param>
        /// <param name="reasoning">
        /// Reasoning settings for a model. An explicit Ollama think value takes precedence over reasoning.effort on the local server.
        /// </param>
        /// <param name="think">
        /// Ollama thinking control for the local server
        /// </param>
        /// <param name="text">
        /// Settings for the generated text.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIResponsesRequest(
            string model,
            global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.OneOf<global::Ollama.OpenAIResponsesInputMessage, global::Ollama.OpenAIResponsesFunctionCall, global::Ollama.OpenAIResponsesFunctionCallOutput, global::Ollama.OpenAIResponsesRequestInputVariant2Item>>>? input,
            string? instructions,
            global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesRequestTool>? tools,
            bool? stream,
            global::Ollama.OpenAIResponsesRequestTruncation? truncation,
            int? maxOutputTokens,
            double? temperature,
            double? topP,
            global::Ollama.OpenAIResponsesRequestReasoning? reasoning,
            string? think,
            global::Ollama.OpenAIResponsesRequestText? text)
        {
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Input = input;
            this.Instructions = instructions;
            this.Tools = tools;
            this.Stream = stream;
            this.Truncation = truncation;
            this.MaxOutputTokens = maxOutputTokens;
            this.Temperature = temperature;
            this.TopP = topP;
            this.Reasoning = reasoning;
            this.Think = think;
            this.Text = text;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIResponsesRequest" /> class.
        /// </summary>
        public OpenAIResponsesRequest()
        {
        }

    }
}