using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTOs.Author
{
    public class AuthorDto
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = default!;

        [Url]
        public string? CoverImg { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nationality { get; set; } = default!;

        [EmailAddress]
        [MaxLength(150)]
        public string? Email { get; set; }

        public DateOnly? DateOfBirth { get; set; }
    }
}
