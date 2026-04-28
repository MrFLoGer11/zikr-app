using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Zikr2.Models;

namespace Zikr2.Converters
{
    public class StatusColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is RequestStatus status)
            {
                return status switch
                {
                    RequestStatus.Ожидание => Color.FromArgb("#F39C12"),
                    RequestStatus.ВРаботе => Color.FromArgb("#3498DB"),
                    RequestStatus.Готово => Color.FromArgb("#2ECC71"),
                    RequestStatus.Отменено => Color.FromArgb("#E74C3C"),
                    _ => Color.FromArgb("#95A5A6")
                };
            }
            return Color.FromArgb("#95A5A6");
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    public class PriorityColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is PriorityLevel priority)
            {
                return priority switch
                {
                    PriorityLevel.Низкий => Color.FromArgb("#2ECC71"),
                    PriorityLevel.Средний => Color.FromArgb("#F39C12"),
                    PriorityLevel.Высокий => Color.FromArgb("#E74C3C"),
                    _ => Colors.Gray
                };
            }
            return Colors.Gray;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}