using LibraryManagementSystem.Entities.Identity;

namespace LibraryManagementSystem.Entities;

public class Admin : User
{
    public DateOnly HireDate { get; set; }

    public string UserId { get; set; } = default!;
    public ApplicationUser User { get; set; } = default!;

    public ICollection<Plan> Plans { get; set; } = default!;
    public ICollection<Book> Books { get; set; } = default!;
    public ICollection<Authors> Authors { get; set; } = default!;
    public ICollection<Category> Categories { get; set; } = default!;
}
