using System;
using System.Collections.Generic;

namespace RoguelikeWPF.Services
{
    internal class RNG
    {
        private static readonly Random _random = new Random();
        private static readonly object _sync = new object();

        public bool RollChance(double chance)
        {
            if (double.IsNaN(chance) || double.IsInfinity(chance) || chance < 0 || chance > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(chance));
            }

            lock (_sync)
            {
                return _random.NextDouble() * 100 < chance;
            }
        }

        public int RandomRange(int min, int max)
        {
            if (min > max)
                throw new ArgumentOutOfRangeException(nameof(min));

            if (max == int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(max));

            lock (_sync)
            {
                return _random.Next(min, max + 1);
            }
        }

        public T RandomChoice<T>(IList<T> items)
        {
            if (items == null || items.Count == 0)
                throw new ArgumentException("Список пустой или не существует",nameof(items));

            int index;

            lock (_sync)
            {
                index = _random.Next(items.Count);
            }

            return items[index];
        }

        public void Shuffle<T>(IList<T> items)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            lock (_sync)
            {
                for (int i = items.Count - 1; i > 0; i--)
                {
                    int j = _random.Next(i + 1);

                    T temporary = items[i];
                    items[i] = items[j];
                    items[j] = temporary;
                }
            }
        }
    }
}