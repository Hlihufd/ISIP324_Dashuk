using RoguelikeWPF.Models.Enums;
using System;

namespace RoguelikeWPF.Models
{
    internal class Armor : Item
    {
        public int DefenseBonus { get; }

        public Armor( string name, int defenseBonus, ItemRarity rarity)
            : base(name, rarity, ItemType.Armor)
        {
            if (defenseBonus < 0)
                throw new ArgumentOutOfRangeException(nameof(defenseBonus));

            DefenseBonus = defenseBonus;
        }

        public override string GetStatsDescription()
        {
            return $"Защита: +{DefenseBonus}";
        }
    }
}