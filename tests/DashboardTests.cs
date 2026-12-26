using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using models.Dtos.TaskDtos;
using System.ComponentModel.DataAnnotations;
using WebApplication1.Controllers;
using WebApplication1.services;
using Xunit;

namespace HatchMate.Tests;

public class DashboardTests
{
    [Theory]
    [InlineData(0, 3)]
    [InlineData(1, 3)]
    [InlineData(2, 0)]
    public void StreakCountsConsecutiveUtcDaysUntilFirstGap(int daysAgo, int expected)
    {
        var today = new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc);
        var last = today.AddDays(-daysAgo);
        var days = new[] { last, last.AddDays(-1), last.AddDays(-2), last.AddDays(-4) };
        Assert.Equal(expected, UserService.CountStreak(days, today));
        Assert.Equal(0, UserService.CountStreak([], today));
    }

    [Fact]
    public void BlankEditIsRejected()
    {
        var edit = new EditGoalDto { Text = "  " };
        Assert.False(Validator.TryValidateObject(edit, new ValidationContext(edit), null, true));
    }

    [Fact]
    public async Task UnauthenticatedEditsCannotReachStorage()
    {
        var method = typeof(TaskController).GetMethod(nameof(TaskController.EditGoal))!;
        Assert.True(method.IsDefined(typeof(AuthorizeAttribute), true));
        var controller = new TaskController(null!)
        {
            ControllerContext = new ControllerContext { HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext() }
        };
        var result = await controller.EditGoal(Guid.NewGuid(), new EditGoalDto { Text = "Read" }, default);
        Assert.IsType<UnauthorizedResult>(result);
    }
}
