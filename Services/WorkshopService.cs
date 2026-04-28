using System;
using System.Collections.Generic;
using System.Linq;
using  Zikr2.Models;

namespace Zikr2.Services
{
    public static class WorkshopService
    {
        private static List<Workshop> _workshops = new List<Workshop>
        {
            new Workshop { Id = 1, Name = "Цех-1", Code = "W01" },
            new Workshop { Id = 2, Name = "Цех-2", Code = "W02" },
            new Workshop { Id = 3, Name = "Цех-3", Code = "W03" },
            new Workshop { Id = 4, Name = "Цех-4", Code = "W04" }
        };

        public static List<string> GetAllWorkshopNames()
        {
            return _workshops.Select(w => w.Name).ToList();
        }

        // ИСПРАВЛЕНО: убрали параметры дат
        public static Dictionary<string, int> GetBreakdownsByWorkshop(List<WorkRequest> requests)
        {
            if (requests == null || !requests.Any())
                return new Dictionary<string, int>();

            return requests
                .Where(r => r.Status == RequestStatus.Готово)
                .GroupBy(r => string.IsNullOrEmpty(r.Workshop) ? "Цех-1" : r.Workshop)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}