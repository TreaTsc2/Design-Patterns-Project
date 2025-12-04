using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using FitnessCT.Data;

namespace FitnessCT.Business
{
    public class MealService
    {
        private readonly MealRepository _mealRepository;

        public MealService()
        {
            _mealRepository = new MealRepository();
        }

        public event EventHandler<DailyCaloriesChangedEventArgs> DailyCaloriesChanged;

        public DataSet GetDailyIntake(int userId, DateTime date)
        {
            return _mealRepository.GetDailyIntake(userId, date);
        }

        private void OnDailyCaloriesChanged(int userId, DateTime date) //Helper for observer methhod
        {
            DailyCaloriesChanged?.Invoke(
                this,
                new DailyCaloriesChangedEventArgs(userId, date)
            );
        }


        public int GetTotalCaloriesForDay(int userId, DateTime date)
        {
            return _mealRepository.GetTotalCaloriesForDay(userId, date);
        }

        public void NotifyDailyCaloriesChanged(int userId, DateTime date)
        {
            OnDailyCaloriesChanged(userId, date);
        }


        public bool UpdateIntakeDetails(
        int intakeID,
        decimal portionSize,
        int mealTypeID,
        int calories,
        int userId,
        DateTime intakeDate)
        {
            bool ok = _mealRepository.UpdateIntakeDetails(intakeID, portionSize, mealTypeID, calories);

            if (ok)
            {
                OnDailyCaloriesChanged(userId, intakeDate);
                
            }

            return ok;
        }

    }
}