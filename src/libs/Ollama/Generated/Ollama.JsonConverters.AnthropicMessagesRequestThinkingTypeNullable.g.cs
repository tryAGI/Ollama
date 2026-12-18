#nullable enable

namespace Ollama.JsonConverters
{
    /// <inheritdoc />
    public sealed class AnthropicMessagesRequestThinkingTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Ollama.AnthropicMessagesRequestThinkingType?>
    {
        /// <inheritdoc />
        public override global::Ollama.AnthropicMessagesRequestThinkingType? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Ollama.AnthropicMessagesRequestThinkingTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Ollama.AnthropicMessagesRequestThinkingType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Ollama.AnthropicMessagesRequestThinkingType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Ollama.AnthropicMessagesRequestThinkingType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Ollama.AnthropicMessagesRequestThinkingTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
