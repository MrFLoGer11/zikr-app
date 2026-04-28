using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Zikr2.Services;
using Zikr2.Models;

namespace Zikr2.Services
{
    public static class TicketService
    {
        private static List<Ticket> _tickets = new List<Ticket>();
        private static int _nextId = 1;
        private static bool _isLoaded = false;

        private static async Task EnsureLoaded()
        {
            if (!_isLoaded)
            {
                _tickets = await DatabaseService.LoadTicketsAsync();
                if (_tickets.Any())
                    _nextId = _tickets.Max(t => t.Id) + 1;
                _isLoaded = true;
            }
        }

        public static async Task<int> CreateTicket(string fromUser, string fromUserName, string subject, string firstMessage)
        {
            await EnsureLoaded();
            var ticket = new Ticket
            {
                Id = _nextId++,
                FromUser = fromUser,
                FromUserName = fromUserName,
                Subject = subject,
                CreatedDate = DateTime.Now,
                Status = TicketStatus.Открыто,
                Messages = new List<TicketMessage>
                {
                    new TicketMessage
                    {
                        Id = 1,
                        FromUser = fromUser,
                        Message = firstMessage,
                        SentDate = DateTime.Now,
                        IsFromAdmin = false
                    }
                }
            };
            _tickets.Add(ticket);
            await DatabaseService.SaveTicketsAsync(_tickets);

            await NotificationHelper.SendNewTicketNotification(fromUserName, subject);

            var notification = new Message
            {
                FromUser = fromUser,
                ToUser = "admin",
                Subject = $"❓ НОВОЕ ОБРАЩЕНИЕ: {subject}",
                Content = $"От: {fromUserName}\n\n{firstMessage}",
                SentDate = DateTime.Now,
                IsRead = false,
                IsUrgent = true
            };
            await MessageService.SendMessage(notification);

            return ticket.Id;
        }

        public static async Task AddMessage(int ticketId, string fromUser, string message, bool isFromAdmin)
        {
            await EnsureLoaded();
            var ticket = _tickets.FirstOrDefault(t => t.Id == ticketId);
            if (ticket != null)
            {
                var nextMsgId = ticket.Messages.Any() ? ticket.Messages.Max(m => m.Id) + 1 : 1;
                ticket.Messages.Add(new TicketMessage
                {
                    Id = nextMsgId,
                    FromUser = fromUser,
                    Message = message,
                    SentDate = DateTime.Now,
                    IsFromAdmin = isFromAdmin
                });

                if (isFromAdmin)
                {
                    ticket.Status = TicketStatus.В_работе;
                    await NotificationHelper.SendNewMessageNotification("Администратор", ticket.Subject);
                    var notification = new Message
                    {
                        FromUser = "admin",
                        ToUser = ticket.FromUser,
                        Subject = $"✅ Ответ на обращение: {ticket.Subject}",
                        Content = $"Администратор ответил:\n\n{message}",
                        SentDate = DateTime.Now,
                        IsRead = false,
                        IsUrgent = true
                    };
                    await MessageService.SendMessage(notification);
                }
                else
                {
                    if (ticket.Status == TicketStatus.В_работе)
                        ticket.Status = TicketStatus.Открыто;

                    if (ticket.Status == TicketStatus.Открыто)
                    {
                        await NotificationHelper.SendNewTicketNotification(ticket.FromUserName, ticket.Subject);
                        var notification = new Message
                        {
                            FromUser = ticket.FromUser,
                            ToUser = "admin",
                            Subject = $"💬 Продолжение обращения: {ticket.Subject}",
                            Content = $"{ticket.FromUserName} написал:\n\n{message}",
                            SentDate = DateTime.Now,
                            IsRead = false,
                            IsUrgent = true
                        };
                        await MessageService.SendMessage(notification);
                    }
                }

                await DatabaseService.SaveTicketsAsync(_tickets);
            }
        }

        public static async Task CloseTicketByUser(int ticketId)
        {
            await EnsureLoaded();
            var ticket = _tickets.FirstOrDefault(t => t.Id == ticketId);
            if (ticket != null && ticket.Status == TicketStatus.В_работе)
            {
                ticket.Status = TicketStatus.Закрыто;
                await DatabaseService.SaveTicketsAsync(_tickets);

                var notification = new Message
                {
                    FromUser = ticket.FromUser,
                    ToUser = "admin",
                    Subject = $"✅ Обращение закрыто: {ticket.Subject}",
                    Content = $"Пользователь {ticket.FromUserName} подтвердил, что вопрос решён.",
                    SentDate = DateTime.Now,
                    IsRead = false,
                    IsUrgent = false
                };
                await MessageService.SendMessage(notification);
            }
        }

        public static async Task<List<Ticket>> GetUserTickets(string userLogin)
        {
            await EnsureLoaded();
            return _tickets.Where(t => t.FromUser == userLogin).OrderByDescending(t => t.CreatedDate).ToList();
        }

        public static async Task<List<Ticket>> GetAllActiveTickets()
        {
            await EnsureLoaded();
            return _tickets.Where(t => t.Status != TicketStatus.Архив).OrderByDescending(t => t.CreatedDate).ToList();
        }

        public static async Task<Ticket?> GetTicketById(int id)
        {
            await EnsureLoaded();
            return _tickets.FirstOrDefault(t => t.Id == id);
        }

        public static async Task<int> GetNewTicketsCount()
        {
            await EnsureLoaded();
            return _tickets.Count(t => t.Status == TicketStatus.Открыто);
        }

        public static async Task DeleteTicketByAdmin(int ticketId)
        {
            await EnsureLoaded();
            var ticket = _tickets.FirstOrDefault(t => t.Id == ticketId);
            if (ticket != null)
            {
                ticket.Status = TicketStatus.Архив;
                await DatabaseService.SaveTicketsAsync(_tickets);
            }
        }
    }
}