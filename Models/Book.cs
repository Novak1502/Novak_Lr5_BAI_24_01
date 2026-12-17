using System;
using System.ComponentModel.DataAnnotations;

namespace Novak_Lr5_BAI_24_01.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Укажите название книги")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Длина названия от 2 до 100 символов")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите автора")]
        public string Author { get; set; } = string.Empty;

        [Range(1450, 2100,
            ErrorMessage = "Укажите корректный год издания (1450–2100)")]
        public int Year { get; set; } = DateTime.Now.Year;

        public string Genre { get; set; } = "Не указан";
    }
}