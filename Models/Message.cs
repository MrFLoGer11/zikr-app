using System;

namespace Zikr2.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string FromUser { get; set; } = string.Empty;
        public string ToUser { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime SentDate { get; set; }
        public bool IsRead { get; set; }
        public bool IsUrgent { get; set; }
    }
}