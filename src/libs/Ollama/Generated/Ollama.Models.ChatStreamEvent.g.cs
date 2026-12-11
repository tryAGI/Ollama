
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ChatStreamEvent
    {
        /// <summary>
        /// Model name used for this stream event
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// When this chunk was created (ISO 8601)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public global::Ollama.ChatStreamEventMessage? Message { get; set; }

        /// <summary>
        /// True for the final event in the stream
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("done")]
        public bool? Done { get; set; }

        /// <summary>
        /// Reason the stream ended (e.g. "stop", "length")
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("done_reason")]
        public string? DoneReason { get; set; }

        /// <summary>
        /// Time spent generating the response in nanoseconds
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_duration")]
        public long? TotalDuration { get; set; }

        /// <summary>
        /// Time spent loading the model in nanoseconds
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("load_duration")]
        public long? LoadDuration { get; set; }

        /// <summary>
        /// Number of input tokens in the prompt
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_eval_count")]
        public int? PromptEvalCount { get; set; }

        /// <summary>
        /// Time spent evaluating uncached prompt tokens in nanoseconds
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_eval_duration")]
        public long? PromptEvalDuration { get; set; }

        /// <summary>
        /// Number of output tokens generated in the response
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eval_count")]
        public int? EvalCount { get; set; }

        /// <summary>
        /// Time spent generating tokens in nanoseconds
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eval_duration")]
        public long? EvalDuration { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatStreamEvent" /> class.
        /// </summary>
        /// <param name="model">
        /// Model name used for this stream event
        /// </param>
        /// <param name="createdAt">
        /// When this chunk was created (ISO 8601)
        /// </param>
        /// <param name="message"></param>
        /// <param name="done">
        /// True for the final event in the stream
        /// </param>
        /// <param name="doneReason">
        /// Reason the stream ended (e.g. "stop", "length")
        /// </param>
        /// <param name="totalDuration">
        /// Time spent generating the response in nanoseconds
        /// </param>
        /// <param name="loadDuration">
        /// Time spent loading the model in nanoseconds
        /// </param>
        /// <param name="promptEvalCount">
        /// Number of input tokens in the prompt
        /// </param>
        /// <param name="promptEvalDuration">
        /// Time spent evaluating uncached prompt tokens in nanoseconds
        /// </param>
        /// <param name="evalCount">
        /// Number of output tokens generated in the response
        /// </param>
        /// <param name="evalDuration">
        /// Time spent generating tokens in nanoseconds
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatStreamEvent(
            string? model,
            global::System.DateTime? createdAt,
            global::Ollama.ChatStreamEventMessage? message,
            bool? done,
            string? doneReason,
            long? totalDuration,
            long? loadDuration,
            int? promptEvalCount,
            long? promptEvalDuration,
            int? evalCount,
            long? evalDuration)
        {
            this.Model = model;
            this.CreatedAt = createdAt;
            this.Message = message;
            this.Done = done;
            this.DoneReason = doneReason;
            this.TotalDuration = totalDuration;
            this.LoadDuration = loadDuration;
            this.PromptEvalCount = promptEvalCount;
            this.PromptEvalDuration = promptEvalDuration;
            this.EvalCount = evalCount;
            this.EvalDuration = evalDuration;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatStreamEvent" /> class.
        /// </summary>
        public ChatStreamEvent()
        {
        }

    }
}