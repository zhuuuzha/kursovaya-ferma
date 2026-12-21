
namespace Курсовая123
{// пшеница неследник растения
    public class Wheat : Plant
    {
        public override string SeedType => "Пшеница";

        public override int BaseSalePrice => 50;

        public override string MatureIcon => "🌾";

        public Wheat()
        {
            TotalGrowthSeconds = 60;
        }
    }
}
