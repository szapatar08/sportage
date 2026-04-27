using exam.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace exam.Controllers;

public class UserController : Controller
{
    private readonly IUserService _userService;
    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userService.GetAllUsersAsync();
        return View(users.Data);
    }
}