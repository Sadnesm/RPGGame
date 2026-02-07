public class Trap : InteractableObject
{
    public int Damage { get; set; } = 15;
    public override string Interact(Player player)
    {
        player.Health -= Damage; // [cite: 56]
        return $"Ловушка сработала! Вы получили {Damage} урона.";
    }
}