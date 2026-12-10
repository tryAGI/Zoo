#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Zoo
{
    /// <summary>
    /// The valid types of output file formats.
    /// </summary>
    public readonly partial struct FileExportFormat : global::System.IEquatable<FileExportFormat>
    {
        /// <summary>
        /// Autodesk Filmbox (FBX) format. &lt;https://en.wikipedia.org/wiki/FBX&gt;
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Zoo.FileExportFormatVariant1? FileExportFormatVariant1 { get; init; }
#else
        public global::Zoo.FileExportFormatVariant1? FileExportFormatVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileExportFormatVariant1))]
#endif
        public bool IsFileExportFormatVariant1 => FileExportFormatVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileExportFormatVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Zoo.FileExportFormatVariant1? value)
        {
            value = FileExportFormatVariant1;
            return IsFileExportFormatVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Zoo.FileExportFormatVariant1 PickFileExportFormatVariant1() => FileExportFormatVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileExportFormatVariant1' but the value was {ToString()}.");

        /// <summary>
        /// Binary glTF 2.0.<br/>
        /// This is a single binary with .glb extension.<br/>
        /// This is better if you want a compressed format as opposed to the human readable glTF that lacks compression.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Zoo.FileExportFormatVariant2? FileExportFormatVariant2 { get; init; }
#else
        public global::Zoo.FileExportFormatVariant2? FileExportFormatVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileExportFormatVariant2))]
#endif
        public bool IsFileExportFormatVariant2 => FileExportFormatVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileExportFormatVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Zoo.FileExportFormatVariant2? value)
        {
            value = FileExportFormatVariant2;
            return IsFileExportFormatVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Zoo.FileExportFormatVariant2 PickFileExportFormatVariant2() => FileExportFormatVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileExportFormatVariant2' but the value was {ToString()}.");

        /// <summary>
        /// glTF 2.0. Embedded glTF 2.0 (pretty printed).<br/>
        /// Single JSON file with .gltf extension binary data encoded as base64 data URIs.<br/>
        /// The JSON contents are pretty printed.<br/>
        /// It is human readable, single file, and you can view the diff easily in a git commit.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Zoo.FileExportFormatVariant3? FileExportFormatVariant3 { get; init; }
#else
        public global::Zoo.FileExportFormatVariant3? FileExportFormatVariant3 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileExportFormatVariant3))]
#endif
        public bool IsFileExportFormatVariant3 => FileExportFormatVariant3 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileExportFormatVariant3(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Zoo.FileExportFormatVariant3? value)
        {
            value = FileExportFormatVariant3;
            return IsFileExportFormatVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Zoo.FileExportFormatVariant3 PickFileExportFormatVariant3() => FileExportFormatVariant3 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileExportFormatVariant3' but the value was {ToString()}.");

        /// <summary>
        /// The IGES file format. &lt;https://en.wikipedia.org/wiki/IGES&gt;
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Zoo.FileExportFormatVariant4? FileExportFormatVariant4 { get; init; }
#else
        public global::Zoo.FileExportFormatVariant4? FileExportFormatVariant4 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileExportFormatVariant4))]
#endif
        public bool IsFileExportFormatVariant4 => FileExportFormatVariant4 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileExportFormatVariant4(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Zoo.FileExportFormatVariant4? value)
        {
            value = FileExportFormatVariant4;
            return IsFileExportFormatVariant4;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Zoo.FileExportFormatVariant4 PickFileExportFormatVariant4() => FileExportFormatVariant4 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileExportFormatVariant4' but the value was {ToString()}.");

        /// <summary>
        /// The OBJ file format. &lt;https://en.wikipedia.org/wiki/Wavefront_.obj_file&gt; It may or may not have an an attached material (mtl // mtllib) within the file, but we interact with it as if it does not.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Zoo.FileExportFormatVariant5? FileExportFormatVariant5 { get; init; }
#else
        public global::Zoo.FileExportFormatVariant5? FileExportFormatVariant5 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileExportFormatVariant5))]
#endif
        public bool IsFileExportFormatVariant5 => FileExportFormatVariant5 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileExportFormatVariant5(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Zoo.FileExportFormatVariant5? value)
        {
            value = FileExportFormatVariant5;
            return IsFileExportFormatVariant5;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Zoo.FileExportFormatVariant5 PickFileExportFormatVariant5() => FileExportFormatVariant5 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileExportFormatVariant5' but the value was {ToString()}.");

        /// <summary>
        /// The PLY file format. &lt;https://en.wikipedia.org/wiki/PLY_(file_format)&gt;
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Zoo.FileExportFormatVariant6? FileExportFormatVariant6 { get; init; }
#else
        public global::Zoo.FileExportFormatVariant6? FileExportFormatVariant6 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileExportFormatVariant6))]
#endif
        public bool IsFileExportFormatVariant6 => FileExportFormatVariant6 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileExportFormatVariant6(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Zoo.FileExportFormatVariant6? value)
        {
            value = FileExportFormatVariant6;
            return IsFileExportFormatVariant6;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Zoo.FileExportFormatVariant6 PickFileExportFormatVariant6() => FileExportFormatVariant6 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileExportFormatVariant6' but the value was {ToString()}.");

        /// <summary>
        /// The STEP file format. &lt;https://en.wikipedia.org/wiki/ISO_10303-21&gt;
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Zoo.FileExportFormatVariant7? FileExportFormatVariant7 { get; init; }
#else
        public global::Zoo.FileExportFormatVariant7? FileExportFormatVariant7 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileExportFormatVariant7))]
#endif
        public bool IsFileExportFormatVariant7 => FileExportFormatVariant7 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileExportFormatVariant7(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Zoo.FileExportFormatVariant7? value)
        {
            value = FileExportFormatVariant7;
            return IsFileExportFormatVariant7;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Zoo.FileExportFormatVariant7 PickFileExportFormatVariant7() => FileExportFormatVariant7 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileExportFormatVariant7' but the value was {ToString()}.");

        /// <summary>
        /// The STL file format. &lt;https://en.wikipedia.org/wiki/STL_(file_format)&gt;
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Zoo.FileExportFormatVariant8? FileExportFormatVariant8 { get; init; }
#else
        public global::Zoo.FileExportFormatVariant8? FileExportFormatVariant8 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileExportFormatVariant8))]
#endif
        public bool IsFileExportFormatVariant8 => FileExportFormatVariant8 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileExportFormatVariant8(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Zoo.FileExportFormatVariant8? value)
        {
            value = FileExportFormatVariant8;
            return IsFileExportFormatVariant8;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Zoo.FileExportFormatVariant8 PickFileExportFormatVariant8() => FileExportFormatVariant8 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileExportFormatVariant8' but the value was {ToString()}.");

        /// <summary>
        /// The 3DM file format. &lt;https://deepwiki.com/mcneel/rhino3dm/6.1-3dm-file-format&gt;
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Zoo.FileExportFormatVariant9? FileExportFormatVariant9 { get; init; }
#else
        public global::Zoo.FileExportFormatVariant9? FileExportFormatVariant9 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileExportFormatVariant9))]
#endif
        public bool IsFileExportFormatVariant9 => FileExportFormatVariant9 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileExportFormatVariant9(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Zoo.FileExportFormatVariant9? value)
        {
            value = FileExportFormatVariant9;
            return IsFileExportFormatVariant9;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Zoo.FileExportFormatVariant9 PickFileExportFormatVariant9() => FileExportFormatVariant9 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileExportFormatVariant9' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator FileExportFormat(global::Zoo.FileExportFormatVariant1 value) => new FileExportFormat((global::Zoo.FileExportFormatVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Zoo.FileExportFormatVariant1?(FileExportFormat @this) => @this.FileExportFormatVariant1;

        /// <summary>
        ///
        /// </summary>
        public FileExportFormat(global::Zoo.FileExportFormatVariant1? value)
        {
            FileExportFormatVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static FileExportFormat FromFileExportFormatVariant1(global::Zoo.FileExportFormatVariant1? value) => new FileExportFormat(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator FileExportFormat(global::Zoo.FileExportFormatVariant2 value) => new FileExportFormat((global::Zoo.FileExportFormatVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Zoo.FileExportFormatVariant2?(FileExportFormat @this) => @this.FileExportFormatVariant2;

        /// <summary>
        ///
        /// </summary>
        public FileExportFormat(global::Zoo.FileExportFormatVariant2? value)
        {
            FileExportFormatVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static FileExportFormat FromFileExportFormatVariant2(global::Zoo.FileExportFormatVariant2? value) => new FileExportFormat(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator FileExportFormat(global::Zoo.FileExportFormatVariant3 value) => new FileExportFormat((global::Zoo.FileExportFormatVariant3?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Zoo.FileExportFormatVariant3?(FileExportFormat @this) => @this.FileExportFormatVariant3;

        /// <summary>
        ///
        /// </summary>
        public FileExportFormat(global::Zoo.FileExportFormatVariant3? value)
        {
            FileExportFormatVariant3 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static FileExportFormat FromFileExportFormatVariant3(global::Zoo.FileExportFormatVariant3? value) => new FileExportFormat(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator FileExportFormat(global::Zoo.FileExportFormatVariant4 value) => new FileExportFormat((global::Zoo.FileExportFormatVariant4?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Zoo.FileExportFormatVariant4?(FileExportFormat @this) => @this.FileExportFormatVariant4;

        /// <summary>
        ///
        /// </summary>
        public FileExportFormat(global::Zoo.FileExportFormatVariant4? value)
        {
            FileExportFormatVariant4 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static FileExportFormat FromFileExportFormatVariant4(global::Zoo.FileExportFormatVariant4? value) => new FileExportFormat(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator FileExportFormat(global::Zoo.FileExportFormatVariant5 value) => new FileExportFormat((global::Zoo.FileExportFormatVariant5?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Zoo.FileExportFormatVariant5?(FileExportFormat @this) => @this.FileExportFormatVariant5;

        /// <summary>
        ///
        /// </summary>
        public FileExportFormat(global::Zoo.FileExportFormatVariant5? value)
        {
            FileExportFormatVariant5 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static FileExportFormat FromFileExportFormatVariant5(global::Zoo.FileExportFormatVariant5? value) => new FileExportFormat(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator FileExportFormat(global::Zoo.FileExportFormatVariant6 value) => new FileExportFormat((global::Zoo.FileExportFormatVariant6?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Zoo.FileExportFormatVariant6?(FileExportFormat @this) => @this.FileExportFormatVariant6;

        /// <summary>
        ///
        /// </summary>
        public FileExportFormat(global::Zoo.FileExportFormatVariant6? value)
        {
            FileExportFormatVariant6 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static FileExportFormat FromFileExportFormatVariant6(global::Zoo.FileExportFormatVariant6? value) => new FileExportFormat(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator FileExportFormat(global::Zoo.FileExportFormatVariant7 value) => new FileExportFormat((global::Zoo.FileExportFormatVariant7?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Zoo.FileExportFormatVariant7?(FileExportFormat @this) => @this.FileExportFormatVariant7;

        /// <summary>
        ///
        /// </summary>
        public FileExportFormat(global::Zoo.FileExportFormatVariant7? value)
        {
            FileExportFormatVariant7 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static FileExportFormat FromFileExportFormatVariant7(global::Zoo.FileExportFormatVariant7? value) => new FileExportFormat(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator FileExportFormat(global::Zoo.FileExportFormatVariant8 value) => new FileExportFormat((global::Zoo.FileExportFormatVariant8?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Zoo.FileExportFormatVariant8?(FileExportFormat @this) => @this.FileExportFormatVariant8;

        /// <summary>
        ///
        /// </summary>
        public FileExportFormat(global::Zoo.FileExportFormatVariant8? value)
        {
            FileExportFormatVariant8 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static FileExportFormat FromFileExportFormatVariant8(global::Zoo.FileExportFormatVariant8? value) => new FileExportFormat(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator FileExportFormat(global::Zoo.FileExportFormatVariant9 value) => new FileExportFormat((global::Zoo.FileExportFormatVariant9?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Zoo.FileExportFormatVariant9?(FileExportFormat @this) => @this.FileExportFormatVariant9;

        /// <summary>
        ///
        /// </summary>
        public FileExportFormat(global::Zoo.FileExportFormatVariant9? value)
        {
            FileExportFormatVariant9 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static FileExportFormat FromFileExportFormatVariant9(global::Zoo.FileExportFormatVariant9? value) => new FileExportFormat(value);

        /// <summary>
        ///
        /// </summary>
        public FileExportFormat(
            global::Zoo.FileExportFormatVariant1? fileExportFormatVariant1,
            global::Zoo.FileExportFormatVariant2? fileExportFormatVariant2,
            global::Zoo.FileExportFormatVariant3? fileExportFormatVariant3,
            global::Zoo.FileExportFormatVariant4? fileExportFormatVariant4,
            global::Zoo.FileExportFormatVariant5? fileExportFormatVariant5,
            global::Zoo.FileExportFormatVariant6? fileExportFormatVariant6,
            global::Zoo.FileExportFormatVariant7? fileExportFormatVariant7,
            global::Zoo.FileExportFormatVariant8? fileExportFormatVariant8,
            global::Zoo.FileExportFormatVariant9? fileExportFormatVariant9
            )
        {
            FileExportFormatVariant1 = fileExportFormatVariant1;
            FileExportFormatVariant2 = fileExportFormatVariant2;
            FileExportFormatVariant3 = fileExportFormatVariant3;
            FileExportFormatVariant4 = fileExportFormatVariant4;
            FileExportFormatVariant5 = fileExportFormatVariant5;
            FileExportFormatVariant6 = fileExportFormatVariant6;
            FileExportFormatVariant7 = fileExportFormatVariant7;
            FileExportFormatVariant8 = fileExportFormatVariant8;
            FileExportFormatVariant9 = fileExportFormatVariant9;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            FileExportFormatVariant9 as object ??
            FileExportFormatVariant8 as object ??
            FileExportFormatVariant7 as object ??
            FileExportFormatVariant6 as object ??
            FileExportFormatVariant5 as object ??
            FileExportFormatVariant4 as object ??
            FileExportFormatVariant3 as object ??
            FileExportFormatVariant2 as object ??
            FileExportFormatVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            FileExportFormatVariant1?.ToValueString() ??
            FileExportFormatVariant2?.ToValueString() ??
            FileExportFormatVariant3?.ToValueString() ??
            FileExportFormatVariant4?.ToValueString() ??
            FileExportFormatVariant5?.ToValueString() ??
            FileExportFormatVariant6?.ToValueString() ??
            FileExportFormatVariant7?.ToValueString() ??
            FileExportFormatVariant8?.ToValueString() ??
            FileExportFormatVariant9?.ToValueString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsFileExportFormatVariant1 && !IsFileExportFormatVariant2 && !IsFileExportFormatVariant3 && !IsFileExportFormatVariant4 && !IsFileExportFormatVariant5 && !IsFileExportFormatVariant6 && !IsFileExportFormatVariant7 && !IsFileExportFormatVariant8 && !IsFileExportFormatVariant9 || !IsFileExportFormatVariant1 && IsFileExportFormatVariant2 && !IsFileExportFormatVariant3 && !IsFileExportFormatVariant4 && !IsFileExportFormatVariant5 && !IsFileExportFormatVariant6 && !IsFileExportFormatVariant7 && !IsFileExportFormatVariant8 && !IsFileExportFormatVariant9 || !IsFileExportFormatVariant1 && !IsFileExportFormatVariant2 && IsFileExportFormatVariant3 && !IsFileExportFormatVariant4 && !IsFileExportFormatVariant5 && !IsFileExportFormatVariant6 && !IsFileExportFormatVariant7 && !IsFileExportFormatVariant8 && !IsFileExportFormatVariant9 || !IsFileExportFormatVariant1 && !IsFileExportFormatVariant2 && !IsFileExportFormatVariant3 && IsFileExportFormatVariant4 && !IsFileExportFormatVariant5 && !IsFileExportFormatVariant6 && !IsFileExportFormatVariant7 && !IsFileExportFormatVariant8 && !IsFileExportFormatVariant9 || !IsFileExportFormatVariant1 && !IsFileExportFormatVariant2 && !IsFileExportFormatVariant3 && !IsFileExportFormatVariant4 && IsFileExportFormatVariant5 && !IsFileExportFormatVariant6 && !IsFileExportFormatVariant7 && !IsFileExportFormatVariant8 && !IsFileExportFormatVariant9 || !IsFileExportFormatVariant1 && !IsFileExportFormatVariant2 && !IsFileExportFormatVariant3 && !IsFileExportFormatVariant4 && !IsFileExportFormatVariant5 && IsFileExportFormatVariant6 && !IsFileExportFormatVariant7 && !IsFileExportFormatVariant8 && !IsFileExportFormatVariant9 || !IsFileExportFormatVariant1 && !IsFileExportFormatVariant2 && !IsFileExportFormatVariant3 && !IsFileExportFormatVariant4 && !IsFileExportFormatVariant5 && !IsFileExportFormatVariant6 && IsFileExportFormatVariant7 && !IsFileExportFormatVariant8 && !IsFileExportFormatVariant9 || !IsFileExportFormatVariant1 && !IsFileExportFormatVariant2 && !IsFileExportFormatVariant3 && !IsFileExportFormatVariant4 && !IsFileExportFormatVariant5 && !IsFileExportFormatVariant6 && !IsFileExportFormatVariant7 && IsFileExportFormatVariant8 && !IsFileExportFormatVariant9 || !IsFileExportFormatVariant1 && !IsFileExportFormatVariant2 && !IsFileExportFormatVariant3 && !IsFileExportFormatVariant4 && !IsFileExportFormatVariant5 && !IsFileExportFormatVariant6 && !IsFileExportFormatVariant7 && !IsFileExportFormatVariant8 && IsFileExportFormatVariant9;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Zoo.FileExportFormatVariant1?, TResult>? fileExportFormatVariant1 = null,
            global::System.Func<global::Zoo.FileExportFormatVariant2?, TResult>? fileExportFormatVariant2 = null,
            global::System.Func<global::Zoo.FileExportFormatVariant3?, TResult>? fileExportFormatVariant3 = null,
            global::System.Func<global::Zoo.FileExportFormatVariant4?, TResult>? fileExportFormatVariant4 = null,
            global::System.Func<global::Zoo.FileExportFormatVariant5?, TResult>? fileExportFormatVariant5 = null,
            global::System.Func<global::Zoo.FileExportFormatVariant6?, TResult>? fileExportFormatVariant6 = null,
            global::System.Func<global::Zoo.FileExportFormatVariant7?, TResult>? fileExportFormatVariant7 = null,
            global::System.Func<global::Zoo.FileExportFormatVariant8?, TResult>? fileExportFormatVariant8 = null,
            global::System.Func<global::Zoo.FileExportFormatVariant9?, TResult>? fileExportFormatVariant9 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (FileExportFormatVariant1 is { } __value0 && fileExportFormatVariant1 != null)
            {
                return fileExportFormatVariant1(__value0);
            }
            else if (FileExportFormatVariant2 is { } __value1 && fileExportFormatVariant2 != null)
            {
                return fileExportFormatVariant2(__value1);
            }
            else if (FileExportFormatVariant3 is { } __value2 && fileExportFormatVariant3 != null)
            {
                return fileExportFormatVariant3(__value2);
            }
            else if (FileExportFormatVariant4 is { } __value3 && fileExportFormatVariant4 != null)
            {
                return fileExportFormatVariant4(__value3);
            }
            else if (FileExportFormatVariant5 is { } __value4 && fileExportFormatVariant5 != null)
            {
                return fileExportFormatVariant5(__value4);
            }
            else if (FileExportFormatVariant6 is { } __value5 && fileExportFormatVariant6 != null)
            {
                return fileExportFormatVariant6(__value5);
            }
            else if (FileExportFormatVariant7 is { } __value6 && fileExportFormatVariant7 != null)
            {
                return fileExportFormatVariant7(__value6);
            }
            else if (FileExportFormatVariant8 is { } __value7 && fileExportFormatVariant8 != null)
            {
                return fileExportFormatVariant8(__value7);
            }
            else if (FileExportFormatVariant9 is { } __value8 && fileExportFormatVariant9 != null)
            {
                return fileExportFormatVariant9(__value8);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Zoo.FileExportFormatVariant1?>? fileExportFormatVariant1 = null,

            global::System.Action<global::Zoo.FileExportFormatVariant2?>? fileExportFormatVariant2 = null,

            global::System.Action<global::Zoo.FileExportFormatVariant3?>? fileExportFormatVariant3 = null,

            global::System.Action<global::Zoo.FileExportFormatVariant4?>? fileExportFormatVariant4 = null,

            global::System.Action<global::Zoo.FileExportFormatVariant5?>? fileExportFormatVariant5 = null,

            global::System.Action<global::Zoo.FileExportFormatVariant6?>? fileExportFormatVariant6 = null,

            global::System.Action<global::Zoo.FileExportFormatVariant7?>? fileExportFormatVariant7 = null,

            global::System.Action<global::Zoo.FileExportFormatVariant8?>? fileExportFormatVariant8 = null,

            global::System.Action<global::Zoo.FileExportFormatVariant9?>? fileExportFormatVariant9 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (FileExportFormatVariant1 is { } __value0)
            {
                fileExportFormatVariant1?.Invoke(__value0);
            }
            else if (FileExportFormatVariant2 is { } __value1)
            {
                fileExportFormatVariant2?.Invoke(__value1);
            }
            else if (FileExportFormatVariant3 is { } __value2)
            {
                fileExportFormatVariant3?.Invoke(__value2);
            }
            else if (FileExportFormatVariant4 is { } __value3)
            {
                fileExportFormatVariant4?.Invoke(__value3);
            }
            else if (FileExportFormatVariant5 is { } __value4)
            {
                fileExportFormatVariant5?.Invoke(__value4);
            }
            else if (FileExportFormatVariant6 is { } __value5)
            {
                fileExportFormatVariant6?.Invoke(__value5);
            }
            else if (FileExportFormatVariant7 is { } __value6)
            {
                fileExportFormatVariant7?.Invoke(__value6);
            }
            else if (FileExportFormatVariant8 is { } __value7)
            {
                fileExportFormatVariant8?.Invoke(__value7);
            }
            else if (FileExportFormatVariant9 is { } __value8)
            {
                fileExportFormatVariant9?.Invoke(__value8);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Zoo.FileExportFormatVariant1?>? fileExportFormatVariant1 = null,
            global::System.Action<global::Zoo.FileExportFormatVariant2?>? fileExportFormatVariant2 = null,
            global::System.Action<global::Zoo.FileExportFormatVariant3?>? fileExportFormatVariant3 = null,
            global::System.Action<global::Zoo.FileExportFormatVariant4?>? fileExportFormatVariant4 = null,
            global::System.Action<global::Zoo.FileExportFormatVariant5?>? fileExportFormatVariant5 = null,
            global::System.Action<global::Zoo.FileExportFormatVariant6?>? fileExportFormatVariant6 = null,
            global::System.Action<global::Zoo.FileExportFormatVariant7?>? fileExportFormatVariant7 = null,
            global::System.Action<global::Zoo.FileExportFormatVariant8?>? fileExportFormatVariant8 = null,
            global::System.Action<global::Zoo.FileExportFormatVariant9?>? fileExportFormatVariant9 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (FileExportFormatVariant1 is { } __value0)
            {
                fileExportFormatVariant1?.Invoke(__value0);
            }
            else if (FileExportFormatVariant2 is { } __value1)
            {
                fileExportFormatVariant2?.Invoke(__value1);
            }
            else if (FileExportFormatVariant3 is { } __value2)
            {
                fileExportFormatVariant3?.Invoke(__value2);
            }
            else if (FileExportFormatVariant4 is { } __value3)
            {
                fileExportFormatVariant4?.Invoke(__value3);
            }
            else if (FileExportFormatVariant5 is { } __value4)
            {
                fileExportFormatVariant5?.Invoke(__value4);
            }
            else if (FileExportFormatVariant6 is { } __value5)
            {
                fileExportFormatVariant6?.Invoke(__value5);
            }
            else if (FileExportFormatVariant7 is { } __value6)
            {
                fileExportFormatVariant7?.Invoke(__value6);
            }
            else if (FileExportFormatVariant8 is { } __value7)
            {
                fileExportFormatVariant8?.Invoke(__value7);
            }
            else if (FileExportFormatVariant9 is { } __value8)
            {
                fileExportFormatVariant9?.Invoke(__value8);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                FileExportFormatVariant1,
                typeof(global::Zoo.FileExportFormatVariant1),
                FileExportFormatVariant2,
                typeof(global::Zoo.FileExportFormatVariant2),
                FileExportFormatVariant3,
                typeof(global::Zoo.FileExportFormatVariant3),
                FileExportFormatVariant4,
                typeof(global::Zoo.FileExportFormatVariant4),
                FileExportFormatVariant5,
                typeof(global::Zoo.FileExportFormatVariant5),
                FileExportFormatVariant6,
                typeof(global::Zoo.FileExportFormatVariant6),
                FileExportFormatVariant7,
                typeof(global::Zoo.FileExportFormatVariant7),
                FileExportFormatVariant8,
                typeof(global::Zoo.FileExportFormatVariant8),
                FileExportFormatVariant9,
                typeof(global::Zoo.FileExportFormatVariant9),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(FileExportFormat other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Zoo.FileExportFormatVariant1?>.Default.Equals(FileExportFormatVariant1, other.FileExportFormatVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::Zoo.FileExportFormatVariant2?>.Default.Equals(FileExportFormatVariant2, other.FileExportFormatVariant2) &&
                global::System.Collections.Generic.EqualityComparer<global::Zoo.FileExportFormatVariant3?>.Default.Equals(FileExportFormatVariant3, other.FileExportFormatVariant3) &&
                global::System.Collections.Generic.EqualityComparer<global::Zoo.FileExportFormatVariant4?>.Default.Equals(FileExportFormatVariant4, other.FileExportFormatVariant4) &&
                global::System.Collections.Generic.EqualityComparer<global::Zoo.FileExportFormatVariant5?>.Default.Equals(FileExportFormatVariant5, other.FileExportFormatVariant5) &&
                global::System.Collections.Generic.EqualityComparer<global::Zoo.FileExportFormatVariant6?>.Default.Equals(FileExportFormatVariant6, other.FileExportFormatVariant6) &&
                global::System.Collections.Generic.EqualityComparer<global::Zoo.FileExportFormatVariant7?>.Default.Equals(FileExportFormatVariant7, other.FileExportFormatVariant7) &&
                global::System.Collections.Generic.EqualityComparer<global::Zoo.FileExportFormatVariant8?>.Default.Equals(FileExportFormatVariant8, other.FileExportFormatVariant8) &&
                global::System.Collections.Generic.EqualityComparer<global::Zoo.FileExportFormatVariant9?>.Default.Equals(FileExportFormatVariant9, other.FileExportFormatVariant9)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(FileExportFormat obj1, FileExportFormat obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<FileExportFormat>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(FileExportFormat obj1, FileExportFormat obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is FileExportFormat o && Equals(o);
        }
    }
}
