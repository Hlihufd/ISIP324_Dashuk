using RoguelikeWPF.Services;
using System;

namespace RoguelikeWPF.Models
{

    internal class Mage : Enemy 
    {
        private readonly RNG _rng = new RNG();
        public Mage() : base("Mage", 25, 25, 15, 2) { }
        public override bool CanFreezeTarget => true;

        protected override void ApplySpecialEffect(Entity target)
        {
            if (_rng.RollChance(15))
            {
                target.ApplyFreeze();
            }
        }
    }
}


