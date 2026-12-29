namespace LibraryManagementSystem.DTOs.Book
{
    public class UpdateBookDto
    {
        public string Title { get; set; } = default!;
        public string? CoverImg { get; set; }
        public string Description { get; set; } = default!;
        public string ISBN { get; set; } = default!;

        public decimal Price { get; set; }

        public string Publisher { get; set; } = default!;
        public string PublishYear { get; set; } = default!;

        public int TotalCopies { get; set; }

        public List<int> AuthorIds { get; set; } = [];
        public List<int> CategoryIds { get; set; } = [];
    }
}
