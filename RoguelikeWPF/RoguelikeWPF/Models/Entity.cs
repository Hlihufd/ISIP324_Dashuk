
using System;

namespace RoguelikeWPF.Models
{
    public abstract class Entity
    {
        public string Name { get; private set; }

        public double CurrentHP { get; private set; }
        public double MaxHP { get; private set; }

        public double BasicAttack { get; protected set; }
        public double BasicProtection { get; protected set; }

        public bool IsAlive => CurrentHP > 0;

        protected Entity(string name, double currentHP, double maxHP, double basicAttack, double basicProtection)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым");

            if (maxHP <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxHP));

            if (currentHP < 0 || currentHP > maxHP)
                throw new ArgumentOutOfRangeException(nameof(currentHP));

            if (basicAttack < 0 || basicProtection < 0)
                throw new ArgumentException("Характеристики не могут быть отрицательными");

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

        public void TakeDamage(double damage)
        {
            if (!IsAlive)
                return;
            if (damage < 0)
                throw new ArgumentOutOfRangeException(nameof(damage));

            CurrentHP = Math.Max(0, CurrentHP - damage);
        }

        public void Heal(double amount)
        {
            if (!IsAlive)
                return;
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            CurrentHP = Math.Min(MaxHP, CurrentHP + amount);
        }
        public abstract void PerformAttack(Entity target);
        
    }
}
