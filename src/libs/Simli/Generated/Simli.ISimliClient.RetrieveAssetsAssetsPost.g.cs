#nullable enable

namespace Simli
{
    public partial interface ISimliClient
    {
        /// <summary>
        /// Retrieve a Combination of Assets<br/>
        /// Retrieves signed URLs for any combination of Trinity-2 faces, uploaded backgrounds, uploaded foregrounds, and WebGPU renderer WASM releases in one request. Validates API key and ownership of each requested asset without checking account billing or minting a session token. Fails strictly with all stacked errors if any requested asset fails validation.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.RetrieveAssetsResponse> RetrieveAssetsAssetsPostAsync(

            global::Simli.RetrieveAssetsRequest request,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve a Combination of Assets<br/>
        /// Retrieves signed URLs for any combination of Trinity-2 faces, uploaded backgrounds, uploaded foregrounds, and WebGPU renderer WASM releases in one request. Validates API key and ownership of each requested asset without checking account billing or minting a session token. Fails strictly with all stacked errors if any requested asset fails validation.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.AutoSDKHttpResponse<global::Simli.RetrieveAssetsResponse>> RetrieveAssetsAssetsPostAsResponseAsync(

            global::Simli.RetrieveAssetsRequest request,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve a Combination of Assets<br/>
        /// Retrieves signed URLs for any combination of Trinity-2 faces, uploaded backgrounds, uploaded foregrounds, and WebGPU renderer WASM releases in one request. Validates API key and ownership of each requested asset without checking account billing or minting a session token. Fails strictly with all stacked errors if any requested asset fails validation.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.RetrieveAssetsResponse> RetrieveAssetsAssetsPostAsync(
            global::System.Collections.Generic.IList<string>? faces = default,
            global::System.Collections.Generic.IList<global::System.Guid>? bgs = default,
            global::System.Collections.Generic.IList<global::System.Guid>? fgs = default,
            string? renderer = default,
            int? expirySeconds = default,
            int? streamingWidth = default,
            int? streamingHeight = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}