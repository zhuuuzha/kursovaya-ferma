
namespace Курсовая123
{
    public class Cow : Animal
    {
        public override string Name => "Корова";

        public override int PurchasePrice => 100;

        public override int FeedPrice => 25;
        public override int MilkingPrice => 25;

        public override int ProductPrice => 300;

        public override string ProductName => "Молоко";

        public override string Icon => "🐄";
    }
}
