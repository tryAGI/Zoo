
#nullable enable

namespace Zoo
{
    /// <summary>
    /// The STL file format. &lt;https://en.wikipedia.org/wiki/STL_(file_format)&gt;
    /// </summary>
    public enum FileExportFormatVariant8
    {
        /// <summary>
        ///
        /// </summary>
        Stl,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FileExportFormatVariant8Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FileExportFormatVariant8 value)
        {
            return value switch
            {
                FileExportFormatVariant8.Stl => "stl",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FileExportFormatVariant8? ToEnum(string value)
        {
            return value switch
            {
                "stl" => FileExportFormatVariant8.Stl,
                _ => null,
            };
        }
    }
}