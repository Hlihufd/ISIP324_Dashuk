using RoguelikeWPF.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RoguelikeWPF.Models
{
    internal abstract class Enemy : Entity
    {
        protected Enemy(string name, double currentHP, double maxHP, double basicAttack, double basicProtection)
            : base(name, currentHP, maxHP, basicAttack, basicProtection)
        {
        }

        public override void PerformAttack(Entity target)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));
            if (!IsAlive)
                return;
            if (!target.IsAlive)
                return;


            double damage = DamageCalculator.CalculateDamage(
                this,
                target,
                IgnoresTargetProtection
            );
            target.TakeDamage(damage);
            ApplySpecialEffect(target);
        }

        protected virtual bool IgnoresTargetProtection => false;
        public virtual bool CanFreezeTarget => false;

        protected virtual void ApplySpecialEffect(Entity target)
        {

        }
    }
}
