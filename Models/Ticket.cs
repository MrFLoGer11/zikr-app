using System;
using System.Collections.Generic;

namespace Zikr2.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string FromUser { get; set; } = string.Empty;
        public string FromUserName { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public TicketStatus Status { get; set; }
        public List<TicketMessage> Messages { get; set; } = new List<TicketMessage>();
    }

    public class TicketMessage
    {
        public int Id { get; set; }
        public string FromUser { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime SentDate { get; set; }
        public bool IsFromAdmin { get; set; }
    }

    public enum TicketStatus
    {
        Открыто,
        В_работе,
        Закрыто,
        Архив
    }
}