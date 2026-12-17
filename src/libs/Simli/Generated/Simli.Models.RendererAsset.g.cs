
#nullable enable

namespace Simli
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RendererAsset
    {
        /// <summary>
        /// Resolved immutable renderer release version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Version { get; set; }

        /// <summary>
        /// Immutable assets.simli.ai/sdk/&lt;sha256&gt; URL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wasm_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WasmUrl { get; set; }

        /// <summary>
        /// Subresource Integrity (SRI) sha384 hash.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wasm_integrity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WasmIntegrity { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RendererAsset" /> class.
        /// </summary>
        /// <param name="version">
        /// Resolved immutable renderer release version.
        /// </param>
        /// <param name="wasmUrl">
        /// Immutable assets.simli.ai/sdk/&lt;sha256&gt; URL.
        /// </param>
        /// <param name="wasmIntegrity">
        /// Subresource Integrity (SRI) sha384 hash.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RendererAsset(
            string version,
            string wasmUrl,
            string wasmIntegrity)
        {
            this.Version = version ?? throw new global::System.ArgumentNullException(nameof(version));
            this.WasmUrl = wasmUrl ?? throw new global::System.ArgumentNullException(nameof(wasmUrl));
            this.WasmIntegrity = wasmIntegrity ?? throw new global::System.ArgumentNullException(nameof(wasmIntegrity));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RendererAsset" /> class.
        /// </summary>
        public RendererAsset()
        {
        }

    }
}