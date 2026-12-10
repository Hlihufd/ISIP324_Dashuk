using RoguelikeWPF.Models.Enums;
using System;

namespace RoguelikeWPF.Models
{
    public class HealPotion : Item
    {
        public double HealAmount { get; }
        public string ImagePath { get; protected set; }
        public HealPotion(string imagePath, ItemRarity rarity , double healAmount) : base("Лечебное зелье", rarity, ItemType.Potion)
        {
            ImagePath = imagePath;
            HealAmount = healAmount;
        }
        public override string GetStatsDescription()
        {
            return $"Восстановление здоровья: +{HealAmount}";
        }
    }
}
