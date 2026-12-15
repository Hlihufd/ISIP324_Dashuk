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

        public bool IsBattleOver => !_player.IsAlive || !_enemies.Any(enemy => enemy.IsAlive);

        public BattleResult Result => !_player.IsAlive ? BattleResult.PlayerLost : !_enemies.Any(enemy => enemy.IsAlive)
                    ? BattleResult.PlayerWon : BattleResult.InProgress;

        public IReadOnlyList<Enemy> AliveEnemies =>
            _enemies
                .Where(enemy => enemy.IsAlive)
                .ToList()
                .AsReadOnly();

        public BattleSystem(Player player, List<Enemy> enemies)
        {
            if (player == null)
                throw new ArgumentNullException(nameof(player));

            if (enemies == null)
                throw new ArgumentNullException(nameof(enemies));

            if (enemies.Any(enemy => enemy == null))
                throw new ArgumentException("Список не должен содержать null",nameof(enemies));

            if (enemies.Count < 1 || enemies.Count > 3)
                throw new ArgumentOutOfRangeException(nameof(enemies));

            _player = player;
            _enemies = new List<Enemy>(enemies);
        }

        public void PlayerAttack(Enemy target)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            if (IsBattleOver)
                return;

            if (!_enemies.Contains(target))
                throw new ArgumentException(
                    "Этот противник не участвует в текущем бою",
                    nameof(target)
                );

            if (!target.IsAlive)
                return;

            _player.PerformAttack(target);
        }

        public void EnemiesAttack()
        {
            if (IsBattleOver)
                return;

            foreach (Enemy enemy in _enemies)
            {
                if (!enemy.IsAlive)
                    continue;

                enemy.PerformAttack(_player);

                if (!_player.IsAlive)
                    break;
            }
        }

        public void ExecutePlayerAction(
            Enemy target = null,
            HealPotion potion = null)
        {
            if (IsBattleOver)
                return;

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
                        throw new ArgumentNullException(nameof(potion));

                    _player.UsePotion(potion);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(_player.CurrentAction)
                    );
            }
        }

        public void ExecuteTurn(
            Enemy target = null,
            HealPotion potion = null)
        {
            if (IsBattleOver)
                return;

            // Если игрок заморожен, он пропускает действие.
            if (!_player.ConsumeFreeze())
            {
                ExecutePlayerAction(target, potion);
            }

            // После действия игрока атакуют живые противники.
            if (!IsBattleOver)
            {
                EnemiesAttack();
            }
        }
    }
}