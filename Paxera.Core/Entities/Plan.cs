namespace Paxera.Core.Entities;

public class Plan
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public int TotalCount { get; set; }
    public int UsedCount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public int GraceCount { get; set; }
    public int UsedGraceCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation property
    public Customer Customer { get; set; } = null!;

    // Business logic methods
    public bool IsExpired => DateTime.UtcNow > ExpirationDate;
    
    public bool IsInGracePeriod => IsExpired && HasGraceRemaining;
    
    public bool HasGraceRemaining => GraceCount > UsedGraceCount;
    
    public int RemainingCount => Math.Max(0, TotalCount - UsedCount);
    
    public int RemainingGraceCount => Math.Max(0, GraceCount - UsedGraceCount);
    
    public bool IsOverused => IsExpired && !HasGraceRemaining;

    public UsageResult TryUseCount(int requestedCount)
    {
        if (requestedCount <= 0)
            return new UsageResult { Success = false, Message = "Usage count must be positive" };

        if (!IsExpired)
        {
            // Before expiry: use from TotalCount
            if (RemainingCount >= requestedCount)
            {
                UsedCount += requestedCount;
                UpdatedAt = DateTime.UtcNow;
                return new UsageResult 
                { 
                    Success = true, 
                    Message = "Usage applied successfully",
                    RemainingCount = RemainingCount,
                    RemainingGraceCount = RemainingGraceCount
                };
            }
            else
            {
                return new UsageResult 
                { 
                    Success = false, 
                    Message = $"Insufficient usage count. Requested: {requestedCount}, Available: {RemainingCount}",
                    RemainingCount = RemainingCount,
                    RemainingGraceCount = RemainingGraceCount
                };
            }
        }
        else
        {
            // After expiry: use from GraceCount
            if (RemainingGraceCount >= requestedCount)
            {
                UsedGraceCount += requestedCount;
                UpdatedAt = DateTime.UtcNow;
                return new UsageResult 
                { 
                    Success = true, 
                    Message = "Usage applied from grace period",
                    RemainingCount = RemainingCount,
                    RemainingGraceCount = RemainingGraceCount
                };
            }
            else
            {
                return new UsageResult 
                { 
                    Success = false, 
                    Message = $"Plan expired and insufficient grace count. Requested: {requestedCount}, Available: {RemainingGraceCount}",
                    RemainingCount = RemainingCount,
                    RemainingGraceCount = RemainingGraceCount
                };
            }
        }
    }
}

public class UsageResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int RemainingCount { get; set; }
    public int RemainingGraceCount { get; set; }
}
