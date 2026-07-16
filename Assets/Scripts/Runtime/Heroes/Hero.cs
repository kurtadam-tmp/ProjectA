using System;

namespace ProjectA.Runtime.Heroes
{
    /// <summary>
    /// Immutable definition of a hero and its domain identity.
    /// </summary>
    [Serializable]
    public sealed class Hero
    {
        /// <summary>
        /// Creates a hero definition.
        /// </summary>
        /// <param name="id">The hero's unique identifier.</param>
        /// <param name="displayName">The hero's display name.</param>
        /// <param name="rarity">The hero's collection rarity.</param>
        /// <param name="heroClass">The hero's combat class.</param>
        /// <param name="faction">The hero's faction.</param>
        /// <param name="element">The hero's elemental affinity.</param>
        /// <param name="stats">The hero's base statistics.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="displayName"/> is empty or whitespace.</exception>
        public Hero(HeroId id, string displayName, HeroRarity rarity, HeroClass heroClass, HeroFaction faction, HeroElement element, HeroStats stats)
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("A hero display name cannot be empty.", nameof(displayName));
            }

            Id = id;
            DisplayName = displayName;
            Rarity = rarity;
            Class = heroClass;
            Faction = faction;
            Element = element;
            Stats = stats;
        }

        /// <summary>
        /// Gets the hero's unique identifier.
        /// </summary>
        public HeroId Id { get; }

        /// <summary>
        /// Gets the hero's display name.
        /// </summary>
        public string DisplayName { get; }

        /// <summary>
        /// Gets the hero's collection rarity.
        /// </summary>
        public HeroRarity Rarity { get; }

        /// <summary>
        /// Gets the hero's combat class.
        /// </summary>
        public HeroClass Class { get; }

        /// <summary>
        /// Gets the hero's faction.
        /// </summary>
        public HeroFaction Faction { get; }

        /// <summary>
        /// Gets the hero's elemental affinity.
        /// </summary>
        public HeroElement Element { get; }

        /// <summary>
        /// Gets the hero's base statistics.
        /// </summary>
        public HeroStats Stats { get; }
    }
}
