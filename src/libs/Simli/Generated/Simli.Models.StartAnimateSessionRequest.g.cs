
#nullable enable

namespace Simli
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class StartAnimateSessionRequest
    {
        /// <summary>
        /// Trinity-2 avatar face ID (optionally `&lt;faceId&gt;/&lt;styleId&gt;`). The Animate server conditions frame data on this avatar's identity and calibrated corrections.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("faceId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FaceId { get; set; }

        /// <summary>
        /// Optional speaking style name or UUID. Defaults to the `&lt;styleId&gt;` suffix in `faceId` if given, otherwise the default Trinity-2 style.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("styleId")]
        public string? StyleId { get; set; }

        /// <summary>
        /// Input stream format (`PCM16LE` is served on the WebSocket; `Text` is accepted at mint time only).<br/>
        /// Default Value: PCM16LE
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inputMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Simli.JsonConverters.StartAnimateSessionRequestInputModeJsonConverter))]
        public global::Simli.StartAnimateSessionRequestInputMode? InputMode { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voiceId")]
        public string? VoiceId { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts_api_key")]
        public string? TtsApiKey { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sessionAggregator")]
        public string? SessionAggregator { get; set; }

        /// <summary>
        /// Maximum session duration in seconds.<br/>
        /// Default Value: 3600
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxSessionLength")]
        public int? MaxSessionLength { get; set; }

        /// <summary>
        /// Maximum idle time without audio in seconds before closing.<br/>
        /// Default Value: 300
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxIdleTime")]
        public int? MaxIdleTime { get; set; }

        /// <summary>
        /// When true, emits idle motion rows and silence when no audio is sent.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("handleSilence")]
        public bool? HandleSilence { get; set; }

        /// <summary>
        /// Include presigned `assets.simli.ai/avatar` package URLs (and `background_url`) in the token response for client-side rendering.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("includePackageUrls")]
        public bool? IncludePackageUrls { get; set; }

        /// <summary>
        /// Optional pinned immutable WebGPU renderer WASM release version. Omit to receive the current default OTA release.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wasmVersion")]
        public string? WasmVersion { get; set; }

        /// <summary>
        /// Optional Trinity-2 animation model checkpoint ("default", "latest", or a date in YYYY-MM-DD, YYYYMMDD, YYYY-MM-DD.N, or ISO-8601 format). Omit, pass null, "", or "default" to use the avatar's creation-date default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("animation_model_checkpoint")]
        public string? AnimationModelCheckpoint { get; set; }

        /// <summary>
        /// How long the minted session_token stays valid to start a session, in seconds (60 to 86400; default 300).<br/>
        /// Default Value: 300
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_expiry_seconds")]
        public int? TokenExpirySeconds { get; set; }

        /// <summary>
        /// Minimum lifetime in seconds for signed avatar package_urls and background_url returned with the token (60 to 86400; default 300).<br/>
        /// Default Value: 300
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("asset_expiry_seconds")]
        public int? AssetExpirySeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StartAnimateSessionRequest" /> class.
        /// </summary>
        /// <param name="faceId">
        /// Trinity-2 avatar face ID (optionally `&lt;faceId&gt;/&lt;styleId&gt;`). The Animate server conditions frame data on this avatar's identity and calibrated corrections.
        /// </param>
        /// <param name="styleId">
        /// Optional speaking style name or UUID. Defaults to the `&lt;styleId&gt;` suffix in `faceId` if given, otherwise the default Trinity-2 style.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="inputMode">
        /// Input stream format (`PCM16LE` is served on the WebSocket; `Text` is accepted at mint time only).<br/>
        /// Default Value: PCM16LE
        /// </param>
        /// <param name="voiceId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="ttsApiKey">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sessionAggregator">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="maxSessionLength">
        /// Maximum session duration in seconds.<br/>
        /// Default Value: 3600
        /// </param>
        /// <param name="maxIdleTime">
        /// Maximum idle time without audio in seconds before closing.<br/>
        /// Default Value: 300
        /// </param>
        /// <param name="handleSilence">
        /// When true, emits idle motion rows and silence when no audio is sent.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="includePackageUrls">
        /// Include presigned `assets.simli.ai/avatar` package URLs (and `background_url`) in the token response for client-side rendering.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="wasmVersion">
        /// Optional pinned immutable WebGPU renderer WASM release version. Omit to receive the current default OTA release.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="animationModelCheckpoint">
        /// Optional Trinity-2 animation model checkpoint ("default", "latest", or a date in YYYY-MM-DD, YYYYMMDD, YYYY-MM-DD.N, or ISO-8601 format). Omit, pass null, "", or "default" to use the avatar's creation-date default.
        /// </param>
        /// <param name="tokenExpirySeconds">
        /// How long the minted session_token stays valid to start a session, in seconds (60 to 86400; default 300).<br/>
        /// Default Value: 300
        /// </param>
        /// <param name="assetExpirySeconds">
        /// Minimum lifetime in seconds for signed avatar package_urls and background_url returned with the token (60 to 86400; default 300).<br/>
        /// Default Value: 300
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StartAnimateSessionRequest(
            string faceId,
            string? styleId,
            global::Simli.StartAnimateSessionRequestInputMode? inputMode,
            string? voiceId,
            string? ttsApiKey,
            string? sessionAggregator,
            int? maxSessionLength,
            int? maxIdleTime,
            bool? handleSilence,
            bool? includePackageUrls,
            string? wasmVersion,
            string? animationModelCheckpoint,
            int? tokenExpirySeconds,
            int? assetExpirySeconds)
        {
            this.FaceId = faceId ?? throw new global::System.ArgumentNullException(nameof(faceId));
            this.StyleId = styleId;
            this.InputMode = inputMode;
            this.VoiceId = voiceId;
            this.TtsApiKey = ttsApiKey;
            this.SessionAggregator = sessionAggregator;
            this.MaxSessionLength = maxSessionLength;
            this.MaxIdleTime = maxIdleTime;
            this.HandleSilence = handleSilence;
            this.IncludePackageUrls = includePackageUrls;
            this.WasmVersion = wasmVersion;
            this.AnimationModelCheckpoint = animationModelCheckpoint;
            this.TokenExpirySeconds = tokenExpirySeconds;
            this.AssetExpirySeconds = assetExpirySeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StartAnimateSessionRequest" /> class.
        /// </summary>
        public StartAnimateSessionRequest()
        {
        }

    }
}