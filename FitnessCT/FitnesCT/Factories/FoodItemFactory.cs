using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace FitnessCT.Factories
{
    public interface IFoodItemFactory
    {
        FoodItem CreateUserFoodItem(string foodName, string portion, int caloriesPerUnit, int userId);
    }

    public class FoodItemFactory : IFoodItemFactory
    {
        public FoodItem CreateUserFoodItem(string foodName, string portion, int caloriesPerUnit, int userId)
        {
            // Centralise how IDs / status are chosen
            int newId = FoodItem.GetNextFoodItemID();
            int itemStatusId = 1; // 1 = Active user-defined item

            return new FoodItem(
                newId,
                foodName,
                portion,
                caloriesPerUnit,
                userId,
                itemStatusId
            );
        }
    }
}
}