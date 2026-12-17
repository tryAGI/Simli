
#nullable enable

namespace Simli
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SignedFaceAssets
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("face_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FaceId { get; set; }

        /// <summary>
        /// Map of package-relative path to signed assets.simli.ai/avatar URL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("package_urls")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> PackageUrls { get; set; }

        /// <summary>
        /// Signed URL of the avatar's own background matching streaming_width x streaming_height.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("background_url")]
        public string? BackgroundUrl { get; set; }

        /// <summary>
        /// UNIX timestamp (seconds) when the signed URLs expire.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Simli.JsonConverters.UnixTimestampJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTimeOffset ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignedFaceAssets" /> class.
        /// </summary>
        /// <param name="faceId"></param>
        /// <param name="packageUrls">
        /// Map of package-relative path to signed assets.simli.ai/avatar URL.
        /// </param>
        /// <param name="expiresAt">
        /// UNIX timestamp (seconds) when the signed URLs expire.
        /// </param>
        /// <param name="backgroundUrl">
        /// Signed URL of the avatar's own background matching streaming_width x streaming_height.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignedFaceAssets(
            string faceId,
            global::System.Collections.Generic.Dictionary<string, string> packageUrls,
            global::System.DateTimeOffset expiresAt,
            string? backgroundUrl)
        {
            this.FaceId = faceId ?? throw new global::System.ArgumentNullException(nameof(faceId));
            this.PackageUrls = packageUrls ?? throw new global::System.ArgumentNullException(nameof(packageUrls));
            this.BackgroundUrl = backgroundUrl;
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignedFaceAssets" /> class.
        /// </summary>
        public SignedFaceAssets()
        {
        }

    }
}