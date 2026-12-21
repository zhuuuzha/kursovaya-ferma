
namespace Курсовая123
{// модель поля
    public class Field
    {
        public Plant? PlantedPlant { get; set; }

        public bool IsPlanted => PlantedPlant != null;
    }
}
