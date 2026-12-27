using Microsoft.AspNetCore.Identity;

namespace LibraryManagementSystem.Entities.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;

        public Admin? Admin { get; set; }
    }
}
