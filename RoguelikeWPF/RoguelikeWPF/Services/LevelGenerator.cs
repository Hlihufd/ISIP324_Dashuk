
using RoguelikeWPF.Models;
using System;
using System.Collections.Generic;

namespace RoguelikeWPF.Services
{
    internal class LevelGenerator
    {
        private readonly RNG _rng = new RNG();
        private readonly LootGenerator _lootGenerator = new LootGenerator();

        public GameEvent GenerateNextEvent(int turnNumber)
        {
            if (turnNumber <= 0)
                throw new ArgumentOutOfRangeException(nameof(turnNumber));

            // Каждый десятый игровой шаг — босс.
            if (turnNumber % 10 == 0)
                return GenerateBossEvent();

            // 45% вероятность найти сундук.
            if (_rng.RollChance(45))
            {
                Item item = _lootGenerator.GenerateRandomItem();

                return new GameEvent(
                    Models.Enums.GameEventType.Chest,
                    item: item);
            }

            return GenerateBattleEvent();
        }

        private GameEvent GenerateBattleEvent()
        {
            int roll = _rng.RandomRange(1, 100);

            int enemyCount;

            if (roll <= 60)
                enemyCount = 1;
            else if (roll <= 90)
                enemyCount = 2;
            else
                enemyCount = 3;

            List<Enemy> enemies = new List<Enemy>();

            for (int i = 0; i < enemyCount; i++)
            {
                int enemyType = _rng.RandomRange(0, 2);

                switch (enemyType)
                {
                    case 0:
                        enemies.Add(new Goblin());
                        break;

                    case 1:
                        enemies.Add(new Skeleton());
                        break;

                    case 2:
                        enemies.Add(new Mage());
                        break;

                    default:
                        throw new InvalidOperationException(
                            "Не удалось создать противника.");
                }
            }

            return new GameEvent(
                Models.Enums.GameEventType.Battle,
                enemies);
        }

        private GameEvent GenerateBossEvent()
        {
            List<Func<Enemy>> bosses = new List<Func<Enemy>>
            {
                () => new VvgBoss(),
                () => new KowalskyBoss(),
                () => new ArchmageCppBoss(),
                () => new PestovBoss()
            };

            Func<Enemy> bossFactory = _rng.RandomChoice(bosses);

            Enemy boss = bossFactory();

            List<Enemy> enemies = new List<Enemy>
            {
                boss
            };

            return new GameEvent(
                Models.Enums.GameEventType.BossBattle,
                enemies);
        }
    }
}
