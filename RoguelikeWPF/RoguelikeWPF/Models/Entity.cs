
using RoguelikeWPF.Services;
using System;

namespace RoguelikeWPF.Models
{
    internal abstract class Entity
    {

        public string Name { get; }

        public double CurrentHP { get; private set; }

        public double MaxHP { get; }

        public double BasicAttack { get; protected set; }

        public double BasicProtection { get; protected set; }

        public bool IsAlive => CurrentHP > 0;

        public bool IsFrozen { get; private set; }


        protected Entity(
            string name,
            double currentHP,
            double maxHP,
            double basicAttack,
            double basicProtection)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Имя не может быть пустым.",
                    nameof(name));

            if (double.IsNaN(maxHP) ||
                double.IsInfinity(maxHP) ||
                maxHP <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maxHP));
            }

            ValidateNonNegative(currentHP, nameof(currentHP));
            ValidateNonNegative(basicAttack, nameof(basicAttack));
            ValidateNonNegative(basicProtection, nameof(basicProtection));

            if (currentHP > maxHP)
                throw new ArgumentOutOfRangeException(
                    nameof(currentHP),
                    "Текущее здоровье не может превышать максимальное.");

            Name = name;
            CurrentHP = currentHP;
            MaxHP = maxHP;
            BasicAttack = basicAttack;
            BasicProtection = basicProtection;
        }


        public virtual double GetTotalAttack()
        {
            return BasicAttack;
        }


        public virtual double GetTotalProtection()
        {
            return BasicProtection;
        }


        public virtual void TakeDamage(double damage)
        {
            ValidateNonNegative(damage, nameof(damage));

            if (!IsAlive)
                return;

            CurrentHP = Math.Max(0, CurrentHP - damage);
        }


        public void Heal(double amount)
        {
            ValidateNonNegative(amount, nameof(amount));

            if (!IsAlive)
                return;

            CurrentHP = Math.Min(MaxHP, CurrentHP + amount);
        }


        public void ApplyFreeze()
        {
            if (IsAlive)
                IsFrozen = true;
        }

        public bool ConsumeFreeze()
        {
            if (!IsFrozen)
                return false;

            IsFrozen = false;

            return true;
        }


        public virtual bool ReceiveAttack(
            double attackDamage,
            bool ignoreProtection,
            double damageMultiplier = 1.0)
        {
            ValidateNonNegative(
                attackDamage,
                nameof(attackDamage));

            ValidateNonNegative(
                damageMultiplier,
                nameof(damageMultiplier));

            if (!IsAlive)
                return false;

            double protection = ignoreProtection
                ? 0
                : GetTotalProtection();

            ValidateNonNegative(
                protection,
                nameof(protection));

            double finalDamage =
                DamageCalculator.CalculateDamage(
                    attackDamage,
                    protection,
                    damageMultiplier);

            TakeDamage(finalDamage);

            return true;
        }



        private static void ValidateNonNegative(
            double value,
            string parameterName)
        {
            if (double.IsNaN(value) ||
                double.IsInfinity(value) ||
                value < 0)
            {
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    "Значение должно быть конечным и неотрицательным.");
            }
        }

        public abstract void PerformAttack(Entity target);
    }
}
