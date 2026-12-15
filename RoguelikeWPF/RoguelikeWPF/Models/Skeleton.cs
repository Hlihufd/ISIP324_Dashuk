
using System;

namespace RoguelikeWPF.Models
{
    internal class Skeleton : Enemy
    {
        private readonly double _freezeChance;

        public Skeleton() : this("Skeleton", 40, 10, 5, 0)
        {
        }

        protected Skeleton(string name, double hp, double attack, double protection, double freezeChance) : base(name, hp, hp, attack, protection)
        {
            if (double.IsNaN(freezeChance) || double.IsInfinity(freezeChance) || freezeChance < 0 || freezeChance > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(freezeChance));
            }

            _freezeChance = freezeChance;
        }

        protected override bool IgnoresTargetProtection => true;

        protected override double FreezeChance => _freezeChance;
    }
}
