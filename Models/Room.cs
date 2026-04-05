using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace DormitoryManagementGUI.Models;

public partial class Room : ObservableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Номер кімнати обов'язковий")]
    [Range(100, 999, ErrorMessage = "Номер кімнати має бути від 100 до 999")]
    public int RoomNumber { get; set; }

    [Required(ErrorMessage = "Поверх обов'язковий")]
    [Range(1, 10, ErrorMessage = "Поверх має бути від 1 до 10")]
    public int Floor { get; set; }

    [Required(ErrorMessage = "Місткість обов'язкова")]
    [Range(1, 10, ErrorMessage = "Місткість має бути від 1 до 10 осіб")]
    public int Capacity { get; set; }

    [Required(ErrorMessage = "Місячна ціна обов'язкова")]
    [Range(0.01, 10000, ErrorMessage = "Ціна має бути від 0.01 до 10000")]
    public decimal MonthlyFee { get; set; }

    public RoomStatus Status { get; set; }

    // ✅ НЕ ЗБЕРІГАЄМО У JSON! Завжди обраховується з кількості студентів
    [JsonIgnore]
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayOccupancy))]
    private int occupiedCount = 0;

    // ✅ Обчислена властивість - оновляється при змінах OccupiedCount
    public string DisplayOccupancy => $"{OccupiedCount}/{Capacity}";

    public override string ToString()
    {
        return $"Кімната {RoomNumber} (Поверх {Floor})";
    }
}

public enum RoomStatus
{
    Available,
    Occupied,
    Maintenance,
    Reserved
}
