using System;

namespace Zikr2.Models
{
    public enum RequestStatus
    {
        Ожидание,
        ВРаботе,
        Готово,
        Отменено
    }

    public enum PriorityLevel
    {
        Низкий,
        Средний,
        Высокий
    }

    public class WorkRequest
    {
        public int Id { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public string EquipmentNumber { get; set; } = string.Empty;
        public string ProblemDescription { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Workshop { get; set; } = string.Empty;
        public bool IsCustomWorkshop { get; set; }
        public PriorityLevel Priority { get; set; }
        public RequestStatus Status { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string AssignedTo { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public string Solution { get; set; } = string.Empty;
        public string UsedParts { get; set; } = string.Empty;
        public string CompletionNote { get; set; } = string.Empty;

    }
}