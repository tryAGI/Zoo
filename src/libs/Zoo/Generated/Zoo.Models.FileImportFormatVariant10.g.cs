
#nullable enable

namespace Zoo
{
    /// <summary>
    /// Parasolid part format.
    /// </summary>
    public enum FileImportFormatVariant10
    {
        /// <summary>
        ///
        /// </summary>
        Parasolid,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FileImportFormatVariant10Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FileImportFormatVariant10 value)
        {
            return value switch
            {
                FileImportFormatVariant10.Parasolid => "parasolid",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FileImportFormatVariant10? ToEnum(string value)
        {
            return value switch
            {
                "parasolid" => FileImportFormatVariant10.Parasolid,
                _ => null,
            };
        }
    }
}