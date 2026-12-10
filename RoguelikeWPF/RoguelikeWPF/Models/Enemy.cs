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
            if (!IsAlive)
                return;
            if (!target.IsAlive)
                return;
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            double damage = GetTotalAttack();
            target.TakeDamage(damage);
        }
    }
}
