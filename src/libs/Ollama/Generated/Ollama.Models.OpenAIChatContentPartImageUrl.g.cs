
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIChatContentPartImageUrl
    {
        /// <summary>
        /// Base64 image data URL. The local server accepts JPEG, PNG, and WebP data URLs and rejects remote HTTP or HTTPS URLs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatContentPartImageUrl" /> class.
        /// </summary>
        /// <param name="url">
        /// Base64 image data URL. The local server accepts JPEG, PNG, and WebP data URLs and rejects remote HTTP or HTTPS URLs.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIChatContentPartImageUrl(
            string url)
        {
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatContentPartImageUrl" /> class.
        /// </summary>
        public OpenAIChatContentPartImageUrl()
        {
        }

    }
}