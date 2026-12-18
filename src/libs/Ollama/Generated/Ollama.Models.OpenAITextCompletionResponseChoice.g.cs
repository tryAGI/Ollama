
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAITextCompletionResponseChoice
    {
        /// <summary>
        /// Zero-based position of the choice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Index { get; set; }

        /// <summary>
        /// Text generated after the prompt.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Why the choice ended. Common values are stop for normal completion and length for a token limit. The value can be null when no reason was reported.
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
        /// Initializes a new instance of the <see cref="OpenAITextCompletionResponseChoice" /> class.
        /// </summary>
        /// <param name="index">
        /// Zero-based position of the choice.
        /// </param>
        /// <param name="text">
        /// Text generated after the prompt.
        /// </param>
        /// <param name="finishReason">
        /// Why the choice ended. Common values are stop for normal completion and length for a token limit. The value can be null when no reason was reported.
        /// </param>
        /// <param name="logprobs">
        /// Log probabilities for generated tokens, when requested and available.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAITextCompletionResponseChoice(
            int index,
            string text,
            string? finishReason,
            object? logprobs)
        {
            this.Index = index;
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.FinishReason = finishReason;
            this.Logprobs = logprobs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAITextCompletionResponseChoice" /> class.
        /// </summary>
        public OpenAITextCompletionResponseChoice()
        {
        }

    }
}