
#nullable enable

namespace Zoo
{
    /// <summary>
    /// Siemens NX part format.
    /// </summary>
    public enum FileImportFormatVariant8
    {
        /// <summary>
        ///
        /// </summary>
        Nx,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FileImportFormatVariant8Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FileImportFormatVariant8 value)
        {
            return value switch
            {
                FileImportFormatVariant8.Nx => "nx",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FileImportFormatVariant8? ToEnum(string value)
        {
            return value switch
            {
                "nx" => FileImportFormatVariant8.Nx,
                _ => null,
            };
        }
    }
}