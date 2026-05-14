using MovieCatalog.Models;
using MovieCatalog.ViewModels;
using System.Collections.Generic;

namespace MovieCatalog.Services
{
    public interface IMovieService
    {
        IEnumerable<Movie> GetAllMovies();
        Movie? GetMovieById(int id);
        void AddMovie(MovieViewModel movieViewModel);
    }
}