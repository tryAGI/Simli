
#nullable enable

namespace Simli
{
    /// <summary>
    /// Retrieve signed URLs for any combination of assets in a single call. At least one of faces, bgs, fgs, or renderer must be provided.
    /// </summary>
    public sealed partial class RetrieveAssetsRequest
    {
        /// <summary>
        /// Trinity-2 face IDs to retrieve signed package URLs for.<br/>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("faces")]
        public global::System.Collections.Generic.IList<string>? Faces { get; set; }

        /// <summary>
        /// Uploaded background asset UUIDs owned by the account.<br/>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bgs")]
        public global::System.Collections.Generic.IList<global::System.Guid>? Bgs { get; set; }

        /// <summary>
        /// Uploaded foreground asset UUIDs owned by the account.<br/>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fgs")]
        public global::System.Collections.Generic.IList<global::System.Guid>? Fgs { get; set; }

        /// <summary>
        /// Optional WebGPU renderer WASM version ("latest", "default", or a pinned version such as "2026-12-16").<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("renderer")]
        public string? Renderer { get; set; }

        /// <summary>
        /// Minimum signed URL lifetime in seconds (60 to 86400; default 300).<br/>
        /// Default Value: 300
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiry_seconds")]
        public int? ExpirySeconds { get; set; }

        /// <summary>
        /// Target canvas width used to pick each face's background_url variant (default 768). At least 512, and with streaming_height one of 1:1, 16:9 or 9:16, at most 1920x1080, 1080x1920 or 1080x1080.<br/>
        /// Default Value: 768
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("streaming_width")]
        public int? StreamingWidth { get; set; }

        /// <summary>
        /// Target canvas height used to pick each face's background_url variant. See streaming_width.<br/>
        /// Default Value: 768
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("streaming_height")]
        public int? StreamingHeight { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RetrieveAssetsRequest" /> class.
        /// </summary>
        /// <param name="faces">
        /// Trinity-2 face IDs to retrieve signed package URLs for.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="bgs">
        /// Uploaded background asset UUIDs owned by the account.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="fgs">
        /// Uploaded foreground asset UUIDs owned by the account.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="renderer">
        /// Optional WebGPU renderer WASM version ("latest", "default", or a pinned version such as "2026-12-16").<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="expirySeconds">
        /// Minimum signed URL lifetime in seconds (60 to 86400; default 300).<br/>
        /// Default Value: 300
        /// </param>
        /// <param name="streamingWidth">
        /// Target canvas width used to pick each face's background_url variant (default 768). At least 512, and with streaming_height one of 1:1, 16:9 or 9:16, at most 1920x1080, 1080x1920 or 1080x1080.<br/>
        /// Default Value: 768
        /// </param>
        /// <param name="streamingHeight">
        /// Target canvas height used to pick each face's background_url variant. See streaming_width.<br/>
        /// Default Value: 768
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RetrieveAssetsRequest(
            global::System.Collections.Generic.IList<string>? faces,
            global::System.Collections.Generic.IList<global::System.Guid>? bgs,
            global::System.Collections.Generic.IList<global::System.Guid>? fgs,
            string? renderer,
            int? expirySeconds,
            int? streamingWidth,
            int? streamingHeight)
        {
            this.Faces = faces;
            this.Bgs = bgs;
            this.Fgs = fgs;
            this.Renderer = renderer;
            this.ExpirySeconds = expirySeconds;
            this.StreamingWidth = streamingWidth;
            this.StreamingHeight = streamingHeight;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RetrieveAssetsRequest" /> class.
        /// </summary>
        public RetrieveAssetsRequest()
        {
        }

    }
}