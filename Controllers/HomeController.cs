using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using exam.Models;

namespace exam.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
}
