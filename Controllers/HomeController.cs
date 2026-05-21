using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Sanctorum.Models;

namespace Sanctorum.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly EvangelhoService _service;

    public HomeController(ILogger<HomeController> logger, EvangelhoService service)
    {
        _logger = logger;
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        // var evangelho = new Evangelho(
        //     DateTime.Today,
        //     "Evangelho segundo São João 3, 16-18",
        //     "Deus amou tanto o mundo que entregou seu Filho único..."
        // );
        var evangelho = await _service.GetEvangelhoAsync();

        return View(evangelho);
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
