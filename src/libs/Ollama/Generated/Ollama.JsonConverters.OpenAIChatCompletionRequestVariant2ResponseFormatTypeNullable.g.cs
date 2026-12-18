#nullable enable

namespace Ollama.JsonConverters
{
    /// <inheritdoc />
    public sealed class OpenAIChatCompletionRequestVariant2ResponseFormatTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatType?>
    {
        /// <inheritdoc />
        public override global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatType? Read(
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
                        return global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
