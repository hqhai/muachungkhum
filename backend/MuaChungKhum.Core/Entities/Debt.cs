namespace MuaChungKhum.Core.Entities;

public class Debt
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public Guid DebtorId { get; set; }
    public Guid CreditorId { get; set; }
    public decimal Amount { get; set; }
    public bool IsPaid { get; set; } = false;
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Session Session { get; set; } = null!;
    public User Debtor { get; set; } = null!;
    public User Creditor { get; set; } = null!;
}
