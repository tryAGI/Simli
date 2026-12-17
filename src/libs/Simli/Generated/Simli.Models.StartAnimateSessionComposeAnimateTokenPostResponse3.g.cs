
#nullable enable

namespace Simli
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class StartAnimateSessionComposeAnimateTokenPostResponse3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        public string? Detail { get; set; }

        /// <summary>
        /// Example: LEGACY_FACE_RETIRED
        /// </summary>
        /// <example>LEGACY_FACE_RETIRED</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public string? Error { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_token")]
        public string? SessionToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StartAnimateSessionComposeAnimateTokenPostResponse3" /> class.
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="error">
        /// Example: LEGACY_FACE_RETIRED
        /// </param>
        /// <param name="sessionToken"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StartAnimateSessionComposeAnimateTokenPostResponse3(
            string? detail,
            string? error,
            string? sessionToken)
        {
            this.Detail = detail;
            this.Error = error;
            this.SessionToken = sessionToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StartAnimateSessionComposeAnimateTokenPostResponse3" /> class.
        /// </summary>
        public StartAnimateSessionComposeAnimateTokenPostResponse3()
        {
        }

    }
}