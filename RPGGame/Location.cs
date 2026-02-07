public class Location
{
    public string Name { get; set; }
    public string Description { get; set; }

    public Location North { get; set; }
    public Location South { get; set; }
    public Location East { get; set; }
    public Location West { get; set; }

    public List<InteractableObject> Objects { get; set; } = new List<InteractableObject>();
}