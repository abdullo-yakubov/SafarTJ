namespace SafarTJ.Domain.Entities;

public class PropertyPhoto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PropertyId { get; set; }
    public string Url { get; set; } = string.Empty;
    public short SortOrder { get; set; }
    public bool IsCover { get; set; }

    public Property Property { get; set; } = null!;
}
