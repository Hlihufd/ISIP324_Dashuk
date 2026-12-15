using System;
using System.Collections.ObjectModel;

namespace RoguelikeWPF.Services
{
    internal class EventLog
    {
        private const int MaxMessages = 50;

        private readonly ObservableCollection<string> _messages;

        public ReadOnlyObservableCollection<string> Messages { get; }

        public EventLog()
        {
            _messages = new ObservableCollection<string>();

            Messages = new ReadOnlyObservableCollection<string>(_messages);
        }

        public void Add(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                throw new ArgumentException("Сообщение не может быть пустым.", nameof(message));
            }

            _messages.Add(message);

            while (_messages.Count > MaxMessages)
            {
                _messages.RemoveAt(0);
            }
        }

        public void Clear()
        {
            _messages.Clear();
        }
    }
}
