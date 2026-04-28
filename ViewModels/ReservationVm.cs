using exam.Models;

namespace exam.ViewModels;

public class ReservationVm
{
    public int? Id { get; set; }
    public string? UserId { get; set; }
    public User? User { get; set; }
    public string? UserName { get; set; }
    
    public int? SpaceId { get; set; }
    public SportSpace? Space { get; set; }
    public string? SpaceName { get; set; }
    public DateOnly? Date { get; set; }
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
}