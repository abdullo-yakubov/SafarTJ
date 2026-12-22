namespace SafarTJ.Domain.Entities;

public class Role
{
    public short Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

public class UserRole
{
    public Guid UserId { get; set; }
    public short RoleId { get; set; }
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}

public static class Roles
{
    public const string Tourist = "Tourist";
    public const string Partner = "Partner";
    public const string Moderator = "Moderator";
    public const string Admin = "Admin";
}
