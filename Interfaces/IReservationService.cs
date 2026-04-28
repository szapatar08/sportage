using exam.Models;
using exam.Responses;
using exam.ViewModels;

namespace exam.Interfaces;

public interface IReservationService
{
    Task<ServiceResponse<List<ReservationVm>>> GetAllReservationsAsync();
    Task<ServiceResponse<ReservationVm>> GetReservationsById(int id);
    Task<ServiceResponse<ReservationVm>> CreateReservationAsync(ReservationVm reservation);
    Task<ServiceResponse<ReservationVm>> UpdateReservationAsync(ReservationVm reservation);
    Task<ServiceResponse<ReservationVm>> DeleteReservationAsync(int id);
}