public class GameWorld
{
    public Location StartingLocation { get; private set; }

    public GameWorld()
    {
        Location hall = new Location { Name = "Главный холл", Description = "Огромный зал с пыльными люстрами." };
        Location armory = new Location { Name = "Оружейная", Description = "Стенды для мечей теперь пусты." };
        Location garden = new Location { Name = "Заброшенный сад", Description = "Заросшие тропинки и статуи." };
        Location library = new Location { Name = "Библиотека", Description = "Стеллажи, забитые старыми книгами." };
        Location dungeon = new Location { Name = "Подземелье", Description = "Здесь сыро и пахнет плесенью." };
        Location treasury = new Location { Name = "Сокровищница", Description = "Золотые горы манят блеском." };
        Location tower = new Location { Name = "Башня мага", Description = "Вершина замка, окутанная туманом." };

        // Холл - центральный узел
        hall.North = null;
        hall.South = garden;
        hall.West = armory;
        hall.East = library;

        // Периферия
        tower.South = hall;
        garden.North = hall;
        garden.West = dungeon;

        armory.East = hall;
        armory.South = dungeon;

        library.West = hall;
        library.South = treasury;

        dungeon.North = armory;
        dungeon.East = garden;

        treasury.North = library;


        tower.Objects.Add(new Chest
        {
            Name = "Старый сундук",
            ItemInside = new Item { Name = "Ржавый меч", Type = "Weapon" }
        });

        dungeon.Objects.Add(new Trap
        {
            Name = "Скрытая нажимная плита",
            Damage = 20
        });

        treasury.Objects.Add(new Chest
        {
            Name = "Золотой ларец",
            ItemInside = new Item { Name = "Зелье здоровья", Type = "Potion" }
        });

        library.Objects.Add(new Chest
        {
            Name = "Старая шкатулка",
            ItemInside = new Item { Name = "Серебряный ключ", Type = "Key" }
        });

        hall.Objects.Add(new Door
        {
            Name = "Массивная дубовая дверь",
            IsLocked = true,
            RequiredKeyName = "Серебряный ключ",
            CurrentLocation = hall,
            TargetLocation = tower
        });

        StartingLocation = hall;
    }
}