using System;

namespace RoguelikeWPF.Models
{
    internal class Goblin : Enemy
    {
        private readonly double _criticalChance;

        public Goblin() : this("Goblin", 30, 12, 3, 20)
        {
        }

        protected Goblin(string name, double hp, double attack, double protection, double criticalChance) : base(name, hp, hp, attack, protection)
        {
            if (double.IsNaN(criticalChance) || double.IsInfinity(criticalChance) || criticalChance < 0 || criticalChance > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(criticalChance));
            }

            _criticalChance = criticalChance;
        }

        protected override double CriticalChance => _criticalChance;
    }
}