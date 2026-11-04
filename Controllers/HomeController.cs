using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using USACardShow.Models;

namespace USACardShow.Controllers;

public class HomeController : Controller
{
    [Route("/")]
    public IActionResult Index()
    {
        return View();
    }

    [Route("privacy")]
    public IActionResult Privacy()
    {
        return View();
    }

    [Route("vendors")]
    public IActionResult Vendors()
    {
        return View();
    }

    [Route("dates")]
    public IActionResult Dates()
    {
        return View();
    }

    [Route("tickets")]
    public IActionResult Tickets()
    {
        return View();
    }

    [Route("sponsors")]
    public IActionResult Sponsors()
    {
        return View();
    }

    [Route("contact")]
    public IActionResult Contact()
    {
        return View();
    }

    [Route("disclaimer")]
    public IActionResult Disclaimer()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
