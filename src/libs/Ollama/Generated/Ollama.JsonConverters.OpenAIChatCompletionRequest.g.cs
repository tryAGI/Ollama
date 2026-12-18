#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Ollama.JsonConverters
{
    /// <inheritdoc />
    public class OpenAIChatCompletionRequestJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Ollama.OpenAIChatCompletionRequest>
    {
        /// <inheritdoc />
        public override global::Ollama.OpenAIChatCompletionRequest Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            using var __jsonDocument = global::System.Text.Json.JsonDocument.ParseValue(ref reader);
            var __rawJson = __jsonDocument.RootElement.GetRawText();

            global::Ollama.OpenAIGenerationOptions? generationOptions = default;
            try
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Ollama.OpenAIGenerationOptions), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Ollama.OpenAIGenerationOptions> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Ollama.OpenAIGenerationOptions).Name}");
                generationOptions = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
            }
            catch (global::System.Text.Json.JsonException)
            {
            }
            catch (global::System.InvalidOperationException)
            {
            }
            catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
            {
                // Legacy enum converters signal an incompatible JSON token with this exception.
            }

            global::Ollama.OpenAIChatCompletionRequestVariant2? openAIChatCompletionRequestVariant2 = default;
            try
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Ollama.OpenAIChatCompletionRequestVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Ollama.OpenAIChatCompletionRequestVariant2> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Ollama.OpenAIChatCompletionRequestVariant2).Name}");
                openAIChatCompletionRequestVariant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
            }
            catch (global::System.Text.Json.JsonException)
            {
            }
            catch (global::System.InvalidOperationException)
            {
            }
            catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
            {
                // Legacy enum converters signal an incompatible JSON token with this exception.
            }
            var __value = new global::Ollama.OpenAIChatCompletionRequest(
                generationOptions,

                openAIChatCompletionRequestVariant2
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Ollama.OpenAIChatCompletionRequest value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            writer.WriteStartObject();
            var __writtenPropertyNames = new global::System.Collections.Generic.HashSet<string>(global::System.StringComparer.Ordinal);
            if (value.IsGenerationOptions)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Ollama.OpenAIGenerationOptions), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Ollama.OpenAIGenerationOptions?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Ollama.OpenAIGenerationOptions).Name}");
                var __element0 = global::System.Text.Json.JsonSerializer.SerializeToElement(value.PickGenerationOptions(), typeInfo);
                if (__element0.ValueKind != global::System.Text.Json.JsonValueKind.Object)
                {
                    throw new global::System.Text.Json.JsonException("AllOf values must serialize as JSON objects.");
                }

                foreach (var __property in __element0.EnumerateObject())
                {
                    if (__writtenPropertyNames.Add(__property.Name))
                    {
                        __property.WriteTo(writer);
                    }
                }
            }
            if (value.IsOpenAIChatCompletionRequestVariant2)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Ollama.OpenAIChatCompletionRequestVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Ollama.OpenAIChatCompletionRequestVariant2?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Ollama.OpenAIChatCompletionRequestVariant2).Name}");
                var __element1 = global::System.Text.Json.JsonSerializer.SerializeToElement(value.PickOpenAIChatCompletionRequestVariant2(), typeInfo);
                if (__element1.ValueKind != global::System.Text.Json.JsonValueKind.Object)
                {
                    throw new global::System.Text.Json.JsonException("AllOf values must serialize as JSON objects.");
                }

                foreach (var __property in __element1.EnumerateObject())
                {
                    if (__writtenPropertyNames.Add(__property.Name))
                    {
                        __property.WriteTo(writer);
                    }
                }
            }
            writer.WriteEndObject();
        }
    }
}