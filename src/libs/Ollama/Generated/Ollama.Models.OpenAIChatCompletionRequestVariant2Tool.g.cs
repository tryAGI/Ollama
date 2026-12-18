
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIChatCompletionRequestVariant2Tool
    {
        /// <summary>
        /// Type of tool definition. Use function for a client-defined function.
        /// </summary>
        /// <default>"function"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "function";

        /// <summary>
        /// Name, description, and argument schema for the function.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("function")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Ollama.OpenAIGenerationFunction Function { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionRequestVariant2Tool" /> class.
        /// </summary>
        /// <param name="function">
        /// Name, description, and argument schema for the function.
        /// </param>
        /// <param name="type">
        /// Type of tool definition. Use function for a client-defined function.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIChatCompletionRequestVariant2Tool(
            global::Ollama.OpenAIGenerationFunction function,
            string type = "function")
        {
            this.Type = type;
            this.Function = function ?? throw new global::System.ArgumentNullException(nameof(function));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatCompletionRequestVariant2Tool" /> class.
        /// </summary>
        public OpenAIChatCompletionRequestVariant2Tool()
        {
        }

        /// <summary>
        /// Creates a new <see cref="OpenAIChatCompletionRequestVariant2Tool"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static OpenAIChatCompletionRequestVariant2Tool FromFunction(global::Ollama.OpenAIGenerationFunction function)
        {
            return new OpenAIChatCompletionRequestVariant2Tool
            {
                Function = function,
            };
        }

    }
}