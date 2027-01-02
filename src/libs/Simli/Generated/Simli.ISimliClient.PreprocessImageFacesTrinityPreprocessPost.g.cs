#nullable enable

namespace Simli
{
    public partial interface ISimliClient
    {
        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> PreprocessImageFacesTrinityPreprocessPostAsync(

            global::Simli.BodyPreprocessImageFacesTrinityPreprocessPost request,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> PreprocessImageFacesTrinityPreprocessPostAsStreamAsync(

            global::Simli.BodyPreprocessImageFacesTrinityPreprocessPost request,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.AutoSDKHttpResponse<global::System.IO.Stream>> PreprocessImageFacesTrinityPreprocessPostAsStreamAsResponseAsync(

            global::Simli.BodyPreprocessImageFacesTrinityPreprocessPost request,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> PreprocessImageFacesTrinityPreprocessPostWriteToAsync(

            global::Simli.BodyPreprocessImageFacesTrinityPreprocessPost request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.AutoSDKHttpResponse<byte[]>> PreprocessImageFacesTrinityPreprocessPostAsResponseAsync(

            global::Simli.BodyPreprocessImageFacesTrinityPreprocessPost request,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <param name="imagename">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> PreprocessImageFacesTrinityPreprocessPostAsync(
            byte[] image,
            string imagename,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <param name="imagename">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> PreprocessImageFacesTrinityPreprocessPostAsync(
            global::System.IO.Stream image,
            string imagename,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <param name="imagename">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> PreprocessImageFacesTrinityPreprocessPostAsStreamAsync(
            global::System.IO.Stream image,
            string imagename,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <param name="imagename">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.AutoSDKHttpResponse<global::System.IO.Stream>> PreprocessImageFacesTrinityPreprocessPostAsStreamAsResponseAsync(
            global::System.IO.Stream image,
            string imagename,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <param name="imagename">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Simli.AutoSDKHttpResponse<byte[]>> PreprocessImageFacesTrinityPreprocessPostAsResponseAsync(
            global::System.IO.Stream image,
            string imagename,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// The memory to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> PreprocessImageFacesTrinityPreprocessPostAsync(
            global::System.ReadOnlyMemory<byte> image,
            string imagename,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// The memory to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> PreprocessImageFacesTrinityPreprocessPostWriteToAsync(
            global::System.ReadOnlyMemory<byte> image,
            string imagename,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// The sequence to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> PreprocessImageFacesTrinityPreprocessPostAsync(
            global::System.Buffers.ReadOnlySequence<byte> image,
            string imagename,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preprocess Trinity Face Image<br/>
        /// Reframes a portrait to the framing its generation expects, and returns the reframed PNG. GSA_1.0: the head centred with equal padding above and below, squared to the camera, on a simplified version of the image's own background. GSA_2.0: the person waist-up, with the torso and both hands, on the image's own background. Either way, the image needs someone facing the camera.
        /// </summary>
        /// <param name="gsVersion">
        /// Default Value: GSA_2.0
        /// </param>
        /// <param name="retry">
        /// Default Value: false
        /// </param>
        /// <param name="image">
        /// The sequence to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// JPEG, PNG or WEBP, under 5MB, at least 512x512. It must contain a person facing the camera whose head is at least 15% of the image height - a head smaller than that carries too few pixels to keep the likeness, and is rejected. Where several people are present, the largest camera-facing head is treated as the subject.
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Simli.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> PreprocessImageFacesTrinityPreprocessPostWriteToAsync(
            global::System.Buffers.ReadOnlySequence<byte> image,
            string imagename,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Simli.TrinityVersion? gsVersion = default,
            bool? retry = default,
            global::Simli.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}