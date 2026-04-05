using System;
using System.Globalization;
using Avalonia.Data.Converters;
using DormitoryManagementGUI.ViewModels;

namespace DormitoryManagementGUI.Converters;

public class RoomIdToNumberConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value == null || !(value is int roomId))
            return "Не заселено";

        // Отримуємо доступ до MainWindowViewModel через параметр
        if (parameter is MainWindowViewModel viewModel)
        {
            return viewModel.GetRoomNumberDisplay(roomId);
        }

        return $"Кімната #{roomId}";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
