
using RoguelikeWPF.Models;
using RoguelikeWPF.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RoguelikeWPF.Services
{
    internal class BattleSystem
    {
        private readonly Player _player;
        private readonly List<Enemy> _enemies;

        public bool IsBattleOver
        {
            get
            {
                return !_player.IsAlive ||
                       !_enemies.Any(enemy => enemy.IsAlive);
            }
        }

        public BattleResult Result
        {
            get
            {
                if (!_player.IsAlive)
                    return BattleResult.PlayerLost;

                if (!_enemies.Any(enemy => enemy.IsAlive))
                    return BattleResult.PlayerWon;

                return BattleResult.InProgress;
            }
        }

        public IReadOnlyList<Enemy> AliveEnemies
        {
            get
            {
                return _enemies
                    .Where(enemy => enemy.IsAlive)
                    .ToList()
                    .AsReadOnly();
            }
        }

        public BattleSystem(Player player, List<Enemy> enemies)
        {
            if (player == null)
                throw new ArgumentNullException(nameof(player));

            if (enemies == null)
                throw new ArgumentNullException(nameof(enemies));

            if (enemies.Any(enemy => enemy == null))
            {
                throw new ArgumentException(
                    "Список не должен содержать null.",
                    nameof(enemies));
            }

            if (enemies.Count < 1 || enemies.Count > 3)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(enemies),
                    "В бою должно быть от одного до трёх противников.");
            }

            _player = player;
            _enemies = new List<Enemy>(enemies);
        }

        // Начинает действие игрока.
        // Возвращает false, если игрок заморожен или бой уже завершён.
        public bool BeginPlayerAction(
            Enemy target = null,
            HealPotion potion = null)
        {
            if (IsBattleOver)
                return false;

            // Замороженный игрок пропускает действие.
            if (_player.ConsumeFreeze())
                return false;

            ExecutePlayerAction(target, potion);

            return true;
        }

        private void ExecutePlayerAction(
            Enemy target,
            HealPotion potion)
        {
            switch (_player.CurrentAction)
            {
                case PlayerAction.Attack:
                    PlayerAttack(target);
                    break;

                case PlayerAction.Defend:
                    _player.StartDefending();
                    break;

                case PlayerAction.UseItem:
                    if (potion == null)
                    {
                        throw new ArgumentNullException(
                            nameof(potion));
                    }

                    if (!_player.UsePotion(potion))
                    {
                        throw new InvalidOperationException(
                            "Не удалось использовать зелье.");
                    }

                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(_player.CurrentAction));
            }
        }

        // Атака выбранного противника.
        public void PlayerAttack(Enemy target)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            if (IsBattleOver)
                return;

            ValidateEnemy(target);

            if (!target.IsAlive)
                return;

            _player.PerformAttack(target);
        }

        // Атака одного конкретного противника.
        // Вызывается после проигрывания его анимации атаки.
        public void ExecuteEnemyAttack(Enemy enemy)
        {
            if (enemy == null)
                throw new ArgumentNullException(nameof(enemy));

            if (IsBattleOver)
                return;

            ValidateEnemy(enemy);

            if (!enemy.IsAlive)
                return;

            enemy.PerformAttack(_player);
        }

        // Старый вариант полного хода без визуального разделения.
        public void ExecuteTurn(
            Enemy target = null,
            HealPotion potion = null)
        {
            if (IsBattleOver)
                return;

            BeginPlayerAction(target, potion);

            // Берём копию списка, чтобы безопасно проверять
            // состояние противников после каждой атаки.
            List<Enemy> enemies = new List<Enemy>(_enemies);

            foreach (Enemy enemy in enemies)
            {
                if (IsBattleOver)
                    break;

                if (!enemy.IsAlive)
                    continue;

                ExecuteEnemyAttack(enemy);
            }
        }

        private void ValidateEnemy(Enemy enemy)
        {
            if (!_enemies.Contains(enemy))
            {
                throw new ArgumentException("Этот противник не участвует в текущем бою.", nameof(enemy));
            }
        }
    }
}
