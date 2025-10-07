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
    public partial class Trips_For_Admin : KryptonForm
    {
        // Declare SQL-related variables
        SqlCommand cmd;               // Used to execute SQL queries and commands
        SqlDataAdapter da;            // Used to fill a DataSet or DataTable with data from the database
        SqlDataReader reader;         // Used to read data from the database in a forward-only, read-only manner

        // Initialize the SQL connection with the connection string
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");

        string ld, rd; // Launch Date and Return Date variables to store trip details

        // Constructor for the Trips For Admin form
        public Trips_For_Admin()
        {
            InitializeComponent();   // Initialize form components
        }

        // Back button click event to return to the Admin Dashboard
        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Admin_Dashboard ad = new Admin_Dashboard(); // Instantiate Admin Dashboard form
            ad.Show();          // Show the Admin Dashboard form
            this.Hide();        // Hide the current form
        }

        // Method to fetch the list of colonists and display them in the DataGridView
        private void colonistlist()
        {
            // Query to retrieve colonist details from the database
            string query = "SELECT Colonist_ID, First_Name, Middle_Name, Sur_Name, Civil_Status, Contact_No, Date_Of_Birth, Gender, Earth_Address, Dependent, Qualification, User_Name, Password FROM Colonist_Sign_Up";

            // Establish SQL connection and retrieve data using SqlDataAdapter
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();      // Create a DataTable to store the retrieved data
                    da.Fill(dt);                         // Fill the DataTable with data from the query
                    krypton_dgv_colonist_admin.DataSource = dt; // Bind data to the DataGridView control
                    krypton_dgv_colonist_admin.Refresh();       // Refresh DataGridView to display updated data
                }
            }
        }

        // Method to fetch and display a list of pilots in the DataGridView
        private void PilotList()
        {
            // Query to retrieve pilot details from the database
            string query = "SELECT Pilot_ID, Full_Name, Gender, Date_Of_Birth, Qualification, User_Name, Password FROM Pilot_Sign_Up";

            // Establish SQL connection and retrieve data using SqlDataAdapter
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable(); // Create a DataTable to store the retrieved data
                    da.Fill(dt); // Fill the DataTable with data from the query
                    krypton_dgv_pilot_admin.DataSource = dt; // Bind data to the DataGridView control
                    krypton_dgv_pilot_admin.Refresh();       // Refresh DataGridView to display updated data
                }
            }
        }

        // Method to fetch and display a list of trips in the DataGridView
        private void TripsList()
        {
            // Query to retrieve trip details from the database
            string query = "SELECT Trip_ID, Launch_Date, Return_Date, Pilot_ID, Colonist_ID FROM Trips_Management";

            // Establish SQL connection and retrieve data using SqlDataAdapter
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable(); // Create a DataTable to store the retrieved data
                    da.Fill(dt); // Fill the DataTable with data from the query
                    krypton_dgv_trips_admin.DataSource = dt; // Bind data to the DataGridView control
                    krypton_dgv_trips_admin.Refresh();       // Refresh DataGridView to display updated data
                }
            }
        }

        // Method to clear all input fields on the form
        private void ClearData()
        {
            krypton_dtp_launch_date.Text = "";  // Clear the Launch Date field
            krypton_dtp_return_date.Text = "";  // Clear the Return Date field
            krypton_txt_pilot_admin.Text = "";  // Clear the Pilot ID field
            krypton_txt_colonist_admin.Text = ""; // Clear the Colonist ID field
        }

        // Add button click event to add a new trip record to the database
        private void krypton_btn_Add_trips_admin_Click(object sender, EventArgs e)
        {
            // Retrieve values from form fields
            ld = krypton_dtp_launch_date.Text;  // Get Launch Date
            rd = krypton_dtp_return_date.Text;  // Get Return Date

            // Validate if required fields are filled
            if (string.IsNullOrWhiteSpace(ld) || string.IsNullOrWhiteSpace(rd))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Open SQL connection
                con.Open();

                // Insert query to save trip data into the database
                string save = "INSERT INTO Trips_Management (Launch_Date, Return_Date) VALUES (@ld, @rd)";
                cmd = new SqlCommand(save, con);
                cmd.Parameters.AddWithValue("@ld", ld); // Set Launch Date parameter
                cmd.Parameters.AddWithValue("@rd", rd); // Set Return Date parameter

                // Execute the query and display success message
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inserted successfully!");
            }
            catch (Exception ex)
            {
                // Display error message if an exception occurs
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close(); // Close the SQL connection
            }
            PilotList(); // Refresh the pilot list after insertion
        }

        // Update button click event to update an existing trip record
        private void krypton_btn_update_trips_admin_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Check if Trip ID is entered
                if (string.IsNullOrWhiteSpace(krypton_txt_search.Text))
                {
                    MessageBox.Show("Please enter a Trip ID in the search box.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Parse Trip ID to integer
                int tid;
                if (!int.TryParse(krypton_txt_search.Text, out tid))
                {
                    MessageBox.Show("Invalid Trip ID. Please enter a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Ensure required fields are not empty
                if (string.IsNullOrWhiteSpace(ld) || string.IsNullOrWhiteSpace(rd))
                {
                    MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Open SQL connection and prepare update command
                con.Open();
                using (cmd = new SqlCommand("UPDATE Trips_Management SET Launch_Date = @ld, Return_Date = @rd WHERE Trip_ID = @tid", con))
                {
                    cmd.Parameters.AddWithValue("@ld", ld);     // Set Launch Date parameter
                    cmd.Parameters.AddWithValue("@rd", rd);     // Set Return Date parameter
                    cmd.Parameters.AddWithValue("@tid", tid);   // Set Trip ID parameter

                    // Execute update command and check if update was successful
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Trip ID not found. Update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                TripsList(); // Refresh the trip list after updating
            }
            catch (Exception ex)
            {
                // Display an error message if an exception occurs
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close(); // Close the SQL connection
            }
        }

        // Delete button click event to delete a trip record
        private void krypton_btn_delete_trips_admin_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Check if Trip ID is entered
                if (string.IsNullOrWhiteSpace(krypton_txt_search.Text))
                {
                    MessageBox.Show("Please enter a Trip ID in the search box.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Parse Trip ID to integer
                int tid;
                if (!int.TryParse(krypton_txt_search.Text, out tid))
                {
                    MessageBox.Show("Invalid Trip ID. Please enter a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Open SQL connection and prepare delete command
                con.Open();
                string delete = "DELETE FROM Trips_Management WHERE Trip_ID = @tid";
                using (cmd = new SqlCommand(delete, con))
                {
                    cmd.Parameters.AddWithValue("@tid", tid); // Set Trip ID parameter

                    // Execute delete command and check if delete was successful
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Deleted successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        TripsList(); // Refresh list
                    }
                    else
                    {
                        MessageBox.Show("Trip ID not found. Deletion failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                ClearData(); // Clear input fields after deletion
            }
            catch (Exception ex)
            {
                // Display an error message if an exception occurs
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close(); // Ensure the connection is closed
            }
        }

        private void Trips_For_Admin_Load(object sender, EventArgs e)
        {
            colonistlist();
            TripsList();
            PilotList();
        }

        


        // Clear button click event to reset all form fields
        private void krypton_btn_clear_trips_admin_Click_1(object sender, EventArgs e)
        {
            ClearData(); // Call ClearData method to reset fields
        }

    }
}
