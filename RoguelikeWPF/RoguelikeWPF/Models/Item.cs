using RoguelikeWPF.Models.Enums;
using System;

namespace RoguelikeWPF.Models
{
    internal abstract class Item
    {
        public string Name { get; }
        public ItemRarity Rarity { get; }
        public ItemType Type { get; }

        protected Item(string name, ItemRarity rarity, ItemType type)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название не может быть пустым");

            Name = name;
            Rarity = rarity;
            Type = type;
        }

        public abstract string GetStatsDescription();
    }
}