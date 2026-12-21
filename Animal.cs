
using System;

namespace Курсовая123
{
    public abstract class Animal
    {
        public abstract string Name { get; }
        public abstract int PurchasePrice { get; }
        public abstract int FeedPrice { get; }
        public abstract int MilkingPrice { get; }
        public abstract int ProductPrice { get; }
        public abstract string ProductName { get; }
        public abstract string Icon { get; }

        // Время для конкретного животного
        public virtual int FeedingIntervalSeconds => 15;
        public virtual int FeedingTimeLimitSeconds => 10;
        public virtual int ProductCollectionTimeLimitSeconds => 10;

        // Состояние животного
        public DateTime? NextFeedingTime { get; set; }
        public int CompletedMilkingCount { get; set; } = 0;
        public bool IsDead { get; set; } = false;

        // Кормление
        public int FeedingCount { get; set; } = 0;
        public int FeedingAttempts { get; set; } = 0;
        public int MissedFeedingCount { get; set; } = 0;

        // Продукция
        public bool IsProductReady { get; set; } = false;
        public DateTime? ProductReadyTime { get; set; }

        // Индикатор кормления
        public DateTime? IndicatorShownTime { get; set; }
        public bool IsIndicatorShown { get; set; } = false;

        public bool HasRemainingCycles =>
            CompletedMilkingCount < 6 && !IsDead;
    }
}
