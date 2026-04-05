using System;
using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementGUI.Models;

public class Payment
{
    public int Id { get; set; }
    public int ResidenceId { get; set; }
    public int StudentId { get; set; } // Додаємо прямий зв'язок до студента
    public string StudentFullName { get; set; } = string.Empty; // Зберігаємо ім'я студента

    [Required(ErrorMessage = "Сума платежу обов'язкова")]
    [Range(0.01, 100000, ErrorMessage = "Сума має бути від 0.01 до 100000")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Дата платежу обов'язкова")]
    public DateTime PaymentDate { get; set; }

    public bool IsPaid { get; set; } = true; // true = оплачено, false = боржник

    [StringLength(500, ErrorMessage = "Опис не більше 500 символів")]
    public string Description { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"{Amount} грн - {PaymentDate:dd.MM.yyyy}";
    }
}

public enum PaymentMethod
{
    Cash,
    CreditCard,
    BankTransfer,
    MobilePayment
}
