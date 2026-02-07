public class Player
{
    public int Health { get; set; } = 100;
    public int Attack { get; set; } = 10;
    public List<Item> Inventory { get; set; } = new List<Item>();
    public Location CurrentLocation { get; set; }
}