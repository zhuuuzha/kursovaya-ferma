
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Курсовая123
{
    public partial class InventoryWindow : Window
    {
        public class Item
        {
            public string Key { get; set; } = "";
            public string Name { get; set; } = "";
            public string Icon { get; set; } = "";
            public string Count { get; set; } = "";
            public bool CanPlant { get; set; }
        }

        private int _pendingPenIndex = -1;
        private int _pendingFieldIndex = -1;

        public InventoryWindow(bool isEmpty = true)
        {
            InitializeComponent();
            LoadInventory();
        }

        // Открытие инвентаря для посадки на выбранном участке
        public InventoryWindow(int fieldIndex, bool isPlanting)
        {
            InitializeComponent();

            // Запоминаем участок до загрузки инвентаря
            _pendingFieldIndex = fieldIndex;

            LoadInventory();

            FieldSelectionPanel.Visibility = Visibility.Collapsed;
            AnimalSelectionPanel.Visibility = Visibility.Collapsed;

            AnimalsHeader.Visibility = Visibility.Collapsed;
            AnimalsList.Visibility = Visibility.Collapsed;

            MilkHeader.Visibility = Visibility.Collapsed;
            MilkList.Visibility = Visibility.Collapsed;

            GoodHarvestHeader.Visibility = Visibility.Collapsed;
            GoodHarvestList.Visibility = Visibility.Collapsed;

            BadHarvestHeader.Visibility = Visibility.Collapsed;
            BadHarvestList.Visibility = Visibility.Collapsed;

            if (GameData.SeedsInventory.Count == 0)
            {
                InventoryScroll.Visibility = Visibility.Collapsed;
                EmptyText.Visibility = Visibility.Visible;
                EmptyText.Text =
                    "В инвентаре нет семян. Сначала купите их в магазине.";
            }
            else
            {
                EmptyText.Visibility = Visibility.Collapsed;
                InventoryScroll.Visibility = Visibility.Visible;
            }
        }

        // Обычная загрузка инвентаря
        private void LoadInventory()
        {
            bool isEmpty =
                GameData.SeedsInventory.Count == 0 &&
                GameData.GoodHarvest.Count == 0 &&
                GameData.BadHarvest.Count == 0 &&
                GameData.AnimalsInventory.Count == 0 &&
                GameData.MilkInventory.Count == 0 &&
                GameData.EggInventory.Count == 0;

            EmptyText.Visibility = isEmpty
                ? Visibility.Visible
                : Visibility.Collapsed;

            InventoryScroll.Visibility = isEmpty
                ? Visibility.Collapsed
                : Visibility.Visible;

            FieldSelectionPanel.Visibility = Visibility.Collapsed;

            // Семена
            List<Item> seedItems = new List<Item>();

            bool canPlant =
                _pendingFieldIndex >= 0 &&
                _pendingFieldIndex < GameData.Fields.Count &&
                !GameData.Fields[_pendingFieldIndex].IsPlanted;

            foreach (var pair in GameData.SeedsInventory)
            {
                string icon = pair.Key == "Пшеница" ? "🌾" : "🌽";

                seedItems.Add(new Item
                {
                    Key = pair.Key,
                    Name = pair.Key,
                    Icon = icon,
                    Count = "Кол-во: " + pair.Value + " шт.",
                    CanPlant = canPlant
                });
            }

            SeedsList.ItemsSource = seedItems;

            // Хороший урожай
            List<Item> goodItems = new List<Item>();

            foreach (var pair in GameData.GoodHarvest)
            {
                string icon = pair.Key == "Пшеница" ? "🌾" : "🌽";

                goodItems.Add(new Item
                {
                    Key = pair.Key,
                    Name = pair.Key,
                    Icon = icon,
                    Count = "Кол-во: " + pair.Value + " шт."
                });
            }

            GoodHarvestList.ItemsSource = goodItems;

            // Испорченный урожай
            List<Item> badItems = new List<Item>();

            foreach (var pair in GameData.BadHarvest)
            {
                badItems.Add(new Item
                {
                    Key = pair.Key,
                    Name = pair.Key,
                    Icon = "🥀",
                    Count = "Кол-во: " + pair.Value + " шт."
                });
            }

            BadHarvestList.ItemsSource = badItems;

            // Животные в инвентаре
            List<Item> animalItems = new List<Item>();

            foreach (Animal animal in GameData.AnimalsInventory)
            {
                animalItems.Add(new Item
                {
                    Key = animal.Name,
                    Name = animal.Name,
                    Icon = animal.Icon,
                    Count = "Готово к размещению"
                });
            }

            AnimalsList.ItemsSource = animalItems;

            // Продукция животных: молоко и яйца
            List<Item> productItems = new List<Item>();

            foreach (var pair in GameData.MilkInventory)
            {
                productItems.Add(new Item
                {
                    Key = "milk:" + pair.Key,
                    Name = "Молоко",
                    Icon = "🥛",
                    Count = "Кол-во: " + pair.Value +
                            " шт. | Цена: " + pair.Key + " ₽"
                });
            }

            foreach (var pair in GameData.EggInventory)
            {
                productItems.Add(new Item
                {
                    Key = "egg:" + pair.Key,
                    Name = "Яйца",
                    Icon = "🥚",
                    Count = "Кол-во: " + pair.Value +
                            " шт. | Цена: " + pair.Key + " ₽"
                });
            }

            MilkList.ItemsSource = productItems;
        }

        // Посадка семян сразу на выбранный участок
        private void PlantSeed_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn ||
                btn.Tag is not string seedType)
                return;

            if (_pendingFieldIndex < 0 ||
                _pendingFieldIndex >= GameData.Fields.Count)
            {
                MessageBox.Show("Не удалось определить выбранный участок!");
                return;
            }

            if (GameData.Fields[_pendingFieldIndex].IsPlanted)
            {
                MessageBox.Show("Этот участок уже занят!");
                DialogResult = false;
                Close();
                return;
            }

            if (!GameData.SeedsInventory.TryGetValue(seedType, out int count) ||
                count <= 0)
            {
                MessageBox.Show("Эти семена закончились!");
                LoadInventory();
                return;
            }

            Plant newPlant;

            if (seedType == "Пшеница")
                newPlant = new Wheat();
            else if (seedType == "Кукуруза")
                newPlant = new Corn();
            else
                return;

            newPlant.PlantTime = DateTime.Now;
            newPlant.WaterNeededAt = 15;
            newPlant.WeedNeededAt = 30;

            GameData.Fields[_pendingFieldIndex].PlantedPlant = newPlant;

            GameData.SeedsInventory[seedType]--;

            if (GameData.SeedsInventory[seedType] == 0)
                GameData.SeedsInventory.Remove(seedType);

            MessageBox.Show(
                "Вы посадили " + seedType +
                " на поле " + (_pendingFieldIndex + 1) + "!"
            );

            DialogResult = true;
            Close();
        }

        // Открытие инвентаря для размещения животного
        public InventoryWindow(int penIndex)
        {
            InitializeComponent();

            _pendingPenIndex = penIndex;

            EmptyText.Visibility = Visibility.Collapsed;
            InventoryScroll.Visibility = Visibility.Collapsed;
            FieldSelectionPanel.Visibility = Visibility.Collapsed;
            AnimalSelectionPanel.Visibility = Visibility.Visible;

            BuildAnimalButtons();
        }

        // Создание кнопок животных
        private void BuildAnimalButtons()
        {
            AnimalButtonsPanel.Children.Clear();

            if (GameData.AnimalsInventory.Count == 0)
            {
                NoAnimalsText.Visibility = Visibility.Visible;
                return;
            }

            NoAnimalsText.Visibility = Visibility.Collapsed;

            for (int i = 0; i < GameData.AnimalsInventory.Count; i++)
            {
                Animal animal = GameData.AnimalsInventory[i];

                Button animalButton = new Button
                {
                    Content = animal.Icon + " " + animal.Name,
                    Tag = i,
                    Width = 130,
                    Height = 45,
                    Margin = new Thickness(5),
                    Background = System.Windows.Media.Brushes.ForestGreen,
                    Foreground = System.Windows.Media.Brushes.White,
                    FontSize = 14
                };

                animalButton.Click += SelectAnimal_Click;
                AnimalButtonsPanel.Children.Add(animalButton);
            }
        }

        // Размещение животного в загоне
        private void SelectAnimal_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn ||
                btn.Tag is not int animalIndex)
                return;

            if (_pendingPenIndex < 0 ||
                _pendingPenIndex >= GameData.Pens.Count)
                return;

            if (animalIndex < 0 ||
                animalIndex >= GameData.AnimalsInventory.Count)
                return;

            Animal animal = GameData.AnimalsInventory[animalIndex];
            Pen pen = GameData.Pens[_pendingPenIndex];

            if (!pen.CanAddAnimal(animal))
            {
                MessageBox.Show(
                    "В этом загоне нет места или находятся животные другого вида!"
                );
                return;
            }

            animal.NextFeedingTime =
                DateTime.Now.AddSeconds(animal.FeedingIntervalSeconds);

            pen.AddAnimal(animal);
            GameData.AnimalsInventory.RemoveAt(animalIndex);

            MessageBox.Show("Животное поселено в загон!");

            DialogResult = true;
            Close();
        }

        // Продажа хорошего урожая
        private void SellGood_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn &&
                btn.Tag is string cropType &&
                GameData.GoodHarvest.TryGetValue(cropType, out int count) &&
                count > 0)
            {
                int price = cropType == "Пшеница" ? 50 : 70;

                GameData.Balance += price;
                GameData.GoodHarvest[cropType]--;

                if (GameData.GoodHarvest[cropType] == 0)
                    GameData.GoodHarvest.Remove(cropType);

                MessageBox.Show(
                    "Вы продали отличный " + cropType +
                    " за " + price + " ₽!"
                );

                LoadInventory();
            }
        }

        // Продажа испорченного урожая
        private void SellBad_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn &&
                btn.Tag is string cropType &&
                GameData.BadHarvest.TryGetValue(cropType, out int count) &&
                count > 0)
            {
                int basePrice = cropType == "Пшеница" ? 50 : 70;
                int price = basePrice / 2;

                GameData.Balance += price;
                GameData.BadHarvest[cropType]--;

                if (GameData.BadHarvest[cropType] == 0)
                    GameData.BadHarvest.Remove(cropType);

                MessageBox.Show(
                    "Вы продали испорченный " + cropType +
                    " за " + price + " ₽."
                );

                LoadInventory();
            }
        }

        // Продажа молока или яиц
        private void SellProduct_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn ||
                btn.Tag is not string productKey)
                return;

            string[] parts = productKey.Split(':');

            if (parts.Length != 2 ||
                !int.TryParse(parts[1], out int price))
                return;

            Dictionary<int, int> inventory;
            string productName;

            if (parts[0] == "milk")
            {
                inventory = GameData.MilkInventory;
                productName = "молоко";
            }
            else if (parts[0] == "egg")
            {
                inventory = GameData.EggInventory;
                productName = "яйца";
            }
            else
            {
                return;
            }

            if (!inventory.TryGetValue(price, out int count) ||
                count <= 0)
                return;

            GameData.Balance += price;
            inventory[price]--;

            if (inventory[price] == 0)
                inventory.Remove(price);

            MessageBox.Show(
                "Вы продали " + productName +
                " за " + price + " ₽!"
            );

            LoadInventory();
        }

        // Закрытие окна
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
