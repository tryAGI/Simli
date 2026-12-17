
#nullable enable

namespace Simli
{
    /// <summary>
    ///
    /// </summary>
    #pragma warning disable CS3016 // Converter type array in this attribute is not CLS-compliant.
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
            typeof(global::Simli.JsonConverters.AgentResponseVoiceProviderJsonConverter),

            typeof(global::Simli.JsonConverters.AgentResponseVoiceProviderNullableJsonConverter),

            typeof(global::Simli.JsonConverters.AgentResponseLlmProviderJsonConverter),

            typeof(global::Simli.JsonConverters.AgentResponseLlmProviderNullableJsonConverter),

            typeof(global::Simli.JsonConverters.AgentRequestVoiceProviderJsonConverter),

            typeof(global::Simli.JsonConverters.AgentRequestVoiceProviderNullableJsonConverter),

            typeof(global::Simli.JsonConverters.AgentRequestLlmProviderJsonConverter),

            typeof(global::Simli.JsonConverters.AgentRequestLlmProviderNullableJsonConverter),

            typeof(global::Simli.JsonConverters.AgentUpdateVoiceProviderJsonConverter),

            typeof(global::Simli.JsonConverters.AgentUpdateVoiceProviderNullableJsonConverter),

            typeof(global::Simli.JsonConverters.AgentUpdateLlmProviderJsonConverter),

            typeof(global::Simli.JsonConverters.AgentUpdateLlmProviderNullableJsonConverter),

            typeof(global::Simli.JsonConverters.AudioToVideoRequestAudioFormatJsonConverter),

            typeof(global::Simli.JsonConverters.AudioToVideoRequestAudioFormatNullableJsonConverter),

            typeof(global::Simli.JsonConverters.GoogleModelsJsonConverter),

            typeof(global::Simli.JsonConverters.GoogleModelsNullableJsonConverter),

            typeof(global::Simli.JsonConverters.LlmProviderJsonConverter),

            typeof(global::Simli.JsonConverters.LlmProviderNullableJsonConverter),

            typeof(global::Simli.JsonConverters.AnimationIdJsonConverter),

            typeof(global::Simli.JsonConverters.AnimationIdNullableJsonConverter),

            typeof(global::Simli.JsonConverters.OpenAIModelsJsonConverter),

            typeof(global::Simli.JsonConverters.OpenAIModelsNullableJsonConverter),

            typeof(global::Simli.JsonConverters.SimliModelsJsonConverter),

            typeof(global::Simli.JsonConverters.SimliModelsNullableJsonConverter),

            typeof(global::Simli.JsonConverters.StartAnimateSessionRequestInputModeJsonConverter),

            typeof(global::Simli.JsonConverters.StartAnimateSessionRequestInputModeNullableJsonConverter),

            typeof(global::Simli.JsonConverters.TtsProviderJsonConverter),

            typeof(global::Simli.JsonConverters.TtsProviderNullableJsonConverter),

            typeof(global::Simli.JsonConverters.HistoryRecordSimliModelJsonConverter),

            typeof(global::Simli.JsonConverters.HistoryRecordSimliModelNullableJsonConverter),

            typeof(global::Simli.JsonConverters.ModelUseRoleJsonConverter),

            typeof(global::Simli.JsonConverters.ModelUseRoleNullableJsonConverter),

            typeof(global::Simli.JsonConverters.AssetErrorKindJsonConverter),

            typeof(global::Simli.JsonConverters.AssetErrorKindNullableJsonConverter),

            typeof(global::Simli.JsonConverters.SignedImageAssetKindJsonConverter),

            typeof(global::Simli.JsonConverters.SignedImageAssetKindNullableJsonConverter),

            typeof(global::Simli.JsonConverters.AssetKindJsonConverter),

            typeof(global::Simli.JsonConverters.AssetKindNullableJsonConverter),

            typeof(global::Simli.JsonConverters.TrinityGenerationStateJsonConverter),

            typeof(global::Simli.JsonConverters.TrinityGenerationStateNullableJsonConverter),

            typeof(global::Simli.JsonConverters.TrinityVersionJsonConverter),

            typeof(global::Simli.JsonConverters.TrinityVersionNullableJsonConverter),

            typeof(global::Simli.JsonConverters.CreatePipecatSessionTokenAutoTokenPostResponseModelJsonConverter),

            typeof(global::Simli.JsonConverters.CreatePipecatSessionTokenAutoTokenPostResponseModelNullableJsonConverter),

            typeof(global::Simli.JsonConverters.ListedAssetJsonConverter),

            typeof(global::Simli.JsonConverters.AnyOfJsonConverter<global::Simli.OpenAIModels?, global::Simli.GoogleModels?, string>),

            typeof(global::Simli.JsonConverters.AnyOfJsonConverter<string, int?>),

            typeof(global::Simli.JsonConverters.UnixTimestampJsonConverter),
        })]
    #pragma warning restore CS3016
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.JsonSerializerContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.FaceAccess))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.FacePatchRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.FacesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AgentResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AgentResponseVoiceProvider), TypeInfoPropertyName = "AgentResponseVoiceProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AgentResponseLlmProvider), TypeInfoPropertyName = "AgentResponseLlmProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AgentRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AgentRequestVoiceProvider), TypeInfoPropertyName = "AgentRequestVoiceProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AgentRequestLlmProvider), TypeInfoPropertyName = "AgentRequestLlmProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AgentUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AgentUpdateVoiceProvider), TypeInfoPropertyName = "AgentUpdateVoiceProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AgentUpdateLlmProvider), TypeInfoPropertyName = "AgentUpdateLlmProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AudioToVideoRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AudioToVideoRequestAudioFormat), TypeInfoPropertyName = "AudioToVideoRequestAudioFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.CameraSetting))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.ConfigurableSessionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.TtsProvider), TypeInfoPropertyName = "TtsProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AnimationId), TypeInfoPropertyName = "AnimationId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.CustomLLMConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.LLMConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SimliModels), TypeInfoPropertyName = "SimliModels2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.GoogleModels), TypeInfoPropertyName = "GoogleModels2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.HTTPValidationError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Simli.ValidationError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.ValidationError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AnyOf<global::Simli.OpenAIModels?, global::Simli.GoogleModels?, string>), TypeInfoPropertyName = "AnyOfOpenAIModelsGoogleModelsString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.OpenAIModels), TypeInfoPropertyName = "OpenAIModels2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.LlmProvider), TypeInfoPropertyName = "LlmProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.LiveKitInitializationRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SessionDetails))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.StartStreamingSessionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.StartAnimateSessionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.StartAnimateSessionRequestInputMode), TypeInfoPropertyName = "StartAnimateSessionRequestInputMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AnimateTokenResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTimeOffset))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.TokenRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Simli.AnyOf<string, int?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AnyOf<string, int?>), TypeInfoPropertyName = "AnyOfStringInt322")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.HistoryRecord))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.HistoryRecordSimliModel), TypeInfoPropertyName = "HistoryRecordSimliModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Simli.ModelUse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.ModelUse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SessionMetrics))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.HistoryRecordMeteredUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.MeterUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.EstimatedCost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.ModelUseRole), TypeInfoPropertyName = "ModelUseRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.EstimatedCostByServiceUSD))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.MeterUsageListPricesPerMillion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SessionMetricsStartup))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SessionMetricsSpeech))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SessionMetricsTurns))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SessionMetricsReplies))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, long>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SessionMetricsUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SessionMetricsUsageLlm))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SessionMetricsUsageTts))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SessionMetricsUsageStt))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.Error))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.BodyEnqueueGSAGenerationFacesGsCreatePost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.BodyPreprocessImageFacesTrinityPreprocessPost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AssetError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AssetErrorKind), TypeInfoPropertyName = "AssetErrorKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AssetErrorResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Simli.AssetError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.RetrieveAssetsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Guid>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SignedFaceAssets))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SignedImageAsset))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SignedImageAssetKind), TypeInfoPropertyName = "SignedImageAssetKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.RendererAsset))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.RetrieveAssetsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::Simli.SignedFaceAssets>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::Simli.SignedImageAsset>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AssetKind), TypeInfoPropertyName = "AssetKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.Asset))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.ListedAsset), TypeInfoPropertyName = "ListedAsset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.ListedAssetVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.BodyUploadAssetAssetsKindPost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.TrinityGenerationState), TypeInfoPropertyName = "TrinityGenerationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.TrinityGeneration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.TrinityGenerationStatus))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Simli.TrinityGeneration>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.TrinityVersion), TypeInfoPropertyName = "TrinityVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SignStaticUrlStaticAudioSignPostRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(float))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Simli.GetIceServersComposeIceGetResponseItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.GetIceServersComposeIceGetResponseItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.StartAudioToVideoSessionComposeTokenPostResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.StartAudioToVideoSessionComposeTokenPostResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.StartAudioToVideoSessionComposeTokenPostResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.StartAnimateSessionComposeAnimateTokenPostResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.StartAnimateSessionComposeAnimateTokenPostResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.StartAnimateSessionComposeAnimateTokenPostResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.SignStaticUrlStaticAudioSignPostResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.AudioToVideoInterfaceStaticAudioPostResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.EnqueueGSAGenerationFacesGsCreatePostResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Simli.FacesResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Simli.ListedAsset>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.InitIntegrationsLivekitAgentsPostResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.GetHistorySessionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Simli.HistoryRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.GetRatelimiterSessionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Simli.AgentResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.CreatePipecatSessionTokenAutoTokenPostResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.CreatePipecatSessionTokenAutoTokenPostResponseModel), TypeInfoPropertyName = "CreatePipecatSessionTokenAutoTokenPostResponseModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Simli.CreatePipecatSessionTokenAutoTokenPostResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Simli.ValidationError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Simli.AnyOf<string, int?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Simli.ModelUse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Simli.AssetError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Guid>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Simli.TrinityGeneration>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Simli.GetIceServersComposeIceGetResponseItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Simli.FacesResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Simli.ListedAsset>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Simli.HistoryRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Simli.AgentResponse>))]
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}