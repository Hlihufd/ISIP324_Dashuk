using RoguelikeWPF.Models.Enums;
using System;

namespace RoguelikeWPF.Models
{
    internal class HealPotion : Item
    {
        public HealPotion(string name, ItemRarity rarity) : base(name, rarity, ItemType.Potion)
        {
        }

        public void Use(Player target)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            if (!target.IsAlive)
                return;

            target.Heal(target.MaxHP);
        }

        public override string GetStatsDescription()
        {
            return "Полностью восстанавливает здоровье";
        }
    }
}