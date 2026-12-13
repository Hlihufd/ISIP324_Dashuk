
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
                throw new ArgumentException("Имя не может быть пустым");

            if (maxHP <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxHP));

            if (currentHP < 0 || currentHP > maxHP)
                throw new ArgumentOutOfRangeException(nameof(currentHP));

            if (basicAttack < 0)
                throw new ArgumentOutOfRangeException(nameof(basicAttack));

            if (basicProtection < 0)
                throw new ArgumentOutOfRangeException(nameof(basicProtection));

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
            if (damage < 0)
                throw new ArgumentOutOfRangeException(nameof(damage));

            if (!IsAlive)
                return;

            CurrentHP = Math.Max(0, CurrentHP - damage);
        }

        public void Heal(double amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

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

        public abstract void PerformAttack(Entity target);
    }
}
