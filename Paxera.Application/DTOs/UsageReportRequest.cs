namespace Paxera.Application.DTOs;

public class UsageReportRequest
{
    public Guid CustomerId { get; set; }
    public int UsageCount { get; set; }
}
