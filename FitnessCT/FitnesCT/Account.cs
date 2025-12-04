using System;
using System.Data;
using System.Data.SqlClient;

namespace FitnessCT
{
    class Account
    {
        private int userID;
        private string surname;
        private string forename;
        private string email;
        private string password;
        private DateTime DOB;
        private decimal height;
        private decimal weight;
        private string gender;
        private int activityLevelID;
        private int dailyCalorieGoal;

        public Account()
        {
            this.userID = 0;
            this.surname = "";
            this.forename = "";
            this.email = "";
            this.password = "";
            this.DOB = new DateTime();
            this.height = 0;
            this.weight = 0;
            this.gender = "";
            this.activityLevelID = 0;
            this.dailyCalorieGoal = 0;
        }

        public Account(int userID, string surname, string forename, string email, string password,
                       DateTime DOB, decimal height, decimal weight, string gender,
                       int activityLevelID, decimal dailyCalorieGoal)
        {
            this.userID = userID;
            this.surname = surname;
            this.forename = forename;
            this.email = email;
            this.password = password;
            this.DOB = DOB;
            this.height = height;
            this.weight = weight;
            this.gender = gender;
            this.activityLevelID = activityLevelID;
            this.dailyCalorieGoal = (int)dailyCalorieGoal;
        }

        // Getters
        public int GetUserID() => this.userID;
        public string GetSurname() => this.surname;
        public string GetForename() => this.forename;
        public string GetEmail() => this.email;
        public string GetPassword() => this.password;
        public DateTime GetDOB() => this.DOB;
        public decimal GetHeight() => this.height;
        public decimal GetWeight() => this.weight;
        public string GetGender() => this.gender;
        public int GetActivityLevelID() => this.activityLevelID;
        public int GetDailyCalorieGoal() => this.dailyCalorieGoal;

        // Setters
        public void SetUserID(int userID) => this.userID = userID;
        public void SetSurname(string surname) => this.surname = surname;
        public void SetForename(string forename) => this.forename = forename;
        public void SetEmail(string email) => this.email = email;
        public void SetPassword(string password) => this.password = password;
        public void SetDOB(DateTime DOB) => this.DOB = DOB;
        public void SetHeight(decimal height) => this.height = height;
        public void SetWeight(decimal weight) => this.weight = weight;
        public void SetGender(string gender) => this.gender = gender;
        public void SetActivityLevelID(int activityLevelID) => this.activityLevelID = activityLevelID;
        public void SetDailyCalorieGoal(int dailyCalorieGoal) => this.dailyCalorieGoal = dailyCalorieGoal;

        //Database methods 

        public static decimal GetActivityMultiplier(int activityLevelId)
        {
            decimal multiplier = 1m; 

            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = "SELECT LevelCoefficient FROM ActivityLevel WHERE ActivityLevelID = @activityLevelId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@activityLevelId", activityLevelId);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        multiplier = reader.GetDecimal(0);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return multiplier;
        }

        public void CalculateDailyCalorieGoal()
        {
            int age = DateTime.Now.Year - this.DOB.Year;
            if (this.DOB > DateTime.Now.AddYears(-age)) age--;

            decimal BMR = 0;
            if (this.gender == "Male")
            {
                BMR = 88.4m + (13.4m * this.weight) + (4.8m * this.height) - (5.7m * age);
            }
            else if (this.gender == "Female")
            {
                BMR = 447.6m + (9.2m * this.weight) + (3.1m * this.height) - (4.3m * age);
            }

            decimal activityMultiplier = GetActivityMultiplier(this.activityLevelID);
            this.dailyCalorieGoal = (int)(BMR * activityMultiplier);
        }

        public static int getNextUserID()
        {
            int nextId = 1;

            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string sqlQuery = "SELECT ISNULL(MAX(UserID), 0) + 1 FROM Accounts";
                SqlCommand cmd = new SqlCommand(sqlQuery, conn);

                try
                {
                    conn.Open();
                    nextId = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return nextId;
        }

        public void RegisterUser()
        {
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string sqlQuery = @"INSERT INTO Accounts 
                    (Surname, Forename, Email, Password, DOB, Height, Weight, Gender, ActivityLevelID, DailyCalorieGoal)
                    VALUES (@Surname, @Forename, @Email, @Password, @DOB, @Height, @Weight, @Gender, @ActivityLevelID, @DailyCalorieGoal)";

                SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                cmd.Parameters.AddWithValue("@Surname", this.surname);
                cmd.Parameters.AddWithValue("@Forename", this.forename);
                cmd.Parameters.AddWithValue("@Email", this.email);
                cmd.Parameters.AddWithValue("@Password", this.password);
                cmd.Parameters.AddWithValue("@DOB", this.DOB);
                cmd.Parameters.AddWithValue("@Height", this.height);
                cmd.Parameters.AddWithValue("@Weight", this.weight);
                cmd.Parameters.AddWithValue("@Gender", this.gender);
                cmd.Parameters.AddWithValue("@ActivityLevelID", this.activityLevelID);
                cmd.Parameters.AddWithValue("@DailyCalorieGoal", this.dailyCalorieGoal);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        public static int GetCalorieGoal(int userID)
        {
            int calorieGoal = 0;

            using (SqlConnection conn = DBConnect.GetConnection())
            {
                string query = "SELECT DailyCalorieGoal FROM Accounts WHERE UserID = @userID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userID", userID);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        calorieGoal = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return calorieGoal;
        }

        public static bool UpdateWeightDetails(int userID, double weight, int activityLevelID)
        {
            bool valid = false;
            DateTime DOB = DateTime.Today;
            string gender = "";
            int height = 0;
            int age = 0;

            // Fetch current user details
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                try
                {
                    conn.Open();

                    SqlCommand cmdHeight = new SqlCommand("SELECT Height FROM Accounts WHERE UserID = @userID", conn);
                    cmdHeight.Parameters.AddWithValue("@userID", userID);
                    object resultHeight = cmdHeight.ExecuteScalar();
                    if (resultHeight != null) height = Convert.ToInt32(resultHeight);

                    SqlCommand cmdDOB = new SqlCommand("SELECT DOB FROM Accounts WHERE UserID = @userID", conn);
                    cmdDOB.Parameters.AddWithValue("@userID", userID);
                    object resultDOB = cmdDOB.ExecuteScalar();
                    if (resultDOB != null) DOB = Convert.ToDateTime(resultDOB);

                    SqlCommand cmdGender = new SqlCommand("SELECT Gender FROM Accounts WHERE UserID = @userID", conn);
                    cmdGender.Parameters.AddWithValue("@userID", userID);
                    object resultGender = cmdGender.ExecuteScalar();
                    if (resultGender != null) gender = Convert.ToString(resultGender);

                    if (activityLevelID == 0)
                    {
                        SqlCommand cmdLevel = new SqlCommand("SELECT ActivityLevelID FROM Accounts WHERE UserID = @userID", conn);
                        cmdLevel.Parameters.AddWithValue("@userID", userID);
                        object resultLevel = cmdLevel.ExecuteScalar();
                        if (resultLevel != null) activityLevelID = Convert.ToInt32(resultLevel);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            age = DateTime.Now.Year - DOB.Year;
            if (DOB > DateTime.Now.AddYears(-age)) age--;

            decimal BMR = 0;
            if (gender == "Male")
            {
                BMR = 88.4m + (13.4m * Convert.ToDecimal(weight)) + (4.8m * height) - (5.7m * age);
            }
            else if (gender == "Female")
            {
                BMR = 447.6m + (9.2m * Convert.ToDecimal(weight)) + (3.1m * height) - (4.3m * age);
            }

            decimal activityMultiplier = Account.GetActivityMultiplier(activityLevelID);
            int dailyCalorieGoal = (int)(BMR * activityMultiplier);

            using (SqlConnection conn = DBConnect.GetConnection())
            {
                try
                {
                    string queryUpdate = @"UPDATE Accounts 
                                           SET Weight = @Weight, DailyCalorieGoal = @DailyCalorieGoal, ActivityLevelID = @ActivityLevelID
                                           WHERE UserID = @UserID";
                    SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conn);
                    cmdUpdate.Parameters.AddWithValue("@Weight", weight);
                    cmdUpdate.Parameters.AddWithValue("@DailyCalorieGoal", dailyCalorieGoal);
                    cmdUpdate.Parameters.AddWithValue("@ActivityLevelID", activityLevelID);
                    cmdUpdate.Parameters.AddWithValue("@UserID", userID);

                    conn.Open();
                    int rowsAffected = cmdUpdate.ExecuteNonQuery();
                    valid = rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return valid;
        }
    }
}
