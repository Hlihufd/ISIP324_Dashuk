
using RoguelikeWPF.Models;
using RoguelikeWPF.Models.Enums;
using System;
using System.Collections.Generic;

namespace RoguelikeWPF.Services
{
    internal class GameEvent
    {
        private readonly List<Enemy> _enemies;

        public GameEventType Type { get; }

        public Item Item { get; }

        public IReadOnlyList<Enemy> Enemies => _enemies.AsReadOnly();


        public string Description
        {
            get
            {
                switch (Type)
                {
                    case GameEventType.Battle:
                        return "Встреча с противниками";

                    case GameEventType.Chest:
                        return "Найден сундук";

                    case GameEventType.BossBattle:
                        return "Встреча с боссом";

                    default:
                        return "Неизвестное событие";
                }
            }
        }


        public GameEvent(GameEventType type, List<Enemy> enemies = null, Item item = null)
        {
            if (!Enum.IsDefined(typeof(GameEventType), type))
            {
                throw new ArgumentOutOfRangeException(nameof(type), "Неизвестный тип события.");
            }

            _enemies = enemies == null ? new List<Enemy>() : new List<Enemy>(enemies);

            if (_enemies.Exists(enemy => enemy == null))
            {
                throw new ArgumentException("Список противников содержит null.", nameof(enemies));
            }

            Type = type;
            Item = item;

            ValidateEvent();
        }


        private void ValidateEvent()
        {
            switch (Type)
            {
                case GameEventType.Chest:

                    if (Item == null)
                    {
                        throw new ArgumentNullException(nameof(Item), "Сундук должен содержать предмет.");
                    }

                    if (_enemies.Count > 0)
                    {
                        throw new ArgumentException("Событие сундука не должно содержать противников.");
                    }

                    break;


                case GameEventType.Battle:

                    if (_enemies.Count < 1 || _enemies.Count > 3)
                    {
                        throw new ArgumentException("Обычный бой должен содержать от 1 до 3 противников.");
                    }

                    if (Item != null)
                    {
                        throw new ArgumentException("Событие боя не должно содержать предмет.");
                    }

                    if (_enemies.Exists(enemy => enemy.IsBoss))
                    {
                        throw new ArgumentException("Обычный бой не должен содержать боссов.");
                    }

                    break;


                case GameEventType.BossBattle:

                    if (_enemies.Count != 1 || !_enemies[0].IsBoss)
                    {
                        throw new ArgumentException("Событие босса должно содержать ровно одного босса.");
                    }

                    if (Item != null)
                    {
                        throw new ArgumentException("Событие босса не должно содержать предмет.");
                    }

                    break;
            }
        }
    }
}
