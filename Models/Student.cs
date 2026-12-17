using System.ComponentModel.DataAnnotations;

namespace Novak_Lr5_BAI_24_01.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите ФИО студента")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите группу")]
        public string Group { get; set; } = string.Empty;

        [Range(1, 6, ErrorMessage = "Курс должен быть от 1 до 6")]
        public int Course { get; set; } = 1;

        [Required(ErrorMessage = "Введите средний балл")]
        [Range(0, 5, ErrorMessage = "Средний балл должен быть от 0 до 5")]
        public decimal? AverageGrade { get; set; }
    }
}