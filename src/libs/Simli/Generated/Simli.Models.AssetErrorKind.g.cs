
#nullable enable

namespace Simli
{
    /// <summary>
    ///
    /// </summary>
    public enum AssetErrorKind
    {
        /// <summary>
        ///
        /// </summary>
        Bg,
        /// <summary>
        ///
        /// </summary>
        Face,
        /// <summary>
        ///
        /// </summary>
        Fg,
        /// <summary>
        ///
        /// </summary>
        Renderer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AssetErrorKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AssetErrorKind value)
        {
            return value switch
            {
                AssetErrorKind.Bg => "bg",
                AssetErrorKind.Face => "face",
                AssetErrorKind.Fg => "fg",
                AssetErrorKind.Renderer => "renderer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AssetErrorKind? ToEnum(string value)
        {
            return value switch
            {
                "bg" => AssetErrorKind.Bg,
                "face" => AssetErrorKind.Face,
                "fg" => AssetErrorKind.Fg,
                "renderer" => AssetErrorKind.Renderer,
                _ => null,
            };
        }
    }
}