using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using FitnessCT.Business;

namespace FitnessCT
{
    public partial class frmAddItem : Form
    {
        private readonly frmManageItems parent;

        public frmAddItem()
        {
            InitializeComponent();
        }

        public frmAddItem(frmManageItems parent)
        {
            InitializeComponent();
            this.parent = parent;
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            int testInt;

            
            if (txtFoodName.Text.Equals(""))
            {
                MessageBox.Show("Please enter the food's name!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFoodName.Focus();
                return;
            }

            if (txtPortion.Text.Equals(""))
            {
                MessageBox.Show("Please enter the portion name!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPortion.Focus();
                return;
            }

            if (txtCaloriesPerPortion.Text.Equals(""))
            {
                MessageBox.Show("Please enter the calories per portion", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCaloriesPerPortion.Focus();
                return;
            }

            if (!int.TryParse(txtCaloriesPerPortion.Text, out testInt) || testInt <= 0)
            {
                MessageBox.Show("Calories per portion must be a positive whole number!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCaloriesPerPortion.Focus();
                return;
            }
            else if (testInt > 3000)
            {
                MessageBox.Show("Calories per portion must be between 1 and 3000!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCaloriesPerPortion.Focus();
                return;
            }

            //get current user
            UserSession session = UserSession.Instance;
            int userID = session.GetUserID();

            //duplicate nname check
            if (Utility.ValidateIfFoodItemAlreadyExists(userID, txtFoodName.Text) != "-1")
            {
                MessageBox.Show("You already added a food item with same name. \nPlease enter a different name",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //create FoodItem using factory
            FoodItem newFood = FoodItemFactory.CreateUserFoodItem(
                txtFoodName.Text,
                txtPortion.Text,
                Convert.ToInt32(txtCaloriesPerPortion.Text),
                userID
            );

            //legacy save item to database
            newFood.AddFoodItem();

            
            MessageBox.Show("New food item successfully added", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtCaloriesPerPortion.Clear();
            txtFoodName.Clear();
            txtPortion.Clear();
        }

        private void mnuBackToItemMenu_Click(object sender, EventArgs e)
        {
            this.Close();
            parent.Visible = true;
        }
    }
}