using Microsoft.AspNetCore.Identity;

namespace exam.Models;

public class User : IdentityUser
{
    public List<Reservation>? Reservations { get; set; }
}