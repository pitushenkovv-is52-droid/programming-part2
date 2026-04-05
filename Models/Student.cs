using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DormitoryManagementGUI.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "ПІБ студента обов'язковий")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "ПІБ має бути від 3 до 100 символів")]
    [RegularExpression(
        @"^[А-Яа-яїЇєЄґҐ\s]+$",
        ErrorMessage = "ПІБ: тільки букви та пробіли")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Номер студента обов'язковий")]
    public string StudentId { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Невірна адреса електронної пошти")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Телефон обов'язковий")]
    [RegularExpression(
        @"^\d{12}$",
        ErrorMessage = "Телефон повинен містити рівно 12 цифр")]
    public string Phone { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [StringLength(50, ErrorMessage = "Спеціальність не більше 50 символів")]
    public string Speciality { get; set; } = string.Empty;

    [Range(1, 6, ErrorMessage = "Рік навчання має бути від 1 до 6")]
    public int Year { get; set; }

    public int? RoomId { get; set; } // Привязка до кімнати

    // ✅ Кешована властивість RoomNumber для відображення (не зберігається у JSON)
    [JsonIgnore]
    public int? CachedRoomNumber { get; set; }

    public override string ToString()
    {
        return $"{FullName} ({StudentId})";
    }
}
