#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct OpenAIAudioTranslationRequest : global::System.IEquatable<OpenAIAudioTranslationRequest>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Ollama.OpenAIAudioTextRequest? Text { get; init; }
#else
        public global::Ollama.OpenAIAudioTextRequest? Text { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Text))]
#endif
        public bool IsText => Text != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Ollama.OpenAIAudioTextRequest? value)
        {
            value = Text;
            return IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIAudioTextRequest PickText() => Text is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Text' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Ollama.OpenAIAudioTranslationRequestVariant2? OpenAIAudioTranslationRequestVariant2 { get; init; }
#else
        public global::Ollama.OpenAIAudioTranslationRequestVariant2? OpenAIAudioTranslationRequestVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OpenAIAudioTranslationRequestVariant2))]
#endif
        public bool IsOpenAIAudioTranslationRequestVariant2 => OpenAIAudioTranslationRequestVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOpenAIAudioTranslationRequestVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Ollama.OpenAIAudioTranslationRequestVariant2? value)
        {
            value = OpenAIAudioTranslationRequestVariant2;
            return IsOpenAIAudioTranslationRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIAudioTranslationRequestVariant2 PickOpenAIAudioTranslationRequestVariant2() => OpenAIAudioTranslationRequestVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OpenAIAudioTranslationRequestVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator OpenAIAudioTranslationRequest(global::Ollama.OpenAIAudioTextRequest value) => new OpenAIAudioTranslationRequest((global::Ollama.OpenAIAudioTextRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Ollama.OpenAIAudioTextRequest?(OpenAIAudioTranslationRequest @this) => @this.Text;

        /// <summary>
        ///
        /// </summary>
        public OpenAIAudioTranslationRequest(global::Ollama.OpenAIAudioTextRequest? value)
        {
            Text = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OpenAIAudioTranslationRequest FromText(global::Ollama.OpenAIAudioTextRequest? value) => new OpenAIAudioTranslationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OpenAIAudioTranslationRequest(global::Ollama.OpenAIAudioTranslationRequestVariant2 value) => new OpenAIAudioTranslationRequest((global::Ollama.OpenAIAudioTranslationRequestVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Ollama.OpenAIAudioTranslationRequestVariant2?(OpenAIAudioTranslationRequest @this) => @this.OpenAIAudioTranslationRequestVariant2;

        /// <summary>
        ///
        /// </summary>
        public OpenAIAudioTranslationRequest(global::Ollama.OpenAIAudioTranslationRequestVariant2? value)
        {
            OpenAIAudioTranslationRequestVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OpenAIAudioTranslationRequest FromOpenAIAudioTranslationRequestVariant2(global::Ollama.OpenAIAudioTranslationRequestVariant2? value) => new OpenAIAudioTranslationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public OpenAIAudioTranslationRequest(
            global::Ollama.OpenAIAudioTextRequest? text,
            global::Ollama.OpenAIAudioTranslationRequestVariant2? openAIAudioTranslationRequestVariant2
            )
        {
            Text = text;
            OpenAIAudioTranslationRequestVariant2 = openAIAudioTranslationRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            OpenAIAudioTranslationRequestVariant2 as object ??
            Text as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Text?.ToString() ??
            OpenAIAudioTranslationRequestVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsText && IsOpenAIAudioTranslationRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Ollama.OpenAIAudioTextRequest, TResult>? text = null,
            global::System.Func<global::Ollama.OpenAIAudioTranslationRequestVariant2, TResult>? openAIAudioTranslationRequestVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0 && text != null)
            {
                return text(__value0);
            }
            else if (OpenAIAudioTranslationRequestVariant2 is { } __value1 && openAIAudioTranslationRequestVariant2 != null)
            {
                return openAIAudioTranslationRequestVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Ollama.OpenAIAudioTextRequest>? text = null,

            global::System.Action<global::Ollama.OpenAIAudioTranslationRequestVariant2>? openAIAudioTranslationRequestVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (OpenAIAudioTranslationRequestVariant2 is { } __value1)
            {
                openAIAudioTranslationRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Ollama.OpenAIAudioTextRequest>? text = null,
            global::System.Action<global::Ollama.OpenAIAudioTranslationRequestVariant2>? openAIAudioTranslationRequestVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (OpenAIAudioTranslationRequestVariant2 is { } __value1)
            {
                openAIAudioTranslationRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Text,
                typeof(global::Ollama.OpenAIAudioTextRequest),
                OpenAIAudioTranslationRequestVariant2,
                typeof(global::Ollama.OpenAIAudioTranslationRequestVariant2),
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
        public bool Equals(OpenAIAudioTranslationRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Ollama.OpenAIAudioTextRequest?>.Default.Equals(Text, other.Text) &&
                global::System.Collections.Generic.EqualityComparer<global::Ollama.OpenAIAudioTranslationRequestVariant2?>.Default.Equals(OpenAIAudioTranslationRequestVariant2, other.OpenAIAudioTranslationRequestVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(OpenAIAudioTranslationRequest obj1, OpenAIAudioTranslationRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<OpenAIAudioTranslationRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(OpenAIAudioTranslationRequest obj1, OpenAIAudioTranslationRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is OpenAIAudioTranslationRequest o && Equals(o);
        }
    }
}
