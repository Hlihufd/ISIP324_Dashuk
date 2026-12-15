using System;

namespace RoguelikeWPF.Services
{
    internal static class DamageCalculator
    {
        public static double CalculateDamage(
            double attackDamage,
            double protection,
            double damageMultiplier = 1.0)
        {
            if (attackDamage < 0 || double.IsNaN(attackDamage) || double.IsInfinity(attackDamage))
            {
                throw new ArgumentOutOfRangeException(nameof(attackDamage));
            }

            if (protection < 0 || double.IsNaN(protection) || double.IsInfinity(protection))
            {
                throw new ArgumentOutOfRangeException(nameof(protection));
            }

            if (damageMultiplier < 0 || double.IsNaN(damageMultiplier) || double.IsInfinity(damageMultiplier))
            {
                throw new ArgumentOutOfRangeException(nameof(damageMultiplier));
            }

            double damageAfterProtection = Math.Max(0, attackDamage - protection);

            return damageAfterProtection * damageMultiplier;
        }
    }
}