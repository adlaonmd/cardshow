using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using USACardShow.Models;

namespace USACardShow.Controllers;

public class DatesController : Controller
{
    private readonly IWebHostEnvironment _environment;

    public DatesController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    [HttpGet("dates")]
    public async Task<IActionResult> Index()
    {
        var filePath = Path.Combine(_environment.WebRootPath, "data", "shows.json");

        await using var stream = System.IO.File.OpenRead(filePath);
        var shows = await JsonSerializer.DeserializeAsync<List<ShowModel>>(stream) ?? new List<ShowModel>();
        var currentDate = DateOnly.FromDateTime(DateTime.Today);
        var activeShows = shows.Where(show => (show.EndDate ?? show.Date) >= currentDate);

        var usaShows = activeShows.Where(show => show.Show == "USA Card Show").ToList();
        var ocShows = activeShows.Where(show => show.Show == "OC Card Show").ToList();
        var sdShows = activeShows.Where(show => show.Show == "SD Card Show").ToList();
        var portlandShows = activeShows.Where(show => show.Show == "Portland Card Show").ToList();

        var model = new DatesViewModel
        {
            UsaShows = usaShows,
            OcShows = ocShows,
            SdShows = sdShows,
            PortlandShows = portlandShows
        };

        return View(model);
    }
}
