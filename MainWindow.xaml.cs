
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Курсовая123
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _gameTimer;

        private PlantService _plantService = new PlantService(); //инккапсуляция 
        private GrowthService _growthService = new GrowthService();
        private AnimalService _animalService = new AnimalService();

        private List<FieldControls> _fieldControls = new List<FieldControls>();

        public MainWindow()
        {
            InitializeComponent();
            BuildFieldsUI();
            BuildPensUI();
            UpdateBalanceText();

            _gameTimer = new DispatcherTimer(); //События
            _gameTimer.Interval = TimeSpan.FromSeconds(1);
            _gameTimer.Tick += GameTimer_Tick;
            _gameTimer.Start();
        }

        // Обновление баланса
        private void UpdateBalanceText()
        {
            BalanceText.Text = GameData.Balance + " ₽";
        }

        // Построение карточек полей
        private void BuildFieldsUI()
        {
            FieldsPanel.Children.Clear();
            _fieldControls.Clear();

            // Существующие участки
            for (int i = 0; i < GameData.Fields.Count; i++)
            {
                FieldControls controls = CreateFieldCard(i);

                _fieldControls.Add(controls);
                FieldsPanel.Children.Add(CreateFieldCardBorder(controls));
            }

            // Кнопка добавления участка — после всех участков
            Button addFieldButton = new Button
            {
                Content = "+",
                Width = 260,
                Height = 170,
                FontSize = 48,
                Margin = new Thickness(8),
                Background = Brushes.LightGray,
                Foreground = Brushes.DarkGreen,
                BorderThickness = new Thickness(2),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            addFieldButton.Click += BuyField_Click;
            FieldsPanel.Children.Add(addFieldButton);
        }

        // Построение карточек загонов





        private void BuildPensUI()
        {
            PensPanel.Children.Clear();

            for (int i = 0; i < GameData.Pens.Count; i++) //полиморизм - позволяет работать с объектами разных классов через общий базовый тип. тип животное 
            {
                int penIndex = i;
                Pen pen = GameData.Pens[i];

                StackPanel content = new StackPanel
                {
                    VerticalAlignment = VerticalAlignment.Center
                };

                string penIcon = pen.Animals.Count > 0
                    ? pen.Animals[0].Icon
                    : "🐄";

                content.Children.Add(new TextBlock
                {
                    Text = penIcon + " Загон №" + (i + 1),
                    FontSize = 22,
                    FontWeight = FontWeights.Bold,
                    TextAlignment = TextAlignment.Center,
                    Margin = new Thickness(5)
                });

                content.Children.Add(new TextBlock
                {
                    Text = "Животных: " + pen.Animals.Count + " / " + pen.Capacity,
                    FontSize = 16,
                    TextAlignment = TextAlignment.Center,
                    Margin = new Thickness(5)
                });

                foreach (Animal animal in pen.Animals)
                {
                    StackPanel animalPanel = new StackPanel
                    {
                        Margin = new Thickness(5),
                        HorizontalAlignment = HorizontalAlignment.Center
                    };

                    animalPanel.Children.Add(new TextBlock
                    {
                        Text = animal.Icon + " " + animal.Name,
                        FontSize = 18,
                        TextAlignment = TextAlignment.Center
                    });

                    if (animal.IsDead)
                    {
                        animalPanel.Children.Add(new TextBlock
                        {
                            Text = "Погибло",
                            Foreground = Brushes.Red,
                            FontWeight = FontWeights.Bold,
                            TextAlignment = TextAlignment.Center
                        });
                    }
                    else if (animal.IsProductReady)
                    {
                        animalPanel.Children.Add(new TextBlock
                        {
                            Text = animal.Icon + " " + animal.ProductName + " готовы к сбору!",
                            Foreground = Brushes.DarkGreen,
                            FontWeight = FontWeights.Bold,
                            TextAlignment = TextAlignment.Center
                        });

                        Button collectButton = new Button
                        {
                            Content = animal is Chicken
                                ? "Собрать яйца — " + animal.MilkingPrice + " ₽"
                                : "Подоить — " + animal.MilkingPrice + " ₽",
                            Width = 180,
                            Height = 34,
                            Margin = new Thickness(5),
                            Padding = new Thickness(8, 4, 8, 4),
                            FontSize = 13,
                            FontWeight = FontWeights.SemiBold,
                            Background = Brushes.SteelBlue,
                            Foreground = Brushes.White,
                            Cursor = System.Windows.Input.Cursors.Hand
                        };

                        collectButton.Click += (sender, e) =>
                        {
                            string message = _animalService.CollectProduct(animal);

                            UpdateBalanceText();
                            BuildPensUI();
                        };

                        animalPanel.Children.Add(collectButton);
                    }
                    else if (animal.IsIndicatorShown)
                    {
                        Button feedButton = new Button
                        {
                            Content = "Покормить — " + animal.FeedPrice + " ₽",
                            Width = 180,
                            Height = 34,
                            Margin = new Thickness(5),
                            Padding = new Thickness(8, 4, 8, 4),
                            FontSize = 13,
                            FontWeight = FontWeights.SemiBold,
                            Background = Brushes.ForestGreen,
                            Foreground = Brushes.White,
                            Cursor = System.Windows.Input.Cursors.Hand
                        };

                        feedButton.Click += (sender, e) =>
                        {
                            string message = _animalService.FeedAnimal(animal);

                            UpdateBalanceText();
                            BuildPensUI();
                        };

                        animalPanel.Children.Add(feedButton);
                    }
                    else
                    {
                        animalPanel.Children.Add(new TextBlock
                        {
                            Text = "Успешных кормлений: " + animal.FeedingCount +
                                   " / 2\nПопыток: " + animal.FeedingAttempts + " / 2",
                            TextAlignment = TextAlignment.Center
                        });
                    }

                    content.Children.Add(animalPanel);
                }

                Button settleButton = new Button
                {
                    Content = "Поселить животное",
                    Margin = new Thickness(5),
                    Padding = new Thickness(5),
                    Cursor = System.Windows.Input.Cursors.Hand,
                    Background = Brushes.ForestGreen,
                    Foreground = Brushes.White,
                    IsEnabled = pen.HasFreeSpace &&
                        (pen.Animals.Count == 0 ||
                         pen.Animals[0].GetType() ==
                         (GameData.AnimalsInventory.Count > 0
                            ? GameData.AnimalsInventory[0].GetType()
                            : pen.Animals[0].GetType()))
                };

                settleButton.Click += (sender, e) =>
                {
                    InventoryWindow invWindow = new InventoryWindow(penIndex);
                    invWindow.Owner = this;

                    if (invWindow.ShowDialog() == true)
                        BuildPensUI();
                };

                content.Children.Add(settleButton);

                Border penCard = new Border
                {
                    Width = 320,
                    MinHeight = 220,
                    Margin = new Thickness(5),
                    Padding = new Thickness(8),
                    Background = Brushes.LightGoldenrodYellow,
                    BorderBrush = Brushes.SaddleBrown,
                    BorderThickness = new Thickness(2),
                    CornerRadius = new CornerRadius(8),
                    Child = content
                };

                PensPanel.Children.Add(penCard);
            }

            Button addPenButton = new Button
            {
                Content = "+",
                Width = 260,
                Height = 140,
                FontSize = 48,
                Margin = new Thickness(8),
                Background = Brushes.LightGray,
                Foreground = Brushes.DarkGreen,
                BorderThickness = new Thickness(2),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            addPenButton.Click += BuyPen_Click;
            PensPanel.Children.Add(addPenButton);
        }



        // Создание карточки поля
        private FieldControls CreateFieldCard(int index)
        {
            FieldControls controls = new FieldControls
            {
                Index = index,

                PlantButton = new Button
                {
                    Content = "Посадить",
                    Tag = index.ToString(),
                    Height = 36,
                    MinWidth = 150,
                    Margin = new Thickness(5),
                    Padding = new Thickness(8, 4, 8, 4),
                    FontSize = 14,
                    FontWeight = FontWeights.SemiBold,
                    HorizontalAlignment = HorizontalAlignment.Center
                },

                StatusPanel = new StackPanel
                {
                    Visibility = Visibility.Collapsed
                },

                IconText = new TextBlock
                {
                    FontSize = 30,
                    TextAlignment = TextAlignment.Center
                },

                TimerText = new TextBlock
                {
                    FontSize = 14,
                    TextAlignment = TextAlignment.Center
                },

                WaterButton = new Button
                {
                    Content = "Полить — 5 ₽",
                    Tag = index.ToString(),
                    Width = 155,
                    Height = 32,
                    Margin = new Thickness(3),
                    FontSize = 13,
                    FontWeight = FontWeights.SemiBold
                },

                WeedButton = new Button
                {
                    Content = "Прополоть — 5 ₽",
                    Tag = index.ToString(),
                    Width = 155,
                    Height = 32,
                    Margin = new Thickness(3),
                    FontSize = 13,
                    FontWeight = FontWeights.SemiBold
                },

                HarvestButton = new Button
                {
                    Content = "Собрать урожай",
                    Tag = index.ToString(),
                    Width = 155,
                    Height = 32,
                    Margin = new Thickness(3),
                    FontSize = 13,
                    FontWeight = FontWeights.SemiBold,
                    Visibility = Visibility.Collapsed
                }
            };

            controls.PlantButton.Click += PlantWheat_Click;
            controls.WaterButton.Click += FieldWater_Click;
            controls.WeedButton.Click += FieldWeed_Click;
            controls.HarvestButton.Click += FieldHarvest_Click;
            controls.StatusPanel.Children.Add(controls.IconText);
            controls.StatusPanel.Children.Add(controls.WaterButton);
            controls.StatusPanel.Children.Add(controls.WeedButton);
            controls.StatusPanel.Children.Add(controls.HarvestButton);

            return controls;
        }

        // Внешний вид карточки поля
        private Border CreateFieldCardBorder(FieldControls controls)
        {
            Grid grid = new Grid();

            grid.Children.Add(controls.PlantButton);
            grid.Children.Add(controls.StatusPanel);

            return new Border
            {
                Width = 270,
                Height = 180,
                Margin = new Thickness(5),
                Padding = new Thickness(8),
                Background = Brushes.SandyBrown,
                BorderBrush = Brushes.SaddleBrown,
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(8),
                Child = grid
            };
        }

        // Игровой таймер
        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            foreach (Pen pen in GameData.Pens)
            {
                foreach (Animal animal in pen.Animals)
                {
                    _animalService.UpdateAnimal(animal);
                }
            }

            foreach (FieldControls controls in _fieldControls)
            {
                UpdateFieldUI(
                    controls.Index,
                    controls.PlantButton,
                    controls.StatusPanel,
                    controls.IconText,
                    controls.TimerText,
                    controls.WaterButton,
                    controls.WeedButton,
                    controls.HarvestButton
                );
            }

            BuildPensUI();
            UpdateBalanceText();
        }


        // Покупка нового поля
        private void BuyField_Click(object sender, RoutedEventArgs e)
        {
            int price = 60;

            MessageBoxResult result = MessageBox.Show(
                $"Купить новый участок за {price} ₽?",
                "Покупка участка",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result != MessageBoxResult.Yes)
                return;

            if (GameData.Balance < price)
            {
                MessageBox.Show("Недостаточно денег для покупки участка!");
                return;
            }

            GameData.Balance -= price;
            GameData.Fields.Add(new Field());

            BuildFieldsUI();
            UpdateBalanceText();

            MessageBox.Show("Новый участок куплен!");
        }

        // Покупка нового загона
        private void BuyPen_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Купить новый загон за " + GameData.PenPrice + " ₽?",
                "Покупка загона",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result != MessageBoxResult.Yes)
                return;

            string message = _animalService.BuyPen();

            UpdateBalanceText();
            BuildPensUI();

            MessageBox.Show(
                message,
                "Животноводство",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        // Обновление отображения растения
        private void UpdateFieldUI(
            int index,
            Button plantBtn,
            StackPanel statusPanel,
            TextBlock iconText,
            TextBlock timerText,
            Button waterBtn,
            Button weedBtn,
            Button harvestBtn)
        {
            var field = GameData.Fields[index];
            var plant = field.PlantedPlant;

            if (field.IsPlanted && plant != null)
            {
                plantBtn.Visibility = Visibility.Collapsed;
                statusPanel.Visibility = Visibility.Visible;

                List<string> notifications = _growthService.UpdatePlant(plant);

                foreach (string notification in notifications)
                {
                    var msg = new MessageWindow(notification);
                    msg.Owner = this;
                    msg.ShowDialog();
                }

                iconText.Text = plant.Icon;

                waterBtn.Visibility =
                    !plant.IsWatered && !plant.IsDead && !plant.IsReady
                    && (DateTime.Now - plant.PlantTime).TotalSeconds >= plant.WaterNeededAt
                        ? Visibility.Visible
                        : Visibility.Collapsed;

                weedBtn.Visibility =
                    !plant.IsWeeded && !plant.IsDead && !plant.IsReady
                    && (DateTime.Now - plant.PlantTime).TotalSeconds >= plant.WeedNeededAt
                        ? Visibility.Visible
                        : Visibility.Collapsed;

                if (plant.IsDead || plant.IsReady)
                {
                    waterBtn.Visibility = Visibility.Collapsed;
                    weedBtn.Visibility = Visibility.Collapsed;
                    harvestBtn.Visibility = Visibility.Visible;
                }
                else
                {
                    harvestBtn.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                plantBtn.Visibility = Visibility.Visible;
                statusPanel.Visibility = Visibility.Collapsed;
            }
        }

        // Полив растения


        private void FieldWater_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string fieldStr)
            {
                int fieldIndex = int.Parse(fieldStr);

                var plant = GameData.Fields[fieldIndex].PlantedPlant; //Полиморфизм - позволяет работать с объектами разных классов через общий базовый тип.
                                                                      //Переменная plant имеет общий тип Plant. При этом фактически в ней может находиться объект Wheat или Corn.

                if (plant != null)
                {
                    _plantService.WaterPlant(plant); //Абстракция — выделение главных характеристик объекта и сокрытие ненужных для пользователя деталей реализации.игрок нажимает кнопку «Полить».
                                                     //Ему не нужно знать, как внутри программы проверяется стоимость полива, изменяется состояние растения и обновляется баланс.
                    UpdateBalanceText();
                }
            }
        }



        // Прополка растения
        private void FieldWeed_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string fieldStr)
            {
                int fieldIndex = int.Parse(fieldStr);

                var plant = GameData.Fields[fieldIndex].PlantedPlant;

                if (plant != null)
                {
                    _plantService.WeedPlant(plant);
                    UpdateBalanceText();
                }
            }
        }


        // Сбор урожая
        private void FieldHarvest_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string fieldStr)
            {
                int fieldIndex = int.Parse(fieldStr);

                var field = GameData.Fields[fieldIndex];

                string message = _plantService.HarvestPlant(field);

                var msg = new MessageWindow(message);
                msg.Owner = this;
                msg.ShowDialog();
            }
        }

        // Открытие инвентаря
        private void InventoryButton_Click(object sender, RoutedEventArgs e)
        {
            bool isEmpty =
                GameData.SeedsInventory.Count == 0 &&
                GameData.GoodHarvest.Count == 0 &&
                GameData.BadHarvest.Count == 0;

            InventoryWindow invWindow = new InventoryWindow(isEmpty);
            invWindow.Owner = this;
            invWindow.ShowDialog();

            UpdateBalanceText();
        }

        // Открытие магазина
        private void ShopButton_Click(object sender, RoutedEventArgs e)
        {
            ShopWindow shopWindow = new ShopWindow();
            shopWindow.Owner = this;
            shopWindow.ShowDialog();

            UpdateBalanceText();
        }

        // Игрок сначала выбирает поле, затем семена в открывшемся инвентаре.
        private void PlantWheat_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not string fieldText ||
                !int.TryParse(fieldText, out int fieldIndex))
                return;

            if (fieldIndex < 0 || fieldIndex >= GameData.Fields.Count || GameData.Fields[fieldIndex].IsPlanted)
                return;

            InventoryWindow inventory = new InventoryWindow(fieldIndex, true);
            inventory.Owner = this;
            inventory.ShowDialog();

            BuildFieldsUI();
            UpdateBalanceText();
        }
    }
}
