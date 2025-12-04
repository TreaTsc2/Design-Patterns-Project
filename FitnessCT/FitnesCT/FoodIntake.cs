using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace FitnessCT
{
    class FoodIntake
    {
        private int intakeID;
        private DateTime intakeDate;
        private int mealTypeID;
        private decimal portionSize;
        private int userID;
        private int foodItemID;
        private int calories;

        // Default constructor
        public FoodIntake()
        {
            this.intakeID = 0;
            this.intakeDate = DateTime.MinValue;
            this.mealTypeID = 0;
            this.portionSize = 0.0m;
            this.userID = 0;
            this.foodItemID = 0;
            this.calories = 0;
        }

        // Parameterized constructor
        public FoodIntake(int intakeID, DateTime intakeDate, int mealTypeID, decimal portionSize, int userID, int foodItemID, int calories)
        {
            this.intakeID = intakeID;
            this.intakeDate = intakeDate;
            this.mealTypeID = mealTypeID;
            this.portionSize = portionSize;
            this.userID = userID;
            this.foodItemID = foodItemID;
            this.calories = calories;
        }

        // Getters
        public int GetIntakeID() => this.intakeID;
        public DateTime GetIntakeDate() => this.intakeDate;
        public int GetMealTypeID() => this.mealTypeID;
        public decimal GetPortionSize() => this.portionSize;
        public int GetUserID() => this.userID;
        public int GetFoodItemID() => this.foodItemID;
        public int GetCalories() => this.calories;

        // Setters
        public void SetIntakeID(int intakeID) => this.intakeID = intakeID;
        public void SetIntakeDate(DateTime intakeDate) => this.intakeDate = intakeDate;
        public void SetMealTypeID(int mealTypeID) => this.mealTypeID = mealTypeID;
        public void SetPortionSize(decimal portionSize) => this.portionSize = portionSize;
        public void SetUserID(int userID) => this.userID = userID;
        public void SetFoodItemID(int foodItemID) => this.foodItemID = foodItemID;
        public void SetCalories(int calories) => this.calories = calories;

        // Sel methods

        public void AddFoodIntake()
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string sqlQuery = @"INSERT INTO FoodIntake (IntakeDate, MealTypeID, PortionSize, UserID, FoodItemID, Calories)
                                    VALUES (@IntakeDate, @MealTypeID, @PortionSize, @UserID, @FoodItemID, @Calories)";

                SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                cmd.Parameters.AddWithValue("@IntakeDate", this.intakeDate);
                cmd.Parameters.AddWithValue("@MealTypeID", this.mealTypeID);
                cmd.Parameters.AddWithValue("@PortionSize", this.portionSize);
                cmd.Parameters.AddWithValue("@UserID", this.userID);
                cmd.Parameters.AddWithValue("@FoodItemID", this.foodItemID);
                cmd.Parameters.AddWithValue("@Calories", this.calories);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error adding food intake: " + ex.Message);
                }
            }
        }

        public static int GetNextIntakeID()
        {
            int nextId = 1;
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string sqlQuery = "SELECT ISNULL(MAX(IntakeID), 0) + 1 FROM FoodIntake";
                SqlCommand cmd = new SqlCommand(sqlQuery, conn);

                try
                {
                    conn.Open();
                    nextId = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error getting next intake ID: " + ex.Message);
                }
            }
            return nextId;
        }

        public static int GetCalories(decimal portionSize, int caloriesPerPortion)
        {
            decimal totalCalories = portionSize * caloriesPerPortion;
            return Convert.ToInt32(totalCalories);
        }

        public static DataSet getDailyIntake(int userId, DateTime theDate)
        {
            DataSet ds = new DataSet();

            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string sqlQuery = @"SELECT mt.MealTypeName AS [Meal],
                                           f.FoodName AS [Food Item],
                                           fi.PortionSize AS [Portion],
                                           fi.Calories AS [Calories in Meal]
                                    FROM FoodIntake fi
                                    JOIN FoodItems f ON fi.FoodItemID = f.FoodItemID
                                    JOIN MealType mt ON fi.MealTypeID = mt.MealTypeID
                                    WHERE fi.UserID = @UserID
                                      AND CAST(fi.IntakeDate AS DATE) = @IntakeDate
                                    ORDER BY fi.MealTypeID";

                SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@IntakeDate", theDate.Date);

                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds, "FoodIntake");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error loading daily intake: " + ex.Message);
                }
            }

            return ds;
        }

        public static int GetTotalCaloriesForDay(int userId, DateTime theDate)
        {
            int result = 0;

            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = @"SELECT SUM(Calories)
                                 FROM FoodIntake
                                 WHERE UserID = @UserID AND CAST(IntakeDate AS DATE) = @IntakeDate";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@IntakeDate", theDate.Date);

                try
                {
                    conn.Open();
                    object resultObj = cmd.ExecuteScalar();
                    if (resultObj != DBNull.Value && resultObj != null)
                    {
                        result = Convert.ToInt32(resultObj);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error calculating total calories: " + ex.Message);
                }
            }

            Console.WriteLine("Total Calories returned: " + result);
            return result;
        }

        public static int GetFoodItemFromIntake(int intakeID)
        {
            int foodItemID = 0;

            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = "SELECT FoodItemID FROM FoodIntake WHERE IntakeID = @IntakeID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IntakeID", intakeID);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        foodItemID = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error getting food item from intake: " + ex.Message);
                }
            }

            return foodItemID;
        }

        public static bool DeleteFoodIntake(int intakeID)
        {
            bool result = false;

            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = "DELETE FROM FoodIntake WHERE IntakeID = @IntakeID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IntakeID", intakeID);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    result = rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error deleting food intake: " + ex.Message);
                }
            }

            return result;
        }


    }
}
