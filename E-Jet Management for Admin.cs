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
    
    public partial class E_Jet_Management_for_Admin : KryptonForm
    {
        // Declare SQL-related variables
        SqlCommand cmd;              // Used to execute SQL queries
        SqlDataAdapter da;           // Used to fill a DataSet or DataTable from the database
        SqlDataReader reader;        // Used to read data from the database in a forward-only manner

        // Declare variables for form field inputs
        string nps, my, w, jt, jc;   // Represent E-Jet details

        // Initialize the SQL connection with the connection string
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");

        public E_Jet_Management_for_Admin()
        {
            InitializeComponent();
        }

        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            // Navigate back to the Admin Dashboard and hide the current form
            Admin_Dashboard ad = new Admin_Dashboard();
            ad.Show();
            this.Hide();
        }

        private void EJetList()
        {
            // SQL query to fetch E-Jet details from the database
            string query = "SELECT Jet_Code, Number_Of_Passenger_seat, Made_Year, Weight, Jet_Type FROM E_Jet_Management";

            // Establish SQL connection and retrieve data using SqlDataAdapter
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();      // Create a DataTable to store the data
                    da.Fill(dt);                         // Fill the DataTable with data
                    krypton_dgv_ejet_admin.DataSource = dt; // Bind data to the DataGridView
                    krypton_dgv_ejet_admin.Refresh();       // Refresh DataGridView to display updated data
                }
            }
        }

        private void PilotList()
        {
            // Query to retrieve pilot data
            string query = "SELECT Pilot_ID, Full_Name, Gender, Date_Of_Birth, Qualification, User_Name, Password FROM Pilot_Sign_Up";

            // Establish SQL connection and execute query
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();         // Create table to hold data
                    da.Fill(dt);                            // Fill data table with results
                    krypton_dgv_pilot_admin.DataSource = dt; // Bind data to DataGridView
                    krypton_dgv_pilot_admin.Refresh();       // Refresh view to show data
                }
            }
        }


        private void ClearData()
        {
            // Clear input fields for E-Jet details
            krypton_txt_no_passenger_seat.Text = "";
            krypton_txt_made_year.Text = "";
            krypton_txt_weight.Text = "";
            krypton_cmb_jet_type.Text = "";
        }

        private void krypton_btn_add_ejet_admin_Click(object sender, EventArgs e)
        {
            // Retrieve user input from form fields
            nps = krypton_txt_no_passenger_seat.Text;
            my = krypton_txt_made_year.Text;
            w = krypton_txt_weight.Text;
            jt = krypton_cmb_jet_type.Text;

            // Check if required fields are filled
            if (string.IsNullOrWhiteSpace(nps) || string.IsNullOrWhiteSpace(my) || string.IsNullOrWhiteSpace(w) || string.IsNullOrWhiteSpace(jt))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Open SQL connection
                con.Open();

                // Insert query to save user input in the database
                string save = "INSERT INTO E_Jet_Management (Number_Of_Passenger_seat, Made_Year, Weight, Jet_Type) VALUES (@nps, @my, @w, @jt)";
                cmd = new SqlCommand(save, con);
                cmd.Parameters.AddWithValue("@nps", nps);
                cmd.Parameters.AddWithValue("@my", my);
                cmd.Parameters.AddWithValue("@w", w);
                cmd.Parameters.AddWithValue("@jt", jt);

                // Execute the query and display a success message
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inserted successfully!");

                // Close the SQL connection
                con.Close();
            }
            catch (Exception ex)
            {
                // Display an error message if any exception occurs during the database operation
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                con.Close();
            }

            // Refresh the E-Jet list after insertion
            EJetList();
        }

        private void E_Jet_Management_for_Admin_Load(object sender, EventArgs e)
        {
            // Load and display the list of E-Jet details in the DataGridView when the form loads
            EJetList();
            PilotList();
        }

        private void krypton_btn_update_ejet_admin_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate if Jet Code is entered in the search text box
                if (string.IsNullOrWhiteSpace(krypton_txt_search.Text))
                {
                    MessageBox.Show("Please enter a Jet Code in the search box.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Convert Jet Code to integer
                int jc;
                if (!int.TryParse(krypton_txt_search.Text, out jc))
                {
                    MessageBox.Show("Invalid Jet Code. Please enter a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Check if other required fields are filled
                if (string.IsNullOrWhiteSpace(krypton_txt_no_passenger_seat.Text) ||
                    string.IsNullOrWhiteSpace(krypton_txt_made_year.Text) ||
                    string.IsNullOrWhiteSpace(krypton_txt_weight.Text) ||
                    string.IsNullOrWhiteSpace(krypton_cmb_jet_type.Text))
                {
                    MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Open connection for updating record
                con.Open();

                // Prepare SQL update query with a WHERE clause based on Jet Code
                using (cmd = new SqlCommand("UPDATE [E_Jet_Management] SET Number_Of_Passenger_seat = @nps, Made_Year = @my, Weight = @w, Jet_Type = @jt WHERE Jet_Code = @jc", con))
                {
                    cmd.Parameters.AddWithValue("@nps", krypton_txt_no_passenger_seat.Text);
                    cmd.Parameters.AddWithValue("@my", krypton_txt_made_year.Text);
                    cmd.Parameters.AddWithValue("@w", krypton_txt_weight.Text);
                    cmd.Parameters.AddWithValue("@jt", krypton_cmb_jet_type.Text);
                    cmd.Parameters.AddWithValue("@jc", jc);

                    // Execute the update query
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Jet Code not found. Update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                // Refresh the list after updating
                EJetList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close(); // Ensure the connection is closed
            }
        }

        private void krypton_btn_delete_ejet_admin_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if search textbox is not empty
                if (string.IsNullOrWhiteSpace(krypton_txt_search.Text))
                {
                    MessageBox.Show("Please enter a Jet Code in the search box.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                // Convert Jet Code to integer
                int jc;
                if (!int.TryParse(krypton_txt_search.Text, out jc))
                {
                    MessageBox.Show("Invalid Jet Code. Please enter a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                // Open the connection for deletion
                con.Open();
                // Use parameterized query for deletion
                string delete = "DELETE FROM [E_Jet_Management] WHERE [Jet_Code] = @jc";
                using (cmd = new SqlCommand(delete, con))
                {
                    cmd.Parameters.AddWithValue("@jc", jc);

                    // Execute the query and check rows affected
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Deleted successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        EJetList(); // Refresh the list after deletion
                    }
                    else
                    {
                        MessageBox.Show("Jet Code not found. Deletion failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    // Clear data fields after deletion
                    ClearData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }

        private void krypton_txt_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // Retrieve search text and open SQL connection
                string value = krypton_txt_search.Text;
                con.Open();

                // SQL query to search for E-Jet details using Jet_Code
                string query = "SELECT * FROM E_Jet_Management WHERE Jet_Code = @jc";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@jc", value);

                // Execute the query and read the results
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    krypton_txt_no_passenger_seat.Text = reader["Number_Of_Passenger_seat"].ToString();
                    krypton_txt_made_year.Text = reader["Made_Year"].ToString();
                    krypton_txt_weight.Text = reader["Weight"].ToString();
                    krypton_cmb_jet_type.Text = reader["Jet_Type"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void krypton_btn_clear_ejet_admin_Click(object sender, EventArgs e)
        {
            ClearData(); // Clears form input fields
        }

    }
}
