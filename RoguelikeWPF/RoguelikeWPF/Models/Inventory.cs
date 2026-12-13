using System;
using System.Collections.Generic;

namespace RoguelikeWPF.Models
{
    internal class Inventory
    {
        private readonly List<Item> _items = new List<Item>();

        public void AddItem(Item item)
        {
            if(item == null) 
                throw new ArgumentNullException(nameof(item));
            
            _items.Add(item);
        }

        public bool RemoveItem(Item item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            return _items.Remove(item);
        }
         
        public IReadOnlyList<Item> Items => _items.AsReadOnly();

        public int Count => _items.Count;

        public Item FindItemByName(string name)
        {
            if(string.IsNullOrWhiteSpace(name)) 
                throw new ArgumentException("Название не может быть пустым", nameof(name));

            return _items.Find(item => item.Name == name);

        }
    }
}
