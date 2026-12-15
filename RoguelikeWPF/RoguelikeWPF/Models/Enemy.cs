using RoguelikeWPF.Services;
using System;

namespace RoguelikeWPF.Models
{
    internal abstract class Enemy : Entity
    {
        private readonly RNG _rng = new RNG();

        protected virtual bool IgnoresTargetProtection => false;

        protected virtual double CriticalChance => 0;

        protected virtual double FreezeChance => 0;

        public virtual bool IsBoss => false;

        protected Enemy(
            string name,
            double currentHP,
            double maxHP,
            double basicAttack,
            double basicProtection)
            : base(name, currentHP, maxHP, basicAttack, basicProtection)
        {
        }

        public override void PerformAttack(Entity target)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            if (!IsAlive || !target.IsAlive)
                return;

            double damageMultiplier = _rng.RollChance(CriticalChance) ? 2.0 : 1.0;

            bool attackHit = target.ReceiveAttack(GetTotalAttack(), IgnoresTargetProtection, damageMultiplier);

            if (attackHit && target.IsAlive)
                ApplySpecialEffect(target);
        }

        protected virtual void ApplySpecialEffect(Entity target)
        {
            if (FreezeChance <= 0)
                return;

            if (_rng.RollChance(FreezeChance))
                target.ApplyFreeze();
        }
    }
}