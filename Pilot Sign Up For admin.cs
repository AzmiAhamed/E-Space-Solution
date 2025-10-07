using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComponentFactory.Krypton.Toolkit;

namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class Pilot_Sign_Up_For_admin : KryptonForm
    {
        // Declare necessary SQL and UI components
        SqlCommand cmd;                 // Command for SQL operations
        SqlDataAdapter da;               // Data adapter for filling data
        SqlDataReader reader;            // Data reader for reading query results
        DateTime dob;                    // Date of birth for pilots
        string cid, pid, fn, gen, q, un, pw; // Various fields for pilot data

        // Connection string for SQL database connection
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");

        // Constructor for Pilot Sign-Up form
        public Pilot_Sign_Up_For_admin()
        {
            InitializeComponent();       // Initialize form components
            krypton_txt_password.Text = "";
            krypton_txt_password.PasswordChar = '*';
        }

        // Method to load and display list of pilots in DataGridView
        private void PilotList()
        {
            try
            {
                // Define the SQL query with exact column names
                string query = "SELECT Pilot_ID, Full_Name, Gender, Date_Of_Birth, Qualification, User_Name, Password FROM Pilot_Sign_Up";

                // Use a consistent connection string
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;"))
                {
                    // Create the data adapter and fill the data table
                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        krypton_dgv_pilot_admin.DataSource = dt; // Bind data to DataGridView
                        krypton_dgv_pilot_admin.Refresh();       // Refresh the DataGridView
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Method to clear all input fields in the form
        private void ClearData()
        {
            krypton_txt_full_name.Text = "";
            krypton_cmb_gen.Text = "";
            krypton_dtp_dob.Text = "";
            krypton_txt_qualification.Text = "";
            krypton_txt_user_name.Text = "";
            krypton_txt_password.Text = "";
        }

        // Back button click event to navigate to Admin Dashboard
        private void krypton_btn_back_Click_1(object sender, EventArgs e)
        {
            Admin_Dashboard ad = new Admin_Dashboard();
            ad.Show();
            this.Hide();                 // Hide current form
        }

        private void krypton_btn_show_password_Click(object sender, EventArgs e)
        {
            if (krypton_txt_password.PasswordChar == '*')
            {
                krypton_txt_password.PasswordChar = '\0'; // Reveal Password
                lbl_show_password.Text = "Hide Password";
            }
            else
            {
                krypton_txt_password.PasswordChar = '*'; // Mask Password
                lbl_show_password.Text = "Show Password";
            }
            krypton_txt_password.Focus();
        }

       

        // Clear button click event to clear data fields
        private void krypton_btn_pilot_clear_admin_Click(object sender, EventArgs e)
        {
            ClearData();                 // Call method to clear input fields
        }

        // Form load event to populate pilot list on load
        private void Pilot_Sign_Up_For_admin_Load(object sender, EventArgs e)
        {
            PilotList(); 
            // Load list of pilots
        }

        // Delete button click event to delete a pilot record
        private void krypton_btn_pilot_delete_admin_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Validate search text box input for Pilot ID
                if (string.IsNullOrWhiteSpace(krypton_txt_search.Text))
                {
                    MessageBox.Show("Please enter a Pilot ID in the search box.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Parse Pilot ID input
                int pid;
                if (!int.TryParse(krypton_txt_search.Text, out pid))
                {
                    MessageBox.Show("Invalid Pilot ID. Please enter a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Open connection and prepare delete command with parameterized query
                con.Open();
                string delete = "DELETE FROM [Pilot_Sign_Up] WHERE [Pilot_ID] = @pid";
                using (cmd = new SqlCommand(delete, con))
                {
                    cmd.Parameters.AddWithValue("@pid", pid); // Set parameter for ID

                    // Execute delete command and check result
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Delete Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        PilotList(); // Refresh list
                    }
                    else
                    {
                        MessageBox.Show("Pilot ID not found. Deletion failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    ClearData(); // Clear input fields after deletion
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close(); // Close connection
            }
        }

        // Add button click event to add a new pilot record
        private void krypton_btn_pilot_add_admin_Click(object sender, EventArgs e)
        {
            // Retrieve values from form input fields
            fn = krypton_txt_full_name.Text;
            gen = krypton_cmb_gen.Text;
            dob = krypton_dtp_dob.Value.Date;
            q = krypton_txt_qualification.Text;
            un = krypton_txt_user_name.Text;
            pw = krypton_txt_password.Text;

            // Validate required fields
            if (string.IsNullOrWhiteSpace(fn) || string.IsNullOrWhiteSpace(gen) || string.IsNullOrWhiteSpace(q) || string.IsNullOrWhiteSpace(un) || string.IsNullOrWhiteSpace(pw))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                con.Open(); // Open connection

                // Insert query to add new pilot
                string save = "INSERT INTO Pilot_Sign_Up (Full_Name, Gender, Date_Of_Birth, Qualification, User_Name, Password) VALUES (@fn, @gen, @dob, @q, @un, @pw)";
                SqlCommand cmd = new SqlCommand(save, con);
                cmd.Parameters.AddWithValue("@fn", fn);
                cmd.Parameters.AddWithValue("@gen", gen);
                cmd.Parameters.AddWithValue("@dob", dob);
                cmd.Parameters.AddWithValue("@q", q);
                cmd.Parameters.AddWithValue("@un", un);
                cmd.Parameters.AddWithValue("@pw", pw);

                // Execute insert command
                cmd.ExecuteNonQuery();
                // Refresh pilot list after insertion
                PilotList();
                MessageBox.Show("Inserted successfully!");
                con.Close(); // Close connection
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                con.Close(); // Ensure connection is closed
            }
             
        }

        // Update button click event to update an existing pilot record
        private void krypton_btn_pilot_update_admin_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Validate if Pilot ID is entered
                if (string.IsNullOrWhiteSpace(krypton_txt_search.Text))
                {
                    MessageBox.Show("Please enter a Pilot ID in the search box.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Parse Pilot ID
                int pid;
                if (!int.TryParse(krypton_txt_search.Text, out pid))
                {
                    MessageBox.Show("Invalid Pilot ID. Please enter a valid number", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validate input fields
                if (string.IsNullOrWhiteSpace(krypton_txt_full_name.Text) || string.IsNullOrWhiteSpace(krypton_txt_qualification.Text) || string.IsNullOrWhiteSpace(krypton_txt_user_name.Text) || string.IsNullOrWhiteSpace(krypton_txt_password.Text))
                {
                    MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                con.Open(); // Open connection

                // Update query with WHERE clause based on Pilot ID
                using (cmd = new SqlCommand("UPDATE [Pilot_Sign_Up] SET Full_Name = @fn, Gender = @gen, Date_Of_Birth = @dob, Qualification = @q, User_Name = @un, Password = @pw WHERE Pilot_ID = @pid", con))
                {
                    cmd.Parameters.AddWithValue("@fn", krypton_txt_full_name.Text);
                    cmd.Parameters.AddWithValue("@dob", krypton_dtp_dob.Value.Date);
                    cmd.Parameters.AddWithValue("@gen", krypton_cmb_gen.Text);
                    cmd.Parameters.AddWithValue("@q", krypton_txt_qualification.Text);
                    cmd.Parameters.AddWithValue("@un", krypton_txt_user_name.Text);
                    cmd.Parameters.AddWithValue("@pw", krypton_txt_password.Text);
                    cmd.Parameters.AddWithValue("@pid", pid);

                    // Execute update command
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Pilot ID not found. Update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                PilotList(); // Refresh list after updating
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close(); // Ensure connection is closed
            }
        }

        // Search text box event to load pilot details on text change
        private void krypton_txt_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string value = krypton_txt_search.Text; // Get search input

                con.Open(); // Open connection

                // Query to find pilot by ID
                string query = "SELECT * FROM Pilot_Sign_Up WHERE Pilot_ID ='" + value + "'";
                SqlCommand cmd = new SqlCommand(query, con);

                // Execute query and read results
                cmd.ExecuteNonQuery();
                SqlDataReader reader = cmd.ExecuteReader();

                // Fill form fields with pilot data if found
                if (reader.Read())
                {
                    krypton_txt_pilot_ID.Text = reader["Pilot_ID"].ToString();
                    krypton_txt_full_name.Text = reader["Full_Name"].ToString();
                    krypton_cmb_gen.Text = reader["Gender"].ToString();
                    krypton_dtp_dob.Text = reader["Date_Of_Birth"].ToString();
                    krypton_txt_qualification.Text = reader["Qualification"].ToString();
                    krypton_txt_user_name.Text = reader["User_Name"].ToString();
                    krypton_txt_password.Text = reader["Password"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close(); // Ensure connection is closed
            }
        }

    }


}
