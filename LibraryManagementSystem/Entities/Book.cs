namespace LibraryManagementSystem.Entities
{
    public class Book : BaseEntity
    {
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

        // M records
        public ICollection<BorrowRecord> BorrowRecords { get; set; } = default!;

        // M Authors
        public ICollection<Authors> Authors { get; set; } = default!;

        // M Categories
        public ICollection<Category> Categories { get; set; } = default!;

        public int AdminId { get; set; }
        public Admin Admin { get; set; } = default!;
    }
}
