#nullable enable

namespace Simli
{
    public partial interface ISimliClient
    {
        /// <summary>
        /// Retrieve Renderer WASM Asset<br/>
        /// Retrieves the immutable assets.simli.ai/sdk URL and SRI integrity hash for a published WebGPU renderer WASM release. Pass a pinned version (e.g. "2026-12-16"), "latest", or "default". Validates API key without checking billing.
        /// </summary>
        /// <param name="version"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.RendererAsset> GetRendererAssetAssetsRendererVersionGetAsync(
            string version,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve Renderer WASM Asset<br/>
        /// Retrieves the immutable assets.simli.ai/sdk URL and SRI integrity hash for a published WebGPU renderer WASM release. Pass a pinned version (e.g. "2026-12-16"), "latest", or "default". Validates API key without checking billing.
        /// </summary>
        /// <param name="version"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.AutoSDKHttpResponse<global::Simli.RendererAsset>> GetRendererAssetAssetsRendererVersionGetAsResponseAsync(
            string version,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}