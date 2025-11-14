namespace MuaChungKhum.Core.Entities;

public class Session
{
    public Guid Id { get; set; }
    public Guid GroupId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid BuyerId { get; set; }
    public string Status { get; set; } = "Active"; // Active, Completed, Cancelled
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    // Navigation properties
    public Group Group { get; set; } = null!;
    public User Buyer { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Debt> Debts { get; set; } = new List<Debt>();
}
