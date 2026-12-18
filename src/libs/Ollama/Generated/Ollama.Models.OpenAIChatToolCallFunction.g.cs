
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Function name and JSON-encoded arguments.
    /// </summary>
    public sealed partial class OpenAIChatToolCallFunction
    {
        /// <summary>
        /// Name of the function the model wants to call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// JSON-encoded arguments
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("arguments")]
        public string? Arguments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatToolCallFunction" /> class.
        /// </summary>
        /// <param name="name">
        /// Name of the function the model wants to call.
        /// </param>
        /// <param name="arguments">
        /// JSON-encoded arguments
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIChatToolCallFunction(
            string? name,
            string? arguments)
        {
            this.Name = name;
            this.Arguments = arguments;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatToolCallFunction" /> class.
        /// </summary>
        public OpenAIChatToolCallFunction()
        {
        }

    }
}