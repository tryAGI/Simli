
#nullable enable

namespace Simli
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnimateTokenResponse
    {
        /// <summary>
        /// Single-use encrypted session token to pass as `?session_token=` on `wss://api.simli.ai/compose/animate` (also valid on WebRTC routes).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_token")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SessionToken { get; set; }

        /// <summary>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warnings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Warnings { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("training_allowed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool TrainingAllowed { get; set; }

        /// <summary>
        /// Highest Animate WebSocket wire protocol version supported (1).<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("protocol_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ProtocolVersion { get; set; }

        /// <summary>
        /// Presigned `assets.simli.ai/avatar` URLs keyed by package-relative path (included when `includePackageUrls` is true).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("package_urls")]
        public global::System.Collections.Generic.Dictionary<string, string>? PackageUrls { get; set; }

        /// <summary>
        /// UNIX timestamp (seconds) when `package_urls` and `background_url` expire.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("package_urls_expires_at")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Simli.JsonConverters.UnixTimestampJsonConverter))]
        public global::System.DateTimeOffset? PackageUrlsExpiresAt { get; set; }

        /// <summary>
        /// Presigned `assets.simli.ai/avatar` URL for the avatar's 1x1 background.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("background_url")]
        public string? BackgroundUrl { get; set; }

        /// <summary>
        /// Immutable `assets.simli.ai/sdk/&lt;sha256&gt;` WebGPU renderer WASM URL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wasm_url")]
        public string? WasmUrl { get; set; }

        /// <summary>
        /// Subresource Integrity (SRI) `sha384-...` hash for `wasm_url`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wasm_integrity")]
        public string? WasmIntegrity { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnimateTokenResponse" /> class.
        /// </summary>
        /// <param name="sessionToken">
        /// Single-use encrypted session token to pass as `?session_token=` on `wss://api.simli.ai/compose/animate` (also valid on WebRTC routes).
        /// </param>
        /// <param name="warnings">
        /// Default Value: []
        /// </param>
        /// <param name="trainingAllowed"></param>
        /// <param name="protocolVersion">
        /// Highest Animate WebSocket wire protocol version supported (1).<br/>
        /// Example: 1
        /// </param>
        /// <param name="packageUrls">
        /// Presigned `assets.simli.ai/avatar` URLs keyed by package-relative path (included when `includePackageUrls` is true).
        /// </param>
        /// <param name="packageUrlsExpiresAt">
        /// UNIX timestamp (seconds) when `package_urls` and `background_url` expire.
        /// </param>
        /// <param name="backgroundUrl">
        /// Presigned `assets.simli.ai/avatar` URL for the avatar's 1x1 background.
        /// </param>
        /// <param name="wasmUrl">
        /// Immutable `assets.simli.ai/sdk/&lt;sha256&gt;` WebGPU renderer WASM URL.
        /// </param>
        /// <param name="wasmIntegrity">
        /// Subresource Integrity (SRI) `sha384-...` hash for `wasm_url`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnimateTokenResponse(
            string sessionToken,
            global::System.Collections.Generic.IList<string> warnings,
            bool trainingAllowed,
            int protocolVersion,
            global::System.Collections.Generic.Dictionary<string, string>? packageUrls,
            global::System.DateTimeOffset? packageUrlsExpiresAt,
            string? backgroundUrl,
            string? wasmUrl,
            string? wasmIntegrity)
        {
            this.SessionToken = sessionToken ?? throw new global::System.ArgumentNullException(nameof(sessionToken));
            this.Warnings = warnings ?? throw new global::System.ArgumentNullException(nameof(warnings));
            this.TrainingAllowed = trainingAllowed;
            this.ProtocolVersion = protocolVersion;
            this.PackageUrls = packageUrls;
            this.PackageUrlsExpiresAt = packageUrlsExpiresAt;
            this.BackgroundUrl = backgroundUrl;
            this.WasmUrl = wasmUrl;
            this.WasmIntegrity = wasmIntegrity;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnimateTokenResponse" /> class.
        /// </summary>
        public AnimateTokenResponse()
        {
        }

    }
}