using System.ComponentModel.DataAnnotations;

namespace MovieCatalog.ViewModels
{
    public class MovieViewModel
    {
        [Required(ErrorMessage = "Название фильма обязательно")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Название должно быть от 2 до 100 символов")]
        [Display(Name = "Название")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Укажите жанр")]
        [StringLength(50, ErrorMessage = "Жанр не может быть длиннее 50 символов")]
        [Display(Name = "Жанр")]
        public string Genre { get; set; }

        [Required(ErrorMessage = "Укажите год выпуска")]
        [Range(1888, 2026, ErrorMessage = "Год должен быть от 1888 до текущего")]
        [Display(Name = "Год выпуска")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Укажите рейтинг")]
        [Range(0, 10, ErrorMessage = "Рейтинг должен быть от 0 до 10")]
        [Display(Name = "Рейтинг")]
        public double Rating { get; set; }
    }
}