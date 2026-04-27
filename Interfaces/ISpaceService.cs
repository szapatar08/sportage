using exam.Responses;
using exam.ViewModels;

namespace exam.Interfaces;

public interface ISpaceService
{
    Task<ServiceResponse<List<SpaceVm>>> GetAllSpacesAsync();
    Task<ServiceResponse<SpaceVm>> GetSpaceByIdAsync(int id);
    Task<ServiceResponse<SpaceVm>> AddSpaceAsync(SpaceVm space);
    Task<ServiceResponse<SpaceVm>> UpdateSpaceAsync(SpaceVm space);
    Task<ServiceResponse<SpaceVm>> DeleteSpaceAsync(int id);
}