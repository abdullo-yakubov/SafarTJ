namespace SafarTJ.Domain.Entities;

public class Amenity
{
    public short Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public string NameRu { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string NameTj { get; set; } = string.Empty;

    public ICollection<PropertyAmenity> PropertyAmenities { get; set; } = new List<PropertyAmenity>();
}

public class PropertyAmenity
{
    public Guid PropertyId { get; set; }
    public short AmenityId { get; set; }

    public Property Property { get; set; } = null!;
    public Amenity Amenity { get; set; } = null!;
}
