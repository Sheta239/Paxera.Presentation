namespace Paxera.Application.DTOs;

public class PlanStatusResponse
{
    public bool IsExpired { get; set; }
    public bool InGracePeriod { get; set; }
    public int Remaining { get; set; }
    public int GraceRemaining { get; set; }
    public bool IsOverused { get; set; }
}
