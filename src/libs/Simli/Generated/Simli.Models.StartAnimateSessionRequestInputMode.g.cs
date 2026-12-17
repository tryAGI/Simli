
#nullable enable

namespace Simli
{
    /// <summary>
    /// Input stream format (`PCM16LE` is served on the WebSocket; `Text` is accepted at mint time only).<br/>
    /// Default Value: PCM16LE
    /// </summary>
    public enum StartAnimateSessionRequestInputMode
    {
        /// <summary>
        ///
        /// </summary>
        Pcm16le,
        /// <summary>
        ///
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class StartAnimateSessionRequestInputModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this StartAnimateSessionRequestInputMode value)
        {
            return value switch
            {
                StartAnimateSessionRequestInputMode.Pcm16le => "PCM16LE",
                StartAnimateSessionRequestInputMode.Text => "Text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static StartAnimateSessionRequestInputMode? ToEnum(string value)
        {
            return value switch
            {
                "PCM16LE" => StartAnimateSessionRequestInputMode.Pcm16le,
                "Text" => StartAnimateSessionRequestInputMode.Text,
                _ => null,
            };
        }
    }
}