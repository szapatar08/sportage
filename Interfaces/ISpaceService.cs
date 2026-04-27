using exam.Models;
using exam.Responses;

namespace exam.Interfaces;

public interface ISpaceService
{
    Task<ServiceResponse<List<SportSpace>>> GetAllSpacesAsync();
    Task<ServiceResponse<SportSpace>> GetSpaceByIdAsync(string userId);
    Task<ServiceResponse<SportSpace>> AddSpaceAsync(SportSpace space);
    Task<ServiceResponse<SportSpace>> UpdateSpaceAsync(SportSpace space);
    Task<ServiceResponse<SportSpace>> DeleteSpaceAsync(SportSpace space);
}