
#nullable enable

namespace Zoo
{
    /// <summary>
    /// Generate a mesh for visualization.
    /// </summary>
    public enum TessellationModeVariant1
    {
        /// <summary>
        ///
        /// </summary>
        Visual,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TessellationModeVariant1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TessellationModeVariant1 value)
        {
            return value switch
            {
                TessellationModeVariant1.Visual => "visual",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TessellationModeVariant1? ToEnum(string value)
        {
            return value switch
            {
                "visual" => TessellationModeVariant1.Visual,
                _ => null,
            };
        }
    }
}