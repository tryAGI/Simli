
#nullable enable

namespace Simli
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RetrieveAssetsResponse
    {
        /// <summary>
        /// Requested face IDs mapped to their signed package URLs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("faces")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Simli.SignedFaceAssets> Faces { get; set; }

        /// <summary>
        /// Requested background UUIDs mapped to their signed URLs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bgs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Simli.SignedImageAsset> Bgs { get; set; }

        /// <summary>
        /// Requested foreground UUIDs mapped to their signed URLs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fgs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Simli.SignedImageAsset> Fgs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("renderer")]
        public global::Simli.RendererAsset? Renderer { get; set; }

        /// <summary>
        /// UNIX timestamp (seconds) when the signed URLs in this response expire (null if only renderer was requested).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public int? ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RetrieveAssetsResponse" /> class.
        /// </summary>
        /// <param name="faces">
        /// Requested face IDs mapped to their signed package URLs.
        /// </param>
        /// <param name="bgs">
        /// Requested background UUIDs mapped to their signed URLs.
        /// </param>
        /// <param name="fgs">
        /// Requested foreground UUIDs mapped to their signed URLs.
        /// </param>
        /// <param name="renderer"></param>
        /// <param name="expiresAt">
        /// UNIX timestamp (seconds) when the signed URLs in this response expire (null if only renderer was requested).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RetrieveAssetsResponse(
            global::System.Collections.Generic.Dictionary<string, global::Simli.SignedFaceAssets> faces,
            global::System.Collections.Generic.Dictionary<string, global::Simli.SignedImageAsset> bgs,
            global::System.Collections.Generic.Dictionary<string, global::Simli.SignedImageAsset> fgs,
            global::Simli.RendererAsset? renderer,
            int? expiresAt)
        {
            this.Faces = faces ?? throw new global::System.ArgumentNullException(nameof(faces));
            this.Bgs = bgs ?? throw new global::System.ArgumentNullException(nameof(bgs));
            this.Fgs = fgs ?? throw new global::System.ArgumentNullException(nameof(fgs));
            this.Renderer = renderer;
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RetrieveAssetsResponse" /> class.
        /// </summary>
        public RetrieveAssetsResponse()
        {
        }

    }
}