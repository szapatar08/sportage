using exam.Interfaces;
using exam.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace exam.Controllers;

public class SpaceController : Controller
{
    private readonly ISpaceService _spaceService;
    public SpaceController(ISpaceService spaceService)
    {
        _spaceService = spaceService;
    }

    public async Task<IActionResult> Index()
    {
        var res = await _spaceService.GetAllSpacesAsync();
        return View(res.Data);
    }
    
    public async Task<IActionResult> Details(int id)
    {
        var res = await _spaceService.GetSpaceByIdAsync(id);
        if (res.Data?.Name == null) return NotFound();
        return View(res.Data);
    }
    
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(SpaceVm space)
    {
        var res = await _spaceService.AddSpaceAsync(space);
        TempData["Message"] = res.Message;
        return RedirectToAction("Index");
    }
    
    public async Task<IActionResult> Edit(int id)
    {
        var res = await _spaceService.GetSpaceByIdAsync(id);
        if (res.Data?.Name == null) return NotFound();
        return View(res.Data);
    }
    
    [HttpPost]
    public async Task<IActionResult> Edit(SpaceVm space)
    {
        var res = await _spaceService.UpdateSpaceAsync(space);
        TempData["Message"] = res.Message;
        return RedirectToAction("Index");
    }
    
    public async Task<IActionResult> Delete(int id)
    {
        var res = await _spaceService.GetSpaceByIdAsync(id);
        if (res.Data?.Name == null) return NotFound();
        return View(res.Data);
    }
    
    [HttpPost]
    public async Task<IActionResult> DeleteConfirmation(int id)
    {
        var res = await _spaceService.DeleteSpaceAsync(id);
        TempData["Message"] = res.Message;
        return RedirectToAction("Index");
    }
}