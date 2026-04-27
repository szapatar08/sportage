namespace exam.Models;

public class Reservation
{
    public int Id { get; set; }
    public required string UserId { get; set; }
    public User? User { get; set; }
    
    public int SpaceId { get; set; }
    public SportSpace? Space { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}