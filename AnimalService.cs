
using System;
using System.Collections.Generic;

namespace Курсовая123
{
    public class AnimalService
    {
        private const int FeedingsPerCycle = 2;
        private const int MaxProductCycles = 6;

        // Покупка загона
        public string BuyPen()
        {
            if (!GameData.AnimalsUnlocked)
                return "Животноводство ещё не открыто!";

            if (GameData.Balance < GameData.PenPrice)
                return "Недостаточно денег для покупки загона!";

            GameData.Balance -= GameData.PenPrice;
            GameData.Pens.Add(new Pen());

            return "Вы купили новый загон!";
        }

        // Покупка коровы
        public string BuyCow()
        {
            if (!GameData.AnimalsUnlocked)
                return "Животноводство ещё не открыто!";

            Cow cow = new Cow();

            if (GameData.Balance < cow.PurchasePrice)
                return "Недостаточно денег для покупки коровы!";

            GameData.Balance -= cow.PurchasePrice;
            GameData.AnimalsInventory.Add(cow);

            return "Вы купили корову! Она добавлена в инвентарь животных.";
        }

        // Покупка курицы
        public string BuyChicken()
        {
            if (!GameData.AnimalsUnlocked)
                return "Животноводство ещё не открыто!";

            Chicken chicken = new Chicken();

            if (GameData.Balance < chicken.PurchasePrice)
                return "Недостаточно денег для покупки курицы!";

            GameData.Balance -= chicken.PurchasePrice;
            GameData.AnimalsInventory.Add(chicken);

            return "Вы купили курицу! Она добавлена в инвентарь животных.";
        }

        // Кормление животного
        public string FeedAnimal(Animal animal)
        {
            if (animal.IsDead)
                return "Это животное погибло!";

            if (animal.IsProductReady)
                return $"{animal.ProductName} уже готовы к сбору!";

            if (!animal.IsIndicatorShown)
                return "Сейчас животное не нуждается в кормлении!";

            if (animal.FeedingAttempts >= FeedingsPerCycle)
                return "В этом цикле больше нет возможностей для кормления!";

            if (GameData.Balance < animal.FeedPrice)
                return "Недостаточно денег для покупки корма!";

            GameData.Balance -= animal.FeedPrice;

            animal.FeedingCount++;
            animal.FeedingAttempts++;

            animal.IsIndicatorShown = false;
            animal.IndicatorShownTime = null;

            if (animal.FeedingAttempts >= FeedingsPerCycle)
            {
                MakeProductReadyOrAnimalDead(animal);
            }
            else
            {
                animal.NextFeedingTime =
                    DateTime.Now.AddSeconds(animal.FeedingIntervalSeconds);
            }

            return animal.IsDead
                ? "Животное погибло."
                : animal.IsProductReady
                    ? $"{animal.ProductName} готовы к сбору!"
                    : "Животное покормлено!";
        }

        // Старое название метода оставлено для совместимости с коровой
        public string MilkAnimal(Animal animal)
        {
            return CollectProduct(animal);
        }

        // Сбор продукции: молока или яиц
        public string CollectProduct(Animal animal)
        {
            if (animal.IsDead)
                return "Это животное погибло!";

            if (!animal.IsProductReady)
                return $"{animal.ProductName} ещё не готовы!";

            if (GameData.Balance < animal.MilkingPrice)
                return "Недостаточно денег для сбора продукции!";

            GameData.Balance -= animal.MilkingPrice;

            int productPrice =
                animal.FeedingCount >= FeedingsPerCycle
                ? animal.ProductPrice
                : animal.ProductPrice / 3;

            Dictionary<int, int> inventory;

            if (animal is Chicken)
                inventory = GameData.EggInventory;
            else
                inventory = GameData.MilkInventory;

            if (!inventory.ContainsKey(productPrice))
                inventory[productPrice] = 0;

            inventory[productPrice]++;

            animal.CompletedMilkingCount++;

            string productName = animal.ProductName;

            if (animal.CompletedMilkingCount >= MaxProductCycles)
            {
                foreach (Pen pen in GameData.Pens)
                    pen.Animals.Remove(animal);

                return $"{productName} собраны! Животное завершило свой путь на ферме.";
            }

            ResetFeedingCycle(animal);

            animal.NextFeedingTime =
                DateTime.Now.AddSeconds(animal.FeedingIntervalSeconds);

            return $"{productName} добавлены в инвентарь!";
        }

        // Обновление состояния животного
        public void UpdateAnimal(Animal animal)
        {
            if (animal.IsDead)
                return;

            // Если продукцию не собрали вовремя
            if (animal.IsProductReady)
            {
                if (animal.ProductReadyTime.HasValue &&
                    (DateTime.Now - animal.ProductReadyTime.Value).TotalSeconds
                    >= animal.ProductCollectionTimeLimitSeconds)
                {
                    ResetFeedingCycle(animal);

                    animal.NextFeedingTime =
                        DateTime.Now.AddSeconds(animal.FeedingIntervalSeconds);
                }

                return;
            }

            if (!animal.NextFeedingTime.HasValue)
                return;

            // Появление индикатора кормления
            if (!animal.IsIndicatorShown &&
                DateTime.Now >= animal.NextFeedingTime.Value)
            {
                animal.IsIndicatorShown = true;
                animal.IndicatorShownTime = DateTime.Now;
            }

            // Если время на кормление истекло
            if (animal.IsIndicatorShown &&
                animal.IndicatorShownTime.HasValue &&
                (DateTime.Now - animal.IndicatorShownTime.Value).TotalSeconds
                >= animal.FeedingTimeLimitSeconds)
            {
                animal.IsIndicatorShown = false;
                animal.IndicatorShownTime = null;

                animal.FeedingAttempts++;
                animal.MissedFeedingCount++;

                if (animal.FeedingAttempts >= FeedingsPerCycle)
                {
                    MakeProductReadyOrAnimalDead(animal);
                }
                else
                {
                    animal.NextFeedingTime =
                        DateTime.Now.AddSeconds(animal.FeedingIntervalSeconds);
                }
            }
        }

        // Проверка результата двух попыток кормления
        private void MakeProductReadyOrAnimalDead(Animal animal)
        {
            animal.NextFeedingTime = null;
            animal.IsIndicatorShown = false;
            animal.IndicatorShownTime = null;

            // Если животное не кормили ни разу — оно погибает
            if (animal.FeedingCount == 0)
            {
                animal.IsDead = true;
                animal.IsProductReady = false;
                animal.ProductReadyTime = null;
                return;
            }

            // Если было хотя бы одно кормление — продукция готова
            animal.IsProductReady = true;
            animal.ProductReadyTime = DateTime.Now;
        }

        // Начало нового цикла
        private void ResetFeedingCycle(Animal animal)
        {
            animal.FeedingCount = 0;
            animal.FeedingAttempts = 0;
            animal.MissedFeedingCount = 0;

            animal.IsProductReady = false;
            animal.ProductReadyTime = null;

            animal.IsIndicatorShown = false;
            animal.IndicatorShownTime = null;
        }
    }
}
