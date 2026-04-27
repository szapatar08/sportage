using exam.Data;
using exam.Interfaces;
using exam.Models;
using exam.Responses;
using exam.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace exam.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResponse<List<UserVm>>> GetAllUsersAsync()
    {
        try
        {
            var users = await _context.Users.ToListAsync();
            List<UserVm> data = new List<UserVm>();

            foreach (var user in users)
            {
                data.Add(new UserVm()
                {
                    Id = user.Id,
                    Email = user.Email,
                    Name = user.UserName,
                });
            }

            return new ServiceResponse<List<UserVm>>().Ok(data, "Users successfully retrieved");
        }
        catch (Exception)
        {
            return new ServiceResponse<List<UserVm>>().Error("Error during getting all users, please try again");
        }
    }

    public async Task<ServiceResponse<UserVm>> GetUserByIdAsync(string userId)
    {
        try
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            UserVm data = new UserVm()
            {
                Id = user?.Id,
                Email = user?.Email,
                Name = user?.UserName,
                PhoneNumber = user?.PhoneNumber
            };

            return new ServiceResponse<UserVm>().Ok(data, "User successfully retrieved");
        }
        catch (Exception)
        {
            return new ServiceResponse<UserVm>().Error("Error during getting user, please try again");
        }
    }

    public async Task<ServiceResponse<UserVm>> AddUserAsync(UserVm user)
    {
        try
        {
            var duplicate = await _context.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            if (duplicate == null)
            {
                await _context.Users.AddAsync(new User()
                    { Id = user.Id, UserName = user.Name, Email = user.Email, PhoneNumber = user.PhoneNumber });
                var res = await _context.SaveChangesAsync();
                if (res > 0)
                {
                    return new ServiceResponse<UserVm>().Ok(user, "User successfully added");
                }
            }

            return new ServiceResponse<UserVm>().Error("Error during adding user");
        }
        catch (Exception)
        {
            return new ServiceResponse<UserVm>().Error("Error during adding user");
        }
    }

    public async Task<ServiceResponse<UserVm>> UpdateUserAsync(UserVm user)
    {
        try
        {
            var u = await _context.Users.FirstOrDefaultAsync(e => e.Id == user.Id);
            if (u != null)
            {
                u.UserName = user.Name;
                u.Email = user.Email;
                u.PhoneNumber = user.PhoneNumber;
                var res = await _context.SaveChangesAsync();
                if (res > 0)
                {
                    return new ServiceResponse<UserVm>().Ok(user, "User successfully updated");
                }
            }

            return new ServiceResponse<UserVm>().Error("Error during updating user");
        }
        catch (Exception)
        {
            return new ServiceResponse<UserVm>().Error("Error during updating user");
        }
    }

    public async Task<ServiceResponse<UserVm>> DeleteUserAsync(UserVm user)
    {
        try
        {
            var u = await _context.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            if (u != null)
            {
                _context.Users.Remove(u);
                var res = await _context.SaveChangesAsync();
                if (res > 0)
                {
                    return new ServiceResponse<UserVm>().Ok(user, "User successfully deleted");
                }
            }

            return new ServiceResponse<UserVm>().Error("Error during deleting user");
        }
        catch (Exception)
        {
            return new ServiceResponse<UserVm>().Error("Error during deleting user");
        }
    }
}