namespace LibraryManagementSystem.Entities;

public class Member : User
{
    public string City { get; set; } = default!;
    public string Street { get; set; } = default!;
    public int BuildingNo { get; set; }

    public ICollection<Membership> Memberships { get; set; } = default!;
    public ICollection<BorrowRecord> BorrowRecords { get; set; } = default!;
}
