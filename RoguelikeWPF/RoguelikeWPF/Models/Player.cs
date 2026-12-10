using RoguelikeWPF.Models.Enums;
using System;

namespace RoguelikeWPF.Models
{
    internal class Player : Entity
    {
        public Armor EquippedArmor { get; private set; }
        public Weapon EquippedWeapon { get; private set; }

        public PlayerAction CurrentAction { get; set; }

        public Player(
            string name,
            double currentHP,
            double maxHP,
            double basicAttack,
            double basicProtection)
            : base(name, currentHP, maxHP, basicAttack, basicProtection)
        {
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
