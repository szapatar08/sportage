using exam.Interfaces;
using exam.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace exam.Controllers;

public class ReservationController : Controller
{
    private readonly IReservationService _reservationService;
    private readonly ISpaceService _spaceService;
    private readonly IUserService _userService;
    public ReservationController(IReservationService reservationService,  ISpaceService spaceService, IUserService userService)
    {
        _reservationService = reservationService;
        _spaceService = spaceService;
        _userService = userService;
    }
    
    public async Task<IActionResult> Index()
    {
        var res = await _reservationService.GetAllReservationsAsync();
        return View(res.Data);
    }
    
    public async Task<IActionResult> Index(string userId)
    {
        var res = await _reservationService.GetReservationsByUser(userId);
        return View(res.Data);
    }
    
    public async Task<IActionResult> Index(int id)
    {
        var res = await _reservationService.GetReservationsBySpace(id);
        return View(res.Data);
    }
    
    public async Task<IActionResult> Details(int id)
    {
        var res = await _reservationService.GetReservationsById(id);
        if (res.Data?.StartTime == null) return NotFound();
        return View(res.Data);
    }
    
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(ReservationVm reservationVm)
    {
        var res = await _reservationService.CreateReservationAsync(reservationVm);
        TempData["Message"] = res.Message;
        return RedirectToAction("Index");
    }
    
    public async Task<IActionResult> Edit(int id)
    {
        var res = await _reservationService.GetReservationsById(id);
        if (res.Data?.StartTime == null) return NotFound();
        return View(res.Data);
    }
    
    [HttpPost]
    public async Task<IActionResult> Edit(ReservationVm reservationVm)
    {
        var res = await _reservationService.UpdateReservationAsync(reservationVm);
        TempData["Message"] = res.Message;
        return RedirectToAction("Index");
    }
    
    public async Task<IActionResult> Delete(int id)
    {
        var res = await _reservationService.GetReservationsById(id);
        if (res.Data?.StartTime == null) return NotFound();
        return View(res.Data);
    }
    
    [HttpPost]
    public async Task<IActionResult> DeleteConfirmation(int id)
    {
        var res = await _reservationService.DeleteReservationAsync(id);
        TempData["Message"] = res.Message;
        return RedirectToAction("Index");
    }
}