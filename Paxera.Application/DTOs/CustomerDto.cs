namespace Paxera.Application.DTOs;

public class CustomerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public PlanDto? Plan { get; set; }
    public DateTime CreatedAt { get; set; }
}
