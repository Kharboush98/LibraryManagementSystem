namespace LibraryManagementSystem.Entities
{
    public class Authors : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string? CoverImg { get; set; }

        public string Nationality { get; set; } = default!;
        public string? Email { get; set; } = default!;
        public DateOnly? DateOfBirth { get; set; }

        // M Books
        public ICollection<Book> Books { get; set; } = default!;

        public int AdminId { get; set; }
        public Admin Admin { get; set; } = default!;
    }
}
