using exam.Models;
using exam.Responses;

namespace exam.Interfaces;

public interface IUserService
{
    Task<ServiceResponse<List<User>>> GetAllUsersAsync();
    Task<ServiceResponse<User>> GetUserByIdAsync(string userId);
    Task<ServiceResponse<User>> AddUserAsync(User user);
    Task<ServiceResponse<User>> UpdateUserAsync(User user);
    Task<ServiceResponse<User>> DeleteUserAsync(User user);
}