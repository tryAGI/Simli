#nullable enable

namespace Simli
{
    public partial interface ISimliClient
    {
        /// <summary>
        /// Retrieve Background Asset<br/>
        /// Retrieves a signed assets.simli.ai/backgrounds URL for one of your account's uploaded backgrounds. Validates API key and account ownership without checking billing.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="expirySeconds">
        /// Default Value: 300
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.SignedImageAsset> GetBackgroundAssetAssetsBgIdGetAsync(
            global::System.Guid id,
            int? expirySeconds = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve Background Asset<br/>
        /// Retrieves a signed assets.simli.ai/backgrounds URL for one of your account's uploaded backgrounds. Validates API key and account ownership without checking billing.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="expirySeconds">
        /// Default Value: 300
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.AutoSDKHttpResponse<global::Simli.SignedImageAsset>> GetBackgroundAssetAssetsBgIdGetAsResponseAsync(
            global::System.Guid id,
            int? expirySeconds = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}