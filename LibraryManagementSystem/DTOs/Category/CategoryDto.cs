namespace LibraryManagementSystem.DTOs.Category
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; } = default!;

        public int? ParentCategoryId { get; set; }
        public string? ParentCategoryName { get; set; }

        public int BookCount { get; set; }
    }
}
