namespace LibraryManagementSystem.DTOs.Book
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string? CoverImg { get; set; }
        public string Description { get; set; } = default!;
        public string ISBN { get; set; } = default!;

        public decimal Price { get; set; }
        public decimal Rate { get; set; }

        public string Publisher { get; set; } = default!;
        public string PublishYear { get; set; } = default!;

        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }

        public List<AuthorSummaryDto> Authors { get; set; } = [];
        public List<CategorySummaryDto> Categories { get; set; } = [];
    }
}
