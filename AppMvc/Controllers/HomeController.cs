using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AppMvc.ViewModels;
using Services.Interfaces;

namespace AppMvc.Controllers;

public class HomeController(IAdminService admin) : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> DataSourceInfo()
    {
        return View(new DataSourceInfo { Info = (await admin.GuestInfoAsync()).Item });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new Error { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
