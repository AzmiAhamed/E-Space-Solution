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

namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class Job_Assignment_for_Admin : KryptonForm
    {
        // Define connection, command, and adapter objects
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;

        // Define variables for Start Date, Colonist ID, and Job Assignment ID
        string cid;
        int jaid;
        DateTime sd;

        // Constructor to initialize form components and establish database connection
        public Job_Assignment_for_Admin()
        {
            InitializeComponent();
            con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");
        }

        // Method to navigate back to the admin dashboard
        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Admin_Dashboard ad = new Admin_Dashboard();
            ad.Show();
            this.Hide();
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

        // Function to load list of colonists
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

        // Method to clear input fields on the form
        private void ClearData()
        {
            krypton_dtp_start_date.Text = "";
            krypton_txt_your_colonist_id.Text = "";
            krypton_txt_search.Text = "";
        }

        // Method to add a new job assignment entry to the database
        private void krypton_btn_add_job_assignment_admin_Click(object sender, EventArgs e)
        {
            // Retrieve values from input fields
            sd = krypton_dtp_start_date.Value.Date;
            cid = krypton_txt_your_colonist_id.Text;

            // Validate required fields
            if ( string.IsNullOrWhiteSpace(cid))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Open the database connection
                con.Open();

                // SQL insert command with parameters
                string save = "INSERT INTO Job_Assignment_Details (Start_Date, Colonist_ID) VALUES (@sd, @cid)";
                using (cmd = new SqlCommand(save, con))
                {
                    // Assign values to parameters to prevent SQL injection
                    cmd.Parameters.AddWithValue("@sd", sd);
                    cmd.Parameters.AddWithValue("@cid", cid);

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
                Job_Assignment_list();
            }
        }

        // Method to update an existing job assignment in the database
        private void krypton_btn_update_job_assignment_admin_Click(object sender, EventArgs e)
        {
            // Retrieve values from input fields
            sd = krypton_dtp_start_date.Value.Date;
            cid = krypton_txt_your_colonist_id.Text;

            // Check if the search text (job assignment ID) is valid
            if (!int.TryParse(krypton_txt_search.Text, out jaid))
            {
                MessageBox.Show("Please enter a valid Job Assignment ID in the search box.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate that the other fields are filled in
            if ( string.IsNullOrWhiteSpace(cid))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Open the database connection
                con.Open();

                // SQL update command with parameters to update specific job assignment
                using (SqlCommand cmd = new SqlCommand(
                  "UPDATE Job_Assignment_Details SET Start_Time = @sd, Colonist_ID = @cid WHERE Job_Assignment_ID = @jaid", con))
                {
                    // Assign values to parameters to prevent SQL injection
                    cmd.Parameters.AddWithValue("@sd", sd);
                    cmd.Parameters.AddWithValue("@cid", cid);
                    cmd.Parameters.AddWithValue("@jaid", jaid);

                    // Execute the update and display appropriate message
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Job Assignment ID not found. Update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                // Refresh the list after updating and clear the form fields
                Job_Assignment_list();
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

        private void krypton_txt_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // Get the value from the search text box
                string value = krypton_txt_search.Text;

                // Open the SQL connection
                con.Open();

                // Query to fetch the data based on search input (search by Job Assignment ID)
                string query = "SELECT * FROM Job_Assignment_Details WHERE Job_Assignment_ID ='" + value + "'";

                // Create a new SQL command using the query and the connection
                SqlCommand cmd = new SqlCommand(query, con);

                // Execute the query (non-query execution not necessary in SELECT, but left here for compatibility)
                cmd.ExecuteNonQuery();

                // Execute reader to get the results
                SqlDataReader reader = cmd.ExecuteReader();

                // If a matching record is found, populate the form fields with the data
                if (reader.Read())
                {
                    krypton_dtp_start_date.Text = reader["Start_Date"].ToString();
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

        private void Job_Assignment_for_Admin_Load(object sender, EventArgs e)
        {
            Job_Assignment_list();
            colonistlist();
        }

        private void krypton_btn_clear_job_assignment_admin_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        // Method to delete a job assignment based on the Job Assignment ID entered in the search box
        private void krypton_btn_delete_job_assignment_admin_Click(object sender, EventArgs e)
        {
            // Validate and parse the Job Assignment ID
            if (!int.TryParse(krypton_txt_search.Text, out jaid))
            {
                MessageBox.Show("Please enter a valid Job Assignment ID in the search box.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Open the SQL connection
                con.Open();

                // Parameterized query for secure deletion
                string delete = "DELETE FROM Job_Assignment_Details WHERE Job_Assignment_ID = @jaid";
                using (SqlCommand cmd = new SqlCommand(delete, con))
                {
                    // Assign the ID parameter and execute the delete command
                    cmd.Parameters.AddWithValue("@jaid", jaid);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Deleted successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Job_Assignment_list(); // Refresh list after deletion
                    }
                    else
                    {
                        MessageBox.Show("Job Assignment ID not found. Deletion failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
    }

}
