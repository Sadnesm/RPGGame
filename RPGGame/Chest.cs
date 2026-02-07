public class Chest : InteractableObject
{
    public Item ItemInside { get; set; }
    public override string Interact(Player player)
    {
        player.Inventory.Add(ItemInside);
        return $"Вы открыли сундук и нашли: {ItemInside.Name}";
    }
}