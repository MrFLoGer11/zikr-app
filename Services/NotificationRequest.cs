namespace Zikr2.Services
{
    internal class NotificationRequest
    {
        public int NotificationId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int BadgeNumber { get; set; }
        public object Schedule { get; set; }
    }
}