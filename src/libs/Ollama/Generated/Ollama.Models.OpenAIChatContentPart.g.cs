
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIChatContentPart
    {
        /// <summary>
        /// Use text or image_url for text and image inputs. Supported audio-input models can accept input_audio.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// Text to send when the content part has type text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// Base64 image data URL, optionally inside a url field
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_url")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::Ollama.OpenAIChatContentPartImageUrl>))]
        public global::Ollama.OneOf<string, global::Ollama.OpenAIChatContentPartImageUrl>? ImageUrl { get; set; }

        /// <summary>
        /// Base64 audio input for a model that supports audio.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_audio")]
        public global::Ollama.OpenAIChatContentPartInputAudio? InputAudio { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatContentPart" /> class.
        /// </summary>
        /// <param name="type">
        /// Use text or image_url for text and image inputs. Supported audio-input models can accept input_audio.
        /// </param>
        /// <param name="text">
        /// Text to send when the content part has type text.
        /// </param>
        /// <param name="imageUrl">
        /// Base64 image data URL, optionally inside a url field
        /// </param>
        /// <param name="inputAudio">
        /// Base64 audio input for a model that supports audio.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIChatContentPart(
            string type,
            string? text,
            global::Ollama.OneOf<string, global::Ollama.OpenAIChatContentPartImageUrl>? imageUrl,
            global::Ollama.OpenAIChatContentPartInputAudio? inputAudio)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Text = text;
            this.ImageUrl = imageUrl;
            this.InputAudio = inputAudio;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIChatContentPart" /> class.
        /// </summary>
        public OpenAIChatContentPart()
        {
        }

    }
}