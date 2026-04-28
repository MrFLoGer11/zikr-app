using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zikr2.Models
{
    public enum EquipmentType
    {
        Датчик_давления,
        Датчик_температуры,
        Датчик_уровня,
        Расходомер,
        Регулятор_температуры,
        Регулятор_давления,
        Задвижка_электрическая,
        Задвижка_пневматическая,
        Насос,
        Компрессор,
        Теплосчетчик,
        Газоанализатор,
        Сигнализатор_загазованности,
        Весы_платформенные,
        Весы_автомобильные,
        Весы_конвейерные,
        Термопреобразователь,
        Манометр,
        Тягомер,
        Напоромер,
        Дифманометр,
        Уровнемер,
        Сигнализатор_уровня,
        Плотномер,
        Влагомер,
        Кондуктометр,
        pH_метр,
        Хроматограф,
        Спектрофотометр,
        Концентратомер,
        Счетчик_газа,
        Счетчик_жидкости,
        Счетчик_пара,
        Преобразователь_частоты,
        Контроллер,
        Панель_оператора,
        Блок_питания,
        Клеммник,
        Кабель,
        Разъем,
        Предохранитель,
        Реле,
        Контактор,
        Автоматический_выключатель,
        Устройство_плавного_пуска,
        Источник_бесперебойного_питания
    }

    public static class EquipmentTypeExtensions
    {
        public static string GetDisplayName(this EquipmentType type)
        {
            return type.ToString().Replace('_', ' ');
        }

        public static List<string> GetAllDisplayNames()
        {
            var list = new List<string>();
            foreach (EquipmentType type in Enum.GetValues(typeof(EquipmentType)))
            {
                list.Add(type.GetDisplayName());
            }
            return list;
        }

        public static EquipmentType FromDisplayName(string displayName)
        {
            return (EquipmentType)Enum.Parse(typeof(EquipmentType), displayName.Replace(' ', '_'));
        }
    }

    public class RepairStatistics
    {
        public string EquipmentName { get; set; } = string.Empty;
        public int BreakdownCount { get; set; }
        public double AverageRepairTimeMinutes { get; set; }
        public string Location { get; set; } = string.Empty;
        public DateTime LastBreakdown { get; set; }
    }
}