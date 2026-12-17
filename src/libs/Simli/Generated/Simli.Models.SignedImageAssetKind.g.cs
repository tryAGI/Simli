
#nullable enable

namespace Simli
{
    /// <summary>
    ///
    /// </summary>
    public enum SignedImageAssetKind
    {
        /// <summary>
        ///
        /// </summary>
        Bg,
        /// <summary>
        ///
        /// </summary>
        Fg,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SignedImageAssetKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SignedImageAssetKind value)
        {
            return value switch
            {
                SignedImageAssetKind.Bg => "bg",
                SignedImageAssetKind.Fg => "fg",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SignedImageAssetKind? ToEnum(string value)
        {
            return value switch
            {
                "bg" => SignedImageAssetKind.Bg,
                "fg" => SignedImageAssetKind.Fg,
                _ => null,
            };
        }
    }
}