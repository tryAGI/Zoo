
#nullable enable

namespace Zoo
{
    /// <summary>
    ///
    /// </summary>
    public enum OutputFormat3dVariant8Type
    {
        /// <summary>
        ///
        /// </summary>
        Rhino,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OutputFormat3dVariant8TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OutputFormat3dVariant8Type value)
        {
            return value switch
            {
                OutputFormat3dVariant8Type.Rhino => "rhino",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OutputFormat3dVariant8Type? ToEnum(string value)
        {
            return value switch
            {
                "rhino" => OutputFormat3dVariant8Type.Rhino,
                _ => null,
            };
        }
    }
}