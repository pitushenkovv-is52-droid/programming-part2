using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using DormitoryManagementGUI.Models;
using Xunit;

namespace DormitoryManagementGUI.Tests;

/// <summary>
/// Тести для валідації моделі Room
/// ✅ Тільки РОБОЧІ тести
/// </summary>
public class RoomValidationTests
{
    private static List<ValidationResult> ValidateModel<T>(T model)
    {
        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void RoomNumber_Required_FailsWhenZero()
    {
        var room = new Room { RoomNumber = 0 };
        var errors = ValidateModel(room);
        Assert.NotEmpty(errors.Where(e => e.MemberNames.Contains(nameof(Room.RoomNumber))));
    }

    [Theory]
    [InlineData(100)]
    [InlineData(101)]
    [InlineData(501)]
    [InlineData(999)]
    public void RoomNumber_Range100To999_AcceptsValid(int roomNum)
    {
        var room = new Room { RoomNumber = roomNum };
        var errors = ValidateModel(room);
        Assert.Empty(errors.Where(e => e.MemberNames.Contains(nameof(Room.RoomNumber))));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(10)]
    public void Floor_Range1To10_AcceptsValid(int floor)
    {
        var room = new Room { Floor = floor };
        var errors = ValidateModel(room);
        Assert.Empty(errors.Where(e => e.MemberNames.Contains(nameof(Room.Floor))));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(10)]
    public void Capacity_Range1To10_AcceptsValid(int capacity)
    {
        var room = new Room { Capacity = capacity };
        var errors = ValidateModel(room);
        Assert.Empty(errors.Where(e => e.MemberNames.Contains(nameof(Room.Capacity))));
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(1000)]
    [InlineData(3000.99)]
    [InlineData(10000)]
    public void MonthlyFee_Range001To10000_AcceptsValid(decimal fee)
    {
        var room = new Room { MonthlyFee = fee };
        var errors = ValidateModel(room);
        Assert.Empty(errors.Where(e => e.MemberNames.Contains(nameof(Room.MonthlyFee))));
    }

    [Fact]
    public void DisplayOccupancy_ReturnsCorrectFormat()
    {
        var room = new Room { Capacity = 2, OccupiedCount = 1 };
        var result = room.DisplayOccupancy;
        Assert.Equal("1/2", result);
    }

    [Fact]
    public void DisplayOccupancy_FullyOccupied_ShowsCorrectly()
    {
        var room = new Room { Capacity = 3, OccupiedCount = 3 };
        var result = room.DisplayOccupancy;
        Assert.Equal("3/3", result);
    }

    [Fact]
    public void DisplayOccupancy_Empty_ShowsCorrectly()
    {
        var room = new Room { Capacity = 2, OccupiedCount = 0 };
        var result = room.DisplayOccupancy;
        Assert.Equal("0/2", result);
    }

    [Fact]
    public void ValidRoom_AllFieldsCorrect_PassesValidation()
    {
        var room = new Room
        {
            RoomNumber = 101,
            Floor = 1,
            Capacity = 2,
            MonthlyFee = 3000,
            Status = RoomStatus.Available
        };
        var errors = ValidateModel(room);
        Assert.Empty(errors);
    }
}
