namespace Paxera.Application.DTOs;

public class UsageReportResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int Remaining { get; set; }
    public int GraceRemaining { get; set; }
    public bool IsExpired { get; set; }
    public bool InGracePeriod { get; set; }
    public bool IsOverused { get; set; }
}
