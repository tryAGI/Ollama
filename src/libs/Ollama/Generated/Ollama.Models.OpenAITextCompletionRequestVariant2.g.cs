
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAITextCompletionRequestVariant2
    {
        /// <summary>
        /// Name of the model to use for the text completion.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// A single text prompt to complete. The local server requires a string and rejects arrays.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Prompt { get; set; }

        /// <summary>
        /// Text after the insertion point for supported fill-in-the-middle models
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("suffix")]
        public string? Suffix { get; set; }

        /// <summary>
        /// Number of token log probabilities to return where supported
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("logprobs")]
        public int? Logprobs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAITextCompletionRequestVariant2" /> class.
        /// </summary>
        /// <param name="model">
        /// Name of the model to use for the text completion.
        /// </param>
        /// <param name="prompt">
        /// A single text prompt to complete. The local server requires a string and rejects arrays.
        /// </param>
        /// <param name="suffix">
        /// Text after the insertion point for supported fill-in-the-middle models
        /// </param>
        /// <param name="logprobs">
        /// Number of token log probabilities to return where supported
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAITextCompletionRequestVariant2(
            string model,
            string prompt,
            string? suffix,
            int? logprobs)
        {
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Prompt = prompt ?? throw new global::System.ArgumentNullException(nameof(prompt));
            this.Suffix = suffix;
            this.Logprobs = logprobs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAITextCompletionRequestVariant2" /> class.
        /// </summary>
        public OpenAITextCompletionRequestVariant2()
        {
        }

    }
}