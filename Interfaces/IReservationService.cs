using exam.Models;
using exam.Responses;

namespace exam.Interfaces;

public interface IReservationService
{
    Task<ServiceResponse<List<Reservation>>> GetAllReservationsAsync();
    Task<ServiceResponse<List<Reservation>>> GetReservationsByUser(string userId);
    Task<ServiceResponse<List<Reservation>>> GetReservationsBySpace(int spaceId);
    Task<ServiceResponse<Reservation>> CreateReservationAsync(Reservation reservation);
    Task<ServiceResponse<Reservation>> UpdateReservationAsync(Reservation reservation);
    Task<ServiceResponse<Reservation>> DeleteReservationAsync(Reservation reservation);
}