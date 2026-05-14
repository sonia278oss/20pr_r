using Microsoft.AspNetCore.Mvc;
using MovieCatalog.Models;
using MovieCatalog.Services;
using MovieCatalog.ViewModels;

namespace MovieCatalog.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IActionResult Index()
        {
            var movies = _movieService.GetAllMovies();
            return View(movies);
        }

        public IActionResult Details(int id)
        {
            var movie = _movieService.GetMovieById(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(MovieViewModel movieViewModel)
        {
            if (ModelState.IsValid)
            {
                _movieService.AddMovie(movieViewModel);
                TempData["SuccessMessage"] = $"Фильм \"{movieViewModel.Title}\" успешно добавлен!";
                return RedirectToAction("Index");
            }
            return View(movieViewModel);
        }
    }
}