
using System;
using System.Collections.Generic;

namespace Курсовая123
{
    public class GrowthService
    {
        // Следит за ростом растений и пропущенным уходом.
        public List<string> UpdatePlant(Plant plant)
        {
            List<string> notifications = new List<string>();

            if (plant == null || plant.IsDead || plant.IsReady)
                return notifications;

            double elapsed = (DateTime.Now - plant.PlantTime).TotalSeconds;

            // Проверяем необходимость полива
            bool waterMissed = UpdateCare(
                elapsed,
                plant.WaterNeededAt,
                plant.IsWatered,
                plant.WaterShown,
                plant.WaterIndicatorShownTime,
                () =>
                {
                    plant.WaterShown = true;
                    plant.WaterIndicatorShownTime = DateTime.Now;
                },
                () =>
                {
                    plant.IsWatered = true;
                    plant.MissedCareCount++;
                }
            );

            if (waterMissed)
                notifications.Add($"Вы не полили {plant.SeedType}! Цена упадет.");

            // Проверяем необходимость прополки
            bool weedMissed = UpdateCare(
                elapsed,
                plant.WeedNeededAt,
                plant.IsWeeded,
                plant.WeedShown,
                plant.WeedIndicatorShownTime,
                () =>
                {
                    plant.WeedShown = true;
                    plant.WeedIndicatorShownTime = DateTime.Now;
                },
                () =>
                {
                    plant.IsWeeded = true;
                    plant.MissedCareCount++;
                }
            );

            if (weedMissed)
                notifications.Add($"Вы не пропололи {plant.SeedType}! Цена упадет.");

            return notifications;
        }

        // Общая логика появления индикатора и пропуска ухода.
        private bool UpdateCare(
            double elapsed,
            int neededAt,
            bool isDone,
            bool isShown,
            DateTime? shownTime,
            Action showIndicator,
            Action markMissed)
        {
            if (elapsed < neededAt || isDone)
                return false;

            if (!isShown)
            {
                showIndicator();
                return false;
            }

            if (shownTime.HasValue &&
                (DateTime.Now - shownTime.Value).TotalSeconds > 10)
            {
                markMissed();
                return true;
            }

            return false;
        }
    }
}
