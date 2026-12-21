
namespace Курсовая123
{
    public class EconomyService
    {
        public string BuySeed(string seedType)
        {
            int price;

            // Определяем стоимость семян
            switch (seedType)
            {
                case "Пшеница":
                    price = 20;
                    break;

                case "Кукуруза":
                    price = 30;
                    break;

                default:
                    return "Такого товара нет в магазине!";
            }

            // Проверяем баланс
            if (GameData.Balance < price)
                return "У вас недостаточно денег!";

            // Списываем деньги
            GameData.Balance -= price;

            // Добавляем семена в инвентарь
            if (GameData.SeedsInventory.ContainsKey(seedType))
                GameData.SeedsInventory[seedType]++;
            else
                GameData.SeedsInventory[seedType] = 1;

            return $"Вы купили семена: {seedType}! (Остаток: {GameData.Balance} ₽)";
        }
    }
}
