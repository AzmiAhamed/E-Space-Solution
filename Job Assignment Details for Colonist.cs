using ComponentFactory.Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComponentFactory.Krypton.Toolkit;

namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class Job_Assignment_for_Colonist : KryptonForm
    {
        // Define connection, command, and adapter objects
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;

        // Define variables for Start Date, Colonist ID, and Job Assignment ID
        string cid;
        int jaid;
        DateTime sd;
        public Job_Assignment_for_Colonist()
        {
            InitializeComponent();
            con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");
        }


        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Colonist_Dashboard cd = new Colonist_Dashboard();
            cd.Show();
            this.Hide();
        }


        // Method to populate the job assignment list in the DataGridView
        private void Job_Assignment_list()
        {
            // SQL query to select job assignments
            string query = "SELECT Job_Assignment_ID, Colonist_ID FROM Job_Assignment_Details";

            // Using statement to ensure proper disposal of adapter object
            using (SqlDataAdapter da = new SqlDataAdapter(query, con))
            {
                // Fill a DataTable and set it as the DataSource for the DataGridView
                DataTable dt = new DataTable();
                da.Fill(dt);
                krypton_dgv_job_assignment.DataSource = dt;
                krypton_dgv_job_assignment.Refresh();
            }
        }

       
        // Method to clear input fields on the form
        private void ClearData()
        {
            krypton_txt_your_colonist_id.Text = "";
        }


        private void krypton_btn_clear_job_assignment_Click(object sender, EventArgs e)
        {
            ClearData();
        }

   
        private void krypton_btn_assign_job_assignment_Click(object sender, EventArgs e)
        {
            // Retrieve values from input fields

            cid = krypton_txt_your_colonist_id.Text;

            // Validate required fields
            if (string.IsNullOrWhiteSpace(cid))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                // Open the database connection
                con.Open();

                // SQL insert command with parameters
                string save = "INSERT INTO Job_Assignment_Details (Colonist_ID) VALUES (@cid) SELECT SCOPE_IDENTITY();";
                using (cmd = new SqlCommand(save, con))
                {
                    // Assign values to parameters to prevent SQL injection
                    
                    cmd.Parameters.AddWithValue("@cid", cid);
                   

                    // Execute the command and show success message
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Inserted successfully!");
                    Job_Assignment_list();
                }
            }
            catch (Exception ex)
            {
                // Show error message if the operation fails
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Close the connection, clear form fields, and refresh the job assignment list
                con.Close();
                ClearData();
                Job_Assignment_list();
            }
        }

        private void Job_Assignment_for_Colonist_Load(object sender, EventArgs e)
        {

        }
    }
}
