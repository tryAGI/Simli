#nullable enable

namespace Simli
{
    public partial interface ISimliClient
    {
        /// <summary>
        /// Retrieve Latest Renderer WASM Asset<br/>
        /// Retrieves the immutable assets.simli.ai/sdk URL and SRI integrity hash for the latest published WebGPU renderer WASM release. Validates API key without checking billing.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.RendererAsset> GetLatestRendererAssetAssetsRendererGetAsync(
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve Latest Renderer WASM Asset<br/>
        /// Retrieves the immutable assets.simli.ai/sdk URL and SRI integrity hash for the latest published WebGPU renderer WASM release. Validates API key without checking billing.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.AutoSDKHttpResponse<global::Simli.RendererAsset>> GetLatestRendererAssetAssetsRendererGetAsResponseAsync(
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}