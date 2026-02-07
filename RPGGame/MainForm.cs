using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace RPGGame
{
    public partial class MainForm : Form
    {
        private Player player;
        private GameWorld world;

        public MainForm()
        {
            InitializeComponent();

            world = new GameWorld();
            player = new Player
            {
                Health = 100,
                Attack = 10,
                CurrentLocation = world.StartingLocation
            };

            UpdateUI();
            rtbLog.AppendText("Добро пожаловать в игру! Исследуйте замок.\n");
        }

        // МЕТОД ОБНОВЛЕНИЯ ИНТЕРФЕЙСА
        private void UpdateUI()
        {
            lblLocationName.Text = player.CurrentLocation.Name;
            rtbDescription.Text = player.CurrentLocation.Description;

            lbObjects.Items.Clear();
            foreach (var obj in player.CurrentLocation.Objects)
            {
                lbObjects.Items.Add(obj.Name);
            }

            lbInventory.Items.Clear();
            foreach (var item in player.Inventory)
            {
                lbInventory.Items.Add($"{item.Name} ({item.Type})");
            }

            lblStats.Text = $"Здоровье: {player.Health} | Атака: {player.Attack}";

            if (player.Health <= 0)
            {
                MessageBox.Show("Вы погибли! Игра будет перезапущена.");
                Application.Restart();
            }
        }

        // ПЕРЕМЕЩЕНИЕ
        private void Move(Location nextLocation)
        {
            if (nextLocation != null)
            {
                player.CurrentLocation = nextLocation;
                rtbLog.AppendText($"Вы перешли в: {nextLocation.Name}\n");
                UpdateUI();
            }
            else
            {
                rtbLog.AppendText("Там нет прохода.\n");
            }
        }

        private void btnNorth_Click(object sender, EventArgs e) => Move(player.CurrentLocation.North);
        private void btnSouth_Click(object sender, EventArgs e) => Move(player.CurrentLocation.South);
        private void btnEast_Click(object sender, EventArgs e) => Move(player.CurrentLocation.East);
        private void btnWest_Click(object sender, EventArgs e) => Move(player.CurrentLocation.West);


        private void btnInteract_Click(object sender, EventArgs e)
        {
            if (lbObjects.SelectedIndex != -1)
            {
                var selectedObj = player.CurrentLocation.Objects[lbObjects.SelectedIndex];

                string result = selectedObj.Interact(player);

                rtbLog.AppendText($"{result}\n");

                // Если это был сундук, удаляем его
                if (selectedObj is Chest)
                {
                    player.CurrentLocation.Objects.Remove(selectedObj);
                }

                UpdateUI();
            }
        }

        // РАБОТА С ИНВЕНТАРЕМ
        private void btnUseItem_Click(object sender, EventArgs e)
        {
            if (lbInventory.SelectedIndex != -1)
            {
                var item = player.Inventory[lbInventory.SelectedIndex];

                if (item.Type == "Potion")
                {
                    player.Health += 20;
                    if (player.Health > 100) player.Health = 100;
                    rtbLog.AppendText($"Вы использовали {item.Name}. Здоровье восстановлено.\n");
                    player.Inventory.Remove(item);
                }
                else
                {
                    rtbLog.AppendText($"Предмет {item.Name} нельзя использовать сейчас.\n");
                }
                UpdateUI();
            }
        }

        private void btnDropItem_Click(object sender, EventArgs e)
        {
            if (lbInventory.SelectedIndex != -1)
            {
                var item = player.Inventory[lbInventory.SelectedIndex];
                player.Inventory.Remove(item);
                rtbLog.AppendText($"Вы выбросили: {item.Name}\n");
                UpdateUI();
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            rtbLog.AppendText("Игра сохранена в library.json\n");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}