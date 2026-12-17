#nullable enable

namespace Simli
{
    public partial interface ISimliClient
    {
        /// <summary>
        /// Retrieve Face Assets<br/>
        /// Retrieves signed assets.simli.ai/avatar URLs for a Trinity-2 avatar's package files (including all aspect-ratio background variants) and an aspect-matched background_url. Validates API key and face ownership without checking billing.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="expirySeconds">
        /// Default Value: 300
        /// </param>
        /// <param name="streamingWidth">
        /// Default Value: 768
        /// </param>
        /// <param name="streamingHeight">
        /// Default Value: 768
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.SignedFaceAssets> GetFaceAssetsAssetsFaceIdGetAsync(
            string id,
            int? expirySeconds = default,
            int? streamingWidth = default,
            int? streamingHeight = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve Face Assets<br/>
        /// Retrieves signed assets.simli.ai/avatar URLs for a Trinity-2 avatar's package files (including all aspect-ratio background variants) and an aspect-matched background_url. Validates API key and face ownership without checking billing.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="expirySeconds">
        /// Default Value: 300
        /// </param>
        /// <param name="streamingWidth">
        /// Default Value: 768
        /// </param>
        /// <param name="streamingHeight">
        /// Default Value: 768
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.AutoSDKHttpResponse<global::Simli.SignedFaceAssets>> GetFaceAssetsAssetsFaceIdGetAsResponseAsync(
            string id,
            int? expirySeconds = default,
            int? streamingWidth = default,
            int? streamingHeight = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}