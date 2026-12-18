
#nullable enable

namespace Ollama
{
    /// <summary>
    /// Use `adaptive` to follow `output_config.effort` or the model default. Use `enabled` or `disabled` to turn thinking on or off.
    /// </summary>
    public enum AnthropicMessagesRequestThinkingType
    {
        /// <summary>
        ///
        /// </summary>
        Adaptive,
        /// <summary>
        ///
        /// </summary>
        Disabled,
        /// <summary>
        ///
        /// </summary>
        Enabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AnthropicMessagesRequestThinkingTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnthropicMessagesRequestThinkingType value)
        {
            return value switch
            {
                AnthropicMessagesRequestThinkingType.Adaptive => "adaptive",
                AnthropicMessagesRequestThinkingType.Disabled => "disabled",
                AnthropicMessagesRequestThinkingType.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnthropicMessagesRequestThinkingType? ToEnum(string value)
        {
            return value switch
            {
                "adaptive" => AnthropicMessagesRequestThinkingType.Adaptive,
                "disabled" => AnthropicMessagesRequestThinkingType.Disabled,
                "enabled" => AnthropicMessagesRequestThinkingType.Enabled,
                _ => null,
            };
        }
    }
}