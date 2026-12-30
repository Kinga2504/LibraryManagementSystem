using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Podaj tytuł książki.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(20)]
        public string? ISBN { get; set; }

        [Range(1, 2100, ErrorMessage = "Podaj poprawny rok wydania.")]
        public int PublicationYear { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Wybierz autora.")]
        public int AuthorId { get; set; }

        public Author? Author { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Wybierz kategorię.")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}