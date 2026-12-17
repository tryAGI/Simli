#nullable enable

namespace Simli
{
    public partial interface ISimliClient
    {
        /// <summary>
        /// Create Animate Session Token<br/>
        /// Mints a session token for the Simli Animate WebSocket (`wss://api.simli.ai/compose/animate`), which streams synchronized 16 kHz PCM audio and 25 fps Trinity-2 face motion parameter rows for client-side rendering. The minted token is unified and also works on `/compose/webrtc/p2p` and `/compose/webrtc/livekit`. Trinity-2 faces only.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.AnimateTokenResponse> StartAnimateSessionComposeAnimateTokenPostAsync(

            global::Simli.StartAnimateSessionRequest request,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Animate Session Token<br/>
        /// Mints a session token for the Simli Animate WebSocket (`wss://api.simli.ai/compose/animate`), which streams synchronized 16 kHz PCM audio and 25 fps Trinity-2 face motion parameter rows for client-side rendering. The minted token is unified and also works on `/compose/webrtc/p2p` and `/compose/webrtc/livekit`. Trinity-2 faces only.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.AutoSDKHttpResponse<global::Simli.AnimateTokenResponse>> StartAnimateSessionComposeAnimateTokenPostAsResponseAsync(

            global::Simli.StartAnimateSessionRequest request,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Animate Session Token<br/>
        /// Mints a session token for the Simli Animate WebSocket (`wss://api.simli.ai/compose/animate`), which streams synchronized 16 kHz PCM audio and 25 fps Trinity-2 face motion parameter rows for client-side rendering. The minted token is unified and also works on `/compose/webrtc/p2p` and `/compose/webrtc/livekit`. Trinity-2 faces only.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.AnimateTokenResponse> StartAnimateSessionComposeAnimateTokenPostAsync(
            string faceId,
            string? styleId = default,
            global::Simli.StartAnimateSessionRequestInputMode? inputMode = default,
            string? voiceId = default,
            string? ttsApiKey = default,
            string? sessionAggregator = default,
            int? maxSessionLength = default,
            int? maxIdleTime = default,
            bool? handleSilence = default,
            bool? includePackageUrls = default,
            string? wasmVersion = default,
            string? animationModelCheckpoint = default,
            int? tokenExpirySeconds = default,
            int? assetExpirySeconds = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}