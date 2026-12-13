using RoguelikeWPF.Models;
using System;

namespace RoguelikeWPF.Services
{
    internal static class DamageCalculator
    {
        public static double CalculateDamage(
            Entity attacker,
            Entity target,
            bool ignoreProtection)
        {
            double damage = attacker.GetTotalAttack();

            if (!ignoreProtection)
                damage -= target.GetTotalProtection();

            return Math.Max(0, damage);
        }
    }
}