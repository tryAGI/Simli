
#nullable enable

namespace Simli
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class StartAnimateSessionComposeAnimateTokenPostResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        public string? Detail { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Error sentinel token (when present)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_token")]
        public string? SessionToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StartAnimateSessionComposeAnimateTokenPostResponse" /> class.
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="reason"></param>
        /// <param name="sessionToken">
        /// Error sentinel token (when present)
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StartAnimateSessionComposeAnimateTokenPostResponse(
            string? detail,
            string? reason,
            string? sessionToken)
        {
            this.Detail = detail;
            this.Reason = reason;
            this.SessionToken = sessionToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StartAnimateSessionComposeAnimateTokenPostResponse" /> class.
        /// </summary>
        public StartAnimateSessionComposeAnimateTokenPostResponse()
        {
        }

    }
}