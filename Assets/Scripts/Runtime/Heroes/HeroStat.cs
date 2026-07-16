using System;

namespace ProjectA.Runtime.Heroes
{
    /// <summary>
    /// Represents one non-negative hero stat value.
    /// </summary>
    [Serializable]
    public readonly struct HeroStat : IEquatable<HeroStat>
    {
        /// <summary>
        /// Creates a hero stat value.
        /// </summary>
        /// <param name="value">The non-negative stat value.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="value"/> is negative.</exception>
        public HeroStat(int value)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "A hero stat cannot be negative.");
            }

            Value = value;
        }

        /// <summary>
        /// Gets the non-negative stat value.
        /// </summary>
        public int Value { get; }

        /// <inheritdoc />
        public bool Equals(HeroStat other) => Value == other.Value;

        /// <inheritdoc />
        public override bool Equals(object obj) => obj is HeroStat other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => Value;

        /// <summary>
        /// Determines whether two stat values are equal.
        /// </summary>
        public static bool operator ==(HeroStat left, HeroStat right) => left.Equals(right);

        /// <summary>
        /// Determines whether two stat values are different.
        /// </summary>
        public static bool operator !=(HeroStat left, HeroStat right) => !left.Equals(right);
    }
}
