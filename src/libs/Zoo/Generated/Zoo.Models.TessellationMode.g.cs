#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Zoo
{
    /// <summary>
    /// Selects the purpose of the generated mesh.
    /// </summary>
    public readonly partial struct TessellationMode : global::System.IEquatable<TessellationMode>
    {
        /// <summary>
        /// Generate a mesh for visualization.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Zoo.TessellationModeVariant1? TessellationModeVariant1 { get; init; }
#else
        public global::Zoo.TessellationModeVariant1? TessellationModeVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TessellationModeVariant1))]
#endif
        public bool IsTessellationModeVariant1 => TessellationModeVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTessellationModeVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Zoo.TessellationModeVariant1? value)
        {
            value = TessellationModeVariant1;
            return IsTessellationModeVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Zoo.TessellationModeVariant1 PickTessellationModeVariant1() => TessellationModeVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TessellationModeVariant1' but the value was {ToString()}.");

        /// <summary>
        /// Generate a mesh with the accurate tessellation settings.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Zoo.TessellationModeVariant2? TessellationModeVariant2 { get; init; }
#else
        public global::Zoo.TessellationModeVariant2? TessellationModeVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TessellationModeVariant2))]
#endif
        public bool IsTessellationModeVariant2 => TessellationModeVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTessellationModeVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Zoo.TessellationModeVariant2? value)
        {
            value = TessellationModeVariant2;
            return IsTessellationModeVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Zoo.TessellationModeVariant2 PickTessellationModeVariant2() => TessellationModeVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TessellationModeVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TessellationMode(global::Zoo.TessellationModeVariant1 value) => new TessellationMode((global::Zoo.TessellationModeVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Zoo.TessellationModeVariant1?(TessellationMode @this) => @this.TessellationModeVariant1;

        /// <summary>
        ///
        /// </summary>
        public TessellationMode(global::Zoo.TessellationModeVariant1? value)
        {
            TessellationModeVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TessellationMode FromTessellationModeVariant1(global::Zoo.TessellationModeVariant1? value) => new TessellationMode(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TessellationMode(global::Zoo.TessellationModeVariant2 value) => new TessellationMode((global::Zoo.TessellationModeVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Zoo.TessellationModeVariant2?(TessellationMode @this) => @this.TessellationModeVariant2;

        /// <summary>
        ///
        /// </summary>
        public TessellationMode(global::Zoo.TessellationModeVariant2? value)
        {
            TessellationModeVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TessellationMode FromTessellationModeVariant2(global::Zoo.TessellationModeVariant2? value) => new TessellationMode(value);

        /// <summary>
        ///
        /// </summary>
        public TessellationMode(
            global::Zoo.TessellationModeVariant1? tessellationModeVariant1,
            global::Zoo.TessellationModeVariant2? tessellationModeVariant2
            )
        {
            TessellationModeVariant1 = tessellationModeVariant1;
            TessellationModeVariant2 = tessellationModeVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            TessellationModeVariant2 as object ??
            TessellationModeVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            TessellationModeVariant1?.ToValueString() ??
            TessellationModeVariant2?.ToValueString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTessellationModeVariant1 && !IsTessellationModeVariant2 || !IsTessellationModeVariant1 && IsTessellationModeVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Zoo.TessellationModeVariant1?, TResult>? tessellationModeVariant1 = null,
            global::System.Func<global::Zoo.TessellationModeVariant2?, TResult>? tessellationModeVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TessellationModeVariant1 is { } __value0 && tessellationModeVariant1 != null)
            {
                return tessellationModeVariant1(__value0);
            }
            else if (TessellationModeVariant2 is { } __value1 && tessellationModeVariant2 != null)
            {
                return tessellationModeVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Zoo.TessellationModeVariant1?>? tessellationModeVariant1 = null,

            global::System.Action<global::Zoo.TessellationModeVariant2?>? tessellationModeVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TessellationModeVariant1 is { } __value0)
            {
                tessellationModeVariant1?.Invoke(__value0);
            }
            else if (TessellationModeVariant2 is { } __value1)
            {
                tessellationModeVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Zoo.TessellationModeVariant1?>? tessellationModeVariant1 = null,
            global::System.Action<global::Zoo.TessellationModeVariant2?>? tessellationModeVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TessellationModeVariant1 is { } __value0)
            {
                tessellationModeVariant1?.Invoke(__value0);
            }
            else if (TessellationModeVariant2 is { } __value1)
            {
                tessellationModeVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                TessellationModeVariant1,
                typeof(global::Zoo.TessellationModeVariant1),
                TessellationModeVariant2,
                typeof(global::Zoo.TessellationModeVariant2),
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
        public bool Equals(TessellationMode other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Zoo.TessellationModeVariant1?>.Default.Equals(TessellationModeVariant1, other.TessellationModeVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::Zoo.TessellationModeVariant2?>.Default.Equals(TessellationModeVariant2, other.TessellationModeVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TessellationMode obj1, TessellationMode obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TessellationMode>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TessellationMode obj1, TessellationMode obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TessellationMode o && Equals(o);
        }
    }
}
