
#nullable enable

namespace Zoo
{
    /// <summary>
    /// The IGES file format. &lt;https://en.wikipedia.org/wiki/IGES&gt;
    /// </summary>
    public enum FileExportFormatVariant4
    {
        /// <summary>
        ///
        /// </summary>
        Iges,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FileExportFormatVariant4Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FileExportFormatVariant4 value)
        {
            return value switch
            {
                FileExportFormatVariant4.Iges => "iges",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FileExportFormatVariant4? ToEnum(string value)
        {
            return value switch
            {
                "iges" => FileExportFormatVariant4.Iges,
                _ => null,
            };
        }
    }
}