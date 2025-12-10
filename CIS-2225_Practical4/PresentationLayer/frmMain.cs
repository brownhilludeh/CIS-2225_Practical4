using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CIS_2225_Practical4
{
    /*
     * CIS 2225 - Practical 4
     * 
     * @Description: This is the main form for the application
     * 
     * @author Brownhill Udeh
     * @since 12/10/2025
     * 
     */
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        //Database Connection string 
        string sConnection = "Provider=Microsoft.ACE.OLEDB.12.0;" + "Data Source=Product.accdb";

        //OLEDB Connection object
        OleDbConnection dbConnection;

        private void frmMain_Load(object sender, EventArgs e)
        {
            //populate combo box
            PopulateProductCombo();

            //set focus
            txtDescription.Focus();
        }

        /*
         * @Description: PopulateProductCombo Method
         * 
         * @author Brownhill Udeh
         * @since 12/10/2025
         */
        private void PopulateProductCombo()
        {
            //clear form first
            ClearForm();

            //tryCatch block
            try
            {
                dbConnection = new OleDbConnection(sConnection);

                dbConnection.Open();

                string sql = "SELECT * FROM Product";

                OleDbCommand dbCommand = new OleDbCommand(sql, dbConnection);

                OleDbDataReader dbReader = dbCommand.ExecuteReader();

                while (dbReader.Read())
                {
                    //add product to combo box
                    cmbProductID.Items.Add(dbReader["Product_ID"]);
                }
            }catch(Exception ex)
            {
                MessageBox.Show("Error loading products" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (dbConnection.State == ConnectionState.Open && dbConnection != null)
                {
                    dbConnection.Close();
                }
            }
        }

        /*
         * @Description: ClearForm Method
         * 
         * @author Brownhill Udeh
         * @since 12/10/2025
         */
        private void ClearForm()
        {
            //clear form
            cmbProductID.Items.Clear();
            txtDescription.Clear();
            txtRetailPrice.Clear();
            txtQuantity.Clear();
            txtMarkUp.Clear();
            txtDescription.Focus();
            cmbProductID.Text = "";
        }

        /*
         * @Description: cmbProductID_SelectedIndexChanged Method
         * 
         * @author Brownhill Udeh
         * @since 12/10/2025
         */
        private void cmbProductID_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateProductFields();
        }

        /*
         * @Description: PopulateProductFields Method
         * 
         * @author Brownhill Udeh
         * @since 12/10/2025
         */
        private void PopulateProductFields()
        {
            if(cmbProductID.SelectedIndex == -1 || cmbProductID.SelectedItem.ToString() == "")
            {
                return;
            }

            //tryCatch block
            try
            {
                dbConnection = new OleDbConnection(sConnection);

                dbConnection.Open();

                string sql = "SELECT * FROM Product WHERE Product_ID = " + cmbProductID.SelectedItem.ToString();

                OleDbCommand dbCommand = new OleDbCommand(sql, dbConnection);

                OleDbDataReader dbReader = dbCommand.ExecuteReader();

                while (dbReader.Read())
                {
                    txtQuantity.Text = dbReader["Quantity"].ToString();
                    txtRetailPrice.Text = dbReader["Retail_Price"].ToString();
                    txtDescription.Text = dbReader["Description"].ToString();
                    txtMarkUp.Text = dbReader["MarkUp"].ToString();
                }
                dbConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (dbConnection.State == ConnectionState.Open && dbConnection != null)
                {
                    dbConnection.Close();
                }
            }
        }

        /*
         * @Description: btnAddNew_Click Method
         * 
         * @author Brownhill Udeh
         * @since 12/10/2025
         */
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        /*
         * @Description: btnInsert_Click Method
         * 
         * @author Brownhill Udeh
         * @since 12/10/2025
         */
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if( !String.IsNullOrEmpty(cmbProductID.Text) && !String.IsNullOrEmpty(txtQuantity.Text) && !String.IsNullOrEmpty(txtRetailPrice.Text) && !String.IsNullOrEmpty(txtDescription.Text) && !String.IsNullOrEmpty(txtMarkUp.Text))
            {
                ClearForm();
                MessageBox.Show("Form cleared. Please add a new product.", "Ready to Insert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput())
            {
                return;
            }

            //tryCatch block
            try
            {
                dbConnection = new OleDbConnection(sConnection);

                dbConnection.Open();

                string sql = "INSERT INTO Product (Description, Retail_Price, Quantity, MarkUp) VALUES (@Description, @Retail_Price, @Quantity, @MarkUp)";

                OleDbCommand dbCommand = new OleDbCommand(sql, dbConnection);

                //dbCommand.Parameters.AddWithValue("@Product_ID", cmbProductID.Text);
                
                dbCommand.Parameters.AddWithValue("@Description", txtDescription.Text);

                dbCommand.Parameters.AddWithValue("@Retail_Price", txtRetailPrice.Text);

                dbCommand.Parameters.AddWithValue("@Quantity", txtQuantity.Text);

                dbCommand.Parameters.AddWithValue("@MarkUp", txtMarkUp.Text);

                int rowsAffected = dbCommand.ExecuteNonQuery();

                if(rowsAffected == 1)
                {
                    MessageBox.Show("Product added successfully", "Product Inserted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    PopulateProductCombo();

                    cmbProductID.SelectedIndex = -1;
                }
                else
                {
                    MessageBox.Show("Error inserting product", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting product" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (dbConnection.State == ConnectionState.Open && dbConnection != null)
                {
                    dbConnection.Close();
                }
            }
        }

        /*
         * @Description: ValidateInput Method
         * 
         * @author Brownhill Udeh
         * @since 12/10/2025
         */
        private bool ValidateInput()
        {
            string errorMessage = "";//string to hold error message

            if (String.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                errorMessage += "Quantity is required.\n";
            }

            if (String.IsNullOrWhiteSpace(txtRetailPrice.Text))
            {
                errorMessage += "Retail Price is required.\n";
            }

            if (String.IsNullOrWhiteSpace(txtDescription.Text))
            {
                errorMessage += "Description is required.\n";
            }

            if (String.IsNullOrWhiteSpace(txtMarkUp.Text))
            {
                errorMessage += "MarkUp is required.\n";
            }

            //Validation for Quantity
            try
            {
                Convert.ToInt32(txtQuantity.Text);
            }
            catch (Exception ex)
            {
                errorMessage += "Quantity must be a number.\n";
            }

            //Validation for Retail Price
            try
            {
                Convert.ToDouble(txtRetailPrice.Text);
            }
            catch (Exception ex)
            {
                errorMessage += "Retail Price must be a number.\n";
            }

            if (errorMessage != "")
            {
                MessageBox.Show(errorMessage, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        /*
         * @Description: btnDelete_Click Method
         * 
         * @author Brownhill Udeh
         * @since 12/10/2025
         */
        private void btnDelete_Click(object sender, EventArgs e)
        {
            //check if a product is selected
            if (cmbProductID.SelectedIndex == -1 || cmbProductID.SelectedItem.ToString() == "")
            {
                MessageBox.Show("Please select a product to delete", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Dialog box to confirm deletion
            DialogResult result = MessageBox.Show("Are you sure you want to delete this product?", "Delete Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {

            }
        }
    }
}
