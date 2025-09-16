namespace Paxera.Application.DTOs;

public class PlanDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public int TotalCount { get; set; }
    public int UsedCount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public int GraceCount { get; set; }
    public int UsedGraceCount { get; set; }
    public bool IsExpired { get; set; }
    public bool InGracePeriod { get; set; }
    public int RemainingCount { get; set; }
    public int RemainingGraceCount { get; set; }
    public bool IsOverused { get; set; }
}
