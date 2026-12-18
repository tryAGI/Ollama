
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIChatCompletionResponseChoice
    {
        /// <summary>
        /// Zero-based position of the choice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Index { get; set; }

        /// <summary>
        /// Assistant message with generated text, reasoning, or tool calls.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Ollama.OpenAIChatCompletionResponseChoiceMessage Message { get; set; }

        /// <summary>
        /// Why the choice ended. Common values are stop for normal completion, length for a token limit, and tool_calls for requested functions. The value can be null when no reason was reported.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finish_reason")]
        public string? FinishReason { get; set; }

        /// <summary>
        /// Log probabilities for generated tokens, when requested and available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("logprobs")]
        public object? Logprobs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionResponseChoice" /> class.
        /// </summary>
        /// <param name="index">
        /// Zero-based position of the choice.
        /// </param>
        /// <param name="message">
        /// Assistant message with generated text, reasoning, or tool calls.
        /// </param>
        /// <param name="finishReason">
        /// Why the choice ended. Common values are stop for normal completion, length for a token limit, and tool_calls for requested functions. The value can be null when no reason was reported.
        /// </param>
        /// <param name="logprobs">
        /// Log probabilities for generated tokens, when requested and available.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIChatCompletionResponseChoice(
            int index,
            global::Ollama.OpenAIChatCompletionResponseChoiceMessage message,
            string? finishReason,
            object? logprobs)
        {
            this.Index = index;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.FinishReason = finishReason;
            this.Logprobs = logprobs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionResponseChoice" /> class.
        /// </summary>
        public OpenAIChatCompletionResponseChoice()
        {
        }

    }
}