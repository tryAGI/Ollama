#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct OpenAITextCompletionRequest : global::System.IEquatable<OpenAITextCompletionRequest>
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
        public global::Ollama.OpenAITextCompletionRequestVariant2? OpenAITextCompletionRequestVariant2 { get; init; }
#else
        public global::Ollama.OpenAITextCompletionRequestVariant2? OpenAITextCompletionRequestVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OpenAITextCompletionRequestVariant2))]
#endif
        public bool IsOpenAITextCompletionRequestVariant2 => OpenAITextCompletionRequestVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOpenAITextCompletionRequestVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Ollama.OpenAITextCompletionRequestVariant2? value)
        {
            value = OpenAITextCompletionRequestVariant2;
            return IsOpenAITextCompletionRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAITextCompletionRequestVariant2 PickOpenAITextCompletionRequestVariant2() => OpenAITextCompletionRequestVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OpenAITextCompletionRequestVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator OpenAITextCompletionRequest(global::Ollama.OpenAIGenerationOptions value) => new OpenAITextCompletionRequest((global::Ollama.OpenAIGenerationOptions?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Ollama.OpenAIGenerationOptions?(OpenAITextCompletionRequest @this) => @this.GenerationOptions;

        /// <summary>
        ///
        /// </summary>
        public OpenAITextCompletionRequest(global::Ollama.OpenAIGenerationOptions? value)
        {
            GenerationOptions = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OpenAITextCompletionRequest FromGenerationOptions(global::Ollama.OpenAIGenerationOptions? value) => new OpenAITextCompletionRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OpenAITextCompletionRequest(global::Ollama.OpenAITextCompletionRequestVariant2 value) => new OpenAITextCompletionRequest((global::Ollama.OpenAITextCompletionRequestVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Ollama.OpenAITextCompletionRequestVariant2?(OpenAITextCompletionRequest @this) => @this.OpenAITextCompletionRequestVariant2;

        /// <summary>
        ///
        /// </summary>
        public OpenAITextCompletionRequest(global::Ollama.OpenAITextCompletionRequestVariant2? value)
        {
            OpenAITextCompletionRequestVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OpenAITextCompletionRequest FromOpenAITextCompletionRequestVariant2(global::Ollama.OpenAITextCompletionRequestVariant2? value) => new OpenAITextCompletionRequest(value);

        /// <summary>
        ///
        /// </summary>
        public OpenAITextCompletionRequest(
            global::Ollama.OpenAIGenerationOptions? generationOptions,
            global::Ollama.OpenAITextCompletionRequestVariant2? openAITextCompletionRequestVariant2
            )
        {
            GenerationOptions = generationOptions;
            OpenAITextCompletionRequestVariant2 = openAITextCompletionRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            OpenAITextCompletionRequestVariant2 as object ??
            GenerationOptions as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            GenerationOptions?.ToString() ??
            OpenAITextCompletionRequestVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsGenerationOptions && IsOpenAITextCompletionRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Ollama.OpenAIGenerationOptions, TResult>? generationOptions = null,
            global::System.Func<global::Ollama.OpenAITextCompletionRequestVariant2, TResult>? openAITextCompletionRequestVariant2 = null,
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
            else if (OpenAITextCompletionRequestVariant2 is { } __value1 && openAITextCompletionRequestVariant2 != null)
            {
                return openAITextCompletionRequestVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Ollama.OpenAIGenerationOptions>? generationOptions = null,

            global::System.Action<global::Ollama.OpenAITextCompletionRequestVariant2>? openAITextCompletionRequestVariant2 = null,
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
            else if (OpenAITextCompletionRequestVariant2 is { } __value1)
            {
                openAITextCompletionRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Ollama.OpenAIGenerationOptions>? generationOptions = null,
            global::System.Action<global::Ollama.OpenAITextCompletionRequestVariant2>? openAITextCompletionRequestVariant2 = null,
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
            else if (OpenAITextCompletionRequestVariant2 is { } __value1)
            {
                openAITextCompletionRequestVariant2?.Invoke(__value1);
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
                OpenAITextCompletionRequestVariant2,
                typeof(global::Ollama.OpenAITextCompletionRequestVariant2),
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
        public bool Equals(OpenAITextCompletionRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Ollama.OpenAIGenerationOptions?>.Default.Equals(GenerationOptions, other.GenerationOptions) &&
                global::System.Collections.Generic.EqualityComparer<global::Ollama.OpenAITextCompletionRequestVariant2?>.Default.Equals(OpenAITextCompletionRequestVariant2, other.OpenAITextCompletionRequestVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(OpenAITextCompletionRequest obj1, OpenAITextCompletionRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<OpenAITextCompletionRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(OpenAITextCompletionRequest obj1, OpenAITextCompletionRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is OpenAITextCompletionRequest o && Equals(o);
        }
    }
}
