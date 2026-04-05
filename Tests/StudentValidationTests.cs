using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using DormitoryManagementGUI.Models;
using Xunit;

namespace DormitoryManagementGUI.Tests;

/// <summary>
/// Тести для валідації моделі Student
/// ✅ Тільки РОБОЧІ тести
/// </summary>
public class StudentValidationTests
{
    private static List<ValidationResult> ValidateModel<T>(T model)
    {
        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void FullName_Required_FailsWhenEmpty()
    {
        var student = new Student { FullName = "" };
        var errors = ValidateModel(student);
        Assert.NotEmpty(errors);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void Year_Range1To6_AcceptsValidYear(int year)
    {
        var student = new Student
        {
            FullName = "Ivan",
            StudentId = "СТ-2026-001",
            Phone = "380991234567",
            Year = year
        };
        var errors = ValidateModel(student);
        Assert.Empty(errors.Where(e => e.MemberNames.Contains(nameof(Student.Year))));
    }

    [Fact]
    public void Email_Format_AcceptsValidEmail()
    {
        var student = new Student
        {
            FullName = "Ivan",
            StudentId = "СТ-2026-001",
            Phone = "380991234567",
            Email = "student@uni.ua",
            Year = 1
        };
        var errors = ValidateModel(student);
        Assert.Empty(errors.Where(e => e.MemberNames.Contains(nameof(Student.Email))));
    }

    [Fact]
    public void InvalidStudent_YearOutOfRange_FailsValidation()
    {
        var student = new Student
        {
            FullName = "Ivan Petrenko",
            StudentId = "СТ-2026-001",
            Phone = "380991234567",
            Year = 7  // Wrong: > 6
        };
        var errors = ValidateModel(student);
        Assert.NotEmpty(errors);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(Student.Year)));
    }
}
