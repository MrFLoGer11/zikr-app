using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Zikr2.Models;

namespace Zikr2.Services
{
    public static class MessageService
    {
        private static List<Message> _messages = new List<Message>();
        private static int _nextId = 1;
        private static bool _isLoaded = false;

        private static async Task EnsureLoaded()
        {
            if (!_isLoaded)
            {
                _messages = await DatabaseService.LoadMessagesAsync();
                if (_messages.Any())
                    _nextId = _messages.Max(m => m.Id) + 1;
                _isLoaded = true;
            }
        }

        public static async Task SendMessage(Message message)
        {
            await EnsureLoaded();
            message.Id = _nextId++;
            message.SentDate = DateTime.Now;
            message.IsRead = false;
            _messages.Add(message);
            await DatabaseService.SaveMessagesAsync(_messages);
        }

        public static async Task<List<Message>> GetInbox(string userLogin)
        {
            await EnsureLoaded();
            return _messages.Where(m => m.ToUser == userLogin).OrderByDescending(m => m.SentDate).ToList();
        }

        public static async Task<int> GetUnreadCount(string userLogin)
        {
            await EnsureLoaded();
            return _messages.Count(m => m.ToUser == userLogin && !m.IsRead);
        }

        public static async Task MarkAsRead(int messageId)
        {
            await EnsureLoaded();
            var message = _messages.FirstOrDefault(m => m.Id == messageId);
            if (message != null)
            {
                message.IsRead = true;
                await DatabaseService.SaveMessagesAsync(_messages);
            }
        }

        public static async Task DeleteMessage(int messageId)
        {
            await EnsureLoaded();
            var message = _messages.FirstOrDefault(m => m.Id == messageId);
            if (message != null)
            {
                _messages.Remove(message);
                await DatabaseService.SaveMessagesAsync(_messages);
            }
        }

        public static async Task UpdateMessage(Message updatedMessage)
        {
            await EnsureLoaded();
            var message = _messages.FirstOrDefault(m => m.Id == updatedMessage.Id);
            if (message != null)
            {
                var index = _messages.IndexOf(message);
                _messages[index] = updatedMessage;
                await DatabaseService.SaveMessagesAsync(_messages);
            }
        }
    }
}