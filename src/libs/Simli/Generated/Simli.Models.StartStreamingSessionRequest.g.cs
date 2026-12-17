
#nullable enable

namespace Simli
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class StartStreamingSessionRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("faceId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FaceId { get; set; }

        /// <summary>
        /// Default Value: v2
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("apiVersion")]
        public string? ApiVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sessionAggregator")]
        public string? SessionAggregator { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("handleSilence")]
        public bool? HandleSilence { get; set; }

        /// <summary>
        /// Default Value: 3600
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxSessionLength")]
        public int? MaxSessionLength { get; set; }

        /// <summary>
        /// Default Value: 300
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxIdleTime")]
        public int? MaxIdleTime { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("startFrame")]
        public int? StartFrame { get; set; }

        /// <summary>
        /// Default Value: pcm16
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audioInputFormat")]
        public string? AudioInputFormat { get; set; }

        /// <summary>
        /// Width of the streamed video in pixels, Trinity-2 faces only (the others keep their own frame size). At least 512, and with streaming_height one of 1:1, 16:9 or 9:16, otherwise a 422. A canvas larger than the avatar's frame is padded with its background; a smaller one crops a window out of it.<br/>
        /// Default Value: 768
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("streaming_width")]
        public int? StreamingWidth { get; set; }

        /// <summary>
        /// Height of the streamed video in pixels. See streaming_width.<br/>
        /// Default Value: 768
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("streaming_height")]
        public int? StreamingHeight { get; set; }

        /// <summary>
        /// Where the avatar sits across the canvas, from 0 (left) to 1 (right). Trinity-2 only.<br/>
        /// Default Value: 0.5
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatar_position_x")]
        public double? AvatarPositionX { get; set; }

        /// <summary>
        /// Where the avatar sits down the canvas, from 0 (top) to 1 (bottom). Trinity-2 only.<br/>
        /// Default Value: 1.0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatar_position_y")]
        public double? AvatarPositionY { get; set; }

        /// <summary>
        /// The camera the session starts with, on top of the avatar's own framing. Trinity-2 only. Leave it out to keep the avatar's framing. A streaming session can move it afterwards with CAM_ messages.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("camera")]
        public global::Simli.CameraSetting? Camera { get; set; }

        /// <summary>
        /// One of your uploaded backgrounds, by the id POST /assets/backgrounds returned, to show behind the avatar, cropped to fill the canvas. Trinity-2 only. Leave it out for the avatar's own. An id that is not one of your account's is dropped with a warning, and the session uses the avatar's own. An image is not accepted: upload it first. A streaming session can change it afterwards with BG_ messages.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("background_id")]
        public global::System.Guid? BackgroundId { get; set; }

        /// <summary>
        /// One of your uploaded foregrounds, by the id POST /assets/foregrounds returned, laid over the avatar through its transparency and cropped to fill the canvas. Trinity-2 only; otherwise as background_id. A streaming session can change it afterwards with FG_ messages.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("foreground_id")]
        public global::System.Guid? ForegroundId { get; set; }

        /// <summary>
        /// Optional Trinity-2 animation model checkpoint ("default", "latest", or a date in YYYY-MM-DD, YYYYMMDD, YYYY-MM-DD.N, or ISO-8601 format). Omit, pass null, "", or "default" to use the avatar's creation-date default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("animation_model_checkpoint")]
        public string? AnimationModelCheckpoint { get; set; }

        /// <summary>
        /// How long the minted session_token stays valid to start a session, in seconds (60 to 86400; default 300).<br/>
        /// Default Value: 300
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_expiry_seconds")]
        public int? TokenExpirySeconds { get; set; }

        /// <summary>
        /// Minimum lifetime in seconds for signed avatar package_urls and background_url returned with the token (60 to 86400; default 300).<br/>
        /// Default Value: 300
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("asset_expiry_seconds")]
        public int? AssetExpirySeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StartStreamingSessionRequest" /> class.
        /// </summary>
        /// <param name="faceId"></param>
        /// <param name="apiVersion">
        /// Default Value: v2
        /// </param>
        /// <param name="sessionAggregator"></param>
        /// <param name="handleSilence">
        /// Default Value: true
        /// </param>
        /// <param name="maxSessionLength">
        /// Default Value: 3600
        /// </param>
        /// <param name="maxIdleTime">
        /// Default Value: 300
        /// </param>
        /// <param name="startFrame">
        /// Default Value: 0
        /// </param>
        /// <param name="audioInputFormat">
        /// Default Value: pcm16
        /// </param>
        /// <param name="streamingWidth">
        /// Width of the streamed video in pixels, Trinity-2 faces only (the others keep their own frame size). At least 512, and with streaming_height one of 1:1, 16:9 or 9:16, otherwise a 422. A canvas larger than the avatar's frame is padded with its background; a smaller one crops a window out of it.<br/>
        /// Default Value: 768
        /// </param>
        /// <param name="streamingHeight">
        /// Height of the streamed video in pixels. See streaming_width.<br/>
        /// Default Value: 768
        /// </param>
        /// <param name="avatarPositionX">
        /// Where the avatar sits across the canvas, from 0 (left) to 1 (right). Trinity-2 only.<br/>
        /// Default Value: 0.5
        /// </param>
        /// <param name="avatarPositionY">
        /// Where the avatar sits down the canvas, from 0 (top) to 1 (bottom). Trinity-2 only.<br/>
        /// Default Value: 1.0
        /// </param>
        /// <param name="camera">
        /// The camera the session starts with, on top of the avatar's own framing. Trinity-2 only. Leave it out to keep the avatar's framing. A streaming session can move it afterwards with CAM_ messages.
        /// </param>
        /// <param name="backgroundId">
        /// One of your uploaded backgrounds, by the id POST /assets/backgrounds returned, to show behind the avatar, cropped to fill the canvas. Trinity-2 only. Leave it out for the avatar's own. An id that is not one of your account's is dropped with a warning, and the session uses the avatar's own. An image is not accepted: upload it first. A streaming session can change it afterwards with BG_ messages.
        /// </param>
        /// <param name="foregroundId">
        /// One of your uploaded foregrounds, by the id POST /assets/foregrounds returned, laid over the avatar through its transparency and cropped to fill the canvas. Trinity-2 only; otherwise as background_id. A streaming session can change it afterwards with FG_ messages.
        /// </param>
        /// <param name="animationModelCheckpoint">
        /// Optional Trinity-2 animation model checkpoint ("default", "latest", or a date in YYYY-MM-DD, YYYYMMDD, YYYY-MM-DD.N, or ISO-8601 format). Omit, pass null, "", or "default" to use the avatar's creation-date default.
        /// </param>
        /// <param name="tokenExpirySeconds">
        /// How long the minted session_token stays valid to start a session, in seconds (60 to 86400; default 300).<br/>
        /// Default Value: 300
        /// </param>
        /// <param name="assetExpirySeconds">
        /// Minimum lifetime in seconds for signed avatar package_urls and background_url returned with the token (60 to 86400; default 300).<br/>
        /// Default Value: 300
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StartStreamingSessionRequest(
            string faceId,
            string? apiVersion,
            string? sessionAggregator,
            bool? handleSilence,
            int? maxSessionLength,
            int? maxIdleTime,
            int? startFrame,
            string? audioInputFormat,
            int? streamingWidth,
            int? streamingHeight,
            double? avatarPositionX,
            double? avatarPositionY,
            global::Simli.CameraSetting? camera,
            global::System.Guid? backgroundId,
            global::System.Guid? foregroundId,
            string? animationModelCheckpoint,
            int? tokenExpirySeconds,
            int? assetExpirySeconds)
        {
            this.FaceId = faceId ?? throw new global::System.ArgumentNullException(nameof(faceId));
            this.ApiVersion = apiVersion;
            this.SessionAggregator = sessionAggregator;
            this.HandleSilence = handleSilence;
            this.MaxSessionLength = maxSessionLength;
            this.MaxIdleTime = maxIdleTime;
            this.StartFrame = startFrame;
            this.AudioInputFormat = audioInputFormat;
            this.StreamingWidth = streamingWidth;
            this.StreamingHeight = streamingHeight;
            this.AvatarPositionX = avatarPositionX;
            this.AvatarPositionY = avatarPositionY;
            this.Camera = camera;
            this.BackgroundId = backgroundId;
            this.ForegroundId = foregroundId;
            this.AnimationModelCheckpoint = animationModelCheckpoint;
            this.TokenExpirySeconds = tokenExpirySeconds;
            this.AssetExpirySeconds = assetExpirySeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StartStreamingSessionRequest" /> class.
        /// </summary>
        public StartStreamingSessionRequest()
        {
        }

    }
}