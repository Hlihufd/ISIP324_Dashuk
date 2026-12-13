using System;
using RoguelikeWPF.Models.Enums;

namespace RoguelikeWPF.Models
{
    internal class Potion : Item
    {
        public Potion(string name, ItemRarity rarity) 
            : base(name, rarity, ItemType.Potion) { }

        public void Use(Player target)
        {
            if(target == null)
                throw new ArgumentNullException(nameof(target));

            target.Heal(target.MaxHP);
        }

        public override string GetStatsDescription()
        {
            return "Полностью восстанавливает здоровье";
        }
    }
}
