
using System.Collections.Generic;

namespace Курсовая123
{
    // Хранит общие данные игры
    public static class GameData
    {
        public static bool AnimalsUnlocked { get; set; } = false;

        private static int _balance = 100;

        public static int Balance
        {
            get => _balance;
            set
            {
                _balance = value;

                if (_balance >= 1000)
                {
                    AnimalsUnlocked = true;
                }
            }
        }
        public static Dictionary<string, int> SeedsInventory { get; set; } = new Dictionary<string, int>();
        public static Dictionary<string, int> GoodHarvest { get; set; } = new Dictionary<string, int>();
        public static Dictionary<string, int> BadHarvest { get; set; } = new Dictionary<string, int>();

        public static List<Field> Fields { get; set; } = new List<Field>
        {
            new Field(),
            new Field(),
            new Field()
        };

        // Животноводство

        public static int PenPrice { get; set; } = 300;
        public static List<Animal> AnimalsInventory { get; set; } = new List<Animal>();
        public static List<Pen> Pens { get; set; } = new List<Pen>();
        // Молоко: ключ — цена за единицу, значение — количество
        public static Dictionary<int, int> MilkInventory { get; set; } = new Dictionary<int, int>();
        public static Dictionary<int, int> EggInventory { get; set; } = new Dictionary<int, int>();
    }
}
