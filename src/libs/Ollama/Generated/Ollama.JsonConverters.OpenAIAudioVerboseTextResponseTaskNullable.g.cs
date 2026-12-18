#nullable enable

namespace Ollama.JsonConverters
{
    /// <inheritdoc />
    public sealed class OpenAIAudioVerboseTextResponseTaskNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Ollama.OpenAIAudioVerboseTextResponseTask?>
    {
        /// <inheritdoc />
        public override global::Ollama.OpenAIAudioVerboseTextResponseTask? Read(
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
                        return global::Ollama.OpenAIAudioVerboseTextResponseTaskExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Ollama.OpenAIAudioVerboseTextResponseTask)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Ollama.OpenAIAudioVerboseTextResponseTask?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Ollama.OpenAIAudioVerboseTextResponseTask? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Ollama.OpenAIAudioVerboseTextResponseTaskExtensions.ToValueString(value.Value));
            }
        }
    }
}
