
#nullable enable

namespace Zoo
{
    /// <summary>
    /// The STL file format. &lt;https://en.wikipedia.org/wiki/STL_(file_format)&gt;
    /// </summary>
    public enum FileImportFormatVariant14
    {
        /// <summary>
        ///
        /// </summary>
        Stl,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FileImportFormatVariant14Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FileImportFormatVariant14 value)
        {
            return value switch
            {
                FileImportFormatVariant14.Stl => "stl",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FileImportFormatVariant14? ToEnum(string value)
        {
            return value switch
            {
                "stl" => FileImportFormatVariant14.Stl,
                _ => null,
            };
        }
    }
}