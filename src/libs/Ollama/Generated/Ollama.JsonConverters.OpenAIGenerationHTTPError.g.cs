#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Ollama.JsonConverters
{
    /// <inheritdoc />
    public class OpenAIGenerationHTTPErrorJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Ollama.OpenAIGenerationHTTPError>
    {
        /// <inheritdoc />
        public override global::Ollama.OpenAIGenerationHTTPError Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            using var __jsonDocument = global::System.Text.Json.JsonDocument.ParseValue(ref reader);
            var __rawJson = __jsonDocument.RootElement.GetRawText();
            var __jsonProps = new global::System.Collections.Generic.HashSet<string>();
            if (__jsonDocument.RootElement.ValueKind == global::System.Text.Json.JsonValueKind.Object)
            {
                foreach (var __jsonProp in __jsonDocument.RootElement.EnumerateObject())
                {
                    __jsonProps.Add(__jsonProp.Name);
                    if (__jsonProp.Value.ValueKind == global::System.Text.Json.JsonValueKind.Object)
                    {
                        foreach (var __nestedJsonProp in __jsonProp.Value.EnumerateObject())
                        {
                            __jsonProps.Add(__jsonProp.Name + "." + __nestedJsonProp.Name);
                        }
                    }

                }
            }

            var __score0 = 0;
            if (__jsonProps.Contains("error")) __score0++;
            if (__jsonProps.Contains("error.code")) __score0++;
            if (__jsonProps.Contains("error.message")) __score0++;
            if (__jsonProps.Contains("error.param")) __score0++;
            if (__jsonProps.Contains("error.type")) __score0++;
            var __score1 = 0;
            if (__jsonProps.Contains("error")) __score1++;
            var __bestScore = 0;
            var __bestIndex = -1;
            if (__score0 > __bestScore) { __bestScore = __score0; __bestIndex = 0; }
            if (__score1 > __bestScore) { __bestScore = __score1; __bestIndex = 1; }

            global::Ollama.OpenAIGenerationError? openAIGenerationError = default;
            global::Ollama.ErrorResponse? response = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Ollama.OpenAIGenerationError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Ollama.OpenAIGenerationError> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Ollama.OpenAIGenerationError).Name}");
                        openAIGenerationError = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                }
                else if (__bestIndex == 1)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Ollama.ErrorResponse), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Ollama.ErrorResponse> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Ollama.ErrorResponse).Name}");
                        response = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
                }
            }

            if (openAIGenerationError == null && response == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Ollama.OpenAIGenerationError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Ollama.OpenAIGenerationError> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Ollama.OpenAIGenerationError).Name}");
                    openAIGenerationError = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
            }

            if (openAIGenerationError == null && response == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Ollama.ErrorResponse), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Ollama.ErrorResponse> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Ollama.ErrorResponse).Name}");
                    response = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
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
            }

            var __value = new global::Ollama.OpenAIGenerationHTTPError(
                openAIGenerationError,

                response
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Ollama.OpenAIGenerationHTTPError value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsOpenAIGenerationError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Ollama.OpenAIGenerationError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Ollama.OpenAIGenerationError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Ollama.OpenAIGenerationError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOpenAIGenerationError(), typeInfo);
            }
            else if (value.IsResponse)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Ollama.ErrorResponse), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Ollama.ErrorResponse?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Ollama.ErrorResponse).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickResponse(), typeInfo);
            }
        }
    }
}