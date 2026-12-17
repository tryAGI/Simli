
#nullable enable

namespace Simli
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SignedImageAsset
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Simli.JsonConverters.SignedImageAssetKindJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Simli.SignedImageAssetKind Kind { get; set; }

        /// <summary>
        /// Signed assets.simli.ai/backgrounds or /foregrounds URL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// UNIX timestamp (seconds) when the signed URL expires.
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
        /// Initializes a new instance of the <see cref="SignedImageAsset" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="kind"></param>
        /// <param name="url">
        /// Signed assets.simli.ai/backgrounds or /foregrounds URL.
        /// </param>
        /// <param name="expiresAt">
        /// UNIX timestamp (seconds) when the signed URL expires.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignedImageAsset(
            global::System.Guid id,
            global::Simli.SignedImageAssetKind kind,
            string url,
            global::System.DateTimeOffset expiresAt)
        {
            this.Id = id;
            this.Kind = kind;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignedImageAsset" /> class.
        /// </summary>
        public SignedImageAsset()
        {
        }

    }
}