
using RoguelikeWPF.Models.Enums;
using RoguelikeWPF.Services;
using System;

namespace RoguelikeWPF.Models
{
    internal class Player : Entity
    {
        public Armor EquippedArmor { get; private set; }
        public Weapon EquippedWeapon { get; private set; }
        public PlayerAction CurrentAction { get; set; }
        public Inventory Inventory { get; }
        public bool IsDefending { get; private set; }

        public Player(
            string name,
            double currentHP,
            double maxHP,
            double basicAttack,
            double basicProtection)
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

        public override double GetTotalAttack() =>
            BasicAttack + (EquippedWeapon?.AttackBonus ?? 0);

        public override double GetTotalProtection() =>
            BasicProtection + (EquippedArmor?.DefenseBonus ?? 0);

        public override void PerformAttack(Entity target)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            if (!IsAlive || !target.IsAlive)
                return;

            double damage = DamageCalculator.CalculateDamage(
                this,
                target,
                ignoreProtection: false
            );

            target.TakeDamage(damage);
        }

        public void StartDefending()
        {
            IsDefending = true;
        }
        public bool UsePotion(Potion potion)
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
