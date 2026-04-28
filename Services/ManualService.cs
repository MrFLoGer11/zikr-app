using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace Zikr2.Services
{
    public static class ManualService
    {
        public static async Task<string> GenerateManualDoc(string userRole, string userName)
        {
            try
            {
                var sb = new StringBuilder();

                sb.AppendLine("╔════════════════════════════════════════════════════════════════════════════════════════╗");
                sb.AppendLine("║                                                                                        ║");
                sb.AppendLine("║                               ПОТОК ИСПРАВЛЕНИЙ                                         ║");
                sb.AppendLine("║                            РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ                                    ║");
                sb.AppendLine("║                                                                                        ║");
                sb.AppendLine("╚════════════════════════════════════════════════════════════════════════════════════════╝");
                sb.AppendLine();
                sb.AppendLine($"  Пользователь: {userName}");
                sb.AppendLine($"  Роль: {userRole}");
                sb.AppendLine($"  Дата: {DateTime.Now:dd.MM.yyyy}");
                sb.AppendLine();
                sb.AppendLine("══════════════════════════════════════════════════════════════════════════════════════════");
                sb.AppendLine();

                if (userRole == "Администратор")
                {
                    sb.AppendLine();
                    sb.AppendLine("  👑 ПАНЕЛЬ АДМИНИСТРАТОРА");
                    sb.AppendLine("  ═══════════════════════════════════════════════════════════════════════════════════");
                    sb.AppendLine("  Добро пожаловать в панель управления системой!");
                    sb.AppendLine();
                    sb.AppendLine("  👥 УПРАВЛЕНИЕ ПОЛЬЗОВАТЕЛЯМИ");
                    sb.AppendLine("  ─────────────────────────────────────────────────────────────────────────────────");
                    sb.AppendLine("    • Добавление новых пользователей");
                    sb.AppendLine("    • Редактирование ролей (Админ/Мастер/Слесарь)");
                    sb.AppendLine("    • Блокировка/разблокировка учетных записей");
                    sb.AppendLine();
                    sb.AppendLine("  📊 СТАТИСТИКА И ОТЧЕТЫ");
                    sb.AppendLine("  ─────────────────────────────────────────────────────────────────────────────────");
                    sb.AppendLine("    • Просмотр дашборда с ключевыми показателями");
                    sb.AppendLine("    • Формирование отчетов за любой период");
                    sb.AppendLine("    • Топ сотрудников по выполненным заявкам");
                    sb.AppendLine();
                    sb.AppendLine("  ❓ ОБРАЩЕНИЯ");
                    sb.AppendLine("  ─────────────────────────────────────────────────────────────────────────────────");
                    sb.AppendLine("    • Просмотр обращений сотрудников");
                    sb.AppendLine("    • Ответы на обращения");
                }
                else if (userRole == "Мастер")
                {
                    sb.AppendLine();
                    sb.AppendLine("  🔧 РАБОТА МАСТЕРА");
                    sb.AppendLine("  ═══════════════════════════════════════════════════════════════════════════════════");
                    sb.AppendLine("  Вы отвечаете за распределение и выполнение заявок.");
                    sb.AppendLine();
                    sb.AppendLine("  📋 УПРАВЛЕНИЕ ЗАЯВКАМИ");
                    sb.AppendLine("  ─────────────────────────────────────────────────────────────────────────────────");
                    sb.AppendLine("    • Просмотр всех заявок");
                    sb.AppendLine("    • Фильтрация по статусу (Все/Мои/В ожидании/В работе/Выполнено/Отменено)");
                    sb.AppendLine("    • Взятие заявок в работу");
                    sb.AppendLine("    • Завершение заявок с описанием решения");
                    sb.AppendLine();
                    sb.AppendLine("  📊 ЭФФЕКТИВНОСТЬ ЦЕХА");
                    sb.AppendLine("  ─────────────────────────────────────────────────────────────────────────────────");
                    sb.AppendLine("    • Отслеживание процента выполненных заявок");
                    sb.AppendLine();
                    sb.AppendLine("  💬 СООБЩЕНИЯ И ОБРАЩЕНИЯ");
                    sb.AppendLine("  ─────────────────────────────────────────────────────────────────────────────────");
                    sb.AppendLine("    • Общение с администратором и слесарями");
                    sb.AppendLine("    • Отправка обращений при возникновении вопросов");
                }
                else
                {
                    sb.AppendLine();
                    sb.AppendLine("  👷 РАБОТА СОТРУДНИКА");
                    sb.AppendLine("  ═══════════════════════════════════════════════════════════════════════════════════");
                    sb.AppendLine("  Вы создаете заявки на ремонт и отслеживаете их выполнение.");
                    sb.AppendLine();
                    sb.AppendLine("  ➕ СОЗДАНИЕ ЗАЯВКИ");
                    sb.AppendLine("  ─────────────────────────────────────────────────────────────────────────────────");
                    sb.AppendLine("    • Выбор оборудования из списка или ручной ввод");
                    sb.AppendLine("    • Указание цеха и места поломки");
                    sb.AppendLine("    • Выбор приоритета (Низкий/Средний/Высокий)");
                    sb.AppendLine("    • Описание проблемы");
                    sb.AppendLine();
                    sb.AppendLine("  📋 МОИ ЗАЯВКИ");
                    sb.AppendLine("  ─────────────────────────────────────────────────────────────────────────────────");
                    sb.AppendLine("    • Отслеживание статуса своих заявок");
                    sb.AppendLine("    • История выполненных заявок");
                    sb.AppendLine();
                    sb.AppendLine("  💬 ОБРАЩЕНИЯ");
                    sb.AppendLine("  ─────────────────────────────────────────────────────────────────────────────────");
                    sb.AppendLine("    • Отправка вопросов администратору");
                }

                sb.AppendLine();
                sb.AppendLine("══════════════════════════════════════════════════════════════════════════════════════════");
                sb.AppendLine("  Система управления заявками 'Поток исправлений'");
                sb.AppendLine("  По всем вопросам: служба КИПиА ООО 'ЭФКО'");
                sb.AppendLine("══════════════════════════════════════════════════════════════════════════════════════════");

                string fileName = $"Manual_{userName}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string filePath = Path.Combine(FileSystem.CacheDirectory, fileName);
                await File.WriteAllTextAsync(filePath, sb.ToString(), Encoding.UTF8);
                return filePath;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
                return string.Empty;
            }
        }

        public static async Task ShareManual(string filePath, Page currentPage)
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
                    Title = "Руководство пользователя",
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