using RoguelikeWPF.Models.Enums;
using RoguelikeWPF.Services;
using System;

namespace RoguelikeWPF.Models
{
    internal class Player : Entity
    {
        private readonly RNG _rng = new RNG();

        public Armor EquippedArmor { get; private set; }

        public Weapon EquippedWeapon { get; private set; }

        public Inventory Inventory { get; }

        public PlayerAction CurrentAction { get; set; }

        public bool IsDefending { get; private set; }

        public Player(string name,double currentHP, double maxHP, double basicAttack,double basicProtection)
            : base(name, currentHP, maxHP, basicAttack, basicProtection)
        {
            Inventory = new Inventory();
        }

        public void EquipWeapon(Weapon weapon)
        {
            if (weapon == null)
                throw new ArgumentNullException(nameof(weapon));

            EquippedWeapon = weapon;
        }

        public void EquipArmor(Armor armor)
        {
            if (armor == null)
                throw new ArgumentNullException(nameof(armor));

            EquippedArmor = armor;
        }

        public override double GetTotalAttack()
        {
            return BasicAttack +
                   (EquippedWeapon?.AttackBonus ?? 0);
        }

        public override double GetTotalProtection()
        {
            return BasicProtection +
                   (EquippedArmor?.DefenseBonus ?? 0);
        }

        public override void PerformAttack(Entity target)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            if (!IsAlive || !target.IsAlive)
                return;

            target.ReceiveAttack(
                GetTotalAttack(),
                false
            );
        }

        public void StartDefending()
        {
            if (IsAlive)
                IsDefending = true;
        }

        public override bool ReceiveAttack(double attackDamage, bool ignoreProtection, double damageMultiplier = 1.0)
        {
            if (attackDamage < 0)
                throw new ArgumentOutOfRangeException(nameof(attackDamage));

            if (!IsAlive)
                return false;

            if (!IsDefending)
                return base.ReceiveAttack(attackDamage, ignoreProtection, damageMultiplier);

            IsDefending = false;

            if (_rng.RollChance(40))
                return false;

            double blockPercent = _rng.RandomRange(70, 100) / 100.0;

            double protection = ignoreProtection ? 0 : GetTotalProtection() * blockPercent;

            double finalDamage = DamageCalculator.CalculateDamage(attackDamage, protection, damageMultiplier);

            TakeDamage(finalDamage);

            return true;
        }

        public bool UsePotion(HealPotion potion)
        {
            if (potion == null)
                throw new ArgumentNullException(nameof(potion));

            if (!IsAlive || CurrentHP >= MaxHP)
                return false;

            if (!Inventory.RemoveItem(potion))
                return false;

            potion.Use(this);

            return true;
        }
    }
}