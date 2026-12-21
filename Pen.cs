
using System.Collections.Generic;

namespace Курсовая123
{//загон
    public class Pen
    {
        public int Capacity { get; } = 3;

        public List<Animal> Animals { get; set; } = new List<Animal>();

        // Проверяем, есть ли свободное место
        public bool HasFreeSpace => Animals.Count < Capacity;

        // Проверяем, можно ли добавить животное
        public bool CanAddAnimal(Animal animal)
        {
            if (!HasFreeSpace)
                return false;

            if (Animals.Count == 0)
                return true;

            return Animals[0].GetType() == animal.GetType();
        }

        // Добавляем животное в загон
        public bool AddAnimal(Animal animal)
        {
            if (!CanAddAnimal(animal))
                return false;

            Animals.Add(animal);
            return true;
        }
    }
}
