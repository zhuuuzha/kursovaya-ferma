
using System.Windows;

namespace Курсовая123
{
    public partial class ShopWindow : Window
    {
        private EconomyService _economyService = new EconomyService();
        private AnimalService _animalService = new AnimalService();

        public ShopWindow()
        {
            InitializeComponent();
        }

        private void BuyWheat_Click(object sender, RoutedEventArgs e)
        {
            ShowMessage(_economyService.BuySeed("Пшеница"));
        }

        private void BuyCorn_Click(object sender, RoutedEventArgs e)
        {
            ShowMessage(_economyService.BuySeed("Кукуруза"));
        }

        private void BuyCow_Click(object sender, RoutedEventArgs e)
        {
            ShowMessage(_animalService.BuyCow());
        }

        private void BuyChicken_Click(object sender, RoutedEventArgs e)
        {
            ShowMessage(_animalService.BuyChicken());
        }

        private void ShowMessage(string message)
        {
            var msg = new MessageWindow(message);
            msg.Owner = this;
            msg.ShowDialog();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
