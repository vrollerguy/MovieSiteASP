using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MovieSiteASP.Services;
using MovieSiteASP.Models;

namespace MovieSiteASP.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly MovieService _movieService;

    public HomeController(ILogger<HomeController> logger, MovieService movieService)
    {
        _logger = logger;
        _movieService = movieService;
    }

    public IActionResult Index(int page = 1)
    {
        var (movies, totalPages) = _movieService.GetMovies(page);
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        return View(movies);
    }

    public IActionResult Movie(int id)
    {
        var movie = _movieService.GetMovieById(id);
        if (movie == null)
        {
            return NotFound();
        }
        return View(movie);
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
