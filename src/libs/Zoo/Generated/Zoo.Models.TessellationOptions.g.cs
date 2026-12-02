
#nullable enable

namespace Zoo
{
    /// <summary>
    /// Controls mesh generation for mesh exports.
    /// </summary>
    public sealed partial class TessellationOptions
    {
        /// <summary>
        /// Tessellation mode. Defaults to accurate.<br/>
        /// Default Value: accurate
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Zoo.JsonConverters.TessellationModeJsonConverter))]
        public global::Zoo.TessellationMode? Mode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TessellationOptions" /> class.
        /// </summary>
        /// <param name="mode">
        /// Tessellation mode. Defaults to accurate.<br/>
        /// Default Value: accurate
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TessellationOptions(
            global::Zoo.TessellationMode? mode)
        {
            this.Mode = mode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TessellationOptions" /> class.
        /// </summary>
        public TessellationOptions()
        {
        }

    }
}