
using RoguelikeWPF.Models;
using RoguelikeWPF.Models.Enums;
using System;

namespace RoguelikeWPF.Services
{
    internal class LootGenerator
    {
        private readonly RNG _rng = new RNG();

        public Item GenerateRandomItem()
        {
            ItemRarity rarity = GenerateRarity();
            int roll = _rng.RandomRange(1, 100);

            if (roll <= 30)
                return GenerateWeapon(rarity);

            if (roll <= 60)
                return GenerateArmor(rarity);

            return new HealPotion(
                "Зелье здоровья",
                rarity);
        }

        private ItemRarity GenerateRarity()
        {
            int roll = _rng.RandomRange(1, 100);

            if (roll <= 50)
                return ItemRarity.Common;

            if (roll <= 75)
                return ItemRarity.Uncommon;

            if (roll <= 90)
                return ItemRarity.Rare;

            if (roll <= 98)
                return ItemRarity.Epic;

            return ItemRarity.Legendary;
        }

        private Weapon GenerateWeapon(ItemRarity rarity)
        {
            int bonus = GenerateBonus(rarity);

            return new Weapon(
                $"Оружие {rarity}",
                bonus,
                rarity);
        }

        private Armor GenerateArmor(ItemRarity rarity)
        {
            int bonus = GenerateBonus(rarity);

            return new Armor(
                $"Броня {rarity}",
                bonus,
                rarity);
        }

        private int GenerateBonus(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Common:
                    return _rng.RandomRange(1, 3);

                case ItemRarity.Uncommon:
                    return _rng.RandomRange(3, 5);

                case ItemRarity.Rare:
                    return _rng.RandomRange(5, 7);

                case ItemRarity.Epic:
                    return _rng.RandomRange(7, 10);

                case ItemRarity.Legendary:
                    return _rng.RandomRange(10, 15);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(rarity),
                        "Неизвестная редкость предмета.");
            }
        }
    }
}
