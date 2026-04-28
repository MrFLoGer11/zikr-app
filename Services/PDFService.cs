using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Zikr2.Models;

namespace Zikr2.Services
{
    public static class PDFService
    {
        public static async Task<string> GenerateDOCXReport(List<WorkRequest> requests, string reportType, DateTime startDate, DateTime endDate)
        {
            try
            {
                string content = GenerateReportContent(requests, reportType, startDate, endDate);
                string fileName = $"Report_{reportType}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string filePath = Path.Combine(FileSystem.CacheDirectory, fileName);
                await File.WriteAllTextAsync(filePath, content, Encoding.UTF8);
                return filePath;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
                return string.Empty;
            }
        }

        public static async Task<string> GeneratePDFReport(List<WorkRequest> requests, string reportType, DateTime startDate, DateTime endDate)
        {
            return await GenerateDOCXReport(requests, reportType, startDate, endDate);
        }

        private static string GenerateReportContent(List<WorkRequest> requests, string reportType, DateTime startDate, DateTime endDate)
        {
            var sb = new StringBuilder();

            // Верхняя рамка
            sb.AppendLine("╔════════════════════════════════════════════════════════════════════════════════════════╗");
            sb.AppendLine("║                                                                                        ║");
            sb.AppendLine("║                               ПОТОК ИСПРАВЛЕНИЙ                                         ║");
            sb.AppendLine("║                            Служба КИПиА ООО 'ЭФКО'                                     ║");
            sb.AppendLine("║                                                                                        ║");
            sb.AppendLine("╚════════════════════════════════════════════════════════════════════════════════════════╝");
            sb.AppendLine();
            sb.AppendLine($"  Отчет: {reportType}");
            sb.AppendLine($"  Период: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}");
            sb.AppendLine($"  Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine();
            sb.AppendLine("══════════════════════════════════════════════════════════════════════════════════════════");
            sb.AppendLine();

            // Статистика
            var total = requests.Count;
            var completed = requests.Count(r => r.Status == RequestStatus.Готово);
            var inWork = requests.Count(r => r.Status == RequestStatus.ВРаботе);
            var pending = requests.Count(r => r.Status == RequestStatus.Ожидание);
            var cancelled = requests.Count(r => r.Status == RequestStatus.Отменено);
            var efficiency = total > 0 ? (int)((double)completed / total * 100) : 0;

            sb.AppendLine("  СТАТИСТИКА");
            sb.AppendLine("  ═══════════════════════════════════════════════════════════════════════════════════════");
            sb.AppendLine($"    Всего заявок:      {total,10}");
            sb.AppendLine($"    Выполнено:         {completed,10}");
            sb.AppendLine($"    В работе:          {inWork,10}");
            sb.AppendLine($"    Ожидает:           {pending,10}");
            sb.AppendLine($"    Отменено:          {cancelled,10}");
            sb.AppendLine($"    Эффективность:     {efficiency,10}%");
            sb.AppendLine();
            sb.AppendLine("══════════════════════════════════════════════════════════════════════════════════════════");
            sb.AppendLine();

            // Список заявок
            sb.AppendLine("  СПИСОК ЗАЯВОК");
            sb.AppendLine("  ═══════════════════════════════════════════════════════════════════════════════════════");
            sb.AppendLine();

            int counter = 1;
            foreach (var r in requests.OrderByDescending(x => x.CreatedDate))
            {
                string statusText = r.Status == RequestStatus.ВРаботе ? "В работе" : r.Status.ToString();

                sb.AppendLine($"  ┌────────────────────────────────────────────────────────────────────────────┐");
                sb.AppendLine($"  │ {counter,3}. {r.EquipmentName,-55} │");
                sb.AppendLine($"  ├────────────────────────────────────────────────────────────────────────────┤");
                sb.AppendLine($"  │   Дата:     {r.CreatedDate:dd.MM.yyyy HH:mm}                              │");
                sb.AppendLine($"  │   Место:    {r.Location,-55} │");
                sb.AppendLine($"  │   Цех:      {r.Workshop,-55} │");
                sb.AppendLine($"  │   Проблема: {Truncate(r.ProblemDescription, 50),-55} │");
                sb.AppendLine($"  │   Статус:   {statusText,-55} │");
                sb.AppendLine($"  │   Приоритет:{r.Priority,-55} │");

                if (!string.IsNullOrEmpty(r.Solution))
                    sb.AppendLine($"  │   Решение:  {Truncate(r.Solution, 50),-55} │");
                if (!string.IsNullOrEmpty(r.AssignedTo))
                    sb.AppendLine($"  │   Мастер:   {r.AssignedTo,-55} │");

                sb.AppendLine($"  └────────────────────────────────────────────────────────────────────────────┘");
                sb.AppendLine();
                counter++;
            }

            sb.AppendLine("══════════════════════════════════════════════════════════════════════════════════════════");
            sb.AppendLine();
            sb.AppendLine("  Отчет сформирован автоматически системой 'Поток исправлений'");
            sb.AppendLine("══════════════════════════════════════════════════════════════════════════════════════════");

            return sb.ToString();
        }

        private static string Truncate(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.Length <= maxLength ? text : text.Substring(0, maxLength - 3) + "...";
        }

        public static async Task ShareFile(string filePath, Page currentPage, string title)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    await currentPage.DisplayAlert("Ошибка", "Файл не найден", "OK");
                    return;
                }

                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = title,
                    File = new ShareFile(filePath, "text/plain")
                });
            }
            catch (Exception ex)
            {
                await currentPage.DisplayAlert("Ошибка", $"Не удалось отправить файл: {ex.Message}", "OK");
            }
        }
    }
}