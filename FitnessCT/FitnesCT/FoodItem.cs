using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace FitnessCT
{
    public class FoodItem
    {
        private int foodItemID;
        private string foodName;
        private string portion;
        private int caloriesPerUnit;
        private int userID;
        private int itemStatusID;

        public FoodItem()
        {
            this.foodItemID = 0;
            this.foodName = "";
            this.portion = "";
            this.caloriesPerUnit = 0;
            this.userID = 0;
            this.itemStatusID = 0;
        }

        public FoodItem(int foodItemID, string foodName, string portion, int caloriesPerUnit, int userID, int itemStatusID)
        {
            this.foodItemID = foodItemID;
            this.foodName = foodName;
            this.portion = portion;
            this.caloriesPerUnit = caloriesPerUnit;
            this.userID = userID;
            this.itemStatusID = itemStatusID;
        }

        // Getters
        public int GetFoodItemID() => this.foodItemID;
        public string GetFoodName() => this.foodName;
        public string GetPortion() => this.portion;
        public decimal GetCaloriesPerUnit() => this.caloriesPerUnit;
        public int GetUserID() => this.userID;
        public int GetItemStatusID() => this.itemStatusID;

        // Setters
        public void SetFoodItemID(int foodItemID) => this.foodItemID = foodItemID;
        public void SetFoodName(string foodName) => this.foodName = foodName;
        public void SetPortion(string portion) => this.portion = portion;
        public void SetCaloriesPerUnit(int caloriesPerUnit) => this.caloriesPerUnit = caloriesPerUnit;
        public void SetUserID(int userID) => this.userID = userID;
        public void SetItemStatusID(int itemStatusID) => this.itemStatusID = itemStatusID;

        // --- SQL METHODS ---

        public void AddFoodItem()
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string sqlQuery = @"INSERT INTO FoodItems 
                                    (FoodName, Portion, CaloriesPerUnit, UserID, ItemStatusID)
                                    VALUES (@FoodName, @Portion, @CaloriesPerUnit, @UserID, @ItemStatusID)";

                SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                cmd.Parameters.AddWithValue("@FoodName", this.foodName);
                cmd.Parameters.AddWithValue("@Portion", this.portion);
                cmd.Parameters.AddWithValue("@CaloriesPerUnit", this.caloriesPerUnit);
                cmd.Parameters.AddWithValue("@UserID", this.userID == 0 ? (object)DBNull.Value : this.userID);
                cmd.Parameters.AddWithValue("@ItemStatusID", this.itemStatusID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    Console.WriteLine("Food item added successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error adding food item: " + ex.Message);
                }
            }
        }

        public static int GetNextFoodItemID()
        {
            int nextId = 1;
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string sqlQuery = "SELECT ISNULL(MAX(FoodItemID), 0) + 1 FROM FoodItems";
                SqlCommand cmd = new SqlCommand(sqlQuery, conn);

                try
                {
                    conn.Open();
                    nextId = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error getting next food item ID: " + ex.Message);
                }
            }

            return nextId;
        }

        public static string GetPortionNameFromFoodItem(int foodItemID)
        {
            string portionName = "";

            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = "SELECT Portion FROM FoodItems WHERE FoodItemID = @FoodItemID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FoodItemID", foodItemID);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        portionName = Convert.ToString(result);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error retrieving portion name: " + ex.Message);
                }
            }

            return portionName;
        }

        public static bool DeleteFoodItem(int foodItemID)
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = "UPDATE FoodItems SET ItemStatusID = 2 WHERE FoodItemID = @FoodItemID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FoodItemID", foodItemID);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error deleting food item: " + ex.Message);
                    return false;
                }
            }
        }

        public static bool UpdateItemDetails(int foodItemID, string foodNameUpdate, int caloriesPerUnitUpdate, string portionUpdate)
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                StringBuilder sqlStatement = new StringBuilder("UPDATE FoodItems SET ");
                bool addComma = false;

                if (!string.IsNullOrEmpty(foodNameUpdate))
                {
                    sqlStatement.Append("FoodName = @FoodName");
                    addComma = true;
                }

                if (caloriesPerUnitUpdate > 0)
                {
                    if (addComma) sqlStatement.Append(", ");
                    sqlStatement.Append("CaloriesPerUnit = @CaloriesPerUnit");
                    addComma = true;
                }

                if (!string.IsNullOrEmpty(portionUpdate))
                {
                    if (addComma) sqlStatement.Append(", ");
                    sqlStatement.Append("Portion = @Portion");
                }

                sqlStatement.Append(" WHERE FoodItemID = @FoodItemID");

                SqlCommand cmd = new SqlCommand(sqlStatement.ToString(), conn);
                cmd.Parameters.AddWithValue("@FoodItemID", foodItemID);

                if (!string.IsNullOrEmpty(foodNameUpdate))
                    cmd.Parameters.AddWithValue("@FoodName", foodNameUpdate);

                if (caloriesPerUnitUpdate > 0)
                    cmd.Parameters.AddWithValue("@CaloriesPerUnit", caloriesPerUnitUpdate);

                if (!string.IsNullOrEmpty(portionUpdate))
                    cmd.Parameters.AddWithValue("@Portion", portionUpdate);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error updating food item: " + ex.Message);
                    return false;
                }
            }
        }
    }
}
