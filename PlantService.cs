
namespace Курсовая123
{//обрабатывает действия игрока с растениями.
    public class PlantService
    {
        // Полив растения
        public string WaterPlant(Plant plant)
        {
            if (plant.IsDead || plant.IsReady)
                return "Это растение нельзя полить!";

            if (plant.IsWatered)
                return "Растение уже полито!";

            int price = 5;

            if (GameData.Balance < price)
                return "Недостаточно денег для полива!";

            GameData.Balance -= price;
            plant.IsWatered = true;

            return "Вы полили растение!";
        }

        // Прополка растения
        public string WeedPlant(Plant plant)
        {
            if (plant.IsDead || plant.IsReady)
                return "Это растение нельзя прополоть!";

            if (plant.IsWeeded)
                return "Растение уже прополото!";

            int price = 5;

            if (GameData.Balance < price)
                return "Недостаточно денег для прополки!";

            GameData.Balance -= price;
            plant.IsWeeded = true;

            return "Вы пропололи растение!";
        }

        // Сбор урожая или удаление погибшего растения
        public string HarvestPlant(Field field)
        {
            Plant? plant = field.PlantedPlant;

            if (plant == null)
                return "На этом поле ничего нет!";

            if (plant.IsDead)
            {
                field.PlantedPlant = null;
                return "Растение погибло. Вы убрали его с поля.";
            }

            if (!plant.IsReady)
                return "Растение ещё не созрело!";

            if (plant.MissedCareCount == 0)
            {
                if (!GameData.GoodHarvest.ContainsKey(plant.SeedType))
                    GameData.GoodHarvest[plant.SeedType] = 0;

                GameData.GoodHarvest[plant.SeedType]++;

                field.PlantedPlant = null;

                return $"Вы собрали отличный {plant.SeedType}!";
            }
            else
            {
                if (!GameData.BadHarvest.ContainsKey(plant.SeedType))
                    GameData.BadHarvest[plant.SeedType] = 0;

                GameData.BadHarvest[plant.SeedType]++;

                field.PlantedPlant = null;

                return $"Вы собрали испорченный {plant.SeedType}. Цена будет ниже.";
            }
        }
    }
}
