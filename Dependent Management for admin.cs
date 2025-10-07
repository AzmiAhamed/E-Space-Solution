using ComponentFactory.Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComponentFactory.Krypton.Toolkit;
using System.Data.SqlClient;

namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class Dependent_for_admin : KryptonForm
    {
        // Declare SQL-related variables for database operations
        SqlCommand cmd;              // Used to execute SQL queries
        SqlDataAdapter da;           // Used to fill a DataSet or DataTable from the database
        SqlDataReader reader;        // Used to read data from the database in a forward-only manner

        // Declare variables for dependent information
        int did;                     // Dependent ID (integer identifier for each dependent)
        string dn, gen;              // Dependent's name and gender
        DateTime dob;                // Dependent's date of birth

        // Initialize the SQL connection with the connection string to connect to the database
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");

        // Constructor for initializing components of the form
        public Dependent_for_admin()
        {
            InitializeComponent();
        }

        // Method for back button to navigate to Admin Dashboard and hide the current form
        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Admin_Dashboard ad = new Admin_Dashboard();
            ad.Show();
            this.Hide();
        }

        // Method to fetch the list of colonists and display them in the DataGridView
        private void colonistlist()
        {
            // SQL query to fetch colonist details from the database
            string query = "SELECT Colonist_ID, First_Name, Middle_Name, Sur_Name, Civil_Status, Contact_No, Date_Of_Birth, Gender, Earth_Address, Dependent, Qualification, User_Name, Password FROM Colonist_Sign_Up";

            // Using block to handle SQL connection and data retrieval
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable(); // DataTable to store the retrieved data
                    da.Fill(dt);                    // Fill the DataTable with the fetched data
                    krypton_dgv_colonist_admin.DataSource = dt; // Bind the data to DataGridView for display
                    krypton_dgv_colonist_admin.Refresh();       // Refresh DataGridView to update the displayed data
                }
            }
        }

        // Method to fetch the list of dependents and display them in DataGridView
        private void DependentList()
        {
            // SQL query to fetch dependent details from the database
            string query = "SELECT Dependent_ID, Dependent_Name, Date_Of_Birth, Gender FROM Dependent_Management";

            // Using block to handle SQL connection and data retrieval
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable(); // DataTable to store fetched data
                    da.Fill(dt);                    // Fill DataTable with data
                    krypton_dgv_dependent_admin.DataSource = dt; // Bind data to DataGridView for display
                    krypton_dgv_dependent_admin.Refresh();       // Refresh DataGridView to update displayed data
                }
            }
        }

        // Method to clear all input fields on the form
        private void ClearData()
        {
            krypton_txt_dependent_name.Text = "";    // Clear dependent name field
            krypton_cmb_gen.Text = "";               // Clear gender combo box
            krypton_dtp_dob.Text = "";               // Clear date of birth field
            krypton_txt_your_colonist_id.Text = "";       // Clear colonist ID field
        }

        // Event handler for 'Add Dependent' button click to insert new dependent record
        private void krypton_btn_add_dependent_admin_Click(object sender, EventArgs e)
        {
            // Retrieve user input from form fields
            dn = krypton_txt_dependent_name.Text; // Dependent Name
            gen = krypton_cmb_gen.Text;           // Gender
            dob = krypton_dtp_dob.Value.Date;     // Date of Birth

            // Validate that all required fields are filled
            if (string.IsNullOrWhiteSpace(dn) || string.IsNullOrWhiteSpace(gen))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                // Open SQL connection to the database
                con.Open();

                // Insert query to save user input into the database
                string save = "INSERT INTO Dependent_Management (Dependent_Name, Date_Of_Birth, Gender) VALUES (@dn, @dob, @gen)";
                SqlCommand cmd = new SqlCommand(save, con);
                cmd.Parameters.AddWithValue("@dn", dn); // Dependent Name
                cmd.Parameters.AddWithValue("@dob", dob); // Date of Birth
                cmd.Parameters.AddWithValue("@gen", gen); // Gender

                // Execute the query and display success message
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inserted successfully!");

                // Close the SQL connection
                con.Close();
            }
            catch (Exception ex)
            {
                // Display error message in case of any exception
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                con.Close();
            }
            // Refresh the dependent list after insertion
            DependentList();
        }

        // Load event for the form to populate dependent and colonist lists on load
       

        // Event handler for 'Update Dependent' button click to update dependent record
        private void krypton_btn_update_dependent_admin_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate if Dependent ID is entered in the search text box
                if (string.IsNullOrWhiteSpace(krypton_txt_search.Text))
                {
                    MessageBox.Show("Please enter a Dependent ID in the search box.");
                    return;
                }

                // Convert Dependent ID to integer
                int dependentID;
                if (!int.TryParse(krypton_txt_search.Text, out dependentID))
                {
                    MessageBox.Show("Invalid Dependent ID. Please enter a valid number.");
                    return;
                }

                // Validate that all required fields are filled
                if (string.IsNullOrWhiteSpace(dn) || string.IsNullOrWhiteSpace(gen))
                {
                    MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Open connection for updating
                con.Open();

                // SQL update query to modify dependent details based on Dependent ID
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE [Dependent_Management] SET Dependent_Name = @dn, Date_Of_Birth = @dob, Gender = @gen WHERE Dependent_ID = @did", con))
                {
                    cmd.Parameters.AddWithValue("@dn", dn);           // Dependent Name
                    cmd.Parameters.AddWithValue("@dob", dob);         // Date of Birth
                    cmd.Parameters.AddWithValue("@gen", gen);         // Gender
                    cmd.Parameters.AddWithValue("@did", dependentID); // Dependent ID

                    // Execute the update query and check success
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Dependent ID not found. Update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                // Refresh dependent list after updating
                DependentList();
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

        // Event handler for the 'Clear' button to clear all input fields
        private void krypton_btn_clear_dependent_admin_Click(object sender, EventArgs e)
        {
            ClearData(); // Clear all fields
        }

        // Event handler for search box text change to search and populate dependent details
        private void krypton_txt_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string value = krypton_txt_search.Text; // Search text input
                con.Open(); // Open connection

                // Query to search for dependent details using Dependent ID
                string query = "SELECT * FROM Dependent_Management WHERE Dependent_ID = @value";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@value", value);

                // Execute the query and read results
                SqlDataReader reader = cmd.ExecuteReader();

                // Populate form fields if a record is found
                if (reader.Read())
                {
                    krypton_txt_your_colonist_id.Text = reader["Colonist_ID"].ToString();
                    krypton_txt_dependent_name.Text = reader["Dependent_Name"].ToString();
                    krypton_dtp_dob.Text = reader["Date_Of_Birth"].ToString();
                    krypton_cmb_gen.Text = reader["Gender"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message); // Display error if exception occurs
            }
            finally
            {
                con.Close(); // Close the connection
            }
        }

        private void Dependent_for_admin_Load(object sender, EventArgs e)
        {
            DependentList(); // Load dependents
            colonistlist();  // Load colonists
        }

        // Event handler for 'Delete Dependent' button click to delete dependent record
        private void krypton_btn_delete_dependent_admin_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(krypton_txt_search.Text)) // Validate if search box is empty
                {
                    MessageBox.Show("Please enter a Dependent ID in the search box.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(krypton_txt_search.Text, out did)) // Parse Dependent ID
                {
                    MessageBox.Show("Invalid Dependent ID. Please enter a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                con.Open(); // Open SQL connection

                // SQL delete query to remove the dependent record
                string delete = "DELETE FROM [Dependent_Management] WHERE [Dependent_ID] = @did";
                using (SqlCommand cmd = new SqlCommand(delete, con))
                {
                    cmd.Parameters.AddWithValue("@did", did); // Add Dependent ID parameter

                    int rowsAffected = cmd.ExecuteNonQuery(); // Execute delete query
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Deleted Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DependentList(); // Refresh dependent list after deletion
                    }
                    else
                    {
                        MessageBox.Show("Dependent ID not found. Deletion failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    ClearData(); // Clear form fields after deletion
                }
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

    }
}

