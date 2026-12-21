using System;

namespace Курсовая123
{
    public abstract class Plant
    {
        // Индивидуальные характеристики конкретного растения
        public abstract string SeedType { get; }
        public abstract int BaseSalePrice { get; }
        public abstract string MatureIcon { get; }

        // Общие характеристики всех растений
        public DateTime PlantTime { get; set; }
        public int TotalGrowthSeconds { get; protected set; }

        public bool IsWatered { get; set; } = false;
        public bool IsWeeded { get; set; } = false;

        public int MissedCareCount { get; set; } = 0;

        public int WaterNeededAt { get; set; }
        public int WeedNeededAt { get; set; }

        public bool WaterShown { get; set; } = false;
        public bool WeedShown { get; set; } = false;

        public DateTime? WaterIndicatorShownTime { get; set; }
        public DateTime? WeedIndicatorShownTime { get; set; }

        public bool IsDead => MissedCareCount >= 2;

        public bool IsReady =>
            DateTime.Now >= PlantTime.AddSeconds(TotalGrowthSeconds)
            && !IsDead;
        public PlantState State
        {
            get
            {
                if (IsDead)
                    return PlantState.Dead;

                if (IsReady)
                    return PlantState.Ready;

                return PlantState.Growing;
            }
        }

        public string TimeLeft
        {
            get
            {
                if (IsDead) return "Мертво";
                if (IsReady) return "Созрело!";

                var remaining =
                    PlantTime.AddSeconds(TotalGrowthSeconds) - DateTime.Now;

                if (remaining.TotalSeconds < 0) return "0:00";

                return $"{remaining.Minutes}:{remaining.Seconds:D2}";
            }
        }

        public string Icon
        {
            get
            {
                if (IsDead) return "🥀";
                if (IsReady) return MatureIcon;

                double elapsed =
                    (DateTime.Now - PlantTime).TotalSeconds;

                double percent =
                    (elapsed / TotalGrowthSeconds) * 100;

                if (percent < 33) return "🌱";
                if (percent < 66) return "🌿";

                return MatureIcon;
            }
        }

        public int SalePrice
        {
            get
            {
                if (IsDead) return 0;

                if (MissedCareCount == 1)
                    return BaseSalePrice / 2;

                return BaseSalePrice;
            }
        }
    }
}