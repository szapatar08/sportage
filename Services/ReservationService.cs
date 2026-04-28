using exam.Data;
using exam.Interfaces;
using exam.Models;
using exam.Responses;
using exam.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace exam.Services;

public class ReservationService : IReservationService
{
    private readonly ApplicationDbContext _context;
    public ReservationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResponse<List<ReservationVm>>> GetAllReservationsAsync()
    {
        try
        {
            var reservations = await _context.Reservations
                .Include(x => x.User)
                .Include(x => x.Space)
                .ToListAsync();
            List<ReservationVm> data = new List<ReservationVm>();

            foreach (var reservation in reservations)
            {
                data.Add(new ReservationVm()
                {
                    Id = reservation.Id,
                    Date = reservation.Date,
                    StartTime = reservation.StartTime,
                    EndTime = reservation.EndTime,
                    UserName = reservation.User?.UserName,
                    SpaceName = reservation.Space?.Name,
                });
            }

            return new ServiceResponse<List<ReservationVm>>().Ok(data, "Reservations successfully retrieved");
        }
        catch (Exception)
        {
            return new ServiceResponse<List<ReservationVm>>().Error("Error during getting all Reservations, please try again");
        }
    }
    
    public async Task<ServiceResponse<ReservationVm>> GetReservationsById(int id)
    {
        try
        {
            var reservation = await _context.Reservations
                .Include(x => x.User)
                .Include(x => x.Space)
                .FirstOrDefaultAsync(x => x.SpaceId == id);
            
            ReservationVm data = new ReservationVm()
            {
                Id = reservation.Id,
                Date = reservation.Date,
                StartTime = reservation.StartTime,
                EndTime = reservation.EndTime,
                UserName = reservation.User?.UserName,
                SpaceName = reservation.Space?.Name,
            };

            return new ServiceResponse<ReservationVm>().Ok(data, "Reservations successfully retrieved");
        }
        catch (Exception)
        {
            return new ServiceResponse<ReservationVm>().Error("Error during getting all Reservations, please try again");
        }
    }

    public async Task<ServiceResponse<List<ReservationVm>>> GetReservationsByUser(string userId)
    {
        try
        {
            var reservations = await _context.Reservations
                .Where(x => x.UserId == userId)
                .Include(x => x.User)
                .Include(x => x.Space)
                .ToListAsync();
            List<ReservationVm> data = new List<ReservationVm>();

            foreach (var reservation in reservations)
            {
                data.Add(new ReservationVm()
                {
                    Id = reservation.Id,
                    Date = reservation.Date,
                    StartTime = reservation.StartTime,
                    EndTime = reservation.EndTime,
                    UserName = reservation.User?.UserName,
                    SpaceName = reservation.Space?.Name,
                });
            }

            return new ServiceResponse<List<ReservationVm>>().Ok(data, "Reservations successfully retrieved");
        }
        catch (Exception)
        {
            return new ServiceResponse<List<ReservationVm>>().Error("Error during getting all Reservations, please try again");
        }
    }

    public async Task<ServiceResponse<List<ReservationVm>>> GetReservationsBySpace(int spaceId)
    {
        try
        {
            var reservations = await _context.Reservations
                .Where(x => x.SpaceId == spaceId)
                .Include(x => x.User)
                .Include(x => x.Space)
                .ToListAsync();
            List<ReservationVm> data = new List<ReservationVm>();

            foreach (var reservation in reservations)
            {
                data.Add(new ReservationVm()
                {
                    Id = reservation.Id,
                    Date = reservation.Date,
                    StartTime = reservation.StartTime,
                    EndTime = reservation.EndTime,
                    UserName = reservation.User?.UserName,
                    SpaceName = reservation.Space?.Name,
                });
            }

            return new ServiceResponse<List<ReservationVm>>().Ok(data, "Reservations successfully retrieved");
        }
        catch (Exception)
        {
            return new ServiceResponse<List<ReservationVm>>().Error("Error during getting all Reservations, please try again");
        }
    }

    public async Task<ServiceResponse<ReservationVm>> CreateReservationAsync(ReservationVm reservation)
    {
        try
        {
            var conflict = await _context.Reservations.AnyAsync(r =>
                r.SpaceId == reservation.SpaceId &&
                r.Date == reservation.Date &&
                r.StartTime < reservation.EndTime &&
                r.EndTime > reservation.StartTime
            );
            if (!conflict && reservation.StartTime < reservation.EndTime)
            {
                await _context.Reservations.AddAsync(new Reservation()
                {
                    UserId = reservation.UserId,
                    SpaceId = reservation.SpaceId.Value,
                    Date = reservation.Date.Value,
                    StartTime = reservation.StartTime.Value,
                    EndTime = reservation.EndTime.Value
                });
                var res = await _context.SaveChangesAsync();

                if (res > 0)
                {
                    return new ServiceResponse<ReservationVm>().Ok(reservation, "Reservations successfully created");
                }
            }

            return new ServiceResponse<ReservationVm>().Error("Error during adding Reservations");
        }
        catch (Exception)
        {
            return new ServiceResponse<ReservationVm>().Error("Error during adding Reservations");
        }
    }

    public async Task<ServiceResponse<ReservationVm>> UpdateReservationAsync(ReservationVm reservation)
    {
        try
        {
            var conflict = await _context.Reservations.AnyAsync(r =>
                r.Id != reservation.Id &&
                r.SpaceId == reservation.SpaceId &&
                r.Date == reservation.Date &&
                r.StartTime < reservation.EndTime &&
                r.EndTime > reservation.StartTime
            );
            if (!conflict && reservation.StartTime < reservation.EndTime)
            {
                
                var existing = await _context.Reservations
                    .FirstOrDefaultAsync(r => r.Id == reservation.Id);
                
                existing.SpaceId = reservation.SpaceId.Value;
                existing.Date = reservation.Date.Value;
                existing.StartTime = reservation.StartTime.Value;
                existing.EndTime = reservation.EndTime.Value;
                existing.UserId = reservation.UserId;

                var res = await _context.SaveChangesAsync();

                if (res > 0)
                {
                    return new ServiceResponse<ReservationVm>().Ok(reservation, "Reservations successfully updated");
                }
            }

            return new ServiceResponse<ReservationVm>().Error("Error during adding Reservations");
        }
        catch (Exception)
        {
            return new ServiceResponse<ReservationVm>().Error("Error during adding Reservations");
        }
    }

    public async Task<ServiceResponse<ReservationVm>> DeleteReservationAsync(int id)
    {
        try
        {
            var u = await _context.Reservations.FirstOrDefaultAsync(u => u.Id == id);
            if (u != null)
            {
                _context.Reservations.Remove(u);
                var res = await _context.SaveChangesAsync();
                if (res > 0)
                {
                    return new ServiceResponse<ReservationVm>().Ok(null, "Reservation successfully deleted");
                }
            }

            return new ServiceResponse<ReservationVm>().Error("Error during deleting Reservation");
        }
        catch (Exception)
        {
            return new ServiceResponse<ReservationVm>().Error("Error during deleting Reservation");
        }
    }
}