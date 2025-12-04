using System;
using System.Data;
using System.Data.SqlClient;

namespace FitnessCT
{
    internal class Utility
    {
        public static DataSet LoadActivityLevels()
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                try
                {
                    string sqlQuery = "SELECT * FROM ActivityLevel ORDER BY ActivityLevelID";
                    SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                    conn.Open();

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds, "ActivityLevels");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error loading activity levels: " + ex.Message);
                }
            }
            return ds;
        }

        public static DataSet LoadUserFoodItems(int userID)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                try
                {
                    string sqlQuery = @"SELECT * FROM FoodItems 
                                        WHERE UserID = @UserID AND ItemStatusID = 1 
                                        ORDER BY FoodName ASC";
                    SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds, "FoodItems");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error loading user food items: " + ex.Message);
                }
            }
            return ds;
        }

        public static DataSet LoadMealTypes()
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                try
                {
                    string sqlQuery = "SELECT * FROM MealType ORDER BY MealTypeID ASC";
                    SqlCommand cmd = new SqlCommand(sqlQuery, conn);

                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds, "MealType");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error loading meal types: " + ex.Message);
                }
            }
            return ds;
        }

        public static DataSet LoadAllFoodItems(int userID)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                try
                {
                    string sqlQuery = @"SELECT * FROM FoodItems 
                                        WHERE (UserID = @UserID OR UserID IS NULL)
                                          AND (ItemStatusID = 1 OR ItemStatusID = 3)
                                        ORDER BY FoodName ASC";
                    SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds, "FoodItems");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error loading all food items: " + ex.Message);
                }
            }
            return ds;
        }

        public static DataSet LoadSelectedFoodIntake(int userID, DateTime date)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                try
                {
                    string sqlQuery = @"SELECT FI.*, F.FoodName, F.FoodItemID, F.CaloriesPerUnit
                                        FROM FoodIntake FI
                                        JOIN FoodItems F ON FI.FoodItemID = F.FoodItemID
                                        WHERE FI.UserID = @UserID
                                          AND CAST(FI.IntakeDate AS DATE) = @IntakeDate
                                        ORDER BY FI.MealTypeID ASC";

                    SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.Parameters.AddWithValue("@IntakeDate", date.Date);

                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds, "FoodIntake");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error loading selected food intake: " + ex.Message);
                }
            }
            return ds;
        }

        public static int GetFoodItemCaloriesPerUnit(int foodItemID)
        {
            int caloriesPerUnit = 0;
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = "SELECT CaloriesPerUnit FROM FoodItems WHERE FoodItemID = @FoodItemID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FoodItemID", foodItemID);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        caloriesPerUnit = Convert.ToInt32(result);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error fetching calories per unit: " + ex.Message);
                }
            }
            return caloriesPerUnit;
        }

        public static string ValidateIfFoodItemAlreadyExists(int userID, string foodName)
        {
            string foodFound = "-1";
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                try
                {
                    string query = @"SELECT FoodName FROM FoodItems 
                                     WHERE UserID = @UserID AND FoodName = @FoodName";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.Parameters.AddWithValue("@FoodName", foodName);

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        foodFound = result.ToString();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error validating food item existence: " + ex.Message);
                }
            }
            return foodFound;
        }

        public static int GetActivityLevelIdByName(string activityLevelName)
        {
            int id = -1;
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = "SELECT ActivityLevelID FROM ActivityLevel WHERE LevelName = @LevelName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@LevelName", activityLevelName);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        id = Convert.ToInt32(result);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error getting activity level ID: " + ex.Message);
                }
            }
            return id;
        }

        public static string FindEmail(string email)
        {
            string foundEmail = "-1";
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = "SELECT Email FROM Accounts WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        foundEmail = result.ToString();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error finding email: " + ex.Message);
                }
            }
            return foundEmail;
        }

        public static int GetIdFromEmail(string email)
        {
            int idFound = -1;
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = "SELECT UserID FROM Accounts WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        idFound = Convert.ToInt32(result);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error getting ID from email: " + ex.Message);
                }
            }
            return idFound;
        }

        public static bool VerifyLoginInformation(string email, string password)
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = "SELECT Password FROM Accounts WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result.ToString() == password)
                        return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error verifying login: " + ex.Message);
                }
            }
            return false;
        }

        public static int GetDailyCalorieGoalFromUserID(int userID)
        {
            int goal = -1;
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = "SELECT DailyCalorieGoal FROM Accounts WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        goal = Convert.ToInt32(result);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error fetching daily calorie goal: " + ex.Message);
                }
            }
            return goal;
        }

        public static int GetCaloriesPerUnitFromIntake(int intakeID)
        {
            int calories = 0;
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = @"SELECT fi.CaloriesPerUnit 
                                 FROM FoodIntake f 
                                 INNER JOIN FoodItems fi ON f.FoodItemID = fi.FoodItemID 
                                 WHERE f.IntakeID = @IntakeID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IntakeID", intakeID);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        calories = Convert.ToInt32(result);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error fetching calories from intake: " + ex.Message);
                }
            }
            return calories;
        }

        public static int[] GetAllTimeCalorieAnalysis(int userId)
        {
            int[] results = new int[3];
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                try
                {
                    conn.Open();

                    // Average
                    SqlCommand cmdAvg = new SqlCommand("SELECT AVG(Calories) FROM FoodIntake WHERE UserID = @UserID", conn);
                    cmdAvg.Parameters.AddWithValue("@UserID", userId);
                    object avg = cmdAvg.ExecuteScalar();
                    if (avg != DBNull.Value) results[0] = Convert.ToInt32(avg);

                    // Lowest
                    SqlCommand cmdMin = new SqlCommand("SELECT MIN(SUM(Calories)) FROM FoodIntake WHERE UserID = @UserID GROUP BY IntakeDate", conn);
                    cmdMin.Parameters.AddWithValue("@UserID", userId);
                    object min = cmdMin.ExecuteScalar();
                    if (min != DBNull.Value) results[1] = Convert.ToInt32(min);

                    // Highest
                    SqlCommand cmdMax = new SqlCommand("SELECT MAX(SUM(Calories)) FROM FoodIntake WHERE UserID = @UserID GROUP BY IntakeDate", conn);
                    cmdMax.Parameters.AddWithValue("@UserID", userId);
                    object max = cmdMax.ExecuteScalar();
                    if (max != DBNull.Value) results[2] = Convert.ToInt32(max);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error calculating calorie analysis: " + ex.Message);
                }
            }
            return results;
        }

        public static int[] GetCalorieAnalysis(int userId, int weeks)
        {
            int[] results = new int[3];
            DateTime toDate = DateTime.Today.AddDays(1);
            DateTime fromDate = toDate.AddDays(-7 * weeks);

            using (SqlConnection conn = DBConnect.GetConnection())
            {
                try
                {
                    conn.Open();

                    string avgQuery = @"SELECT AVG(Calories) FROM FoodIntake 
                                        WHERE UserID = @UserID 
                                          AND IntakeDate BETWEEN @From AND @To";
                    SqlCommand cmdAvg = new SqlCommand(avgQuery, conn);
                    cmdAvg.Parameters.AddWithValue("@UserID", userId);
                    cmdAvg.Parameters.AddWithValue("@From", fromDate);
                    cmdAvg.Parameters.AddWithValue("@To", toDate);
                    object avg = cmdAvg.ExecuteScalar();
                    if (avg != DBNull.Value) results[0] = Convert.ToInt32(avg);

                    string minQuery = @"SELECT MIN(SUM(Calories)) FROM FoodIntake 
                                        WHERE UserID = @UserID 
                                          AND IntakeDate BETWEEN @From AND @To GROUP BY IntakeDate";
                    SqlCommand cmdMin = new SqlCommand(minQuery, conn);
                    cmdMin.Parameters.AddWithValue("@UserID", userId);
                    cmdMin.Parameters.AddWithValue("@From", fromDate);
                    cmdMin.Parameters.AddWithValue("@To", toDate);
                    object min = cmdMin.ExecuteScalar();
                    if (min != DBNull.Value) results[1] = Convert.ToInt32(min);

                    string maxQuery = @"SELECT MAX(SUM(Calories)) FROM FoodIntake 
                                        WHERE UserID = @UserID 
                                          AND IntakeDate BETWEEN @From AND @To GROUP BY IntakeDate";
                    SqlCommand cmdMax = new SqlCommand(maxQuery, conn);
                    cmdMax.Parameters.AddWithValue("@UserID", userId);
                    cmdMax.Parameters.AddWithValue("@From", fromDate);
                    cmdMax.Parameters.AddWithValue("@To", toDate);
                    object max = cmdMax.ExecuteScalar();
                    if (max != DBNull.Value) results[2] = Convert.ToInt32(max);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error calculating week-based calorie analysis: " + ex.Message);
                }
            }
            return results;
        }
    }
}
