using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace FitnessCT.Data
{
    public class MealRepository
    {

        public DataSet GetDailyIntake(int userId, DateTime date)
        {
            DataSet ds = new DataSet();

            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string sqlQuery = @"
                    SELECT mt.MealTypeName AS [Meal],
                           f.FoodName      AS [Food Item],
                           fi.PortionSize  AS [Portion],
                           fi.Calories     AS [Calories in Meal]
                    FROM FoodIntake fi
                    JOIN FoodItems f  ON fi.FoodItemID = f.FoodItemID
                    JOIN MealType  mt ON fi.MealTypeID = mt.MealTypeID
                    WHERE fi.UserID = @UserID
                      AND CAST(fi.IntakeDate AS DATE) = @IntakeDate
                    ORDER BY fi.MealTypeID";

                using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@IntakeDate", date.Date);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds, "FoodIntake");
                }
            }

            return ds;
        }

        public int GetTotalCaloriesForDay(int userId, DateTime date)
        {
            int total = 0;

            using (SqlConnection conn = DBConnect.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT SUM(Calories)
                  FROM FoodIntake
                  WHERE UserID = @UserID
                    AND CAST(IntakeDate AS DATE) = @IntakeDate", conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@IntakeDate", date.Date);

                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value && result != null)
                    total = Convert.ToInt32(result);
            }

            return total;
        }



        


        public bool UpdateIntakeDetails(int intakeID, decimal portionSize, int mealTypeID, int calories)
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                try
                {
                    StringBuilder sqlStatement = new StringBuilder("UPDATE FoodIntake SET ");
                    bool addComma = false;

                    if (portionSize > 0)
                    {
                        sqlStatement.Append("PortionSize = @PortionSize");
                        addComma = true;
                    }

                    if (mealTypeID > 0)
                    {
                        if (addComma) sqlStatement.Append(", ");
                        sqlStatement.Append("MealTypeID = @MealTypeID");
                        addComma = true;
                    }

                    if (calories > 0)
                    {
                        if (addComma) sqlStatement.Append(", ");
                        sqlStatement.Append("Calories = @Calories");
                    }

                    sqlStatement.Append(" WHERE IntakeID = @IntakeID");

                    SqlCommand cmd = new SqlCommand(sqlStatement.ToString(), conn);
                    cmd.Parameters.AddWithValue("@IntakeID", intakeID);
                    cmd.Parameters.AddWithValue("@PortionSize", portionSize);
                    cmd.Parameters.AddWithValue("@MealTypeID", mealTypeID);
                    cmd.Parameters.AddWithValue("@Calories", calories);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error updating food intake: " + ex.Message);
                }
            }
            return false;
        }



        public int GetCaloriesPerUnitFromIntake(int intakeID)
        {
            int caloriesPerUnit = 0;

            using (SqlConnection conn = DBConnect.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"
            SELECT fi.CaloriesPerUnit
            FROM FoodIntake f
            INNER JOIN FoodItems fi ON f.FoodItemID = fi.FoodItemID
            WHERE f.IntakeID = @IntakeID", conn))
            {
                cmd.Parameters.AddWithValue("@IntakeID", intakeID);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        caloriesPerUnit = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error getting calories per unit: " + ex.Message);
                }
            }

            return caloriesPerUnit;
        }

        public bool AddFoodIntake(int intakeID, DateTime date, int mealTypeID,
                          decimal portionSize, int userID, int foodItemID, int calories)
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string sql = @"INSERT INTO FoodIntake 
                       (IntakeID, IntakeDate, MealTypeID, PortionSize, UserID, FoodItemID, Calories)
                       VALUES (@IntakeID, @IntakeDate, @MealTypeID, @PortionSize, @UserID, @FoodItemID, @Calories)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@IntakeID", intakeID);
                cmd.Parameters.AddWithValue("@IntakeDate", date);
                cmd.Parameters.AddWithValue("@MealTypeID", mealTypeID);
                cmd.Parameters.AddWithValue("@PortionSize", portionSize);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@FoodItemID", foodItemID);
                cmd.Parameters.AddWithValue("@Calories", calories);

                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error adding intake: " + ex.Message);
                    return false;
                }
            }
        }




    }
}