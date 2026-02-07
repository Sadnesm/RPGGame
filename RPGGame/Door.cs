public class Door : InteractableObject
{
    public bool IsLocked { get; set; } = true;
    public string RequiredKeyName { get; set; }
    public Location TargetLocation { get; set; }
    public Location CurrentLocation { get; set; }

    public override string Interact(Player player)
    {
        if (!IsLocked)
        {
            return "Дверь уже открыта.";
        }

        var key = player.Inventory.FirstOrDefault(i => i.Type == "Key" && i.Name == RequiredKeyName);

        if (key != null)
        {
            IsLocked = false;
            CurrentLocation.North = TargetLocation;
            TargetLocation.South = CurrentLocation;

            return $"Вы использовали {key.Name} и открыли дверь! Проход на Север теперь свободен.";
        }
        else
        {
            return $"Дверь заперта. Вам нужен предмет: {RequiredKeyName}.";
        }
    }
}