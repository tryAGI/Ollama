
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Ollama
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAISpeechRequest? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAISpeechRequestResponseFormat? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIAudioTextRequest? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIAudioTextRequestResponseFormat? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIAudioTranslationRequest? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIAudioTranslationRequestVariant2? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIAudioTextResponse? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIAudioVerboseTextResponse? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIAudioVerboseTextResponseTask? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIAudioVerboseTextResponseSegment>? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIAudioVerboseTextResponseSegment? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIAudioErrorResponse? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIAudioErrorResponseError? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ModelOptions? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public float? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, global::System.Collections.Generic.IList<string>>? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.GenerateRequest? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, object>? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ThinkValue? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, double?>? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.GenerateResponse? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.Logprob>? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.Logprob? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.GenerateStreamEvent? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ChatMessage? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ChatMessageRole? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.ToolCall>? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ToolCall? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ToolCallFunction? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ToolDefinition? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ToolDefinitionType? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ToolDefinitionFunction? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIGenerationOptions? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIGenerationOptionsStreamOptions? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatCompletionRequest? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatCompletionRequestVariant2? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIChatCompletionRequestVariant2Message>? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatCompletionRequestVariant2Message? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.OpenAIChatContentPart>>? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIChatContentPart>? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatContentPart? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIChatToolCall>? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatToolCall? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormat? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatType? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatCompletionRequestVariant2ResponseFormatJsonSchema? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIChatCompletionRequestVariant2Tool>? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatCompletionRequestVariant2Tool? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIGenerationFunction? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatCompletionRequestVariant2Reasoning? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, global::Ollama.OpenAIChatContentPartImageUrl>? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatContentPartImageUrl? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatContentPartInputAudio? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatToolCallFunction? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAITextCompletionRequest? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAITextCompletionRequestVariant2? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIGenerationUsage? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIGenerationUsagePromptTokensDetails? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatCompletionResponse? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIChatCompletionResponseChoice>? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatCompletionResponseChoice? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIChatCompletionResponseChoiceMessage? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAITextCompletionResponse? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAITextCompletionResponseChoice>? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAITextCompletionResponseChoice? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesInputMessage? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, global::System.Collections.Generic.IList<object>>? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesFunctionCall? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesFunctionCallOutput? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item>>? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item>? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesRequest? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesRequestInputVariant2Item? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesRequestTool>? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesRequestTool? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesRequestTruncation? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesRequestReasoning? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesRequestText? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesRequestTextFormat? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesResponse? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesResponseOutputItem>? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesResponseOutputItem? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesResponseOutputItemContentItem>? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesResponseOutputItemContentItem? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIResponsesResponseOutputItemSummaryItem>? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesResponseOutputItemSummaryItem? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesResponseError? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesResponseIncompleteDetails? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesResponseUsage? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesResponseUsageInputTokensDetails? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIResponsesResponseUsageOutputTokensDetails? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIGenerationHTTPError? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIGenerationError? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ErrorResponse? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIGenerationErrorError? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ChatRequest? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.ChatMessage>? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.ToolDefinition>? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<global::Ollama.ChatRequestFormatEnum?, object>? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ChatRequestFormatEnum? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ChatResponse? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ChatResponseMessage? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ChatResponseMessageRole? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ChatStreamEvent? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ChatStreamEventMessage? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.Thinking? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OneOf<bool?, string>>? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<bool?, string>? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.StatusEvent? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.StatusResponse? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.EmbedRequest? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.EmbedResponse? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIModel? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIModelList? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIModel>? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIEmbeddingRequest? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIEmbeddingRequestEncodingFormat? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIEmbeddingList? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.OpenAIEmbeddingListDataItem>? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIEmbeddingListDataItem? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<global::System.Collections.Generic.IList<float>, string>? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<float>? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIEmbeddingListUsage? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIModelEndpointError? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OpenAIModelEndpointErrorError? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.CreateRequest? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.CopyRequest? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.DeleteRequest? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.PullRequest? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.PushRequest? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ShowRequest? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ShowResponse? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ModelSummary? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ModelSummaryDetails? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.ListResponse? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.ModelSummary>? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.Ps? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.PsResponse? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.Ps>? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.WebSearchRequest? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.WebSearchResult? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.WebSearchResponse? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.WebSearchResult>? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.WebFetchRequest? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.WebFetchResponse? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.VersionResponse? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.TokenLogprob? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<long>? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.TokenLogprob>? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneContent? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneChoiceQuestion? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneChoiceQuestionType? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneNoulQuestion? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneNoulQuestionType? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneNoulQuestionCriteria? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneScoreQuestion? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneScoreQuestionType? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneRequest? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<byte[]>? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<global::Ollama.SystemOneChoiceQuestion, global::Ollama.SystemOneNoulQuestion, global::Ollama.SystemOneScoreQuestion>? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneChoiceAnswer? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneChoiceAnswerType? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneNoulAnswer? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneNoulAnswerType? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneScoreAnswer? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneScoreAnswerType? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneResponse? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<global::Ollama.SystemOneChoiceAnswer, global::Ollama.SystemOneNoulAnswer, global::Ollama.SystemOneScoreAnswer>? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.SystemOneResponseUsage? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageMetrics? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageGroup? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageGroupVariant2? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageSummary? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageSummaryVariant2? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.UsageGroup>? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageBucket? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageBucketVariant2? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageResponse? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageResponseRange? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageResponseScope? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageResponseGranularity? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageResponseGroupBy? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.UsageBucket>? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.IncludedBalance? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.IncludedBalancePeriod? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.LegacyBalanceLimit? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.LegacyIncludedBalance? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.BalanceResponse? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<global::Ollama.IncludedBalance, global::Ollama.LegacyIncludedBalance>? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.BalanceResponsePurchased? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessagesRequest? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestMessage>? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessagesRequestMessage? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessagesRequestMessageRole? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.AnthropicMessageInputBlock>>? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.AnthropicMessageInputBlock>? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessageInputBlock? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestSystemVariant2Item>>? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestSystemVariant2Item>? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessagesRequestSystemVariant2Item? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesRequestTool>? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessagesRequestTool? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessagesRequestThinking? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessagesRequestThinkingType? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessagesRequestOutputConfig? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessageInputBlockSource? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessagesResponse? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Ollama.AnthropicMessagesResponseContentItem>? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessagesResponseContentItem? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessagesResponseUsage? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessagesError? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnthropicMessagesErrorError? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageRange? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageScope? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.UsageGroupBy? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.AnyOf<global::Ollama.OpenAIAudioTextResponse, global::Ollama.OpenAIAudioVerboseTextResponse>? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<global::Ollama.OpenAIModelEndpointError, global::Ollama.ErrorResponse>? Type230 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAIAudioVerboseTextResponseSegment>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, global::System.Collections.Generic.List<string>>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.Logprob>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.ToolCall>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAIChatCompletionRequestVariant2Message>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, global::System.Collections.Generic.List<global::Ollama.OpenAIChatContentPart>>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAIChatContentPart>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAIChatToolCall>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAIChatCompletionRequestVariant2Tool>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAIChatCompletionResponseChoice>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAITextCompletionResponseChoice>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, global::System.Collections.Generic.List<object>>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, global::System.Collections.Generic.List<global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item>>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAIResponsesFunctionCallOutputOutputVariant2Item>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAIResponsesRequestTool>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAIResponsesResponseOutputItem>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAIResponsesResponseOutputItemContentItem>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAIResponsesResponseOutputItemSummaryItem>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.ChatMessage>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.ToolDefinition>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OneOf<bool?, string>>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<double>>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAIModel>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.OpenAIEmbeddingListDataItem>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<global::System.Collections.Generic.List<float>, string>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<float>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.ModelSummary>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.Ps>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.WebSearchResult>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<long>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.TokenLogprob>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<byte[]>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.UsageGroup>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.UsageBucket>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.AnthropicMessagesRequestMessage>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, global::System.Collections.Generic.List<global::Ollama.AnthropicMessageInputBlock>>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.AnthropicMessageInputBlock>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Ollama.OneOf<string, global::System.Collections.Generic.List<global::Ollama.AnthropicMessagesRequestSystemVariant2Item>>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.AnthropicMessagesRequestSystemVariant2Item>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.AnthropicMessagesRequestTool>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Ollama.AnthropicMessagesResponseContentItem>? ListType43 { get; set; }
    }
}