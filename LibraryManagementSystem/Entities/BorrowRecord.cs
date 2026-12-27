using LibraryManagementSystem.Enums;

namespace LibraryManagementSystem.Entities
{
    public class BorrowRecord : BaseEntity
    {
        public DateOnly BorrowDate { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly? ReturnDate { get; set; }
        public Status Status { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; } = default!;

        public int MemberId { get; set; }
        public Member Member { get; set; } = default!;
    }
}
