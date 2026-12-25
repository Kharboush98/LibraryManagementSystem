namespace LibraryManagementSystem.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string? Description { get; set; } = default!;

        public int? ParentCategoryId { get; set; }
        public Category? ParentCategory { get; set; }

        public ICollection<Category> SubCategories { get; set; } = default!;

        // M Books
        public ICollection<Book> Books { get; set; } = default!;

        public int AdminId { get; set; }
        public Admin Admin { get; set; } = default!;
    }
}
