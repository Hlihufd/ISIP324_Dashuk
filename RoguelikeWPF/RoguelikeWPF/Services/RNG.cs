using System;
using System.Collections;
using System.Collections.Generic;

namespace RoguelikeWPF.Services
{
    internal class RNG
    {
        private readonly Random _random = new Random();
        public bool RollChance(double chance)
        {
            if(chance < 0 || chance > 100)
                throw new ArgumentOutOfRangeException(nameof(chance));
            return _random.NextDouble() * 100 < chance;
        }

        public int RandomRange(int min, int max)
        {
            if(min > max)
                throw new ArgumentOutOfRangeException(nameof(min));
            return _random.Next(min, max+1);
        }

        public T RandomChoice<T> (IList<T> items)
        {
            if(items == null) 
                throw new ArgumentNullException(nameof(items));
            if(items.Count == 0) 
                throw new ArgumentException(nameof(items));

            int index = _random.Next(items.Count);
            return items[index];
        }

        public void Shaffle<T>(IList<T> items)
        {
            if(items == null)
                throw new ArgumentNullException(nameof(items));
            if(items.Count < 1) 
                throw new ArgumentException(nameof(items));

            for(int i = items.Count - 1; i >= 0; i--)
            {
                int j = _random.Next(i + 1);
                (items[i], items[j]) = (items[j], items[i]);    
            }
        }
    }
}
