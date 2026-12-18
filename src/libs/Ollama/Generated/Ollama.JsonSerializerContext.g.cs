
#nullable enable

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    #pragma warning disable CS3016 // Converter type array in this attribute is not CLS-compliant.
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
            typeof(global::Ollama.JsonConverters.OpenAISpeechRequestResponseFormatJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAISpeechRequestResponseFormatNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAIAudioTextRequestResponseFormatJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAIAudioTextRequestResponseFormatNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAIAudioVerboseTextResponseTaskJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAIAudioVerboseTextResponseTaskNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.ChatMessageRoleJsonConverter),

            typeof(global::Ollama.JsonConverters.ChatMessageRoleNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.ToolDefinitionTypeJsonConverter),

            typeof(global::Ollama.JsonConverters.ToolDefinitionTypeNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAIChatCompletionRequestVariant2ResponseFormatTypeJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAIChatCompletionRequestVariant2ResponseFormatTypeNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAIResponsesRequestTruncationJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAIResponsesRequestTruncationNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.ChatRequestFormatEnumJsonConverter),

            typeof(global::Ollama.JsonConverters.ChatRequestFormatEnumNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.ChatResponseMessageRoleJsonConverter),

            typeof(global::Ollama.JsonConverters.ChatResponseMessageRoleNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAIEmbeddingRequestEncodingFormatJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAIEmbeddingRequestEncodingFormatNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.SystemOneChoiceQuestionTypeJsonConverter),

            typeof(global::Ollama.JsonConverters.SystemOneChoiceQuestionTypeNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.SystemOneNoulQuestionTypeJsonConverter),

            typeof(global::Ollama.JsonConverters.SystemOneNoulQuestionTypeNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.SystemOneScoreQuestionTypeJsonConverter),

            typeof(global::Ollama.JsonConverters.SystemOneScoreQuestionTypeNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.SystemOneChoiceAnswerTypeJsonConverter),

            typeof(global::Ollama.JsonConverters.SystemOneChoiceAnswerTypeNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.SystemOneNoulAnswerTypeJsonConverter),

            typeof(global::Ollama.JsonConverters.SystemOneNoulAnswerTypeNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.SystemOneScoreAnswerTypeJsonConverter),

            typeof(global::Ollama.JsonConverters.SystemOneScoreAnswerTypeNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageResponseRangeJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageResponseRangeNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageResponseScopeJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageResponseScopeNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageResponseGranularityJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageResponseGranularityNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageResponseGroupByJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageResponseGroupByNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.AnthropicMessagesRequestMessageRoleJsonConverter),

            typeof(global::Ollama.JsonConverters.AnthropicMessagesRequestMessageRoleNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.AnthropicMessagesRequestThinkingTypeJsonConverter),

            typeof(global::Ollama.JsonConverters.AnthropicMessagesRequestThinkingTypeNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageRangeJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageRangeNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageScopeJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageScopeNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageGroupByJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageGroupByNullableJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAIAudioTranslationRequestJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAIChatCompletionRequestJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAITextCompletionRequestJsonConverter),

            typeof(global::Ollama.JsonConverters.OpenAIGenerationHTTPErrorJsonConverter),

            typeof(global::Ollama.JsonConverters.ThinkValueJsonConverter),

            typeof(global::Ollama.JsonConverters.SystemOneContentJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageGroupJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageSummaryJsonConverter),

            typeof(global::Ollama.JsonConverters.UsageBucketJsonConverter),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, object>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, double?>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Ollama.OpenAIChatContentPart>>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::Ollama.OpenAIChatContentPartImageUrl>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<object>>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item>>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Ollama.OneOf<global::Ollama.OpenAIResponsesInputMessage, global::Ollama.OpenAIResponsesFunctionCall, global::Ollama.OpenAIResponsesFunctionCallOutput, global::Ollama.OpenAIResponsesRequestInputVariant2Item>>>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<global::Ollama.OpenAIResponsesInputMessage, global::Ollama.OpenAIResponsesFunctionCall, global::Ollama.OpenAIResponsesFunctionCallOutput, global::Ollama.OpenAIResponsesRequestInputVariant2Item>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<global::Ollama.ChatRequestFormatEnum?, object>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, double?>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<bool?, string>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<bool?, string>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<global::System.Collections.Generic.IList<float>, string>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<global::Ollama.SystemOneChoiceQuestion, global::Ollama.SystemOneNoulQuestion, global::Ollama.SystemOneScoreQuestion>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, double?>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<global::Ollama.SystemOneChoiceAnswer, global::Ollama.SystemOneNoulAnswer, global::Ollama.SystemOneScoreAnswer>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<global::Ollama.IncludedBalance, global::Ollama.LegacyIncludedBalance>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Ollama.AnthropicMessageInputBlock>>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestSystemVariant2Item>>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<object>>),

            typeof(global::Ollama.JsonConverters.AnyOfJsonConverter<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>),

            typeof(global::Ollama.JsonConverters.AnyOfJsonConverter<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>),

            typeof(global::Ollama.JsonConverters.OneOfJsonConverter<global::Ollama.OpenAIModelEndpointError, global::Ollama.ErrorResponse>),

            typeof(global::Ollama.JsonConverters.UnixTimestampJsonConverter),
        })]
    #pragma warning restore CS3016
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.JsonSerializerContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAISpeechRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAISpeechRequestResponseFormat), TypeInfoPropertyName = "OpenAISpeechRequestResponseFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIAudioTextRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIAudioTextRequestResponseFormat), TypeInfoPropertyName = "OpenAIAudioTextRequestResponseFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIAudioTranslationRequest), TypeInfoPropertyName = "OpenAIAudioTranslationRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIAudioTranslationRequestVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIAudioTextResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIAudioVerboseTextResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIAudioVerboseTextResponseTask), TypeInfoPropertyName = "OpenAIAudioVerboseTextResponseTask2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAIAudioVerboseTextResponseSegment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIAudioVerboseTextResponseSegment))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIAudioErrorResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIAudioErrorResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ModelOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(float))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.IList<string>>), TypeInfoPropertyName = "OneOfStringIListString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.GenerateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, object>), TypeInfoPropertyName = "OneOfStringObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ThinkValue), TypeInfoPropertyName = "ThinkValue2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, double?>), TypeInfoPropertyName = "OneOfStringDouble2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.GenerateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.Logprob>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.Logprob))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.GenerateStreamEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ChatMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ChatMessageRole), TypeInfoPropertyName = "ChatMessageRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.ToolCall>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ToolCall))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ToolCallFunction))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ToolDefinition))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ToolDefinitionType), TypeInfoPropertyName = "ToolDefinitionType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ToolDefinitionFunction))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIGenerationOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIGenerationOptionsStreamOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatCompletionRequest), TypeInfoPropertyName = "OpenAIChatCompletionRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatCompletionRequestVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAIChatCompletionRequestVariant2Message>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatCompletionRequestVariant2Message))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.OpenAIChatContentPart>>), TypeInfoPropertyName = "OneOfStringIListOpenAIChatContentPart2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAIChatContentPart>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatContentPart))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAIChatToolCall>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatToolCall))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormat))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatType), TypeInfoPropertyName = "OpenAIChatCompletionRequestVariant2ResponseFormatType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatJsonSchema))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAIChatCompletionRequestVariant2Tool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatCompletionRequestVariant2Tool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIGenerationFunction))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatCompletionRequestVariant2Reasoning))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::Ollama.OpenAIChatContentPartImageUrl>), TypeInfoPropertyName = "OneOfStringOpenAIChatContentPartImageUrl2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatContentPartImageUrl))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatContentPartInputAudio))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatToolCallFunction))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAITextCompletionRequest), TypeInfoPropertyName = "OpenAITextCompletionRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAITextCompletionRequestVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIGenerationUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIGenerationUsagePromptTokensDetails))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatCompletionResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAIChatCompletionResponseChoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatCompletionResponseChoice))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIChatCompletionResponseChoiceMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAITextCompletionResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAITextCompletionResponseChoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAITextCompletionResponseChoice))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesInputMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.IList<object>>), TypeInfoPropertyName = "OneOfStringIListObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesFunctionCall))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesFunctionCallOutput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item>>), TypeInfoPropertyName = "OneOfStringIListOpenAIResponsesFunctionCallOutputOutputVariant2Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.OneOf<global::Ollama.OpenAIResponsesInputMessage, global::Ollama.OpenAIResponsesFunctionCall, global::Ollama.OpenAIResponsesFunctionCallOutput, global::Ollama.OpenAIResponsesRequestInputVariant2Item>>>), TypeInfoPropertyName = "OpenAIResponsesRequestInputVariant2Item_c73bfedb1ac5a86e")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OneOf<global::Ollama.OpenAIResponsesInputMessage, global::Ollama.OpenAIResponsesFunctionCall, global::Ollama.OpenAIResponsesFunctionCallOutput, global::Ollama.OpenAIResponsesRequestInputVariant2Item>>), TypeInfoPropertyName = "OpenAIResponsesRequestInputVariant2Item_c1402e3fbe712075")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<global::Ollama.OpenAIResponsesInputMessage, global::Ollama.OpenAIResponsesFunctionCall, global::Ollama.OpenAIResponsesFunctionCallOutput, global::Ollama.OpenAIResponsesRequestInputVariant2Item>), TypeInfoPropertyName = "OpenAIResponsesRequestInputVariant2Item_7aed551a62b796ee")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesRequestInputVariant2Item))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesRequestTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesRequestTool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesRequestTruncation), TypeInfoPropertyName = "OpenAIResponsesRequestTruncation2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesRequestReasoning))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesRequestText))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesRequestTextFormat))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesResponseOutputItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesResponseOutputItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesResponseOutputItemContentItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesResponseOutputItemContentItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesResponseOutputItemSummaryItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesResponseOutputItemSummaryItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesResponseIncompleteDetails))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesResponseUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesResponseUsageInputTokensDetails))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIResponsesResponseUsageOutputTokensDetails))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIGenerationHTTPError), TypeInfoPropertyName = "OpenAIGenerationHTTPError2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIGenerationError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ErrorResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIGenerationErrorError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ChatRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.ChatMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.ToolDefinition>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<global::Ollama.ChatRequestFormatEnum?, object>), TypeInfoPropertyName = "OneOfChatRequestFormatEnumObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ChatRequestFormatEnum), TypeInfoPropertyName = "ChatRequestFormatEnum2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ChatResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ChatResponseMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ChatResponseMessageRole), TypeInfoPropertyName = "ChatResponseMessageRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ChatStreamEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ChatStreamEventMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.Thinking))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OneOf<bool?, string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<bool?, string>), TypeInfoPropertyName = "OneOfBooleanString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.StatusEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.StatusResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.EmbedRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.EmbedResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIModel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIModelList))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAIModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIEmbeddingRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIEmbeddingRequestEncodingFormat), TypeInfoPropertyName = "OpenAIEmbeddingRequestEncodingFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIEmbeddingList))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.OpenAIEmbeddingListDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIEmbeddingListDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<global::System.Collections.Generic.IList<float>, string>), TypeInfoPropertyName = "OneOfIListSingleString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<float>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIEmbeddingListUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIModelEndpointError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OpenAIModelEndpointErrorError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.CreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>), TypeInfoPropertyName = "DictionaryStringString_System_Collections_Generic_Dictionary_string_string")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.CopyRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.DeleteRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.PullRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.PushRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ShowRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ShowResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ModelSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ModelSummaryDetails))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.ListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.ModelSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.Ps))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.PsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.Ps>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.WebSearchRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.WebSearchResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.WebSearchResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.WebSearchResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.WebFetchRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.WebFetchResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.VersionResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.TokenLogprob))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<long>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.TokenLogprob>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneContent), TypeInfoPropertyName = "SystemOneContent2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneChoiceQuestion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneChoiceQuestionType), TypeInfoPropertyName = "SystemOneChoiceQuestionType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string?>), TypeInfoPropertyName = "DictionaryStringString_System_Collections_Generic_Dictionary_string_string_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneNoulQuestion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneNoulQuestionType), TypeInfoPropertyName = "SystemOneNoulQuestionType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneNoulQuestionCriteria))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneScoreQuestion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneScoreQuestionType), TypeInfoPropertyName = "SystemOneScoreQuestionType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<byte[]>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<global::Ollama.SystemOneChoiceQuestion, global::Ollama.SystemOneNoulQuestion, global::Ollama.SystemOneScoreQuestion>), TypeInfoPropertyName = "OneOfSystemOneChoiceQuestionSystemOneNoulQuestionSystemOneScoreQuestion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneChoiceAnswer))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneChoiceAnswerType), TypeInfoPropertyName = "SystemOneChoiceAnswerType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneNoulAnswer))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneNoulAnswerType), TypeInfoPropertyName = "SystemOneNoulAnswerType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneScoreAnswer))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneScoreAnswerType), TypeInfoPropertyName = "SystemOneScoreAnswerType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<global::Ollama.SystemOneChoiceAnswer, global::Ollama.SystemOneNoulAnswer, global::Ollama.SystemOneScoreAnswer>), TypeInfoPropertyName = "OneOfSystemOneChoiceAnswerSystemOneNoulAnswerSystemOneScoreAnswer2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.SystemOneResponseUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageMetrics))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageGroup), TypeInfoPropertyName = "UsageGroup2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageGroupVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageSummary), TypeInfoPropertyName = "UsageSummary2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageSummaryVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.UsageGroup>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageBucket), TypeInfoPropertyName = "UsageBucket2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageBucketVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageResponseRange), TypeInfoPropertyName = "UsageResponseRange2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageResponseScope), TypeInfoPropertyName = "UsageResponseScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageResponseGranularity), TypeInfoPropertyName = "UsageResponseGranularity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageResponseGroupBy), TypeInfoPropertyName = "UsageResponseGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.UsageBucket>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.IncludedBalance))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.IncludedBalancePeriod))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.LegacyBalanceLimit))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.LegacyIncludedBalance))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.BalanceResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<global::Ollama.IncludedBalance, global::Ollama.LegacyIncludedBalance>), TypeInfoPropertyName = "OneOfIncludedBalanceLegacyIncludedBalance2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.BalanceResponsePurchased))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessagesRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessagesRequestMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessagesRequestMessageRole), TypeInfoPropertyName = "AnthropicMessagesRequestMessageRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.AnthropicMessageInputBlock>>), TypeInfoPropertyName = "OneOfStringIListAnthropicMessageInputBlock2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.AnthropicMessageInputBlock>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessageInputBlock))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestSystemVariant2Item>>), TypeInfoPropertyName = "OneOfStringIListAnthropicMessagesRequestSystemVariant2Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestSystemVariant2Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessagesRequestSystemVariant2Item))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessagesRequestTool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessagesRequestThinking))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessagesRequestThinkingType), TypeInfoPropertyName = "AnthropicMessagesRequestThinkingType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessagesRequestOutputConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessageInputBlockSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessagesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesResponseContentItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessagesResponseContentItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessagesResponseUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessagesError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnthropicMessagesErrorError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageRange), TypeInfoPropertyName = "UsageRange2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageScope), TypeInfoPropertyName = "UsageScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.UsageGroupBy), TypeInfoPropertyName = "UsageGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.AnyOf<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>), TypeInfoPropertyName = "AnyOfOpenAIAudioTextResponseOpenAIAudioVerboseTextResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<global::Ollama.OpenAIModelEndpointError, global::Ollama.ErrorResponse>), TypeInfoPropertyName = "OneOfOpenAIModelEndpointErrorErrorResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.OneOf<global::Ollama.OpenAIResponsesInputMessage, global::Ollama.OpenAIResponsesFunctionCall, global::Ollama.OpenAIResponsesFunctionCallOutput, global::Ollama.OpenAIResponsesRequestInputVariant2Item>>>?), TypeInfoPropertyName = "OpenAIResponsesRequestInputVariant2Item_e8e3879ec8bbe3f2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<global::Ollama.OpenAIResponsesInputMessage, global::Ollama.OpenAIResponsesFunctionCall, global::Ollama.OpenAIResponsesFunctionCallOutput, global::Ollama.OpenAIResponsesRequestInputVariant2Item>?), TypeInfoPropertyName = "OpenAIResponsesRequestInputVariant2Item_55fcaa08c3d7a90b")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAIAudioVerboseTextResponseSegment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.List<string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.Logprob>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.ToolCall>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAIChatCompletionRequestVariant2Message>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.List<global::Ollama.OpenAIChatContentPart>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAIChatContentPart>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAIChatToolCall>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAIChatCompletionRequestVariant2Tool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAIChatCompletionResponseChoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAITextCompletionResponseChoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.List<object>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.List<global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.List<global::Ollama.OneOf<global::Ollama.OpenAIResponsesInputMessage, global::Ollama.OpenAIResponsesFunctionCall, global::Ollama.OpenAIResponsesFunctionCallOutput, global::Ollama.OpenAIResponsesRequestInputVariant2Item>>>), TypeInfoPropertyName = "OpenAIResponsesRequestInputVariant2Item_7d8e57514b9fb3f2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OneOf<global::Ollama.OpenAIResponsesInputMessage, global::Ollama.OpenAIResponsesFunctionCall, global::Ollama.OpenAIResponsesFunctionCallOutput, global::Ollama.OpenAIResponsesRequestInputVariant2Item>>), TypeInfoPropertyName = "OpenAIResponsesRequestInputVariant2Item_3cc878aaa7645704")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAIResponsesRequestTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAIResponsesResponseOutputItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAIResponsesResponseOutputItemContentItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAIResponsesResponseOutputItemSummaryItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.ChatMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.ToolDefinition>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OneOf<bool?, string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.List<double>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAIModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.OpenAIEmbeddingListDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<global::System.Collections.Generic.List<float>, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<float>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.ModelSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.Ps>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.WebSearchResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<long>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.TokenLogprob>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<byte[]>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.UsageGroup>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.UsageBucket>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.AnthropicMessagesRequestMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.List<global::Ollama.AnthropicMessageInputBlock>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.AnthropicMessageInputBlock>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Ollama.OneOf<string, global::System.Collections.Generic.List<global::Ollama.AnthropicMessagesRequestSystemVariant2Item>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.AnthropicMessagesRequestSystemVariant2Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.AnthropicMessagesRequestTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Ollama.AnthropicMessagesResponseContentItem>))]
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}