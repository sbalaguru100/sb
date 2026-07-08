using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyPlanningWebAppl_30JUN.Models;

namespace MyPlanningWebAppl_30JUN.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult ResourceSceduling()
    {
        ViewData["Title"] = "Resource Sceduling";
        return View("Module");
    }

    public IActionResult EquipmentScheduling()
    {
        ViewData["Title"] = "Equipment Scheduling";
        return View("Module");
    }

    public IActionResult IdleTools()
    {
        ViewData["Title"] = "Idle Tools";
        return View("Module");
    }

    public IActionResult SkuCa()
    {
        ViewData["Title"] = "SKU CA";
        return View("Module");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
