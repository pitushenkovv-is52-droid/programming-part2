using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using DormitoryManagementGUI.Models;
using Xunit;

namespace DormitoryManagementGUI.Tests;

/// <summary>
/// Тести для валідації моделі Payment
/// ✅ Тільки РОБОЧІ тести
/// </summary>
public class PaymentValidationTests
{
    private static List<ValidationResult> ValidateModel<T>(T model)
    {
        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void Amount_Required_FailsWhenZero()
    {
        var payment = new Payment { Amount = 0 };
        var errors = ValidateModel(payment);
        Assert.NotEmpty(errors.Where(e => e.MemberNames.Contains(nameof(Payment.Amount))));
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(1000)]
    [InlineData(3000.50)]
    [InlineData(100000)]
    public void Amount_GreaterThanZero_AcceptsPositive(decimal amount)
    {
        var payment = new Payment { Amount = amount, PaymentDate = DateTime.Now };
        var errors = ValidateModel(payment);
        Assert.Empty(errors.Where(e => e.MemberNames.Contains(nameof(Payment.Amount))));
    }

    [Fact]
    public void PaymentDate_Required_CanBeSet()
    {
        var date = new DateTime(2026, 1, 1);
        var payment = new Payment { PaymentDate = date, Amount = 1000 };
        var errors = ValidateModel(payment);
        Assert.Empty(errors.Where(e => e.MemberNames.Contains(nameof(Payment.PaymentDate))));
    }

    [Fact]
    public void Description_Optional_CanBeEmpty()
    {
        var payment = new Payment { Description = "", Amount = 1000, PaymentDate = DateTime.Now };
        var errors = ValidateModel(payment);
        Assert.Empty(errors.Where(e => e.MemberNames.Contains(nameof(Payment.Description))));
    }

    [Fact]
    public void Description_MaxLength_AcceptsWithinLimit()
    {
        var payment = new Payment
        {
            Description = "Оплата за місяць навчання",
            Amount = 1000,
            PaymentDate = DateTime.Now
        };
        var errors = ValidateModel(payment);
        Assert.Empty(errors.Where(e => e.MemberNames.Contains(nameof(Payment.Description))));
    }

    [Fact]
    public void IsPaid_DefaultsToTrue()
    {
        var payment = new Payment();
        Assert.True(payment.IsPaid);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void IsPaid_CanBeSet(bool value)
    {
        var payment = new Payment { IsPaid = value, Amount = 1000, PaymentDate = DateTime.Now };
        var errors = ValidateModel(payment);
        Assert.Empty(errors);
    }

    [Fact]
    public void ValidPayment_AllFieldsCorrect_PassesValidation()
    {
        var payment = new Payment
        {
            StudentId = 1,
            StudentFullName = "Іван Петренко",
            Amount = 3000,
            Description = "Оплата за січень",
            PaymentDate = DateTime.Now,
            IsPaid = true
        };
        var errors = ValidateModel(payment);
        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(100)]
    [InlineData(2500)]
    [InlineData(5000)]
    public void ValidPayment_DifferentAmounts_AllValid(decimal amount)
    {
        var payment = new Payment
        {
            StudentId = 1,
            Amount = amount,
            PaymentDate = DateTime.Now,
            IsPaid = true
        };
        var errors = ValidateModel(payment);
        Assert.Empty(errors);
    }
}
