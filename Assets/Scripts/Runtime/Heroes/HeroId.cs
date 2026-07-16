using System;

namespace ProjectA.Runtime.Heroes
{
    /// <summary>
    /// Identifies a hero within the game domain.
    /// </summary>
    [Serializable]
    public readonly struct HeroId : IEquatable<HeroId>
    {
        /// <summary>
        /// Creates a hero identifier from a non-empty value.
        /// </summary>
        /// <param name="value">The unique identifier value.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> is empty or whitespace.</exception>
        public HeroId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("A hero identifier cannot be empty.", nameof(value));
            }

            Value = value;
        }

        /// <summary>
        /// Gets the identifier value.
        /// </summary>
        public string Value { get; }

        /// <inheritdoc />
        public bool Equals(HeroId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);

        /// <inheritdoc />
        public override bool Equals(object obj) => obj is HeroId other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);

        /// <inheritdoc />
        public override string ToString() => Value ?? string.Empty;

        /// <summary>
        /// Determines whether two hero identifiers are equal.
        /// </summary>
        public static bool operator ==(HeroId left, HeroId right) => left.Equals(right);

        /// <summary>
        /// Determines whether two hero identifiers are different.
        /// </summary>
        public static bool operator !=(HeroId left, HeroId right) => !left.Equals(right);
    }
}
