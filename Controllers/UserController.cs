using exam.Interfaces;
using exam.ViewModels;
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
        var res = await _userService.GetAllUsersAsync();
        return View(res.Data);
    }

    public async Task<IActionResult> Details(string id)
    {
        var res = await _userService.GetUserByIdAsync(id);
        if (res.Data?.Name == null) return NotFound();
        return View(res.Data);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(UserVm user)
    {
        var res = await _userService.AddUserAsync(user);
        TempData["Message"] = res.Message;
        return RedirectToAction("Index");
    }
    
    public async Task<IActionResult> Edit(string id)
    {
        var res = await _userService.GetUserByIdAsync(id);
        if (res.Data?.Name == null) return NotFound();
        return View(res.Data);
    }
    
    [HttpPost]
    public async Task<IActionResult> Edit(UserVm user)
    {
        var res = await _userService.UpdateUserAsync(user);
        TempData["Message"] = res.Message;
        return RedirectToAction("Index");
    }
    
    public async Task<IActionResult> Delete(string id)
    {
        var res = await _userService.GetUserByIdAsync(id);
        if (res.Data?.Name == null) return NotFound();
        return View(res.Data);
    }
    
    [HttpPost]
    public async Task<IActionResult> DeleteConfirmation(string id)
    {
        var res = await _userService.DeleteUserAsync(id);
        TempData["Message"] = res.Message;
        return RedirectToAction("Index");
    }
}