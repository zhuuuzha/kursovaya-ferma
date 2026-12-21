
namespace Курсовая123
{// кукуруза неследник растения
    public class Corn : Plant
    {
        public override string SeedType => "Кукуруза";

        public override int BaseSalePrice => 70;

        public override string MatureIcon => "🌽";

        public Corn()
        {
            TotalGrowthSeconds = 90;
        }
    }
}
