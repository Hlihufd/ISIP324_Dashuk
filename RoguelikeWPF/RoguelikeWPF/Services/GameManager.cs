using RoguelikeWPF.Models;
using RoguelikeWPF.Models.Enums;
using System;
using System.Collections.Generic;

namespace RoguelikeWPF.Services
{
    internal class GameManager
    {
        private readonly Player _player;
        private readonly LevelGenerator _levelGenerator;

        private BattleSystem _lastLoggedBattle;

        public Player Player => _player;

        public int TurnNumber { get; private set; }

        public bool IsGameOver => !_player.IsAlive;

        public BattleSystem CurrentBattle { get; private set; }

        public EventLog EventLog { get; }

        public GameManager(Player player)
            : this(player, new LevelGenerator())
        {
        }

        internal GameManager(
            Player player,
            LevelGenerator levelGenerator)
        {
            if (player == null)
                throw new ArgumentNullException(nameof(player));

            if (levelGenerator == null)
                throw new ArgumentNullException(nameof(levelGenerator));

            _player = player;
            _levelGenerator = levelGenerator;

            EventLog = new EventLog();
        }

        public GameEvent StartNextEvent()
        {
            if (IsGameOver)
            {
                throw new InvalidOperationException(
                    "Игра завершена: игрок погиб.");
            }

            if (CurrentBattle != null &&
                !CurrentBattle.IsBattleOver)
            {
                throw new InvalidOperationException(
                    "Сначала необходимо завершить текущее сражение.");
            }

            CurrentBattle = null;

            TurnNumber++;

            GameEvent gameEvent =
                _levelGenerator.GenerateNextEvent(TurnNumber);

            EventLog.Add(
                $"Ход {TurnNumber}: {gameEvent.Description}");

            switch (gameEvent.Type)
            {
                case GameEventType.Chest:

                    _player.Inventory.AddItem(gameEvent.Item);

                    EventLog.Add(
                        $"Получен предмет: {gameEvent.Item.Name}");

                    break;

                case GameEventType.Battle:

                    CurrentBattle = new BattleSystem(
                        _player,
                        new List<Enemy>(gameEvent.Enemies));

                    EventLog.Add("Началось сражение.");

                    break;

                case GameEventType.BossBattle:

                    CurrentBattle = new BattleSystem(
                        _player,
                        new List<Enemy>(gameEvent.Enemies));

                    EventLog.Add(
                        $"Появился босс: {gameEvent.Enemies[0].Name}");

                    break;

                default:

                    throw new ArgumentOutOfRangeException(
                        nameof(gameEvent.Type));
            }

            return gameEvent;
        }

        // Фаза игрока.
        public bool BeginBattleTurn(
            Enemy target = null,
            HealPotion potion = null)
        {
            EnsureBattleExists();

            return CurrentBattle.BeginPlayerAction(
                target,
                potion);
        }

        // Фаза конкретного врага.
        public void ExecuteEnemyAttack(Enemy enemy)
        {
            EnsureBattleExists();

            CurrentBattle.ExecuteEnemyAttack(enemy);
        }

        // Вызывается после завершения всех анимаций хода.
        public BattleResult CompleteBattleTurn()
        {
            EnsureBattleExists();

            RecordBattleResult();

            return CurrentBattle.Result;
        }

        // Совместимость со старым вызовом без анимаций.
        public void ExecuteBattleTurn(
            Enemy target = null,
            HealPotion potion = null)
        {
            EnsureBattleExists();

            CurrentBattle.ExecuteTurn(target, potion);

            RecordBattleResult();
        }

        private void RecordBattleResult()
        {
            if (CurrentBattle == null ||
                !CurrentBattle.IsBattleOver)
            {
                return;
            }

            if (_lastLoggedBattle == CurrentBattle)
                return;

            _lastLoggedBattle = CurrentBattle;

            if (CurrentBattle.Result == BattleResult.PlayerWon)
            {
                EventLog.Add("Все противники побеждены.");
            }
            else if (CurrentBattle.Result == BattleResult.PlayerLost)
            {
                EventLog.Add("Игрок погиб. Игра завершена.");
            }
        }

        private void EnsureBattleExists()
        {
            if (CurrentBattle == null)
            {
                throw new InvalidOperationException(
                    "Сейчас нет активного сражения.");
            }
        }
    }
}
