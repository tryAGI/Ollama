#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct OpenAIGenerationHTTPError : global::System.IEquatable<OpenAIGenerationHTTPError>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Ollama.OpenAIGenerationError? OpenAIGenerationError { get; init; }
#else
        public global::Ollama.OpenAIGenerationError? OpenAIGenerationError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OpenAIGenerationError))]
#endif
        public bool IsOpenAIGenerationError => OpenAIGenerationError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOpenAIGenerationError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Ollama.OpenAIGenerationError? value)
        {
            value = OpenAIGenerationError;
            return IsOpenAIGenerationError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIGenerationError PickOpenAIGenerationError() => OpenAIGenerationError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OpenAIGenerationError' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Ollama.ErrorResponse? Response { get; init; }
#else
        public global::Ollama.ErrorResponse? Response { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Response))]
#endif
        public bool IsResponse => Response != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Ollama.ErrorResponse? value)
        {
            value = Response;
            return IsResponse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ErrorResponse PickResponse() => Response is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Response' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator OpenAIGenerationHTTPError(global::Ollama.OpenAIGenerationError value) => new OpenAIGenerationHTTPError((global::Ollama.OpenAIGenerationError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Ollama.OpenAIGenerationError?(OpenAIGenerationHTTPError @this) => @this.OpenAIGenerationError;

        /// <summary>
        ///
        /// </summary>
        public OpenAIGenerationHTTPError(global::Ollama.OpenAIGenerationError? value)
        {
            OpenAIGenerationError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OpenAIGenerationHTTPError FromOpenAIGenerationError(global::Ollama.OpenAIGenerationError? value) => new OpenAIGenerationHTTPError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OpenAIGenerationHTTPError(global::Ollama.ErrorResponse value) => new OpenAIGenerationHTTPError((global::Ollama.ErrorResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Ollama.ErrorResponse?(OpenAIGenerationHTTPError @this) => @this.Response;

        /// <summary>
        ///
        /// </summary>
        public OpenAIGenerationHTTPError(global::Ollama.ErrorResponse? value)
        {
            Response = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OpenAIGenerationHTTPError FromResponse(global::Ollama.ErrorResponse? value) => new OpenAIGenerationHTTPError(value);

        /// <summary>
        ///
        /// </summary>
        public OpenAIGenerationHTTPError(
            global::Ollama.OpenAIGenerationError? openAIGenerationError,
            global::Ollama.ErrorResponse? response
            )
        {
            OpenAIGenerationError = openAIGenerationError;
            Response = response;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Response as object ??
            OpenAIGenerationError as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            OpenAIGenerationError?.ToString() ??
            Response?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsOpenAIGenerationError && !IsResponse || !IsOpenAIGenerationError && IsResponse;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Ollama.OpenAIGenerationError, TResult>? openAIGenerationError = null,
            global::System.Func<global::Ollama.ErrorResponse, TResult>? response = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OpenAIGenerationError is { } __value0 && openAIGenerationError != null)
            {
                return openAIGenerationError(__value0);
            }
            else if (Response is { } __value1 && response != null)
            {
                return response(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Ollama.OpenAIGenerationError>? openAIGenerationError = null,

            global::System.Action<global::Ollama.ErrorResponse>? response = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OpenAIGenerationError is { } __value0)
            {
                openAIGenerationError?.Invoke(__value0);
            }
            else if (Response is { } __value1)
            {
                response?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Ollama.OpenAIGenerationError>? openAIGenerationError = null,
            global::System.Action<global::Ollama.ErrorResponse>? response = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OpenAIGenerationError is { } __value0)
            {
                openAIGenerationError?.Invoke(__value0);
            }
            else if (Response is { } __value1)
            {
                response?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                OpenAIGenerationError,
                typeof(global::Ollama.OpenAIGenerationError),
                Response,
                typeof(global::Ollama.ErrorResponse),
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
        public bool Equals(OpenAIGenerationHTTPError other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Ollama.OpenAIGenerationError?>.Default.Equals(OpenAIGenerationError, other.OpenAIGenerationError) &&
                global::System.Collections.Generic.EqualityComparer<global::Ollama.ErrorResponse?>.Default.Equals(Response, other.Response)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(OpenAIGenerationHTTPError obj1, OpenAIGenerationHTTPError obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<OpenAIGenerationHTTPError>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(OpenAIGenerationHTTPError obj1, OpenAIGenerationHTTPError obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is OpenAIGenerationHTTPError o && Equals(o);
        }
    }
}
