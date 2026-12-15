using RoguelikeWPF.Models.Enums;
using System;

namespace RoguelikeWPF.Models
{
    internal class Weapon : Item
    {
        public int AttackBonus { get; }

        public Weapon(
            string name,
            int attackBonus,
            ItemRarity rarity)
            : base(name, rarity, ItemType.Weapon)
        {
            if (attackBonus < 0)
                throw new ArgumentOutOfRangeException(nameof(attackBonus));

            AttackBonus = attackBonus;
        }

        public override string GetStatsDescription()
        {
            return $"Атака: +{AttackBonus}";
        }
    }
}