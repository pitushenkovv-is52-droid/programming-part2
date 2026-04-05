using System;
using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementGUI.Models;

public class Residence
{
    public int Id { get; set; }

    [Required(ErrorMessage = "ID студента обов'язковий")]
    [Range(1, int.MaxValue, ErrorMessage = "Невірний ID студента")]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "ID кімнати обов'язковий")]
    [Range(1, int.MaxValue, ErrorMessage = "Невірний ID кімнати")]
    public int RoomId { get; set; }

    [Required(ErrorMessage = "Дата заселення обов'язкова")]
    public DateTime CheckInDate { get; set; }

    public DateTime? CheckOutDate { get; set; }

    public ResidenceStatus Status { get; set; }

    public override string ToString()
    {
        return $"Студент {StudentId} - Кімната {RoomId} ({CheckInDate:dd.MM.yyyy})";
    }
}

public enum ResidenceStatus
{
    Active,
    Completed,
    Cancelled
}
