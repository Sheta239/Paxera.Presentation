using Paxera.Core.Entities;
using Xunit;

namespace Paxera.Tests;

public class PlanTests
{
    [Fact]
    public void Plan_ShouldNotBeExpired_WhenCurrentDateIsBeforeExpirationDate()
    {
        // Arrange
        var plan = new Plan
        {
            ExpirationDate = DateTime.UtcNow.AddDays(10)
        };

        // Act & Assert
        Assert.False(plan.IsExpired);
    }

    [Fact]
    public void Plan_ShouldBeExpired_WhenCurrentDateIsAfterExpirationDate()
    {
        // Arrange
        var plan = new Plan
        {
            ExpirationDate = DateTime.UtcNow.AddDays(-1)
        };

        // Act & Assert
        Assert.True(plan.IsExpired);
    }

    [Fact]
    public void Plan_ShouldBeInGracePeriod_WhenExpiredAndHasGraceRemaining()
    {
        // Arrange
        var plan = new Plan
        {
            ExpirationDate = DateTime.UtcNow.AddDays(-1),
            GraceCount = 10,
            UsedGraceCount = 5
        };

        // Act & Assert
        Assert.True(plan.IsInGracePeriod);
    }

    [Fact]
    public void Plan_ShouldNotBeInGracePeriod_WhenNotExpired()
    {
        // Arrange
        var plan = new Plan
        {
            ExpirationDate = DateTime.UtcNow.AddDays(10),
            GraceCount = 10,
            UsedGraceCount = 0
        };

        // Act & Assert
        Assert.False(plan.IsInGracePeriod);
    }

    [Fact]
    public void Plan_ShouldBeOverused_WhenExpiredAndNoGraceRemaining()
    {
        // Arrange
        var plan = new Plan
        {
            ExpirationDate = DateTime.UtcNow.AddDays(-1),
            GraceCount = 10,
            UsedGraceCount = 10
        };

        // Act & Assert
        Assert.True(plan.IsOverused);
    }

    [Fact]
    public void TryUseCount_ShouldSucceed_WhenNotExpiredAndHasSufficientCount()
    {
        // Arrange
        var plan = new Plan
        {
            TotalCount = 100,
            UsedCount = 50,
            ExpirationDate = DateTime.UtcNow.AddDays(10),
            GraceCount = 10,
            UsedGraceCount = 0
        };

        // Act
        var result = plan.TryUseCount(25);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(75, plan.UsedCount);
        Assert.Equal(25, result.RemainingCount);
    }

    [Fact]
    public void TryUseCount_ShouldFail_WhenNotExpiredAndInsufficientCount()
    {
        // Arrange
        var plan = new Plan
        {
            TotalCount = 100,
            UsedCount = 90,
            ExpirationDate = DateTime.UtcNow.AddDays(10),
            GraceCount = 10,
            UsedGraceCount = 0
        };

        // Act
        var result = plan.TryUseCount(25);

        // Assert
        Assert.False(result.Success);
        Assert.Equal(90, plan.UsedCount); // Should not change
        Assert.Contains("Insufficient usage count", result.Message);
    }

    [Fact]
    public void TryUseCount_ShouldUseGraceCount_WhenExpiredAndHasGraceRemaining()
    {
        // Arrange
        var plan = new Plan
        {
            TotalCount = 100,
            UsedCount = 100,
            ExpirationDate = DateTime.UtcNow.AddDays(-1),
            GraceCount = 10,
            UsedGraceCount = 0
        };

        // Act
        var result = plan.TryUseCount(5);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(5, plan.UsedGraceCount);
        Assert.Equal(5, result.RemainingGraceCount);
        Assert.Contains("grace period", result.Message);
    }

    [Fact]
    public void TryUseCount_ShouldFail_WhenExpiredAndInsufficientGraceCount()
    {
        // Arrange
        var plan = new Plan
        {
            TotalCount = 100,
            UsedCount = 100,
            ExpirationDate = DateTime.UtcNow.AddDays(-1),
            GraceCount = 10,
            UsedGraceCount = 8
        };

        // Act
        var result = plan.TryUseCount(5);

        // Assert
        Assert.False(result.Success);
        Assert.Equal(8, plan.UsedGraceCount); // Should not change
        Assert.Contains("expired and insufficient grace count", result.Message);
    }

    [Fact]
    public void TryUseCount_ShouldFail_WhenUsageCountIsZeroOrNegative()
    {
        // Arrange
        var plan = new Plan
        {
            TotalCount = 100,
            UsedCount = 50,
            ExpirationDate = DateTime.UtcNow.AddDays(10)
        };

        // Act
        var result1 = plan.TryUseCount(0);
        var result2 = plan.TryUseCount(-5);

        // Assert
        Assert.False(result1.Success);
        Assert.False(result2.Success);
        Assert.Contains("must be positive", result1.Message);
        Assert.Contains("must be positive", result2.Message);
    }

    [Fact]
    public void RemainingCount_ShouldCalculateCorrectly()
    {
        // Arrange
        var plan = new Plan
        {
            TotalCount = 100,
            UsedCount = 75
        };

        // Act & Assert
        Assert.Equal(25, plan.RemainingCount);
    }

    [Fact]
    public void RemainingGraceCount_ShouldCalculateCorrectly()
    {
        // Arrange
        var plan = new Plan
        {
            GraceCount = 20,
            UsedGraceCount = 12
        };

        // Act & Assert
        Assert.Equal(8, plan.RemainingGraceCount);
    }
}
