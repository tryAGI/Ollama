
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Base64 image source for vision-capable models
    /// </summary>
    public sealed partial class AnthropicMessageInputBlockSource
    {
        /// <summary>
        /// Encoding of the image data. Use base64.
        /// </summary>
        /// <default>"base64"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "base64";

        /// <summary>
        /// MIME type of the image, such as image/png.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("media_type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MediaType { get; set; }

        /// <summary>
        /// Image bytes encoded as base64.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessageInputBlockSource" /> class.
        /// </summary>
        /// <param name="mediaType">
        /// MIME type of the image, such as image/png.
        /// </param>
        /// <param name="data">
        /// Image bytes encoded as base64.
        /// </param>
        /// <param name="type">
        /// Encoding of the image data. Use base64.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnthropicMessageInputBlockSource(
            string mediaType,
            string data,
            string type = "base64")
        {
            this.Type = type;
            this.MediaType = mediaType ?? throw new global::System.ArgumentNullException(nameof(mediaType));
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicMessageInputBlockSource" /> class.
        /// </summary>
        public AnthropicMessageInputBlockSource()
        {
        }

    }
}