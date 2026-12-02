
#nullable enable

namespace Zoo
{
    /// <summary>
    /// Generate a mesh with the accurate tessellation settings.
    /// </summary>
    public enum TessellationModeVariant2
    {
        /// <summary>
        ///
        /// </summary>
        Accurate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TessellationModeVariant2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TessellationModeVariant2 value)
        {
            return value switch
            {
                TessellationModeVariant2.Accurate => "accurate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TessellationModeVariant2? ToEnum(string value)
        {
            return value switch
            {
                "accurate" => TessellationModeVariant2.Accurate,
                _ => null,
            };
        }
    }
}