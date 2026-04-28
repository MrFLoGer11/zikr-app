using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using  Zikr2.Models;

namespace Zikr2.Services
{
    public static class StatisticsService
    {
        public static async Task<Dictionary<string, int>> GetBreakdownsByLocation(DateTime startDate, DateTime endDate)
        {
            var requests = await DataService.GetAllRequests();
            return requests
                .Where(r => r.CreatedDate.Date >= startDate.Date && r.CreatedDate.Date <= endDate.Date)
                .GroupBy(r => r.Location)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public static async Task<List<RepairStatistics>> GetEquipmentStatistics(DateTime startDate, DateTime endDate)
        {
            var requests = await DataService.GetAllRequests();
            var completedRequests = requests
                .Where(r => r.Status == RequestStatus.Готово &&
                           r.CreatedDate.Date >= startDate.Date &&
                           r.CreatedDate.Date <= endDate.Date &&
                           r.StartDate.HasValue &&
                           r.CompletionDate.HasValue)
                .ToList();

            var stats = new List<RepairStatistics>();

            var equipmentGroups = completedRequests.GroupBy(r => r.EquipmentName);
            foreach (var group in equipmentGroups)
            {
                var repairTimes = group
                    .Where(r => r.StartDate.HasValue && r.CompletionDate.HasValue)
                    .Select(r => (r.CompletionDate.Value - r.StartDate.Value).TotalMinutes)
                    .ToList();

                stats.Add(new RepairStatistics
                {
                    EquipmentName = group.Key,
                    BreakdownCount = group.Count(),
                    AverageRepairTimeMinutes = repairTimes.Any() ? repairTimes.Average() : 0,
                    Location = group.First().Location,
                    LastBreakdown = group.Max(r => r.CreatedDate)
                });
            }

            return stats.OrderByDescending(s => s.BreakdownCount).ToList();
        }

        public static async Task<double> GetAverageRepairTime(DateTime startDate, DateTime endDate)
        {
            var requests = await DataService.GetAllRequests();
            var completedRequests = requests
                .Where(r => r.Status == RequestStatus.Готово &&
                           r.CreatedDate.Date >= startDate.Date &&
                           r.CreatedDate.Date <= endDate.Date &&
                           r.StartDate.HasValue &&
                           r.CompletionDate.HasValue)
                .ToList();

            if (!completedRequests.Any())
                return 0;

            return completedRequests
                .Average(r => (r.CompletionDate.Value - r.StartDate.Value).TotalMinutes);
        }

        public static async Task<DashboardStats> GetDashboardStats()
        {
            var requests = await DataService.GetAllRequests();
            var now = DateTime.Now;
            var weekAgo = now.AddDays(-7);
            var monthAgo = now.AddMonths(-1);
            var yearAgo = now.AddYears(-1);

            return new DashboardStats
            {
                TotalRequests = requests.Count,
                PendingRequests = requests.Count(r => r.Status == RequestStatus.Ожидание),
                InProgressRequests = requests.Count(r => r.Status == RequestStatus.ВРаботе),
                CompletedRequests = requests.Count(r => r.Status == RequestStatus.Готово),
                WeeklyBreakdowns = requests.Count(r => r.CreatedDate >= weekAgo),
                MonthlyBreakdowns = requests.Count(r => r.CreatedDate >= monthAgo),
                YearlyBreakdowns = requests.Count(r => r.CreatedDate >= yearAgo),
                AverageWeeklyRepairTime = await GetAverageRepairTime(weekAgo, now),
                AverageMonthlyRepairTime = await GetAverageRepairTime(monthAgo, now),
                AverageYearlyRepairTime = await GetAverageRepairTime(yearAgo, now),
                MostFaultyLocation = GetMostFaultyLocation(requests),
                MostFaultyEquipment = GetMostFaultyEquipment(requests)
            };
        }

        private static string GetMostFaultyLocation(List<WorkRequest> requests)
        {
            return requests
                .GroupBy(r => r.Location)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key ?? "Нет данных";
        }

        private static string GetMostFaultyEquipment(List<WorkRequest> requests)
        {
            return requests
                .GroupBy(r => r.EquipmentName)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key ?? "Нет данных";
        }
    }

    public class DashboardStats
    {
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int InProgressRequests { get; set; }
        public int CompletedRequests { get; set; }
        public int CriticalRequests { get; set; }
        public int WeeklyBreakdowns { get; set; }
        public int MonthlyBreakdowns { get; set; }
        public int YearlyBreakdowns { get; set; }
        public double AverageWeeklyRepairTime { get; set; }
        public double AverageMonthlyRepairTime { get; set; }
        public double AverageYearlyRepairTime { get; set; }
        public string MostFaultyLocation { get; set; } = string.Empty;
        public string MostFaultyEquipment { get; set; } = string.Empty;
    }
}