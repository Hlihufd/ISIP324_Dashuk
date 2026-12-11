using RoguelikeWPF.Services;
using System;

namespace RoguelikeWPF.Models
{
    internal class Goblin : Enemy
    {
        private readonly RNG _rng = new RNG();

        public Goblin() : base("Goblin", 30, 30, 12, 3) 
        {
        }

        public override void PerformAttack(Entity target)
        {
            if(target == null)
                throw new ArgumentNullException(nameof(target));
            if (!IsAlive || !target.IsAlive)
                return;
            double damage = GetTotalAttack();

            if (_rng.RollChance(20))
            {
                damage *= 2;
            }
            
            target.TakeDamage(damage);
        }
    }
}
