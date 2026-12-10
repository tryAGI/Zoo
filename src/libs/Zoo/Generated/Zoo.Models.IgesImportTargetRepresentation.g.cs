#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Zoo
{
    /// <summary>
    /// After importing, how should this model's data be represented?
    /// </summary>
    public readonly partial struct IgesImportTargetRepresentation : global::System.IEquatable<IgesImportTargetRepresentation>
    {
        /// <summary>
        /// Mesh of 2D geometry
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Zoo.IgesImportTargetRepresentationVariant1? IgesImportTargetRepresentationVariant1 { get; init; }
#else
        public global::Zoo.IgesImportTargetRepresentationVariant1? IgesImportTargetRepresentationVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(IgesImportTargetRepresentationVariant1))]
#endif
        public bool IsIgesImportTargetRepresentationVariant1 => IgesImportTargetRepresentationVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickIgesImportTargetRepresentationVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Zoo.IgesImportTargetRepresentationVariant1? value)
        {
            value = IgesImportTargetRepresentationVariant1;
            return IsIgesImportTargetRepresentationVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Zoo.IgesImportTargetRepresentationVariant1 PickIgesImportTargetRepresentationVariant1() => IgesImportTargetRepresentationVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'IgesImportTargetRepresentationVariant1' but the value was {ToString()}.");

        /// <summary>
        /// Boundary representation
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Zoo.IgesImportTargetRepresentationVariant2? IgesImportTargetRepresentationVariant2 { get; init; }
#else
        public global::Zoo.IgesImportTargetRepresentationVariant2? IgesImportTargetRepresentationVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(IgesImportTargetRepresentationVariant2))]
#endif
        public bool IsIgesImportTargetRepresentationVariant2 => IgesImportTargetRepresentationVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickIgesImportTargetRepresentationVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Zoo.IgesImportTargetRepresentationVariant2? value)
        {
            value = IgesImportTargetRepresentationVariant2;
            return IsIgesImportTargetRepresentationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Zoo.IgesImportTargetRepresentationVariant2 PickIgesImportTargetRepresentationVariant2() => IgesImportTargetRepresentationVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'IgesImportTargetRepresentationVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator IgesImportTargetRepresentation(global::Zoo.IgesImportTargetRepresentationVariant1 value) => new IgesImportTargetRepresentation((global::Zoo.IgesImportTargetRepresentationVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Zoo.IgesImportTargetRepresentationVariant1?(IgesImportTargetRepresentation @this) => @this.IgesImportTargetRepresentationVariant1;

        /// <summary>
        ///
        /// </summary>
        public IgesImportTargetRepresentation(global::Zoo.IgesImportTargetRepresentationVariant1? value)
        {
            IgesImportTargetRepresentationVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static IgesImportTargetRepresentation FromIgesImportTargetRepresentationVariant1(global::Zoo.IgesImportTargetRepresentationVariant1? value) => new IgesImportTargetRepresentation(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator IgesImportTargetRepresentation(global::Zoo.IgesImportTargetRepresentationVariant2 value) => new IgesImportTargetRepresentation((global::Zoo.IgesImportTargetRepresentationVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Zoo.IgesImportTargetRepresentationVariant2?(IgesImportTargetRepresentation @this) => @this.IgesImportTargetRepresentationVariant2;

        /// <summary>
        ///
        /// </summary>
        public IgesImportTargetRepresentation(global::Zoo.IgesImportTargetRepresentationVariant2? value)
        {
            IgesImportTargetRepresentationVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static IgesImportTargetRepresentation FromIgesImportTargetRepresentationVariant2(global::Zoo.IgesImportTargetRepresentationVariant2? value) => new IgesImportTargetRepresentation(value);

        /// <summary>
        ///
        /// </summary>
        public IgesImportTargetRepresentation(
            global::Zoo.IgesImportTargetRepresentationVariant1? igesImportTargetRepresentationVariant1,
            global::Zoo.IgesImportTargetRepresentationVariant2? igesImportTargetRepresentationVariant2
            )
        {
            IgesImportTargetRepresentationVariant1 = igesImportTargetRepresentationVariant1;
            IgesImportTargetRepresentationVariant2 = igesImportTargetRepresentationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            IgesImportTargetRepresentationVariant2 as object ??
            IgesImportTargetRepresentationVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            IgesImportTargetRepresentationVariant1?.ToValueString() ??
            IgesImportTargetRepresentationVariant2?.ToValueString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsIgesImportTargetRepresentationVariant1 && !IsIgesImportTargetRepresentationVariant2 || !IsIgesImportTargetRepresentationVariant1 && IsIgesImportTargetRepresentationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Zoo.IgesImportTargetRepresentationVariant1?, TResult>? igesImportTargetRepresentationVariant1 = null,
            global::System.Func<global::Zoo.IgesImportTargetRepresentationVariant2?, TResult>? igesImportTargetRepresentationVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (IgesImportTargetRepresentationVariant1 is { } __value0 && igesImportTargetRepresentationVariant1 != null)
            {
                return igesImportTargetRepresentationVariant1(__value0);
            }
            else if (IgesImportTargetRepresentationVariant2 is { } __value1 && igesImportTargetRepresentationVariant2 != null)
            {
                return igesImportTargetRepresentationVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Zoo.IgesImportTargetRepresentationVariant1?>? igesImportTargetRepresentationVariant1 = null,

            global::System.Action<global::Zoo.IgesImportTargetRepresentationVariant2?>? igesImportTargetRepresentationVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (IgesImportTargetRepresentationVariant1 is { } __value0)
            {
                igesImportTargetRepresentationVariant1?.Invoke(__value0);
            }
            else if (IgesImportTargetRepresentationVariant2 is { } __value1)
            {
                igesImportTargetRepresentationVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Zoo.IgesImportTargetRepresentationVariant1?>? igesImportTargetRepresentationVariant1 = null,
            global::System.Action<global::Zoo.IgesImportTargetRepresentationVariant2?>? igesImportTargetRepresentationVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (IgesImportTargetRepresentationVariant1 is { } __value0)
            {
                igesImportTargetRepresentationVariant1?.Invoke(__value0);
            }
            else if (IgesImportTargetRepresentationVariant2 is { } __value1)
            {
                igesImportTargetRepresentationVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                IgesImportTargetRepresentationVariant1,
                typeof(global::Zoo.IgesImportTargetRepresentationVariant1),
                IgesImportTargetRepresentationVariant2,
                typeof(global::Zoo.IgesImportTargetRepresentationVariant2),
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
        public bool Equals(IgesImportTargetRepresentation other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Zoo.IgesImportTargetRepresentationVariant1?>.Default.Equals(IgesImportTargetRepresentationVariant1, other.IgesImportTargetRepresentationVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::Zoo.IgesImportTargetRepresentationVariant2?>.Default.Equals(IgesImportTargetRepresentationVariant2, other.IgesImportTargetRepresentationVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(IgesImportTargetRepresentation obj1, IgesImportTargetRepresentation obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<IgesImportTargetRepresentation>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(IgesImportTargetRepresentation obj1, IgesImportTargetRepresentation obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is IgesImportTargetRepresentation o && Equals(o);
        }
    }
}
