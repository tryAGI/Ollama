
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIModel
    {
        /// <summary>
        /// Model identifier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Object type. The value is model.
        /// </summary>
        /// <default>"model"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string Object { get; set; } = "model";

        /// <summary>
        /// Time the model was last modified, in Unix seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long Created { get; set; }

        /// <summary>
        /// For local models, the model namespace, which defaults to `library`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("owned_by")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OwnedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIModel" /> class.
        /// </summary>
        /// <param name="id">
        /// Model identifier.
        /// </param>
        /// <param name="created">
        /// Time the model was last modified, in Unix seconds.
        /// </param>
        /// <param name="ownedBy">
        /// For local models, the model namespace, which defaults to `library`.
        /// </param>
        /// <param name="object">
        /// Object type. The value is model.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIModel(
            string id,
            long created,
            string ownedBy,
            string @object = "model")
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Object = @object;
            this.Created = created;
            this.OwnedBy = ownedBy ?? throw new global::System.ArgumentNullException(nameof(ownedBy));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIModel" /> class.
        /// </summary>
        public OpenAIModel()
        {
        }

    }
}