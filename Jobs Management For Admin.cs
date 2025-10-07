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
    public partial class Jobs_For_Admin : KryptonForm
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;

        string jt, cid, jid, jaid;
        public Jobs_For_Admin()
        {
            InitializeComponent();
            con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");
        }

        private void Jobs_list()
        {
            // SQL query to select job 
            string query = "SELECT Job_ID, Job_Title, Job_Assignment_ID, Colonist_ID FROM Jobs_Management";

            // Using statement to ensure proper disposal of adapter object
            using (SqlDataAdapter da = new SqlDataAdapter(query, con))
            {
                // Fill a DataTable and set it as the DataSource for the DataGridView
                DataTable dt = new DataTable();
                da.Fill(dt);
                krypton_dgv_job_admin.DataSource = dt;
                krypton_dgv_job_admin.Refresh();
            }
        }

        // Method to populate the job assignment list in the DataGridView
        private void Job_Assignment_list()
        {
            // SQL query to select job assignments
            string query = "SELECT Job_Assignment_ID, Start_Date, Colonist_ID FROM Job_Assignment_Details";

            // Using statement to ensure proper disposal of adapter object
            using (SqlDataAdapter da = new SqlDataAdapter(query, con))
            {
                // Fill a DataTable and set it as the DataSource for the DataGridView
                DataTable dt = new DataTable();
                da.Fill(dt);
                krypton_dgv_job_assignment_admin.DataSource = dt;
                krypton_dgv_job_assignment_admin.Refresh();
            }
        }


        private void colonistlist()
        {
            // Query to retrieve colonist data
            string query = "SELECT Colonist_ID, First_Name, Middle_Name, Sur_Name, Civil_Status, Contact_No, Date_Of_Birth, Gender, Earth_Address, Dependent, Qualification, User_Name, Password FROM Colonist_Sign_Up";
            // Open the connection and fetch the data into a DataTable
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Populate the DataGridView with data
                    krypton_dgv_colonist_admin.DataSource = dt;
                    krypton_dgv_colonist_admin.Refresh();
                }

            }
        }


        private void ClearData()
        {
            krypton_cmb_job_title.Text = "";
            krypton_txt_your_job_assignment_ID.Text = "";
            krypton_txt_your_colonist_id.Text = "";
            krypton_txt_search.Text = "";
        }
        private void krypton_btn_add_job_admin_Click(object sender, EventArgs e)
        {
            // Retrieve values from input fields
            jt = krypton_cmb_job_title.Text;
            jaid = krypton_txt_your_job_assignment_ID.Text;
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
                string save = "INSERT INTO Jobs_Management (Job_Title, Job_Assignment_ID, Colonist_ID) VALUES (@jt, @jaid, @cid)";
                using (cmd = new SqlCommand(save, con))
                {
                    // Assign values to parameters to prevent SQL injection
                    cmd.Parameters.AddWithValue("@jt", jt);
                    cmd.Parameters.AddWithValue("@cid", cid);
                    cmd.Parameters.AddWithValue("@jaid",jaid);

                    // Execute the command and show success message
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Inserted successfully!");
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
                Jobs_list();
            }
        }

        private void krypton_btn_update_job_admin_Click(object sender, EventArgs e)
        {
            // Retrieve values from input fields
            jt = krypton_cmb_job_title.Text;
            cid = krypton_txt_your_colonist_id.Text;

            // Check if the search text (job ID) is valid
            int jid;
            if (!int.TryParse(krypton_txt_search.Text, out jid))
            {
                MessageBox.Show("Please enter a valid Job ID in the search box.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate that the other fields are filled in
            if ( string.IsNullOrWhiteSpace(jt) ||  string.IsNullOrWhiteSpace(cid))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Open the database connection
                con.Open();

                // SQL update command with parameters to update specific job 
                using (SqlCommand cmd = new SqlCommand(
                  "UPDATE Jobs_Management SET Job_Title = @jt, Job_Assignment_ID = @jaid, Colonist_ID = @cid WHERE Job_ID = @jid", con))
                {
                    // Assign values to parameters to prevent SQL injection
                    cmd.Parameters.AddWithValue("@jt", jt);
                    cmd.Parameters.AddWithValue("@cid", cid);
                    cmd.Parameters.AddWithValue("@jid", jid);
                    cmd.Parameters.AddWithValue("@jaid", jaid);

                    // Execute the update and display appropriate message
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Job ID not found. Update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                // Refresh the list after updating and clear the form fields
                Jobs_list();
                ClearData();
            }
            catch (Exception ex)
            {
                // Show error message in case of an exception
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Ensure the connection is closed
                con.Close();
            }
        }

        private void krypton_btn_delete_job_admin_Click(object sender, EventArgs e)
        {
            // Validate and parse the Job ID
            int jid;
            if (!int.TryParse(krypton_txt_search.Text, out jid))
            {
                MessageBox.Show("Please enter a valid Job ID in the search box.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Open the SQL connection
                con.Open();

                // Parameterized query for secure deletion
                string delete = "DELETE FROM Jobs_Management WHERE Job_ID = @jid";
                using (SqlCommand cmd = new SqlCommand(delete, con))
                {
                    // Assign the ID parameter and execute the delete command
                    cmd.Parameters.AddWithValue("@jaid", jid);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Deleted successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Jobs_list(); // Refresh list after deletion
                    }
                    else
                    {
                        MessageBox.Show("Job ID not found. Deletion failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                // Clear form fields after deletion
                ClearData();
            }
            catch (Exception ex)
            {
                // Show error message in case of failure
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Ensure connection is closed
                con.Close();
            }
        }

        private void krypton_btn_clear_job_admin_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Admin_Dashboard ad = new Admin_Dashboard();
            ad.Show();
            this.Hide();
        }

        private void Jobs_For_Admin_Load(object sender, EventArgs e)
        {
            Jobs_list();
            colonistlist();
            Job_Assignment_list();
        }

        private void krypton_txt_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // Get the value from the search text box
                string value = krypton_txt_search.Text;

                // Open the SQL connection
                con.Open();

                // Query to fetch the data based on search input (search by Job ID)
                string query = "SELECT * FROM Jobs_Management WHERE Job_ID ='" + value + "'";

                // Create a new SQL command using the query and the connection
                SqlCommand cmd = new SqlCommand(query, con);

                // Execute the query (non-query execution not necessary in SELECT, but left here for compatibility)
                cmd.ExecuteNonQuery();

                // Execute reader to get the results
                SqlDataReader reader = cmd.ExecuteReader();

                // If a matching record is found, populate the form fields with the data
                if (reader.Read())
                {
                    krypton_cmb_job_title.Text = reader["Job_Title"].ToString();
                    krypton_txt_your_job_assignment_ID.Text = reader["Job_Assignment_ID"].ToString();
                    krypton_txt_your_colonist_id.Text = reader["Colonist_ID"].ToString();
                }
            }
            catch (Exception ex)
            {
                // Display error message in case of an exception
                MessageBox.Show(ex.Message);
            }
            finally
            {
                // Ensure the SQL connection is closed in the end
                con.Close();
            }
        }
    }
}
