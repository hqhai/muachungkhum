using Microsoft.AspNetCore.Identity;

namespace MuaChungKhum.Core.Entities;

public class User : IdentityUser<Guid>
{
    public string? DisplayName { get; set; }
    public string? Avatar { get; set; }
    public string? Provider { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<GroupMember> GroupMemberships { get; set; } = new List<GroupMember>();
    public ICollection<Group> CreatedGroups { get; set; } = new List<Group>();
    public ICollection<Session> BuyerSessions { get; set; } = new List<Session>();
}
