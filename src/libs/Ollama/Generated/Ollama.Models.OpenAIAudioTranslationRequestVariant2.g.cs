
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIAudioTranslationRequestVariant2
    {
        /// <summary>
        /// Target language as a supported language tag or English language name. This is an Ollama extension.<br/>
        /// Default Value: en<br/>
        /// Example: es
        /// </summary>
        /// <example>es</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("to_language")]
        public string? ToLanguage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIAudioTranslationRequestVariant2" /> class.
        /// </summary>
        /// <param name="toLanguage">
        /// Target language as a supported language tag or English language name. This is an Ollama extension.<br/>
        /// Default Value: en<br/>
        /// Example: es
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIAudioTranslationRequestVariant2(
            string? toLanguage)
        {
            this.ToLanguage = toLanguage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIAudioTranslationRequestVariant2" /> class.
        /// </summary>
        public OpenAIAudioTranslationRequestVariant2()
        {
        }

    }
}