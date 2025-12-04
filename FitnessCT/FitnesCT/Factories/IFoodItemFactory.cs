using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace FitnessCT
{
    public interface IFoodItemFactory
    {
        FoodItem CreateCustomFoodItem(string name, string portion, int caloriesPerUnit, int userId);
        FoodItem CreateDefaultFoodItem(string name, string portion, int caloriesPerUnit);
    }
}
