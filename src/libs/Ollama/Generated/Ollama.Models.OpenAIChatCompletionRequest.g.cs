#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct OpenAIChatCompletionRequest : global::System.IEquatable<OpenAIChatCompletionRequest>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Ollama.OpenAIGenerationOptions? GenerationOptions { get; init; }
#else
        public global::Ollama.OpenAIGenerationOptions? GenerationOptions { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GenerationOptions))]
#endif
        public bool IsGenerationOptions => GenerationOptions != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGenerationOptions(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Ollama.OpenAIGenerationOptions? value)
        {
            value = GenerationOptions;
            return IsGenerationOptions;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIGenerationOptions PickGenerationOptions() => GenerationOptions is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GenerationOptions' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Ollama.OpenAIChatCompletionRequestVariant2? OpenAIChatCompletionRequestVariant2 { get; init; }
#else
        public global::Ollama.OpenAIChatCompletionRequestVariant2? OpenAIChatCompletionRequestVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OpenAIChatCompletionRequestVariant2))]
#endif
        public bool IsOpenAIChatCompletionRequestVariant2 => OpenAIChatCompletionRequestVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOpenAIChatCompletionRequestVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Ollama.OpenAIChatCompletionRequestVariant2? value)
        {
            value = OpenAIChatCompletionRequestVariant2;
            return IsOpenAIChatCompletionRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatCompletionRequestVariant2 PickOpenAIChatCompletionRequestVariant2() => OpenAIChatCompletionRequestVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OpenAIChatCompletionRequestVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator OpenAIChatCompletionRequest(global::Ollama.OpenAIGenerationOptions value) => new OpenAIChatCompletionRequest((global::Ollama.OpenAIGenerationOptions?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Ollama.OpenAIGenerationOptions?(OpenAIChatCompletionRequest @this) => @this.GenerationOptions;

        /// <summary>
        ///
        /// </summary>
        public OpenAIChatCompletionRequest(global::Ollama.OpenAIGenerationOptions? value)
        {
            GenerationOptions = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OpenAIChatCompletionRequest FromGenerationOptions(global::Ollama.OpenAIGenerationOptions? value) => new OpenAIChatCompletionRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OpenAIChatCompletionRequest(global::Ollama.OpenAIChatCompletionRequestVariant2 value) => new OpenAIChatCompletionRequest((global::Ollama.OpenAIChatCompletionRequestVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Ollama.OpenAIChatCompletionRequestVariant2?(OpenAIChatCompletionRequest @this) => @this.OpenAIChatCompletionRequestVariant2;

        /// <summary>
        ///
        /// </summary>
        public OpenAIChatCompletionRequest(global::Ollama.OpenAIChatCompletionRequestVariant2? value)
        {
            OpenAIChatCompletionRequestVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OpenAIChatCompletionRequest FromOpenAIChatCompletionRequestVariant2(global::Ollama.OpenAIChatCompletionRequestVariant2? value) => new OpenAIChatCompletionRequest(value);

        /// <summary>
        ///
        /// </summary>
        public OpenAIChatCompletionRequest(
            global::Ollama.OpenAIGenerationOptions? generationOptions,
            global::Ollama.OpenAIChatCompletionRequestVariant2? openAIChatCompletionRequestVariant2
            )
        {
            GenerationOptions = generationOptions;
            OpenAIChatCompletionRequestVariant2 = openAIChatCompletionRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            OpenAIChatCompletionRequestVariant2 as object ??
            GenerationOptions as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            GenerationOptions?.ToString() ??
            OpenAIChatCompletionRequestVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsGenerationOptions && IsOpenAIChatCompletionRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Ollama.OpenAIGenerationOptions, TResult>? generationOptions = null,
            global::System.Func<global::Ollama.OpenAIChatCompletionRequestVariant2, TResult>? openAIChatCompletionRequestVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (GenerationOptions is { } __value0 && generationOptions != null)
            {
                return generationOptions(__value0);
            }
            else if (OpenAIChatCompletionRequestVariant2 is { } __value1 && openAIChatCompletionRequestVariant2 != null)
            {
                return openAIChatCompletionRequestVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Ollama.OpenAIGenerationOptions>? generationOptions = null,

            global::System.Action<global::Ollama.OpenAIChatCompletionRequestVariant2>? openAIChatCompletionRequestVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (GenerationOptions is { } __value0)
            {
                generationOptions?.Invoke(__value0);
            }
            else if (OpenAIChatCompletionRequestVariant2 is { } __value1)
            {
                openAIChatCompletionRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Ollama.OpenAIGenerationOptions>? generationOptions = null,
            global::System.Action<global::Ollama.OpenAIChatCompletionRequestVariant2>? openAIChatCompletionRequestVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (GenerationOptions is { } __value0)
            {
                generationOptions?.Invoke(__value0);
            }
            else if (OpenAIChatCompletionRequestVariant2 is { } __value1)
            {
                openAIChatCompletionRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                GenerationOptions,
                typeof(global::Ollama.OpenAIGenerationOptions),
                OpenAIChatCompletionRequestVariant2,
                typeof(global::Ollama.OpenAIChatCompletionRequestVariant2),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(OpenAIChatCompletionRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Ollama.OpenAIGenerationOptions?>.Default.Equals(GenerationOptions, other.GenerationOptions) &&
                global::System.Collections.Generic.EqualityComparer<global::Ollama.OpenAIChatCompletionRequestVariant2?>.Default.Equals(OpenAIChatCompletionRequestVariant2, other.OpenAIChatCompletionRequestVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(OpenAIChatCompletionRequest obj1, OpenAIChatCompletionRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<OpenAIChatCompletionRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(OpenAIChatCompletionRequest obj1, OpenAIChatCompletionRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is OpenAIChatCompletionRequest o && Equals(o);
        }
    }
}
