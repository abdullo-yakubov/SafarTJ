namespace SafarTJ.Domain.Entities;

public class PropertyAvailability
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PropertyId { get; set; }
    public DateOnly Date { get; set; }
    public bool IsAvailable { get; set; } = true;

    public Property Property { get; set; } = null!;
}
