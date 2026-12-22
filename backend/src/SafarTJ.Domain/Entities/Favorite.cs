namespace SafarTJ.Domain.Entities;

public class Favorite
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid? PropertyId { get; set; }
    public Guid? TourId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public User User { get; set; } = null!;
    public Property? Property { get; set; }
    public Tour? Tour { get; set; }
}
