using exam.Responses;
using exam.ViewModels;

namespace exam.Interfaces;

public interface IUserService
{
    Task<ServiceResponse<List<UserVm>>> GetAllUsersAsync();
    Task<ServiceResponse<UserVm>> GetUserByIdAsync(string userId);
    Task<ServiceResponse<UserVm>> AddUserAsync(UserVm user);
    Task<ServiceResponse<UserVm>> UpdateUserAsync(UserVm user);
    Task<ServiceResponse<UserVm>> DeleteUserAsync(UserVm user);
}