
namespace Курсовая123
{
    public class Chicken : Animal
    {
        public override string Name => "Курица";
        public override int PurchasePrice => 60;
        public override int FeedPrice => 10;
        public override int MilkingPrice => 5;
        public override int ProductPrice => 120;
        public override string ProductName => "Яйца";
        public override string Icon => "🐔";

        // Особые параметры курицы
        public override int FeedingIntervalSeconds => 10;
        public override int FeedingTimeLimitSeconds => 8;
        public override int ProductCollectionTimeLimitSeconds => 12;
    }
}
