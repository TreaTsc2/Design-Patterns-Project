using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FitnessCT.Business;


namespace FitnessCT
{
    public partial class frmDisplayMainMenu : Form
    {
        UserSession session = UserSession.Instance;
        private readonly MealService _mealService;
        public frmDisplayMainMenu()
        {
            InitializeComponent();

            //Legacy code used to update the dashboard, task is done by observer method now
            //this.VisibleChanged += frmDisplayMainMenu_Activated; 

            _mealService = new MealService();
            _mealService.DailyCaloriesChanged += MealService_DailyCaloriesChanged;//subscribing to event notification



        }

        //for observer pattern 
        private void MealService_DailyCaloriesChanged(object sender, DailyCaloriesChangedEventArgs e)
        {
 
            if (session.GetUserID() != e.UserId)
                return;

            if (dtpIntakeDate.Value.Date == e.Date.Date)
            {
                UpdateIntakeData(e.Date);
            }
            Console.WriteLine("Observer triggered : " + e.Date.ToShortDateString());
            UpdateCalorieGoalData(e.Date);
        }

        private void bntProfile_Click(object sender, EventArgs e)
        {
            frmWeighInUser weighInMenu = new frmWeighInUser(this);
            this.Hide();
            weighInMenu.Show();
        }

        private void mnuLogOut_Click(object sender, EventArgs e)
        {

            frmManageItems foodItemMenu = new frmManageItems(this);
            this.Hide();
            foodItemMenu.Show();
        }

        private void mnuLogOut_Click_1(object sender, EventArgs e)
        {

            frmLoginUser loginForm = new frmLoginUser();
            this.Hide();
            loginForm.Show();
        }

        private void btnAddIntake_Click(object sender, EventArgs e)
        {
            frmManageIntake intakeMenu = new frmManageIntake(this, _mealService);
            ;
            this.Hide();
            intakeMenu.Show();
        }

        public void RefreshCalorieTotals()
        {
            DateTime date = dtpIntakeDate.Value.Date;
            UpdateCalorieGoalData(date);
        }


        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            frmSelectAnalysis analysisMenu = new frmSelectAnalysis(this);
            this.Hide();
            analysisMenu.Show();
        }

        private void frmDisplayMainMenu_Activated(object sender, EventArgs e)
        {
            UpdateIntakeData(DateTime.Today);

        }


        private void frmDisplayMainMenu_Load(object sender, EventArgs e)
        {
           
            dtpIntakeDate.MaxDate = DateTime.Today;
            dtpIntakeDate.Value = DateTime.Today;
            UpdateCalorieGoalData(DateTime.Today);
            //UpdateIntakeData(DateTime.Today); Legacy code

        }


        private void UpdateIntakeData(DateTime date) //Legacy method, replaced by observer method
        {
            
            dtpIntakeDate.MaxDate = DateTime.Today.AddDays(1);

            DataSet dsIntake = FoodIntake.getDailyIntake(session.GetUserID(), date);

            if (dsIntake != null && dsIntake.Tables.Count > 0)
            {
                grdIntake.DataSource = dsIntake.Tables["FoodIntake"];
            }
            else
            {
                MessageBox.Show("No data found for the selected date.");
            }
        }

       

        public void UpdateCalorieGoalData(DateTime date)
        {
            int totalCalories = FoodIntake.GetTotalCaloriesForDay(session.GetUserID(), date);
            int calorieGoal = Account.GetCalorieGoal(session.GetUserID());

            lblTotalCaloriesFromIntake.Text = "Total Calories : " + totalCalories;
            lblCalorieGoal.Text = "Calorie Goal   : " + calorieGoal;
            lblCaloriesRemaining.Text = "Calories Remaining : " + (calorieGoal - totalCalories);
        }


        private void dtpIntakeDate_ValueChanged(object sender, EventArgs e)
        {
            DateTime selectedDate = dtpIntakeDate.Value;
            UpdateIntakeData(selectedDate);
            UpdateCalorieGoalData(selectedDate);

        }


    }

}
