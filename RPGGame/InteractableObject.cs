public abstract class InteractableObject
{
    public string Name { get; set; }
    public abstract string Interact(Player player);
}