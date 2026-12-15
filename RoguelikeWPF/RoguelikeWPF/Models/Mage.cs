
using System;

namespace RoguelikeWPF.Models
{
    internal class Mage : Enemy
    {
        private readonly double _freezeChance;

        public Mage()
            : this("Mage", 25, 15, 2, 15)
        {
        }

        protected Mage(string name, double hp, double attack, double protection, double freezeChance) : base(name, hp, hp, attack, protection)
        {
            if (double.IsNaN(freezeChance) || double.IsInfinity(freezeChance) || freezeChance < 0 || freezeChance > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(freezeChance));
            }

            _freezeChance = freezeChance;
        }

        protected override double FreezeChance => _freezeChance;
    }
}
