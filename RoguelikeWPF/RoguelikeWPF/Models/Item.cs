using RoguelikeWPF.Models.Enums;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoguelikeWPF.Models
{
    public abstract class Item
    {
        public string Name { get; protected set; }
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
