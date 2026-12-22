namespace SafarTJ.Admin.Models.Users;

public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string? AvatarUrl { get; set; }
    public string? CountryCode { get; set; }
    public string PreferredLanguage { get; set; } = "en";
    public string Status { get; set; } = "Active";
    public bool EmailConfirmed { get; set; }
    public bool PhoneConfirmed { get; set; }
    public List<string> Roles { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();
    public string PrimaryRole => Roles.FirstOrDefault() ?? "Tourist";
}

public class UserStatusRequest
{
    public string Status { get; set; } = string.Empty;
}

public class UserFilter
{
    public string? Search { get; set; }
    public string? Role { get; set; }
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}
