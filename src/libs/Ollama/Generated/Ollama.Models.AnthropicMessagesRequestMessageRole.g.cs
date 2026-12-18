
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Role of the sender. Use user for a user turn or assistant for an earlier model turn.
    /// </summary>
    public enum AnthropicMessagesRequestMessageRole
    {
        /// <summary>
        ///
        /// </summary>
        Assistant,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AnthropicMessagesRequestMessageRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnthropicMessagesRequestMessageRole value)
        {
            return value switch
            {
                AnthropicMessagesRequestMessageRole.Assistant => "assistant",
                AnthropicMessagesRequestMessageRole.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnthropicMessagesRequestMessageRole? ToEnum(string value)
        {
            return value switch
            {
                "assistant" => AnthropicMessagesRequestMessageRole.Assistant,
                "user" => AnthropicMessagesRequestMessageRole.User,
                _ => null,
            };
        }
    }
}