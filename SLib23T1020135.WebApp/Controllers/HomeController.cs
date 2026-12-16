using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1020135.BusinessLayer;
using SLib23T1020135.Models.DTOs;
using SLib23T1020135.WebApp.Models;
using System.Diagnostics;

namespace SLib23T1020135.WebApp.Controllers;
[Authorize]
public class HomeController(ILogger<HomeController> _logger, LoanService _loanService) : Controller
{
    public async Task<IActionResult> Index()
    {
        DashboardDTO model;
        try
        {
            model = await _loanService.GetDashboardStatsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi tải thống kê Dashboard.");
            model = new DashboardDTO();
        }
        return View(model);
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
