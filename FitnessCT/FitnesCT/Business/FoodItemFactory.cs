using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using FitnessCT.Data;


namespace FitnessCT.Business
{
    public static class FoodItemFactory
    {
       
        public static FoodItem CreateUserFoodItem(
            string name,
            string portion,
            int caloriesPerUnit,
            int userId)
        {
            int nextId = FoodItem.GetNextFoodItemID();

            return new FoodItem(
                nextId,
                name,
                portion,
                caloriesPerUnit,
                userId,
                1          //1 = active
            );
        }
    }
}