using MovieCatalog.Models;
using MovieCatalog.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace MovieCatalog.Services
{
    public class MovieService : IMovieService
    {
        private static List<Movie> _movies = new List<Movie>
        {
            new Movie { Id = 1, Title = "Начало", Genre = "Фантастика", Year = 2010, Rating = 8.8 },
            new Movie { Id = 2, Title = "Побег из Шоушенка", Genre = "Драма", Year = 1994, Rating = 9.3 },
            new Movie { Id = 3, Title = "Криминальное чтиво", Genre = "Криминал", Year = 1994, Rating = 8.9 }
        };

        private static int _nextId = 4;

        public IEnumerable<Movie> GetAllMovies()
        {
            return _movies;
        }

        public Movie? GetMovieById(int id)
        {
            return _movies.FirstOrDefault(m => m.Id == id);
        }

        public void AddMovie(MovieViewModel movieViewModel)
        {
            var movie = new Movie
            {
                Id = _nextId++,
                Title = movieViewModel.Title,
                Genre = movieViewModel.Genre,
                Year = movieViewModel.Year,
                Rating = movieViewModel.Rating
            };
            _movies.Add(movie);
        }
    }
}