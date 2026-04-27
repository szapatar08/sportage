namespace exam.Models;

public class SportSpace
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Type { get; set; }
    public int Capacity { get; set; }

    public List<Reservation>? Reservations { get; set; }
}