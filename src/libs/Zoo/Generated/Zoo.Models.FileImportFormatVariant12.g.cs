
#nullable enable

namespace Zoo
{
    /// <summary>
    /// SolidWorks part (SLDPRT) format.
    /// </summary>
    public enum FileImportFormatVariant12
    {
        /// <summary>
        ///
        /// </summary>
        Sldprt,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FileImportFormatVariant12Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FileImportFormatVariant12 value)
        {
            return value switch
            {
                FileImportFormatVariant12.Sldprt => "sldprt",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FileImportFormatVariant12? ToEnum(string value)
        {
            return value switch
            {
                "sldprt" => FileImportFormatVariant12.Sldprt,
                _ => null,
            };
        }
    }
}