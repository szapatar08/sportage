using exam.Models;

namespace exam.ViewModels;

public class SpaceVm
{
    public int? Id { get; set; }
    public string? Name { get; set; }
    public string? Type { get; set; }
    public int? Capacity { get; set; }

    public List<Reservation>? Reservations { get; set; }
}