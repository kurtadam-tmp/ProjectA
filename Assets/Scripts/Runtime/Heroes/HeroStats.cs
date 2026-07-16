using System;

namespace ProjectA.Runtime.Heroes
{
    /// <summary>
    /// Immutable base statistics for a hero.
    /// </summary>
    [Serializable]
    public readonly struct HeroStats : IEquatable<HeroStats>
    {
        /// <summary>
        /// Creates a set of hero statistics.
        /// </summary>
        /// <param name="health">The hero's base health stat.</param>
        /// <param name="attack">The hero's base attack stat.</param>
        /// <param name="defense">The hero's base defense stat.</param>
        /// <param name="speed">The hero's base speed stat.</param>
        public HeroStats(HeroStat health, HeroStat attack, HeroStat defense, HeroStat speed)
        {
            Health = health;
            Attack = attack;
            Defense = defense;
            Speed = speed;
        }

        /// <summary>
        /// Gets the hero's base health.
        /// </summary>
        public HeroStat Health { get; }

        /// <summary>
        /// Gets the hero's base attack stat.
        /// </summary>
        public HeroStat Attack { get; }

        /// <summary>
        /// Gets the hero's base defense stat.
        /// </summary>
        public HeroStat Defense { get; }

        /// <summary>
        /// Gets the hero's base speed stat.
        /// </summary>
        public HeroStat Speed { get; }

        /// <inheritdoc />
        public bool Equals(HeroStats other) => Health == other.Health && Attack == other.Attack && Defense == other.Defense && Speed == other.Speed;

        /// <inheritdoc />
        public override bool Equals(object obj) => obj is HeroStats other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => HashCode.Combine(Health, Attack, Defense, Speed);

        /// <summary>
        /// Determines whether two statistic sets are equal.
        /// </summary>
        public static bool operator ==(HeroStats left, HeroStats right) => left.Equals(right);

        /// <summary>
        /// Determines whether two statistic sets are different.
        /// </summary>
        public static bool operator !=(HeroStats left, HeroStats right) => !left.Equals(right);
    }
}
