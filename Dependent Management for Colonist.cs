using ComponentFactory.Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComponentFactory.Krypton.Toolkit;
using System.Data.SqlClient;

namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class Dependent_For_Colonist : KryptonForm
    {
        // Declare SQL-related variables for database operations
        SqlCommand cmd;              // Used to execute SQL queries
        SqlDataAdapter da;      // Used to fill a DataSet or DataTable from the database
        SqlDataReader reader;        // Used to read data from the database in a forward-only manner

        // Declare variables for dependent information
        int did;                     // Dependent ID (integer identifier for each dependent)
        string dn, gen, cid;              // Dependent's name and gender
        DateTime dob;                // Dependent's date of birth

        // Initialize the SQL connection with the connection string to connect to the database
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");


        public Dependent_For_Colonist()
        {
            InitializeComponent();
        }


        // Method to fetch the list of dependents and display them in DataGridView
        private void ShowNewDependentDetails(int did)
        {
            string querySelect = "SELECT Dependent_ID, Dependent_Name, Date_Of_Birth, Gender, Colonist_ID FROM Dependent_Management WHERE Dependent_ID = @did";

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(querySelect, con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@did", did);

                    DataTable dt = new DataTable(); // Create a DataTable to store the data
                    da.Fill(dt); // Fill the DataTable with data
                    krypton_dgv_dependent_admin.DataSource = dt; // Bind the data to the DataGridView
                    krypton_dgv_dependent_admin.Refresh(); // Refresh the DataGridView to display the updated data
                }
            }
        }


        // Method to clear all input fields on the form
        private void ClearData()
        {
            krypton_txt_dependent_name.Text = "";  
            krypton_cmb_gen.Text = "";               
            krypton_dtp_dob.Text = "";               
            krypton_txt_your_colonist_id.Text = "";     
        }

        private void krypton_btn_add_dependent_Click(object sender, EventArgs e)
        {
            dn = krypton_txt_dependent_name.Text;
            gen = krypton_cmb_gen.Text;
            dob = krypton_dtp_dob.Value.Date;
            cid = krypton_txt_your_colonist_id.Text;

            if (string.IsNullOrWhiteSpace(dn) || string.IsNullOrWhiteSpace(gen) || string.IsNullOrWhiteSpace(cid))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                con.Open();
                string save = "INSERT INTO Dependent_Management (Dependent_Name, Date_Of_Birth, Gender, Colonist_ID) VALUES (@dn, @dob, @gen, @cid); SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(save, con);
                cmd.Parameters.AddWithValue("@dn", dn);
                cmd.Parameters.AddWithValue("@dob", dob);
                cmd.Parameters.AddWithValue("@gen", gen);
                cmd.Parameters.AddWithValue("@cid", cid);

                int newDependentID = Convert.ToInt32(cmd.ExecuteScalar());
                MessageBox.Show("Inserted successfully!");
                ShowNewDependentDetails(newDependentID);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }

            ClearData();
        }

        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Colonist_Dashboard cd = new Colonist_Dashboard();
            cd.Show();
            this.Hide();
        }

       
        private void krypton_btn_clear_dependent_Click(object sender, EventArgs e)
        {
            ClearData();    // Clear all fields
        }
    }
}
