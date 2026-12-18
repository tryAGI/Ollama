
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIChatToolCall
    {
        /// <summary>
        /// Tool call identifier. Use it as tool_call_id in a later tool message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Zero-based position of the call in the list of tool calls.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        public int? Index { get; set; }

        /// <summary>
        /// Type of tool call. The value is function.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Function name and JSON-encoded arguments.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("function")]
        public global::Ollama.OpenAIChatToolCallFunction? Function { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatToolCall" /> class.
        /// </summary>
        /// <param name="id">
        /// Tool call identifier. Use it as tool_call_id in a later tool message.
        /// </param>
        /// <param name="index">
        /// Zero-based position of the call in the list of tool calls.
        /// </param>
        /// <param name="type">
        /// Type of tool call. The value is function.
        /// </param>
        /// <param name="function">
        /// Function name and JSON-encoded arguments.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIChatToolCall(
            string? id,
            int? index,
            string? type,
            global::Ollama.OpenAIChatToolCallFunction? function)
        {
            this.Id = id;
            this.Index = index;
            this.Type = type;
            this.Function = function;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatToolCall" /> class.
        /// </summary>
        public OpenAIChatToolCall()
        {
        }

    }
}