namespace exam.ViewModels;

public class CreateReservationVm
{
    public List<SpaceVm> Spaces { get; set; }
    public List<UserVm> Users { get; set; }
    public ReservationVm Reservation { get; set; }
}