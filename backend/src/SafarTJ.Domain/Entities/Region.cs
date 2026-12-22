namespace SafarTJ.Domain.Entities;

public class Region
{
    public short Id { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string NameTj { get; set; } = string.Empty;

    public ICollection<Location> Locations { get; set; } = new List<Location>();
    public ICollection<Property> Properties { get; set; } = new List<Property>();
    public ICollection<Route> Routes { get; set; } = new List<Route>();
}
